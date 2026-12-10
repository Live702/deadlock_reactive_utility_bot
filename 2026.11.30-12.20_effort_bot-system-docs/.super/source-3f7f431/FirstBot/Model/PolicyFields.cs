namespace MetaBot.Model;
[Flags]
public enum PolicyField { None=0,Position=1,Team=2,Kind=4,Alive=8,Lane=16,Dormant=32,AttackEligibility=64,StructureRange=128,StructureIdentity=256,SoulObservation=512,SelfLineOfFire=1024,ScoreboardFarm=2048,HeroResources=4096,VisibleResources=8192,VisibleStructureTarget=16384,StructureWindup=32768,ExactHeroResources=65536,EndingObjective=131072,RuneAvailability=262144 }
public static class PolicyFields
{
    public static int? VisibleHealthIfAdmitted(ObservedEntity entity)
        =>entity.Fields.HasFlag(PolicyField.VisibleResources)?entity.VisibleHealth:null;
    public const PolicyField Spatial=PolicyField.Position|PolicyField.Team|PolicyField.Kind|PolicyField.Alive;
    public const PolicyField TeamKnown=Spatial|PolicyField.Lane|PolicyField.Dormant;
    public const PolicyField MapPublic=Spatial|PolicyField.Lane|PolicyField.StructureRange|PolicyField.StructureIdentity;
    public const PolicyField Seen=TeamKnown|PolicyField.AttackEligibility|PolicyField.SoulObservation|PolicyField.VisibleResources;
    public static ObservedEntity Scope(ObservedEntity e,VisibilityEvidence v)
    {
        var f=v.Fields;
        return e with {Team=f.HasFlag(PolicyField.Team)?e.Team:0,Kind=f.HasFlag(PolicyField.Kind)?e.Kind:"unknown",
            Alive=f.HasFlag(PolicyField.Alive)?e.Alive:null,Lane=f.HasFlag(PolicyField.Lane)?e.Lane:null,
            Dormant=f.HasFlag(PolicyField.Dormant)?e.Dormant:null,NativeAttack=f.HasFlag(PolicyField.AttackEligibility)?e.NativeAttack:null,
            StructureRange=f.HasFlag(PolicyField.StructureRange)?e.StructureRange:null,
            StructureRole=f.HasFlag(PolicyField.StructureIdentity)?e.StructureRole:null,
            StructureType=f.HasFlag(PolicyField.StructureIdentity)?e.StructureType:null,
            Soul=f.HasFlag(PolicyField.SoulObservation)?e.Soul:null,
            SelfLineOfFire=f.HasFlag(PolicyField.SelfLineOfFire) && v.SelfLineOfFire,
            VisibleHealth=f.HasFlag(PolicyField.VisibleResources)&&(e.Kind!="EnemyHero"||f.HasFlag(PolicyField.ExactHeroResources)&&v.State==Visibility.Visible&&v.SelfLineOfFire)?e.VisibleHealth:null,VisibleMaximumHealth=f.HasFlag(PolicyField.VisibleResources)&&(e.Kind!="EnemyHero"||f.HasFlag(PolicyField.ExactHeroResources)&&v.State==Visibility.Visible&&v.SelfLineOfFire)?e.VisibleMaximumHealth:null,
            VisibleHealthFraction=f.HasFlag(PolicyField.VisibleResources)?e.VisibleHealthFraction:null,
            HeroHealthSample=f.HasFlag(PolicyField.VisibleResources)&&f.HasFlag(PolicyField.ExactHeroResources)&&v.State==Visibility.Visible&&v.SelfLineOfFire?e.HeroHealthSample:null,
            StructureTargetsSelf=f.HasFlag(PolicyField.VisibleStructureTarget)?e.StructureTargetsSelf:null,StructureTankedByFriendly=f.HasFlag(PolicyField.VisibleStructureTarget)?e.StructureTankedByFriendly:null,
            StructureWindup=f.HasFlag(PolicyField.StructureWindup)?e.StructureWindup:null,
            EndingObjective=f.HasFlag(PolicyField.EndingObjective)&&f.HasFlag(PolicyField.SelfLineOfFire)&&v.State==Visibility.Visible&&v.SelfLineOfFire?e.EndingObjective:null,
            Rune=f.HasFlag(PolicyField.RuneAvailability)&&v.State==Visibility.Visible&&v.SelfLineOfFire?e.Rune:null,
            Hero=f.HasFlag(PolicyField.ScoreboardFarm) && f.HasFlag(PolicyField.HeroResources)?e.Hero:null,
            FieldSources=e.FieldSources,Fields=f,KnowledgeSource=v.Source,Observer=v.Observer,EvidenceAt=v.ObservedAt,VisionRange=v.Range,VisionFov=v.Fov,
            VisibleHealthAt=f.HasFlag(PolicyField.VisibleResources)?e.VisibleHealthAt:null};
    }
}
