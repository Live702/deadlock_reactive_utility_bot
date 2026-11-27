namespace MetaBot.Model;

// An explicit seat declaration is required. No missing/invalid value means all.
internal sealed class UtilityBoundaryScope
{
    internal readonly record struct Seat(int Team,int Lane);
    private readonly HashSet<Seat> seats=[];
    internal bool Valid {get;private set;}
    internal string? Error {get;private set;}
    internal string Declaration {get;private set;}="";
    internal Seat[] Seats=>seats.OrderBy(s=>s.Team).ThenBy(s=>s.Lane).ToArray();
    internal bool Selects(int team,int lane)=>Valid&&seats.Contains(new(team,lane));
    internal static UtilityBoundaryScope Parse(string? declaration)
    {
        var result=new UtilityBoundaryScope();
        if(string.IsNullOrWhiteSpace(declaration)){result.Error="N5_BOUNDARY_SEATS must explicitly declare one or two team:lane seats";return result;}
        foreach(string token in declaration.Split(','))
        {
            var pair=token.Trim().Split(':');
            if(pair.Length!=2||!int.TryParse(pair[0],out int team)||!int.TryParse(pair[1],out int lane)||team is not(2 or 3)||lane is not(1 or 3 or 4 or 6)||!result.seats.Add(new(team,lane)))
            {result.Error="Invalid or duplicate boundary seat declaration";return result;}
        }
        if(result.seats.Count is<1 or>2){result.Error="This bounded recorder permits one or two declared seats";return result;}
        result.Valid=true;result.Declaration=string.Join(',',result.Seats.Select(s=>$"{s.Team}:{s.Lane}"));return result;
    }
}
