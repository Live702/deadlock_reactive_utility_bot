using System.Numerics;
namespace Bot.Utility.ValveReplica;
// Rule 17 RETRIEVE_IDOL's Director idol assignment, DERIVED (n8 18:55; 0x872cb0): for each alive idol, the NEAREST
// candidate player within citadel_bot_director_idol_care_distance (4500 u; strict, first in list wins ties) is assigned it.
// Open in the decode, so handled by AGREEMENT (decided only when every reading gives the same answer, else Unknown):
//  - the distance metric of 0xe31b00 (2-D or 3-D);
//  - the candidate list (our bots only, or all players). In observe-mode reference runs every player is a bot, so both
//    lists are the same set there.
// No alive idol -> rule 17 FALSE exactly (n8).
public readonly record struct ValveIdol(uint Id,Vector3 Position,bool Alive);
public readonly record struct ValveIdolCandidate(uint Id,Vector3 Position,bool Alive,bool IsBot);
public static class ValveIdolAssignment
{
    public const float CareDistance=4500f;
    static float D(Vector3 a,Vector3 b,bool threeD){var d=a-b;if(!threeD)d.Z=0;return d.Length();}
    // The idol assigned to `self` under one reading (metric, list), or null when none is.
    public static uint? Assigned(IReadOnlyList<ValveIdol> idols,IReadOnlyList<ValveIdolCandidate> cands,uint self,bool threeD,bool botsOnly,float reach=CareDistance)
    {
        foreach(var idol in idols)
        {
            if(!idol.Alive)continue;
            uint? best=null;float bd=float.MaxValue;
            foreach(var c in cands)
            {
                if(!c.Alive||botsOnly&&!c.IsBot)continue;
                float d=D(c.Position,idol.Position,threeD);
                if(d<reach&&d<bd){bd=d;best=c.Id;}       // strict reach and strict nearer: the first in list order wins ties
            }
            if(best==self)return idol.Id;
        }
        return null;
    }
    // true = assigned an idol under every reading; false = under none (or no alive idol); null = the readings disagree.
    public static bool? IsAssigned(IReadOnlyList<ValveIdol>? idols,IReadOnlyList<ValveIdolCandidate>? cands,uint self,float reach=CareDistance)
    {
        if(idols is null||cands is null)return null;
        if(!idols.Any(i=>i.Alive))return false;
        var rs=new[]{(true,true),(true,false),(false,true),(false,false)}.Select(r=>Assigned(idols,cands,self,r.Item1,r.Item2,reach) is not null).Distinct().ToArray();
        return rs.Length==1?rs[0]:null;
    }
}
