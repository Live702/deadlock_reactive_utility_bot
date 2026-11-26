using System.Collections;
using System.Collections.Concurrent;
namespace MetaBot.Model;
// Fixed storage: no ConcurrentQueue segment growth in a steady producer path.
public sealed class FixedRecordQueue<T>(int capacity) : IProducerConsumerCollection<T>
{
    private readonly T[] _items=new T[capacity];
    private int _head,_tail,_count;
    private readonly object _gate=new();
    public int Count {get{lock(_gate)return _count;}}
    public bool IsSynchronized=>true;
    public object SyncRoot=>_gate;
    public bool TryAdd(T item)
    {lock(_gate){if(_count==_items.Length)return false;_items[_tail]=item;_tail=(_tail+1)%_items.Length;_count++;return true;}}
    public bool TryTake(out T item)
    {lock(_gate){if(_count==0){item=default!;return false;}item=_items[_head];_items[_head]=default!;_head=(_head+1)%_items.Length;_count--;return true;}}
    public T[] ToArray(){lock(_gate){var copy=new T[_count];CopyTo(copy,0);return copy;}}
    public void CopyTo(T[] array,int index){lock(_gate)for(int i=0;i<_count;i++)array[index+i]=_items[(_head+i)%_items.Length];}
    public void CopyTo(Array array,int index){lock(_gate)for(int i=0;i<_count;i++)array.SetValue(_items[(_head+i)%_items.Length],index+i);}
    public IEnumerator<T> GetEnumerator()=>((IEnumerable<T>)ToArray()).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator()=>GetEnumerator();
}
