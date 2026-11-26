using MetaBot.Decision.Selection;
namespace MetaBot.Decision.Activities;

// Finite terminal value, separate from the existing log outcome cost. Base VData
// damage is an estimate, not a lethal-shot promise or native firing authority.
public static class LastHitReadiness
{
    public static Estimate Value(LeashScene scene,in LeashTarget target)
    {
        static Estimate Neutral()=>Estimate.From(0,SourceId.DeveloperPrior,estimated:true);
        if(target.Class!=LeashTargetClass.Minion||!target.InPrimaryRange||!target.Alive)
            return Estimate.From(0,SourceId.Assessment);
        if(target.AdmittedTick!=scene.Tick||!target.Position.HasValue||target.Position.Source!=SourceId.Admission||target.Position.Age!=0||
            target.Health.Source!=SourceId.Admission||target.Health.Age!=0||!target.Health.TryValue(out float hp)||hp<=0||
            !scene.WeaponDamageBound||!scene.WeaponDamage.TryValue(out float shot)||shot<=0)
            return Neutral();
        float weight=scene.TargetWeights.LastHit;
        if(!float.IsFinite(weight)||weight<0)return Neutral();
        float Curve(float health,float damage)=>Math.Clamp(2-health/damage,0,1);
        float value=weight*Curve(hp,shot);
        float upperShot=shot+scene.WeaponDamage.Spread,upperHp=hp+target.Health.Spread;
        if(!float.IsFinite(upperShot)||!float.IsFinite(upperHp))return Neutral();
        float lowerShot=shot-scene.WeaponDamage.Spread;
        float minimum=lowerShot>0?weight*Curve(upperHp,lowerShot):0;
        float maximum=weight*Curve(Math.Max(0,hp-target.Health.Spread),upperShot);
        return Estimate.From(value,SourceId.Assessment,Math.Max(value-minimum,maximum-value),
            Math.Max(target.Health.Age,scene.WeaponDamage.Age),estimated:true);
    }
}
