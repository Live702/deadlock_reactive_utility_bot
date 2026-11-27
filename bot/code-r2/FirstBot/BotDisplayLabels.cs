// Replay labels per USER's lane glossary (root 2026.11.27-14.20_helper_deadlock-lane-glossary.md):
// team + side of mid from that team's own base looking at the enemy base + a number per team-lane,
// e.g. Amber-LeftOfMid-1, Amber-Mid-2, Sapphire-RightOfMid-1 (n1 ruling 2026.11.27).
// Pure (no native types) so it is checked offline. Display only: never read by policy,
// ownership or targeting.
internal static class BotDisplayLabels
{
    internal const int MaxNameBytes=127; // CBasePlayerController.PlayerName is a char[128] inline buffer

    internal static string TeamName(int team)=>team switch
    {
        2=>"Amber",
        3=>"Sapphire",
        _=>throw new ArgumentOutOfRangeException(nameof(team),team,"Only teams 2 (Amber) and 3 (Sapphire) are labelled")
    };

    // Log lane ids to the team-relative side. Verified from run 88 and run 91 geometry (median laning
    // position against respawn-derived bases): lane 1 is Amber's left and Sapphire's right of mid,
    // lane 6 is Amber's right and Sapphire's left, lane 4 is mid.
    internal static string Side(int team,int lane)=>(TeamName(team),lane) switch
    {
        (_,4)=>"Mid",
        ("Amber",1)=>"LeftOfMid",
        ("Amber",6)=>"RightOfMid",
        ("Sapphire",1)=>"RightOfMid",
        ("Sapphire",6)=>"LeftOfMid",
        _=>throw new ArgumentOutOfRangeException(nameof(lane),lane,"Lane id has no verified side of mid")
    };

    internal static string Label(int team,int lane,int number)
    {
        if(number<=0)throw new ArgumentOutOfRangeException(nameof(number),number,"Number is 1-based");
        return $"{TeamName(team)}-{Side(team,lane)}-{number}";
    }

    // One number per controller, 1, 2... per team and lane in first-registration order.
    // A respawn (same controller, new pawn and life) keeps its number, so the label never changes.
    internal sealed class SlotBook
    {
        private readonly Dictionary<uint,(int Team,int Lane,int Number)> byController=new();
        private readonly Dictionary<(int Team,int Lane),int> issued=new();

        internal int Assign(uint controller,int team,int lane)
        {
            Side(team,lane);
            if(byController.TryGetValue(controller,out var known))
            {
                if(known.Team!=team||known.Lane!=lane)throw new InvalidOperationException("Controller changed team or lane; label would be wrong");
                return known.Number;
            }
            int number=issued.TryGetValue((team,lane),out var last)?last+1:1;
            issued[(team,lane)]=number;byController[controller]=(team,lane,number);
            return number;
        }
    }
}
