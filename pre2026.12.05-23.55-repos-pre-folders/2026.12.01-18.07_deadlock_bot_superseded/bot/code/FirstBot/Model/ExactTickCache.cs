namespace MetaBot.Model;
// Producer facts only; crossing any simulation tick, including rewind, clears all values.
public sealed class ExactTickCache<TKey,TValue> where TKey:notnull
{
    private int _tick=int.MinValue;private readonly Dictionary<TKey,TValue> _values=new();
    public long Hits{get;private set;}public long Misses{get;private set;}
    private void Tick(int tick){if(tick!=_tick){_values.Clear();_tick=tick;}}
    public bool TryGet(int tick,TKey key,out TValue value){Tick(tick);if(_values.TryGetValue(key,out value!)){Hits++;return true;}Misses++;return false;}
    public void Store(int tick,TKey key,TValue value){Tick(tick);_values[key]=value;}
    public void Remove(TKey key)=>_values.Remove(key);
    public void Clear(){_values.Clear();_tick=int.MinValue;Hits=0;Misses=0;}
}
