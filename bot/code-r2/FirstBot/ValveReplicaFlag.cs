namespace MetaBot;
// N5_VALVE_REPLICA (USER 12:52): the pure re-implementation lives in src/Utility/ValveReplica; n6 owns the host adapter
// and the schedule ladder (n1 12:56 split). Default OFF; nothing reads it yet.
internal static class ValveReplicaFlag
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_VALVE_REPLICA")=="1";
    // n1 12:59 rule (A): EXACT inputs = Valve's own captured values for every fair-tagged / substitute input (default OFF = FAIR).
    internal static readonly bool ExactInputs=Environment.GetEnvironmentVariable("N5_VALVE_REPLICA_EXACT_INPUTS")=="1";
    // Split (a) (n2 / n8 18:01): Valve's captured stand G1 (+0x1714) is the replica's stand input. Default OFF.
    internal static readonly bool CapturedStand=Environment.GetEnvironmentVariable("N5_VALVE_REPLICA_CAPTURED_STAND")=="1";
    // n1 06:08 (n7): n8's 05.34 StandPoint / LaneFront relation (ValveStandPoint.ChooseExact). Default OFF.
    internal static readonly bool StandExact=Environment.GetEnvironmentVariable("N7_VALVE_STAND_EXACT")=="1";
    internal static Bot.Utility.ValveReplica.ValveInputMode Mode=>ExactInputs?Bot.Utility.ValveReplica.ValveInputMode.Exact:Bot.Utility.ValveReplica.ValveInputMode.Fair;
}
