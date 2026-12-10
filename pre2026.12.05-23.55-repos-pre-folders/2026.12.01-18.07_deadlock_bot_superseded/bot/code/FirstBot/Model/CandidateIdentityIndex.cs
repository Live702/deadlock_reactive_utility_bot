namespace MetaBot.Model;
// Raw candidate identities only; no observed field or policy admission is stored.
// Fixed engine index domain; serials remain part of the packed handle.
public sealed class CandidateIdentityIndex
{
    private readonly uint[] _handles=new uint[16384];
    private readonly byte[] _categories=new byte[16384];
    private readonly int _categoryCount;
    public int Count {get;private set;}
    public CandidateIdentityIndex(int categories)
    {if(categories is <1 or >254)throw new ArgumentOutOfRangeException(nameof(categories));_categoryCount=categories;Clear();}
    public void Clear(){Array.Fill(_categories,byte.MaxValue);Array.Clear(_handles);Count=0;}
    public void Observe(uint handle,int category)
    {
        if(handle==uint.MaxValue || category<0 || category>=_categoryCount)throw new ArgumentException("invalid candidate identity/category");
        int index=(int)(handle&0x3fff);
        if(_categories[index]==byte.MaxValue)Count++;
        _handles[index]=handle;_categories[index]=(byte)category;
    }
    public void Deleted(uint handle)
    {
        int index=(int)(handle&0x3fff);
        if(_categories[index]!=byte.MaxValue && _handles[index]==handle){_categories[index]=byte.MaxValue;Count--;}
    }
    public int CategoryOf(uint handle)
    {int index=(int)(handle&0x3fff);return _handles[index]==handle && _categories[index]!=byte.MaxValue?_categories[index]:-1;}
    public int CopyTo(Span<uint> destination)
    {
        if(destination.Length<Count)throw new ArgumentException("candidate output capacity exhausted");
        Span<int> offsets=stackalloc int[_categoryCount];offsets.Clear();
        for(int index=0;index<_categories.Length;index++)if(_categories[index]!=byte.MaxValue)offsets[_categories[index]]++;
        int total=0;
        for(int category=0;category<_categoryCount;category++){int count=offsets[category];offsets[category]=total;total+=count;}
        // Stable category then native entity index; no sort or per-frame allocation.
        for(int index=0;index<_categories.Length;index++)if(_categories[index]!=byte.MaxValue)destination[offsets[_categories[index]]++]=_handles[index];
        return total;
    }
}
