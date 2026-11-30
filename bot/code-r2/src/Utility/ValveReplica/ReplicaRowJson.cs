namespace Bot.Utility.ValveReplica;
// The journal writer is System.Text.Json, which THROWS on NaN and +-Infinity and drops the whole row (run 162 lost every CONTROL order row
// to ReplicaEnemyState's -Infinity deadline). Every float that reaches a CONTROL row goes through Fin: non-finite becomes null.
public static class ReplicaRowJson
{
    public static float? Fin(float v)=>float.IsFinite(v)?v:null;
    public static float? Fin(float? v)=>v is{} x&&float.IsFinite(x)?x:null;
    public static double? Fin(double v)=>double.IsFinite(v)?v:null;
    public static float?[] Fin3(float x,float y,float z)=>[Fin(x),Fin(y),Fin(z)];
    // The enemy block of an order row: a fresh actor, or one just reset by OwnDeath/OwnRespawn, has no deadline yet (null, never -Infinity).
    public static object Enemy(ReplicaEnemySnapshot n,int steps,int repicks,string assumptions)
        =>new{steps,repicks,held=n.Enemy,deadline=Fin(n.Deadline),dirty=n.Dirty,seed=n.Seed,interval=Fin(n.Interval),jitter=Fin(n.Jitter),draws=n.DrawCount,
            lastChange=n.LastChange.ToString(),timeEnemyChanged=Fin(n.TimeEnemyChanged),recentDraws=n.RecentDraws.TakeLast(4).Select(d=>new[]{Fin(d.Now),Fin(d.Value)}).ToArray(),assumptions};
}
