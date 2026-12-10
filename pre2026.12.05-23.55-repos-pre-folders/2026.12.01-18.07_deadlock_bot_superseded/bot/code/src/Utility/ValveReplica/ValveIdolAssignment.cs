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
// n8 19:41 (0x872cb0, EXACT candidate set): per team T in {2, 3}, the candidates are ALL player slots of team T (humans and
// bots; no role, lane or bot filter), their hero pawn, alive. d = 3-D abs-origin distance to each idol in the Director's
// list; ONE nearest (pawn, idol) pair per team with d < 4500 STRICT (ties: slot order, then idol order); map[pawn] = idol.
// The map PERSISTS (Director +0x3c0) and is cleared only on the reset branch (+0x3fc > 0), whose TRIGGER is NOT decoded.
public readonly record struct ValveIdolPlayer(int Slot,uint Pawn,int Team,bool Alive,Vector3 Position);
public static class ValveIdolPass
{
    public static (uint Pawn,uint Idol)? Nearest(int team,IReadOnlyList<ValveIdolPlayer> players,IReadOnlyList<ValveIdol> idols,float care=ValveIdolAssignment.CareDistance)
    {
        float best=care;(uint,uint)? pick=null;
        foreach(var p in players.OrderBy(p=>p.Slot))
        {
            if(p.Team!=team||!p.Alive)continue;
            foreach(var i in idols)
            {
                if(!i.Alive)continue;
                float d=Vector3.Distance(p.Position,i.Position);
                if(d<best){best=d;pick=(p.Pawn,i.Id);}   // strict
            }
        }
        return pick;
    }
}
// The replica's copy of the Director's map (n8 19:43): CLEARED and REBUILT once per citadel_bot_team_sensing_tick_interval
// (100) ticks, at tick % interval == 6, and held between rebuilds. So no unbounded history: Unknown (BNE) only before the
// first observed rebuild, after a missed rebuild tick, or while the interval ConVar is unread. Positions are those read on
// the rebuild tick (post-think; the frame-order probe is pending).
public sealed class ValveIdolAssignmentMap
{
    public const int RebuildPhase=6;
    readonly Dictionary<uint,uint> _map=new();int? _last;bool _built;
    public string Reason{get;private set;}="BeforeFirstRebuild";
    public static bool IsRebuildTick(int tick,int interval)=>interval>0&&tick%interval==RebuildPhase;
    public void Observe(int tick,int? interval,IReadOnlyList<ValveIdolPlayer> players,IReadOnlyList<ValveIdol> idols)
    {
        if(interval is not int iv||iv<=0){_built=false;_last=tick;Reason="IntervalUnread";return;}
        if(_built&&_last is int l)for(int t=l+1;t<tick;t++)if(IsRebuildTick(t,iv)){_built=false;Reason="MissedRebuild@"+t;break;}
        _last=tick;
        if(!IsRebuildTick(tick,iv))return;
        _map.Clear();
        foreach(var team in new[]{2,3})
            if(ValveIdolPass.Nearest(team,players,idols) is{} w)_map[w.Pawn]=w.Idol;
        _built=true;Reason="Rebuilt@"+tick;
    }
    public uint? Entry(uint pawn)=>_built&&_map.TryGetValue(pawn,out var i)?i:null;
    public bool? Decide(uint pawn)=>_built?_map.ContainsKey(pawn):null;
}
