using System.Reflection;
using System.Text.Json;
using DeadworksManaged.Api;

// N5_CONFIG_RECEIPT (n2 14:10, smoke 140): at plugin load, UNCONDITIONALLY, log which source tip this DLL was built
// from and the effective in-process value of every N5_* flag, so a silent fixture can be told apart from "flag not
// delivered" or "old DLL deployed". It is written to the server console (always captured, independent of the evidence
// journal) and to the journal. It reads only; it sets nothing.
public sealed class ConfigReceipt : N5PluginBase
{
    public override string Name => "ConfigReceipt";
    // The keys the observe fixture and the observer read, listed even when absent (null = not in the environment).
    internal static readonly string[] Keys={"N5_VALVE_REPLICA_CAPTURED_STAND","N5_OBSERVE_FIXTURE","N5_OBSERVE_FIXTURE_SEATS","N5_OBSERVE_FIXTURE_LANE","N5_NATIVE_BRAIN_OBSERVE","N5_VALVE_REPLICA","N5_LEASHING_SLICE","N5_LANE_AUTOSTART",
        "N5_PROBE_AUTOSTART","N5_M1_SIX_V_SIX","N5_EVIDENCE_COMPLETIONS_FILE"};
    internal static object Receipt(bool isReload)
    {
        var asm=typeof(ConfigReceipt).Assembly;
        string? Meta(string k)=>asm.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(a=>a.Key==k)?.Value;
        string? file=null;DateTime? written=null;try{file=asm.Location;written=File.GetLastWriteTimeUtc(file);}catch{}
        var env=Environment.GetEnvironmentVariables().Keys.Cast<object>().Select(k=>k.ToString()!).Where(k=>k.StartsWith("N5_",StringComparison.Ordinal))
            .OrderBy(k=>k,StringComparer.Ordinal).ToDictionary(k=>k,k=>Environment.GetEnvironmentVariable(k));
        return new{isReload,buildTip=Meta("N5BuildTip"),buildDirty=Meta("N5BuildDirty"),mvid=asm.ManifestModule.ModuleVersionId,dll=file,dllWrittenUtc=written,
            keys=Keys.ToDictionary(k=>k,k=>Environment.GetEnvironmentVariable(k)),
            inProcess=new{observeFixture=ObserveFixture.Enabled,nativeBrainObserve=NativeBrainObserver.Enabled,zipConditionAlign=MetaBot.ReplicaControlFlag.ZipInterruptGate,replicaDisable=new{buy=MetaBot.ReplicaDisable.Buy,abilities=MetaBot.ReplicaDisable.Abilities},replicaControl=new{requested=MetaBot.ReplicaControlFlag.Requested,enabled=MetaBot.ReplicaControlFlag.Enabled,refusal=MetaBot.ReplicaControlFlag.Refusal,bypassEnv=Bot.Utility.ValveReplica.ReplicaBypassEnv.Receipt(Environment.GetEnvironmentVariable),seatingRefusal=MetaBot.ReplicaControlFlag.Enabled?MetaBot.ReplicaControl.SeatingRefusal():null,arriveRelease=MetaBot.ReplicaControlFlag.ArriveRelease,arrivalCompletes=MetaBot.ReplicaControlFlag.ArrivalCompletes,nativeLaneInput=MetaBot.ReplicaControlFlag.NativeLaneInput,yieldEnds=MetaBot.ReplicaControlFlag.YieldEnds,goalNavSnap=MetaBot.ReplicaControlFlag.GoalNavSnap,goalNavSnapDiagnostic="N5_REPLICA_GOAL_NAV_SNAP default OFF; diagnostic, not Valve's snap",team2Executor=MetaBot.ReplicaControlFlag.Enabled?Bot.Utility.ValveReplica.ReplicaSeating.Team2Executor(Environment.GetEnvironmentVariable("N5_LEASH_TEAM2_EXECUTOR")):null},leash=LeashingNativeController.Enabled},
            allN5=env,scope="load-time config receipt: build tip + effective N5_* values; read-only"};
    }
    protected override void OnLoadCore(bool isReload)
    {
        object r;try{r=Receipt(isReload);}catch(Exception e){r=new{isReload,error=e.GetType().Name+": "+e.Message};}
        Console.WriteLine("N5_CONFIG_RECEIPT "+JsonSerializer.Serialize(r));
        try{EvidenceJournalWorker.EnqueueDiagnostic("N5_CONFIG_RECEIPT",r);}catch{}
    }
}
