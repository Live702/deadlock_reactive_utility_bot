namespace Bot.Utility.ValveReplica;

// n1 08:2x (n8: native reads the WORKING lane m_pBot+0x4990; n9: it differs from the controller's AssignedLane on 1,151 rows).
// Which lane number the hosted think receives. Reads only fields the observer already reads (NativeFields.WorkingLane, plausibility-checked).
public static class ValveLaneInput
{
    // control=false: the shadow's long-standing order (working, brain, assigned).
    // control=true, workingLane=false: the controller's own AssignedLane only (the current CONTROL behaviour, unchanged).
    // control=true, workingLane=true (N5_REPLICA_WORKING_LANE): the working lane when it was read and plausible, else AssignedLane.
    //   The brain lane stays excluded under control: it is Valve's think output (C4).
    public static int? Choose(bool control,bool workingLane,int? working,int? brain,int? assigned)
        =>!control?working??brain??assigned
        :workingLane&&working is{} w?w:assigned;
}
