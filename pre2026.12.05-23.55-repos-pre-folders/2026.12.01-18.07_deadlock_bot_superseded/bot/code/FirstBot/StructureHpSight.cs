using Bot.Perception;
using DeadworksManaged.Api;
using MetaBot.Model;
// n2 22:40 ruling (N5_STRUCTURE_HP_SIGHT, default OFF): enemy structure HP in the leash-plan / native-aim captures.
// Shrine HP always; Guardian / Walker / Patron / base guardian HP only while seen (this frame's own sight grants
// VisibleResources) or the team's LAST-SEEN value with VisibleHealthAt = when it was seen. Never a fresh unseen read:
// unseen live native values are overwritten (remembered value or null) BEFORE the perception boundary scopes them.
// The minimap percent (m_vecFOWEntities) is not read (rule 3 waits for n4's receipt).
internal static class StructureHpSight
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_STRUCTURE_HP_SIGHT")=="1";
    private static readonly StructureHealthMemory Memory=new();
    private static float nextReceipt;private static int live,remembered,always,none,notGated;private static float maxAge,sumAge;
    private static readonly Dictionary<string,int> RememberedByRole=new();

    internal static ObservedEntity Apply(int team,uint handle,ObservedEntity observed,ref VisibilityEvidence v)
    {
        float now=GlobalVars.CurTime;string? role=observed.StructureRole;
        var rule=StructureHealthSight.RuleFor(role);
        if(rule==StructureHealthRule.NotGated){notGated++;Receipt(now);return observed;}
        bool seen=v.State==Visibility.Visible&&v.Fields.HasFlag(PolicyField.VisibleResources);
        var sample=new StructureHealthSample(observed.VisibleHealth,observed.VisibleMaximumHealth,observed.VisibleHealthFraction,now);
        var admission=StructureHealthSight.Admit(Memory,team,handle,role,seen,sample,now);
        switch(admission.Source)
        {
            case StructureHealthSource.AlwaysTransmitted:
                always++;v=v with{Fields=v.Fields|PolicyField.VisibleResources};observed=observed with{VisibleHealthAt=now};break;
            case StructureHealthSource.Live:
                live++;observed=observed with{VisibleHealthAt=now};break;
            case StructureHealthSource.Remembered:
                remembered++;float age=admission.Age??0;maxAge=MathF.Max(maxAge,age);sumAge+=age;RememberedByRole[role!]=RememberedByRole.GetValueOrDefault(role!)+1;
                v=v with{Fields=v.Fields|PolicyField.VisibleResources};
                observed=observed with{VisibleHealth=admission.Sample.Health,VisibleMaximumHealth=admission.Sample.Maximum,VisibleHealthFraction=admission.Sample.Fraction,VisibleHealthAt=admission.Sample.SeenAt};break;
            default:
                // Gated and never seen by our team: no HP at all (the boundary would null it; this makes it explicit).
                none++;v=v with{Fields=v.Fields&~PolicyField.VisibleResources};
                observed=observed with{VisibleHealth=null,VisibleMaximumHealth=null,VisibleHealthFraction=null,VisibleHealthAt=null};break;
        }
        Receipt(now);
        return observed;
    }

    private static void Receipt(float now)
    {
        if(now<nextReceipt&&now>=nextReceipt-2)return;
        nextReceipt=now+1;if(live+remembered+always+none+notGated==0)return;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_STRUCTURE_HP_SIGHT",new{time=now,tick=GlobalVars.TickCount,live,remembered,alwaysTransmitted=always,noHp=none,notGated,
            rememberedByRole=RememberedByRole.ToDictionary(x=>x.Key,x=>x.Value),meanRememberedAge=remembered>0?sumAge/remembered:(float?)null,maxRememberedAge=remembered>0?maxAge:(float?)null,
            memoryEntries=Memory.Count,minimapPercent="not read (n2 rule 3: needs n4's m_vecFOWEntities receipt)",
            scope="enemy structure HP admissions in leash-plan/native-aim captures since the last row; shrine always; towers seen or team last-seen with VisibleHealthAt; never a fresh unseen read"});
        live=remembered=always=none=notGated=0;maxAge=sumAge=0;RememberedByRole.Clear();
    }
}
