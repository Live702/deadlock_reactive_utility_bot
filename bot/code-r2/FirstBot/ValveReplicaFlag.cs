namespace MetaBot;
// N5_VALVE_REPLICA (USER 12:52): the pure re-implementation lives in src/Utility/ValveReplica; n6 owns the host adapter
// and the schedule ladder (n1 12:56 split). Default OFF; nothing reads it yet.
internal static class ValveReplicaFlag
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_VALVE_REPLICA")=="1";
}
