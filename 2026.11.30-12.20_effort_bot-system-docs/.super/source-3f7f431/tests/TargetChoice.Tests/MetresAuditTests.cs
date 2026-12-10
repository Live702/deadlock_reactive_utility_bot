using Bot.Utility.ValveReplica;
using Xunit;
// n2 19:59: wherever Valve DIVIDES by 0.0254 the replica divides too (bit-exact float32); x 39.3701 only where the spec multiplies.
public class MetresAuditTests
{
 [Fact] public void DividingSitesAreBitExactDivisions()
 {
  Assert.Equal(20f/.0254f,ValveLaneFlags.TeamsensePushedRange);       // N-22: teamsense_pushed_range / 0.0254
  Assert.Equal(30f/.0254f,ValveObjectiveData.ZiplineFromBaseEnemyUnits);   // 0x3d75e0
  Assert.Equal(30f/.0254f,ValveZiplineTaskStatus.RideAttackRange);          // 0x856a0a -> 0x3d75e0
  Assert.Equal(30f/.0254f,ValveZipFromBase.MetresToUnits(30));         // n6's rule 12
  Assert.Equal(6f/.0254f,ValveLaneData.SafeSpotTargetRadius);Assert.Equal(7f/.0254f,ValveLaneData.SafeSpotSafetyRadius);
 }
 [Fact] public void TheMultiplyingSiteIsTheStandPullBack()=>Assert.Equal(39.3701f,ValveLaneData.MetresToUnits);   // spec 3 LaneFront: x 39.3701
}
