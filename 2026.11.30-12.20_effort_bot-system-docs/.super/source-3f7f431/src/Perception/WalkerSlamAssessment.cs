using Bot.Contracts;
namespace Bot.Perception;
public static class WalkerSlamAssessment
{
 public static bool CurrentTelegraph(double now,double? admittedAt,bool? observedWindup,double? observedCastUntil)
 {
  if(!double.IsFinite(now))return false;
  if(observedCastUntil is{} until&&double.IsFinite(until)&&until>now&&until-now<=1.43+.0001)return true;
  return observedWindup==true&&admittedAt is{} at&&double.IsFinite(at)&&now>=at&&now-at<=.25;
 }
 // Positive current admitted telegraph only. Unknown is not permission to ignore static Walker risk.
 public static bool Threatens(WorldPoint self,WorldPoint walker,bool? windup,Units radius,Units margin)
 {
  if(windup!=true||!Finite(self)||!Finite(walker)||!float.IsFinite(radius.Value)||radius.Value<=0||!float.IsFinite(margin.Value)||margin.Value<0)return false;
  double dx=(double)self.X-walker.X,dy=(double)self.Y-walker.Y,r=(double)radius.Value+margin.Value;
  return dx*dx+dy*dy<=r*r; // Conservative horizontal envelope; no unproved vertical immunity.
 }
 private static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
}
