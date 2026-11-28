using MetaBot.Model;
using MetaBot.Decision;
using Bot.Utility;
using System.Numerics;
// N5_ONE_VALUE_UNIT F5/F6 glue (n6; n4 hook 21:18). Admitted frame facts only; no new native, nav or path query.
internal static partial class LeashingNativeController
{
    private static float? Fraction(ObservedEntity e)=>e.Fields.HasFlag(PolicyField.VisibleResources)?e.VisibleHealthFraction:null;
    // F5: the fight around `enemy`, valued in the one unit. Participants = this bot + allies within 1,300 u of it.
    private static FightValueEstimate OneValueFight(Actor a,ObservedEntity enemy,Vector3 point,ObservedEntity[] nearbyAllies,ObservedEntity[] enemies,float hp,float max,double matchSeconds,Vector3 self)
    {
        var them=enemies.Where(e=>Vector3.Distance(e.Position,enemy.Position)<=1300).Select(Fraction).ToArray();
        double? engagement=enemy.Fields.HasFlag(PolicyField.ExactHeroResources)&&enemy.Fields.HasFlag(PolicyField.VisibleResources)&&enemy.VisibleHealth is>0&&float.IsFinite(a.Dps)&&a.Dps>0
            ?enemy.VisibleHealth.Value/a.Dps:null;
        // The real-threat loss on the same admitted incoming estimate HeroEncounterCost prices (per-enemy DPS prior).
        int shooters=Math.Max(1,enemies.Count(e=>e.Fields.HasFlag(PolicyField.SelfLineOfFire)&&e.SelfLineOfFire&&Vector3.Distance(e.Position,point)<=1300));
        float rate=hp>0?shooters*HeroEncounterCost.DpsPerEnemy/hp:0;
        return OneValueEngagements.Fight(matchSeconds,nearbyAllies.Length,max>0?hp/max:0,nearbyAllies.Select(Fraction).ToArray(),them,
            Vector3.Distance(self,point)/RoamingSpeedPrior,engagement,rate,a.HealthProfile.ThreatWeight,a.DangerProfile.IncomingMemorySeconds);
    }
}
