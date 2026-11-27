using Bot.Contracts;
using Bot.Utility;

// Native-independent adapter body for an ABI-matched framework hook. No detour,
// CCommand construction, RVA invocation or process memory write is implemented here.
internal sealed class PurchasePortAdapter
{
    private readonly HashSet<uint> executing=[];
    internal bool Invoke(PurchasePolicy policy,bool enabled,bool owned,string nativeItem,
        Func<string,PurchaseSnapshot> snapshot,long tick,double now,Func<string,bool> original,
        Action<PurchaseReceipt> receipt)
    {
        if(!enabled||!owned)return original(nativeItem);
        var before=snapshot(policy.Next?.NativeName??"");
        if(!executing.Add(before.Pawn))return true; // Consume recursive owned buy without a second native transaction.
        try
        {
            var choice=policy.Intercept(true,true,nativeItem,before,tick,now);
            if(choice.Disposition==PurchaseDisposition.Suppress)return true;
            if(choice.Disposition==PurchaseDisposition.PassUnowned)return original(nativeItem);
            if(choice.Item is not{} item||!PurchasePolicy.ValidName(item))return true;
            bool result=original(item); // Exactly once; the framework preserves normal parser/transaction semantics.
            receipt(policy.Receive(choice,before,snapshot(item),result));
            return result;
        }
        finally{executing.Remove(before.Pawn);}
    }
}
