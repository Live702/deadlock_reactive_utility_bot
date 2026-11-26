using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Motor;
using MetaBot.Model;

void Require(bool result,string message){if(!result)throw new Exception(message);}
var valid=new FiringLease(0x1000042,0x2000043,10,Vector3.Zero,Vector3.UnitX,true,true,true);
FireDenial Check(FiringLease proof,uint observer=0x1000042,uint target=0x2000043,int tick=10,bool current=true,bool range=true,bool reaction=true,bool aligned=true)
    =>proof.Denial(observer,target,tick,Vector3.Zero,Vector3.UnitX,current,range,reaction,aligned);
Require(Check(valid)==FireDenial.None,"exact current proof permits aligned ordinary primary fire");
Require(LeashExecutionRules.AiOff(false,false)&&!LeashExecutionRules.AiOff(true,false)&&!LeashExecutionRules.AiOff(false,true)&&!LeashExecutionRules.AiOff(false,null),"both AI inputs must be known off");
var orders=new NativeMovementOrder();
Require(orders.Update(1,99,Vector3.Zero,new(1000,0,0),0)==MoveOrderReason.Goal,"first utility goal needs a native order");
Require(orders.Update(1,99,Vector3.Zero,new(1149,0,0),1)==MoveOrderReason.None,"sub150 movement does not spam native orders");
Require(orders.Update(1,99,Vector3.Zero,new(1150,0,0),1)==MoveOrderReason.Goal,"exact150 goal change reissues MoveTo");
Require(orders.Update(1,99,new(99,0,0),new(1150,0,0),4)==MoveOrderReason.Stall,"less than100u progress in3s and far goal triggers stall retry");
Require(orders.Update(1,99,new(199,0,0),new(1150,0,0),7)==MoveOrderReason.None,"100u progress resets the stall window");
Require(orders.Update(2,99,new(199,0,0),new(1150,0,0),7)==MoveOrderReason.Goal,"new life reissues native order");
Require(orders.Update(2,100,new(199,0,0),new(1150,0,0),7)==MoveOrderReason.Goal,"brain generation change reissues order");
orders.Clear();Require(orders.Update(2,100,new(900,0,0),new(1000,0,0),8)==MoveOrderReason.Goal&&orders.Update(2,100,new(900,0,0),new(1000,0,0),12)==MoveOrderReason.None,"near-goal holding does not count as a path stall");
var limited=new MotorOutput(0,0,20,30,false,false,"reaction");Vector3 sourceEye=new(10000,-10000,1000),look=LeashExecutionRules.LookPoint(sourceEye,limited),direction=look-sourceEye;
float reconstructedYaw=MathF.Atan2(direction.Y,direction.X)*180/MathF.PI,reconstructedPitch=-MathF.Atan2(direction.Z,new Vector2(direction.X,direction.Y).Length())*180/MathF.PI;
Require(MathF.Abs(reconstructedYaw-limited.Yaw)<.001f&&MathF.Abs(reconstructedPitch-limited.Pitch)<.001f,"ApplyMovement lookAt reconstructs our limited angles, not target snap angles");
Require(LeashExecutionRules.InRange(Vector3.Zero,new(2500,0,0),2500)&&!LeashExecutionRules.InRange(Vector3.Zero,new(2500.1f,0,0),2500)&&!LeashExecutionRules.InRange(Vector3.Zero,new(float.NaN,0,0),2500),"observer range clips proposals including the boundary and invalid coordinates");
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
    var routeMotor=new CoupledMotor(profile,1);
    var walk=routeMotor.Apply(new(1,0,1,1/64f,1/64f,Vector3.Zero,new(0,0,64),0,90,
        PositionEstimate.From(new Vector3(100,0,0),SourceId.OwnNative),default,true,false));
    float rad=walk.Yaw*MathF.PI/180;
    var reconstructed=new Vector2(walk.Forward*MathF.Cos(rad)-walk.Left*MathF.Sin(rad),walk.Forward*MathF.Sin(rad)+walk.Left*MathF.Cos(rad));
    Require(Vector2.Distance(reconstructed,Vector2.UnitX)<.0001f,"route movement preserves world direction under the same custom view yaw");
    var hold=routeMotor.Apply(new(1,0,2,2/64f,1/64f,Vector3.Zero,new(0,0,64),0,90,
        PositionEstimate.From(new Vector3(100,0,0),SourceId.OwnNative),default,false,false));
    Require(hold.Forward==0&&hold.Left==0,"holding clears route axes despite a retained waypoint");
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
var nextFire=new ScalarCommandIntent(10,12,true,1,0,0,90,0,9,9,0,CurrentFireOnly:true,FireCommandTick:11);
Require(nextFire.Fresh(10)&&nextFire.Fresh(12),"movement retains independent bounded lease");
Require(nextFire.Buttons1At(10)==8&&nextFire.Buttons2At(10)==8,"post-frame fire is not delivered in composition tick");
Require(nextFire.Buttons1At(11)==9&&nextFire.Buttons2At(11)==9,"authorized held/changed Attack reaches next command tick");
Require(nextFire.Buttons1At(12)==8&&nextFire.Buttons2At(12)==8,"Attack cannot leak into second-next command");
Require((nextFire with{Buttons1=8,Buttons2=8}).Buttons1At(11)==8,"next-tick scheduling cannot invent Attack");
Require((nextFire with{FireCommandTick=null}).Buttons1At(10)==9,"legacy current-tick fire contract retained");
var jumpNext=nextFire with{Buttons1=11,Buttons2=11,JumpCommandTick=11};
Require(jumpNext.Buttons1At(11)==11&&jumpNext.Buttons1At(12)==8,"one-tick jump cannot repeat through movement lease");
AimGeometryChecks.Run(Require);
Console.WriteLine("PASS current-fire denial classification, identity/query freshness, reaction and retained admitted-look acquisition; no native execution.");
