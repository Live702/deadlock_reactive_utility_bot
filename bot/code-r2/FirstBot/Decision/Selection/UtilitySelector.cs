namespace MetaBot.Decision.Selection;
public enum ActivityKind : byte { LanePresence,FarmCamp,CatchWave,TakeRune,RetreatHeal,FightHero,PressureStructure,DefendStructure,Gank,Buy,MidBoss,Urn,Rift,BaseAttack,BaseDefense,TakeSinners }
public enum UncertainPolicy : byte { Pessimistic,Neutral,Optimistic }
public readonly record struct OptionKey(ActivityKind Kind,uint Target,int Goal);
public readonly record struct Consideration(Estimate Value,float Weight,float Epsilon,UncertainPolicy Policy,float PessimisticPrior,float NeutralPrior,float OptimisticPrior);
public readonly record struct PhysicalCost(Estimate Value,float Weight,UncertainPolicy Policy,float PessimisticPrior,float NeutralPrior,float OptimisticPrior);
public enum UnscoredReason : byte { None, MissingInputOrPrior, WorkDeferred, MechanicallyUnavailable, InvalidKind }
public readonly record struct ScoredOption(OptionKey Key,Estimate Score,UnscoredReason Reason=UnscoredReason.None);
public readonly record struct OptionAssessment(OptionKey Key,bool Scored,UnscoredReason Reason,bool KindBest,bool CrossKindTie);
public readonly record struct SelectionResult(bool HasChoice,OptionKey Key,float Score,bool EstimatedScore,bool Degraded=false,int KindTieCount=0,bool ScoreKnown=true);
public readonly record struct SwitchingPrior(UncertainPolicy Policy,float Pessimistic,float Neutral,float Optimistic)
{
    // Developer prior in utility-score units, not an engine constant; profile/trace must retain this policy.
    public static SwitchingPrior DeveloperDefault=>new(UncertainPolicy.Neutral,1,.5f,0);
}
public readonly record struct SwitchingResolution(Estimate Cost,bool UsedPrior,UncertainPolicy Policy);
public enum UtilityTermKind : byte { Bias, Desirability, Cost, Switching }
public readonly record struct UtilityTerm(UtilityTermKind Kind,int Slot,float Contribution,bool UsedPrior);
public static class UtilityScoring
{
    private static void WriteTerm(Span<UtilityTerm> trace,ref int at,UtilityTerm term)
    {if(at<trace.Length)trace[at]=term;at++;}
    private static bool Resolve(Estimate input,UncertainPolicy policy,float pessimistic,float neutral,float optimistic,out float value,out bool prior)
    {
        prior=!input.TryValue(out value);
        if(prior)value=policy switch {UncertainPolicy.Pessimistic=>pessimistic,UncertainPolicy.Neutral=>neutral,_=>optimistic};
        return float.IsFinite(value);
    }
    public static SwitchingResolution ResolveSwitchingCost(Estimate cost,SwitchingPrior prior)
    {
        if(cost.HasValue)return new(cost,false,prior.Policy);
        float value=prior.Policy switch {UncertainPolicy.Pessimistic=>prior.Pessimistic,UncertainPolicy.Neutral=>prior.Neutral,_=>prior.Optimistic};
        return new(value>=0?Estimate.From(value,SourceId.DeveloperPrior,estimated:true):default,true,prior.Policy);
    }
    public static Estimate Score(ReadOnlySpan<Consideration> terms,ReadOnlySpan<PhysicalCost> costs,float bias,OptionKey option,OptionKey? incumbent,Estimate switchingCost,SwitchingPrior? switchingPrior=null,Span<UtilityTerm> trace=default)
    {
        if(!float.IsFinite(bias))return default;float score=bias,spread=0,age=0;bool estimated=false;int written=0,slot=0;
        WriteTerm(trace,ref written,new(UtilityTermKind.Bias,0,bias,false));
        foreach(ref readonly var term in terms)
        {
            if(!float.IsFinite(term.Weight)||term.Weight<0||!float.IsFinite(term.Epsilon)||term.Epsilon<=0||term.Epsilon>1||
                !Resolve(term.Value,term.Policy,term.PessimisticPrior,term.NeutralPrior,term.OptimisticPrior,out float value,out bool prior))return default;
            float contribution=term.Weight*MathF.Log(Math.Clamp(value,term.Epsilon,1));score+=contribution;WriteTerm(trace,ref written,new(UtilityTermKind.Desirability,slot++,contribution,prior));estimated|=prior||term.Value.Status==EstimateStatus.Estimated;
            age=MathF.Max(age,term.Value.Age);spread+=term.Value.Spread*term.Weight/term.Epsilon;
        }
        slot=0;
        foreach(ref readonly var cost in costs)
        {
            if(!float.IsFinite(cost.Weight)||cost.Weight<0||!Resolve(cost.Value,cost.Policy,cost.PessimisticPrior,cost.NeutralPrior,cost.OptimisticPrior,out float value,out bool prior)||value<0)return default;
            score-=cost.Weight*value;WriteTerm(trace,ref written,new(UtilityTermKind.Cost,slot++,-cost.Weight*value,prior));estimated|=prior||cost.Value.Status==EstimateStatus.Estimated;age=MathF.Max(age,cost.Value.Age);spread+=cost.Weight*cost.Value.Spread;
        }
        if(incumbent is{} current&&current!=option)
        {
            var resolution=ResolveSwitchingCost(switchingCost,switchingPrior??SwitchingPrior.DeveloperDefault);
            switchingCost=resolution.Cost;
            if(!switchingCost.TryValue(out float penalty)||penalty<0)return default;
            score-=penalty;WriteTerm(trace,ref written,new(UtilityTermKind.Switching,0,-penalty,resolution.UsedPrior));estimated|=switchingCost.Status==EstimateStatus.Estimated;age=MathF.Max(age,switchingCost.Age);spread+=switchingCost.Spread;
        }
        return Estimate.From(score,SourceId.Utility,spread,age,estimated:estimated);
    }
}
// S0: each kind's value is its maximum target score, so equal duplicate targets add no kind bias.
public sealed class UtilitySelector
{
    private const int Kinds=16; // includes TakeSinners (appended)
    private readonly float[] bestScore=new float[Kinds];private readonly int[] bestIndex=new int[Kinds];
    public SelectionResult Select(ReadOnlySpan<ScoredOption> options,Span<OptionAssessment> diagnostics,OptionKey? incumbent=null)
    {
        if(diagnostics.Length<options.Length)throw new ArgumentException("One diagnostic slot per option required");
        Array.Fill(bestScore,float.NegativeInfinity);Array.Fill(bestIndex,-1);
        for(int i=0;i<options.Length;i++)
        {
            ref readonly var option=ref options[i];int kind=(int)option.Key.Kind;
            bool valid=kind<Kinds&&option.Score.TryValue(out _);
            var reason=valid?UnscoredReason.None:kind>=Kinds?UnscoredReason.InvalidKind:option.Reason!=UnscoredReason.None?option.Reason:option.Score.Status switch
                {EstimateStatus.Deferred=>UnscoredReason.WorkDeferred,EstimateStatus.Unavailable=>UnscoredReason.MechanicallyUnavailable,_=>UnscoredReason.MissingInputOrPrior};
            diagnostics[i]=new(option.Key,valid,reason,false,false);
            if(!valid)continue;option.Score.TryValue(out float score);
            int old=bestIndex[kind];
            if(score>bestScore[kind]||score==bestScore[kind]&&(old<0||(option.Key==incumbent||options[old].Key!=incumbent&&Before(option.Key,options[old].Key)))){bestScore[kind]=score;bestIndex[kind]=i;}
        }
        int selected=-1;float best=float.NegativeInfinity;
        for(int kind=0;kind<Kinds;kind++)if(bestIndex[kind]>=0&&bestScore[kind]>best){selected=bestIndex[kind];best=bestScore[kind];}
        if(selected<0)
        {
            bool Viable(OptionKey key,ReadOnlySpan<ScoredOption> values)
            {foreach(ref readonly var value in values)if(value.Key==key&&(value.Score.Status==EstimateStatus.Unavailable||value.Reason==UnscoredReason.MechanicallyUnavailable||value.Reason==UnscoredReason.InvalidKind))return false;return true;}
            if(incumbent is{} kept&&Viable(kept,options))return new(true,kept,0,false,true,0,false);
            var lane=new OptionKey(ActivityKind.LanePresence,0,0);
            if(Viable(lane,options))return new(true,lane,0,false,true,0,false);
            foreach(ref readonly var candidate in options)if((int)candidate.Key.Kind<Kinds&&Viable(candidate.Key,options))return new(true,candidate.Key,0,false,true,0,false);
            return new(false,lane,0,false,true,0,false);
        }
        int ties=0;
        for(int kind=0;kind<Kinds;kind++)if(bestIndex[kind]>=0&&bestScore[kind]==best)
        {ties++;if(options[bestIndex[kind]].Key==incumbent)selected=bestIndex[kind];}
        for(int i=0;i<options.Length;i++)
        {
            int kind=(int)options[i].Key.Kind;
            if(diagnostics[i].Scored)diagnostics[i]=diagnostics[i] with {KindBest=bestIndex[kind]==i,CrossKindTie=ties>1&&bestScore[kind]==best};
        }
        return new(true,options[selected].Key,best,options[selected].Score.Status==EstimateStatus.Estimated,false,ties);
    }
    private static bool Before(OptionKey a,OptionKey b)=>a.Target<b.Target||a.Target==b.Target&&a.Goal<b.Goal;
}
