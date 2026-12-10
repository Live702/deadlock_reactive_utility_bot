using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Raw candidate identity index only. No positions, health, ranges or admission leases are cached.
internal static class StructureIdentityInventory
{
    private static readonly HashSet<uint> Known=new(),Pending=new();
    private static bool Seeded;private static float NextVerify;
    private static int Category(CBaseEntity e)=>e.Schema switch{
        Schema.CNPC_TrooperBoss=>0,Schema.CNPC_Boss_Tier2=>1,Schema.CNPC_BarrackBoss=>2,Schema.CNPC_Boss_Tier3=>3,_=>-1};
    private static CBaseEntity[] FullScan()=>GameEntities.OfType<Schema.CNPC_TrooperBoss>().Select(s=>s.Entity).OfType<CBaseEntity>()
        .Concat(GameEntities.OfType<Schema.CNPC_Boss_Tier2>().Select(s=>s.Entity).OfType<CBaseEntity>())
        .Concat(GameEntities.OfType<Schema.CNPC_BarrackBoss>().Select(s=>s.Entity).OfType<CBaseEntity>())
        .Concat(GameEntities.OfType<Schema.CNPC_Boss_Tier3>().Select(s=>s.Entity).OfType<CBaseEntity>())
        .Where(e=>e.IsValid).DistinctBy(e=>e.EntityHandle).ToArray();
    internal static void Clear(){Known.Clear();Pending.Clear();Seeded=false;NextVerify=0;}
    internal static void Created(uint handle)=>Pending.Add(handle);
    internal static void Deleted(uint handle){Known.Remove(handle);Pending.Remove(handle);}
    internal static void Prime()
    {
        if(Seeded)return;var scan=FullScan();
        foreach(var e in scan)Known.Add(e.EntityHandle);
        Pending.Clear();Seeded=true;NextVerify=PeriodicWorkSchedule.Next(GlobalVars.CurTime,10,.296875f);
        Verify(scan,"initial pre-actor seed");
    }
    private static void RefreshCreated()
    {
        foreach(uint handle in Pending)
        {var e=CBaseEntity.FromHandle(handle);if(e is{IsValid:true} && Category(e)>=0)Known.Add(handle);}
        Pending.Clear();
    }
    private static CBaseEntity[] Current()
    {
        var valid=new List<CBaseEntity>();var gone=new List<uint>();
        foreach(uint handle in Known){var e=CBaseEntity.FromHandle(handle);if(e is{IsValid:true})valid.Add(e);else gone.Add(handle);}
        foreach(uint handle in gone)Known.Remove(handle);
        return OrderedCandidateBatch.Select(valid.OrderBy(e=>e.EntityIndex),4,Category,e=>e.EntityHandle);
    }
    internal static IEnumerable<CBaseEntity> For(int category)
    {Prime();RefreshCreated();return Current().Where(e=>Category(e)==category);}
    private static void Verify(CBaseEntity[] expected,string source)
    {
        RefreshCreated();var actual=Current();bool same=expected.Select(e=>e.EntityHandle).SequenceEqual(actual.Select(e=>e.EntityHandle));
        Console.WriteLine("N5_STRUCTURE_INVENTORY "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,source,verified=same,
            expected=expected.Select(e=>e.EntityHandle).ToArray(),actual=actual.Select(e=>e.EntityHandle).ToArray(),
            scope="identity and legacy query order only; every field and admission remains fresh; full scan verification included in frame cost"}));
        if(!same){Console.WriteLine("N5_CANDIDATE_INVENTORY_INVALID structure identity/order mismatch; run FAIL");Server.ExecuteCommand("quit");throw new InvalidOperationException("Structure identity inventory mismatch");}
    }
    internal static void Tick()
    {
        if(!Seeded)return;RefreshCreated();
        if(GlobalVars.CurTime<NextVerify)return;
        NextVerify=PeriodicWorkSchedule.Next(GlobalVars.CurTime,10,.296875f);Verify(FullScan(),"phased10-second full-scan comparison");
    }
}
