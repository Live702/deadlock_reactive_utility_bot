using System.Numerics;
using System.Text.Json;
using Bot.Contracts;
using MetaBot.Decision.Activities;
using MetaBot.Model;
namespace Bot.Replay.Production;
// Historical frozen tapes prove only flags-OFF. No trade or forecast facts were captured.
internal static class TowerReplayScope
{
    internal const string Reason="tower flags-ON facts are not captured by this replay schema";
    internal static string? UnsupportedReason=>
        Environment.GetEnvironmentVariable("N5_TOWER_TRADE_FIX")=="1"||
        Environment.GetEnvironmentVariable("N5_PROJECTED_TOWER_KILL")=="1"?Reason:null;
    internal static bool IsHistoricalOffField(object target,string name)=>
        UnsupportedReason is null&&target is LeashScene&&
        name is "PressureOverrideEnabled" or "PressureOverrideTarget" or "PressureOverrideRank";
    internal static void RequireOffState(JsonElement state,JsonElement planned)
    {
        if(UnsupportedReason is{} unsupported)throw new MissingAnswer(unsupported);
        Scan(state);Scan(planned);
    }
    private static void Scan(JsonElement node)
    {
        if(node.ValueKind==JsonValueKind.Array){foreach(var x in node.EnumerateArray())Scan(x);return;}
        if(node.ValueKind!=JsonValueKind.Object)return;
        foreach(var p in node.EnumerateObject())
        {
            if(p.Name is "Trade"&&p.Value.ValueKind!=JsonValueKind.Null)throw new MissingAnswer(Reason);
            if(p.Name is "PressureOverrideEnabled"&&p.Value.ValueKind!=JsonValueKind.False)throw new MissingAnswer(Reason);
            if(p.Name is "PressureOverrideTarget" or "PressureOverrideRank"&&(p.Value.ValueKind!=JsonValueKind.Number||!p.Value.TryGetDouble(out double n)||n!=0))throw new MissingAnswer(Reason);
            Scan(p.Value);
        }
    }
}
internal static partial class ProductionSubject
{
    // Native producer deliberately unavailable: never synthesize an enabled observation.
    private static TowerTradeObservation CaptureTowerTrade(Actor a,PolicyFrame frame,Vector3 eye,IReadOnlySet<uint> grounded)=>
        throw new MissingAnswer(TowerReplayScope.Reason);
}
