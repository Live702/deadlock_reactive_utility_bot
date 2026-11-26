using System.Diagnostics;
using MetaBot.Decision;
using MetaBot.Decision.Camps;
using MetaBot.Model;
internal static class RefreshFixture
{
    internal static void Run(Action<bool,string> check,SideCampProfile profile,CampDefinition definition)
    {
        var limit=new CampRefreshLimiter();check(!limit.TryStart(1,float.NaN,false),"refresh refuses nonfinite clock");
        check(!limit.TryStart(1,0,true),"full plans exclude added refresh");check(limit.TryStart(2,0,false)&&!limit.TryStart(2,0,false),"only one added observer in a tick");
        for(int i=1;i<32;i++)check(limit.TryStart(i+2,i/100f,false),"bounded rolling-second capacity");
        check(!limit.TryStart(40,.5f,false)&&limit.TryStart(64,1,false),"33rd refresh rejected until oldest is a second old");
        check(limit.TryStart(0,0,false),"clock reset clears scheduling history, not observation memory");
        int captures=0,rays=0,deniedAttempts=0,fullPlans=0,heroAdmissions=0,complete=0;double totalWall=0;
        var process=Process.GetCurrentProcess();TimeSpan cpu=process.TotalProcessorTime;long benchmark=Stopwatch.GetTimestamp();
        for(int repeat=0;repeat<50;repeat++)
        {
            var limiter=new CampRefreshLimiter();var budget=new SharedTraceBudget();
            var rosters=Enumerable.Range(0,6).Select(_=>new CampRoster(definition)).ToArray();
            var cohorts=Enumerable.Range(0,6).Select(_=>new CampSensingCohort()).ToArray();var orders=Enumerable.Range(0,6).Select(_=>new CampRefreshOrder()).ToArray();
            float[] attempted=Enumerable.Repeat(float.NegativeInfinity,6).ToArray();
            for(int a=0;a<6;a++){cohorts[a].Focus(definition.Id);for(int i=0;i<3;i++)cohorts[a].Offer(i,(uint)(100+a*10+i));}
            var idsBuffer=new uint[2];
            for(int tick=0;tick<640;tick++)
            {
                float now=tick/64f;int actor=tick%13;bool main=actor<6;var seen=new List<CampObservation>(2);budget.BeginTick(now,[10u,11u,12u,13u,14u,15u]);
                CampObservation Observation(int slot)=>new((uint)(10+actor),(uint)(100+actor*10+slot),tick,now,definition.Slots[slot],definition.Subclass,true,true,Estimate.From(142,SourceId.Admission));
                if(main)
                {
                    if(repeat==0)fullPlans++;
                    if(budget.Spend((uint)(10+actor),"leash-plan",now)&&repeat==0)heroAdmissions++;
                    uint[] ids=cohorts[actor].Handles.ToArray();Array.Sort(ids,(a,b)=>cohorts[actor].Compare(a,b,rosters[actor].Members));
                    if(budget.Spend((uint)(10+actor),"leash-plan",now))seen.Add(Observation((int)(ids[0]-(100+actor*10))));
                }
                else
                {
                    actor=Enumerable.Range(0,6).Where(a=>now-attempted[a]>=.1f).OrderBy(a=>attempted[a]).ThenBy(a=>a).FirstOrDefault(-1);
                    if(actor<0||!limiter.TryStart(tick,now,false))continue;
                    attempted[actor]=now;Span<uint> ids=idsBuffer;long before=budget.NativeTraces((uint)(10+actor),"leash-plan");int count=orders[actor].Select(cohorts[actor],rosters[actor].Members,now,ids);
                    if(repeat==0)captures++;
                    for(int i=0;i<count;i++)
                    {
                        bool spent=budget.Spend((uint)(10+actor),"leash-plan",now);if(repeat==0&&spent)rays++;
                        if(spent)seen.Add(Observation((int)(ids[i]-(100+actor*10))));
                    }
                    check(budget.NativeTraces((uint)(10+actor),"leash-plan")-before<=2,"same2-ray actor/consumer quota on refresh");
                }
                rosters[actor].Capture((uint)(10+actor),1,tick,now,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(seen),profile);
                if(repeat==0&&rosters[actor].Complete)complete++;
            }
            check(rosters.All(r=>r.Members.ToArray().All(m=>m.Handle!=0)),"supplied visible cohort binds all6 actors");
        }
        totalWall=Stopwatch.GetElapsedTime(benchmark).TotalMilliseconds;process.Refresh();double cpuMs=(process.TotalProcessorTime-cpu).TotalMilliseconds;
        var deniedRoster=new CampRoster(definition);var deniedCohort=new CampSensingCohort();deniedCohort.Focus(definition.Id);for(int i=0;i<3;i++)deniedCohort.Offer(i,(uint)(100+i));var deniedOrder=new CampRefreshOrder();
        var deniedIds=new uint[2];
        for(int tick=0;tick<10;tick++){Span<uint> ids=deniedIds;deniedAttempts+=deniedOrder.Select(deniedCohort,deniedRoster.Members,tick/64f,ids);deniedRoster.Capture(10,1,tick,tick/64f,[],profile);}
        check(deniedAttempts==20&&!deniedRoster.Complete&&deniedRoster.Members.ToArray().All(m=>m.Handle==0),"denied probes NEVER renew HP/identity or create completeness");
        Span<uint> retry=stackalloc uint[2];var attemptedIds=new HashSet<uint>();
        for(int t=0;t<3;t++){int n=deniedOrder.Select(deniedCohort,deniedRoster.Members,1+t/64f,retry);for(int i=0;i<n;i++)attemptedIds.Add(retry[i]);}
        check(attemptedIds.Count==3,"failed unseen member cannot starve other live members");
        check(captures<=320&&rays<=640&&fullPlans==heroAdmissions&&complete>0,"added rate bounded; ordinary hero coverage preserved; actual strict roster completes in supplied-visible fixture");
        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{fixture="camp-refresh-six-observer-supplied-visibility",simulatedSeconds=10,captures,addedCapturesPerSecond=captures/10f,chargedNativeProbeModel=rays,addedProbeModelPerSecond=rays/10f,fullPlans,heroAdmissions,completeCaptures=complete,
            benchmarkTicks=50*640,processCpuMs=cpuMs,processCpuMsPerTick=cpuMs/(50*640),wallMsPerTick=totalWall/(50*640),nativeCpu="NOT MEASURED: no engine; native adapter logs actual wall cost and charged native probes for smoke"}));
    }
}
