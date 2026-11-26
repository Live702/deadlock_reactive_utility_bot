using System.Numerics;
using System.Reflection;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Decision;
using MetaBot.Decision.Positioning;
using MetaBot.Model;
internal static partial class LeashingNativeController
{
    // Immutable public geometry only. No entity handles, health or observer leases in this cache.
    private static readonly Lazy<Dictionary<Vector3,FriendlyFootprint>> FriendlyPublicGeometry=new(()=>
    {
        using var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.FriendlyStructureGeometry")??throw new InvalidOperationException("public clearance geometry missing");
        using var doc=JsonDocument.Parse(stream);var root=doc.RootElement;
        if(root.GetProperty("map").GetString()!="dl_midtown")throw new InvalidOperationException("clearance map mismatch");
        Vector3 V(JsonElement v)=>new(v.GetProperty("x").GetSingle(),v.GetProperty("y").GetSingle(),v.GetProperty("z").GetSingle());
        var result=new Dictionary<Vector3,FriendlyFootprint>();
        foreach(var b in root.GetProperty("bounds").EnumerateArray())
        {
            var point=V(b.GetProperty("origin"));
            if(result.Count>=64||!result.TryAdd(point,new(0,point,V(b.GetProperty("min")),V(b.GetProperty("max")),V(b.GetProperty("rotation")),b.GetProperty("AbsoluteScale").GetSingle())))throw new InvalidOperationException("public clearance catalogue invalid");
        }
        return result;
    });
    private static void RefreshFriendlyClearance(Actor a,PolicyFrame frame,CCitadelPlayerPawn pawn)
    {
        a.FriendlySolids.Clear();a.ClearanceBody=default;a.ClearanceCaptureTick=GlobalVars.TickCount;
        if(!PositionValueEnabled(a)||!a.Front.HasValue)return;
        if(pawn.Collision is{IsValid:true} collision&&pawn.BodyComponent?.SceneNode is{IsValid:true} node&&pawn.Schema is Schema.CBaseEntity own)
            a.ClearanceBody=FriendlyClearance.Body(collision.Mins,collision.Maxs,node.AbsRotation,own.m_CBodyComponent?.m_pSceneNode?.m_flAbsScale??float.NaN);
        foreach(var e in frame.AdmittedEntities)
        {
            if(!e.Fields.HasFlag(PolicyFields.MapPublic)||e.Kind!="Structure"||e.Team!=a.Team||e.Alive==false)continue;
            var shape=new FriendlyFootprint(e.Handle,e.Position,default,default,default,0,false);
            if(e.Alive==true&&Server.MapName=="dl_midtown"&&FriendlyPublicGeometry.Value.TryGetValue(e.Position,out var found))shape=found with{Handle=e.Handle};
            a.FriendlySolids.Add(shape);
        }
    }
}
