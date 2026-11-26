namespace MetaBot.Decision.Selection;
public enum ActivityKind : byte { LanePresence,FarmCamp,CatchWave,TakeRune,RetreatHeal,FightHero,PressureStructure,DefendStructure,Gank,Buy,MidBoss,Urn,Rift,BaseAttack,BaseDefense }
public enum UncertainPolicy : byte { Pessimistic,Neutral,Optimistic }
public readonly record struct OptionKey(ActivityKind Kind,uint Target,int Goal);
public readonly record struct Consideration(Estimate Value,float Weight,float Epsilon,UncertainPolicy Policy,float PessimisticPrior,float NeutralPrior,float OptimisticPrior);
public readonly record struct PhysicalCost(Estimate Value,float Weight,UncertainPolicy Policy,float PessimisticPrior,float NeutralPrior,float OptimisticPrior);
public readonly record struct ScoredOption(OptionKey Key,Estimate Score);
public readonly record struct SelectionResult(bool HasChoice,OptionKey Key,float Score,bool EstimatedScore);
public static class UtilityScoring
{
    private static bool Resolve(Estimate input,UncertainPolicy policy,float pessimistic,float neutral,float optimistic,out float value,out bool prior)
    {
        prior=!input.TryValue(out value);
        if(prior)value=policy switch {UncertainPolicy.Pessimistic=>pessimistic,UncertainPolicy.Neutral=>neutral,_=>optimistic};
        return float.IsFinite(value);
    }
    public static Estimate Score(ReadOnlySpan<Consideration> terms,ReadOnlySpan<PhysicalCost> costs,float bias,OptionKey option,OptionKey? incumbent,Estimate switchingCost)
    {
        if(!float.IsFinite(bias))return default;float score=bias,spread=0,age=0;bool estimated=false;
        foreach(ref readonly var term in terms)
        {
            if(!float.IsFinite(term.Weight)||term.Weight<0||!float.IsFinite(term.Epsilon)||term.Epsilon<=0||term.Epsilon>1||
                !Resolve(term.Value,term.Policy,term.PessimisticPrior,term.NeutralPrior,term.OptimisticPrior,out float value,out bool prior))return default;
            score+=term.Weight*MathF.Log(Math.Clamp(value,term.Epsilon,1));estimated|=prior||term.Value.Status==EstimateStatus.Estimated;
            age=MathF.Max(age,term.Value.Age);spread+=term.Value.Spread*term.Weight/term.Epsilon;
        }
        foreach(ref readonly var cost in costs)
        {
            if(!float.IsFinite(cost.Weight)||cost.Weight<0||!Resolve(cost.Value,cost.Policy,cost.PessimisticPrior,cost.NeutralPrior,cost.OptimisticPrior,out float value,out bool prior)||value<0)return default;
            score-=cost.Weight*value;estimated|=prior||cost.Value.Status==EstimateStatus.Estimated;age=MathF.Max(age,cost.Value.Age);spread+=cost.Weight*cost.Value.Spread;
        }
        if(incumbent is{} current&&current!=option)
        {
            if(!switchingCost.TryValue(out float penalty)||penalty<0)return default;
            score-=penalty;estimated|=switchingCost.Status==EstimateStatus.Estimated;age=MathF.Max(age,switchingCost.Age);spread+=switchingCost.Spread;
        }
        return Estimate.From(score,SourceId.DeveloperPrior,spread,age,estimated:estimated);
    }
}
// S0: each kind's value is its maximum target score, so equal duplicate targets add no kind bias.
public sealed class UtilitySelector
{
    private const int Kinds=15;
    private readonly float[] bestScore=new float[Kinds];private readonly int[] bestIndex=new int[Kinds];
    public SelectionResult Select(ReadOnlySpan<ScoredOption> options)
    {
        Array.Fill(bestScore,float.NegativeInfinity);Array.Fill(bestIndex,-1);
        for(int i=0;i<options.Length;i++)
        {
            ref readonly var option=ref options[i];int kind=(int)option.Key.Kind;
            if(kind>=Kinds||!option.Score.TryValue(out float score))continue;
            int old=bestIndex[kind];
            if(score>bestScore[kind]||score==bestScore[kind]&&(old<0||Before(option.Key,options[old].Key))){bestScore[kind]=score;bestIndex[kind]=i;}
        }
        int selected=-1;float best=float.NegativeInfinity;
        for(int kind=0;kind<Kinds;kind++)if(bestIndex[kind]>=0&&bestScore[kind]>best){selected=bestIndex[kind];best=bestScore[kind];}
        return selected<0?default:new(true,options[selected].Key,best,options[selected].Score.Status==EstimateStatus.Estimated);
    }
    private static bool Before(OptionKey a,OptionKey b)=>a.Target<b.Target||a.Target==b.Target&&a.Goal<b.Goal;
}
