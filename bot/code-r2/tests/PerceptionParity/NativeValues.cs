using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;

// Copied native values only. No game assembly, process, ray or entity is loaded.
internal static class DeveloperPerception {internal static bool Enabled=true;internal static float? FieldOfView=90;}
internal static class LeashAiGuard {internal static bool NativeAim;}
internal static class BotOwnership
{
    internal static uint[] Actors=[1];
    internal static IEnumerable<uint> Snapshot()=>Actors;
    internal static bool IsInitialized(uint actor)=>Actors.Contains(actor);
}
internal static partial class TeamKnowledge
{
    private static SharedTraceBudget Budget=new();
    internal const float ObserverRange=2500;
    private static readonly List<(uint Actor,int Tick,float Time)> Spends=[];
    internal static bool SpendFiringTrace(uint actor){Spends.Add((actor,GlobalVars.TickCount,GlobalVars.CurTime));return SpendFiringTraceCore(actor);}
    internal static void Reset(uint[] actors){Budget=new();BotOwnership.Actors=actors;Spends.Clear();}
    internal static bool PreSpend(uint actor,string consumer,float now){Budget.BeginTick(now,BotOwnership.Snapshot());return Budget.Spend(actor,consumer,now);}
    internal static long Charged=>Budget.Statistics().Sum(s=>s.NativeTraces);
    internal static object Snapshot()=>new {spendCalls=Spends.ToArray(),Budget.GlobalUsed,allocations=Budget.ActorAllocation.OrderBy(x=>x.Key).ToArray(),stats=Budget.Statistics().OrderBy(x=>x.Actor).ThenBy(x=>x.Consumer).ToArray()};
}
internal sealed record RayCall(Vector3 From,Vector3 To,RayType_t Type,RnQueryObjectSet Set,
    InteractionLayer Include,InteractionLayer Exclude,InteractionLayer Ignore,
    CollisionGroup Group,uint? IgnoredEntity,bool IgnoredExactPawn);
internal static class NativeValues
{
    internal static CCitadelPlayerPawn Pawn=null!;
    internal static readonly List<RayCall> Calls=[];
    internal static float Fraction=1;internal static bool Solid,HitTarget,TraceThrows;
    internal static uint Target=2;internal static int Resolves,Creates;
    internal static void Reset(){Calls.Clear();Resolves=Creates=0;Fraction=1;Solid=HitTarget=TraceThrows=false;CBaseEntity.Entities.Clear();}
}
namespace DeadworksManaged.Api
{
    internal static class GlobalVars {internal static int TickCount;internal static float CurTime;}
    internal class CBaseEntity
    {
        internal static readonly Dictionary<uint,CBaseEntity> Entities=[];
        internal uint EntityHandle;internal bool IsValid=true,IsAlive=true;internal Vector3 Position;
        internal Collision? Collision;internal object? Schema;
        internal static CBaseEntity? FromHandle(uint handle){NativeValues.Resolves++;return Entities.GetValueOrDefault(handle);}
    }
    internal sealed class CCitadelPlayerPawn:CBaseEntity
    {internal Vector3 EyePosition,EyeAngles;internal AbilityComponent? AbilityComponent;}
    internal sealed class Collision {internal bool IsValid=true;internal Vector3 Mins,Maxs;}
    internal sealed class AbilityComponent {internal CBaseEntity? Primary;internal CBaseEntity? GetAbilityBySlot(EAbilitySlot slot)=>Primary;}
    internal enum EAbilitySlot {WeaponPrimary}
    internal enum RayType_t {Line}
    internal enum RnQueryObjectSet {All}
    [Flags]internal enum InteractionLayer:ulong {None=0,Solid=1,Hitbox=2}
    internal enum CollisionGroup {Always}
    internal struct CGameTrace
    {
        internal float Fraction;internal bool StartInSolid;internal CBaseEntity? HitEntity;
        internal static CGameTrace Create(){NativeValues.Creates++;return default;}
    }
    internal static class Trace
    {
        internal static void SimpleTrace(Vector3 from,Vector3 to,RayType_t type,RnQueryObjectSet set,
            InteractionLayer include,InteractionLayer exclude,InteractionLayer ignore,CollisionGroup group,
            ref CGameTrace result,CBaseEntity? ignored)
        {
            NativeValues.Calls.Add(new(from,to,type,set,include,exclude,ignore,group,ignored?.EntityHandle,ReferenceEquals(ignored,NativeValues.Pawn)));
            if(NativeValues.TraceThrows)throw new InvalidOperationException("scripted native trace failure");
            result.Fraction=NativeValues.Fraction;result.StartInSolid=NativeValues.Solid;
            result.HitEntity=NativeValues.HitTarget?CBaseEntity.Entities.GetValueOrDefault(NativeValues.Target):null;
        }
    }
}
namespace DeadworksManaged.Game
{
    internal static class Schema
    {internal sealed class CCitadel_Ability_PrimaryWeapon {internal int m_iClip=2;internal bool m_bInReload;}}
}

internal sealed class DiagnosticActor
{
    internal MetaBot.Decision.Selection.ActivityKind Activity=MetaBot.Decision.Selection.ActivityKind.PressureStructure;
    internal uint Focus=2;internal float Range=1000;
    internal readonly List<MetaBot.Decision.Activities.LeashTarget> Targets=[];
}
