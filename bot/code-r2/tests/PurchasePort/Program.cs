using Bot.Contracts;using Bot.Utility;
int checks=0;void A(bool v,string s){checks++;if(!v)throw new Exception(s);}
var items=new[]{new PrescribedItem("Extra Spirit","upgrade_spirit_power",1,800),new PrescribedItem("Improved Spirit","upgrade_improved_spirit",2,1600)};
PurchasePolicy P()=>new(items);var own=new PurchaseSnapshot(11,22,1,true,800,0,true);
var p=P();A(p.Propose(true,own with{Wallet=799},1)==null,"below threshold absent");
A(p.Propose(false,own,1)==null,"disabled");A(p.Propose(true,own with{Alive=false},1)==null,"dead");
A(p.Approve(p.Propose(true,own,10)!),"approve authorednext");
A(!p.Approve(p.Propose(true,own,10)! with{Item="upgrade_other"}),"exact whitelist");
A(p.Intercept(true,true,"upgrade_random",own with{InNativeShop=false},10,0).Disposition==PurchaseDisposition.Suppress,"no shop bypass");
A(p.Intercept(true,false,"upgrade_random",own,10,0).Disposition==PurchaseDisposition.PassUnowned,"scope");
A(p.Intercept(false,true,"upgrade_random",own,10,0).Disposition==PurchaseDisposition.PassUnowned,"flag off neutral");
A(p.Intercept(true,true,"upgrade_random",own with{Life=2},10,0).Disposition==PurchaseDisposition.Suppress,"oldlife");
A(p.Intercept(true,true,"upgrade_random",own,139,0).Disposition==PurchaseDisposition.Suppress,"expired");
var d=p.Intercept(true,true,"upgrade_random",own,10,0);A(d.Disposition==PurchaseDisposition.Substitute&&d.Item==items[0].NativeName,"replace arbitrary native choice");
A(!p.Receive(d,own,own,true).Acquired&&p.Index==0,"native return not acquisition");
A(p.Intercept(true,true,"upgrade_random",own,11,1).Disposition==PurchaseDisposition.Suppress,"rate2sec");
var second=p.Intercept(true,true,items[0].NativeName,own,12,2);A(second.Disposition==PurchaseDisposition.AllowOriginal,"allowed only same next");
var receipt=p.Receive(second,own,own with{Wallet=0,ItemCount=1},false);A(receipt.Acquired&&p.Index==1,"receipt authoritative not parser return");
A(p.Propose(true,own,13)==null,"next1600 threshold");
foreach(var bad in new[]{"giveitem upgrade_spirit_power","upgrade_spirit_power;quit","upgrade_spirit_power\nquit","upgrade_spirit_power x",""})A(!PurchasePolicy.ValidName(bad),"reject command injection");
p=P();p.Approve(p.Propose(true,own,1)!);for(int i=0;i<3;i++)A(p.Intercept(true,true,"random",own,1+i,i*2).Disposition==PurchaseDisposition.Substitute,"bounded attempt");
A(p.Intercept(true,true,"random",own,4,6).Reason=="BuyFailedThreeAttempts","three failures never skip");
p.ResetLife();A(p.Intercept(true,true,"random",own with{Life=2},5,8).Disposition==PurchaseDisposition.Suppress,"respawn needs new approval");
p=P();p.Approve(p.Propose(true,own,1)!);d=p.Intercept(true,true,"random",own,1,0);
A(!p.Receive(d,own with{Life=2},own with{Life=2,Wallet=0,ItemCount=1},true).Acquired,"pending old-life receipt");
p=P();p.Approve(p.Propose(true,own,1)!);A(p.Intercept(true,true,"random",own,1,double.NaN).Disposition==PurchaseDisposition.Suppress,"NaN clock");
var missing=new PurchasePolicy(new[]{new PrescribedItem("Unresolved USER name","",1,800)});A(missing.Propose(true,own,1)==null,"unresolved never substitutes");
p=P();var adapter=new PurchasePortAdapter();int originalCalls=0,receipts=0;string? passed=null;var after=own;
bool Native(string name){originalCalls++;passed=name;after=own with{Wallet=0,ItemCount=1};return true;}
PurchaseSnapshot Snapshot(string _) => after;
A(adapter.Invoke(p,false,true,"native_random",Snapshot,1,0,Native,_=>receipts++),"OFF native return");
A(originalCalls==1&&passed=="native_random"&&receipts==0,"OFF original exactly unchanged");
after=own;originalCalls=0;A(adapter.Invoke(p,true,true,"native_random",Snapshot,1,0,Native,_=>receipts++),"consume unapproved");
A(originalCalls==0&&p.Index==0,"no unauthorized transaction");
p.Approve(p.Propose(true,own,1)!);adapter.Invoke(p,true,true,"native_random",Snapshot,1,0,Native,_=>receipts++);
A(originalCalls==1&&passed==items[0].NativeName&&receipts==1&&p.Index==1,"approved exact substitution and receipt");
A(PrescribedBuild6875.Items.Count==19,"all19 mapped");
A(PrescribedBuild6875.Items[0].DisplayName=="Extra Spirit"&&PrescribedBuild6875.Items[0].NativeName=="upgrade_improved_spirit","misleading extra-spirit token");
A(PrescribedBuild6875.Items[2].DisplayName=="Improved Spirit"&&PrescribedBuild6875.Items[2].NativeName=="upgrade_soaring_spirit","improved-spirit token");
A(PrescribedBuild6875.Items[7].DisplayName=="Titanic Magazine"&&PrescribedBuild6875.Items[7].Cost==1600,"native Titanic tier correction");
var ordered=new PurchasePolicy(PrescribedBuild6875.Items);int index=0;
foreach(var item in PrescribedBuild6875.Items)
{
 var before=own with{Wallet=item.Cost};A(ordered.Approve(ordered.Propose(true,before,index*1000)!),"all19 approvals");
 var choice=ordered.Intercept(true,true,"native_random",before,index*1000,index*10);
 A(choice.Item==item.NativeName&&choice.BuildIndex==index,"all19 exact next order");
 A(ordered.Receive(choice,before,before with{Wallet=0,ItemCount=1},true).Acquired,"all19 acquisition");index++;
}
A(ordered.Next==null&&ordered.Propose(true,own,20000)==null,"build complete no invented20th");
p=P();p.Approve(p.Propose(true,own,1)!);d=p.Intercept(true,true,"random",own,1,0);
A(!p.Receive(d,own,own with{Wallet=0,ItemCount=1},true,dispatched:false).Acquired,"another plugin blocked original; no false receipt");
A(p.Index==0,"blocked original never advances");
Console.WriteLine($"PurchasePort {checks} PASS");
