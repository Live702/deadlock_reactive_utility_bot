using Bot.Contracts;
namespace Bot.Perception;
public static class PublicCampApproach
{
 // Public-site travel geometry only, never a live occupant position.
 public static WorldPoint? Stand(WorldPoint self,WorldPoint site,float offset=700)
 {
  if(!Finite(self)||!Finite(site)||!float.IsFinite(offset)||offset<0)return null;
  double dx=self.X-site.X,dy=self.Y-site.Y,d=Math.Sqrt(dx*dx+dy*dy);
  if(d<1)return site;
  float radius=d<=500?0:d<=850?350:offset;
  return new((float)(site.X+dx/d*radius),(float)(site.Y+dy/d*radius),site.Z);
 }
 public static bool Arrived(WorldPoint self,WorldPoint site)
 {
  if(!Finite(self)||!Finite(site))return false;
  double dx=(double)self.X-site.X,dy=(double)self.Y-site.Y,dz=(double)self.Z-site.Z;
  return dx*dx+dy*dy+dz*dz<=1000d*1000;
 }
 public static WorldPoint Inner(WorldPoint stand,WorldPoint site)
 {
  double dx=stand.X-site.X,dy=stand.Y-site.Y,d=Math.Sqrt(dx*dx+dy*dy);
  return d<1?site:new((float)(site.X+dx/d*350),(float)(site.Y+dy/d*350),site.Z);
 }
 private static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
}
