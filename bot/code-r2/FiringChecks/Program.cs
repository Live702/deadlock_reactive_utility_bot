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
