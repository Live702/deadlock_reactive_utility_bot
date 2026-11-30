using System.Numerics;
namespace Bot.Utility.ValveReplica;
// N5_VALVE_REPLICA spec 3 (n8 _scratch/valve-replica/spec/2026.11.28-12.59_spec_valve-push-lane-stand.md): the PUSH_LANE
// stand point on 6882, re-implemented from the prose only. Pure: the host supplies the lane node(s), the two front
// positions, the base points, the fallback lane-path point and the safety / reachability tests; every random draw comes
// from the seeded IValveRandom (one per bot, per n2), so a seed replays a game exactly.
public static class ValveLaneData
{
    public const float MetresToUnits=39.3701f;                          // the spec's x 39.3701 (and / 0.0254)
    public const float EngageLaneSideDist=200;                          // engage_lane_side_dist default (profile +0x2c), not authored
    // Numeric audit: SafeSpot converts metres by DIVIDING by 0.0254 (spec 3: "/ 0.0254 -> 236 u and 276 u"); the stand pull-back
    // MULTIPLIES by 39.3701 (spec 3 LaneFront). The two differ in the last float digit; each site uses its own operation.
    public const float InchesPerMetreDivisor=.0254f;
    public static float SafeSpotMetres(float metres)=>metres/InchesPerMetreDivisor;
    // n2 19:59 audit: every site whose cited decode DIVIDES by 0.0254 (0x3d75e0, the teamsense range, SafeSpot) uses this.
    public static float MetresDivided(float metres)=>metres/InchesPerMetreDivisor;
    public const float SafeSpotTargetRadius=6/.0254f,SafeSpotSafetyRadius=7/.0254f;   // 236.22 u / 275.59 u
    public const int SafeSpotSamplesMin=1,SafeSpotSamplesMax=3;
    public const float FallbackPathMin=250,FallbackPathMax=750;         // the fallback walker's window (0x8a9da0)
    public const float SafetyDistanceDefaultMetres=5;                   // constructor default (profile +0x34)
}

// The lane facts for one bot at one plan. Null = absent / invalid in Valve's terms.
public readonly record struct ValveLaneFacts(
    Vector3 Pawn, Vector3 OwnBase,
    Vector3? NearestLaneNode,          // 0xc3f1a0: the lane node nearest the pawn for its team and lane
    Vector3? NodeOneStepTowardBase,    // 0xc3e0b0: that node stepped one node toward our base
    Vector3? OwnFront,                 // this team's front-table entry for the lane (writer not decoded: by use, our wave front)
    Vector3? EnemyFront,               // the ENEMY team's entry for the same lane
    Vector3? FallbackPathPoint,        // first lane-path point the walker accepts within 250..750 u (host; acceptance rule Unknown)
    Vector3? EnemyBase);               // 0xa1e7f0(GameRules, enemy team): the fallback of the fallback (inference)

// SafeSpot (0x823360) tests; internals of the safety test are Unknown, so the host supplies both.
public interface IValveSpotTests
{
    bool IsSafe(Vector3 point,float safetyRadius);
    bool Reachable(Vector3 point);
    // n8 16:57 (SafeSpot danger score, CORE): SafeSpot SCORES every sample and keeps the best. The curve, the same-team sign
    // and the 0.127 veto distance are open, so the host supplies the score; the default maps IsSafe to 0 / -1000 (the
    // objective veto value), which reproduces the first-safe pick when every safe sample scores alike.
    float Score(Vector3 point,float safetyRadius)=>IsSafe(point,safetyRadius)?0:-1000;
    // n8 17:21: when a sample's coin flip is 0 the sample is first snapped to the nearest lane-path node (0x8a7d40 ...).
    Vector3 SnapToLaneNode(Vector3 point)=>point;
    // n8 19:51: the threat set is gathered ONCE per SafeSpot call around S' (radii from R_s, R_safe); null score = Unknown.
    void Begin(Vector3 sPrime,float targetRadius,float safetyRadius){}
    float? ScoreOrNull(Vector3 point,float safetyRadius)=>Score(point,safetyRadius);
}

public static class ValveSafeSpot
{
    // 1..3 samples around S within 236 u; first safe AND reachable wins, else S itself. The sample distribution is not
    // decoded beyond "random draws within the target radius": we draw a uniform angle and a uniform radius (inference).
    public readonly record struct Result(Vector3 Point,int Samples,int Chosen,bool Unknown=false);   // Chosen -1 = none passed, S returned; Unknown = a deciding score was unread
    public static Result Pick(Vector3 s,IValveRandom rng,IValveSpotTests tests,float targetRadius=ValveLaneData.SafeSpotTargetRadius,float safetyRadius=ValveLaneData.SafeSpotSafetyRadius)
        =>PickWith(s,rng,tests,targetRadius,safetyRadius,ValveLaneData.SafeSpotSamplesMin,ValveLaneData.SafeSpotSamplesMax);
    // The difficulty profile's SafeSpot fields (profile +0xd8 / +0xdc in metres, +0xe4 / +0xe8 samples) as Valve reads them.
    public static Result Pick(Vector3 s,IValveRandom rng,IValveSpotTests tests,ValveDifficulty d)
        =>PickWith(s,rng,tests,ValveLaneData.SafeSpotMetres(d.SafeSpotTargetRadius),ValveLaneData.SafeSpotMetres(d.SafeSpotSafetyRadius),d.SafeSpotSamplesMin,d.SafeSpotSamplesMax);
    // I-2 CORRECTED (n8 16:58, 0x823360): RandomInt for the count; then per sample THREE RandomFloat(lo, hi): #1 is added to x,
    // #2 to y (a uniform SQUARE offset, not polar), #3 is drawn and DISCARDED; then one RandomInt(0, 1) (unused here). Four
    // draws per sample keep the stream aligned with Valve's. The square's half-width is the target radius and the discarded
    // draw's range is taken as the same (INTERPRETED: the bounds are not stated beyond "within the target radius").
    static Result PickWith(Vector3 s,IValveRandom rng,IValveSpotTests tests,float targetRadius,float safetyRadius,int min,int max)
    {
        // n8 17:21 DECODED: the best score starts at the score of S itself; a sample replaces it only if STRICTLY greater (ties
        // keep the earlier, S first); unreachable samples are skipped; if nothing beats S, the output is S unchanged.
        // Per sample: RandomFloat x, RandomFloat y (a square offset), a discarded RandomFloat, then RandomInt(0, 1): 0 = snap
        // the sample to the nearest lane-path node first, 1 = the raw offset.
        tests.Begin(s,targetRadius,safetyRadius);
        int n=rng.Int(min,max);int best=-1;float? s0=tests.ScoreOrNull(s,safetyRadius);bool unknown=s0 is null;float bestScore=s0??0f;Vector3 bestPoint=s;
        for(int i=0;i<n;i++)
        {
            float dx=rng.Float(-targetRadius,targetRadius),dy=rng.Float(-targetRadius,targetRadius);
            rng.Float(-targetRadius,targetRadius);   // #3: drawn, discarded
            int coin=rng.Int(0,1);
            var c=new Vector3(s.X+dx,s.Y+dy,s.Z);
            if(coin==0)c=tests.SnapToLaneNode(c);
            if(!tests.Reachable(c))continue;         // 0x54de00
            if(tests.ScoreOrNull(c,safetyRadius) is not{} sc){unknown=true;continue;}   // draws stay aligned; the pick is Unknown
            if(sc>bestScore){bestScore=sc;best=i;bestPoint=c;}
        }
        return new(bestPoint,n,best,unknown);
    }
}

public static class ValveLaneFront
{
    // LaneFront (0x826a20): P = our front pulled back along the lane toward our base by the safety distance.
    public static bool TryGet(in ValveLaneFacts f,float safetyMetres,out Vector3 p,out Vector3 dir)
    {
        p=default;var v=f.OwnBase-f.Pawn;
        Vector3? n=f.NearestLaneNode;
        if(n is{} node&&(node-f.OwnBase).LengthSquared()>v.LengthSquared())n=f.NodeOneStepTowardBase??node;   // node is beyond us: one step toward base
        dir=n is{} m&&(m-f.Pawn).LengthSquared()>0?Vector3.Normalize(m-f.Pawn):v.LengthSquared()>0?Vector3.Normalize(v):Vector3.Zero;
        if(f.OwnFront is not{} front)return false;
        p=front+dir*safetyMetres*ValveLaneData.MetresToUnits;
        return true;
    }
}

public static class ValveLaneFrontExact
{
    // n8 2026.11.30-05.34 section 2 (static, 6882/6883 same RVAs): O = F + dir x s x 39.3701, where F is the own-team front for the
    // lane, s the profile's safety_distance_behind_ally_creeps in metres, and dir the pull-back direction. Valve takes dir from
    // a zipline-node finder (0xc3f1a0) whose reference point is the 3 floats LEFT in StandPoint's stack slot before the call,
    // so dir is NOT reproducible from game state (n8 Unknown 1). The replica takes n8's option (a), the no-node answer
    // unit3D(B - pawn), with B our own base point; a zero vector stays zero. The error this adds is bounded by 2 x s x 39.3701
    // (394 / 158 / 0 u for easy / medium / hard). No own front (lane missing, or its entry invalid) returns false, as Valve does.
    public static bool TryGet(in ValveLaneFacts f,float safetyMetres,out Vector3 p)
    {
        p=default;
        if(f.OwnFront is not{} front)return false;
        var v=f.OwnBase-f.Pawn;
        var dir=v.LengthSquared()>0?Vector3.Normalize(v):Vector3.Zero;
        p=front+dir*safetyMetres*ValveLaneData.MetresToUnits;
        return true;
    }
}

public static class ValveStandPoint
{
    // FrontOnly: the own front is valid but the enemy front Q is not, so the side offset is skipped and P goes to SafeSpot unchanged.
    public enum Source : byte { FrontSide, FallbackPath, FallbackEnemyBase, None, FrontOnly }
    public readonly record struct Result(Source Source,Vector3? Point,Vector3? Front,float SideOffset,Vector3? Unsnapped,bool Unknown=false);
    // StandPoint (0x829e20). exact selects n8's 05.34 relation (ChooseExact); the default keeps the earlier one.
    public static Result Choose(in ValveLaneFacts f,ValveDifficulty d,IValveRandom rng,IValveSpotTests tests,bool exact=false)
    {
        if(exact)return ChooseExact(f,d,rng,tests);
        if(ValveLaneFront.TryGet(f,d.SafetyDistanceBehindAllyCreeps,out var p,out _)&&f.EnemyFront is{} q&&(q-p).LengthSquared()>0)
        {
            var lane=Vector3.Normalize(q-p);                          // 3-D
            var side=new Vector3(lane.Y,-lane.X,0);
            side=side.LengthSquared()>0?Vector3.Normalize(side):Vector3.Zero;
            float r=rng.Float(-d.EngageLaneSideDist,d.EngageLaneSideDist);   // profile +0x2c (default 200), fresh each call
            var s=p+side*r;
            var ss=ValveSafeSpot.Pick(s,rng,tests,d);
            return new(Source.FrontSide,ss.Point,p,r,s,ss.Unknown);
        }
        if(f.FallbackPathPoint is{} fp)return new(Source.FallbackPath,fp,null,0,fp);
        if(f.EnemyBase is{} eb)return new(Source.FallbackEnemyBase,eb,null,0,eb);
        return new(Source.None,null,null,0,null);
    }
    // n8 2026.11.30-05.34 section 3 (static). P comes from LaneFront. Q is the enemy team's front for the same lane.
    //  - Q valid: d = unit3D(Q - P) (zero when the length is zero), perpendicular = unit3D(d.y, -d.x, 0), r = one draw in
    //    [-w, +w] with w = engage_lane_side_dist, P' = P + perpendicular x r. The draw happens even when d is zero.
    //  - Q missing or invalid: the side offset is skipped (no draw) and P goes to SafeSpot unchanged. It does NOT fall to the
    //    path walk; that is the branch for an invalid OWN front.
    //  - SafeSpot(P') with the default radii is the stand.
    //  - No own front: the path-walk fallback (section 4) whose result is NOT passed through SafeSpot. The host supplies the
    //    first accepted path point (acceptance rule still Unknown 2); without one, the enemy base, as in the earlier relation.
    public static Result ChooseExact(in ValveLaneFacts f,ValveDifficulty d,IValveRandom rng,IValveSpotTests tests)
    {
        if(ValveLaneFrontExact.TryGet(f,d.SafetyDistanceBehindAllyCreeps,out var p))
        {
            float r=0;var s=p;var source=Source.FrontOnly;
            if(f.EnemyFront is{} q)
            {
                var lane=q-p;lane=lane.LengthSquared()>0?Vector3.Normalize(lane):Vector3.Zero;
                var side=new Vector3(lane.Y,-lane.X,0);
                side=side.LengthSquared()>0?Vector3.Normalize(side):Vector3.Zero;
                r=rng.Float(-d.EngageLaneSideDist,d.EngageLaneSideDist);
                s=p+side*r;source=Source.FrontSide;
            }
            var ss=ValveSafeSpot.Pick(s,rng,tests,d);
            return new(source,ss.Point,p,r,s,ss.Unknown);
        }
        if(f.FallbackPathPoint is{} fp)return new(Source.FallbackPath,fp,null,0,fp);
        if(f.EnemyBase is{} eb)return new(Source.FallbackEnemyBase,eb,null,0,eb);
        return new(Source.None,null,null,0,null);
    }
}

public static class ValveLaneGoal
{
    // D3 (n8 17:37): the chooser goal G1 that Valve writes to brain +0x1714 at re-selection, PRE-snap: the stand (already
    // through SafeSpot), or for a leg (2-D d > 1300) SafeSpot(pawn + 1300 x unit3D(stand - pawn)). It is the value to compare
    // with Valve's logged +0x1714 (never the navigator's post-snap goal or waypoints). Null only when there is no stand.
    public static Vector3? PreSnapGoal(in Result r)=>r.Target;
    public enum Verdict : byte { Push, PushLeg, Arrived, NoStand }
    public readonly record struct Result(Verdict Verdict,Vector3? Target,ValveStandPoint.Result Stand,float Distance2D,bool Unknown=false);   // Unknown: a SafeSpot score was unread
    // LaneGoal (0x81da20), the push gate: legs of at most 1300 u (2-D test, 3-D step), arrived inside 250 u (2-D), where
    // the ladder falls through to SCHED_MOVE_WITHOUT_GOAL.
    // LaneGoal's decoded distance test on a GIVEN stand G (no StandPoint, no draw, no SafeSpot): > 1300 u (2-D) a leg toward G,
    // >= 250 u push to G, else arrived. Used with Valve's captured G1 (split (a)); the leg's SafeSpot is not applied here.
    public static Result FromStand(Vector3 pawn,Vector3 g,ValveStandPoint.Result replicaStand)
    {
        float d2=MathF.Sqrt((g.X-pawn.X)*(g.X-pawn.X)+(g.Y-pawn.Y)*(g.Y-pawn.Y));
        if(d2>ValveBrainData.MaxPathDistance)return new(Verdict.PushLeg,pawn+Vector3.Normalize(g-pawn)*ValveBrainData.MaxPathDistance,replicaStand,d2);
        return new(d2>=ValveBrainData.MinLanePathDistance?Verdict.Push:Verdict.Arrived,g,replicaStand,d2);
    }
    public static Result Evaluate(in ValveLaneFacts f,ValveDifficulty d,IValveRandom rng,IValveSpotTests tests,bool exactStand=false)
    {
        var st=ValveStandPoint.Choose(f,d,rng,tests,exactStand);
        if(st.Point is not{} g)return new(Verdict.NoStand,null,st,float.NaN);
        float d2=MathF.Sqrt((g.X-f.Pawn.X)*(g.X-f.Pawn.X)+(g.Y-f.Pawn.Y)*(g.Y-f.Pawn.Y));
        if(d2>ValveBrainData.MaxPathDistance)
        {
            var leg=f.Pawn+Vector3.Normalize(g-f.Pawn)*ValveBrainData.MaxPathDistance;
            var lg=ValveSafeSpot.Pick(leg,rng,tests,d);
            return new(Verdict.PushLeg,lg.Point,st,d2,st.Unknown||lg.Unknown);
        }
        if(d2>=ValveBrainData.MinLanePathDistance)return new(Verdict.Push,g,st,d2,st.Unknown);
        return new(Verdict.Arrived,g,st,d2,st.Unknown);   // D3 (n8 17:37): G1 = brain +0x1714 still holds the stand when LaneGoal returns false
    }
}
