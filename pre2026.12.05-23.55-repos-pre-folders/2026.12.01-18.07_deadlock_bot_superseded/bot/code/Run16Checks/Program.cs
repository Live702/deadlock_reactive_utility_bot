using System.Text.Json;
using MetaBot.Model;
int assertions=0;void Check(bool ok,string why){assertions++;if(!ok)throw new Exception(why);}
var rows=new List<object>();
foreach(int count in new[]{6,12}){
 var actors=Enumerable.Range(1,count).Select(x=>(uint)x).ToArray();
 var old=new BaselineSharedTraceBudget();var next=new SharedTraceBudget();
 for(int tick=1;tick<=24;tick++){
  old.BeginTick(tick,actors);next.BeginTick(tick,actors);
  foreach(uint actor in actors)foreach(string consumer in SharedTraceBudget.RegisteredConsumers){
   int before=0,after=0;while(old.Spend(actor,consumer,tick))before++;
   string actual=consumer=="leash-firing"?"native-aim-utility-target":consumer;
   while(next.Spend(actor,actual,tick))after++;
   Check(before==after,$"{count}actors tick{tick} actor{actor} {consumer}: before{before} after{after}");
   if(tick==1)rows.Add(new{actors=count,actor,consumer,run16Consumer=actual,before,after});
  }
  Check(old.GlobalUsed==next.GlobalUsed&&next.GlobalUsed<=96,"identical allocation and global cap");
  foreach(uint actor in actors)Check(!next.Spend(actor,"leash-firing",tick),"native alias cannot manufacture extra firing slots");
 }
}
Console.WriteLine(JsonSerializer.Serialize(new{assertions,allocation=rows,scope="exact comparison against pinned880f9ad across24ticks at6/12actors; AI-on native refresh replaces mutually exclusive custom firing consumer"}));
Console.WriteLine($"PASS {assertions} run16 trace-allocation equivalence checks.");

foreach(bool nativeFirst in new[]{false,true}){
 var budget=new SharedTraceBudget();budget.BeginTick(1,new uint[]{1,2,3,4,5,6});
 string first=nativeFirst?"native-aim-utility-target":"leash-firing",second=nativeFirst?"leash-firing":"native-aim-utility-target";
 Check(budget.Spend(1,first,1),"first firing owner has quota");
 Check(!budget.Spend(1,second,1),"custom and native firing consumers cannot both spend on one actor/tick even with slots left");
 var conflict=budget.Statistics().Single(x=>x.Consumer==second);
 Check(conflict.ChargedTo=="leash-firing"&&conflict.OwnershipConflicts==1&&conflict.NativeTraces==0,"audit preserves consumer identity, charged bucket and owner conflict");
 budget.BeginTick(2,new uint[]{1,2,3,4,5,6});Check(budget.Spend(1,second,2),"firing-owner exclusion resets at next tick");
}
Console.WriteLine("PASS run16 mutual exclusion in both orderings, separate audit labels and charged-to accounting.");
