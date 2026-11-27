using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
using Bot.Contracts;
using Bot.Perception;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Motor;
using MetaBot.Model;
using Kind=MetaBot.Decision.EntityKind;

internal sealed record Input(int Tick,float Time,uint Actor=1,uint Target=2,Vector3? Eye=null,Vector3? Endpoint=null,
    Vector3? Angles=null,float? Fov=90,bool Enabled=true,bool ActorAlive=true,bool TargetAlive=true,bool TargetValid=true,
    float Fraction=1,bool Solid=false,bool HitTarget=false,int Clip=2,bool Reload=false,bool NativeAim=false,
    Vector3? Mins=null,Vector3? Maxs=null,bool CollisionValid=true,bool TraceThrows=false,
    bool Admitted=true,bool CurrentIntent=true,bool Reaction=true,bool Aligned=true,float PrimaryRange=1000,
    bool MissingObserverLookup=false,string? PreConsumer=null);
internal sealed record Scenario(string Name,Input[] Steps,uint[] Actors);
internal sealed record Observed(Input Input,VisibilityEvidence? Evidence,FiringLease Lease,FireDenial Permit,
    int RayCount,int RayCreates,int HandleLookups,int CacheReuses,object Quota,RayCall[] Queries,string? Error);
internal static class Program
{
    private static readonly JsonSerializerOptions Json=new(){IncludeFields=true,WriteIndented=true,NumberHandling=JsonNumberHandling.AllowNamedFloatingPointLiterals};
    private static string Canonical(object? value)=>JsonSerializer.Serialize(value,Json);
    private static Observed[] Run(Scenario scenario,bool legacy)
    {
        TeamKnowledge.Reset(scenario.Actors);NativeValues.Reset();int reused=0;var rows=new List<Observed>();
        foreach(var f in scenario.Steps)
        {
            GlobalVars.TickCount=f.Tick;GlobalVars.CurTime=f.Time;DeveloperPerception.Enabled=f.Enabled;DeveloperPerception.FieldOfView=f.Fov;LeashAiGuard.NativeAim=f.NativeAim;
            var pawn=new CCitadelPlayerPawn{EntityHandle=f.Actor,EyePosition=f.Eye??Vector3.Zero,EyeAngles=f.Angles??Vector3.Zero,IsAlive=f.ActorAlive,
                AbilityComponent=new(){Primary=new(){Schema=new Schema.CCitadel_Ability_PrimaryWeapon{m_iClip=f.Clip,m_bInReload=f.Reload}}}};
            var target=new CBaseEntity{EntityHandle=f.Target,Position=f.Endpoint??new Vector3(100,0,0),IsAlive=f.TargetAlive,IsValid=f.TargetValid,
                Collision=f.Mins.HasValue||f.Maxs.HasValue?new(){IsValid=f.CollisionValid,Mins=f.Mins??default,Maxs=f.Maxs??default}:null};
            NativeValues.Pawn=pawn;CBaseEntity.Entities[f.Target]=target;
            if(f.MissingObserverLookup)CBaseEntity.Entities.Remove(f.Actor);else CBaseEntity.Entities[f.Actor]=pawn;
            NativeValues.Target=f.Target;NativeValues.Fraction=f.Fraction;NativeValues.Solid=f.Solid;NativeValues.HitTarget=f.HitTarget;NativeValues.TraceThrows=f.TraceThrows;
            if(f.PreConsumer is{} consumer)TeamKnowledge.PreSpend(f.Actor,consumer,f.Time);
            int before=NativeValues.Calls.Count;VisibilityEvidence? evidence=null;FiringLease lease=default;string? error=null;
            try {evidence=legacy?LegacyStep3.LeashFiringAuthority.Observe(pawn,target,out lease):CurrentStep3.LeashFiringAuthority.Observe(pawn,target,out lease);}
            catch(Exception e){error=e.GetType().Name+": "+e.Message;}
            if(evidence?.Source=="leash firing: fresh own-eye Solid|Hitbox line query"&&NativeValues.Calls.Count==before)reused++;
            lease=lease with{Admitted=f.Admitted};
            bool range=legacy?LegacyStep4.LeashExecutionRules.InRange(lease.Origin,lease.Endpoint,f.PrimaryRange):
                new PointRangeAssessmentService().Assess(new(lease.Origin.X,lease.Origin.Y,lease.Origin.Z),new(lease.Endpoint.X,lease.Endpoint.Y,lease.Endpoint.Z),new(f.PrimaryRange)).InRange;
            var permit=lease.Denial(f.Actor,f.Target,f.Tick,lease.Origin,lease.Endpoint,f.CurrentIntent,range,f.Reaction,f.Aligned);
            rows.Add(new(f,evidence,lease,permit,NativeValues.Calls.Count,NativeValues.Creates,NativeValues.Resolves,reused,TeamKnowledge.Snapshot(),NativeValues.Calls.ToArray(),error));
        }
        return rows.ToArray();
    }
    private static IEnumerable<Scenario> Cases()
    {
        int serial=1;Scenario One(string name,Input[] values,uint[]? roster=null)
        {int baseTick=serial++*100;return new(name,values.Select(f=>f with{Tick=f.Tick+baseTick,Time=f.Time+serial*10}).ToArray(),roster??[1]);}
        float[] fractions=[float.NegativeInfinity,-.1f,0,.989f,.99f,.9901f,.995f,.9989f,.999f,1,1.1f,float.NaN,float.PositiveInfinity];
        foreach(var fraction in fractions)foreach(bool solid in new[]{false,true})foreach(bool hit in new[]{false,true})
            yield return One($"trace-{fraction}-{solid}-{hit}",[new(0,0,Fraction:fraction,Solid:solid,HitTarget:hit)]);
        yield return One("cache-time-fov-and-readiness",[new(0,0),new(0,.1f,Fov:80),new(0,.2f,Clip:0),new(0,.3f,Reload:true),new(1,.4f)]);
        yield return One("geometry-target-observer-cache-keys",[new(0,0),new(0,0,Endpoint:new(101,0,0)),new(0,0,Target:3),new(0,0,Actor:4),new(0,0,Actor:4)], [1,4]);
        yield return One("denied-is-not-cached",[new(0,0,NativeAim:true),new(0,0),new(0,0)]);
        yield return One("invalid-result-is-cached",[new(0,0,Fraction:float.NaN),new(0,.1f,Fraction:1),new(1,.2f)]);
        yield return One("clock-rewind-clears-cache",[new(0,0,Fraction:.5f),new(1,.1f),new(0,.2f)]);
        yield return One("trace-exception-does-not-cache",[new(0,0,TraceThrows:true),new(0,0),new(0,0)]);
        yield return One("observer-lookup-not-needed",[new(0,0,MissingObserverLookup:true)]);
        yield return One("body-centre-primary-boundary",[new(0,0,Endpoint:new(1000,0,0),Mins:new(-1,-1,0),Maxs:new(1,1,40))]);
        foreach(var f in new Input[]{new(0,0,Enabled:false),new(0,0,Fov:null),new(0,0,ActorAlive:false),new(0,0,TargetAlive:false),new(0,0,TargetValid:false),
            new(0,0,Eye:new(float.NaN,0,0)),new(0,0,Endpoint:new(float.NaN,0,0)),new(0,0,Angles:new(float.NaN,0,0)),new(0,0,Angles:new(0,180,0)),
            new(0,0,Endpoint:new(2500,0,0)),new(0,0,Endpoint:new(2500.1f,0,0)),new(0,0,Mins:new(0,0,2),Maxs:new(0,0,1)),
            new(0,0,Mins:new(float.NaN,0,0),Maxs:Vector3.One),new(0,0,Mins:new(float.NaN,0,0),Maxs:Vector3.One,CollisionValid:false),
            new(0,0,Admitted:false),new(0,0,CurrentIntent:false),new(0,0,Reaction:false),new(0,0,Aligned:false),new(0,0,PrimaryRange:99),new(0,0,Fov:0)})
            yield return One("early-guard-or-composition-"+serial,[f]);
        yield return One("actual-shared-quota-exhaustion",Enumerable.Range(0,70).Select(i=>new Input(0,0,Target:(uint)i+10,Endpoint:new(100+i,0,0))).Concat([new Input(1,0,Target:90),new Input(2,.1f,Target:91)]).ToArray());
        yield return One("alias-owner-conflict",[new(0,0,PreConsumer:"native-aim-utility-target"),new(0,0),new(1,.1f)]);
        yield return One("three-actor-roster",Enumerable.Range(0,60).Select(i=>new Input(0,0,Actor:(uint)(i%3+1),Target:(uint)(100+i),Endpoint:new(100+i,0,0))).ToArray(),[1,2,3]);
    }
    private static object PortCases()
    {
        int cases=0,failures=0;var details=new List<object>();
        var authority=typeof(CurrentStep3.LeashFiringAuthority);
        var binding=authority.GetField("Binding",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!.GetValue(null)!;
        var identify=binding.GetType().GetMethod("Identify",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!;
        var check=authority.GetMethod("CheckRay",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!;
        foreach(var original in Cases())
        {
            var scenario=original with{Steps=original.Steps.Select(f=>f with{Tick=f.Tick+1_000_000,Time=f.Time+1_000_000}).ToArray()};
            var old=Run(scenario,true);
            if(old.Any(x=>x.Error!=null||x.Evidence?.Source is not ("leash firing: fresh own-eye Solid|Hitbox line query" or "leash firing: dedicated trace deferred")))continue;
            TeamKnowledge.Reset(scenario.Actors);NativeValues.Reset();var actual=new List<object>();var expected=new List<object>();
            foreach(var row in old)
            {
                var f=row.Input;GlobalVars.TickCount=f.Tick;GlobalVars.CurTime=f.Time;LeashAiGuard.NativeAim=f.NativeAim;
                var pawn=new CCitadelPlayerPawn{EntityHandle=f.Actor,EyePosition=row.Lease.Origin};NativeValues.Pawn=pawn;
                CBaseEntity.Entities[f.Actor]=pawn;CBaseEntity.Entities[f.Target]=new(){EntityHandle=f.Target};
                NativeValues.Target=f.Target;NativeValues.Fraction=f.Fraction;NativeValues.Solid=f.Solid;NativeValues.HitTarget=f.HitTarget;
                if(f.PreConsumer is{} consumer)TeamKnowledge.PreSpend(f.Actor,consumer,f.Time);
                var origin=row.Lease.Origin;var endpoint=row.Lease.Endpoint;
                var query=new FireRayQuery((RaySubjectKey)identify.Invoke(binding,[f.Actor])!, (RaySubjectKey)identify.Invoke(binding,[f.Target])!,new(f.Tick),new(origin.X,origin.Y,origin.Z),new(endpoint.X,endpoint.Y,endpoint.Z));
                float fov=f.Fov??throw new InvalidDataException("Ray parity requires the legacy-certified FOV");
                FireRayResult? result=null;string? error=null;
                try{result=(FireRayResult)check.Invoke(null,[pawn,query,new EngineTick(f.Tick),f.Time,fov])!;}
                catch(Exception exception){var cause=exception.InnerException??exception;error=cause.GetType().Name+": "+cause.Message;}
                var evidence=row.Evidence!;
                var reference=new FireRayResult(evidence.State==Visibility.Unknown?KnowledgeState.Unknown:KnowledgeState.Known,evidence.SelfLineOfFire,row.Lease.AdmissionDenial==FireDenial.Deferred,new(f.Tick),evidence.ObservedAt,evidence.Fov??fov);
                actual.Add(new{result,error,rays=NativeValues.Calls.Count,creates=NativeValues.Creates,lookups=NativeValues.Resolves,quota=TeamKnowledge.Snapshot(),queries=NativeValues.Calls.ToArray()});
                expected.Add(new{result=reference,error=(string?)null,rays=row.RayCount,creates=row.RayCreates,lookups=row.HandleLookups,quota=row.Quota,queries=row.Queries});
            }
            bool equal=Canonical(actual)==Canonical(expected);cases++;if(!equal)failures++;details.Add(new{scenario=scenario.Name,verdict=equal?"PASS":"DIVERGED",legacy=expected,current=actual});
        }
        // Core callers may retain an opaque subject identity across ticks. The host's
        // tick-scoped identity allocation must not hide a broken core cache lifetime.
        var rewindScenario=new Scenario("core-stable-identity-clock-rewind",
            [new(9_000_000,0,Fraction:.5f),new(9_000_001,.1f),new(9_000_000,.2f)],[1]);
        var legacyRewind=Run(rewindScenario,true);
        var rewindIo=new PortIo();var rewindService=new SynchronousFireRay(rewindIo,rewindIo);
        var rewindRows=new List<object>();bool rewindPass=true;
        foreach(var row in legacyRewind)
        {
            var f=row.Input;rewindIo.Fraction=f.Fraction;
            var query=new FireRayQuery(new(1),new(2),new(f.Tick),new(0,0,0),new(100,0,0));
            var actual=rewindService.Check(query,new(f.Tick),f.Time,f.Fov!.Value);
            var evidence=row.Evidence!;
            var expected=new FireRayResult(evidence.State==Visibility.Unknown?KnowledgeState.Unknown:KnowledgeState.Known,
                evidence.SelfLineOfFire,row.Lease.AdmissionDenial==FireDenial.Deferred,new(f.Tick),evidence.ObservedAt,evidence.Fov!.Value);
            bool equal=actual==expected&&rewindIo.Spends==row.RayCount&&rewindIo.Traces==row.RayCount;
            rewindPass&=equal;rewindRows.Add(new{tick=f.Tick,expected,actual,legacyRays=row.RayCount,rewindIo.Spends,rewindIo.Traces,equal});
        }
        if(!rewindPass)failures++;
        // New defensive-port behavior has no stale-query entry in legacy Observe,
        // which captures its current tick itself. Assert the declared port contract separately.
        var io=new PortIo();var service=new SynchronousFireRay(io,io);var stale=new FireRayQuery(new(1),new(2),new(10),new(0,0,0),new(100,0,0));
        var unknown=service.Check(stale,new(11),1,90);
        bool stalePass=unknown.State==KnowledgeState.Unknown&&!unknown.Clear&&!unknown.BudgetDenied&&io.Spends==0&&io.Traces==0;
        if(!stalePass)failures++;
        TeamKnowledge.Reset([1]);LeashAiGuard.NativeAim=false;GlobalVars.TickCount=999_999;GlobalVars.CurTime=999_999;
        var key=(RaySubjectKey)identify.Invoke(binding,[1u])!;
        bool spent=((ISynchronousFireRayBudget)binding).TrySpend(key,new(GlobalVars.TickCount-1));
        bool bindingPass=!spent&&TeamKnowledge.Charged==0;if(!bindingPass)failures++;
        return new{cases,failures,clockRewindPort=new{verdict=rewindPass?"PASS":"DIVERGED",scope="stable opaque identities at the public core port, reference from actual legacy authority",rows=rewindRows},stalePort=new{verdict=stalePass?"PASS":"DIVERGED",unknown,io.Spends,io.Traces},staleBinding=new{verdict=bindingPass?"PASS":"DIVERGED",spent,charged=TeamKnowledge.Charged},details};
    }
    private sealed class PortIo:ISynchronousFireRayBudget,IFireRayBinding
    {
        internal int Spends,Traces;internal float Fraction=1;
        public bool TrySpend(RaySubjectKey actor,EngineTick tick){Spends++;return true;}
        public FireRaySample Trace(in FireRayQuery query){Traces++;return new(Fraction,false,false);}
    }
    private static object DiagnosticCases()
    {
        int failures=0;var rows=new List<object>();
        foreach(float eyeX in new[]{0f,-300f,-1700f})foreach(bool retreat in new[]{false,true})foreach(bool outside in new[]{false,true})
        {
            var actor=new DiagnosticActor();if(retreat)actor.Activity=MetaBot.Decision.Selection.ActivityKind.RetreatHeal;
            var target=new Vector3(900,0,0);var previousEye=Vector3.Zero;
            bool cached=LegacyStep4.LeashExecutionRules.InRange(previousEye,target,actor.Range);
            actor.Targets.Add(new(2,LeashTargetClass.Tower,PositionEstimate.From(target,SourceId.Admission),Estimate.From(1,SourceId.Admission),100,cached,default,true));
            var pawn=new CCitadelPlayerPawn{EntityHandle=1,EyePosition=new(eyeX,0,0)};
            var proof=new FiringLease(1,2,101,pawn.EyePosition,target,true,true,true,outside?FireDenial.OutsideObserverRange:FireDenial.None);
            bool old=LegacyDiagnostic.Subject.Proposal(actor,pawn,proof),current=CurrentDiagnostic.Subject.Proposal(actor,pawn,proof);
            if(old!=current)failures++;
            bool freshRange=LegacyStep4.LeashExecutionRules.InRange(pawn.EyePosition,target,actor.Range);
            var fireDenial=proof.Denial(1,2,101,pawn.EyePosition,target,true,freshRange,true,true);
            rows.Add(new{eyeX,retreat,outside,previousTick=100,currentTick=101,cached,freshRange,legacyProposal=old,currentProposal=current,fireDenial,focusUnchanged=actor.Focus==2});
        }
        return new{failures,scope="G04 DIAGNOSTIC ONLY: cached planning proposal for Shot trace; no decision/fire/focus kill credited",rows};
    }
    private static object IdentityGrowth(out int failures)
    {
        var binding=typeof(CurrentStep3.LeashFiringAuthority).GetField("Binding",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!.GetValue(null)!;
        var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
        var identities=(System.Collections.IDictionary)binding.GetType().GetField("identities",flags)!.GetValue(binding)!;
        var handles=(System.Collections.IDictionary)binding.GetType().GetField("handles",flags)!.GetValue(binding)!;
        int before=identities.Count;NativeValues.Reset();TeamKnowledge.Reset([1]);GlobalVars.TickCount=8_000_000;GlobalVars.CurTime=8_000_000;
        DeveloperPerception.Enabled=true;DeveloperPerception.FieldOfView=90;LeashAiGuard.NativeAim=true;
        var pawn=new CCitadelPlayerPawn{EntityHandle=1,EyePosition=default};NativeValues.Pawn=pawn;
        // Same tick preserves all keys required by that tick's exact ray cache.
        for(uint i=0;i<1024;i++)CurrentStep3.LeashFiringAuthority.Observe(pawn,new(){EntityHandle=1_000_000+i,Position=new(100,0,0)},out _);
        int sameTick=identities.Count;failures=sameTick==1025&&handles.Count==sameTick?0:1;
        object previous=identities[(uint)1]!;int maxAcrossTicks=0;
        for(uint i=0;i<4096;i++)
        {
            // Include a clock rewind: tick equality, not monotonic time, defines the lifetime.
            GlobalVars.TickCount=i%2==0?8_000_001+(int)i:7_000_000+(int)i;
            GlobalVars.CurTime=8_000_001+i;
            CurrentStep3.LeashFiringAuthority.Observe(pawn,new(){EntityHandle=2_000_000+i,Position=new(100,0,0)},out _);
            maxAcrossTicks=Math.Max(maxAcrossTicks,identities.Count);
            if(identities.Count!=2||handles.Count!=2||Equals(previous,identities[(uint)1]))failures++;
            previous=identities[(uint)1]!;
        }
        return new{verdict=failures==0?"PASS":"DIVERGED",failures,before,sameTick,maxAcrossTicks,after=identities.Count,
            uniqueNewHandles=5120,ticks=4097,NativeValues.Calls.Count,
            policy="Both identity maps clear at each tick change, matching legacy ray-cache lifetime; opaque IDs never reuse"};
    }
    private static object RangeCases()
    {
        int checks=0;var differences=new List<object>();float[] values=[-1,0,1,5,1000,2500,float.NaN,float.PositiveInfinity,float.NegativeInfinity,float.MaxValue,-float.MaxValue];
        var service=new PointRangeAssessmentService();
        foreach(float eye in values)foreach(float point in values)foreach(float range in values)
        {
            var origin=new Vector3(eye,0,0);var end=new Vector3(point,0,0);bool old=LegacyStep4.LeashExecutionRules.InRange(origin,end,range);
            var actual=service.Assess(new(eye,0,0),new(point,0,0),new(range));checks++;
            if(old!=LeashExecutionRules.InRange(actual))differences.Add(new{kind="range",eye,point,range,old,actual});
        }
        foreach(var eye in new[]{Vector3.Zero,new Vector3(0,float.NaN,0),new Vector3(0,0,float.PositiveInfinity)})
        foreach(var point in new[]{new Vector3(3,4,0),new Vector3(3,4,.01f),new Vector3(0,0,5),new Vector3(0,0,5.01f),new Vector3(1,float.NaN,0),new Vector3(0,0,float.NegativeInfinity)})
        foreach(float range in new[]{0f,5f,-5f,float.MaxValue,float.PositiveInfinity})
        {
            bool old=LegacyStep4.LeashExecutionRules.InRange(eye,point,range);var actual=service.Assess(new(eye.X,eye.Y,eye.Z),new(point.X,point.Y,point.Z),new(range));checks++;
            if(old!=LeashExecutionRules.InRange(actual))differences.Add(new{kind="range-three-dimensional",eye,point,range,old,actual});
        }
        foreach(var kind in Enum.GetValues<Kind>())foreach(bool hasPosition in new[]{false,true})foreach(float alive in new[]{0f,1f,float.NaN})foreach(int team in new[]{2,3})foreach(float x in new[]{0f,1000f,1000.01f,2500f,2500.01f})
        {
            var pos=new Vector3(x,0,0);var fact=new BeliefEntity(2,default,team,kind,hasPosition?PositionEstimate.From(pos,SourceId.Admission):default,Estimate.From(alive,SourceId.Admission),default,Estimate.From(30,SourceId.Admission),default);
            var old=LegacyStep4.LeashTargetProducer.Create(fact,2,Vector3.Zero,2500,1000,20);
            var observation=PerceptionRange.ObserveTarget(Vector3.Zero,pos,2500,1000);
            var current=LeashTargetProducer.Create(fact,2,observation,20);checks++;
            if(old!=current)differences.Add(new{kind="producer",fact,old,current});
        }
        return new{checks,differences};
    }
    private static int Main(string[] args)
    {
        var rows=new List<object>();int failures=0,observations=0,allowed=0,hits=0;
        foreach(var scenario in Cases())
        {
            var old=Run(scenario,true);var current=Run(scenario,false);bool equal=Canonical(old)==Canonical(current);if(!equal)failures++;
            observations+=old.Length;allowed+=old.Count(x=>x.Permit==FireDenial.None);hits+=old[^1].CacheReuses;
            rows.Add(new{scenario=scenario.Name,verdict=equal?"PASS":"DIVERGED",legacy=old,current});
        }
        var port=PortCases();using var portCheck=JsonDocument.Parse(Canonical(port));failures+=portCheck.RootElement.GetProperty("failures").GetInt32();
        var range=RangeCases();using var check=JsonDocument.Parse(Canonical(range));int rangeFailures=check.RootElement.GetProperty("differences").GetArrayLength();failures+=rangeFailures;
        bool layer=typeof(LeashTargetProducer).GetMethods().SelectMany(m=>m.GetParameters()).Any(p=>p.ParameterType==typeof(TargetRangeObservation).MakeByRefType());
        if(allowed==0||hits==0||!layer)failures++;
        var diagnostic=DiagnosticCases();using var diagnosticCheck=JsonDocument.Parse(Canonical(diagnostic));failures+=diagnosticCheck.RootElement.GetProperty("failures").GetInt32();
        var growth=IdentityGrowth(out int identityFailures);failures+=identityFailures;
        var result=new{schema="perception-side-by-side-v1",verdict=failures==0?"PASS":"DIVERGED",failures,scenarios=rows.Count,observations,allowed,cacheReuses=hits,port,range,diagnostic,identityGrowth=growth,layeringContractObservation=layer,
            scope="exact legacy/current authority and legacy range/producer; real SharedTraceBudget and permit composition; native values doubled, no game execution",results=rows};
        int output=Array.IndexOf(args,"--output");if(output>=0)File.WriteAllText(args[output+1],Canonical(result)+"\n");
        Console.WriteLine($"{result.verdict}: {rows.Count} scenarios / {observations} authority observations, permitted={allowed}, cache reuses={hits}, differences={failures}, range differences={rangeFailures}");
        return failures==0?0:1;
    }
}
