using Bot.Contracts;
namespace Bot.Utility;

// A normal native transaction is the only effect port. This policy neither grants
// inventory/currency nor treats parser-handled/dispatch/return values as acquisition.
public sealed class PurchasePolicy
{
    private readonly PrescribedItem[] build;
    private PurchaseIntent? approved;
    private (PurchaseInterception Decision,PurchaseSnapshot Before)? pending;private ulong sequence;
    private int attempts;private double retryAt,lastTime=double.NegativeInfinity;
    public int Index {get;private set;}
    public bool Failed=>attempts>=3;
    public PrescribedItem? Next=>Index<build.Length?build[Index]:null;
    public PurchasePolicy(IEnumerable<PrescribedItem> prescribed)
    {
        build=prescribed.ToArray();
        if(build.Length==0||build.Any(i=>string.IsNullOrWhiteSpace(i.DisplayName)||(i.NativeName.Length>0&&!ValidName(i.NativeName))||i.Tier is <1 or >5||i.Cost<800))throw new ArgumentException("Unresolved prescribed build");
    }
    public static bool ValidName(string? name)=>!string.IsNullOrEmpty(name)&&name.StartsWith("upgrade_",StringComparison.Ordinal)&&name.All(c=>c is >= 'a' and <= 'z' or >= '0' and <= '9' or '_');
    public PurchaseIntent? Propose(bool enabled,PurchaseSnapshot own,long tick)
    {
        var next=Next;
        if(!enabled||Failed||next==null||!ValidName(next.NativeName)||own.Pawn==0||own.Controller==0||own.Life==0||!own.Alive||own.Wallet<next.Cost)return null;
        return new(own.Pawn,own.Controller,own.Life,Index,next.NativeName,next.Cost,tick,tick+128);
    }
    public bool Approve(PurchaseIntent intent)
    {
        var next=Next;
        if(next==null||intent.BuildIndex!=Index||intent.Item!=next.NativeName||intent.Cost!=next.Cost||intent.Pawn==0||intent.Controller==0||intent.Life==0||intent.ExpiresAfterTick<intent.IssuedTick)return false;
        approved=intent;return true;
    }
    public PurchaseInterception Intercept(bool enabled,bool owned,string nativeItem,PurchaseSnapshot current,long tick,double now)
    {
        PurchaseInterception No(string why)=>new(PurchaseDisposition.Suppress,null,Index,why);
        if(!enabled||!owned)return new(PurchaseDisposition.PassUnowned,null,Index,"DisabledOrUnowned");
        if(!double.IsFinite(now))return No("InvalidClock");
        if(now<lastTime){approved=null;pending=null;retryAt=0;attempts=0;}lastTime=now;
        if(Next is not{} next)return No("BuildComplete");
        if(approved is not{} intent)return No("UtilityDidNotApprove");
        if(!current.Alive||current.Pawn!=intent.Pawn||current.Controller!=intent.Controller||current.Life!=intent.Life)return No("LifeJoinMismatch");
        if(tick<intent.IssuedTick||tick>intent.ExpiresAfterTick||intent.BuildIndex!=Index)return No("ExpiredOrWrongStep");
        if(current.Wallet<next.Cost)return No("BelowNextCost");
        if(!current.InNativeShop)return No("OutsideNativeShop");
        if(!ValidName(next.NativeName)||next.NativeName!=intent.Item)return No("UnapprovedItem");
        if(attempts>=3)return No("BuyFailedThreeAttempts");
        if(now<retryAt)return No("RetrySpacing");
        attempts++;retryAt=now+2;
        var result=new PurchaseInterception(nativeItem==next.NativeName?PurchaseDisposition.AllowOriginal:PurchaseDisposition.Substitute,next.NativeName,Index,"UtilityApprovedNextItem",++sequence);
        pending=(result,current);return result;
    }
    public PurchaseReceipt Receive(PurchaseInterception decision,PurchaseSnapshot before,PurchaseSnapshot after,bool nativeReturned,bool dispatched=true)
    {
        var next=Next;bool requested=decision.Disposition is PurchaseDisposition.AllowOriginal or PurchaseDisposition.Substitute;
        bool acquired=dispatched&&pending is{} attempt&&attempt.Decision==decision&&attempt.Before==before&&requested&&next!=null&&decision.BuildIndex==Index&&decision.Item==next.NativeName&&before.Alive&&after.Alive&&
            before.Pawn==after.Pawn&&before.Controller==after.Controller&&before.Life==after.Life&&
            before.Wallet>=next.Cost&&after.Wallet<before.Wallet&&before.Wallet-after.Wallet<=next.Cost&&after.ItemCount>before.ItemCount;
        var receipt=new PurchaseReceipt(before.Pawn,before.Controller,before.Life,Index,next?.NativeName??"",next?.Cost??0,before.Wallet,after.Wallet,before.ItemCount,after.ItemCount,dispatched,nativeReturned,acquired,
            acquired?"NormalNativeInventoryAndWalletReceipt":"NoMatchedAcquisitionNoAdvance");
        pending=null;
        if(acquired){Index++;attempts=0;retryAt=0;approved=null;}
        return receipt;
    }
    public void ResetLife(){approved=null;pending=null;retryAt=0;attempts=0;}
}
