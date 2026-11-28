using Bot.Utility;
using Xunit;
// N5_PLINTH_ROUTE (run 116: shrine stand right but never reached).
public class PlinthRouteTests
{
 [Fact] public void RingKeepsOnlyStandsWithinTheLiveCap()
 {
  // Shrine at z 1000, ground 640 below the top: ground stands are 360 u below, top-z stands level.
  var ring=PlinthRoute.Ring(0,0,1000,640,430).ToArray();
  Assert.NotEmpty(ring);
  Assert.All(ring,p=>Assert.True(PlinthRoute.WithinCap(p.X,p.Y,p.Z,0,0,1000,430)));
  Assert.Contains(ring,p=>p.Z==640);                 // r=150 at dz -360: 3-D 390, within 430
  Assert.DoesNotContain(ring,p=>p.Z==640&&System.MathF.Sqrt(p.X*p.X+p.Y*p.Y)>240); // r 250/350 at dz -360 exceed the cap
  Assert.Equal(3*PlinthRoute.Angles+PlinthRoute.Angles,ring.Length);
 }
 [Fact] public void CapEdges()
 {
  Assert.True(PlinthRoute.WithinCap(430,0,0,0,0,0,430));Assert.False(PlinthRoute.WithinCap(431,0,0,0,0,0,430));
  Assert.True(PlinthRoute.WithinCap(9999,0,0,0,0,0,float.PositiveInfinity));
 }
}
