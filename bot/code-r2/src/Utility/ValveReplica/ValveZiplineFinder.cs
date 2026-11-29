using System.Numerics;
namespace Bot.Utility.ValveReplica;
// Rule 12 ZipFromBase, DECODED (n8 18:19, spec 2026.11.28-18.19_spec_valve-idle-gate-fields-and-zip-from-base.md; 0x81e3f0)
// with the zipline node finder (n8 17:58, spec 2026.11.28-17.58_spec_valve-zipline-finder-and-reachability.md; 6882 0xc3f1a0,
// 6883 0xc3f1b0). Pure; the host supplies the node table [PUBLIC], InFriendlyBase [SELF], flag F [TEAM], Valve's current
// enemy [SEEN] and the nav projection. Any input the host cannot supply is null and the rule is UNKNOWN (fail closed).
public readonly record struct ValveZiplineNode(uint Handle,int Team,int Lane,Vector3 Position);
public static class ValveZiplineFinder
{
    // Finder 0xc3f1b0: over the registry, keep node team == the bot's team (-1 = any) and, if lane > 0, node lane == the
    // bot's lane (+0x4990); pick the NEAREST by 3-D distance squared, strict < (ties keep the first in registry order).
    // The lane-active gate (table 0x18435a398 / +0x946 / modifier word 3) is INTERPRETED in n8's 17:58 file and not part of
    // the 18:19 rule-12 condition list; it is not applied here.
    public static ValveZiplineNode? Nearest(IReadOnlyList<ValveZiplineNode> registry,Vector3 query,int team,int lane)
    {
        ValveZiplineNode? best=null;float bd=float.PositiveInfinity;
        foreach(var n in registry)
        {
            if(team!=-1&&n.Team!=team)continue;
            if(lane>0&&n.Lane!=lane)continue;
            float d=Vector3.DistanceSquared(n.Position,query);
            if(d<bd){bd=d;best=n;}
        }
        return best;
    }
    // The 30 m enemy radius converted by 0x3d75e0 (~1181 u), 2-D, as in ValveObjectiveData.
    public static float EnemyRadius=>ValveObjectiveData.ZiplineFromBaseEnemyUnits;
    public readonly record struct Rule12(bool? Fires,string Reason,ValveZiplineNode? Node);
    // 0x81e3f0, all five must hold: (1) InFriendlyBase; (2) NOT F for the bot's lane; (3) no live current enemy within 30 m
    // 2-D; (4) a node from the finder; (5) the node's position with z = the pawn's z projects onto the nav mesh (GetNearestNav,
    // max 10000). Short-circuits in that order, so an Unknown after a decided false does not block the false.
    public static Rule12 ZipFromBase(bool? inFriendlyBase,bool? flagF,Vector3 pawn,bool? enemyAlive,Vector3? enemyPosition,
        IReadOnlyList<ValveZiplineNode>? registry,int? team,int? lane,Func<Vector3,bool?> projects)
    {
        if(inFriendlyBase is not{} fb)return new(null,"InFriendlyBaseUnknown",null);
        if(!fb)return new(false,"NotInFriendlyBase",null);
        if(flagF is not{} f)return new(null,"FlagFUnknown",null);
        if(f)return new(false,"FlagF",null);
        if(enemyAlive is null)return new(null,"EnemyUnknown",null);
        if(enemyAlive==true)
        {
            if(enemyPosition is not{} ep)return new(null,"EnemyPositionUnknown",null);
            float dx=ep.X-pawn.X,dy=ep.Y-pawn.Y;if(MathF.Sqrt(dx*dx+dy*dy)<EnemyRadius)return new(false,"EnemyWithin30m",null);
        }
        if(registry is null||team is not{} t||lane is not{} l)return new(null,"ZiplineNodesOrLaneUnknown",null);
        if(Nearest(registry,pawn,t,l) is not{} node)return new(false,"NoZiplineNode",null);
        var p=new Vector3(node.Position.X,node.Position.Y,pawn.Z);
        return projects(p) switch{true=>new(true,"ZipFromBase",node),false=>new(false,"NoNavProjection",node),_=>new(null,"NavProjectionUnknown",node)};
    }
}
