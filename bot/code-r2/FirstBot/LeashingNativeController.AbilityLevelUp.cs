using DeadworksManaged.Api;
using Bot.Contracts;

internal static partial class LeashingNativeController
{
    // Default OFF. ON: the utility picks the slot to upgrade (Afterburn first); the adapter
    // spends real ability points through the pawn's own `upgrade_ability <index>` command
    // (n8 e36e462/d54b82c: index = slot-1; native AP debit checked by the parser).
    // The command route via ExecuteCommandAsPlayer is UNPROVEN live, so every submission is
    // confirmed only by a real AP debit plus an UpgradeBits increase on a later frame.
    internal static readonly bool AbilityLevelUpEnabled=Environment.GetEnvironmentVariable("N5_ABILITY_LEVELUP")=="1";
    private sealed class LevelUpState
    {
        internal readonly Bot.Utility.AbilityLevelUpPolicy Policy=new(new(Enabled:true));
        internal readonly AbilityLevelUpSubmissionBudget SubmissionBudget=new();
        internal AbilityLevelUpRefusal LastRefusal;internal string? LastException;internal string? LastCommand;
        internal uint LastResolvedController;internal int? LastControllerSlot;
        internal int NextReceipt;internal uint Life;internal long Requests,Submitted,SubmitRefused,Confirmed,Unconfirmed;
        internal AbilityLevelUpIntent? Pending;internal int PendingPointsBefore,PendingBitsBefore;
    }
    private static readonly Dictionary<uint,LevelUpState> LevelUps=new();
    private static bool LevelUpRegistryRead;private static bool? LevelUpCommandRegistered;
    private static string? LevelUpRegistryError;
    private static bool? ReadLevelUpCommandRegistration()
    {
        if(LevelUpRegistryRead)return LevelUpCommandRegistered;
        LevelUpRegistryRead=true;
        try{LevelUpCommandRegistered=Server.EnumerateConCommands().Any(c=>c.Name=="upgrade_ability");}
        catch(Exception error){LevelUpRegistryError=error.GetType().Name;}
        return LevelUpCommandRegistered;
    }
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
        var intent=s.Policy.Choose(facts);
        if(intent is null)return;
        s.Requests++;
        var controller=pawn.Controller;
        bool available=controller is{IsValid:true};
        s.LastResolvedController=available?controller!.EntityHandle:0;s.LastControllerSlot=available?controller!.Slot:null;
        int? bits=SlotBits(pawn,intent.Slot);var command=AbilityLevelUpCommand.ForSlot(intent.Slot);s.LastCommand=command;
        bool? registered=ReadLevelUpCommandRegistration();
        var refusal=AbilityLevelUpPreflight.Check(available,available&&controller!.EntityHandle==a.Controller,facts.UnspentPoints,intent.Cost,bits,command,registered);
        if(!s.SubmissionBudget.TryReserve(intent.Slot,GlobalVars.CurTime))return;
        if(refusal!=AbilityLevelUpRefusal.None)
        {
            s.SubmitRefused++;s.LastRefusal=refusal;s.SubmissionBudget.Refused(intent.Slot,GlobalVars.CurTime);return;
        }
        int before=facts.UnspentPoints!.Value,bitsBefore=bits!.Value;
        bool sent=false;s.LastException=null;
        try{sent=Server.ExecuteCommandAsPlayer(controller!.Slot,command!);}
        catch(Exception error){s.LastException=error.GetType().Name;}
        if(!sent)
        {
            s.SubmitRefused++;s.LastRefusal=s.LastException==null?AbilityLevelUpRefusal.NativeDispatchReturnedFalse:AbilityLevelUpRefusal.NativeDispatchException;
            s.SubmissionBudget.Refused(intent.Slot,GlobalVars.CurTime);return;
        }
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
                    commandRegistered=LevelUpCommandRegistered,registrationRead=LevelUpRegistryRead,registrationError=LevelUpRegistryError,pending=s.Pending,unspentAP=facts.UnspentPoints,
                    source="native AP1 and raw UpgradeBits: trained1, tiers2/4/8",confirmation="AP debit + slot tier increase; native autonomous leveling remains a possible cause; global command-to-pawn route unproven"});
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
}
