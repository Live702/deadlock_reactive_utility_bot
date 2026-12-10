using DeadworksManaged.Api;
internal static partial class LeashingNativeController
{
    private static readonly bool PriorityEvidence=Environment.GetEnvironmentVariable("N5_EVIDENCE_PRIORITY")=="1";
    private readonly record struct CastCountKey(uint Actor,uint Life,string Event,string Ability,uint? AbilityHandle,string NameStatus);
    private static readonly Dictionary<CastCountKey,long> AbilityEvidenceCounts=new();
    private static float NextAbilityEvidence;
    private static void CountNativeAbility(Actor actor,string eventType,string name,uint? handle,string nameStatus)
    {
        var key=new CastCountKey(actor.Handle,actor.Life,eventType,name,handle,nameStatus);
        AbilityEvidenceCounts[key]=AbilityEvidenceCounts.GetValueOrDefault(key)+1;
        if(GlobalVars.CurTime>=NextAbilityEvidence||AbilityEvidenceCounts.Count>=2048)FlushNativeAbilityCounts(false);
    }
    private static void FlushNativeAbilityCounts(bool final)
    {
        if(!PriorityEvidence||AbilityEvidenceCounts.Count==0)return;
        var copied=AbilityEvidenceCounts.Select(p=>new{actor=p.Key.Actor,life=p.Key.Life,eventType=p.Key.Event,ability=p.Key.Ability,abilityHandle=p.Key.AbilityHandle,nameStatus=p.Key.NameStatus,count=p.Value}).ToArray();
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_ABILITY_COUNTS",new{tick=GlobalVars.TickCount,time=GlobalVars.CurTime,gameTime=GameRules.IsValid?GameRules.GameClock:(float?)null,wallUTC=DateTime.UtcNow,final,counts=copied,scope="exact delivered cast-event counts in this non-overlapping bucket; not distinct successful casts or proof of damage"});
        AbilityEvidenceCounts.Clear();NextAbilityEvidence=GlobalVars.CurTime+1;
    }
}
