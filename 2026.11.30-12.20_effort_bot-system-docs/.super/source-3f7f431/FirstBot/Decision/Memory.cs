namespace MetaBot.Decision;
public enum LifeWitness : byte { None, AdmittedSighting, SeenDeath, PublicDeath, AdmittedRespawn }
public readonly record struct EnemyMemory(PlayerLife Identity,uint Pawn,PositionEstimate LastPosition,Estimate LastHealth,float LastSeen,bool AliveKnown,Estimate PersistentNetWorth,float PositionAt=0,float HealthAt=0,float NetWorthAt=0);
// Explicit admitted witness only. No native getters, inferred death, account ID or handle-index repair.
public sealed class Memory(int capacity=64)
{
    private readonly EnemyMemory[] entries=new EnemyMemory[capacity];private int count;
    public ReadOnlySpan<EnemyMemory> Entries=>entries.AsSpan(0,count);
    public bool Observe(uint player,uint pawn,float now,LifeWitness witness,PositionEstimate position=default,Estimate health=default,Estimate netWorth=default,uint? witnessLife=null)
    {
        if(player==0||!float.IsFinite(now)||now<0||witness==LifeWitness.None)return false;
        int i=0;for(;i<count;i++)if(entries[i].Identity.Player==player)break;
        if(i==count){if(count==entries.Length)return false;entries[count++]=new(new(player,0,false),0,default,default,now,false,default);}
        var old=entries[i];if(now<old.LastSeen)return false;
        bool dead=witness is LifeWitness.SeenDeath or LifeWitness.PublicDeath;
        // Producer must bind a death to the life observed at event time, not the life current at delivery.
        if(dead&&(old.Pawn!=pawn||witnessLife==null||witnessLife.Value!=old.Identity.Life))return false;
        bool reset=dead||witness==LifeWitness.AdmittedRespawn;
        uint life=old.Identity.Life;
        // Duplicated death/respawn receipts do not increment twice for the same already-known state/pawn.
        if(dead && old.AliveKnown || witness==LifeWitness.AdmittedRespawn && (!old.AliveKnown||old.Pawn!=pawn))life++;
        var identity=new PlayerLife(player,life,reset||old.Identity.LifeKnown);
        bool changedPawn=old.Pawn!=0&&old.Pawn!=pawn;
        bool uncertainLife=changedPawn&&witness==LifeWitness.AdmittedSighting;
        entries[i]=new(identity with {LifeKnown=identity.LifeKnown&&!uncertainLife},pawn,
            dead?default:position.HasValue?position:reset||uncertainLife?default:old.LastPosition,
            dead?default:health.HasValue?health:reset||uncertainLife?default:old.LastHealth,now,!dead,
            netWorth.HasValue?netWorth:old.PersistentNetWorth,position.HasValue?now:old.PositionAt,health.HasValue?now:old.HealthAt,netWorth.HasValue?now:old.NetWorthAt);
        return true;
    }
    public bool TryRead(uint player,float now,out EnemyMemory memory)
    {
        foreach(var e in Entries)if(e.Identity.Player==player&&float.IsFinite(now)&&now>=e.LastSeen)
        {
            Estimate Age(Estimate value,float at)=>value.TryValue(out float v)?Estimate.From(v,value.Source,value.Spread,value.Age+now-at,value.Precision,value.Status==EstimateStatus.Estimated):value;
            memory=e with {LastPosition=e.LastPosition.HasValue?e.LastPosition with {Age=e.LastPosition.Age+now-e.PositionAt}:default,
                LastHealth=Age(e.LastHealth,e.HealthAt),PersistentNetWorth=Age(e.PersistentNetWorth,e.NetWorthAt)};return true;
        }
        memory=default;return false;
    }
    // A missing sighting changes no life epoch and refreshes no timestamp.
}
