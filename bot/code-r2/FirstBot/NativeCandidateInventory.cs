using System.Diagnostics;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Identity-only candidate index. No policy fields or perception leases are retained.
internal static class NativeCandidateInventory
{
    internal const int Trooper=0,Hero=1,Guardian=2,Walker=3,Barrack=4,Building=5,Patron=6,Neutral=7,Punchable=8,Pickup=9,MidBoss=10,Rune=11,Sinners=12,Categories=13;
    private static CandidateIdentityIndex Index=new(Categories),AuditIndex=new(Categories);
    private static readonly uint[] ActualAudit=new uint[16384],ExpectedAudit=new uint[16384];
    private static readonly List<uint> Missing=new(16384),Extra=new(16384);
    private static readonly uint[] Handles=new uint[16384];
    private static readonly List<CBaseEntity>[] Buckets=Enumerable.Range(0,Categories).Select(_=>new List<CBaseEntity>(16384)).ToArray();
    private static readonly HashSet<uint> Pending=new(16384);
    private static bool Seeded,Uncertain;private static int RefreshedTick=-1;private static float VerifyAt;
    internal static void Clear(){Index.Clear();Pending.Clear();foreach(var bucket in Buckets)bucket.Clear();Seeded=false;Uncertain=false;RefreshedTick=-1;VerifyAt=0;}
    internal static void Created(uint handle){Pending.Add(handle);RefreshedTick=-1;}
    internal static void Deleted(uint handle){Index.Deleted(handle);Pending.Remove(handle);RefreshedTick=-1;}
    private static int Category(CBaseEntity entity)
    {
        // The same ordered native class/designer groups as the legacy scan.
        var schema=entity.Schema;
        if(LeashingNativeController.RuneOptionEnabled&&entity.DesignerName=="citadel_pickup_modifier"&&NativeRuneFacts.Pickups.Contains(entity.SubclassVData?.Name??""))return Rune;
        if(LeashingNativeController.SinnersEnabled&&schema is Schema.CNPC_Neutral_SinnersSacrifice)return Sinners; // before any neutral/trooper match
        if((LeashingNativeController.RoamingOptionsEnabled||LeashingNativeController.SideCampsEnabled)&&schema is Schema.CNPC_TrooperNeutral)return Neutral;
        if(NativeEndingObservation.Enabled)
        {
            if(schema is Schema.CNPC_MidBoss)return MidBoss;
            if(schema is Schema.CNPC_TrooperBoss)return Guardian;
            if(schema is Schema.CNPC_Boss_Tier2)return Walker;
            if(schema is Schema.CNPC_BarrackBoss)return Barrack;
            if(schema is Schema.CNPC_Boss_Tier3)return Patron;
        }
        if(entity is CNPC_Trooper || schema is Schema.CNPC_Trooper)return Trooper;
        if(entity is CCitadelPlayerPawn || schema is Schema.CCitadelPlayerPawn)return Hero;
        if(schema is Schema.CNPC_TrooperBoss)return Guardian;
        if(schema is Schema.CNPC_Boss_Tier2)return Walker;
        if(schema is Schema.CNPC_BarrackBoss)return Barrack;
        if(entity.DesignerName=="destroyable_building")return Building;
        if(schema is Schema.CNPC_Boss_Tier3)return Patron;
        if(schema is Schema.CNPC_TrooperNeutral)return Neutral;
        if(entity.DesignerName=="citadel_item_punchable_gold")return Punchable;
        if(entity.DesignerName=="citadel_pickup_gold")return Pickup;
        return -1;
    }
    private static void Scan(CandidateIdentityIndex scan)
    {
        scan.Clear();
        void Add(IEnumerable<CBaseEntity> entities,int category)
        {foreach(var entity in entities)if(entity.IsValid)scan.Observe(entity.EntityHandle,category);}
        // Reverse ordered groups preserve the first legacy category when a class overlaps.
        if(LeashingNativeController.RuneOptionEnabled)Add(Entities.ByDesignerName("citadel_pickup_modifier").Where(e=>NativeRuneFacts.Pickups.Contains(e.SubclassVData?.Name??"")),Rune);
        Add(Entities.ByDesignerName("citadel_pickup_gold"),Pickup);
        Add(Entities.ByDesignerName("citadel_item_punchable_gold"),Punchable);
        Add(GameEntities.OfType<Schema.CNPC_TrooperNeutral>().Select(s=>s.Entity).OfType<CBaseEntity>(),Neutral);
        Add(StructureIdentityInventory.For(3),Patron);
        Add(Entities.ByDesignerName("destroyable_building"),Building);
        Add(StructureIdentityInventory.For(2),Barrack);Add(StructureIdentityInventory.For(1),Walker);Add(StructureIdentityInventory.For(0),Guardian);
        Add(Entities.ByClass<CCitadelPlayerPawn>(),Hero);Add(Entities.ByClass<CNPC_Trooper>(),Trooper);
        if((LeashingNativeController.RoamingOptionsEnabled||LeashingNativeController.SideCampsEnabled))Add(GameEntities.OfType<Schema.CNPC_TrooperNeutral>().Select(s=>s.Entity).OfType<CBaseEntity>(),Neutral);
        if(NativeEndingObservation.Enabled)
        {
            // Explicit objective identity wins an inherited Trooper match, in
            // both lifecycle classification and audit reconstruction.
            Add(StructureIdentityInventory.For(0),Guardian);Add(StructureIdentityInventory.For(1),Walker);
            Add(StructureIdentityInventory.For(2),Barrack);Add(StructureIdentityInventory.For(3),Patron);
            Add(GameEntities.OfType<Schema.CNPC_MidBoss>().Select(s=>s.Entity).OfType<CBaseEntity>(),MidBoss);
        }
        // Last, so the explicit Sinners identity wins any inherited neutral/trooper category (same rule as objectives).
        if(LeashingNativeController.SinnersEnabled)Add(GameEntities.OfType<Schema.CNPC_Neutral_SinnersSacrifice>().Select(s=>s.Entity).OfType<CBaseEntity>(),Sinners);
    }
    internal static void Prime()
    {
        if(Seeded)return;
        Scan(Index);Pending.Clear();Seeded=true;VerifyAt=PeriodicWorkSchedule.Next(GlobalVars.CurTime,10,.609375f);
        Console.WriteLine("N5_CANDIDATE_INVENTORY "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,kind="startup-seed",count=Index.Count,identityOnly=true}));
    }
    internal static IReadOnlyList<CBaseEntity> For(int category){Refresh();return Buckets[category];}
    private static void Refresh()
    {
        Prime();if(RefreshedTick==GlobalVars.TickCount)return;
        foreach(uint handle in Pending)
        {
            var entity=CBaseEntity.FromHandle(handle);
            if(entity is not{IsValid:true}){Uncertain=true;continue;}
            int category=Category(entity);if(category>=0)Index.Observe(handle,category);
        }
        Pending.Clear();
        if(Uncertain || GlobalVars.CurTime>=VerifyAt)
        {
            long start=Stopwatch.GetTimestamp();Scan(AuditIndex);
            int actualCount=Index.CopyTo(ActualAudit),desiredCount=AuditIndex.CopyTo(ExpectedAudit);Missing.Clear();Extra.Clear();
            for(int i=0;i<desiredCount;i++)if(Index.CategoryOf(ExpectedAudit[i])<0)Missing.Add(ExpectedAudit[i]);
            for(int i=0;i<actualCount;i++)if(AuditIndex.CategoryOf(ActualAudit[i])<0)Extra.Add(ActualAudit[i]);
            bool equivalent=Missing.Count==0 && Extra.Count==0;
            Console.WriteLine("N5_CANDIDATE_INVENTORY "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,kind=Uncertain?"unknown-lifecycle-full-scan":"10-second-full-scan-equivalence",equivalent,missing=Missing,extra=Extra,
                actualCount,desiredCount,elapsedMs=Stopwatch.GetElapsedTime(start).TotalMilliseconds,scope="identity-set comparison only; full scan cost inside aggregate; fresh consumer fields/admission"}));
            if(!equivalent)Console.WriteLine("N5_CANDIDATE_INVENTORY_INVALID candidate identity mismatch; diagnostic FAIL");
            (Index,AuditIndex)=(AuditIndex,Index);Uncertain=false;VerifyAt=PeriodicWorkSchedule.Next(GlobalVars.CurTime,10,.609375f);
        }
        FillBuckets();
        if(Uncertain)
        {
            // An invalid/reused lifecycle encountered during reconstruction must
            // fall back now, not leave a partial list until a later tick.
            long start=Stopwatch.GetTimestamp();Scan(Index);Uncertain=false;FillBuckets();
            Console.WriteLine("N5_CANDIDATE_INVENTORY "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,kind="reconstruction-full-scan-fallback",count=Index.Count,
                elapsedMs=Stopwatch.GetElapsedTime(start).TotalMilliseconds,complete=!Uncertain}));
            if(Uncertain){foreach(var bucket in Buckets)bucket.Clear();Console.WriteLine("N5_CANDIDATE_INVENTORY_INVALID unresolved lifecycle after full-scan fallback; empty candidate lists, diagnostic FAIL");}
        }
        RefreshedTick=GlobalVars.TickCount;
    }
    private static void FillBuckets()
    {
        foreach(var bucket in Buckets)bucket.Clear();
        int count=Index.CopyTo(Handles);
        for(int i=0;i<count;i++)
        {
            var entity=CBaseEntity.FromHandle(Handles[i]);
            if(entity is not{IsValid:true}){Uncertain=true;continue;}
            int category=Index.CategoryOf(Handles[i]);if(category>=0)Buckets[category].Add(entity);else Uncertain=true;
        }
    }
}
