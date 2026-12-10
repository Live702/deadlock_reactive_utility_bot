namespace Bot.Utility.ValveReplica;
// n8 06:53 (static, 6883): SCHED_MOVE_WITHOUT_GOAL is one task that waits RandomFloat(1.0, 2.0) s with no interrupts, then the ladder runs again.
// The control's draw is its own seeded hash of (actor, life, index), never Valve's tier0 stream, so a run is reproducible and the draw is logged.
public static class ReplicaWait
{
    public const double MinSeconds=1.0,MaxSeconds=2.0;
    public static double MoveWithoutGoal(uint handle,uint life,int index)
    {
        unchecked
        {
            uint h=handle*2654435761u^life*40503u^(uint)index*2246822519u;
            h^=h>>15;h*=2246822519u;h^=h>>13;h*=3266489917u;h^=h>>16;
            return MinSeconds+(h&0xFFFFFF)/16777216.0*(MaxSeconds-MinSeconds);
        }
    }
}
