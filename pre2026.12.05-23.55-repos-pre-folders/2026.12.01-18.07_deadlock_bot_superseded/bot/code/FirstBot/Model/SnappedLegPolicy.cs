using System.Numerics;
namespace MetaBot.Model;
// Pure shortening policy: each proposal is snapped and checked again by the caller.
public static class SnappedLegPolicy
{
    public const float Cap=1000;
    public static bool WithinCap(Vector3 start,Vector3 goal)=>
        float.IsFinite(Vector3.DistanceSquared(start,goal)) && Vector3.DistanceSquared(start,goal)<=Cap*Cap;
    public static Vector3 Shorten(Vector3 start,Vector3 seed,int attempt)=>
        Vector3.Lerp(start,seed,MathF.Pow(.75f,attempt+1));
    public static float FallbackProgress(float actor,int candidate)=>MathF.Max(0,actor-200-candidate*100);
    public static string Status(string nativeStatus)=>nativeStatus switch
    {
        "leg-over-1000-or-invalid"=>"rejected-distance",
        "frame-token-busy" or "retreat-priority-pending"=>"rejected-token",
        "failed-pair-cached"=>"cached-failure",
        _=>nativeStatus
    };
}

public sealed class RetreatFallbackDecision
{
    public int Candidate {get;private set;}=-1;
    public float From {get;private set;}
    public bool Pending=>Candidate>=0 && Candidate<3;
    public void Begin(float progress){if(Candidate<0){Candidate=0;From=progress;}}
    public void CompleteAttempt(string status){if(status!="rejected-token" && Pending)Candidate++;}
    public void Reset()=>Candidate=-1;
}
