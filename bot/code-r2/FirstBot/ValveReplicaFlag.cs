namespace MetaBot;
// N5_VALVE_REPLICA (USER 12:52): switches on the shadow replica of Valve's bot brain. The pure re-implementation lives in src/Utility/ValveReplica;
// n6 owns the host adapter and the schedule ladder (n1 12:56 split). Default OFF. N5_REPLICA_CONTROL builds on it (ReplicaControlFlag.Refusal) and refuses
// the two input modes below, because they read values Valve's own brain wrote.
internal static class ValveReplicaFlag
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_VALVE_REPLICA")=="1";
    // n1 12:59 rule (A): EXACT inputs = Valve's own captured values for every fair-tagged / substitute input (default OFF = FAIR).
    internal static readonly bool ExactInputs=Environment.GetEnvironmentVariable("N5_VALVE_REPLICA_EXACT_INPUTS")=="1";
    // Split (a) (n2 / n8 18:01): Valve's captured stand G1 (+0x1714) is the replica's stand input. Default OFF.
    internal static readonly bool CapturedStand=Environment.GetEnvironmentVariable("N5_VALVE_REPLICA_CAPTURED_STAND")=="1";
    // N5_VALVE_REPLICA_NATIVE_FRONT_DROP (n2 09:29:56): the lane front is dropped to the floor as native does (z+128, trace from z+8 down 2000, a miss keeps the raised point) instead of taking the nearest lane node's z. Default OFF.
    internal static readonly bool NativeFrontDrop=Environment.GetEnvironmentVariable("N5_VALVE_REPLICA_NATIVE_FRONT_DROP")=="1";
    // Candidate A (n1 178): the front-drop trace ignores the structure the front was built from. Needs NativeFrontDrop. Default OFF. INTERPRETED until n8 decodes the native ignored entity.
    internal static readonly bool FrontDropIgnoreStructure=NativeFrontDrop&&Environment.GetEnvironmentVariable("N5_VALVE_REPLICA_FRONT_DROP_IGNORE_STRUCTURE")=="1";
    internal static Bot.Utility.ValveReplica.ValveInputMode Mode=>ExactInputs?Bot.Utility.ValveReplica.ValveInputMode.Exact:Bot.Utility.ValveReplica.ValveInputMode.Fair;
}
