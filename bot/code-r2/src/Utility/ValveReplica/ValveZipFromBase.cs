using System.Numerics;
namespace Bot.Utility.ValveReplica;
// Rule 12 USE_ZIPLINE_FROM_BASE, hosted (n8 18:19, ZipFromBase 0x81e3f0; gate EXACT n8 19:34). All must hold:
//  1. the pawn HasModifierState(InFriendlyBase 54) (OR mask);
//  2. NOT F for the bot's lane (the Director flag; derived, Unknown until the lane nodes are exact);
//  3. no LIVE current enemy within 30 m 2-D (0x3d75e0 metres -> units; 30 m = 1181.1 u at 39.37 u / m, INTERPRETED factor:
//     a distance within 1 u of it is Unknown);
//  4. the gated zipline finder returns a node (team, lane gate, working lane; nearest 3-D);
//  5. GetNearestNav (limit 10000, a literal) succeeds for the node position WITH z REPLACED BY THE PAWN'S z.
// Three-valued AND: any decided false -> false; else any Unknown -> Unknown.
public static class ValveZipFromBase
{
    public const float EnemyClearMetres=30f;
    public const float UnitsPerMetre=39.3701f;   // INTERPRETED: 0x3d75e0's factor (n8: "about 1181 u")
    public static float EnemyClearUnits=>EnemyClearMetres*UnitsPerMetre;
    public const float BoundaryBand=1f;
    public static bool? EnemyClear(bool enemy,bool enemyAlive,Vector3? enemyPos,Vector3 pawn)
    {
        if(!enemy||!enemyAlive)return true;
        if(enemyPos is not{} e)return null;
        float d=Vector2.Distance(new(e.X,e.Y),new(pawn.X,pawn.Y));
        if(MathF.Abs(d-EnemyClearUnits)<=BoundaryBand)return null;
        return d>=EnemyClearUnits;
    }
    public static bool? And(params bool?[] xs)=>xs.Any(x=>x==false)?false:xs.Any(x=>x is null)?null:true;
    public static bool? Decide(bool? inFriendlyBase,bool? flagF,bool? enemyClear,bool? nodeFound,bool? projects)
        =>And(inFriendlyBase,flagF is null?null:!flagF,enemyClear,nodeFound,nodeFound==false?true:projects);
}
