using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using Bot.Utility.ValveReplica;

// N5_VALVE_REPLICA_NATIVE_FRONT_DROP (n2 09:29:56): the host trace behind ValveGroundDrop, through the existing Deadworks Trace.TraceShape (no new hook).
// Native mask 0x3011 is used as the interacts-with mask. INTERPRETED, not shown: the collision group (3, as the pick LOS), a zero-radius ray, and no ignored entity
// (native ignores one, not read). A trace that did not run is a miss, so the raised point is kept, as in native.
internal static class NativeFrontDrop
{
    internal const uint Mask=0x3011;
    // Pending: the drops of the think in progress (own front, foe front), taken by the observer row (think thread only).
    static readonly List<ValveGroundDrop.Result> Pending=new();
    internal static int Count{get;private set;}
    internal static Vector3 Drop(Vector3 raised){var r=ValveGroundDrop.Detail(raised,Trace1);if(Pending.Count<8)Pending.Add(r);Count++;return r.Point;}
    // Candidate A: the same drop, but the trace ignores the structure entity at S (the tower the front was built from). INTERPRETED: which entity native ignores is not decoded.
    internal static Vector3 DropIgnoring(Vector3 raised,Vector3? structure)
    {
        var ignore=structure is{} sp?StructureAt(sp):null;
        var r=ValveGroundDrop.Detail(raised,(a,b)=>ignore is null?Trace1(a,b):Trace2(a,b,ignore));
        if(Pending.Count<8)Pending.Add(r);Count++;return r.Point;
    }
    static CBaseEntity? StructureAt(Vector3 p)
    {
        try
        {
            foreach(int category in new[]{NativeCandidateInventory.Guardian})
                foreach(var e in NativeCandidateInventory.For(category).Concat(NativeCandidateInventory.For(NativeCandidateInventory.Trooper).Where(x=>x.Schema is Schema.CNPC_TrooperBoss)))
                    if(e.IsValid&&Vector3.DistanceSquared(e.Position,p)<1f)return e;
        }
        catch(Exception){}
        return null;
    }
    static unsafe ValveGroundDrop.Hit? Trace2(Vector3 start,Vector3 end,CBaseEntity ignore)
    {
        try
        {
            var tr=CGameTrace.Create();tr.Fraction=float.NaN;
            Trace.SimpleTrace(start,end,RayType_t.Line,RnQueryObjectSet.All,(InteractionLayer)Mask,InteractionLayer.None,InteractionLayer.None,(CollisionGroup)3,ref tr,ignore);
            if(float.IsNaN(tr.Fraction)||(tr.StartPos==Vector3.Zero&&tr.EndPos==Vector3.Zero))return null;
            return new ValveGroundDrop.Hit(tr.StartInSolid?1f:tr.Fraction,tr.EndPos){StartInSolid=tr.StartInSolid};
        }
        catch(Exception){return null;}
    }
    internal static object? Take()
    {
        if(Pending.Count==0)return null;
        var o=Pending.Select(r=>new{startZ=r.StartZ,fraction=r.Fraction,startInSolid=r.StartInSolid,endZ=r.EndZ,raisedKept=r.RaisedKept,pointZ=r.Point.Z}).ToArray();
        Pending.Clear();return new{drops=o,total=Count};
    }
    static unsafe ValveGroundDrop.Hit? Trace1(Vector3 start,Vector3 end)
    {
        try
        {
            var filter=new CTraceFilter(false){IterateEntities=true,QueryShapeAttributes=new RnQueryShapeAttr_t{
                InteractsWith=(InteractionLayer)Mask,InteractsExclude=InteractionLayer.None,InteractsAs=InteractionLayer.None,
                CollisionGroup=(CollisionGroup)3,ObjectSetMask=RnQueryObjectSet.All,TargetDetailLayer=0}};
            var ray=new Ray_t();ray.Init(Vector3.Zero,0f);
            var tr=CGameTrace.Create();
            Trace.TraceShape(start,end,ray,filter,ref tr);
            if(tr.StartPos==Vector3.Zero&&tr.EndPos==Vector3.Zero)return null;
            return new ValveGroundDrop.Hit(tr.StartInSolid?1f:tr.Fraction,tr.EndPos){StartInSolid=tr.StartInSolid};
        }
        catch(Exception){return null;}
    }
}
