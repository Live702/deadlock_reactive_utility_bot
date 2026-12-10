namespace Bot.Contracts;
public readonly record struct MidBossFireObservation(BotSession Actor,EntityRef Boss,int Tick,bool SeenAlive,
    bool? Damageable,bool? DamageWindow,bool? OwnPit,float? Distance,float? Range);
public readonly record struct MidBossFireLease(BotSession Actor,EntityRef Boss,int Tick,bool Permit,string Reason);
