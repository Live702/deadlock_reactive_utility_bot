using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Bot.Replay.Production;
// Optional test-only sidecar: never changes the legacy output row schema.
internal static class L5ReadAudit
{
    internal static StreamWriter? Output;
    private static JsonElement packet;
    private static JsonElement? expected,actual;
    private static string? result;
    private static JsonElement[] expectedClocks=[],actualClocks=[];
    internal static string Hash(string s)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
    internal static void Begin(JsonElement value){packet=value;expected=actual=null;result=null;expectedClocks=actualClocks=[];}
    internal static void Reads(JsonElement e,JsonElement a,JsonElement[] rawExpected,JsonElement[] rawActual){expected=e.Clone();actual=a.Clone();
        bool Clock(JsonElement t)=>t.GetProperty("name").GetString() is "GlobalVars.TickCount" or "GlobalVars.CurTime";
        expectedClocks=rawExpected.Where(Clock).Select(x=>x.Clone()).ToArray();actualClocks=rawActual.Where(Clock).Select(x=>x.Clone()).ToArray();}
    internal static bool RouteDuplicateOnly(JsonElement[] before,JsonElement[] after)
    {
        if(!L5Lifecycle.Enabled||before.Length!=after.Length+1)return false;
        string Key(JsonElement x)=>x.GetProperty("name").GetString()+":"+TapeJson.Write(x.GetProperty("value"));
        int at=0;while(at<after.Length&&Key(before[at])==Key(after[at]))at++;
        if(before[at].GetProperty("name").GetString()!="pawn.Position"||!before.Take(at).Any(x=>Key(x)==Key(before[at])))return false;
        return before.Where((_,i)=>i!=at).Select(Key).SequenceEqual(after.Select(Key));
    }
    internal static void Verdict(string value)=>result=value;
    internal static void End()
    {
        if(Output is null)return;
        Output.WriteLine(TapeJson.Write(new{schema="l5-read-audit-v1",actor=packet.GetProperty("actor").GetUInt32(),life=packet.GetProperty("life").GetUInt32(),tick=packet.GetProperty("tick").GetInt32(),phase=packet.GetProperty("phase").GetString(),packetSHA256=Hash(packet.GetRawText()),inputsSHA256=Hash(packet.GetProperty("inputs").GetRawText()),complete=expected.HasValue&&actual.HasValue,expectedReads=expected,actualReads=actual,expectedClockReads=expectedClocks,actualClockReads=actualClocks,declaredClockClass="D_L5_CAPTURED_CLOCK_REUSE",clockValuesValidated=expected.HasValue&&actual.HasValue,verdict=result}));
    }
}
