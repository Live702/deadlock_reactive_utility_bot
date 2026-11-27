using Bot.Contracts;
namespace Bot.Utility;
public static class WaveReactivity
{
 public const float MaximumCampDiscount=16,PreferenceMargin=.5f;
 // Lower optional farming value; never inflate a wave or erase its route/health/danger costs.
 public static RoamingAssessment Adjust(bool enabled,RoamingAssessment option,IReadOnlyList<RoamingAssessment> candidates,bool sideCampException=false)
 {
  if(!enabled||!option.Eligible||!float.IsFinite(option.Score)||option.Candidate.Kind is not(RoamingOptionKind.SideCamp or RoamingOptionKind.OtherSafeCamp))return option;
  float best=float.NegativeInfinity;
  foreach(var wave in candidates)
   if(RelevantWave(sideCampException,option.Candidate,wave.Candidate)&&wave.Eligible&&wave.Candidate.Kind==RoamingOptionKind.OtherWave&&wave.Candidate.Safe==true&&wave.Candidate.CatchableWave==true&&float.IsFinite(wave.Score)&&wave.Score>0)best=Math.Max(best,wave.Score);
  if(!float.IsFinite(best))return option;
  float cost=Math.Clamp(option.Score-best+PreferenceMargin,0,MaximumCampDiscount);
  return option with{Score=option.Score-cost,Reason=option.Reason+";CatchableSafeWaveOpportunityCost"};
 }
 private static bool RelevantWave(bool exception,RoamingCandidate camp,RoamingCandidate wave)
 {
  if(!exception||camp.Kind!=RoamingOptionKind.SideCamp)return true;
  if(wave.Lane!=camp.Lane)return wave.UnattendedWave==true;
  // A pushed own wave with no admitted catch opportunity is the early camp window.
  if(camp.OwnWavePushedSafe==true&&camp.OwnWaveCatchable==false)return false;
  return wave.OwnWaveUncoveredAtEnemyTower==true;
 }
 public static bool EstimatedCatchable(bool admittedEnemyWave,float estimatedTravelSeconds)
  =>admittedEnemyWave&&float.IsFinite(estimatedTravelSeconds)&&estimatedTravelSeconds>=0&&estimatedTravelSeconds<=15;
}
