using System.Numerics;
namespace Bot.Utility.ValveReplica;
// Rule 12 USE_ZIPLINE_FROM_BASE, hosted (n8 18:19, ZipFromBase 0x81e3f0; gate EXACT n8 19:34). All must hold:
//  1. the pawn HasModifierState(InFriendlyBase 54) (OR mask);
//  2. NOT F for the bot's lane (the Director flag; derived, Unknown until the lane nodes are exact);
//  3. no LIVE current enemy within 30 m 2-D: Valve loads 30.0 (0x1829fb64c) and converts it with 0x3d75e0 (not decoded;
//     n8 to read its constant). Until then the unit value is NOT HOSTED: with a live enemy the condition is Unknown.
//     0x18081e4bb-c3: comiss converted, dist; ja -> fail, so clear iff dist >= converted.
//  4. the gated zipline finder returns a node (team, lane gate, working lane; nearest 3-D);
//  5. GetNearestNav (limit 10000, a literal) succeeds for the node position WITH z REPLACED BY THE PAWN'S z.
// Three-valued AND: any decided false -> false; else any Unknown -> Unknown.
public static class ValveZipFromBase
{
    public const float EnemyClearMetres=30f;   // Valve's literal at 0x1829fb64c (ZipBase-81e3f0.asm, 0x18081e4a6)
    // 0x3d75e0(30) in units: null until n8 decodes it. No unit assumption of ours is used.
    public static float? EnemyClearUnits=>null;
    public static bool? EnemyClear(bool enemy,bool enemyAlive,Vector3? enemyPos,Vector3 pawn,float? clearUnits=null)
    {
        if(!enemy||!enemyAlive)return true;
        clearUnits??=EnemyClearUnits;
        if(enemyPos is not{} e||clearUnits is not{} u)return null;
        float d=Vector2.Distance(new(e.X,e.Y),new(pawn.X,pawn.Y));
        return d>=u;   // 0x18081e4c3: ja (converted > dist) -> fail
    }
    public static bool? And(params bool?[] xs)=>xs.Any(x=>x==false)?false:xs.Any(x=>x is null)?null:true;
    public static bool? Decide(bool? inFriendlyBase,bool? flagF,bool? enemyClear,bool? nodeFound,bool? projects)
        =>And(inFriendlyBase,flagF is null?null:!flagF,enemyClear,nodeFound,nodeFound==false?true:projects);
}
