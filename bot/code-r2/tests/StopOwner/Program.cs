using MetaBot.Movement.Legacy;
using System.Text.Json;
int checks=0;var failures=new List<string>();void Check(bool pass,string label){checks++;if(!pass)failures.Add(label);}
bool Claim(NoTranslationStopOwner owner,uint actor,uint life,uint brain,int tick,bool fresh,NoTranslationReason reason)
 =>owner.ObserveNoTranslation(actor,life,brain,tick,fresh,reason)&&owner.TryClaimEntry();
void Complete(NoTranslationStopOwner owner,bool returned,bool coalesced=false)
{
 try{owner.CompleteEntry(returned,coalesced);}
 catch(InvalidOperationException error){Check(false,"completion protocol differs: "+error.Message);}
}
foreach(var first in Enum.GetValues<NoTranslationReason>())foreach(var second in Enum.GetValues<NoTranslationReason>())
{
 var owner=new NoTranslationStopOwner();int stops=0;
 for(int tick=0;tick<600;tick++)
 {
  var reason=tick%2==0?first:second;
  if(Claim(owner,1,1,0x12340001,tick,true,reason)){stops++;Complete(owner,true);}
 }
 Check(stops==1&&owner.Attempts==1&&owner.Returned==1&&owner.Interval==1,"continuous no-translation handoffs have one entry Stop");
 owner.Release(1,1,600,StopIntervalRelease.OutsideArrivalHandoff);
 Check(Claim(owner,1,1,0x12340001,600,true,NoTranslationReason.Hold),"outside-arrival handoff ends interval");Complete(owner,true);
 Check(owner.Attempts==2,"resumed movement allows next interval's entry Stop");
 Check(!Claim(owner,1,1,0x12340001,601,false,NoTranslationReason.Arrival)&&!owner.Active,"stale input immediately RELEASES without a Stop claim");
 Check(Claim(owner,1,1,0x12340001,602,true,NoTranslationReason.Hold),"fresh replacement after stale creates one new interval");Complete(owner,false);
 Check(!Claim(owner,1,1,0x12340001,603,true,NoTranslationReason.Arrival)&&!owner.EntryReturned&&owner.Failures==1,"failed Stop cannot be silently credited or retried every tick");
 Check(Claim(owner,1,2,0x12340001,604,true,NoTranslationReason.Hold),"respawn cannot inherit another life's permit");Complete(owner,true);
 Check(Claim(owner,1,2,0x56780001,605,true,NoTranslationReason.Hold),"full brain handle generation is ownership");Complete(owner,true);
 Check(Claim(owner,1,2,0x56780001,0,true,NoTranslationReason.Hold),"clock rewind starts new mechanical ownership interval");Complete(owner,true);
 Check(!Claim(owner,0,2,0x56780001,1,true,NoTranslationReason.Hold)&&owner.InvalidClaims==1,"invalid actor cannot claim native Stop");
}
var priorStop=new NoTranslationStopOwner();
Check(Claim(priorStop,3,2,7,0,true,NoTranslationReason.Hold),"same-callback cancellation gets one credited interval");Complete(priorStop,true,true);
Check(priorStop.Attempts==1&&priorStop.Coalesced==1&&priorStop.Returned==1,"coalesced actual cancellation counted without a new SDK call");
priorStop.Release(3,1,1,StopIntervalRelease.Stale);
Check(priorStop.Active&&priorStop.InvalidReleases==1,"old-life release cannot clear current ownership");
var pending=new NoTranslationStopOwner();pending.ObserveNoTranslation(1,1,3,1,true,NoTranslationReason.Arrival);
pending.ObserveNoTranslation(1,1,0,2,true,NoTranslationReason.Arrival);
Check(!pending.TryClaimEntry(),"unknown brain observation cannot leave a claimable fresh certificate");
var report=new{schema="shared-stop-owner-tests-v1",verdict=failures.Count==0?"PASS":"DIVERGED",checks,failures,scope="production shared interval component only; L4 actuator wiring and both-flags proof still required"};
int output=Array.IndexOf(args,"--output");if(output>=0)File.WriteAllText(args[output+1],JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine(JsonSerializer.Serialize(new{report.verdict,checks,failures=failures.Count}));return failures.Count==0?0:1;
