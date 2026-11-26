using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using DeadworksManaged.Api;
using MetaBot.Model;
if(args.Contains("--demo-off"))
{
    Environment.SetEnvironmentVariable("N5_LEARNING_SIGHT_FILTER","1");
    Environment.SetEnvironmentVariable("N5_LEASHING_SLICE","1");
    Environment.SetEnvironmentVariable("N5_PROTO","1");
    if(NativeSightFilter.Enabled)throw new Exception("native filter must stay OFF in demo mode");
    Console.WriteLine("PASS native vtable filter stays OFF in demo mode even with opt-in");return;
}
if(args.Contains("--default-off"))
{
    Environment.SetEnvironmentVariable("N5_LEARNING_SIGHT_FILTER",null);
    if(NativeSightFilter.Enabled)throw new Exception("native filter must default OFF");
    Console.WriteLine("PASS native vtable filter defaults OFF");return;
}
Environment.SetEnvironmentVariable("N5_LEARNING_SIGHT_FILTER","1");
Environment.SetEnvironmentVariable("N5_LEASHING_SLICE","1");
// Actual production NativeSight + NativeSightFilter; synthetic native adapter invokes its real unmanaged predicate.
var observer=new CBaseEntity(1,2);var target=new CBaseEntity(2,3);
var nav=new CBaseEntity(3,0,"func_nav_markup");var nav2=new CBaseEntity(4,0,"func_nav_markup");
var friendly=new CBaseEntity(5,2,"npc_trooper_boss");var enemy=new CBaseEntity(6,3,"npc_trooper_boss");
var eye=new Vector3(0,0,50);var end=new Vector3(100,0,50);int checks=0;
void Check(bool value,string message){checks++;if(!value)throw new Exception(message);}
SightHit Run(bool view,out CGameTrace line)
{GlobalVars.TickCount++;Trace.Calls=0;var h=NativeSight.TraceLine(observer,target,eye,end,out line,view);Check(Trace.Calls==1,"one native query, no retrace or borrowed budget");Check(NativeSightFilter.LastUsed,"per-query filter use recorded");return h;}
Check(NativeSightFilter.Enabled,"explicit learning opt-in enables filter");
Check(NativeSightFilter.Supported,"SDK filter layout contract supported");
foreach(int team in new[]{2,3})
{
    observer.TeamNum=team;target.TeamNum=team==2?3:2;friendly.TeamNum=team;enemy.TeamNum=target.TeamNum;
    Entities.All=[nav,nav2,friendly,enemy];Trace.ClearTarget=target;Trace.TriggerAtStart=true;Trace.Blockers=[];Trace.Wall=false;Trace.SolidStart=false;
    var hit=Run(false,out var line);
    Check(SightRules.Crosshair(line.Fraction,line.StartInSolid,hit),"trigger-start clear target visible/aligned");
    Check((Trace.Excluded&InteractionLayer.Trigger)!=0,"trigger exclusion retained");
    Check((Trace.Excluded&(team==2?InteractionLayer.CitadelTeamAmber:InteractionLayer.CitadelTeamSapphire))!=0,"friendly layer retained");
    Trace.Blockers=[friendly];hit=Run(false,out line);
    Check(SightRules.Line(line.Fraction,line.StartInSolid,hit)==Visibility.Visible,"own Guardian ignored by body sight");
    Trace.Blockers=[nav,nav2,friendly];hit=Run(true,out line);
    Check(SightRules.Crosshair(line.Fraction,line.StartInSolid,hit),"multiple nav volumes and own Guardian ignored before target");
    hit=Run(false,out line);
    Check(SightRules.Line(line.Fraction,line.StartInSolid,hit)==Visibility.Hidden,"nav exclusion scoped to outgoing view only");
    Trace.Wall=true;hit=Run(true,out line);
    Check(SightRules.Line(line.Fraction,line.StartInSolid,hit)==Visibility.Hidden,"wall behind ignored volumes/Guardian still blocks");
    Check(!SightRules.Crosshair(line.Fraction,line.StartInSolid,hit),"world cannot count as aligned target");
    Trace.Wall=false;Trace.Blockers=[enemy];hit=Run(true,out line);
    Check(SightRules.Line(line.Fraction,line.StartInSolid,hit)==Visibility.Hidden,"enemy Guardian remains blocker");
    Trace.Blockers=[];Trace.SolidStart=true;hit=Run(true,out line);
    Check(SightRules.Line(line.Fraction,line.StartInSolid,hit)==Visibility.Hidden,"true solid start blocks");
}
Console.WriteLine($"PASS {checks} production filter/query checks: trigger/nav/friendly exclusions; wall/enemy Guardian/solid-start blockers; both teams; one query; synthetic only");
internal static class NativeAimGeometry
{internal static bool HitBelongsTo(CBaseEntity? hit,CBaseEntity target,uint shape)=>hit?.EntityHandle==target.EntityHandle||shape==target.EntityHandle;}
internal static class NativeCandidateInventory
{
    internal const int Guardian=2;
    internal static IEnumerable<CBaseEntity> For(int category)=>Entities.All.Where(e=>e.DesignerName=="npc_trooper_boss");
}
namespace MetaBot.Model {public enum Visibility{Unknown,Visible,Hidden}}
namespace DeadworksManaged.Game {internal static class Stub{}}
namespace DeadworksManaged.Api
{
    [Flags] public enum InteractionLayer:ulong {Solid=1,Hitbox=2,Trigger=4,CitadelTeamAmber=1ul<<31,CitadelTeamSapphire=1ul<<32,CitadelBullet=1ul<<35}
    public enum RayType_t{Line} public enum RnQueryObjectSet{All} public enum CollisionGroup{Always}
    public static class GlobalVars{public static int TickCount;}
    public static class Entities{public static CBaseEntity[] All=[];public static IEnumerable<CBaseEntity> ByDesignerName(string name)=>All.Where(e=>e.DesignerName==name);}
    public sealed class CBaseEntity(uint handle,int team,string designer="npc_trooper")
    {public bool IsValid=>true;public uint EntityHandle=>handle;public nint Handle=>(nint)handle;public int TeamNum=team;public string DesignerName=designer;}
    public struct Shape{public uint EntityId;}
    public struct CGameTrace{public float Fraction;public bool StartInSolid;public CBaseEntity? HitEntity;public Shape ShapeAttributes;public static CGameTrace Create()=>new();}
    public struct Ray_t{public RayType_t Type;}
    [StructLayout(LayoutKind.Sequential,Size=56)]
    public struct RnQueryShapeAttr_t{public RnQueryObjectSet ObjectSetMask;public InteractionLayer InteractsWith,InteractsExclude,InteractsAs;public CollisionGroup CollisionGroup;public bool HitSolid;}
    [StructLayout(LayoutKind.Explicit,Size=72)]
    public struct CTraceFilter
    {
        [FieldOffset(0)] private nint vtable;
        [FieldOffset(8)] public RnQueryShapeAttr_t QueryShapeAttributes;
        [FieldOffset(64)] public bool IterateEntities;
        public CTraceFilter(bool entities){this=default;}
    }
    public static class Trace
    {
        public static bool TriggerAtStart,Wall,SolidStart;public static int Calls;public static CBaseEntity[] Blockers=[];
        public static CBaseEntity? ClearTarget;public static InteractionLayer Excluded;
        public static unsafe void TraceShape(Vector3 eye,Vector3 end,Ray_t ray,CTraceFilter filter,ref CGameTrace trace)
        {
            Calls++;Excluded=filter.QueryShapeAttributes.InteractsExclude;
            nint table=Unsafe.As<CTraceFilter,nint>(ref filter);
            if(TriggerAtStart&&(Excluded&InteractionLayer.Trigger)==0){trace.Fraction=0;trace.StartInSolid=true;trace.HitEntity=new(9,0);return;}
            foreach(var entity in Blockers)
            {
                var predicate=(delegate* unmanaged<CTraceFilter*,nint,byte>)((nint*)table)[1];
                if(predicate(&filter,entity.Handle)==0)continue;
                trace.Fraction=.25f;trace.HitEntity=entity;return;
            }
            if(SolidStart){trace.Fraction=0;trace.StartInSolid=true;return;}
            if(Wall){trace.Fraction=.5f;trace.HitEntity=new(10,0,"worldent");return;}
            trace.Fraction=.9f;trace.HitEntity=ClearTarget;trace.ShapeAttributes.EntityId=ClearTarget?.EntityHandle??0;
        }
        public static void SimpleTrace(Vector3 eye,Vector3 end,RayType_t ray,RnQueryObjectSet objects,InteractionLayer with,InteractionLayer exclude,InteractionLayer actsAs,CollisionGroup group,ref CGameTrace trace,CBaseEntity observer)
        {throw new Exception("unexpected unsupported-layout fallback in test adapter");}
    }
}
