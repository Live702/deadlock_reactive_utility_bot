using System.Numerics;
using System.Reflection;
using MetaBot.Model;
using Xunit;
public class Run71NullShortLegTests
{
 [Fact]public void ActualEmbeddedAuthoredCatalogueCannotReachRecordedRun71OffCatalogueStand()
 {
  // Invoke the production static catalogue/selector, not a duplicate selector or native-nav mock.
  var type=typeof(ActorGroundReference).Assembly.GetType("ApprovedGroundMovement",throwOnError:true)!;
  var targetType=type.GetNestedType("Target",BindingFlags.NonPublic)!;
  var destination=Activator.CreateInstance(targetType,new Vector3(63.757202f,-2395.3699f,379.2497f),"recorded run71 utility stand",false);
  var shortLeg=type.GetMethod("ShortLeg",BindingFlags.Static|BindingFlags.NonPublic)!;
  var self=new Vector3(1585.65625f,-1287.8125f,383.8125f);
  Assert.True(Vector3.Distance(self,new(63.757202f,-2395.3699f,379.2497f))>1800);
  Assert.Null(shortLeg.Invoke(null,[4,self,destination]));
  // A nearby destination still takes the ordinary OWN route, not fallback.
  var nearby=Activator.CreateInstance(targetType,self+new Vector3(100,0,0),"nearby utility stand",false);
  Assert.NotNull(shortLeg.Invoke(null,[4,self,nearby]));
 }
}
