using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Positioning;
using System.Numerics;
using System.Runtime.CompilerServices;

internal static partial class LeashingNativeController
{
    internal static readonly bool RuneOptionEnabled=Environment.GetEnvironmentVariable("N5_PHASE_RUNE")=="1";
    private sealed class RuneHost
    {
        internal uint Life;internal readonly RuneMeleeState[] Sites=[new(),new()];
        internal BotSession Owner;internal EntityRef LeasePickup;internal EntityRef Pickup;internal int Site,Frame=-100,NextReceipt;internal RuneMeleeAction Action;
        internal int NextBuffTick;internal bool OwnedButton;internal long Wins,Holds,Releases,ForceCallbacks,BlockCallbacks;internal int BuffMask;internal string Reason="NoSelection";
    }
    private static readonly ConditionalWeakTable<Actor,RuneHost> Runes=new();
    private static RuneHost RuneFor(Actor a)
    {
        var s=Runes.GetValue(a,_=>new());
        if(s.Life!=a.Life){Runes.Remove(a);s=new(){Life=a.Life};Runes.Add(a,s);}
        return s;
    }
    private static void AddRuneProducerCandidates(Actor a,Vector3 self)
    {
        if(!PhaseGateEnabled||!RuneOptionEnabled||GameRules.GameClock<300)return;
        // Identity discovery only, not pickup availability or hidden position knowledge.
        foreach(var e in NativeCandidateInventory.For(NativeCandidateInventory.Rune).Where(e=>e.IsValid)
            .OrderBy(e=>Vector3.DistanceSquared(self,e.Position)).Take(4))
            if(!a.Candidates.Any(x=>x.EntityHandle==e.EntityHandle))a.Candidates.Add(e);
    }
    private static void CollectRunePhaseCandidates(Actor a,PolicyFrame frame,PhaseGateDecision gate)
    {
        if(!RuneOptionEnabled||!gate.CanOffer(PhaseOption.Rune)||a.PhaseObservation is not{} phase
            ||!a.Scene.Health.TryValue(out float hp)||!a.Scene.MaximumHealth.TryValue(out float max))return;
        var s=RuneFor(a);RuneDecision best=default;float bestHazard=0;
        var troops=WaveFrontDefinition.Grounded(LanePositioning.Troops(frame),ApprovedGroundMovement.ClassifierReference).ToArray();
        foreach(var e in frame.AdmittedEntities.Where(e=>e.Kind=="RunePickup"&&e.Fields.HasFlag(PolicyField.RuneAvailability)
            &&e.Fields.HasFlag(PolicyField.SelfLineOfFire)&&e.SelfLineOfFire&&e.Observer==a.Handle))
        {
            int site=Vector3.DistanceSquared(e.Position,NativeRuneFacts.Sites[0].Position)<=Vector3.DistanceSquared(e.Position,NativeRuneFacts.Sites[1].Position)?0:1;
            if(Vector3.Distance(e.Position,NativeRuneFacts.Sites[site].Position)>200)continue;
            var target=new EntityRef(new(e.Handle),new(1),a.UtilityMatch);
            if(!s.Sites[site].CanOffer(a.UtilityGoals.Actor,target,frame.Time))continue;
            float? lag=null;
            if(LaneGeometryCatalog.Current.TryGetValue(a.Lane,out var path))
            {
                var wave=troops.Where(t=>t.Team==a.Team&&t.Lane==a.Lane).Select(t=>path.ProjectXY(t.Position,a.Team).Progress).ToArray();
                // A distant wave's projected progress is not cover at an off-lane site.
                bool waveNearby=troops.Any(t=>t.Team==a.Team&&t.Lane==a.Lane&&Vector3.Distance(t.Position,e.Position)<=1200);
                if(wave.Length>0&&waveNearby)lag=wave.Max()-path.ProjectXY(e.Position,a.Team).Progress;
            }
            var allies=frame.AdmittedEntities.Where(x=>x.Kind=="AlliedHero"&&x.Team==a.Team&&x.Alive==true).ToArray();
            float? ally=allies.Length==0?null:allies.Min(x=>Vector3.Distance(x.Position,e.Position));
            bool threat=frame.AdmittedEntities.Any(x=>x.Kind=="EnemyHero"&&x.Alive==true&&Vector3.Distance(x.Position,e.Position)<1000);
            var safety=PhaseSafeArea.Assess(new(lag,ally,null,threat,null));
            var field=MetaBot.Decision.Assessments.Fields.At(e.Position,a.Team,
                System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
            float? damage=field.UnknownThreats==0&&field.ExpectedDamage.TryValue(out float expected)?Math.Max(0,expected):null;
            // Nearby catchable enemy wave is an explicit competing opportunity, never a phase exclusion.
            float waveCost=troops.Any(t=>t.Team!=a.Team&&t.Lane==a.Lane&&Vector3.Distance(t.Position,frame.Self.Position)<1800)?5:0;
            var pickup=new RunePickupObservation(target,site,World(e.Position),true,e.Rune?.Active,e.Rune?.Interactive);
            var choice=RunePolicy.Choose(true,new(phase.Envelope,true,GameRules.GameClock,World(frame.Self.Position),hp,max,
                safety.State,waveCost,damage,new([pickup])));
            float hazard=ScoreStructurePoint(a,frame.Self.Position,e.Position).Total+HotStoveCost.At(frame.Self.Position,e.Position,a.HotView,a.HotProfile);
            choice=choice with{Score=choice.Score-hazard};
            if(choice.Offer&&(!best.Offer||choice.Score>best.Score)){best=choice;bestHazard=hazard;}
        }
        bool offered=false;
        if(best.Offer)
        {
            // One additional rune snap per planning actor. Other producers retain their own bounds.
            a.Snaps++;var ground=Nav.GetNearestPoint(Vector(best.Destination),maxDistance:100,hull:0);
            if(ground is{} p&&PositionEstimate.Finite(p)&&Vector3.Distance(p,Vector(best.Destination))<=100)
            {
                var point=new PositionChoice(true,0,PositionEstimate.From(p,SourceId.NativeRouteSample,estimated:true),Estimate.From(best.Score,SourceId.Utility),false,EstimateStatus.Estimated);
                var selected=best;
                offered=OfferPhasePlan(a,new(PhaseOption.Rune,ActivityKind.TakeRune,point,0,false,best.Score,best.Reason,best.Site+1),()=>
                {
                    if(s.Pickup!=selected.Pickup&&CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle) is{IsValid:true} own)
                    {s.BuffMask=OwnRuneBuffs(own);s.NextBuffTick=GlobalVars.TickCount+16;}
                    if(s.Pickup!=selected.Pickup)
                        EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_SELECTED",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,
                            pickup=selected.Pickup,site=selected.Site,selected.Score,selected.Reason,scope="winning utility callback; not input, hit or collection proof"});
                    s.Wins++;s.Pickup=selected.Pickup;s.Site=selected.Site;
                    s.Sites[s.Site].Selected(a.UtilityGoals.Actor,s.Pickup,frame.Time);
                });
            }
        }
        if(GlobalVars.TickCount>=s.NextReceipt)
        {
            s.NextReceipt=GlobalVars.TickCount+64;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_OPTION",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,clock=GameRules.GameClock,
                phase=gate.Phase.ToString(),offered,choice=best,hazard=bestHazard,activity=a.Activity.ToString(),s.Wins,s.Holds,s.Releases,s.ForceCallbacks,s.BlockCallbacks,s.Reason,
                snapBudget=1,scope="ALWAYS from300s in every phase, current OWN sight active+interactive only; utility offer is not win, heavy hit or collection"});
        }
    }
    private static int OwnRuneBuffs(CCitadelPlayerPawn pawn)
    {
        int result=0;for(int i=0;i<NativeRuneFacts.Pickups.Length;i++)
            if(pawn.ModifierProp?.HasModifier(NativeRuneFacts.Pickups[i])==true)result|=1<<i;
        return result;
    }
    private static void PlanRuneMelee(Actor a,CCitadelPlayerPawn pawn)
    {
        if(!RuneOptionEnabled)return;
        var s=RuneFor(a);int tick=GlobalVars.TickCount;bool selected=a.Activity==ActivityKind.TakeRune&&s.Pickup.Id.Value!=0;
        if(!selected&&s.Pickup.Id.Value==0){s.Frame=tick;s.Action=RuneMeleeAction.None;return;}
        bool own=false;bool? active=null,interactive=null;bool radius=false,facing=false;
        if(selected&&CBaseEntity.FromHandle((uint)s.Pickup.Id.Value) is{IsValid:true} pickup)
        {
            var frame=PolicyPerception.Capture(pawn,[pickup],"rune-observation");
            var seen=frame.AdmittedEntities.FirstOrDefault(x=>x.Handle==pickup.EntityHandle&&x.Fields.HasFlag(PolicyField.RuneAvailability)
                &&x.Fields.HasFlag(PolicyField.SelfLineOfFire)&&x.SelfLineOfFire&&x.Observer==a.Handle);
            if(seen!=null&&PolicyPerception.Use(frame,"rune-observation",seen.Handle))
            {
                own=true;active=seen.Rune?.Active;interactive=seen.Rune?.Interactive;
                radius=Vector3.Distance(pawn.Position,seen.Position)<=85;
                var delta=seen.Position-pawn.EyePosition;
                float yaw=MathF.Atan2(delta.Y,delta.X)*180/MathF.PI;
                float yawError=MathF.Abs(MathF.IEEERemainder(yaw-pawn.EyeAngles.Y,360));
                float pitch=-MathF.Atan2(delta.Z,new Vector2(delta.X,delta.Y).Length())*180/MathF.PI;
                facing=float.IsFinite(yawError)&&yawError<=30&&MathF.Abs(pitch-pawn.EyeAngles.X)<=35;
            }
        }
        var melee=NativeTargetFacts.Melee(pawn);
        bool? ready=melee is{IsValid:true}?!melee.IsOnCooldown&&!melee.IsChanneling:null;
        var decision=s.Sites[s.Site].Tick(new(a.UtilityGoals.Actor,tick,GlobalVars.CurTime,s.Pickup,selected,own,active,interactive,radius,facing,NativeTargetFacts.NativePunchBindingKnown(pawn),ready));
        s.Owner=a.UtilityGoals.Actor;s.LeasePickup=s.Pickup;s.Frame=tick;s.Action=decision.Action;s.Reason=decision.Reason;
        if(decision.Action==RuneMeleeAction.HoldHeavy)s.Holds++;
        if(decision.Action==RuneMeleeAction.Release)s.Releases++;
        int gained=0;
        if(selected&&tick>=s.NextBuffTick)
        {s.NextBuffTick=tick+16;int buffs=OwnRuneBuffs(pawn);gained=buffs&~s.BuffMask;s.BuffMask=buffs;}
        if(selected&&decision.Attempts>0&&gained!=0)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_OWN_BUFF_GAIN",new{actor=a.Handle,life=a.Life,tick,pickup=s.Pickup,site=s.Site,gained,
                attempts=decision.Attempts,scope="new OWN exact subclass modifier presence during selected attempted trip; no qualified-hit join, refresh detection or collection certificate"});
        if(selected&&(tick%64==0||decision.Action==RuneMeleeAction.Release))
            EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_MELEE",new{actor=a.Handle,life=a.Life,tick,pickup=s.Pickup,site=s.Site,own,active,interactive,radius,facing,ready,
                observedAttackType=(melee?.Schema as Schema.CCitadel_Ability_HoldMelee)?.m_eCurrentAttackType.ToString(),
                observedAttackState=(melee?.Schema as Schema.CCitadel_Ability_HoldMelee)?.m_eCurrentAttackState.ToString(),decision,
                scope="Weapon1 ordinary input .8s heavy candidate /1.2s recovery; max3 attempts/20s per site generation+life; no hit or collection credited"});
    }
    internal static void ObserveRunePickupEvent(CCitadelPlayerPawn pawn,string item)
    {
        if(!RuneOptionEnabled||!Actors.TryGetValue(pawn.EntityHandle,out var a)||!Runes.TryGetValue(a,out var s)
            ||s.Life!=a.Life||s.Pickup.Id.Value==0||s.Sites[s.Site].Attempts==0||a.Activity!=ActivityKind.TakeRune)return;
        bool close=Vector3.Distance(pawn.Position,NativeRuneFacts.Sites[s.Site].Position)<=200;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_PICKUP_EVENT",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,
            item,pickup=s.Pickup,site=s.Site,close,
            scope="native item_pickup exact rune subclass for current owned actor/trip; event lacks pickup handle, not an independently joined heavy-hit certificate"});
    }
    internal static void ApplyRuneMeleePort(AbilityAttemptEvent e)
    {
        if(!RuneOptionEnabled)return;
        var c=e.Controller;if(c is not{IsValid:true}||!Controllers.TryGetValue(c.EntityHandle,out var seat))return;
        var pawn=c.GetHeroPawn();if(pawn is not{IsValid:true,IsAlive:true}||!Actors.TryGetValue(pawn.EntityHandle,out var a)
            ||a.Controller!=c.EntityHandle||a.Life!=seat.Life)return;
        var s=RuneFor(a);
        var masks=RuneButtonDelivery.Compose(s.Owner,a.UtilityGoals.Actor,s.Frame,GlobalVars.TickCount,
            a.Activity==ActivityKind.TakeRune&&s.LeasePickup==s.Pickup,s.Action,s.OwnedButton);
        bool wasOwned=s.OwnedButton;
        if(masks.Force!=0){e.Force((InputButton)masks.Force);s.OwnedButton=true;s.ForceCallbacks++;}
        if(masks.Block!=0){e.Block((InputButton)masks.Block);s.OwnedButton=false;s.BlockCallbacks++;}
        if(masks.Force!=0&&!wasOwned||masks.Block!=0&&wasOwned)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_INPUT",new{actor=a.Handle,life=a.Life,frame=s.Frame,commandTick=GlobalVars.TickCount,
                pickup=s.Pickup,site=s.Site,masks.Block,masks.Force,s.ForceCallbacks,s.BlockCallbacks,
                scope="pre-AbilityThink Force/Block request returned; not proof of heavy strike, pickup damage or grant"});
    }
}
