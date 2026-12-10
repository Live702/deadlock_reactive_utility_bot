using DeadworksManaged.Api;
using Bot.Contracts;
using MetaBot.Decision.Selection;

internal static partial class LeashingNativeController
{
    // Default OFF. ON: the utility picks the slot to upgrade (Afterburn first); the adapter
    // spends real ability points through ordinary INPUT (n8 05.42): free-cursor mode on the bot's own
    // usercmd plus one forced press of the chosen ability button (AbilityLevelUpInputRoute schedule).
    // The `upgrade_ability` console route is DEAD on 6875 (unregistered) and is no longer used.
    // The input route is static-supported and UNPROVEN live, so every attempt is confirmed only by a
    // real AP debit plus a purchased-bit (UpgradeBits tier) increase within 32 ticks.
    internal static readonly bool AbilityLevelUpEnabled=Environment.GetEnvironmentVariable("N5_ABILITY_LEVELUP")=="1"&&!MetaBot.ReplicaDisable.Abilities;
    private sealed class LevelUpState
    {
        internal readonly Bot.Utility.AbilityLevelUpPolicy Policy=new(new(Enabled:true));
        internal readonly AbilityLevelUpSubmissionBudget SubmissionBudget=new();
        internal AbilityLevelUpRefusal LastRefusal;internal string? LastException;internal string? LastCommand;
        internal uint LastResolvedController;internal int? LastControllerSlot;
        internal int NextReceipt;internal uint Life;internal long Requests,Submitted,SubmitRefused,Confirmed,Unconfirmed,DeferredUnsafe;internal string? LastDeferral;
        internal AbilityLevelUpIntent? Pending;internal int PendingPointsBefore,PendingBitsBefore;
        internal int ArmTick=-1,ArmSlot;internal bool PressDelivered;internal long CursorCommands,ForcedPresses;
    }
    private static readonly Dictionary<uint,LevelUpState> LevelUps=new();
    private static readonly EAbilitySlot[] LevelUpSlots=[EAbilitySlot.Signature1,EAbilitySlot.Signature2,EAbilitySlot.Signature3,EAbilitySlot.Signature4];

    private static void PlanLevelUp(Actor a,CCitadelPlayerPawn pawn)
    {
        if(!AbilityLevelUpEnabled)return;
        if(!LevelUps.TryGetValue(a.Handle,out var s)||s.Life!=a.Life)LevelUps[a.Handle]=s=new(){Life=a.Life};
        int tick=GlobalVars.TickCount;
        var facts=ReadLevelUpFacts(pawn,tick);
        try
        {
        if(s.Pending is{} p)
        {
            var confirmationBits=SlotBits(pawn,p.Slot);
            bool debited=facts.UnspentPoints is int now&&s.PendingPointsBefore-now>=p.Cost;
            bool upgraded=confirmationBits is int b&&Bot.Utility.AbilityLevelUpPolicy.UpgradesFromBits(b)>Bot.Utility.AbilityLevelUpPolicy.UpgradesFromBits(s.PendingBitsBefore);
            if(debited&&upgraded){s.Confirmed++;s.LastRefusal=AbilityLevelUpRefusal.None;s.Pending=null;}
            else if(tick-p.IssuedTick>=32){s.Unconfirmed++;s.LastRefusal=AbilityLevelUpRefusal.UnconfirmedStateDelta;s.SubmissionBudget.Refused(p.Slot,GlobalVars.CurTime);s.Pending=null;} // Confirmation timeout is separate from the 2s submit floor and 10s refusal cooldown.
            else return;
        }
        bool focusedHero=false;foreach(var t in a.Scene.Targets)if(t.Handle==a.Focus&&t.Alive&&t.Class==MetaBot.Decision.Activities.LeashTargetClass.Hero){focusedHero=true;break;}
        bool heroFight=a.Activity is ActivityKind.FightHero or ActivityKind.Gank||focusedHero||
            a.Admitted.TryGetValue(a.Focus,out var focus)&&focus.Kind=="EnemyHero"&&focus.Alive==true;
        if(!AbilityLevelUpInputRoute.CanArm(a.HotView.Active,a.Activity==ActivityKind.RetreatHeal,heroFight,a.Activity==ActivityKind.MidBoss))
        {s.DeferredUnsafe++;s.LastDeferral=a.HotView.Active?"HotStove":a.Activity==ActivityKind.RetreatHeal?"Retreat":heroFight?"ActiveHeroFight":"PrimaryOnlyMidBoss";return;}
        s.LastDeferral=null;
        var intent=s.Policy.Choose(facts);
        if(intent is null)return;
        s.Requests++;
        var controller=pawn.Controller;
        bool available=controller is{IsValid:true};
        s.LastResolvedController=available?controller!.EntityHandle:0;s.LastControllerSlot=available?controller!.Slot:null;
        int? bits=SlotBits(pawn,intent.Slot);ulong button=AbilityLevelUpInputRoute.ButtonForSlot(intent.Slot);
        s.LastCommand=button==0?null:$"input:freecursor+press 0x{button:X}";
        var refusal=AbilityLevelUpPreflight.Check(available,available&&controller!.EntityHandle==a.Controller,facts.UnspentPoints,intent.Cost,bits,s.LastCommand,registered:null);
        if(!s.SubmissionBudget.TryReserve(intent.Slot,GlobalVars.CurTime))return;
        if(refusal!=AbilityLevelUpRefusal.None)
        {
            s.SubmitRefused++;s.LastRefusal=refusal;s.SubmissionBudget.Refused(intent.Slot,GlobalVars.CurTime);return;
        }
        int before=facts.UnspentPoints!.Value,bitsBefore=bits!.Value;
        s.LastException=null;s.ArmTick=tick+1;s.ArmSlot=intent.Slot;s.PressDelivered=false; // the next command carries the schedule
        s.LastRefusal=AbilityLevelUpRefusal.None;
        s.Submitted++;s.Pending=intent;s.PendingPointsBefore=before;s.PendingBitsBefore=bitsBefore;
        }
        finally
        {
            if(tick>=s.NextReceipt)
            {
                s.NextReceipt=tick+64;
                EvidenceJournalWorker.EnqueueDiagnostic("N5_ABILITY_LEVELUP",new{actor=a.Handle,life=a.Life,tick,enabled=AbilityLevelUpEnabled,
                    s.Requests,s.Submitted,s.SubmitRefused,s.Confirmed,s.Unconfirmed,refusalReason=s.LastRefusal.ToString(),
                    s.LastException,s.LastCommand,expectedController=a.Controller,resolvedController=s.LastResolvedController,controllerSlot=s.LastControllerSlot,
                    route="input: UsingFreeCursor + forced ability press",armTick=s.ArmTick,armSlot=s.ArmSlot,s.CursorCommands,s.ForcedPresses,s.DeferredUnsafe,s.LastDeferral,order="3(Afterburn),1,2,4",pending=s.Pending,unspentAP=facts.UnspentPoints,
                    source="native AP1 and raw UpgradeBits: trained1, tiers2/4/8",confirmation="AP debit + slot tier increase within 32 ticks; native autonomous leveling remains a possible cause; input route static-supported, live unproven; a submission is not an upgrade"});
            }
        }
    }

    private static int? SlotBits(CCitadelPlayerPawn pawn,int slot)
    {
        var ability=slot is >=1 and <=4?pawn.AbilityComponent?.GetAbilityBySlot(LevelUpSlots[slot-1]):null;
        return ability is{IsValid:true,IsUnlocked:true}?ability.UpgradeBits:null;
    }

    // Read-only facts: real AP (currency 1, not the unlock currency 2) and per-slot upgrades.
    // A locked (untrained) slot is Unknown, so AP is never spent past an untrained priority slot.
    private static AbilityLevelUpObservation ReadLevelUpFacts(CCitadelPlayerPawn pawn,int tick)
    {
        if(!pawn.IsValid||!pawn.IsAlive)return new(tick,null,[]);
        int? points;try{points=pawn.GetCurrency(ECurrencyType.EAbilityPoints);}catch(Exception){points=null;}
        var slots=new List<AbilitySlotUpgrade>(4);
        for(int slot=1;slot<=4;slot++)
        {
            var bits=SlotBits(pawn,slot);
            slots.Add(new(slot,bits is int b?Bot.Utility.AbilityLevelUpPolicy.UpgradesFromBits(b):null,bits is null?null:Bot.Utility.AbilityLevelUpPolicy.MaximumUpgrades));
        }
        return new(tick,points,slots);
    }

    private static LevelUpState? ArmedLevelUp(uint actor,int tick)
        =>AbilityLevelUpEnabled&&LevelUps.TryGetValue(actor,out var s)&&Actors.TryGetValue(actor,out var a)&&s.Life==a.Life
            &&AbilityLevelUpInputRoute.InWindow(s.ArmTick,tick)?s:null;
    internal static bool LevelUpInputWindow(uint actor,int tick)=>ArmedLevelUp(actor,tick) is not null;
    // ProcessUsercmds (native-aim path): free-cursor ON for the latch+press ticks, explicit OFF for the release ticks.
    internal static void ApplyLevelUpCursor(uint actor,CCitadelUserCmdPB command)
    {
        int tick=GlobalVars.TickCount;
        if(ArmedLevelUp(actor,tick) is not{} s||AbilityLevelUpInputRoute.FreeCursor(s.ArmTick,tick) is not bool on)return;
        command.UsingFreeCursor=on;s.CursorCommands++;
    }
    // Pre-AbilityThink: block every other signature press in the window; force the chosen one once.
    internal static void ApplyLevelUpButtons(AbilityAttemptEvent e)
    {
        if(!AbilityLevelUpEnabled)return;
        var controller=e.Controller;
        if(controller is not{IsValid:true}||!Controllers.TryGetValue(controller.EntityHandle,out var seat))return;
        var pawn=controller.GetHeroPawn();
        if(pawn is not{IsValid:true,IsAlive:true}||!Actors.TryGetValue(pawn.EntityHandle,out var a)
            ||a.Controller!=controller.EntityHandle||a.Life!=seat.Life)return;
        int tick=GlobalVars.TickCount;
        if(ArmedLevelUp(a.Handle,tick) is not{} s)return;
        var (block,force)=AbilityLevelUpInputRoute.Buttons(s.ArmSlot,s.ArmTick,tick,s.PressDelivered);
        if(block!=0)e.Block((InputButton)block);
        if(force!=0){s.PressDelivered=true;e.Force((InputButton)force);s.ForcedPresses++;}
    }
}
