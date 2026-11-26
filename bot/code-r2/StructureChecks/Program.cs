using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Selection;
using MetaBot.Model;
int checks=0;
void Require(bool condition,string message){checks++;if(!condition)throw new Exception(message);}
Estimate K(float value)=>Estimate.From(value,SourceId.DeveloperPrior,estimated:true);
foreach(string name in new[]{"aggressive","cautious"})
{
    using var json=JsonDocument.Parse(File.ReadAllText("config/personas/leash-"+name+".json"));
    var p=StructureDangerProfile.Read(json.RootElement.GetProperty("structureDanger"));
    var walker=new StructureHazard(5,Vector3.Zero,true,false,false);
    var inside=new Vector3(500,0,0);var outside=new Vector3(2000,0,0);
    var danger=StructureDanger.Score(inside,inside,walker,p);var escape=StructureDanger.Score(inside,outside,walker,p);
    Require(float.IsFinite(danger.Total)&&danger.Total>escape.Total,"standing in stomp is far worse than escaping");
    float stomp= danger.Stomp+danger.HullMargin+danger.PositionMargin+danger.EscapeLatency;
    Require(stomp>danger.Melee&&stomp>danger.Laser&&stomp>danger.Barrage,"stomp is strongest envelope");
    Require(danger.HullMargin>0&&danger.PositionMargin>0&&danger.EscapeLatency>0,"margins are separately positive costs");
    var cast=StructureDanger.Score(inside,inside,walker with{Windup=true},p);
    Require(cast.Windup>0&&cast.Total>danger.Total,"seen wind-up strengthens rather than creates danger");
    Require(StructureDanger.WindupStrength(inside,walker with{Windup=true},p)>StructureDanger.WindupStrength(outside,walker with{Windup=true},p),"wind-up urgency decays with distance");
    var high=StructureDanger.Score(inside+new Vector3(0,0,5000),inside+new Vector3(0,0,5000),walker,p);
    Require(MathF.Abs(high.Total-danger.Total)<.01f,"unknown vertical hit geometry never grants height immunity");
    var crossing=StructureDanger.Score(new(-2000,0,0),outside,walker,p);
    var around=StructureDanger.Score(new(-2000,3000,0),new(2000,3000,0),walker,p);
    Require(crossing.StompPath>around.StompPath&&crossing.StompPath>crossing.Stomp,"safe endpoint does not conceal dangerous path crossing");
    var guardian=new StructureHazard(6,Vector3.Zero,false,false,false);
    var untanked=StructureDanger.Score(inside,inside,guardian,p);var tanked=StructureDanger.Score(inside,inside,guardian with{Tanked=true},p);
    Require(untanked.Total>tanked.Total&&tanked.Total>0,"seen tanking reduces guardian cost without eliminating danger");
    Require(StructureDanger.Score(new(1300,0,0),new(1300,0,0),guardian,p).GuardianMargin>0,"guardian margin logged separately");
    var gm=StructureDanger.Score(new(1300,0,0),new(1300,0,0),guardian,p);
    Require(gm.GuardianHullMargin>0&&gm.GuardianPositionMargin>0&&gm.GuardianEscapeLatency>0,"all guardian margin contributions are separately represented");
    float stompEdge=StructureDanger.StompRadius+p.HullMargin+p.PositionMargin+p.EscapeSpeed*p.EscapeLatency;
    var edge=StructureDanger.Score(new(stompEdge,0,0),new(stompEdge,0,0),walker,p);
    Require(MathF.Abs(edge.Stomp+edge.HullMargin+edge.PositionMargin+edge.EscapeLatency-p.StompWeight)<.1f,"declared stomp envelope has the declared full stand cost");
    float guardianEdge=1300+p.GuardianMargin+p.HullMargin+p.PositionMargin+p.EscapeSpeed*p.EscapeLatency;
    var ge=StructureDanger.Score(new(guardianEdge,0,0),new(guardianEdge,0,0),guardian,p);
    Require(MathF.Abs(ge.Guardian+ge.GuardianMargin+ge.GuardianHullMargin+ge.GuardianPositionMargin+ge.GuardianEscapeLatency-p.GuardianWeight)<.01f,"guardian contributions telescope to declared envelope cost");
    Require(StructureDanger.RetreatBonus(10,10,0,p)>StructureDanger.RetreatBonus(13,10,0,p),"incoming structure damage has decaying retreat utility");
    Require(StructureDanger.RetreatBonus(10,float.NegativeInfinity,0,p)==0,"no fabricated incoming damage");
    Require(StructureDanger.RetreatBonus(10,float.NegativeInfinity,1,p)==p.WindupRetreatWeight,"wind-up creates immediate finite retreat preference");
    // Actual shared selector: costs are finite utility, not candidate rejection or a forced activity.
    var positions=new[]{new PositionCandidate(0,PositionEstimate.From(inside,SourceId.PublicMap),true,new(K(0),K(1)),K(-danger.Total),K(0)),
        new PositionCandidate(1,PositionEstimate.From(outside,SourceId.PublicMap),true,new(K(0),K(1)),K(-escape.Total),K(0))};
    var scores=new PositionScore[2];var weights=new PositionWeights(0,0,0,1,0);var neutral=new UnknownContributionPrior(UncertainPolicy.Neutral,0,0,0);
    Require(PositionalScorer.Choose(positions,scores,weights,neutral,neutral).Id==1,"ordinary utility selects escape");
    Require(scores.All(s=>s.Reason==PositionReason.Scored&&s.Score.HasValue),"hazard candidates remain eligible");
    positions[0]=positions[0] with{Attractor=K(1000000000-danger.Total)};
    Require(PositionalScorer.Choose(positions,scores,weights,neutral,neutral).Id==0,"sufficient finite utility can outweigh danger: soft, not wall");
}
var raw=new ObservedEntity(10,3,Vector3.Zero,"Structure"){StructureRole="walker",StructureWindup=true};
var publicOnly=PolicyFields.Scope(raw,new(Visibility.Visible,1,"map-public",PolicyFields.MapPublic));
Require(publicOnly.StructureWindup==null,"public map admission cannot disclose cast state");
var seen=PolicyFields.Scope(raw,new(Visibility.Visible,1,"self-LOS",PolicyFields.MapPublic|PolicyFields.Seen|PolicyField.StructureWindup));
Require(seen.StructureWindup==true,"explicit seen wind-up survives projection");
var violations=new List<object>();var audit=new PerceptionAudit(violations.Add);
var issued=audit.Issue(new(1,new ObservedEntity(1,2,Vector3.One),new[]{publicOnly},"test"),"test",1);
_ = issued.AdmittedEntities[0].StructureWindup;
Require(violations.Count==1,"ungranted wind-up field read is audited");
Console.WriteLine($"PASS {checks} structure danger checks: margins, finite soft selection, path crossings, wind-up/damage urgency and public/seen admission; no native execution");
