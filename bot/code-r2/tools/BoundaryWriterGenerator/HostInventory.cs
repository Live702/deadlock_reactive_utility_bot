using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;

internal static class HostInventory
{
    // Loads metadata and reads no field VALUES. In particular, it never creates
    // a plugin, runs an EntryPoint or invokes an SDK/native method.
    internal static void Write(string assemblyPath,string managedDirectory,string output)
    {
        string full=Path.GetFullPath(assemblyPath),managed=Path.GetFullPath(managedDirectory);
        AssemblyLoadContext.Default.Resolving+=(context,name)=>
        {
            foreach(string folder in new[]{Path.GetDirectoryName(full)!,managed})
            {
                string candidate=Path.Combine(folder,name.Name+".dll");
                if(File.Exists(candidate))return context.LoadFromAssemblyPath(candidate);
            }
            return null;
        };
        var assembly=AssemblyLoadContext.Default.LoadFromAssemblyPath(full);
        var actor=assembly.GetType("LeashingNativeController+Actor",true)!;
        // Exact Actor members in the existing preState/plannedState/outputs.
        // Profile bytes are an immutable lifecycle sidecar; native wrappers are
        // explicitly excluded instead of recursively introspected.
        string[] rootFields=["Handle","Controller","Team","Lane","Life","Decision","Activity","Focus","LastFace","TargetAt","EnteredAt",
            "CommittedGoal","CommittedLife","CommittedAt","SelfPoseKnown","WasAlive","NextPlan","Front","FrontObservedTick","FrontObservedTime","FrontAuditId",
            "Wave","OwnGuardian","EnemyGuardian","Home","Range","Dps","Bullet","WeaponBound","WeaponRangeVerified","Scene","Belief","Preview","Runner",
            "HoldHistory","HotStove","HotView","HotLife","HotPending","HotCancelNative","HotTriggerTick","HotResponseTick","SeenStompUntil","VisibleWalkerAt",
            "LastStructureDamage","StructureRetreatBonus","StructureIncomingBonus","StructureWindupBonus","StructureRouteCost","Executor","DelegationUrgentRevision",
            "DelegationThreatOverride","Delegation","NativeAdmissionTick","NativeChosen","NativeInputTick","NativeInputCalls","NativeWorldMove","NextContext",
            "NativeOrder","NativeFacingOrder","PathGoal","RouteActivity","NavLife","BootstrapDone","BootstrapActive","BootstrapAttempts","NeedsJump","NextPath",
            "Admitted","Targets","Combatants","Positions","Proposals","PositionTrace","DangerTerms","CommitmentCosts","Options","ActivityTerms","ActivityApproximate","OptionTrace","StructureHazards"];
        var seen=new HashSet<Type>();var pending=new Queue<Type>();var roots=new List<object>();var skipped=new List<object>();var unsupported=new List<object>();
        void Root(string label,Type type){roots.Add(new{label,type=type.FullName});pending.Enqueue(type);}
        foreach(string name in rootFields)
        {
            var field=actor.GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)??throw new MissingFieldException(actor.FullName,name);
            Root("Actor."+name,field.FieldType);
        }
        var port=actor.GetField("Port",BindingFlags.Instance|BindingFlags.NonPublic)!.FieldType;
        foreach(string property in new[]{"Parameters","OverBudgetCost","Command","TargetChoice"})
        {
            var member=port.GetProperty(property,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
            if(member==null)unsupported.Add(new{owner=port.FullName,member=property,reason="port root property not found"});
            else Root("Port."+property,member.PropertyType);
        }
        var scheduler=assembly.GetType("LeashingNativeController",true)!.GetField("Scheduler",BindingFlags.Static|BindingFlags.NonPublic)!;
        Root("Scheduler",scheduler.FieldType);
        foreach(string name in new[]{"PolicyFrame","LaneGeometry","PositionWeights","PositionShot","PositionNetTerms","HoldPositionTerms",
            "UnknownContributionPrior","SelectionResult","DelegationNativeState"})
        {
            var matches=assembly.GetTypes().Where(t=>t.Name==name).ToArray();
            if(matches.Length==1)Root(name,matches[0]);else unsupported.Add(new{owner="root",member=name,reason="root type not uniquely resolved"});
        }
        var entries=new List<object>();
        while(pending.TryDequeue(out var type))
        {
            if(!seen.Add(type))continue;
            if(type.IsPrimitive||type.IsEnum||type==typeof(string)||type.Namespace=="System.Numerics")
            {entries.Add(new{name=type.FullName,kind=type.IsEnum?"enum":"scalar",fields=Array.Empty<object>()});continue;}
            if(type.IsArray)
            {pending.Enqueue(type.GetElementType()!);entries.Add(new{name=type.FullName,kind="array",element=type.GetElementType()!.FullName});continue;}
            if(type.IsGenericType&&(type.Namespace?.StartsWith("System.Collections",StringComparison.Ordinal)==true
                ||type.GetGenericTypeDefinition()==typeof(Nullable<>)||type.FullName!.StartsWith("System.ValueTuple`",StringComparison.Ordinal)))
            {
                foreach(var argument in type.GetGenericArguments())pending.Enqueue(argument);
                entries.Add(new{name=type.FullName,kind="container",arguments=type.GetGenericArguments().Select(t=>t.FullName).ToArray()});continue;
            }
            if(type.Namespace?.StartsWith("MetaBot.",StringComparison.Ordinal)!=true
                &&type.FullName is not "LeashingNativeController+DelegationNativeState")
            {unsupported.Add(new{owner=type.FullName,member="*",reason="non-domain type requires explicit writer"});continue;}
            var fields=new List<object>();
            for(Type? current=type;current!=null&&current!=typeof(object);current=current.BaseType)
                foreach(var field in current.GetFields(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly))
                {
                    if(field.Name.Contains("ReadSink",StringComparison.Ordinal)
                        ||field.FieldType.FullName is "MetaBot.Decision.Activities.IActivity" or "MetaBot.Decision.Activities.IActivityFaultSink")
                    {skipped.Add(new{owner=type.FullName,member=field.Name,reason="existing v1 audit/runner interface exclusion; explicit Running still required"});continue;}
                    fields.Add(new{name=field.Name,type=field.FieldType.FullName,declaring=field.DeclaringType!.FullName});pending.Enqueue(field.FieldType);
                }
            entries.Add(new{name=type.FullName,kind="domain",fields});
        }
        var result=new{schema="raw-host-writer-inventory-v1",metadataOnly=true,nativeCalls=0,
            assemblySHA256=Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(full))),roots,types=entries,skipped,unsupported,
            scope="type/field inventory only; does not assert writers generated, full logical shape or native fidelity"};
        using(var stream=new FileStream(output,FileMode.CreateNew))JsonSerializer.Serialize(stream,result,new JsonSerializerOptions{WriteIndented=true});
        Console.WriteLine(JsonSerializer.Serialize(new{metadataOnly=true,roots=roots.Count,types=entries.Count,skipped=skipped.Count,unsupported=unsupported.Count,output}));
    }
}
