using System.Numerics;
namespace Bot.Utility.ValveReplica;
// D1 hosting (n8 17:58 spec): the RETREAT_ZIPLINE upgrade's node finder and reachability, re-described (no code copied).
//  Finder 0xc3f1b0: over the zipline-node registry keep node team == bot team (team -1 = any); if lane > 0, node lane ==
//    the bot's WORKING lane (bot +0x4990); a lane-active gate (INTERPRETED: "zipline enabled for this lane"; hosted as
//    passing and tagged). Pick the NEAREST by 3-D distance (strict <, so the first in registry order wins ties).
//  Reachability 0x54de00 = GetNearestNav: the node projects onto the nav mesh within 10000 u (NOT a path search). The
//    host supplies the projection test (Nav.GetNearestPoint).
// Upgrade (spec 2 step 5) = capability (the zipline ability's usable state, n2 17:48) AND a node AND it projects.
public readonly record struct ValveZipNode(uint Id,int Team,int Lane,Vector3 Position);
public readonly record struct ValveZipFinding(ValveZipNode? Node,bool? Reachable,string Note);
public static class ValveZiplineFinder
{
    public const float ReachMaxDistance=10000f;   // GetNearestNav max distance at the zipline call site
    public static ValveZipNode? Nearest(IReadOnlyList<ValveZipNode> nodes,Vector3 query,int team,int lane)
    {
        ValveZipNode? best=null;float bd=float.MaxValue;
        foreach(var n in nodes)
        {
            if(team!=-1&&n.Team!=team)continue;
            if(lane>0&&n.Lane!=lane)continue;
            float d=Vector3.DistanceSquared(n.Position,query);
            if(d<bd){bd=d;best=n;}          // strict <: ties keep the first (registry order)
        }
        return best;
    }
    // nodes null = the registry was not read (Unknown). lane null = the working lane is unread (Unknown).
    public static ValveZipFinding Find(IReadOnlyList<ValveZipNode>? nodes,Vector3 pawn,int team,int? lane,Func<Vector3,bool?> projects)
    {
        if(nodes is null)return new(null,null,"RegistryUnread");
        if(lane is null)return new(null,null,"WorkingLaneUnread");
        var n=Nearest(nodes,pawn,team,lane.Value);
        if(n is null)return new(null,false,"NoNode;LaneGateINTERPRETED:pass");
        return new(n,projects(n.Value.Position),"Node;LaneGateINTERPRETED:pass");
    }
    // The three spec-2 conditions -> the walk / zipline variant facts (null = Unknown).
    public static (bool? Capability,bool? NodeFound,bool? Reachable) Facts(bool? usable,in ValveZipFinding f)
        =>(usable,f.Note is "RegistryUnread" or "WorkingLaneUnread"?null:f.Node is not null,f.Node is null?(f.Note.StartsWith("NoNode")?false:null):f.Reachable);
}
