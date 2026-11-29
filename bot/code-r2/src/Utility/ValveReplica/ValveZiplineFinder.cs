using System.Numerics;
namespace Bot.Utility.ValveReplica;
// D1 hosting (n8 17:58 spec): the RETREAT_ZIPLINE upgrade's node finder and reachability, re-described (no code copied).
//  Finder 0xc3f1b0: over the zipline-node registry keep node team == bot team (team -1 = any); if lane > 0, node lane ==
//    the bot's WORKING lane (bot +0x4990); a lane-active gate (table 0x18435a398 + node byte +0x946 + the pawn's modifier word
//    3; INTERPRETED by n8 and UNREAD here). Pick the NEAREST by 3-D distance (strict <, first in registry order wins ties).
//    n2 18:45: the unread gate makes a FOUND node Unknown in STRICT (the gate can only remove nodes, so "no node" stays decided).
//  Reachability 0x54de00 = GetNearestNav: the node projects onto the nav mesh (NOT a path search). Max distance 10000 u:
//    n8 17:58 spec section 3 ("max distance ... 10000 (zipline and RETURN_IDOL)" at the 0x54de00 call sites). Host: Nav.GetNearestPoint.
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
        if(n is null)return new(null,false,"NoNode");
        return new(n,projects(n.Value.Position),"Node;LaneGateUnread->Unknown");
    }
    // The three spec-2 conditions -> the walk / zipline variant facts (null = Unknown).
    // laneGateRead: false until the lane-active gate is hosted (n2 18:45). Then a FOUND node is Unknown (the gate may exclude it).
    public static (bool? Capability,bool? NodeFound,bool? Reachable) Facts(bool? usable,in ValveZipFinding f,bool laneGateRead=false)
    {
        if(f.Note is "RegistryUnread" or "WorkingLaneUnread")return (usable,null,null);
        if(f.Node is null)return (usable,false,false);                    // no candidate even before the gate: decided
        return laneGateRead?(usable,true,f.Reachable):(usable,null,f.Reachable);
    }
}
