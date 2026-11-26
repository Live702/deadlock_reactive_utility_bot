namespace MetaBot.Model;
public enum LocketIntent { Farm,GoShop,Buy,Cast,Complete,Unavailable }
public readonly record struct LocketFacts(bool Alive,int Wallet,int Cost,bool InShop,int Count,bool PurchaseVerified,bool CastVerified,bool Ready,bool ShopKnown,float ShopDistance,float HealthFraction,float IncomingFraction,bool FarmVerified=false);
public readonly record struct LocketChoice(LocketIntent Intent,float Score,string Reason);
public static class LocketOnePolicy
{
    // Explicit proof utility. Affordability, inventory, native shop and readiness are mechanical requirements.
    public static LocketChoice Choose(LocketFacts f,float farm,float shop,float buy,float cast,float travel,float healthWeight,float incomingWeight)
    {
        if(!f.Alive||f.Wallet<0||f.Cost<=0||f.Count<0)return new(LocketIntent.Unavailable,0,"own state/cost unavailable");
        if(f.CastVerified&&f.PurchaseVerified)return new(LocketIntent.Complete,0,"purchase and cast evidence verified");
        var best=new LocketChoice(LocketIntent.Farm,farm,"earn souls through native trooper farming");
        void Offer(LocketIntent intent,float score,string reason){if(float.IsFinite(score)&&score>best.Score)best=new(intent,score,reason);}
        if(f.FarmVerified&&f.Count==0&&f.Wallet>=f.Cost&&f.ShopKnown)
        {
            Offer(LocketIntent.GoShop,shop-travel*MathF.Max(0,f.ShopDistance),"earned wallet affords locket; approach native shop");
            if(f.InShop)Offer(LocketIntent.Buy,buy,"normal purchase eligible: alive, wallet, shop, no owned locket");
        }
        if(f.Count==1&&f.PurchaseVerified&&f.Ready)
            Offer(LocketIntent.Cast,cast+healthWeight*(1-Math.Clamp(f.HealthFraction,0,1))+incomingWeight*MathF.Max(0,f.IncomingFraction),"owned verified locket; readiness and health/damage utility");
        return best;
    }
}
public readonly record struct LocketPurchase(int Wallet,int Count,int OtherItems,int Cost);
public static class LocketEvidence
{
    // Income requests alone are not credited: require the actual wallet to balance as well.
    public static bool Purchase(LocketPurchase before,int wallet,int count,int otherItems,int incomeSince,bool dispatched)
        =>dispatched&&before.Cost>0&&before.Count==0&&count==1&&otherItems==before.OtherItems&&wallet>=0&&incomeSince>=0&&(long)before.Wallet+incomeSince-wallet==before.Cost;
    public static bool Cast(uint owned,uint observed,float requestedAt,float observedAt,float cooldownBefore,float cooldownAfter,int chargesBefore,int chargesAfter,bool executedEvent)
        =>owned!=0&&owned==observed&&float.IsFinite(requestedAt)&&float.IsFinite(observedAt)&&observedAt>=requestedAt&&
          executedEvent&&float.IsFinite(cooldownBefore)&&float.IsFinite(cooldownAfter)&&cooldownAfter>cooldownBefore&&cooldownAfter>requestedAt;
}
