namespace Bot.Utility;

// A4a (run 95 leash-trace: CatchOwnWave<->Escape driven by the tower-hit retreat memory 2000*exp(-dt/3 s)).
// After a structure hits us, every stand inside THAT structure's range keeps its untanked danger until our
// wave is actually tanking it (>= 3 grounded friendly troopers in range continuously for >= 2 s since the hit),
// not until a timer decays. Developer priors.
public sealed class StructureReentryGate
{
    public const float RangeMargin=100,Cost=30;public const int TankingTroopers=3;public const double TankingSeconds=2,MaximumSeconds=60;
    private sealed class Entry {internal float X,Y,Range;internal double HitAt,TankingSince=double.NaN;}
    private readonly Dictionary<uint,Entry> gates=new();private double last=double.NegativeInfinity;
    public int Count=>gates.Count;
    private void Own(double now){if(now<last)gates.Clear();last=now;}
    public void Hit(uint structure,float x,float y,float range,double now)
    {
        Own(now);if(!float.IsFinite(x)||!float.IsFinite(y)||!float.IsFinite(range)||range<=0||!double.IsFinite(now))return;
        if(!gates.TryGetValue(structure,out var e))gates[structure]=e=new();
        e.X=x;e.Y=y;e.Range=range+RangeMargin;e.HitAt=now;e.TankingSince=double.NaN; // a new hit restarts the tanking proof
    }
    // Returns true when this call cleared the gate.
    public bool Observe(uint structure,int groundedFriendlyTroopersInRange,bool structureAlive,double now)
    {
        Own(now);if(!gates.TryGetValue(structure,out var e))return false;
        if(!structureAlive||now-e.HitAt>=MaximumSeconds){gates.Remove(structure);return true;}
        if(groundedFriendlyTroopersInRange>=TankingTroopers){if(double.IsNaN(e.TankingSince))e.TankingSince=now;}
        else e.TankingSince=double.NaN;
        if(!double.IsNaN(e.TankingSince)&&now-e.TankingSince>=TankingSeconds){gates.Remove(structure);return true;}
        return false;
    }
    public float CostAt(float x,float y)
    {
        foreach(var e in gates.Values){float dx=x-e.X,dy=y-e.Y;if(dx*dx+dy*dy<=e.Range*e.Range)return Cost;}
        return 0;
    }
    public IEnumerable<(uint Structure,float X,float Y,float Range)> Active=>gates.Select(p=>(p.Key,p.Value.X,p.Value.Y,p.Value.Range));
    public void Clear()=>gates.Clear();
}
