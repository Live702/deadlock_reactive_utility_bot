using Bot.Utility;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
// Option B: our own Restorative Locket cast on the AI-off path (N5_LOCKET_CAST, default OFF). Ordinary player input:
// the owned Locket's own item button (from its actual slot) as a fresh press in our usercmd. No ExecuteAbility, no
// cooldown or stack writes. Outcome receipt ~0.5 s later: cooldown started, stacks spent, HP change.
internal static partial class LeashingNativeController
{
    internal static readonly bool LocketCastEnabled=Environment.GetEnvironmentVariable("N5_LOCKET_CAST")=="1";
    internal const string LocketName="upgrade_restorative_locket";
    private sealed class LocketState{internal uint Life;internal double LastPress=double.NegativeInfinity;internal int Presses;internal (double At,int Hp,int? Stacks,LocketCastPolicy.Reason Why,int Slot)? Pending;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,LocketState> LocketStates=new();

    private static ulong OwnLocketCast(Actor a,CCitadelPlayerPawn pawn)
    {
        if(!LocketCastEnabled||!pawn.IsAlive)return 0;
        var s=LocketStates.GetValue(a,_=>new());if(s.Life!=a.Life){LocketStates.Remove(a);s=new(){Life=a.Life};LocketStates.Add(a,s);}
        CCitadelBaseAbility? locket=null;
        foreach(var x in pawn.AbilityComponent?.Abilities??[])if(x.IsValid&&x.IsItem&&x.AbilityName==LocketName){locket=x;break;}
        double now=GlobalVars.CurTime;
        if(s.Pending is{} p&&now-p.At>=.5)
        {
            int? stacksAfter=locket?.Schema is Schema.CItem_RestorativeLocket l2?l2.m_nNumStacks:null;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_LOCKET_CAST",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,evt="Outcome",reason=p.Why.ToString(),slot=p.Slot,
                hpBefore=p.Hp,hpAfter=pawn.Health,stacksBefore=p.Stacks,stacksAfter,cooldownStarted=locket?.IsOnCooldown,
                scope="0.5 s after our Locket press: cooldown started + stacks spent + HP gained = cast; press alone is input"});
            s.Pending=null;
        }
        if(locket is null)return 0;
        int slot=(int)locket.AbilitySlot;ulong button=LocketCastPolicy.ItemButton(slot);if(button==0)return 0;
        int? stacks=locket.Schema is Schema.CItem_RestorativeLocket l?l.m_nNumStacks:null;
        var m=pawn.ModifierProp;
        bool disabled=m?.HasModifierState(EModifierState.Stunned)==true||m?.HasModifierState(EModifierState.Silenced)==true;
        var why=LocketCastPolicy.Decide(pawn.Health,pawn.GetMaxHealth(),stacks,locket.IsOnCooldown,disabled,now-s.LastPress);
        if(!LocketCastPolicy.Cast(why))return 0;
        s.LastPress=now;s.Presses++;s.Pending=(now,pawn.Health,stacks,why,slot);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_LOCKET_CAST",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,evt="Press",reason=why.ToString(),slot,button,
            hp=pawn.Health,maxHp=pawn.GetMaxHealth(),stacks,presses=s.Presses,scope="our usercmd item-button press for our own Locket"});
        return button;
    }
}
