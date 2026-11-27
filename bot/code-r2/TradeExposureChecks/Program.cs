using System.Numerics;
using MetaBot.Decision;
using MetaBot.Decision.Positioning;
var profile=new PositionNetProfile(3,.035f,320,50,.25f,50,5,30,32,.5f,100,64,30,4,2);
var hp=Estimate.From(1000,SourceId.Admission);var incoming=Estimate.From(20,SourceId.Assessment);
PositionShot[] shots=[new(1,new(100,0,0),hp,true)];
PositionNetTerms Score(float scale)=>PositionNetValue.Score(Vector3.Zero,Vector3.Zero,shots,7000,50,incoming,0,profile,1000,scale);
var old=PositionNetValue.Score(Vector3.Zero,Vector3.Zero,shots,7000,50,incoming,0,profile,1000);
var off=Score(1);var on=Score(.5f);int n=0;
void Check(bool v){n++;if(!v)throw new Exception("check"+n);}
Check(old==off);Check(on.Incoming==off.Incoming);Check(on.Outgoing==off.Outgoing);Check(on.NetDamage==off.NetDamage);
Check(on.RecoveryOpportunity==off.RecoveryOpportunity&&on.RecoverySeconds==off.RecoverySeconds);
Check(MathF.Abs(on.Score-off.Score-off.Incoming*.5f*.035f)<.0001);
Check(on.IncomingCostScale==.5f&&off.IncomingCostScale==1);
Check(on.ShotAvailable==off.ShotAvailable);
var zero=PositionNetValue.Score(Vector3.Zero,Vector3.Zero,shots,7000,50,Estimate.From(0,SourceId.Assessment),0,profile,incomingCostScale:.5f);
Check(zero.Incoming==0&&zero.Score==zero.Outgoing*.035f);
bool rejected=false;try{Score(float.NaN);}catch(ArgumentOutOfRangeException){rejected=true;}Check(rejected);
// Risk calibration remains monotone: more expected incoming still lowers value.
var higher=PositionNetValue.Score(Vector3.Zero,Vector3.Zero,shots,7000,50,Estimate.From(40,SourceId.Assessment),0,profile,1000,.5f);
Check(higher.Score<on.Score);
var noShots=PositionNetValue.Score(Vector3.Zero,Vector3.Zero,[],7000,50,incoming,0,profile,1000,.5f);
Check(noShots.Score<0&&!noShots.ShotAvailable);
var unknown=PositionNetValue.Score(Vector3.Zero,Vector3.Zero,[],7000,50,default,1,profile,1000,.5f);
Check(unknown.UsedIncomingPrior&&unknown.Incoming==150&&unknown.Score<0);
Console.WriteLine($"PASS {n} exposure-price checks; raw predictions/recovery preserved; default exact");
