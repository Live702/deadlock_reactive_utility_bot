namespace Bot.Utility;
// N5_BASE_UNDER_ATTACK (n2 10:18 GO; n4 10:17 read of run 125). Our OWN base structure losing HP is on every player's HUD.
// A structure is "under attack" when it lost HP at or above MinimumRate over the last Window seconds; it releases after
// QuietSeconds without loss (the host also requires nothing hostile admitted near it). No enemy position is read.
public sealed class BaseUnderAttack
{
    public const double Window=2,QuietSeconds=4;
    // DISCLOSED developer prior: above one trooper's declared 25 DPS so a single trooper tick does not call the team.
    public const float MinimumRate=40f;
    private readonly Dictionary<uint,List<(double T,float Hp)>> history=new();
    private readonly Dictionary<uint,double> attackedSince=new(),lastLoss=new();
    private double last=double.NegativeInfinity;
    public void Observe(uint structure,float health,double now)
    {
        if(!double.IsFinite(now)||!float.IsFinite(health))return;
        if(now<last){history.Clear();attackedSince.Clear();lastLoss.Clear();}last=now;
        if(!history.TryGetValue(structure,out var h))history[structure]=h=new();
        if(h.Count>0&&health<h[^1].Hp)lastLoss[structure]=now;
        if(h.Count==0||now-h[^1].T>=.2)h.Add((now,health));else h[^1]=(h[^1].T,health);
        while(h.Count>1&&now-h[0].T>Window)h.RemoveAt(0);
        if(Rate(structure)>=MinimumRate&&!attackedSince.ContainsKey(structure))attackedSince[structure]=now;
    }
    public float Rate(uint structure)
    {
        if(!history.TryGetValue(structure,out var h)||h.Count<2)return 0;
        double dt=Math.Max(Window,h[^1].T-h[0].T);return Math.Max(0,(h[0].Hp-h[^1].Hp)/(float)dt); // over the full window: one tick is not a rate
    }
    public bool Attacked(uint structure)=>attackedSince.ContainsKey(structure);
    public double? Since(uint structure)=>attackedSince.TryGetValue(structure,out var s)?s:null;
    // Release: quiet for QuietSeconds and the host saw nothing hostile near it.
    public bool TryRelease(uint structure,double now,bool hostileNear)
    {
        if(!attackedSince.ContainsKey(structure))return false;
        double quiet=lastLoss.TryGetValue(structure,out var l)?now-l:double.PositiveInfinity;
        if(quiet>=QuietSeconds&&!hostileNear){attackedSince.Remove(structure);return true;}
        return false;
    }
    public void Forget(uint structure){attackedSince.Remove(structure);history.Remove(structure);lastLoss.Remove(structure);}
}
