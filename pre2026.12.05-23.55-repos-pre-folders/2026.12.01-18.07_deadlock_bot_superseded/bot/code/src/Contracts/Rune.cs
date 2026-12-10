namespace Bot.Contracts;

// Immutable own-sight pickup snapshots. World units / simulation seconds / HP.
// Envelope owns the actor life, capture revision, expiry and configuration.
// Active or interactive null means Unknown, never an empty/collected rune.
public readonly record struct RunePickupObservation(EntityRef Entity,int Site,WorldPoint Position,
    bool OwnSight,bool? Active,bool? Interactive);
public sealed record RuneObservation(MessageEnvelope Envelope,bool Unlocked,double MatchSeconds,
    WorldPoint Self,float Health,float MaximumHealth,PhaseSafetyState Safety,float WaveOpportunityCost,
    float? ExpectedDamage,OwnedValues<RunePickupObservation> Pickups);
public readonly record struct RuneDecision(bool Offer,EntityRef Pickup,int Site,WorldPoint Destination,
    float Score,string Reason);
public readonly record struct RuneMeleeObservation(BotSession Actor,int Tick,double Time,EntityRef Pickup,
    bool Selected,bool FreshOwnSight,bool? Active,bool? Interactive,bool InRadius,bool Facing,
    bool BindingKnown,bool? Ready);
public enum RuneMeleeAction { None, HoldHeavy, Release }
public readonly record struct RuneMeleeDecision(RuneMeleeAction Action,int Attempts,bool Exhausted,string Reason);

// Public static site and timing permit inspection, never a pickup/fire grant.
public readonly record struct RuneApproachObservation(MessageEnvelope Envelope,double MatchSeconds,int Site,
    WorldPoint Self,WorldPoint SitePosition,float Health,float MaximumHealth,PhaseSafetyState Safety,
    float WaveOpportunityCost,float? ExpectedDamage,bool KnownConsumedThisWindow);
public readonly record struct RuneApproachDecision(bool Offer,int Site,WorldPoint Destination,float Score,string Reason);
public enum RuneVisitStage { Idle,Approaching,Inspecting,Engaging,Backoff }
