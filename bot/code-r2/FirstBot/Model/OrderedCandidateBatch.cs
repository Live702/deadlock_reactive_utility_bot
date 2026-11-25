namespace MetaBot.Model;
// Preserves legacy query-category priority, source order within each category and packed-handle deduplication.
public static class OrderedCandidateBatch
{
    public static T[] Select<T,TKey>(IEnumerable<T> source,int categories,Func<T,int> classify,Func<T,TKey> key) where TKey:notnull
    {
        var groups=Enumerable.Range(0,categories).Select(_=>new List<T>()).ToArray();
        foreach(var item in source){int group=classify(item);if(group<0)continue;if(group>=categories)throw new ArgumentOutOfRangeException(nameof(classify));groups[group].Add(item);}
        var seen=new HashSet<TKey>();var output=new List<T>();
        foreach(var group in groups)foreach(var item in group)if(seen.Add(key(item)))output.Add(item);
        return output.ToArray();
    }
}
