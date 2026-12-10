using System.Numerics;
using MetaBot.Decision;
namespace MetaBot.Model;
// Detached admitted/public geometry assessment. No native/world queries or score coefficients.
public static class RetreatStructureSafety
{
 public const float Margin=100;
 static bool Known(LaneStructure t)=>PositionEstimate.Finite(t.Position)&&t.Range is{} range&&range>0&&float.IsFinite(range);
 static Vector2 Flat(Vector3 p)=>new(p.X,p.Y);
 static float Radius(LaneStructure t)=>StructureSafetyRules.Range(t,floor:false)+Margin;
 public static bool Allows(Vector3 self,Vector3 candidate,IReadOnlyList<LaneStructure> threats)
 {
  if(!PositionEstimate.Finite(self)||!PositionEstimate.Finite(candidate))return false;
  LaneStructure? nearest=null;float best=float.PositiveInfinity;
  foreach(var t in threats)
  {
   if(!Known(t))continue;float from=Vector2.Distance(Flat(self),Flat(t.Position)),to=Vector2.Distance(Flat(candidate),Flat(t.Position));
   if(to<=Radius(t))return false;
   if(from<=Radius(t)&&from<best){nearest=t;best=from;}
  }
  if(nearest is{} tower)
  {
   var from=Flat(self)-Flat(tower.Position);var delta=Flat(candidate)-Flat(self);
   if(Vector2.Dot(from,delta)<0||Vector2.Distance(Flat(candidate),Flat(tower.Position))<=best)return false;
  }
  return true;
 }
 public static (Vector3 Point,bool Snapped)? ResolveFallback(Vector3 self,Vector3 raw,Vector3? snapped,IReadOnlyList<LaneStructure> threats)
 {
  if(snapped is{} p&&Allows(self,p,threats))return (p,true);
  return Allows(self,raw,threats)?(raw,false):null;
 }
 public static Vector3? Fallback(Vector3 self,Vector3 home,IReadOnlyList<LaneStructure> threats,float escapeStep)
 {
  if(!PositionEstimate.Finite(self)||!PositionEstimate.Finite(home))return null;
  var known=threats.Where(Known).OrderBy(t=>Vector2.DistanceSquared(Flat(self),Flat(t.Position))).ToArray();
  var nearest=known.FirstOrDefault(t=>Vector2.Distance(Flat(self),Flat(t.Position))<=Radius(t))??known.FirstOrDefault();
  if(nearest is null)return null;
  var away=Flat(self)-Flat(nearest.Position);var lane=Flat(home)-Flat(self);
  if(away.LengthSquared()<1)away=lane.LengthSquared()>1?lane:Vector2.UnitY;
  away=Vector2.Normalize(away);
  if(lane.LengthSquared()>1){lane=Vector2.Normalize(lane);if(Vector2.Dot(lane,away)>0)away=Vector2.Normalize(away+lane);}
  float initial=Math.Max(escapeStep,Radius(nearest)+Margin-Vector2.Distance(Flat(self),Flat(nearest.Position)));
  // Existing away/side proposal directions, expanded only geometrically; no native path claims.
  for(int scale=1;scale<=4;scale*=2)
   foreach(float angle in new[]{0f,.7853982f,-.7853982f,1.5707964f,-1.5707964f})
   {
    var dir=new Vector2(away.X*MathF.Cos(angle)-away.Y*MathF.Sin(angle),away.X*MathF.Sin(angle)+away.Y*MathF.Cos(angle));
    var p=self+new Vector3(dir.X,dir.Y,0)*initial*scale;if(Allows(self,p,threats))return p;
   }
  if(Allows(self,home,threats))return home;
  float clear=threats.Where(Known).Max(t=>Vector2.Distance(Flat(self),Flat(t.Position))+Radius(t))+Margin;
  var final=self+new Vector3(away.X,away.Y,0)*clear;
  return Allows(self,final,threats)?final:null;
 }
}
