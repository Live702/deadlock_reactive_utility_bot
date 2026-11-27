// Offline checks for the replay labels. Exit 0 = all pass.
using System.Text;

int failed=0,passed=0;
void Check(bool ok,string what){if(ok)passed++;else{failed++;Console.WriteLine("FAIL "+what);}}
void Throws<T>(Action a,string what) where T:Exception{try{a();Check(false,what+" (no throw)");}catch(T){Check(true,what);}catch(Exception e){Check(false,what+" (threw "+e.GetType().Name+")");}}

// Format, per n1's examples, with log lane ids.
Check(BotDisplayLabels.Label(2,1,1)=="Amber-L1-A1","Amber lane 1 slot 1");
Check(BotDisplayLabels.Label(3,6,1)=="Sapphire-L6-S1","Sapphire lane 6 slot 1");
Check(BotDisplayLabels.Label(2,4,2)=="Amber-L4-A2","Amber lane 4 slot 2");

// The run-90 seating: 12 bots, two per lane per team, registered in controller order.
var book=new BotDisplayLabels.SlotBook();
(uint c,int team,int lane)[] seats=[(101,2,1),(102,2,1),(103,2,4),(104,2,4),(105,2,6),(106,2,6),(107,3,1),(108,3,1),(109,3,4),(110,3,4),(111,3,6),(112,3,6)];
var names=seats.Select(s=>BotDisplayLabels.Label(s.team,s.lane,book.Assign(s.c,s.team))).ToList();
Check(names.Distinct().Count()==12,"12 distinct names");
Check(names[0]=="Amber-L1-A1"&&names[1]=="Amber-L1-A2"&&names[5]=="Amber-L6-A6","Amber slots 1..6");
Check(names[6]=="Sapphire-L1-S1"&&names[11]=="Sapphire-L6-S6","Sapphire slots 1..6");
Check(names.All(n=>Encoding.UTF8.GetByteCount(n)<=BotDisplayLabels.MaxNameBytes),"fits char[128]");
Check(names.All(n=>n.All(ch=>ch<128&&(char.IsLetterOrDigit(ch)||ch=='-'))),"ASCII letters, digits and hyphens only");

// Respawn: same controller keeps its slot; issue order is not disturbed.
Check(book.Assign(103,2)==3,"respawn keeps slot");
Check(book.Assign(113,2)==7,"a late new Amber controller gets the next slot");
Throws<InvalidOperationException>(()=>book.Assign(103,3),"controller switching team is refused");

// Bad input.
Throws<ArgumentOutOfRangeException>(()=>BotDisplayLabels.Label(1,1,1),"spectator team refused");
Throws<ArgumentOutOfRangeException>(()=>BotDisplayLabels.Label(2,0,1),"lane 0 refused");
Throws<ArgumentOutOfRangeException>(()=>BotDisplayLabels.Label(2,1,0),"slot 0 refused");
Throws<ArgumentOutOfRangeException>(()=>book.Assign(200,0),"unassigned team refused");

Console.WriteLine($"BotNameChecks: {passed} PASS, {failed} FAIL");
return failed==0?0:1;
