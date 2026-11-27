using System.Security.Cryptography;

namespace MetaBot.Model.BoundaryRaw;

internal readonly record struct RawCheckpoint(uint Actor,uint Life,ulong PlanOrdinal,long CaptureSequence,int Tick);

// WORKER ONLY. These allocations and hashes never run in a producer/tap.
// The independent full-mode bytes are the oracle; applying a patch cannot infer
// omitted state from activity, event names or an older tick.
internal static class RawStateDelta
{
    internal readonly record struct Change(int Offset,byte[] Data);
    internal sealed record Delta(RawCheckpoint Base,long PreviousSequence,byte[] BaseHash,byte[] StateHash,int Length,Change[] Changes);
    internal static Delta Create(in RawCheckpoint checkpoint,long previousSequence,ReadOnlySpan<byte> before,ReadOnlySpan<byte> after)
    {
        var changes=new List<Change>();int at=0;
        while(at<after.Length)
        {
            if(at<before.Length&&before[at]==after[at]){at++;continue;}
            int start=at++;
            while(at<after.Length&&(at>=before.Length||before[at]!=after[at]))at++;
            changes.Add(new(start,after[start..at].ToArray()));
        }
        return new(checkpoint,previousSequence,SHA256.HashData(before),SHA256.HashData(after),after.Length,changes.ToArray());
    }
    internal static byte[] Apply(in RawCheckpoint expectedCheckpoint,long expectedPreviousSequence,ReadOnlySpan<byte> before,Delta delta)
    {
        if(delta.Base!=expectedCheckpoint||delta.PreviousSequence!=expectedPreviousSequence
            ||!SHA256.HashData(before).AsSpan().SequenceEqual(delta.BaseHash))throw new InvalidDataException("delta base identity/chain/hash mismatch");
        if(delta.Length<0||delta.Length>1_048_576)throw new InvalidDataException("delta state length bound");
        var after=new byte[delta.Length];before[..Math.Min(before.Length,after.Length)].CopyTo(after);
        int previousEnd=0;
        foreach(var change in delta.Changes)
        {
            if(change.Offset<previousEnd||change.Data.Length==0||change.Offset>after.Length-change.Data.Length)
                throw new InvalidDataException("delta changes overlap or exceed state bound");
            change.Data.CopyTo(after,change.Offset);previousEnd=change.Offset+change.Data.Length;
        }
        if(!SHA256.HashData(after).AsSpan().SequenceEqual(delta.StateHash))throw new InvalidDataException("reconstructed state hash mismatch");
        return after;
    }
}
