namespace Bot.Contracts;

public sealed record PrescribedItem(string DisplayName,string NativeName,int Tier,int Cost);
public sealed record PurchaseSnapshot(uint Pawn,uint Controller,uint Life,bool Alive,int Wallet,int ItemCount,bool InNativeShop);
public sealed record PurchaseIntent(uint Pawn,uint Controller,uint Life,int BuildIndex,string Item,int Cost,long IssuedTick,long ExpiresAfterTick);
public enum PurchaseDisposition { PassUnowned,Suppress,AllowOriginal,Substitute }
public sealed record PurchaseInterception(PurchaseDisposition Disposition,string? Item,int BuildIndex,string Reason,ulong Attempt=0);
public sealed record PurchaseReceipt(uint Pawn,uint Controller,uint Life,int BuildIndex,string Item,int AuthoredCost,
    int WalletBefore,int WalletAfter,int InventoryBefore,int InventoryAfter,bool Dispatched,bool NativeReturned,bool Acquired,string Reason);
