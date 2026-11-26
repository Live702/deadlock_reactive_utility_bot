using System.Numerics;
using System.Reflection;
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
    Check(actual.Forward==expected.Base.Forwardmove&&actual.Left==expected.Base.Leftmove&&actual.Buttons==expected.Base.ButtonsPb.Buttonstate1&&actual.Buttons==expected.Base.ButtonsPb.Buttonstate2,"SDK golden axes/deadzone/keys mismatch");
}
var jumpPulse=new RouteJumpPulse();var obstaclePoint=new Vector3(80,0,30);
Check(RouteJumpPulse.TowardWaypoint(Vector2.UnitX,Vector3.Zero,obstaclePoint),"forward world route intent rejected");
Check(!RouteJumpPulse.TowardWaypoint(-Vector2.UnitX,Vector3.Zero,obstaclePoint),"movement away from obstacle treated as forward");
Check(!RouteJumpPulse.TowardWaypoint(Vector2.Zero,Vector3.Zero,obstaclePoint),"zero movement treated as forward");
Check(!RouteJumpPulse.TowardWaypoint(new(float.NaN,1),Vector3.Zero,obstaclePoint),"nonfinite movement treated as forward");
Check(!RouteJumpPulse.TowardWaypoint(Vector2.One,new(-float.MaxValue,0,0),new(float.MaxValue,0,30)),"overflowed movement projection treated as forward");
Check(jumpPulse.Decide(1,obstaclePoint,true,false,true).Reason==RouteJumpReason.NoForwardRouteIntent,"in-place route jump allowed");
Check(jumpPulse.Decide(1,obstaclePoint,false,true,true).Reason==RouteJumpReason.NoObstacle,"ground route or stuck timer authorized a jump");
Check(jumpPulse.Decide(1,obstaclePoint,true,true,false).Reason==RouteJumpReason.NotGrounded,"airborne jump allowed");
Check(jumpPulse.Decide(1,obstaclePoint,true,true,true).Press,"first grounded obstacle pulse missing");
Check(jumpPulse.Decide(1,obstaclePoint,true,true,true).Reason==RouteJumpReason.AlreadyPulsed,"jump held on every command at same obstacle");
_=jumpPulse.Decide(1,obstaclePoint,false,true,false);
Check(!jumpPulse.Decide(1,obstaclePoint,true,true,true).Press,"landing in place rearmed the same obstacle jump");
_=jumpPulse.Decide(1,null,false,false,true);
Check(!jumpPulse.Decide(1,obstaclePoint,true,true,true).Press,"route retry in place rearmed the same obstacle jump");
Check(jumpPulse.Decide(1,new Vector3(90,0,40),true,true,true).Press,"new obstacle waypoint did not rearm jump");
Check(jumpPulse.Decide(2,new Vector3(90,0,40),true,true,true).Press,"new life did not rearm obstacle jump");
Check(!jumpPulse.Decide(2,new Vector3(float.NaN,0,0),true,true,true).Press,"invalid obstacle authorized jump");

Check(DirectionalInput.Encode(1,0).Buttons==8&&DirectionalInput.Encode(-.5f,.5f).Buttons==528&&DirectionalInput.Encode(0,-1).Buttons==1024,"SDK golden8/528/1024");
var pulseIntent=new MetaBot.Model.ScalarCommandIntent(10,12,true,1,0,0,0,0,11,11,0,CurrentFireOnly:true,FireCommandTick:11,JumpCommandTick:11);
Check(pulseIntent.Buttons1At(10)==8&&pulseIntent.Buttons2At(10)==8,"neither pulse nor Attack delivered before next command");
Check(pulseIntent.Buttons1At(11)==11&&pulseIntent.Buttons2At(11)==11,"direction+single jump+authorized fire at next command");
Check(pulseIntent.Fresh(12)&&pulseIntent.Buttons1At(12)==8&&pulseIntent.Buttons2At(12)==8,"deferred composition cannot repeat a cached jump or Attack");
Check((pulseIntent with{Buttons1=10,Buttons2=10}).Buttons1At(11)==10,"movement/jump cannot invent Attack");
Console.WriteLine($"PASS {checks} AI-off direction/jump/delivery checks incl63 SDK goldens; no native invocation");
