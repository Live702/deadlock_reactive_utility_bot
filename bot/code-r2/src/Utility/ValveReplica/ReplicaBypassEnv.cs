namespace Bot.Utility.ValveReplica;
// n2 07:05 B3b / n7 07:04 item 2 hole 3: four env-gated early returns in NativeAim.Plan run BEFORE the replica order is applied and are not
// gated by ReplicaControlFlag. Each sends a Delegation actor's locomotion somewhere other than the replica. All default OFF, but the run
// manifest's fixed env list does not print them, so "unset" is not shown today. Under REPLICA_CONTROL any of them being "1" refuses the launch.
public static class ReplicaBypassEnv
{
    // Each key with the NativeAim.cs early return it enables (line numbers read at 4f6c7cf).
    public static readonly (string Key,string Bypass)[] Keys=
    {
        ("N5_RUNE_PLATFORM_ACCESS","RunePlatformOwnsClimb (NativeAim.cs:131)"),
        ("N5_URN","UrnOwnsLocomotion (NativeAim.cs:137)"),
        ("N5_HOLD_DELIVERY","ApplyHoldFrame (NativeAim.cs:142)"),
        ("N5_PHASE_ZIPLINE","TryZiplineTravel (NativeAim.cs:165)"),
    };
    // Null when none is "1"; else the reason, naming every key that is.
    public static string? Refusal(Func<string,string?> env)
    {
        var on=Keys.Where(k=>env(k.Key)=="1").Select(k=>$"{k.Key}=1 ({k.Bypass})").ToArray();
        return on.Length==0?null:"REPLICA_CONTROL refuses to launch with a locomotion bypass on: "+string.Join("; ",on);
    }
    // The receipt value for ConfigReceipt: the raw value of every key (null printed as "unset"), so "off" is shown, not assumed.
    public static IReadOnlyDictionary<string,string> Receipt(Func<string,string?> env)
        =>Keys.ToDictionary(k=>k.Key,k=>env(k.Key)??"unset");
}
