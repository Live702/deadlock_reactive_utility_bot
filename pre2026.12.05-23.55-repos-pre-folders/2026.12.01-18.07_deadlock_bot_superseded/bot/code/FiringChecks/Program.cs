using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Motor;
using MetaBot.Model;

void Require(bool result,string message){if(!result)throw new Exception(message);}
Require(DirectionalInput.Encode(1,0).Buttons==8&&DirectionalInput.Encode(-.5f,.5f).Buttons==528&&DirectionalInput.Encode(0,-1).Buttons==1024,"SDK movement-key golden values8/528/1024");
Require(DirectionalInput.Encode(.0099f,-.0099f)==new DirectionalMove(0,0,0)&&DirectionalInput.Encode(.01f,-.01f).Buttons==(8UL|1024UL),"SDK strict .01 deadzone and exact-boundary directions");
Require(DirectionalInput.Encode(float.NaN,float.PositiveInfinity)==new DirectionalMove(0,0,0),"nonfinite axes encode no direction key");
var cachedMovement=new ScalarCommandIntent(10,12,true,1,0,0,0,0,9,9,0,CurrentFireOnly:true);
Require(cachedMovement.Buttons1At(11)==8&&cachedMovement.Buttons2At(11)==8&&!cachedMovement.Fresh(13),"direction keys retain movement lease while stale Attack is stripped and expired input stops");
var valid=new FiringLease(0x1000042,0x2000043,10,Vector3.Zero,Vector3.UnitX,true,true,true);
FireDenial Check(FiringLease proof,uint observer=0x1000042,uint target=0x2000043,int tick=10,bool current=true,bool range=true,bool reaction=true,bool aligned=true)
    =>proof.Denial(observer,target,tick,Vector3.Zero,Vector3.UnitX,current,range,reaction,aligned);
Require(Check(valid)==FireDenial.None,"exact current proof permits aligned ordinary primary fire");
Require(NativeAimChannels.Guard(true,false,false,0)&&!NativeAimChannels.Guard(false,false,false,0)&&!NativeAimChannels.Guard(true,true,false,0)&&!NativeAimChannels.Guard(true,false,true,0)&&!NativeAimChannels.Guard(true,false,false,.5f)&&!NativeAimChannels.Guard(true,false,null,0),"research guard expects AI on, solo off, movement enabled and zero LOS persistence");
Require(LeashExecutionRules.AiOff(false,false)&&!LeashExecutionRules.AiOff(true,false)&&!LeashExecutionRules.AiOff(false,true)&&!LeashExecutionRules.AiOff(false,null),"both AI inputs must be known off");
var orders=new NativeMovementOrder();
Require(orders.Update(1,99,Vector3.Zero,new(1000,0,0),0)==MoveOrderReason.Goal,"first utility goal needs a native order");
Require(orders.Update(1,99,Vector3.Zero,new(1149,0,0),1)==MoveOrderReason.None,"sub150 movement does not spam native orders");
Require(orders.Update(1,99,Vector3.Zero,new(1150,0,0),1)==MoveOrderReason.Goal,"exact150 goal change reissues MoveTo");
Require(orders.Update(1,99,new(99,0,0),new(1150,0,0),4)==MoveOrderReason.Stall,"less than100u progress in3s and far goal triggers stall retry");
Require(orders.Update(1,99,new(199,0,0),new(1150,0,0),7)==MoveOrderReason.None,"100u progress resets the stall window");
Require(orders.Update(2,99,new(199,0,0),new(1150,0,0),7)==MoveOrderReason.Goal,"new life reissues native order");
Require(orders.Update(2,100,new(199,0,0),new(1150,0,0),7)==MoveOrderReason.Goal,"brain generation change reissues order");
var routeOrders=new NativeMovementOrder();var facingOrders=new NativeMovementOrder();
Require(routeOrders.Update(1,11,Vector3.Zero,new(5000,0,0),0)==MoveOrderReason.Goal&&facingOrders.Update(1,99,Vector3.Zero,new(1000,0,0),0)==MoveOrderReason.Goal,"independent utility-route and native-facing orders initialize");
Require(facingOrders.Update(1,99,new(10,0,0),new(1160,0,0),.1f)==MoveOrderReason.Goal&&routeOrders.Update(1,11,new(10,0,0),new(5000,0,0),.1f)==MoveOrderReason.None,"native waypoint advancement never forces a route reset");
var jitterOrders=new NativeMovementOrder();Require(jitterOrders.Update(1,99,Vector3.Zero,new(1000,0,0),0)==MoveOrderReason.Goal,"jitter fixture initial order");
int jitterReorders=0;for(int t=1;t<=128;t++)if(jitterOrders.Update(1,99,new(t*4,0,0),new(1000+149*MathF.Sin(t*.1f),0,0),t/64f)!=MoveOrderReason.None)jitterReorders++;
Require(jitterReorders==0,"sub150 waypoint jitter at64Hz does not cause a native re-order storm while progressing");
orders.Clear();Require(orders.Update(2,100,new(900,0,0),new(1000,0,0),8)==MoveOrderReason.Goal&&orders.Update(2,100,new(900,0,0),new(1000,0,0),12)==MoveOrderReason.None,"near-goal holding does not count as a path stall");
var nearOrders=new NativeMovementOrder();
Require(nearOrders.Update(1,11,Vector3.Zero,new(108.2f,0,0),0,25)==MoveOrderReason.Goal,"near-stall fixture initializes");
Require(nearOrders.Update(1,11,Vector3.Zero,new(108.2f,0,0),2.99f,25)==MoveOrderReason.None,"near-stall waits for existing3s window");
Require(nearOrders.Update(1,11,Vector3.Zero,new(108.2f,0,0),3,25)==MoveOrderReason.Stall,"run9 108u no-progress case retries outside follower arrival radius");
Require(nearOrders.Update(1,11,Vector3.Zero,new(108.2f,0,0),3.01f,25)==MoveOrderReason.None&&nearOrders.Update(1,11,Vector3.Zero,new(108.2f,0,0),6,25)==MoveOrderReason.Stall,"near-stall retries keep existing3s backoff");
Require(nearOrders.Update(1,11,Vector3.Zero,new(25,0,100),9,25)==MoveOrderReason.None,"XY arrival boundary ignores height, as the SDK follower does");
Require(nearOrders.Update(1,11,Vector3.Zero,new(10,0,0),12,25)==MoveOrderReason.None,"current nearby goal does not retry against old108u order");
Require(nearOrders.Update(1,11,Vector3.Zero,new(25.01f,0,0),15,25)==MoveOrderReason.Stall,"just outside actual arrival radius remains recoverable");
Require(nearOrders.Update(1,11,Vector3.Zero,new(108.2f,0,0),18,float.NaN)==MoveOrderReason.None,"invalid arrival radius never causes retry spam");
var limited=new MotorOutput(0,0,20,30,false,false,"reaction");Vector3 sourceEye=new(10000,-10000,1000),look=LeashExecutionRules.LookPoint(sourceEye,limited),direction=look-sourceEye;
float reconstructedYaw=MathF.Atan2(direction.Y,direction.X)*180/MathF.PI,reconstructedPitch=-MathF.Atan2(direction.Z,new Vector2(direction.X,direction.Y).Length())*180/MathF.PI;
Require(MathF.Abs(reconstructedYaw-limited.Yaw)<.001f&&MathF.Abs(reconstructedPitch-limited.Pitch)<.001f,"ApplyMovement lookAt reconstructs our limited angles, not target snap angles");
Require(RangeIn(Vector3.Zero,new(2500,0,0),2500)&&!RangeIn(Vector3.Zero,new(2500.1f,0,0),2500)&&!RangeIn(Vector3.Zero,new(float.NaN,0,0),2500),"observer range clips proposals including the boundary and invalid coordinates");
Require(Check(valid,current:false)==FireDenial.StaleIntent,"stale activity intent denied");
Require(Check(valid,tick:11)==FireDenial.QueryMismatch&&Check(valid,observer:0x3000042)==FireDenial.QueryMismatch&&Check(valid,target:0x4000043)==FireDenial.QueryMismatch,"tick or full-handle generation mismatch denies fire");
Require(valid.Denial(valid.Observer,valid.Target,10,Vector3.One,Vector3.UnitX,true,true,true,true)==FireDenial.QueryMismatch,"changed trace origin denied");
Require(Check(valid with {ClearLOS=false})==FireDenial.Occluded&&Check(valid with {NativeReady=false})==FireDenial.NativeNotReady,"occlusion/reload cannot be hidden by alignment");
Require(Check(valid,range:false)==FireDenial.OutsidePrimaryRange&&Check(valid,reaction:false)==FireDenial.Reaction&&Check(valid,aligned:false)==FireDenial.Alignment,"range/reaction/native alignment remain required");
foreach(var reason in new[]{FireDenial.OutsideFov,FireDenial.Occluded,FireDenial.Invalid,FireDenial.Deferred,FireDenial.OutsideObserverRange})
    Require(Check(valid with {Admitted=false,AdmissionDenial=reason})==reason,"producer denial remains distinguishable");

foreach(string name in new[]{"cautious","aggressive"})
{
    using var document=JsonDocument.Parse(File.ReadAllText($"config/personas/leash-{name}.json"));
    using var bytes=new MemoryStream(System.Text.Encoding.UTF8.GetBytes(document.RootElement.GetProperty("motor").GetRawText()));
    var profile=MotorProfile.Read(bytes);var motor=new CoupledMotor(profile,1);
    Vector3 eye=new(0,0,64),target=new(1000,0,40);float yaw=180,pitch=0;bool firstFovDenied=false,turned=false,fired=false;float firstFire=0;
    for(int tick=1;tick<=256;tick++)
    {
        float now=tick/64f;
        bool visible=VisibilityRules.InFieldOfView(eye,target,new(pitch,yaw,0),120);
        var proof=new FiringLease(1,2,tick,eye,target,visible,visible,true,visible?FireDenial.None:FireDenial.OutsideFov);
        // A remembered admitted point remains a LOOK input throughout reaction and
        // turning. It never sets proof.Admitted or becomes a firing lease.
        var face=PositionEstimate.From(target,SourceId.LastSeen,age:now,estimated:true);
        var frame=new MotorFrame(1,2,tick,now,1/64f,Vector3.Zero,eye,pitch,yaw,default,face,false,true);
        var output=motor.Apply(frame);
        var reason=proof.Denial(1,2,tick,eye,target,true,true,output.ReactionReady,output.AimAligned);
        if(tick==1)firstFovDenied=reason==FireDenial.OutsideFov;
        if(!visible)Require(reason!=FireDenial.None,"remembered LOOK must not authorize an unseen shot");
        if(now>profile.ReactionSeconds&&MathF.Abs(output.Yaw-180)>1)turned=true;
        if(reason==FireDenial.None){fired=true;firstFire=now;break;}
        // Synthetic feedback only: requested input is assumed observed next tick.
        yaw=output.Yaw;pitch=output.Pitch;
    }
    Require(firstFovDenied&&turned&&fired&&firstFire>profile.ReactionSeconds,"turn from behind into FOV and native alignment after reaction, without .25s look expiry");
    Console.WriteLine($"PASS {name}: outside-FOV look reacquired/aligned at {firstFire:F3}s under synthetic native-aim feedback");
}
Console.WriteLine("PASS current-fire denial classification, identity/query freshness, reaction and retained admitted-look acquisition; no native execution.");

// LeashExecutionRules.InRange(eye,point,range) became InRange(PointRangeAssessment) in 161a50e; same assessment, same boundary.
static bool RangeIn(Vector3 eye,Vector3 point,float range)=>LeashExecutionRules.InRange(new Bot.Perception.PointRangeAssessmentService().Assess(new(eye.X,eye.Y,eye.Z),new(point.X,point.Y,point.Z),new(range)));
