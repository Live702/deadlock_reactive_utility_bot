using MetaBot.Model;
namespace MetaBot.Decision;
public enum EntityKind : byte { Unknown, Self, Hero, Trooper, Structure, Neutral, AirSoul, GroundSoul, HeavyBox }
public readonly record struct PlayerLife(uint Player,uint Life,bool LifeKnown);
public readonly record struct BeliefEntity(uint Handle,PlayerLife Identity,int Team,EntityKind Kind,PositionEstimate Position,Estimate Alive,Estimate Lane,Estimate Health,Estimate MaximumHealth,Estimate HealthFraction=default);
public readonly record struct OwnState(Estimate Health,Estimate MaximumHealth,Estimate Ammo,Estimate Reloading,Estimate Souls,Estimate Readiness);
// Reusable game-thread storage. A lease expires on any rebuild; workers must detach scalar copies.
public sealed class Belief(int capacity=256)
{
    private readonly BeliefEntity[] entities=new BeliefEntity[capacity];
    private int count,revision;
    public int Tick {get;private set;}
    public float Time {get;private set;}
    public SensingStatus Sensing {get;private set;}
    public BeliefEntity Self {get;private set;}
    public OwnState Own {get;private set;}
    public bool Truncated {get;private set;}
    public Lease Capture(PolicyFrame admitted,int tick,OwnState own)
    {
        count=0;revision++;Tick=tick;Time=admitted.Time;Sensing=admitted.Sensing;Own=own;Truncated=false;
        Self=Copy(admitted.Self,true,admitted.Time);
        for(int i=0;i<admitted.AdmittedEntities.Count;i++)
        {if(count==entities.Length){Truncated=true;break;}entities[count++]=Copy(admitted.AdmittedEntities[i],false,admitted.Time);}
        return new(this,revision);
    }
    private static BeliefEntity Copy(ObservedEntity e,bool self,float now)
    {
        var fields=e.Fields;
        bool Has(PolicyField f)=>self||fields.HasFlag(f);
        bool current=self||e.EvidenceAt is{} at&&float.IsFinite(at)&&at<=now;
        float age=self?0:current?now-e.EvidenceAt!.Value:0;
        var position=current&&Has(PolicyField.Position)?PositionEstimate.From(e.Position,self?SourceId.OwnNative:SourceId.Admission,age:age):default;
        var alive=current&&Has(PolicyField.Alive)&&e.Alive is{} a?Estimate.From(a?1:0,SourceId.Admission,age:age):default;
        var lane=current&&Has(PolicyField.Lane)&&e.Lane is{} l?Estimate.From(l,SourceId.Admission,age:age):default;
        var kind=Has(PolicyField.Kind)?e.Kind switch {"Self"=>EntityKind.Self,"EnemyHero" or "AlliedHero"=>EntityKind.Hero,"Trooper"=>EntityKind.Trooper,"Structure"=>EntityKind.Structure,"NeutralUnit"=>EntityKind.Neutral,_=>EntityKind.Unknown}:EntityKind.Unknown;
        // Native adapter supplies only scoped visible resources; player identity is never invented from a raw handle.
        // N5_STRUCTURE_HP_SIGHT: a last-seen structure HP carries the age since it was SEEN, not the frame's age.
        float hpAge=!self&&e.VisibleHealthAt is{} seenAt&&float.IsFinite(seenAt)&&seenAt<=now?MathF.Max(age,now-seenAt):age;
        var health=current&&Has(PolicyField.VisibleResources)&&e.VisibleHealth is{} hp?Estimate.From(hp,SourceId.Admission,age:hpAge):default;
        var maximum=current&&Has(PolicyField.VisibleResources)&&e.VisibleMaximumHealth is{} max?Estimate.From(max,SourceId.Admission,age:hpAge):default;
        var fraction=current&&Has(PolicyField.VisibleResources)&&e.VisibleHealthFraction is{} part?Estimate.From(part,SourceId.Admission,.050001f,hpAge,.1f,estimated:true):default;
        return new(e.Handle,default,Has(PolicyField.Team)?e.Team:0,kind,position,alive,lane,health,maximum,fraction);
    }
    public readonly struct Lease
    {
        private readonly Belief owner;private readonly int revision;
        internal Lease(Belief owner,int revision){this.owner=owner;this.revision=revision;}
        public bool IsCurrent(int tick)=>owner!=null&&owner.revision==revision&&owner.Tick==tick;
        public bool TryEntities(int tick,out ReadOnlySpan<BeliefEntity> facts)
        {if(IsCurrent(tick)){facts=owner.entities.AsSpan(0,owner.count);return true;}facts=default;return false;}
    }
}
