using MetaBot.Model;
using Xunit;
public class NativeCampNameTests
{
 [Theory]
 [InlineData("dock_authority_camp")][InlineData("se_utility_neutrals")]
 [InlineData("nw_utility_south_neutrals")][InlineData("park_club_camp")]
 public void ActualNativeOutputNamesMatchTheirAuthoredPrefabSites(string native)
 {
  Assert.True(NativeCampClearWitness.SameSite("[PR#]"+native,native));
  Assert.True(NativeCampClearWitness.SameSite(native,"[PR#]"+native));
  Assert.True(NativeCampClearWitness.SameSite(native,native));
 }
 [Theory]
 [InlineData("dock_authority_camp_extra")][InlineData("DOCK_AUTHORITY_CAMP")]
 [InlineData("foo[PR#]dock_authority_camp")][InlineData("[OTHER]dock_authority_camp")]
 [InlineData("[PR#][PR#]dock_authority_camp")][InlineData(" dock_authority_camp")]
 [InlineData("")][InlineData(null)]
 public void NoFuzzySuffixCaseInteriorPrefixOtherPrefixRepeatedPrefixWhitespaceOrEmptyMatch(string? other)
  =>Assert.False(NativeCampClearWitness.SameSite("[PR#]dock_authority_camp",other));
 [Fact] public void EmptyNormalizedNameIsNotIdentity()
  =>Assert.False(NativeCampClearWitness.SameSite("[PR#]","[PR#]"));
 [Fact] public void NameMatchDoesNotRelaxTripLifeOrOwnedKillerRequirements()
 {
  Assert.True(NativeCampClearWitness.SameSite("[PR#]dock_authority_camp","dock_authority_camp"));
  var joined=new NativeCampClearJoin(1,1,1,1,0,0,100,120,true,true);
  Assert.True(NativeCampClearWitness.Accept(joined));
  Assert.False(NativeCampClearWitness.Accept(joined with{Activator=2}));
  Assert.False(NativeCampClearWitness.Accept(joined with{TripLife=2}));
  Assert.False(NativeCampClearWitness.Accept(joined with{ActiveTrip=false}));
  Assert.False(NativeCampClearWitness.Accept(joined with{AlreadyCleared=true}));
 }
}
