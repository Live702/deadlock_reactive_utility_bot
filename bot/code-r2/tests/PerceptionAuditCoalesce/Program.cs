using System.Numerics;
using MetaBot.Model;
// Perf S3 (n2 22:33): field-read violation coalescing in PerceptionAudit. Console checks, exit code = failures.
int failures=0;void Check(bool ok,string name){Console.WriteLine((ok?"PASS ":"FAIL ")+name);if(!ok)failures++;}
(int rows,IReadOnlyList<object> counts,PolicyFrame frame,PerceptionAudit audit) Run(bool coalesce,int reads)
{
    var rows=new List<object>();
    var audit=new PerceptionAudit(rows.Add){CoalesceFieldReads=coalesce};
    var self=new ObservedEntity(1,2,Vector3.Zero,"Self");
    var tower=new ObservedEntity(7,3,new Vector3(100,0,0),"Structure",Fields:PolicyField.Position|PolicyField.Team|PolicyField.Kind);
    var frame=audit.Issue(new PolicyFrame(1,self,[tower],"test",0,SensingStatus.Ready),"leash-plan",1);
    for(int i=0;i<reads;i++)_=frame.AdmittedEntities[0].VisibleHealth; // VisibleResources not admitted -> unadmitted-field
    return (rows.Count,audit.TakeViolationCounts(),frame,audit);
}
var off=Run(false,50);
Check(off.rows==50,"OFF: every unadmitted read is its own row (today)");
Check(off.counts.Count==0,"OFF: no coalesced counts");
var on=Run(true,50);
Check(on.rows==1,"ON: only the first example row per (reason, consumer, field) is emitted");
Check(on.counts.Count==1&&on.counts[0].ToString()!.Contains("count = 50"),"ON: the count covers all 50 reads (first included)");
Check(on.audit.TakeViolationCounts().Count==0,"ON: counts drain once");
var summary=on.audit.TakeSummary();
var rejections=(Dictionary<string,long>)summary.GetType().GetProperty("rejections")!.GetValue(summary)!;
Check(rejections.GetValueOrDefault("unadmitted-field")==50,"ON: rejection counters still count every read (50)");
var offSummary=off.audit.TakeSummary();
Check(((Dictionary<string,long>)offSummary.GetType().GetProperty("rejections")!.GetValue(offSummary)!).GetValueOrDefault("unadmitted-field")==50,"OFF: rejection counters unchanged (50)");
// S5: the cached encoding appends identical bytes, so the audit chain hash is unchanged.
string Chain(bool cache)
{
    PerceptionAudit.UseEncodingCache=cache;
    var audit=new PerceptionAudit();
    var self=new ObservedEntity(1,2,Vector3.Zero,"Self");
    for(int tick=1;tick<=5;tick++)
    {
        var e=new ObservedEntity(7,3,new Vector3(100,0,0),"Structure",KnowledgeSource:"map-public: public map/HUD knowledge \u00e9 "+tick,Fields:PolicyField.Position|PolicyField.Team|PolicyField.Kind);
        var f=audit.Issue(new PolicyFrame(tick,self,[e],"test",0,SensingStatus.Ready),tick%2==0?"leash-plan":"soul-select",tick);
        _=f.AdmittedEntities[0].Position;_=f.AdmittedEntities[0].Team;_=f.AdmittedEntities[0].VisibleHealth;
        audit.CompleteBeforeTick(tick+1);
    }
    var s=audit.TakeSummary();PerceptionAudit.UseEncodingCache=true;
    return (string)s.GetType().GetProperty("chainHash")!.GetValue(s)!;
}
string cached=Chain(true),plain=Chain(false);
Check(cached==plain&&cached.Length==64,"S5: chain hash identical with and without the encoding cache ("+cached[..12]+")");
Check(Chain(true)==cached,"S5: deterministic across runs (cache warm)");
return failures;
