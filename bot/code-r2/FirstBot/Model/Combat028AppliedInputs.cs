namespace MetaBot.Model;

// Fixed actor-index table. Prepare runs at the planning boundary; Consume runs
// only AFTER the sole writer has copied a fresh scalar intent into a usercmd.
// Numbers below are developer record IDs, never native command/shot IDs.
public sealed class Combat028AppliedInputs
{
    public readonly record struct Receipt(uint Actor,uint Target,int LifeEpoch,long Episode,int DecisionTick,int AppliedTick,long Execution);
    private struct Slot
    {
        public bool Valid,Consumed;public uint Actor,Target;public int LifeEpoch,DecisionTick;public long Episode;
    }
    private readonly Slot[] _slots=new Slot[16384];
    private long _episode,_execution;
    public bool Prepare(uint actor,uint target,int lifeEpoch,int decisionTick,out Receipt context)
    {
        ref var slot=ref _slots[actor&0x3fff];
        bool changed=!slot.Valid || slot.Actor!=actor || slot.Target!=target || slot.LifeEpoch!=lifeEpoch;
        if(changed)slot=new(){Valid=true,Actor=actor,Target=target,LifeEpoch=lifeEpoch,Episode=++_episode,DecisionTick=-1};
        if(slot.DecisionTick!=decisionTick){slot.DecisionTick=decisionTick;slot.Consumed=false;}
        context=new(actor,target,lifeEpoch,slot.Episode,decisionTick,0,0);return changed;
    }
    public bool Consume(uint actor,int decisionTick,int appliedTick,bool attackApplied,out Receipt receipt)
    {
        ref var slot=ref _slots[actor&0x3fff];receipt=default;
        if(!slot.Valid || slot.Actor!=actor || slot.DecisionTick!=decisionTick || appliedTick<decisionTick || slot.Consumed || !attackApplied)return false;
        slot.Consumed=true;receipt=new(actor,slot.Target,slot.LifeEpoch,slot.Episode,decisionTick,appliedTick,++_execution);return true;
    }
    public void Clear()=>Array.Clear(_slots);
}
