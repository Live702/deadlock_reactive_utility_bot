namespace Bot.Utility.ValveReplica;
// n2 06:57 / n1 06:59 ruling: REPLICA_CONTROL applies only to actors on the Delegation executor, and until 167 no actor was ever there (164 to 166 were CONTROL NOT APPLIED).
// Native AI stays ON for everyone (N5_LEASH_NATIVE_AIM=1); team 2 alone is seated on Delegation; team 3 is added natively, unowned and unregistered, as the Valve reference.
// This is the pure decision behind the launch refusal and the runtime guard, so it can be tested without the game.
public static class ReplicaSeating
{
    public const double GraceSeconds=20.0;
    // The launch check: null when the configuration can seat team 2 on Delegation, else the reason it cannot.
    public static string? LaunchRefusal(bool leashFixture,bool nativeAim,string team2Executor)
        =>!leashFixture?"needs N5_LEASHING_SLICE=1 (the Delegation executor lives in the leash fixture)"
        :!nativeAim?"needs N5_LEASH_NATIVE_AIM=1 (native AI stays ON; Delegation requires it)"
        :!string.Equals(team2Executor,"delegation",StringComparison.OrdinalIgnoreCase)?"needs team 2 on the delegation executor (N5_LEASH_TEAM2_EXECUTOR=delegation, or unset under REPLICA_CONTROL)":null;
    // The runtime check, called each frame while CONTROL is on: Seated once every expected team-2 actor runs on Delegation; ZeroSeated once the grace has passed with none.
    public enum Verdict{Waiting,Seated,ZeroSeated,Partial}
    public static Verdict Check(int seatedOnDelegation,int expected,double elapsedSinceStart)
        =>expected>0&&seatedOnDelegation>=expected?Verdict.Seated
        :elapsedSinceStart<GraceSeconds?Verdict.Waiting
        :seatedOnDelegation==0?Verdict.ZeroSeated:Verdict.Partial;
    // Team 2's executor name under CONTROL: Delegation unless the operator named another (which the launch check then refuses).
    public static string Team2Executor(string? env)=>string.IsNullOrEmpty(env)?"delegation":env;
}
