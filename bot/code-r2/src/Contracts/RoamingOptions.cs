namespace Bot.Contracts;

// Values are copied by Perception. Unknown safety/health is never a zero-cost clear.
public enum RoamingOptionKind { OtherWave, OtherSafeCamp, SideCamp, Sinners, DefendWalker, Gank, JoinFight, SplitPush, Rune, Buy }
public sealed record RoamingCandidate(ulong Id, RoamingOptionKind Kind, WorldPoint Destination,
    uint Target, int Lane, bool? Safe, bool? Useful, double TravelSeconds,
    float Opportunity, float? EncounterDamageUpper=null, bool RosterComplete=false);
public sealed record RoamingObservation(bool Enabled, bool RoamingUnlocked, double? MatchElapsed,
    float OwnHealth, float MaximumHealth, IReadOnlyList<RoamingCandidate> Candidates);
public sealed record RoamingAssessment(RoamingCandidate Candidate, bool Eligible, float Score, string Reason);
public sealed record BuildPurchaseObservation(uint Actor,uint Life,uint Controller,uint Item,int Cost,
    int Wallet,int Inventory,bool Alive,bool NativeShopPermission,bool CommandAvailable,bool ImbueSupported);
public sealed record BuildPurchaseReceipt(BuildPurchaseObservation Before, BuildPurchaseObservation After, bool Dispatched);
