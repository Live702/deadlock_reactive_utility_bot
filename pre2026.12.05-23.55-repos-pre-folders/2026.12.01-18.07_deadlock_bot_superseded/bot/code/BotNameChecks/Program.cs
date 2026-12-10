// Offline checks for the replay labels (n1 ruling, USER lane glossary). Exit 0 = all pass.
using System.Text;

int failed=0,passed=0;
void Check(bool ok,string what){if(ok)passed++;else{failed++;Console.WriteLine("FAIL "+what);}}
void Throws<T>(Action a,string what) where T:Exception{try{a();Check(false,what+" (no throw)");}catch(T){Check(true,what);}catch(Exception e){Check(false,what+" (threw "+e.GetType().Name+")");}}

// Glossary mapping: each team's own perspective, own base looking at the enemy base.
Check(BotDisplayLabels.Side(2,1)=="LeftOfMid","lane 1 is Amber left of mid");
Check(BotDisplayLabels.Side(3,1)=="RightOfMid","lane 1 is Sapphire right of mid (same physical lane)");
Check(BotDisplayLabels.Side(2,6)=="RightOfMid","lane 6 is Amber right of mid");
Check(BotDisplayLabels.Side(3,6)=="LeftOfMid","lane 6 is Sapphire left of mid (same physical lane)");
Check(BotDisplayLabels.Side(2,4)=="Mid"&&BotDisplayLabels.Side(3,4)=="Mid","lane 4 is mid for both");

// The 6v6 seating: two bots per lane per team, registered in controller order.
var book=new BotDisplayLabels.SlotBook();
(uint c,int team,int lane)[] seats=[(101,2,1),(102,2,1),(103,2,4),(104,2,4),(105,2,6),(106,2,6),(107,3,1),(108,3,1),(109,3,4),(110,3,4),(111,3,6),(112,3,6)];
var names=seats.Select(s=>BotDisplayLabels.Label(s.team,s.lane,book.Assign(s.c,s.team,s.lane))).ToList();
string[] expected=["Amber-LeftOfMid-1","Amber-LeftOfMid-2","Amber-Mid-1","Amber-Mid-2","Amber-RightOfMid-1","Amber-RightOfMid-2",
    "Sapphire-RightOfMid-1","Sapphire-RightOfMid-2","Sapphire-Mid-1","Sapphire-Mid-2","Sapphire-LeftOfMid-1","Sapphire-LeftOfMid-2"];
Check(names.SequenceEqual(expected),"twelve ruled names: "+string.Join(",",names));
Check(names.Distinct().Count()==12,"12 distinct names");
Check(names.All(n=>Encoding.UTF8.GetByteCount(n)<=BotDisplayLabels.MaxNameBytes),"fits char[128]");
Check(names.All(n=>n.All(ch=>ch<128&&(char.IsLetterOrDigit(ch)||ch=='-'))),"ASCII letters, digits and hyphens only");

// Interleaved registration still numbers per team-lane.
var mixed=new BotDisplayLabels.SlotBook();
Check(mixed.Assign(1,3,6)==1&&mixed.Assign(2,2,6)==1&&mixed.Assign(3,3,6)==2&&mixed.Assign(4,2,1)==1,"numbers are per team and lane");

// Respawn: same controller keeps its number; a later new controller on that lane gets the next one.
Check(book.Assign(103,2,4)==1,"respawn keeps number");
Check(book.Assign(113,2,4)==3,"a late new controller on Amber mid gets 3");
Throws<InvalidOperationException>(()=>book.Assign(103,3,4),"controller switching team is refused");
Throws<InvalidOperationException>(()=>book.Assign(103,2,1),"controller switching lane is refused");

// Bad input.
Throws<ArgumentOutOfRangeException>(()=>BotDisplayLabels.Label(1,1,1),"spectator team refused");
Throws<ArgumentOutOfRangeException>(()=>BotDisplayLabels.Label(2,0,1),"lane 0 refused");
Throws<ArgumentOutOfRangeException>(()=>BotDisplayLabels.Label(2,2,1),"unverified lane id refused");
Throws<ArgumentOutOfRangeException>(()=>BotDisplayLabels.Label(2,1,0),"number 0 refused");
Throws<ArgumentOutOfRangeException>(()=>book.Assign(200,2,3),"assign on unverified lane refused");

Console.WriteLine($"BotNameChecks: {passed} PASS, {failed} FAIL");
return failed==0?0:1;
