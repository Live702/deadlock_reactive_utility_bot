namespace Bot.Contracts;

// Detached current-Plan admitted ally facts; no native objects or shared-state writes.
public readonly record struct EndingSupportAlly(EntityRef Entity,int Team,WorldPoint Position,bool? Alive);
public readonly record struct EndingSupportAssessment(float Bonus,int AllyCount,float? Distance,float? HealthFraction,string Reason);
