using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision.Motor;
int n=0;void Check(bool v,string why){n++;if(!v)throw new Exception(why);}
var cmd=new CCitadelUserCmdPB{Base=new CBaseUserCmdPB{Viewangles=new CMsgQAngle{X=17,Y=90,Z=4},Forwardmove=.5f,Leftmove=.25f,ButtonsPb=new CInButtonStatePB{Buttonstate1=1|2|8|8192,Buttonstate2=1|16|8192,Buttonstate3=1|512|8192}}};
var view=cmd.Base.Viewangles;var b=cmd.Base.ButtonsPb;ulong one=b.Buttonstate1,two=b.Buttonstate2,three=b.Buttonstate3;
var r=ValveAimResearchAdapter.ComposeRetreatMovement(cmd,Vector2.UnitX);
Check(r.MovementAxesWritten&&MathF.Abs(cmd.Base.Forwardmove)<.01f&&cmd.Base.Leftmove<-.99f,"world east under90degree native yaw maps to correct lateral axes");
Check((b.Buttonstate1&DirectionalInput.Mask)==DirectionalInput.MoveRight&&(b.Buttonstate2&DirectionalInput.Mask)==DirectionalInput.MoveRight&&(b.Buttonstate3&DirectionalInput.Mask)==0,"direction channels replace conflicting native directions");
Check((b.Buttonstate1&~DirectionalInput.Mask)==(one&~DirectionalInput.Mask)&&(b.Buttonstate2&~DirectionalInput.Mask)==(two&~DirectionalInput.Mask)&&(b.Buttonstate3&~DirectionalInput.Mask)==(three&~DirectionalInput.Mask),"EVERY nonmovement bit including attack/reload/jump unchanged in all channels");
Check(ReferenceEquals(view,cmd.Base.Viewangles)&&view.X==17&&view.Y==90&&view.Z==4,"native view object and ALL angles unchanged");
var clone=cmd.Clone();clone.Base.Viewangles.Y=float.NaN;float forward=clone.Base.Forwardmove,left=clone.Base.Leftmove;ulong bits=clone.Base.ButtonsPb.Buttonstate1;
Check(!ValveAimResearchAdapter.ComposeRetreatMovement(clone,Vector2.UnitX).MovementAxesWritten&&clone.Base.Forwardmove==forward&&clone.Base.Leftmove==left&&clone.Base.ButtonsPb.Buttonstate1==bits,"unknown yaw cannot partially modify native command");
clone=cmd.Clone();clone.Base.ButtonsPb=null;Check(!ValveAimResearchAdapter.ComposeRetreatMovement(clone,Vector2.UnitX).MovementAxesWritten&&clone.Base.ButtonsPb==null,"missing buttons not fabricated");
clone=cmd.Clone();forward=clone.Base.Forwardmove;Check(!ValveAimResearchAdapter.ComposeRetreatMovement(clone,new(float.NaN,0)).MovementAxesWritten&&clone.Base.Forwardmove==forward,"invalid vector leaves command untouched");
Check(!ValveAimResearchAdapter.ComposeRetreatMovement(new(),Vector2.UnitX).MovementAxesWritten,"missing base remains absent");
Console.WriteLine($"PASS {n} run40 actual-SDK protobuf preservation/direction checks; no engine calls");
