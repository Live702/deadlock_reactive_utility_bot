namespace Bot.Utility;
// N5_OBSERVE_FIXTURE_SEATS (n1 / n5 controlled cases, USER 16:38 differential method): how many observe seats to add.
//   unset or "12" -> the full 6v6 (teams 2/3, lanes 1/4/6, two per lane);
//   "0"           -> none (a control: the fixture adds no bots);
//   "1"           -> one Amber seat (team 2, ordinal 0) in N5_OBSERVE_FIXTURE_LANE;
//   "2"           -> a 1v1: one seat per team (ordinal 0) in N5_OBSERVE_FIXTURE_LANE.
// N5_OBSERVE_FIXTURE_LANE: 1, 4 or 6 (default 1), read only for 1 or 2 seats. Anything else REFUSES (null + reason);
// there is no silent fallback to 12.
public static class ObserveFixtureSeats
{
    public static readonly (int Team,int Lane,int Ordinal)[] SixVSix=
        [(2,1,0),(2,1,1),(2,4,0),(2,4,1),(2,6,0),(2,6,1),(3,1,0),(3,1,1),(3,4,0),(3,4,1),(3,6,0),(3,6,1)];
    public static IReadOnlyList<(int Team,int Lane,int Ordinal)>? Select(string? seats,string? lane,out string reason)
    {
        int? l=lane is null or ""?1:int.TryParse(lane,out var v)?v:null;
        switch(seats)
        {
            case null or "" or "12":reason="6v6";return SixVSix;
            case "0":reason="none (control)";return [];
            case "1" or "2":
                if(l is not(1 or 4 or 6)){reason="N5_OBSERVE_FIXTURE_LANE must be 1, 4 or 6, got '"+lane+"'";return null;}
                reason=seats=="1"?$"one seat: team 2 lane {l}":$"1v1: teams 2 and 3 lane {l}";
                return seats=="1"?[(2,l.Value,0)]:[(2,l.Value,0),(3,l.Value,0)];
            default:reason="N5_OBSERVE_FIXTURE_SEATS must be 0, 1, 2 or 12, got '"+seats+"'";return null;
        }
    }
}
