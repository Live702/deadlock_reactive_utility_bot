using System.Numerics;
using MetaBot.Decision.Fixtures;
int n=0;void Check(bool v,string why){n++;if(!v)throw new Exception(why);}
var seed=GuardianEscapeFixture.Seed;var guardian=GuardianEscapeFixture.Guardian;
Check(Vector3.Distance(seed,guardian)==1000,"sourced enemy Guardian1000u");
Check(GuardianEscapeFixture.ValidSnap(seed,guardian),"seed valid");
Check(!GuardianEscapeFixture.ValidSnap(seed+new Vector3(51,0,0),guardian),"snap displacement fail");
Check(!GuardianEscapeFixture.ValidSnap(guardian,guardian),"body-centre birth fails");
Check(!GuardianEscapeFixture.ValidSnap(seed,guardian+new Vector3(129,0,0)),"wrong landmark fails");
Check(!GuardianEscapeFixture.ValidSnap(new(float.NaN,0,0),guardian),"invalid seed fails");
Check(GuardianEscapeFixture.ClearsBody(seed,guardian,new(-100,-100,0),new(100,100,300),1,out var radius)&&radius>300,"conservative three-dimensional body sphere clear");
Check(!GuardianEscapeFixture.ClearsBody(guardian,guardian,new(-100,-100,0),new(100,100,300),1,out _),"inside body rejected");
Check(!GuardianEscapeFixture.ClearsBody(seed,guardian,new(-100,-100,0),new(100,100,300),3,out _),"scaled body and pawn margin considered");
Check(!GuardianEscapeFixture.ClearsBody(seed,guardian,Vector3.One,Vector3.Zero,1,out _),"invalid bounds fail closed");
Check(!GuardianEscapeFixture.ClearsBody(seed,guardian,Vector3.Zero,Vector3.One,float.NaN,out _),"invalid scale fails closed");
Check(LeashingFixture.Seats.ToArray().Count(GuardianEscapeFixture.IsSeat)==1&&GuardianEscapeFixture.IsSeat(new(2,4)),"exactly one Amber seat changes");
Console.WriteLine($"PASS {n} run35 fixture geometry checks; native snap/actual body bounds/exposure unknown until setup");
