namespace MetaBot.Model;
// Public identity/position + owned remembered destruction only schedule ONE existing query.
// No LOS, health, damageability or native attack permission is produced here.
public static class EndingSightPriority
{
    public const int BlockedProbeRetryTicks=64;
    public static bool ProbeDeferred(int now,int? retryAfter)=>retryAfter is{} until&&now<until;
    public static int? Rank(string? role,bool ownRememberedShrineDestroyed=false,bool currentBlockedProbeBackoff=false)=>currentBlockedProbeBackoff?null:role switch
    {"shrine"=>ownRememberedShrineDestroyed?null:0,"patron"=>1,"barrack"=>2,_=>null};
    public static bool Promote<T>(List<T> candidates,Func<T,int?> priority,Func<T,float> distanceSquared,float range)
    {
        if(!float.IsFinite(range)||range<=0)return false;
        int chosen=-1,bestRank=int.MaxValue;float bestDistance=float.PositiveInfinity;
        for(int i=0;i<candidates.Count;i++)
        {
            var rank=priority(candidates[i]);if(!rank.HasValue)continue;
            float distance=distanceSquared(candidates[i]);
            if(!float.IsFinite(distance)||distance<0||distance>range*range)continue;
            if(rank.Value<bestRank||rank.Value==bestRank&&distance<bestDistance){chosen=i;bestRank=rank.Value;bestDistance=distance;}
        }
        if(chosen<0)return false;var c=candidates[chosen];candidates.RemoveAt(chosen);candidates.Insert(0,c);return true;
    }
}
