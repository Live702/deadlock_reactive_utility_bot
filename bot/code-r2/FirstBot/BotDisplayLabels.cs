// Replay labels: team, lane and a per-team slot, e.g. Amber-L1-A1 or Sapphire-L6-S5.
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

    internal static char TeamInitial(int team)=>TeamName(team)[0];

    // Lane is the log lane id (Amber's left is 1; this map uses 1, 4 and 6).
    internal static string Label(int team,int lane,int slot)
    {
        if(lane<=0)throw new ArgumentOutOfRangeException(nameof(lane),lane,"Lane id must be positive");
        if(slot<=0)throw new ArgumentOutOfRangeException(nameof(slot),slot,"Slot is 1-based");
        return $"{TeamName(team)}-L{lane}-{TeamInitial(team)}{slot}";
    }

    // One slot per controller, numbered 1, 2, 3... per team in first-registration order.
    // A respawn (same controller, new pawn and life) keeps its slot, so the label never changes.
    internal sealed class SlotBook
    {
        private readonly Dictionary<uint,(int Team,int Slot)> byController=new();
        private readonly Dictionary<int,int> issued=new();

        internal int Assign(uint controller,int team)
        {
            TeamName(team);
            if(byController.TryGetValue(controller,out var known))
            {
                if(known.Team!=team)throw new InvalidOperationException("Controller changed team; label would be wrong");
                return known.Slot;
            }
            int slot=issued.TryGetValue(team,out var last)?last+1:1;
            issued[team]=slot;byController[controller]=(team,slot);
            return slot;
        }
    }
}
