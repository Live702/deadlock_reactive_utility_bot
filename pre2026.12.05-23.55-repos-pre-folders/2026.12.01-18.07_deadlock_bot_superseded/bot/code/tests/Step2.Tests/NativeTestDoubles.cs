// Deliberately narrow SDK binding doubles. No server, native handles or native
// visibility algorithm is exercised here. Production helpers are linked unchanged.
using System.Numerics;
using MetaBot.Model;
namespace DeadworksManaged.Api
{
    public class CBaseEntity
    {
        public static Dictionary<uint,CBaseEntity> Entities { get; } = new();
        public static int Lookups;
        public bool IsValid { get; set; } = true;
        public static CBaseEntity? FromHandle(uint handle)
        { Lookups++; return Entities.GetValueOrDefault(handle); }
    }
    public sealed class CCitadelPlayerPawn : CBaseEntity
    {
        public Vector3 Eye;
        public int EyeReads;
        public bool ThrowOnEye;
        public Vector3 EyePosition { get { EyeReads++; if(ThrowOnEye)throw new InvalidOperationException("eye"); return Eye; } }
    }
    public readonly record struct NavWaypoint(Vector3 Position);
    public sealed class NavPath(NavWaypoint[] waypoints)
    { public IReadOnlyList<NavWaypoint> Waypoints { get; } = waypoints; }
    public sealed class NavPathFollower(NavPath path,int index=1)
    {
        public NavPath Path { get; } = path;
        public int Index { get; set; } = index;
        public bool IsFinished => Index >= Path.Waypoints.Count;
    }
}
internal static class PolicyPerception
{
    internal static readonly List<string> Calls = new();
    internal static PolicyFrame Frame = new(0,new(1,2,default),[],"test");
    internal static bool Throw;
    internal static DeadworksManaged.Api.CCitadelPlayerPawn? Observer;
    internal static DeadworksManaged.Api.CBaseEntity[]? Candidates;
    internal static PolicyFrame Capture(DeadworksManaged.Api.CCitadelPlayerPawn pawn,
        DeadworksManaged.Api.CBaseEntity[] candidates,string consumer,bool requireSelfShot=false)
    {
        Observer=pawn;Candidates=candidates;Calls.Add(consumer+":"+requireSelfShot);
        if(Throw)throw new InvalidOperationException("capture");
        return Frame;
    }
    internal static void Reset(params ObservedEntity[] admitted)
    {
        Calls.Clear();Observer=null;Candidates=null;Throw=false;
        DeadworksManaged.Api.CBaseEntity.Entities.Clear();DeadworksManaged.Api.CBaseEntity.Lookups=0;
        Frame=new(0,new(1,2,default),admitted,"test");
    }
}
