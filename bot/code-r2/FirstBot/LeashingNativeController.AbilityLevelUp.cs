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
        internal int NextReceipt;internal uint Life;internal long Requests,Submitted,SubmitRefused,Confirmed,Unconfirmed;
        internal AbilityLevelUpIntent? Pending;internal int PendingPointsBefore,PendingBitsBefore;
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
            var bits=SlotBits(pawn,p.Slot);
            bool debited=facts.UnspentPoints is int now&&s.PendingPointsBefore-now>=p.Cost;
            bool upgraded=bits is int b&&Bot.Utility.AbilityLevelUpPolicy.UpgradesFromBits(b)>Bot.Utility.AbilityLevelUpPolicy.UpgradesFromBits(s.PendingBitsBefore);
            if(debited&&upgraded){s.Confirmed++;s.Pending=null;}
            else if(tick-p.IssuedTick>=32){s.Unconfirmed++;s.SubmissionBudget.Refused(p.Slot,GlobalVars.CurTime);s.Pending=null;} // policy retry is also 32 ticks
            else return;
        }
        var intent=s.Policy.Choose(facts);
        if(intent is null)return;
        s.Requests++;
        var controller=pawn.Controller;
        if(controller is not{IsValid:true}||controller.EntityHandle!=a.Controller||facts.UnspentPoints is not int before||SlotBits(pawn,intent.Slot) is not int bitsBefore){s.SubmitRefused++;return;}
        var command=AbilityLevelUpCommand.ForSlot(intent.Slot);
        if(command==null){s.SubmitRefused++;return;}
        if(!s.SubmissionBudget.TryReserve(intent.Slot,GlobalVars.CurTime))return;
        bool sent=false;
        try{sent=Server.ExecuteCommandAsPlayer(controller.Slot,command);}catch(Exception){}
        if(!sent){s.SubmitRefused++;s.SubmissionBudget.Refused(intent.Slot,GlobalVars.CurTime);return;}
        s.Submitted++;s.Pending=intent;s.PendingPointsBefore=before;s.PendingBitsBefore=bitsBefore;
        }
        finally
        {
            if(tick>=s.NextReceipt)
            {
                s.NextReceipt=tick+64;
                EvidenceJournalWorker.EnqueueDiagnostic("N5_ABILITY_LEVELUP",new{actor=a.Handle,life=a.Life,tick,enabled=AbilityLevelUpEnabled,
                    s.Requests,s.Submitted,s.SubmitRefused,s.Confirmed,s.Unconfirmed,pending=s.Pending,unspentAP=facts.UnspentPoints,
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
