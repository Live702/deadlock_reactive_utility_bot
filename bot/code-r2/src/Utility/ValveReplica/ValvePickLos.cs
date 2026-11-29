using System.Numerics;

namespace Bot.Utility.ValveReplica;

// The final pick's LOS test (brain virtual +0x1030 -> 0xd52fa0), per n8's 18:05 spec; DERIVED (n2 18:04 / 18:07 acceptance).
// Pure parts only: the start point, the hero aim point, the range pre-test and the result rule. The trace itself is run by
// the host through the existing Deadworks trace interface (FirstBot/NativePickLos.cs).
public static class ValvePickLos
{
    public const float EyeForward=24f,HeroAimF=0.75f,ShrunkAimF=0.5f,SlidingAimF=0.25f,MinRadius=0.1f,FallbackRadius=1.0f;
    public const ulong InteractsWith=0x1041;   // raw (bit names not decoded)
    public const byte CollisionGroup=3;
    // AngleVectors forward for (pitch, yaw, roll) in degrees.
    public static Vector3 Forward(Vector3 angles)
    {
        float p=angles.X*MathF.PI/180f,y=angles.Y*MathF.PI/180f;
        return new(MathF.Cos(p)*MathF.Cos(y),MathF.Cos(p)*MathF.Sin(y),-MathF.Sin(p));
    }
    public static Vector3 Start(Vector3 pawnEye,Vector3 brainAbsAngles)=>pawnEye+EyeForward*Forward(brainAbsAngles);
    // Hero pawn: x, y = abs origin; z = origin.z + f (eye.z - origin.z); f = 0.75, 0.5 if ShrunkCharacter, 0.25 if Sliding (later wins).
    public static Vector3 HeroAim(Vector3 origin,Vector3 eye,bool shrunk,bool sliding)
    {
        float f=HeroAimF;if(shrunk)f=ShrunkAimF;if(sliding)f=SlidingAimF;
        return new(origin.X,origin.Y,origin.Z+f*(eye.Z-origin.Z));
    }
    // Other NPCs (no aim attachment): L = C - 0.25 (C - O); point = L + 0.5 (Eye - L).
    public static Vector3 OtherNpcAim(Vector3 worldCenter,Vector3 origin,Vector3 eye){var l=worldCenter-0.25f*(worldCenter-origin);return l+0.5f*(eye-l);}
    public static float Radius(float vdataBeamWidth)=>vdataBeamWidth<MinRadius?FallbackRadius:vdataBeamWidth;
    // R' = R, min'd with m_flSightRangePlayers for a player pawn and m_flSightRangeNPCs for a lane structure; 3-D, fail if d^2 > R'^2.
    public static bool InRange(Vector3 start,Vector3 end,float r,bool playerPawn,bool laneStructure,float sightPlayers,float sightNpcs)
    {
        float rr=r;if(playerPawn)rr=MathF.Min(rr,sightPlayers);if(laneStructure)rr=MathF.Min(rr,sightNpcs);
        return Vector3.DistanceSquared(start,end)<=rr*rr;
    }
    // startsolid fails; fraction 1 passes; hitting the candidate passes; else pass iff |hit - candidate centre| <= its bounding radius.
    public static bool Pass(bool startSolid,float fraction,bool hitIsCandidate,Vector3 hitPosition,Vector3 candidateCenter,float boundingRadius)
    {
        if(startSolid)return false;
        if(fraction>=1f)return true;
        if(hitIsCandidate)return true;
        return Vector3.Distance(hitPosition,candidateCenter)<=boundingRadius;
    }
}
