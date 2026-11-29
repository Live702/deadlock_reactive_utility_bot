using System.Numerics;
namespace Bot.Utility.ValveReplica;
// Rule 13 RETURN_IDOL, hosted EXACTLY (n8 I-3 correction, 0x81e200): the pawn holds the idol (HOLDING_IDOL 155); walk the
// return sites skipping DISABLED ones; keep the NEAREST to the pawn (0xe31b00; strictly smaller replaces, so ties keep the
// earlier entry); run ONE reachability test (GetNearestNav, limit 10000) on that site's origin with z + 32. If it fails the
// rule is FALSE - no fallback to the next site. The 0xe31b00 metric (2-D / 3-D) is not stated: the nearest site is decided
// only when both metrics pick the same one (else Unknown). An unread disabled flag on a nearer site -> Unknown.
public readonly record struct ValveReturnSite(uint Id,Vector3 Origin,bool? Disabled);
public static class ValveReturnIdol
{
    public const float SiteZOffset=32f;
    static (ValveReturnSite? Site,bool Known) Nearest(IReadOnlyList<ValveReturnSite> sites,Vector3 pawn,bool threeD)
    {
        foreach(var s in sites.Select((s,i)=>(s,i)).OrderBy(x=>{var d=x.s.Origin-pawn;if(!threeD)d.Z=0;return d.LengthSquared();}).ThenBy(x=>x.i))
        {
            if(s.s.Disabled==false)return (s.s,true);
            if(s.s.Disabled is null)return (null,false);   // might be the enabled nearest
        }
        return (null,true);
    }
    public static bool? Decide(bool? holdingIdol,IReadOnlyList<ValveReturnSite>? sites,Vector3 pawn,Func<Vector3,bool?> projects)
    {
        if(holdingIdol is null)return null;
        if(holdingIdol==false)return false;
        if(sites is null)return null;
        var a=Nearest(sites,pawn,true);var b=Nearest(sites,pawn,false);
        if(!a.Known||!b.Known)return null;
        if(a.Site is null&&b.Site is null)return false;                      // no enabled site
        if(a.Site?.Id!=b.Site?.Id)return null;                               // the metric decides which site: Unknown
        var t=a.Site!.Value.Origin+new Vector3(0,0,SiteZOffset);
        return projects(t);                                                  // ONE test, no fallback
    }
}
