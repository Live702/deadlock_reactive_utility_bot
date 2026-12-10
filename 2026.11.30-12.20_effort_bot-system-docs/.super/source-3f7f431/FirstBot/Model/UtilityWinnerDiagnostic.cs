using Bot.Contracts;
using MetaBot.Decision.Selection;
namespace MetaBot.Model;

// Diagnostic sidecar only. It is never a selector input or an execution plan.
public enum UtilityWinnerFamily { Unlabelled, AlwaysOpen, Roaming, Ending, PhaseOption }
public readonly record struct UtilityWinnerLabel(UtilityWinnerFamily Family,string? Producer,
    PhaseOption? NamedOption=null,RoamingOptionKind? Roaming=null,EndingAction? Ending=null,EndingObjectiveKind? Objective=null)
{
    public static UtilityWinnerLabel Phase(PhaseOption option,string producer="PhaseContent")
        =>new(option<=PhaseOption.BuyNextItem?UtilityWinnerFamily.AlwaysOpen:UtilityWinnerFamily.PhaseOption,producer,option);
    public static UtilityWinnerLabel Roam(RoamingOptionKind kind,string producer="Roaming")=>new(UtilityWinnerFamily.Roaming,producer,Roaming:kind);
    public static UtilityWinnerLabel End(EndingAction action,EndingObjectiveKind objective)=>new(UtilityWinnerFamily.Ending,"Ending",Ending:action,Objective:objective);
    public static UtilityWinnerLabel Legacy(ActivityKind kind)=>kind switch
    {
        ActivityKind.LanePresence=>Phase(PhaseOption.CatchOwnWave,"LegacyActivityAlias"),
        ActivityKind.PressureStructure=>Phase(PhaseOption.TankSupportedTower,"LegacyActivityAlias"),
        ActivityKind.RetreatHeal=>Phase(PhaseOption.Escape,"LegacyActivityAlias"),
        _=>default
    };
}
public readonly record struct UtilityWinnerSlot(UtilityWinnerLabel Label,PhaseOption? GateOption=null,bool? HoldOnly=null,bool? FireRequested=null);
public readonly record struct UtilityWinnerSnapshot(int? Candidate,UtilityWinnerLabel Label,string? Option,string IdentityStatus,
    float? Score,float? OfferedScore,PhaseOption? GateOption,bool? HoldOnly,bool? FireRequested,
    int TakeDenySoulsCandidates,bool TakeDenySoulsSelected);
public static class UtilityWinnerDiagnostic
{
    // Use the FINAL SelectionResult, never recompute argmax from offers. Scans
    // only the existing bounded candidate array; no world/perception/native reads.
    public static UtilityWinnerSnapshot Capture(in SelectionResult selected,ReadOnlySpan<ScoredOption> options,ReadOnlySpan<UtilityWinnerSlot> labels)
    {
        float? score=selected.HasChoice&&selected.ScoreKnown&&float.IsFinite(selected.Score)?selected.Score:null;
        int match=-1,matches=0,souls=0;
        for(int i=0;i<options.Length;i++)
        {
            if(i<labels.Length&&labels[i].GateOption==PhaseOption.TakeDenySouls)souls++;
            if(!selected.HasChoice||options[i].Key!=selected.Key)continue;
            if(selected.ScoreKnown&&(!options[i].Score.TryValue(out float value)||value!=selected.Score))continue;
            match=i;matches++;
        }
        if(!selected.HasChoice)return new(null,default,null,"NoChoice",score,null,null,null,null,souls,false);
        if(matches!=1||match>=labels.Length)return new(null,default,null,matches>1?"AmbiguousDuplicateKey":"WinnerNotInCurrentCandidates",score,null,null,null,null,souls,false);
        var slot=labels[match];var label=slot.Label;
        string? name=label.Family switch
        {
            UtilityWinnerFamily.Roaming=>label.Roaming?.ToString(),UtilityWinnerFamily.Ending=>label.Ending?.ToString(),
            UtilityWinnerFamily.AlwaysOpen or UtilityWinnerFamily.PhaseOption=>label.NamedOption?.ToString(),_=>null
        };
        float? offered=options[match].Score.TryValue(out float raw)?raw:null;
        return new(match,label,name,name is null?"UnlabelledCandidate":label.Producer=="LegacyActivityAlias"?"LegacyActivityAlias":"MatchedSelectedCandidate",
            score,offered,slot.GateOption,slot.HoldOnly,slot.FireRequested,souls,slot.GateOption==PhaseOption.TakeDenySouls);
    }
}
