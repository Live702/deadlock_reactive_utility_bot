using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;
// Executes the production query builder against a synthetic mask-aware trace adapter.
// This checks the query contract, not the native engine's implementation of its masks.
var observer=new CBaseEntity(1,2);var target=new CBaseEntity(2,3);
var eye=new Vector3(0,0,50);var end=new Vector3(100,0,50);
void Check(bool value,string message){if(!value)throw new Exception(message);}
foreach(int team in new[]{2,3})
{
    observer.TeamNum=team;target.TeamNum=team==2?3:2;
    Trace.Wall=false;Trace.SolidStart=false;Trace.ClearTarget=target;Trace.TriggerAtStart=true;
    var hit=NativeSight.TraceLine(observer,target,eye,end,out var line);
    Check(SightRules.Line(line.Fraction,line.StartInSolid,hit)==Visibility.Visible,"trigger-start clear target must be visible");
    Check(SightRules.Crosshair(line.Fraction,line.StartInSolid,hit),"target hit must remain crosshair-aligned");
    Check(Trace.Calls==1,"one query; no extra budget consumption/retrace");Trace.Calls=0;
    Check((Trace.Excluded&InteractionLayer.Trigger)!=0,"trigger exclusion required");
    Check((Trace.Excluded&(team==2?InteractionLayer.CitadelTeamAmber:InteractionLayer.CitadelTeamSapphire))!=0,"friendly exclusion retained");
    Trace.Wall=true;
    hit=NativeSight.TraceLine(observer,target,eye,end,out line);
    Check(SightRules.Line(line.Fraction,line.StartInSolid,hit)==Visibility.Hidden,"wall behind excluded trigger must still block");
    Check(!SightRules.Crosshair(line.Fraction,line.StartInSolid,hit),"wall cannot align crosshair");Trace.Calls=0;
    Trace.Wall=false;Trace.SolidStart=true;
    hit=NativeSight.TraceLine(observer,target,eye,end,out line);
    Check(SightRules.Line(line.Fraction,line.StartInSolid,hit)==Visibility.Hidden,"real solid start must still block");Trace.Calls=0;
}
Console.WriteLine("PASS shared production sight query: trigger-start clear target visible; wall and real solid-start blocked; both teams; synthetic adapter only");
internal static class NativeAimGeometry
{
    internal static bool HitBelongsTo(CBaseEntity? hit,CBaseEntity target,uint shape)=>hit?.EntityHandle==target.EntityHandle||shape==target.EntityHandle;
}
namespace MetaBot.Model {public enum Visibility{Unknown,Visible,Hidden}}
namespace DeadworksManaged.Game {internal static class Stub{}}
namespace DeadworksManaged.Api
{
    [Flags] public enum InteractionLayer:ulong {Solid=1,Hitbox=2,Trigger=4,CitadelTeamAmber=1ul<<31,CitadelTeamSapphire=1ul<<32,CitadelBullet=1ul<<35}
    public enum RayType_t{Line} public enum RnQueryObjectSet{All} public enum CollisionGroup{Always}
    public sealed class CBaseEntity(uint handle,int team){public bool IsValid=>true;public uint EntityHandle=>handle;public int TeamNum=team;}
    public struct Shape{public uint EntityId;}
    public struct CGameTrace
    {
        public float Fraction;public bool StartInSolid;public CBaseEntity? HitEntity;public Shape ShapeAttributes;
        public static CGameTrace Create()=>new();
    }
    public static class Trace
    {
        public static bool TriggerAtStart,Wall,SolidStart;public static int Calls;
        public static CBaseEntity? ClearTarget;public static InteractionLayer Excluded;
        public static void SimpleTrace(Vector3 eye,Vector3 end,RayType_t ray,RnQueryObjectSet objects,InteractionLayer with,InteractionLayer exclude,InteractionLayer actsAs,CollisionGroup group,ref CGameTrace trace,CBaseEntity observer)
        {
            Calls++;Excluded=exclude;
            if(TriggerAtStart&&(exclude&InteractionLayer.Trigger)==0)
            {trace.Fraction=0;trace.StartInSolid=true;trace.HitEntity=new(3,0);return;}
            if(SolidStart){trace.Fraction=0;trace.StartInSolid=true;return;}
            if(Wall){trace.Fraction=.5f;trace.HitEntity=new(4,0);return;}
            trace.Fraction=.9f;trace.HitEntity=ClearTarget;trace.ShapeAttributes.EntityId=ClearTarget?.EntityHandle??0;
        }
    }
}
