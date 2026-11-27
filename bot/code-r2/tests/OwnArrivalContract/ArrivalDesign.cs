using System.Numerics;
// PROPOSED CONTRACT ONLY. Located in the test project, not loaded by FirstBot.
// Deployment flag would be N5_OWN_ARRIVAL_TRAVERSAL_GUARD, default OFF.
internal readonly record struct ArrivalDecision(bool InhibitTraversal,bool CancelOwnedGoal,bool RequestRoute,bool RequestNativeMove);
internal static class ArrivalDesign
{
 internal const ulong Jump=2,Mantle=1UL<<48,Attack=1,Reload=1UL<<13;
 internal static ArrivalDecision Decide(bool enabled,bool ours,bool liveFresh,Vector3 self,Vector3 stand,bool known,float radius,bool moveRequested,bool holdOnly,bool ownedOrder,bool flatArrival=false)
 {
  if(!enabled||!ours)return default;
  bool finite=Finite(self)&&Finite(stand)&&float.IsFinite(radius)&&radius>=0;
  bool arrived=known&&finite&&(flatArrival?Vector2.Distance(new(self.X,self.Y),new(stand.X,stand.Y)):Vector3.Distance(self,stand))<=radius;
  bool stop=!liveFresh||!known||!finite||holdOnly||!moveRequested||arrived;
  return new(stop,stop&&ownedOrder,!stop,!stop);
 }
 // Models the EXISTING AbilityThink blocked-bits contract on all3 native masks.
 // A real binding must observe/confirm this consumer; a PB-null observation alone is insufficient.
 internal static ulong[]? NativeAbilityConsumer(ulong[]? original,bool inhibit)
  =>original?.Select(value=>inhibit?value&~(Jump|Mantle):value).ToArray();
 private static bool Finite(Vector3 v)=>float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z);
}
