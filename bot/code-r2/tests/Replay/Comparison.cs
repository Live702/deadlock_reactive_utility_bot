using System.Text.Json;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
namespace Bot.Replay;
public sealed record ReplayRow(string Schema, string Run, uint Actor, uint Life, int Tick,
    int Phase, int Ordinal, string Verdict, string[] MissingInputs,
    SelectionResult? Selection, LeashCommand? Intent, ScoredOption[] Scores,
    ActivityOutcome? Outcome, Channel Released, long Faults, JsonElement? Controller = null);


public sealed record ComparisonResult(string Verdict, long ComparedRows, long CoveredRows, long UncoveredRows,
    long? FirstDifferenceLine = null, string? Difference = null, string? Left = null, string? Right = null);
public static class Comparison
{
    // JSON number spellings produced by TapeJson preserve float round trips, including -0.
    // Compare the complete canonical row: discrete/intent fields never get epsilon or tick grace.
    public static ComparisonResult Compare(IEnumerable<ReplayRow> left, IEnumerable<ReplayRow> right)
    {
        using var a = left.GetEnumerator(); using var b = right.GetEnumerator();
        long rows = 0, covered = 0, uncovered = 0;
        var orderA = new Dictionary<uint, (uint Life, int Tick, int Phase, int Ordinal)>();
        var orderB = new Dictionary<uint, (uint Life, int Tick, int Phase, int Ordinal)>();
        while (true)
        {
            bool hasA = a.MoveNext(), hasB = b.MoveNext();
            if (!hasA && !hasB) return new(rows == 0 || uncovered > 0 ? "UNCOVERED" : "PASS", rows, covered, uncovered);
            if (hasA != hasB) return new("DIVERGED", rows, covered, uncovered, rows + 1, "emission-count");
            var x = a.Current; var y = b.Current;
            Validate(x); Validate(y); ValidateOrder(x, orderA); ValidateOrder(y, orderB);
            string sx = TapeJson.Write(x), sy = TapeJson.Write(y);
            rows++;
            if (sx != sy) return new("DIVERGED", rows, covered, uncovered, rows, FirstPath(sx, sy), sx, sy);
            if (x.Verdict == "UNCOVERED") uncovered++; else covered++;
        }
    }
    public static IEnumerable<ReplayRow> Read(string path)
    {
        long rows = 0, uncovered = 0; bool complete = false;
        foreach (string line in File.ReadLines(path))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            if (complete) throw new InvalidDataException("Records after completion footer");
            using var doc = JsonDocument.Parse(line);
            var e = doc.RootElement;
            if (e.TryGetProperty("kind", out var kind) && kind.GetString() == "replay-complete-v1")
            {
                if (e.GetProperty("rows").GetInt64() != rows || e.GetProperty("uncovered").GetInt64() != uncovered)
                    throw new InvalidDataException("Trace completion counts do not match");
                if (e.GetProperty("runtime").GetString() != System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription ||
                    e.GetProperty("platform").GetString() != System.Runtime.InteropServices.RuntimeInformation.OSDescription ||
                    e.GetProperty("architecture").GetString() != System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString())
                    throw new InvalidDataException("Trace runtime/platform does not match pinned comparison host");
                complete = true; continue;
            }
            var row = TapeJson.Read<ReplayRow>(line); rows++;
            if (row.Verdict == "UNCOVERED") uncovered++;
            yield return row;
        }
        if (rows != 0 && !complete) throw new InvalidDataException("Incomplete trace: no final completion footer");
    }

    private static void Validate(ReplayRow row)
    {
        if (row.Schema != "leash-slice-trace-v1" || row.Verdict is not ("COVERED" or "UNCOVERED"))
            throw new InvalidDataException("Unsupported trace schema/verdict");
        if (row.Verdict == "COVERED" && (row.Intent is null || row.MissingInputs.Length != 0))
            throw new InvalidDataException("Covered row has missing intent/inputs");
        if (row.Verdict == "UNCOVERED" && (row.Intent is not null || row.MissingInputs.Length == 0))
            throw new InvalidDataException("Uncovered row invents intent or omits reason");
    }
    private static void ValidateOrder(ReplayRow row, Dictionary<uint, (uint Life, int Tick, int Phase, int Ordinal)> previous)
    {
        if (row.Actor == 0 || row.Life == 0 || row.Tick < 0 || row.Phase < 0 || row.Ordinal < 0)
            throw new InvalidDataException("Invalid trace identity");
        if (previous.TryGetValue(row.Actor, out var old) &&
            (row.Life < old.Life || (row.Tick, row.Phase, row.Ordinal).CompareTo((old.Tick, old.Phase, old.Ordinal)) <= 0))
            throw new InvalidDataException("Duplicate or reversed trace identity");
        previous[row.Actor] = (row.Life, row.Tick, row.Phase, row.Ordinal);
    }
    private static string FirstPath(string a, string b)
    {
        using var da = JsonDocument.Parse(a); using var db = JsonDocument.Parse(b);
        string? Find(JsonElement x, JsonElement y, string path)
        {
            if (x.ValueKind != y.ValueKind) return path;
            if (x.ValueKind == JsonValueKind.Object)
            {
                var xs = x.EnumerateObject().ToArray(); var ys = y.EnumerateObject().ToArray();
                if (xs.Length != ys.Length) return path;
                for (int i = 0; i < xs.Length; i++)
                {
                    if (xs[i].Name != ys[i].Name) return path;
                    var hit = Find(xs[i].Value, ys[i].Value, path + "." + xs[i].Name); if (hit != null) return hit;
                }
                return null;
            }
            if (x.ValueKind == JsonValueKind.Array)
            {
                var xs = x.EnumerateArray().ToArray(); var ys = y.EnumerateArray().ToArray();
                if (xs.Length != ys.Length) return path + ".length";
                for (int i = 0; i < xs.Length; i++) { var hit = Find(xs[i], ys[i], path + $"[{i}]"); if (hit != null) return hit; }
                return null;
            }
            return x.GetRawText() == y.GetRawText() ? null : path;
        }
        return Find(da.RootElement, db.RootElement, "$trace") ?? "$trace";
    }
}
