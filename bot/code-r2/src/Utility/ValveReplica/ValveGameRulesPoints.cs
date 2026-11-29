using System.Numerics;
namespace Bot.Utility.ValveReplica;
// Valve's own HOME and BASE points (n2 16:52 / n1: replace the SUBSTITUTES), read READ-ONLY from CCitadelGameRules through
// the existing Deadworks GameRules.Pointer (documented: "Raw pointer to the CCitadelGameRules instance"), under n4's
// native-field conditions: (1) the same version guard (ServerVersion in {6882, 6883}; n8 16:38: the 59 key functions and
// schema offsets are body-identical 6882 -> 6883); (2) pointer / handle validity + try/catch, failure -> null and the
// substitute is used, with the reason logged; (3) each value tagged with its source; (4) no write.
//   HOME (0xa1e8c0, spec 2 / host-inputs 17): a per-team Vector3 at +0x16b8 (team 2) / +0x16c4 (team 3).
//   BASE (0xa1e7f0, host-inputs 25): an ENTITY HANDLE at +0x100 (team 2); +0x104 for team 3 is "presumably the next
//   slot, not decoded" (n8), so team 3's base is tagged INTERPRETED. The base point is that entity's position.
public static class ValveGameRulesOffsets
{
    public const int BaseHandleTeam2=0x100,BaseHandleTeam3=0x104,HomeTeam2=0x16b8,HomeTeam3=0x16c4;
}
public sealed record ValveGameRulesPoints
{
    public int? ServerVersion{get;init;}
    public string? Skipped{get;init;}
    public Vector3? Home2{get;init;} public Vector3? Home3{get;init;}
    public uint? BaseHandle2{get;init;} public uint? BaseHandle3{get;init;}
    public Vector3? Base2{get;init;} public Vector3? Base3{get;init;}
    public string? BaseEntity2{get;init;} public string? BaseEntity3{get;init;}
    public IReadOnlyList<string> Errors{get;init;}=[];
    public Vector3? Home(int team)=>team==2?Home2:team==3?Home3:null;
    public Vector3? Base(int team)=>team==2?Base2:team==3?Base3:null;
    public static readonly IReadOnlyDictionary<string,string> Sources=new Dictionary<string,string>
    {
        ["home2"]="gamerules:+0x16b8",["home3"]="gamerules:+0x16c4",["base2"]="gamerules:+0x100 handle -> entity position",
        ["base3"]="gamerules:+0x104 handle -> entity position (INTERPRETED: next slot, not decoded)",
    };
    // A value is used only if it is plausible; otherwise it is dropped with a reason and the substitute is used.
    public const float MapHalfExtent=16384,MapHeight=8192;
    public static bool Plausible(Vector3 v)=>float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z)
        &&MathF.Abs(v.X)<=MapHalfExtent&&MathF.Abs(v.Y)<=MapHalfExtent&&MathF.Abs(v.Z)<=MapHeight&&v.LengthSquared()>1;
    public static bool PlausibleHandle(uint h)=>h!=0&&h!=0xFFFFFFFFu;
    // The point to use, and its source tag: the exact read when present, else the substitute.
    public static (Vector3? Point,string Source) Choose(Vector3? exact,string exactSource,Vector3? substitute,string substituteSource)
        =>exact is{} e?(e,exactSource):(substitute,substitute is null?"none":substituteSource);
}
