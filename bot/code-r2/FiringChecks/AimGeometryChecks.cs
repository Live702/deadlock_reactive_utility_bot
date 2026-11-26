using System.Numerics;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Activities;
public static class AimGeometryChecks
{
    public static void Run(Action<bool,string> check)
    {
        bool Near(float a,float b,float e=.001f)=>MathF.Abs(a-b)<e;
        bool VNear(Vector3 a,Vector3 b,float e=.001f)=>Vector3.Distance(a,b)<e;
        foreach(var (point,pitch,yaw) in new[]{(new Vector3(10,0,0),0f,0f),(new Vector3(0,10,0),0f,90f),(new Vector3(0,0,10),-90f,0f),(new Vector3(0,0,-10),90f,0f)})
            check(AimGeometry.TryAngles(Vector3.Zero,point,out float p,out float y)&&Near(p,pitch)&&Near(y,yaw),"Source pitch/yaw axes and vertical rays");
        check(!AimGeometry.TryAngles(Vector3.Zero,Vector3.Zero,out _,out _)&&!AimGeometry.TryAngles(Vector3.Zero,new(float.NaN,1,2),out _,out _),"coincident/nonfinite aim fails closed");
        foreach(var eye in new[]{Vector3.Zero,new Vector3(10000,-10000,1000)})
        foreach(var delta in new[]{new Vector3(1000,10,100),new Vector3(-1000,-10,-100),new Vector3(1,1000,80),new Vector3(0,0,100)})
        {
            check(AimGeometry.TryAngles(eye,eye+delta,out float p,out float y)&&AimGeometry.TryRayEnd(eye,new(p,y,0),delta.Length(),out var end)&&VNear(end,eye+delta,.005f),"eye-to-body angles round-trip to the original ray endpoint");
        }
        check(AimGeometry.TryBodyCenter(new(100,200,10),new(0,90,0),1,new(0,-2,0),new(20,2,40),out var center)&&VNear(center,new(100,210,30)),"asymmetric rotated bounds translate the full body center, not height alone");
        check(AimGeometry.TryBodyCenter(Vector3.Zero,new(0,0,90),2,new(-2,0,0),new(2,10,20),out center)&&VNear(center,new(0,-20,10)),"body center respects roll and uniform scene scale");
        check(!AimGeometry.TryBodyCenter(Vector3.Zero,Vector3.Zero,0,Vector3.Zero,Vector3.One,out _)&&!AimGeometry.TryBodyCenter(Vector3.Zero,Vector3.Zero,1,Vector3.One,Vector3.Zero,out _),"unavailable scale and inverted bounds are not feet fallbacks");
        foreach(float oldYaw in new[]{0f,90f,179f,-179f,720f})
        foreach(var move in new[]{new Vector2(1,0),new Vector2(0,1),new Vector2(-.7f,.3f)})
        {
            var aimed=Aim.At(new(0,0,64),new(-1000,10,40),oldYaw,move.X,move.Y);
            float a=oldYaw*MathF.PI/180,b=aimed.Yaw*MathF.PI/180;
            var before=new Vector2(move.X*MathF.Cos(a)-move.Y*MathF.Sin(a),move.X*MathF.Sin(a)+move.Y*MathF.Cos(a));
            var after=new Vector2(aimed.Forward*MathF.Cos(b)-aimed.Left*MathF.Sin(b),aimed.Forward*MathF.Sin(b)+aimed.Left*MathF.Cos(b));
            check(Vector2.Distance(before,after)<.0001f,"turning across yaw wrap preserves requested world movement");
        }
        Vector3 At(float yaw)=>new(MathF.Cos(yaw*MathF.PI/180)*100,MathF.Sin(yaw*MathF.PI/180)*100,0);
        check(VisibilityRules.InFieldOfView(Vector3.Zero,At(59.9f),Vector3.Zero,120)&&!VisibilityRules.InFieldOfView(Vector3.Zero,At(60.1f),Vector3.Zero,120),"full FOV uses a half-angle cone with a stable edge");
        check(!VisibilityRules.InFieldOfView(Vector3.Zero,-Vector3.UnitX,Vector3.Zero,120)&&VisibilityRules.InFieldOfView(Vector3.Zero,-Vector3.UnitX,Vector3.Zero,360),"behind target excluded from forward cone, included in full360");
        check(VisibilityRules.InFieldOfView(Vector3.Zero,Vector3.UnitZ,new(-90,179,0),120)&&!VisibilityRules.InFieldOfView(Vector3.Zero,Vector3.UnitZ,new(90,179,0),120),"FOV respects eye pitch, not just XY bearing");
        check(!VisibilityRules.InFieldOfView(Vector3.Zero,Vector3.Zero,Vector3.Zero,360)&&!VisibilityRules.InFieldOfView(Vector3.Zero,Vector3.UnitX,new(float.NaN,0,0),360),"full-circle FOV does not admit degenerate/invalid geometry");
        check(SightRules.Line(1,false,SightHit.None)==Visibility.Visible&&!SightRules.Crosshair(1,false,SightHit.None),"clear body LOS is not proof of a target under the crosshair");
        check(SightRules.Crosshair(.3f,false,SightHit.Target)&&SightRules.Line(.3f,false,SightHit.Target)==Visibility.Visible,"a native target-shape hit passes both geometric checks");
        foreach(float fraction in new[]{0f,.5f,.999f,.99999f})
            check(SightRules.Line(fraction,false,SightHit.Other)==Visibility.Hidden&&!SightRules.Crosshair(fraction,false,SightHit.Other),"wall or intervening enemy blocks even arbitrarily close to the endpoint");
        check(SightRules.Line(float.NaN,false,SightHit.None)==Visibility.Unknown&&SightRules.Line(1.01f,false,SightHit.Target)==Visibility.Unknown&&!SightRules.Crosshair(.5f,true,SightHit.Target),"unready physics, invalid fractions and start-solid cannot authorize a shot");
        check(SightRules.IsTargetFamily(0x1000042,0x1000042,0,false,[])&&SightRules.IsTargetFamily(0x1000042,0x2000043,0,true,new uint[]{0x4000044,0x1000042}),"exact target and explicitly owned structure parts are accepted");
        check(!SightRules.IsTargetFamily(0x1000042,0x2000042,0,true,new uint[]{0x3000042})&&!SightRules.IsTargetFamily(0x1000042,0x2000043,0,false,new uint[]{0x1000042}),"same-index stale handles and non-structure ownership do not count as target hits");
        var budget=new SharedTraceBudget();budget.BeginTick(1,new uint[]{1,2,3,4,5,6});
        foreach(uint actor in new uint[]{1,2,3,4,5,6})check(budget.Spend(actor,"leash-firing",1)&&budget.Spend(actor,"leash-firing",1),"six-actor fixture has two firing queries within existing allocations");
        check(budget.GlobalUsed==12&&SharedTraceBudget.GlobalLimit==96,"body+outgoing rays spend existing budget, not an increased cap");
        var scene=new LeashScene{Actor=1,Tick=10,Alive=true,Self=PositionEstimate.From(Vector3.Zero,SourceId.OwnNative)};
        LeashTarget Threat(uint handle,float x,float damage,int tick=10)=>new(handle,LeashTargetClass.Hero,PositionEstimate.From(new(x,0,40),SourceId.Admission),default,tick,true,default,true,LookThreat:Estimate.From(damage,SourceId.Assessment),SeenForLook:true);
        scene.SetTargets(new[]{Threat(2,500,50),Threat(3,50,10),Threat(4,20,100,9),Threat(5,20,1000) with {Class=LeashTargetClass.Tower,SeenForLook=false}});
        check(LeashTargetSelection.ThreatToLookAt(scene).Target.Handle==2,"retreat looks at highest assessed admitted threat, not nearest, stale, or public-map-only target");
        check(!LeashTargetSelection.Choose(scene,MetaBot.Decision.Selection.ActivityKind.RetreatHeal).HasTarget,"retreat look choice never acquires a firing target");
        var profile=new MotorProfile("geometry-fixture","offline",0,0,0,0,0,0,0,720,100,0);
        var motor=new CoupledMotor(profile,1);var output=motor.Apply(new(1,2,1,1,1/64f,Vector3.Zero,new(0,0,64),0,0,PositionEstimate.From(new(-100,0,0),SourceId.Admission),PositionEstimate.From(new(1000,0,40),SourceId.Admission),true,false));
        check(output.Forward<0&&MathF.Abs(output.Left)<.001f&&MathF.Abs(output.Yaw)<.001f,"look toward a threat while backing toward an independently selected retreat point");
        Console.WriteLine("PASS aim geometry: body transforms, ray direction, movement preservation, FOV, wall/target classification, quota and retreat look (offline)");
    }
}
