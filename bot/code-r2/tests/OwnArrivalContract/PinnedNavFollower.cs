// Verbatim NavPathFollower from Deadworks d210ecf2 managed/DeadworksManaged.Api/Nav.cs:50-116.
using System.Numerics;
public sealed class NavPathFollower {
	/// <param name="path">Path to follow.</param>
	/// <param name="arriveRadius">Distance that counts as reaching a waypoint.</param>
	public NavPathFollower(NavPath path, float arriveRadius = 40f) {
		Path = path;
		ArriveRadius = arriveRadius;
		Index = path.Waypoints.Count > 1 ? 1 : path.Waypoints.Count;
	}

	/// <summary>Path being followed.</summary>
	public NavPath Path { get; }

	/// <summary>Distance that counts as reaching a waypoint.</summary>
	public float ArriveRadius { get; set; }

	/// <summary>Index in <see cref="NavPath.Waypoints"/> of the next waypoint.</summary>
	public int Index { get; private set; }

	/// <summary>True once the last waypoint is reached.</summary>
	public bool IsFinished => Index >= Path.Waypoints.Count;

	/// <summary>Next waypoint, or null once finished.</summary>
	public NavWaypoint? Target => IsFinished ? null : Path.Waypoints[Index];

	/// <summary>Skips reached waypoints and returns the next one's position, or null at the end.</summary>
	public Vector3? Update(Vector3 position) {
		var waypoints = Path.Waypoints;
		while (Index < waypoints.Count) {
			var target = waypoints[Index].Position;
			if (Flat(target - position).Length() <= ArriveRadius) {
				Index++;
				continue;
			}
			// Gone past it: closer to the next waypoint than it is.
			if (Index + 1 < waypoints.Count && waypoints[Index + 1].Traverse == NavTraverse.Ground) {
				var leg = Flat(waypoints[Index + 1].Position - target);
				if (leg.LengthSquared() > 0f && Vector2.Dot(Flat(position - target), leg) > 0f) {
					Index++;
					continue;
				}
			}
			return target;
		}
		return null;
	}

	/// <summary>True when the next waypoint is close, more than a step up, and reached by a jump or climb.</summary>
	public bool ShouldJump(Vector3 position, float within = 160f) {
		if (Target is not { } target || target.Traverse is not (NavTraverse.Jump or NavTraverse.Climb))
			return false;
		return target.Position.Z - position.Z > 18f && Flat(target.Position - position).Length() <= within;
	}

	/// <summary>Ground-plane distance from <paramref name="position"/> to the leg being walked.</summary>
	public float DistanceFromPath(Vector3 position) {
		if (IsFinished || Index == 0)
			return Flat(Path.End - position).Length();
		var a = Flat(Path.Waypoints[Index - 1].Position);
		var b = Flat(Path.Waypoints[Index].Position);
		var p = Flat(position);
		var ab = b - a;
		float t = ab.LengthSquared() > 0f ? Math.Clamp(Vector2.Dot(p - a, ab) / ab.LengthSquared(), 0f, 1f) : 0f;
		return Vector2.Distance(p, a + ab * t);
	}

	private static Vector2 Flat(Vector3 v) => new(v.X, v.Y);
}
