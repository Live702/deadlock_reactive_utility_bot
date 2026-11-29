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
public readonly record struct ValveZipNode(uint Id,int Team,int Lane,Vector3 Position)
{
    public bool? DisabledForPlayers{get;init;}   // node byte +0x946 (read raw, version-guarded); null = unread
}
public readonly record struct ValveZipFinding(ValveZipNode? Node,bool? Reachable,string Note);
public static class ValveZiplineFinder
{
    public const float ReachMaxDistance=10000f;   // GetNearestNav max distance at the zipline call site
    // LANE GATE DECODED (n8 18:47): IsLaneActive(lane) = lane <= 0 OR citadel_active_lane == 0 OR lane == citadel_active_lane.
    // A player pawn accepts a node iff (IsLaneActive(node lane) AND node byte +0x946 == 0) OR the pawn has ZiplineIntro (108).
    public static bool? LaneActive(int lane,int? activeLaneConVar)=>lane<=0?true:activeLaneConVar is not{} a?null:a==0||lane==a;
    public static bool? Accepts(in ValveZipNode n,int? activeLaneConVar,bool? zipIntro)
    {
        if(zipIntro==true)return true;
        bool? active=LaneActive(n.Lane,activeLaneConVar);
        bool? gate=active==false||n.DisabledForPlayers==true?false:active is null||n.DisabledForPlayers is null?null:true;
        if(gate==true)return true;
        return zipIntro is null?null:gate;   // the gate fails or is unread and ZiplineIntro is unread -> Unknown
    }
    // The finder WITH the gate: nodes in 3-D distance order; the first ACCEPTED one wins. An Unknown gate on a node nearer than
    // the first accepted one makes the result Unknown (it might have been the pick).
    public static (ValveZipNode? Node,bool Known) NearestGated(IReadOnlyList<ValveZipNode> nodes,Vector3 query,int team,int lane,int? activeLaneConVar,bool? zipIntro)
    {
        var cands=nodes.Select((n,i)=>(n,i)).Where(x=>(team==-1||x.n.Team==team)&&(lane<=0||x.n.Lane==lane))
            .OrderBy(x=>Vector3.DistanceSquared(x.n.Position,query)).ThenBy(x=>x.i);
        foreach(var (n,_) in cands)
        {
            var a=Accepts(n,activeLaneConVar,zipIntro);
            if(a==true)return (n,true);
            if(a is null)return (null,false);
        }
        return (null,true);
    }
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
    // With the decoded lane gate: a decided finding (laneGateRead) or Unknown when the gate is unread on a deciding node.
    public static ValveZipFinding FindGated(IReadOnlyList<ValveZipNode>? nodes,Vector3 pawn,int team,int? lane,int? activeLaneConVar,bool? zipIntro,Func<Vector3,bool?> projects)
    {
        if(nodes is null)return new(null,null,"RegistryUnread");
        if(lane is null)return new(null,null,"WorkingLaneUnread");
        var (n,known)=NearestGated(nodes,pawn,team,lane.Value,activeLaneConVar,zipIntro);
        if(!known)return new(null,null,"LaneGateUnknown");
        if(n is null)return new(null,false,"NoNode");
        return new(n,projects(n.Value.Position),"Node;LaneGate");
    }
    // The three spec-2 conditions -> the walk / zipline variant facts (null = Unknown).
    // laneGateRead: false until the lane-active gate is hosted (n2 18:45). Then a FOUND node is Unknown (the gate may exclude it).
    public static (bool? Capability,bool? NodeFound,bool? Reachable) Facts(bool? usable,in ValveZipFinding f,bool laneGateRead=false)
    {
        if(f.Note is "RegistryUnread" or "WorkingLaneUnread" or "LaneGateUnknown")return (usable,null,null);
        if(f.Note=="Node;LaneGate")return (usable,true,f.Reachable);   // the decoded gate was applied
        if(f.Node is null)return (usable,false,false);                    // no candidate even before the gate: decided
        return laneGateRead?(usable,true,f.Reachable):(usable,null,f.Reachable);
    }
    // ---- Rule 12 ZipFromBase, DECODED (n8 18:19, spec 2026.11.28-18.19_spec_valve-idle-gate-fields-and-zip-from-base.md;
    // 0x81e3f0), on the SAME finder as D1 (n4; one finder, n6's). ----
    // The 30 m enemy radius converted by 0x3d75e0 (~1181 u), 2-D, as in ValveObjectiveData.
    public static float EnemyRadius=>ValveObjectiveData.ZiplineFromBaseEnemyUnits;
    public readonly record struct Rule12(bool? Fires,string Reason,ValveZipNode? Node);
    // 0x81e3f0, all five must hold: (1) InFriendlyBase; (2) NOT F for the bot's lane; (3) no live current enemy within 30 m
    // 2-D; (4) a node from the finder; (5) the node's position with z = the pawn's z projects onto the nav mesh (GetNearestNav,
    // max 10000). Short-circuits in that order, so an Unknown after a decided false does not block the false.
    public static Rule12 ZipFromBase(bool? inFriendlyBase,bool? flagF,Vector3 pawn,bool? enemyAlive,Vector3? enemyPosition,
        IReadOnlyList<ValveZipNode>? registry,int? team,int? lane,Func<Vector3,bool?> projects,int? activeLaneConVar=null,bool? zipIntro=null,bool laneGate=false)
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
        // The finder is 0xc3f1b0 WITH its lane gate (n8 18:47, n6 09af924). laneGate=false keeps the ungated finder only for
        // the pure tests that predate the gate; the host always passes true, so an unread gate is Unknown, never a pass.
        ValveZipNode? found;
        if(laneGate){var (gn,known)=NearestGated(registry,pawn,t,l,activeLaneConVar,zipIntro);if(!known)return new(null,"LaneGateUnknown",null);found=gn;}
        else found=Nearest(registry,pawn,t,l);
        if(found is not{} node)return new(false,"NoZiplineNode",null);
        var p=new Vector3(node.Position.X,node.Position.Y,pawn.Z);
        return projects(p) switch{true=>new(true,"ZipFromBase",node),false=>new(false,"NoNavProjection",node),_=>new(null,"NavProjectionUnknown",node)};
    }
}
