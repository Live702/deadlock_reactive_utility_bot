using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;

int checks=0;
void Require(bool condition,string message){checks++;if(!condition)throw new Exception(message);}
Estimate Known(float value)=>Estimate.From(value,SourceId.OwnNative);
using var fixture=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"regression-94s.json")));
var row=fixture.RootElement;
float Read(string name)=>row.GetProperty(name).GetSingle();
Require(row.GetProperty("expectedDamage").ValueKind==JsonValueKind.Null,"unlogged native exposure must not become a fabricated measurement");
Span<float> missingTerms=stackalloc float[7];
foreach(string name in new[]{"cautious","aggressive"})
{
    using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"profiles","leash-"+name+".json")));
    var profile=LeashHealthProfile.Read(json.RootElement.GetProperty("activityHealth"));
    var incumbent=new OptionKey(ActivityKind.LanePresence,0,0);
    float Score(ActivityKind kind,float hp,Estimate damage,float position,float opportunity=0)
    {
        Span<float> terms=stackalloc float[LeashActivityScoring.TermCount];
        var score=LeashActivityScoring.Score(position,opportunity,Known(0),Known(hp),Known(Read("maxHealth")),damage,profile,new(kind,0,0),incumbent,terms,out uint approximate);
        Require(score.TryValue(out float value)&&float.IsFinite(value),name+": every soft candidate stays scored");
        float sum=0;foreach(float term in terms)sum+=term;
        Require(MathF.Abs(sum-value)<.0001f,name+": trace terms explain the whole score");
        if(kind!=ActivityKind.RetreatHeal&&!damage.HasValue)Require((approximate&(1u<<6))!=0,"unknown exposure contribution marked as a prior");
        return value;
    }
    SelectionResult Choose(float hp,Estimate damage,float lanePosition)
    {
        Span<ScoredOption> options=stackalloc ScoredOption[3];
        options[0]=new(incumbent,Known(Score(ActivityKind.LanePresence,hp,damage,lanePosition)));
        options[1]=new(new(ActivityKind.PressureStructure,0,0),Known(Score(ActivityKind.PressureStructure,hp,damage,Read("pressurePosition"),Read("pressureOpportunity"))));
        options[2]=new(new(ActivityKind.RetreatHeal,0,0),Known(Score(ActivityKind.RetreatHeal,hp,damage,Read("retreatPosition"))));
        Span<OptionAssessment> assessments=stackalloc OptionAssessment[3];
        var selected=new UtilitySelector().Select(options,assessments,incumbent);
        foreach(var assessment in assessments)Require(assessment.Scored,"low HP never excludes a lane/pressure candidate");
        return selected;
    }
    float hp=Read("health");
    var replay=Choose(hp,default,Read("lanePosition"));
    Require(replay.Key.Kind==ActivityKind.RetreatHeal,name+": real 94s low-HP replay retreats even with exposure Unknown");
    Require(Choose(hp,Known(116),Read("lanePosition")).Key.Kind==ActivityKind.RetreatHeal,"admitted tower exposure reinforces retreat");
    Require(Choose(.35f*Read("maxHealth"),Known(0),Read("lanePosition")).Key.Kind==ActivityKind.RetreatHeal,"35% HP fixed-geometry replay favors retreat even without a threat measurement");
    Require(Choose(Read("maxHealth"),Known(0),Read("lanePosition")).Key.Kind==ActivityKind.LanePresence,"full-health fixed-geometry state still prefers lane");
    Require(Choose(hp,Known(0),100).Key.Kind==ActivityKind.LanePresence,"large competing utility can still win at low HP; no retreat gate");
    float highPenalty=Score(ActivityKind.LanePresence,800,Known(20),0)-Score(ActivityKind.LanePresence,800,Known(0),0);
    float lowPenalty=Score(ActivityKind.LanePresence,200,Known(20),0)-Score(ActivityKind.LanePresence,200,Known(0),0);
    Require(highPenalty<0&&MathF.Abs(lowPenalty-4*highPenalty)<.0001f,"same admitted damage costs four times as much at quarter HP");
    float pressurePenalty=Score(ActivityKind.PressureStructure,200,Known(20),0)-Score(ActivityKind.PressureStructure,200,Known(0),0);
    Require(MathF.Abs(pressurePenalty-lowPenalty)<.0001f,"lane and pressure both pay the HP-scaled exposure cost");
    float previous=float.NegativeInfinity;
    for(int health=100;health>=0;health--)
    {
        Require(LeashActivityScoring.RetreatBonus(Known(health),Known(100),profile).TryValue(out float bonus)&&bonus>=previous,"retreat desirability rises continuously as HP falls");
        previous=bonus;
    }
    var missing=LeashActivityScoring.Score(0,0,Known(0),default,default,default,profile,new(ActivityKind.RetreatHeal,0,0),incumbent,missingTerms,out uint missingMask);
    Require(missing.HasValue&&(missingMask&(1u<<5))!=0,"missing own health resolves declared neutral bonus and remains labelled");
    var zero=LeashActivityScoring.Score(0,0,Known(0),Known(0),Known(100),Known(20),profile,incumbent,incumbent,missingTerms,out uint zeroMask);
    Require(zero.HasValue&&(zeroMask&(1u<<6))!=0,"zero denominator uses the labelled ratio prior, never infinity");
    Console.WriteLine($"{name}: captured Lane={Read("recordedLaneScore"):F4}, Retreat={Read("recordedRetreatScore"):F4}; replay Retreat={replay.Score:F4}, HP={hp}/869; expectedDamage=Unknown/persona prior");
}
using var bad=JsonDocument.Parse("{\"retreatWeight\":-1,\"retreatExponent\":4,\"threatWeight\":3,\"unknownHealthBonus\":0,\"unknownThreatFraction\":0.25}");
try{LeashHealthProfile.Read(bad.RootElement);throw new Exception("negative curve weight accepted");}catch(InvalidDataException){checks++;}
Console.WriteLine($"PASS {checks} leash scoring checks");
