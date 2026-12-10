namespace Bot.Utility.ValveReplica;
// n2 06:57 / n1 06:59 ruling: REPLICA_CONTROL applies only to actors on the Delegation executor (runs 164 to 166 ran with CONTROL NOT APPLIED because none was seated).
// Native AI stays ON for everyone (N5_LEASH_NATIVE_AIM=1); team 2 alone is seated on Delegation; team 3 is added natively, unowned and unregistered, as the Valve reference.
// This is the pure decision behind the launch refusal (LaunchRefusal) and the runtime guard (Check), so it can be tested without the game. It mirrors no Valve behaviour.
public static class ReplicaSeating
{
    public const double GraceSeconds=20.0;
    // The launch check: null when the configuration can seat team 2 on Delegation, else the reason it cannot.
    public static string? LaunchRefusal(bool leashFixture,bool nativeAim,string team2Executor,bool tracePath=true)
        =>!tracePath?"needs N5_LEASH_TRACE_FILE (Register throws without it, so no actor could ever be seated)"
        :!leashFixture?"needs N5_LEASHING_SLICE=1 (the Delegation executor lives in the leash fixture)"
        :!nativeAim?"needs N5_LEASH_NATIVE_AIM=1 (native AI stays ON; Delegation requires it)"
        :!string.Equals(team2Executor,"delegation",StringComparison.OrdinalIgnoreCase)?"needs team 2 on the delegation executor (N5_LEASH_TEAM2_EXECUTOR=delegation, or unset under REPLICA_CONTROL)":null;
    // The runtime check, called each frame while CONTROL is on: Seated once every expected team-2 actor runs on Delegation; ZeroSeated once the grace has passed with none.
    // Run 167 (53595ef) lesson: nothing started the fixture (N5_PROBE_AUTOSTART=0) and the 20 s grace ran from plugin load, before any bot existed.
    // The grace now runs from the roster being complete (sinceRoster null until then); a roster that never completes is its own verdict after FixtureGraceSeconds.
    public const double FixtureGraceSeconds=60.0;
    public enum Verdict{Waiting,Seated,ZeroSeated,Partial,NoFixture}
    public static Verdict Check(int seatedOnDelegation,int expected,double? sinceRoster,double sinceStart)
        =>expected>0&&seatedOnDelegation>=expected?Verdict.Seated
        :sinceRoster is not{} r?(sinceStart<FixtureGraceSeconds?Verdict.Waiting:Verdict.NoFixture)
        :r<GraceSeconds?Verdict.Waiting
        :seatedOnDelegation==0?Verdict.ZeroSeated:Verdict.Partial;
    // Team 2's executor name under CONTROL: Delegation unless the operator named another (which the launch check then refuses).
    public static string Team2Executor(string? env)=>string.IsNullOrEmpty(env)?"delegation":env;
}
