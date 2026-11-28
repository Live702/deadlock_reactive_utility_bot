using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision.Selection;
using System.Numerics;
using System.Runtime.CompilerServices;

// FAB ROAMING 'take sinners, if my health is above what they would deal'. n8 16:20 (6880): CNPC_Neutral_SinnersSacrifice,
// 500 HP, melee only, retaliation 80 + 1% of the puncher's max HP per punch that takes HP.
// N5_SINNERS (default OFF): own-sight admission (kind "Sinners", never "NeutralUnit", so no camp/farm consumer sees it),
// the phase-gate budget facts, a roaming Sinners offer to a melee stand, and the heavy punch cycle.
// N5_SINNERS_TRUE_HOLD (default OFF): delivers the heavy hold through the PB held/changed/scroll triple. n2 extended the
// 09:11 rune approval to sinner punches at 16:44 (ledger 2c8f448) with exact limits (see SinnersMeleeState) and a QUICK
// jank proof run first. Without it the delivered type is light, the budget exceeds a base hero's pool and sinners is not offered.
internal static partial class LeashingNativeController
{
    internal static readonly bool SinnersEnabled=Environment.GetEnvironmentVariable("N5_SINNERS")=="1";
    internal static readonly bool SinnersTrueHoldEnabled=Environment.GetEnvironmentVariable("N5_SINNERS_TRUE_HOLD")=="1";
    // n8 16:20 base values (Infernus on 6880). Declared priors until n8 names the live melee damage read path.
    private const float SinnersLightPrior=50,SinnersHeavyPrior=116,SinnersStandOff=70,SinnersMeleeRange=110,SinnersHoldLimitSeconds=1;
    private const double SinnersFirstSpawnSeconds=480;
    private sealed class SinnersHost
    {
        internal uint Life,Sinner;internal SinnersMeleeState State=new();internal SinnersMeleeAction Action;internal int Frame=-100,NextReceipt;
        internal BotSession Owner;internal bool OwnedButton;internal int Window,WindowCommands,MissingPB;internal float WindowStarted;
        internal int? WindowSinnerHp;internal float? WindowOwnHp;internal string? WindowMeleeType;internal float WitnessAt;
        internal long Holds,Releases,HeavyTypeSeen,SinnerHpDrops,OwnHpDrops;internal SinnersMeleeDecision Last;
        internal int PressTick=-1,ReleaseTick=-1;internal float? RequiredHold;
    }
    // Release guarantee (n2 16:44): a hold owned by an ended life is released on that controller's next command.
    private static readonly HashSet<uint> PendingSinnersRelease=[];
    // m_flHeavyAttackRequiredHoldTime from the hero's melee ability VData. AsSchema is unchecked by the framework, so a
    // value outside (0, 3] s is treated as Unknown (= no window). Logged in every receipt for n8 to confirm.
    private static float? SinnersRequiredHold(CCitadelPlayerPawn pawn)
    {
        if(NativeTargetFacts.Melee(pawn) is not{} melee||melee.Schema is not Schema.CCitadel_Ability_HoldMelee)return null;
        float? v=melee.SubclassVData?.AsSchema<Schema.CAbilityMeleeVData>()?.m_flHeavyAttackRequiredHoldTime;
        return v is{} t&&float.IsFinite(t)&&t>0&&t<=3?t:null;
    }
    private static readonly ConditionalWeakTable<Actor,SinnersHost> SinnersHosts=new();
    private static SinnersHost SinnersFor(Actor a)
    {
        var s=SinnersHosts.GetValue(a,_=>new(){Life=a.Life});
        if(s.Life!=a.Life){if(s.OwnedButton)PendingSinnersRelease.Add(a.Handle);CloseSinnersWindow(a,s,"LifeChanged");SinnersHosts.Remove(a);s=new(){Life=a.Life};SinnersHosts.Add(a,s);}
        return s;
    }
    private static float? SinnersDeliveredDamage()=>SinnersPolicy.DeliveredDamage(SinnersTrueHoldEnabled,SinnersLightPrior,SinnersHeavyPrior);

    // Identity discovery only (like runes): nearest two within team observer range; admission still needs sight.
    private static void AddSinnersProducerCandidates(Actor a,Vector3 self)
    {
        if(!SinnersEnabled||!PhaseGateEnabled||GameRules.GameClock<SinnersFirstSpawnSeconds)return;
        foreach(var e in NativeCandidateInventory.For(NativeCandidateInventory.Sinners)
            .Where(e=>e.IsValid&&Vector3.DistanceSquared(self,e.Position)<=TeamKnowledge.ObserverRange*TeamKnowledge.ObserverRange)
            .OrderBy(e=>Vector3.DistanceSquared(self,e.Position)).Take(2))
            if(!a.Candidates.Any(x=>x.EntityHandle==e.EntityHandle))a.Candidates.Add(e);
    }
    private static ObservedEntity? NearestSinner(Actor a,PolicyFrame frame)
        =>frame.AdmittedEntities.Where(e=>e.Kind=="Sinners"&&e.Alive==true&&e.Fields.HasFlag(PolicyField.Position)&&e.Fields.HasFlag(PolicyField.VisibleResources)&&e.VisibleHealth is>0)
            .OrderBy(e=>Vector3.DistanceSquared(e.Position,frame.Self.Position)).FirstOrDefault();

    // Phase gate: SinnersConfirmed and SinnerDamage = the retaliation upper bound for the nearest admitted sinner.
    private static void PopulateSinnersPhaseFacts(Actor a,PolicyFrame frame,ref PhaseGateObservation o)
    {
        if(!SinnersEnabled||NearestSinner(a,frame) is not{} sinner||!a.Scene.MaximumHealth.TryValue(out float max))return;
        var budget=SinnersPolicy.Assess(sinner.VisibleHealth,SinnersDeliveredDamage(),max);
        if(!budget.Known||o.OwnHealth.State!=KnowledgeState.Known)return;
        o=o with{SinnersConfirmed=true,SinnerDamage=new(KnowledgeState.Known,new(true,new Hp(budget.EncounterDamageUpper)),default,o.OwnHealth.Evidence)};
    }

    // Called from the roaming collector's Offer: a melee stand next to the nearest admitted sinner.
    private static bool TrySinnersOffer(Actor a,PolicyFrame frame,out Vector3 stand,out uint sinner,out float damage,out Action selected)
    {
        stand=default;sinner=0;damage=0;selected=()=>{};
        if(!SinnersEnabled||NearestSinner(a,frame) is not{} target||!a.Scene.MaximumHealth.TryValue(out float max))return false;
        var budget=SinnersPolicy.Assess(target.VisibleHealth,SinnersDeliveredDamage(),max);
        var s=SinnersFor(a);var id=new EntityRef(new(target.Handle),new(1),a.UtilityMatch);
        if(!budget.Known||!s.State.CanOffer(a.UtilityGoals.Actor,id))return false;
        var offset=frame.Self.Position-target.Position;offset.Z=0;
        stand=target.Position+(offset.LengthSquared()>1?Vector3.Normalize(offset)*SinnersStandOff:Vector3.Zero);
        sinner=target.Handle;damage=budget.EncounterDamageUpper;uint h=target.Handle;
        selected=()=>{var host=SinnersFor(a);host.Sinner=h;host.State.Selected(a.UtilityGoals.Actor,new(new(h),new(1),a.UtilityMatch),GlobalVars.CurTime);};
        return true;
    }

    // Per-tick punch cycle, beside PlanRuneMelee/PlanMidBossFire. Own sight only.
    private static void PlanSinnersMelee(Actor a,CCitadelPlayerPawn pawn)
    {
        if(!SinnersEnabled)return;
        var s=SinnersFor(a);int tick=GlobalVars.TickCount;
        bool selected=a.Activity==ActivityKind.TakeSinners&&s.Sinner!=0;bool threat=a.HotCancelNative||a.UtilityGoals.ThreatOverride;
        s.RequiredHold=SinnersRequiredHold(pawn);
        if(!selected&&!s.OwnedButton&&s.Action==SinnersMeleeAction.None)return;
        bool fresh=false,inRange=false;bool? alive=null;int? hp=null;float distance=float.NaN;
        if(selected&&CBaseEntity.FromHandle(s.Sinner) is{IsValid:true} target&&target.Schema is Schema.CNPC_Neutral_SinnersSacrifice)
        {
            var frame=PolicyPerception.Capture(pawn,[target],"native-aim-utility-target",requireSelfShot:true);
            var seen=frame.AdmittedEntities.FirstOrDefault(e=>e.Handle==s.Sinner&&e.Kind=="Sinners"&&e.Observer==a.Handle&&e.SelfLineOfFire);
            if(seen!=null&&PolicyPerception.Use(frame,"native-aim-utility-target",seen.Handle))
            {
                fresh=true;alive=seen.Alive;hp=seen.Fields.HasFlag(PolicyField.VisibleResources)?seen.VisibleHealth:null;
                distance=Vector3.Distance(pawn.Position,seen.Position);inRange=distance<=SinnersMeleeRange;
            }
        }
        float own=a.Scene.Health.TryValue(out float h)?h:float.NaN,max=a.Scene.MaximumHealth.TryValue(out float m)?m:float.NaN;
        var decision=s.State.Tick(new(a.UtilityGoals.Actor,new(new(s.Sinner),new(1),a.UtilityMatch),GlobalVars.CurTime,selected,fresh,alive,inRange,own,max,hp,SinnersDeliveredDamage(),s.RequiredHold,threat));
        string priorReason=s.Last.Reason??"";s.Owner=a.UtilityGoals.Actor;s.Frame=tick;s.Action=decision.Action;s.Last=decision;
        if(decision.Action==SinnersMeleeAction.HoldHeavy&&decision.Reason=="BeginHeavy"){s.Holds++;s.WindowSinnerHp=hp;s.WindowOwnHp=own;s.WindowMeleeType=null;}
        if(decision.Action==SinnersMeleeAction.Release){s.Releases++;s.WitnessAt=GlobalVars.CurTime+.5f;}
        // Witness: native melee attack type while holding, and HP changes after release. Receipt, not a hit certificate.
        if(NativeTargetFacts.Melee(pawn)?.Schema is Schema.CCitadel_Ability_HoldMelee melee&&s.OwnedButton)
        {var type=melee.m_eCurrentAttackType.ToString();if(type!=s.WindowMeleeType){s.WindowMeleeType=type;if(type.Contains("Heavy",StringComparison.OrdinalIgnoreCase))s.HeavyTypeSeen++;}}
        if(s.WitnessAt>0&&GlobalVars.CurTime>=s.WitnessAt)
        {
            s.WitnessAt=0;
            if(hp is{} now&&s.WindowSinnerHp is{} before&&now<before)s.SinnerHpDrops++;
            if(float.IsFinite(own)&&s.WindowOwnHp is{} ownBefore&&own<ownBefore)s.OwnHpDrops++;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_SINNERS_PUNCH",new{actor=a.Handle,life=a.Life,tick,sinner=s.Sinner,attempt=decision.Attempts,
                pressTick=s.PressTick,releaseTick=s.ReleaseTick,requiredHold=s.RequiredHold,holdFor=SinnersMeleeState.HoldFor(s.RequiredHold),
                sinnerHpBefore=s.WindowSinnerHp,sinnerHpAfter=hp,ownHpBefore=s.WindowOwnHp,ownHpAfter=own,meleeType=s.WindowMeleeType,
                trueHold=SinnersTrueHoldEnabled,expectedRetaliation=float.IsFinite(max)?SinnersPolicy.Retaliation(max):(float?)null,
                scope="own-sight HP samples 0.5 s after release plus the native melee attack type seen while holding; not hit attribution or a kill certificate"});
        }
        if(tick>=s.NextReceipt||decision.Action!=SinnersMeleeAction.HoldHeavy&&decision.Reason!=priorReason)
        {
            s.NextReceipt=tick+64;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_SINNERS_OPTION",new{actor=a.Handle,life=a.Life,tick,clock=GameRules.GameClock,selected,sinner=s.Sinner,
                fresh,alive,inRange,threat,requiredHold=s.RequiredHold,holdFor=SinnersMeleeState.HoldFor(s.RequiredHold),distance=float.IsFinite(distance)?(float?)distance:null,sinnerHp=hp,ownHp=own,ownMax=max,decision,
                budget=SinnersPolicy.Assess(hp,SinnersDeliveredDamage(),float.IsFinite(max)?max:null),deliveredDamage=SinnersDeliveredDamage(),damageSource="n8 16:20 base prior",
                trueHold=SinnersTrueHoldEnabled,s.Holds,s.Releases,s.HeavyTypeSeen,s.SinnerHpDrops,s.OwnHpDrops,lastStop=s.State.LastStop,
                scope="offer/selection/punch-cycle intent; heavy type and HP drops are witnesses, not proof of a qualified heavy hit"});
        }
    }
    private static bool TrySinnersFacingTarget(Actor a,out CBaseEntity? target)
    {
        target=null;
        if(!SinnersEnabled||a.Activity!=ActivityKind.TakeSinners||!SinnersHosts.TryGetValue(a,out var s)||s.Life!=a.Life||s.Sinner==0)return false;
        var e=CBaseEntity.FromHandle(s.Sinner);if(e is not{IsValid:true}||e.Schema is not Schema.CNPC_Neutral_SinnersSacrifice)return false;
        target=e;return true;
    }
    // Command transport, beside ApplyRunePlatformCommand. Weapon1 only, one rising edge, one release, at most 1.0 s per window.
    private static void ApplySinnersCommand(Actor a,CCitadelUserCmdPB command,int tick,bool running)
    {
        if(!SinnersEnabled||!SinnersTrueHoldEnabled)return;
        if(PendingSinnersRelease.Remove(a.Handle)&&command.Base is{} dead)
        {
            var pb=dead.ButtonsPb??=new CInButtonStatePB();ulong m=(ulong)InputButton.Weapon1;
            pb.Buttonstate1&=~m;pb.Buttonstate2|=m;pb.Buttonstate3&=~m;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_SINNERS_RELEASE_SENT",new{actor=a.Handle,life=a.Life,tick,reason="PriorLifeOwnedHold",mask=m,
                scope="release state (0,M,0) on the first command after the owning life ended"});
        }
        if(!SinnersHosts.TryGetValue(a,out var s)||s.Life!=a.Life)return;
        if(s.Action!=SinnersMeleeAction.HoldHeavy&&!s.OwnedButton||command.Base is not{} b)return;
        var before=b.ButtonsPb;bool present=before!=null;
        var buttons=b.ButtonsPb??=new CInButtonStatePB();
        bool timedOut=s.OwnedButton&&GlobalVars.CurTime-s.WindowStarted>=SinnersHoldLimitSeconds;
        bool selected=running&&a.Activity==ActivityKind.TakeSinners&&!timedOut&&!a.HotCancelNative&&!a.UtilityGoals.ThreatOverride;
        var melee=RuneHeldButtonPolicy.Compose(s.Owner,a.UtilityGoals.Actor,s.Frame,tick,selected,s.Action==SinnersMeleeAction.HoldHeavy,
            s.OwnedButton,(ulong)InputButton.Weapon1,buttons.Buttonstate1,buttons.Buttonstate2,buttons.Buttonstate3);
        bool was=s.OwnedButton;
        if(melee.Applied)
        {
            buttons.Buttonstate1=melee.Held;buttons.Buttonstate2=melee.Changed;buttons.Buttonstate3=melee.Scroll;
            if(!was&&melee.Owned){s.Window++;s.WindowStarted=GlobalVars.CurTime;s.WindowCommands=0;s.MissingPB=0;s.PressTick=tick;s.ReleaseTick=-1;}
            if(was&&!melee.Owned)s.ReleaseTick=tick;
            s.WindowCommands++;if(!present)s.MissingPB++;
        }
        s.OwnedButton=melee.Owned;
        if(was!=melee.Owned)EvidenceJournalWorker.EnqueueDiagnostic("N5_SINNERS_MELEE_COMMAND",new{actor=a.Handle,life=a.Life,tick,sinner=s.Sinner,melee,
            mask=(ulong)InputButton.Weapon1,window=s.Window,start=s.WindowStarted,end=melee.Owned?(float?)null:GlobalVars.CurTime,commandsWritten=s.WindowCommands,
            missingIncomingPB=s.MissingPB,limitSeconds=SinnersHoldLimitSeconds,timedOut,
            scope="Weapon1 press/hold/release via the PB triple (rune transport); other incoming PB bits preserved when present; not native heavy or hit proof"});
    }
    private static void CloseSinnersWindow(Actor a,SinnersHost s,string reason)
    {
        if(!s.OwnedButton)return;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_SINNERS_WINDOW_CENSORED",new{actor=a.Handle,life=s.Life,currentLife=a.Life,window=s.Window,start=s.WindowStarted,
            censoredAt=GlobalVars.CurTime,reason,commandsWritten=s.WindowCommands,scope="window release not observed; no write to an expired or missing actor"});
        s.OwnedButton=false;
    }
    // Plugin stop: no further command can be written; our PB writes stop, so the next native command carries no owned hold.
    private static void FinishSinnersWindows(){if(SinnersEnabled)foreach(var actor in Actors.Values)if(SinnersHosts.TryGetValue(actor,out var s))CloseSinnersWindow(actor,s,"RunEnd");}
}
