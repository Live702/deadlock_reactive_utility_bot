namespace Bot.Contracts;
// Static public map points and detached, expiring safety assessments. Units/sim seconds.
public readonly record struct ZiplineNode(int Index,WorldPoint Position,bool Enabled,bool MountDisabled,bool OneWay);
public sealed record ZiplinePath(string Id,int Lane,int FirstTeam,OwnedValues<ZiplineNode> Nodes);
public readonly record struct ZiplineNodeSafety(int Index,bool? Safe);
public sealed record ZiplineTravelObservation(MessageEnvelope Envelope,bool Unlocked,WorldPoint Self,WorldPoint Goal,
    int Lane,int Team,float HealthFraction,bool? AbilityReady,bool NativeRiding,
    ZiplinePath Path,OwnedValues<ZiplineNodeSafety> Safety);
public readonly record struct ZiplineRoute(bool Offer,string Path,int Lane,int Entry,int Exit,int Direction,
    WorldPoint EntryRope,WorldPoint ExitRope,float WalkSeconds,float RideSeconds,float Saving,string Reason);
public enum ZiplineTravelStage { Idle,Approach,Boarding,Riding,Detaching,Completed,Failed }
public readonly record struct ZiplineTripObservation(BotSession Actor,int Tick,double Time,bool ScopeFresh,
    bool UsingZipline,int? AttachState,int? AttachedLane,WorldPoint Self,bool OnGround,
    bool Ready,bool LandingSafe,float Progress);
public readonly record struct ZiplineTripCommand(ZiplineTravelStage Stage,bool OwnMovement,bool RequestBoard,
    bool RequestDismount,ulong Pulse,string Reason);
