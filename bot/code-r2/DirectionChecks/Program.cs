using System.Numerics;
using System.Reflection;
using Google.Protobuf;
using DeadworksManaged.Api;
using MetaBot.Decision.Motor;
int checks=0;
void Check(bool ok,string message){if(!ok)throw new Exception(message);checks++;}
var sdk=typeof(Bots).GetMethod("WriteMove",BindingFlags.NonPublic|BindingFlags.Static)??throw new Exception("SDK writer missing");
foreach(float f in new[]{-1f,-.5f,-.01f,-.0099f,0f,.0099f,.01f,.5f,1f})
foreach(float l in new[]{-1f,-.01f,-.0099f,0f,.0099f,.01f,1f})
{
    var expected=new CCitadelUserCmdPB();sdk.Invoke(null,new object[]{expected,f,l,13f,90f,0UL});
    var actual=DirectionalInput.Encode(f,l);
    Check(actual.Forward==expected.Base.Forwardmove&&actual.Left==expected.Base.Leftmove&&actual.Buttons==expected.Base.ButtonsPb.Buttonstate1&&actual.Buttons==expected.Base.ButtonsPb.Buttonstate2,"AI-off SDK golden axes/deadzone/keys mismatch");
}
Check(DirectionalInput.Encode(float.NaN,float.PositiveInfinity)==new DirectionalMove(0,0,0),"AI-off nonfinite movement must stop");
var view=new CMsgQAngle{X=13,Y=90,Z=-2};
var native=new CBaseUserCmdPB{Viewangles=view,Forwardmove=.2f,Leftmove=-.3f,Upmove=.7f};
var command=new CCitadelUserCmdPB{Base=native};
var receipt=ValveAimResearchAdapter.ComposeNative(command,Vector2.UnitX);
Check(ReferenceEquals(native.Viewangles,view)&&view.X==13&&view.Y==90&&view.Z==-2,"AI-on native view changed");
Check(MathF.Abs(native.Forwardmove)<.000001f&&native.Leftmove== -1&&native.Upmove==.7f,"AI-on world-to-native-yaw projection changed");
Check(receipt.MovementAxesWritten&&native.ButtonsPb is null&&receipt.ButtonsBefore1 is null&&receipt.ButtonsAfter1 is null&&receipt.Status.StartsWith("UNKNOWN"),"AI-on missing PB synthesized keys/fire or fabricated known raw buttons");
receipt=ValveAimResearchAdapter.ComposeNative(command,Vector2.Zero);
Check(native.Forwardmove==0&&native.Leftmove==0&&native.ButtonsPb is null,"AI-on zero axes created a replacement triple");
native.Forwardmove=.12f;native.Leftmove=-.34f;
receipt=ValveAimResearchAdapter.ComposeNative(command,null);
Check(!receipt.MovementAxesWritten&&native.Forwardmove==.12f&&native.Leftmove==-.34f&&native.ButtonsPb is null,"Valve executor axes/buttons changed");
native.ButtonsPb=new CInButtonStatePB{Buttonstate1=ulong.MaxValue,Buttonstate2=ulong.MaxValue,Buttonstate3=ulong.MaxValue};
receipt=ValveAimResearchAdapter.ComposeNative(command,Vector2.UnitX);
Check(native.ButtonsPb.Buttonstate1==0x2001&&native.ButtonsPb.Buttonstate2==0x2001&&native.ButtonsPb.Buttonstate3==0x2001,"AI-on existing-PB Attack/Reload mask differs from run8");
Check(receipt.ButtonsBefore1==ulong.MaxValue&&receipt.ButtonsAfter1==0x2001,"existing-PB receipt lost original/final values");
native.ButtonsPb.Buttonstate1=2;native.ButtonsPb.Buttonstate2=8;native.ButtonsPb.Buttonstate3=1UL<<48;
receipt=ValveAimResearchAdapter.ComposeNative(command,null);
Check(native.ButtonsPb.Buttonstate1==0&&native.ButtonsPb.Buttonstate2==0&&native.ButtonsPb.Buttonstate3==0,"existing PB movement/traversal leaked through run8 mask");
native.ButtonsPb=null;
receipt=ValveAimResearchAdapter.ComposeNative(command,Vector2.Zero);
Check(native.ButtonsPb is null&&receipt.ButtonsAfter1 is null,"preceding PB state leaked into following absent-PB command");
native.Viewangles=null;
receipt=ValveAimResearchAdapter.ComposeNative(command,Vector2.UnitY);
Check(native.Viewangles is null&&native.Forwardmove==0&&native.Leftmove==0&&native.ButtonsPb is null&&receipt.Status.StartsWith("UNKNOWN"),"unknown yaw created view, motion or a button replacement");
native.Viewangles=view;view.Y=float.NaN;
receipt=ValveAimResearchAdapter.ComposeNative(command,Vector2.UnitX);
Check(float.IsNaN(view.Y)&&native.Forwardmove==0&&native.Leftmove==0&&native.ButtonsPb is null,"nonfinite native yaw was written or used for unsafe movement");
view.Y=0;
receipt=ValveAimResearchAdapter.ComposeNative(command,new(float.NaN,1));
Check(native.Forwardmove==0&&native.Leftmove==0&&native.ButtonsPb is null,"invalid world move escaped zero-axis failure");
var missing=new CCitadelUserCmdPB();receipt=ValveAimResearchAdapter.ComposeNative(missing,Vector2.UnitX);
Check(missing.Base is null&&!receipt.MovementAxesWritten&&receipt.Status.StartsWith("UNKNOWN"),"missing command base fabricated as applied input");
native.Viewangles=view;native.ButtonsPb=new CInButtonStatePB{Buttonstate1=ulong.MaxValue,Buttonstate2=0,Buttonstate3=1UL<<48};
native.Forwardmove=.009f;native.Leftmove=-.4f;native.Upmove=.3f;
var beforeObservation=command.ToByteArray();
receipt=ValveAimResearchAdapter.ObserveCommand(command);
Check(command.ToByteArray().SequenceEqual(beforeObservation)&&!receipt.MovementAxesWritten&&receipt.ButtonsBefore1==receipt.ButtonsAfter1,"delegation observation changed native axes/view/button values or presence");
native.ButtonsPb=null;beforeObservation=command.ToByteArray();receipt=ValveAimResearchAdapter.ObserveCommand(command);
Check(command.ToByteArray().SequenceEqual(beforeObservation)&&receipt.ButtonsAfter1 is null&&receipt.Status.StartsWith("UNKNOWN"),"delegation manufactured absent native button fields");
beforeObservation=missing.ToByteArray();receipt=ValveAimResearchAdapter.ObserveCommand(missing);
Check(missing.ToByteArray().SequenceEqual(beforeObservation)&&receipt.ButtonsAfter1 is null,"delegation manufactured missing command base");
Console.WriteLine($"PASS {checks} SDK/protobuf checks; legacy composition + delegation byte-preserving observation; native behavior not tested");
