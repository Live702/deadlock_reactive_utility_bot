using System.Numerics;
namespace Bot.Utility.ValveReplica;
// SUBSTITUTE (n8 host-input points 17 and 25; n2 14:42 / n1 14:5x: no raw GameRules read). Valve's retreat HOME is a
// per-team GameRules vector (+0x16b8 / +0x16c4) and its team BASE point is the entity in GameRules +0x100; neither has an
// existing accessor. The replica uses OUR OWN PATRON's position for both, read through the existing Patron inventory
// accessor live and from the snapshot structures in replay. No fitting: the Patron position is used as is.
public static class ValveHomeSubstitute
{
    public const string Tag="SUBSTITUTE: own Patron for GameRules home (+0x16b8/+0x16c4) and base (+0x100)";
    public static Vector3? BaseFor(Vector3? ownPatron)=>ownPatron;
    public static float? DistanceToHome2D(Vector3 self,Vector3? ownPatron)
        =>ownPatron is{} p?MathF.Sqrt((self.X-p.X)*(self.X-p.X)+(self.Y-p.Y)*(self.Y-p.Y)):null;
}
