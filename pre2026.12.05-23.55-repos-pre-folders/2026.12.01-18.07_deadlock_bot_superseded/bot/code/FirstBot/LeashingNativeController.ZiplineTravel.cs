using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Positioning;
using System.Numerics;
using System.Runtime.CompilerServices;

internal static partial class LeashingNativeController
{
    internal static readonly bool ZiplineTravelEnabled=Environment.GetEnvironmentVariable("N5_PHASE_ZIPLINE")=="1";
    internal static readonly bool ZiplineTripHoldEnabled=Environment.GetEnvironmentVariable("N5_ZIPLINE_TRIP_HOLD")=="1";
    internal const float TripHoldGoalDrift=4000;
    internal static readonly bool ZiplineNavGroundEnabled=Environment.GetEnvironmentVariable("N5_ZIPLINE_NAV_GROUND")=="1";
    // n1 08:4x ruling (n2 to confirm): before the first wave meets (game clock under 90 s, or our front still unknown)
    // the lane's zipline-safety front is our own Guardian, so the base-to-lane ride Valve's bots take is safe.
    internal static readonly bool ZiplineOpeningFrontEnabled=Environment.GetEnvironmentVariable("N5_ZIPLINE_OPENING_FRONT")=="1";
    internal const float ZiplineOpeningSeconds=90;
    internal static readonly bool ZiplineFrontSafeEnabled=Environment.GetEnvironmentVariable("N5_ZIPLINE_FRONT_SAFE")=="1";
    internal static readonly bool ZiplineNativeRideGuardEnabled=Environment.GetEnvironmentVariable("N5_ZIPLINE_NATIVE_RIDE_GUARD")=="1";
    // Compatibility control arm ONLY. The fixed arm never reads or writes this match-global latch.
    private static bool LegacyNativeZiplineAlreadyObserved;
    private sealed class ZiplineTravelHost
    {
        internal uint Life;internal readonly ZiplineTravelState Trip=new();
        internal readonly ZiplineNativeRideGuard NativeRideGuard=new();
        internal bool? NativeUsing;internal int? NativeAttach;
        internal ZiplinePath? Path;internal OwnedValues<ZiplineNodeSafety> Safety=OwnedValues<ZiplineNodeSafety>.Empty;
        internal MessageEnvelope? Envelope;internal float SafetyAt,HealthFraction;internal bool SelfSafe;
        internal ZiplineRoute Route;internal Vector3 Board,Exit;internal ZiplineTripCommand Command;
        internal int Frame=-100,NextPlan,NextReceipt;internal ulong ConsumedPulse;internal BotSession Owner;
        internal bool BoardRequested;internal string Reason="Idle";internal long Boards,Dismounts;
    }
    private static readonly ConditionalWeakTable<Actor,ZiplineTravelHost> ZiplineTrips=new();
    private static ZiplineTravelHost ZipFor(Actor a)
    {
        var s=ZiplineTrips.GetValue(a,_=>new());
        if(s.Life!=a.Life){ZiplineTrips.Remove(a);s=new(){Life=a.Life};ZiplineTrips.Add(a,s);}
        return s;
    }
    private static void CaptureZiplineSafety(Actor a,PolicyFrame frame)
    {
        if(!ZiplineTravelEnabled||!OwnZiplineLaningEnabled&&a.PhaseDecision?.Phase<GamePhase.ROAMING||a.PhaseObservation is not{} phase)return;
        var s=ZipFor(a);s.Path=ZiplineCatalogue.Paths.AsSpan().ToArray().FirstOrDefault(p=>p.Lane==a.Lane);
        if(s.Path is null)return;
        var lane=LaneGeometryCatalog.Current[a.Lane];var allies=frame.AdmittedEntities.Where(e=>e.Kind=="AlliedHero"&&e.Team==a.Team&&e.Alive==true).ToArray();
        var enemies=frame.AdmittedEntities.Where(e=>e.Kind=="EnemyHero"&&e.Alive==true).ToArray();
        var safe=new ZiplineNodeSafety[s.Path.Nodes.Count];
        for(int i=0;i<safe.Length;i++)
        {
            var point=Vector(s.Path.Nodes[i].Position);
            float? frontKnown=a.Front.TryValue(out float front)?front:null;
            if(ZiplineOpeningFrontEnabled&&(GameRules.GameClock<ZiplineOpeningSeconds||frontKnown is null)&&a.OwnGuardian.HasValue)
            {float own=lane.ProjectXY(a.OwnGuardian.Value,a.Team).Progress;frontKnown=frontKnown is{} f0?MathF.Max(f0,own):own;}   // widening only
            float? lag=frontKnown is{} fr?fr-lane.ProjectXY(point,a.Team).Progress:null;
            float? near=allies.Length==0?null:allies.Min(e=>Vector3.Distance(e.Position,point));
            bool threat=enemies.Any(e=>Vector3.Distance(e.Position,point)<=1400);
            var assessment=PhaseSafeArea.Assess(new(lag,near,null,threat,null));
            // Run 116: the structure kernel exp(clamp(..,-40,4)) is never 0, so "Total>0" marked EVERY node in danger whenever
            // any hazard existed (safe=0 on every path). Under N5_ZIPLINE_FRONT_SAFE the node itself is tested against each
            // untanked hazard's own radius plus the profile margins (the radii the scorer uses), not an epsilon.
            bool admittedDanger=(ZiplineFrontSafeEnabled?NodeInStructureDanger(a,point):ScoreStructurePoint(a,frame.Self.Position,point).Total>0)
                ||HotStoveCost.At(frame.Self.Position,point,a.HotView,a.HotProfile)>0;
            // n2 pre-ruling (06:5x): a node BEHIND our own front is team-known safe. Under N5_ZIPLINE_FRONT_SAFE a node with
            // lag >= 0 behind our known front, no admitted enemy hero within 1,400 u and no admitted structure / hot-stove
            // danger is Safe, even inside the 150 u wave margin or with no ally near. Widening only: anything else keeps
            // the existing assessment (run 114: every route declined).
            bool behindFront=ZiplineFrontSafeEnabled&&lag is{} behind&&float.IsFinite(behind)&&behind>=0&&!threat&&!admittedDanger;
            safe[i]=new(i,behindFront?true:assessment.State==PhaseSafetyState.Unknown?null:assessment.State==PhaseSafetyState.Safe&&!admittedDanger);
        }
        s.Safety=new(safe);s.SafetyAt=frame.Time;s.Envelope=phase.Envelope;
        s.SelfSafe=phase.Safety.State==PhaseSafetyState.Safe&&!enemies.Any(e=>Vector3.Distance(e.Position,frame.Self.Position)<1400);
        s.HealthFraction=a.Scene.Health.TryValue(out float hp)&&a.Scene.MaximumHealth.TryValue(out float max)&&max>0?hp/max:float.NaN;
    }
    // Returns true only when the native boarding/ride task owns locomotion. The
    // ordinary utility command remains unchanged; Approach transforms a local copy.
    private static bool TryZiplineTravel(Actor a,CCitadelPlayerPawn pawn,LeashCommand original,out LeashCommand routed)
    {
        routed=original;
        if(!ZiplineTravelEnabled)return false;
        var s=ZipFor(a);int tick=GlobalVars.TickCount;double now=GlobalVars.CurTime;
        var ability=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.Ability_ZipLine);
        var zip=ability?.Schema as Schema.CCitadel_Ability_ZipLine;
        bool? usingKnown=pawn.ModifierProp?.HasModifierState(EModifierState.UsingZipline);
        bool usingZipline=usingKnown==true;
        int? ownAttach=zip is null?null:(int)zip.m_eAttachState;
        bool physicalKnown=usingKnown.HasValue&&ownAttach.HasValue;
        s.NativeUsing=usingKnown;s.NativeAttach=ownAttach;
        bool nativeRideBlocked;
        if(ZiplineNativeRideGuardEnabled)
        {
            bool previous=s.NativeRideGuard.Blocking;
            var current=a.UtilityGoals.Actor with{Life=new(a.Life)};
            nativeRideBlocked=s.NativeRideGuard.Observe(current,usingKnown,ownAttach,s.Trip.Active,s.BoardRequested,s.Owner);
            if(nativeRideBlocked!=previous)
            {
                s.Reason=nativeRideBlocked?"CurrentActorNativeAttachment;NoAdapterOverride":"NoCurrentNativeAttachment;NormalEligibilityGatesApply";
                EmitZiplineTravel(a,s,tick,true);
            }
            if(nativeRideBlocked){s.Reason="CurrentActorNativeAttachment;NoAdapterOverride";EmitZiplineTravel(a,s,tick);return false;}
        }
        else
        {
            if((usingZipline||ownAttach is 1 or 2 or 3)&&!s.BoardRequested){LegacyNativeZiplineAlreadyObserved=true;s.Reason="NativeAlreadyRiding;NoTransportOverride";return false;}
            nativeRideBlocked=LegacyNativeZiplineAlreadyObserved;
        }
        bool supported=a.Activity is ActivityKind.FarmCamp or ActivityKind.CatchWave or ActivityKind.DefendStructure
            ||OwnZiplineLaningEnabled&&a.Activity is ActivityKind.LanePresence or ActivityKind.Buy or ActivityKind.RetreatHeal;
        bool phaseOk=a.PhaseDecision?.Phase>=GamePhase.ROAMING||OwnZiplineLaningEnabled&&a.PhaseDecision is not null;
        // Run 124 (first real boards; every trip then failed StaleWithdrawnOrTripTimeout within ~0.2 s): plans run at
        // ~4.6 Hz, so a 0.25 s safety age is often exceeded. Under N5_ZIPLINE_TRIP_HOLD the age limit is 1 s, and once
        // the trip is Boarding or later the scope no longer needs the per-tick goal to stay within 300 u (a LanePresence
        // goal follows the wave), only the same actor and life, same lane and a goal within TripHoldGoalDrift.
        float safetyAge=ZiplineTripHoldEnabled?1f:.25f;
        bool safetyFresh=s.Envelope?.Actor==a.UtilityGoals.Actor&&now>=s.SafetyAt&&now-s.SafetyAt<=safetyAge&&s.Path!=null;
        bool assignedLaneKnown=CBaseEntity.FromHandle<CCitadelPlayerController>(a.Controller) is{IsValid:true} controller&&(int)controller.AssignedLane==a.Lane;
        bool scope=assignedLaneKnown&&(OwnZiplineEnabled||a.Executor==LeashMovementExecutor.Valve)&&phaseOk&&supported
            &&original.MoveRequested&&!original.HoldOnly&&original.Stand.HasValue&&original.Actor==a.Handle&&original.Tick==tick
            &&safetyFresh&&physicalKnown&&s.SelfSafe&&s.HealthFraction>=.6f&&PositionEstimate.Finite(pawn.Position)&&!nativeRideBlocked;
        bool ready=ability is{IsValid:true}&&!ability.IsOnCooldown&&zip!=null;
        if(!s.Trip.Active&&scope&&s.SelfSafe&&now>=s.Trip.RetryAfter&&tick>=s.NextPlan)
        {
            s.NextPlan=tick+128;
            var offer=ZiplineTravelPolicy.Choose(true,new(s.Envelope!,true,World(pawn.Position),World(original.Stand.Value),a.Lane,a.Team,s.HealthFraction,ready,usingZipline,s.Path!,s.Safety));
            s.Reason=offer.Offer?offer.Reason:"NoFasterSafeRoute;AvailabilityNotInferred"+(OwnZiplineEnabled?";"+ZiplineDeclineGate(a,pawn,s,original,ready,usingZipline):"");
            if(offer.Offer&&ZiplineNavGroundEnabled)
            {
                // Run 120 (GroundLevelUnknown): ApprovedGroundMovement's "rail" IS the zipline path, so every rope point
                // resolved to PinnedRetreat and no trip could ever board. Under N5_ZIPLINE_NAV_GROUND the board and exit
                // ground come from the nav mesh below the rope node, within the 2-D mount distance (n8: MaxMountDistance2D).
                var b=ZiplineGroundBelow(a,Vector(offer.EntryRope));var e=ZiplineGroundBelow(a,Vector(offer.ExitRope));
                if(b is{} bb&&e is{} ee)
                {
                    s.Route=offer;s.Board=bb;s.Exit=ee;s.BoardRequested=false;s.Owner=a.UtilityGoals.Actor;
                    s.Trip.Begin(s.Owner,offer,World(original.Stand.Value),World(bb),World(ee),now,
                        ZiplineCatalogue.Progress(s.Path!,offer.EntryRope),ZiplineCatalogue.Progress(s.Path!,offer.ExitRope));
                    BeginZiplineMetrics(a,s,World(pawn.Position),World(original.Stand.Value),now);
                }
                else s.Reason=$"NoNavGroundUnderRope(board={(b is null?"none":"ok")},exit={(e is null?"none":"ok")});WalkFallback";
            }
            else if(offer.Offer)
            {
                var boarding=ApprovedGroundMovement.Resolve(a.Lane,Vector(offer.EntryRope));
                var landing=ApprovedGroundMovement.Resolve(a.Lane,Vector(offer.ExitRope));
                if(!boarding.PinnedRetreat&&!landing.PinnedRetreat)
                {
                    a.Snaps++;var board=Nav.GetNearestPoint(boarding.Point,maxDistance:100,hull:0);
                    a.Snaps++;var exit=Nav.GetNearestPoint(landing.Point,maxDistance:100,hull:0);
                    if(board is{} b&&exit is{} e&&PositionEstimate.Finite(b)&&PositionEstimate.Finite(e)
                        &&Vector3.Distance(b,boarding.Point)<=100&&Vector3.Distance(e,landing.Point)<=100
                        &&Vector3.Distance(b,Vector(offer.EntryRope))<=(OwnZiplineEnabled?OwnMountDistance:650)&&Vector3.Distance(e,Vector(offer.ExitRope))<=350
                        &&ApprovedGroundMovement.RailDistance(a.Lane,b)>100&&ApprovedGroundMovement.RailDistance(a.Lane,e)>100)
                    {
                        s.Route=offer;s.Board=b;s.Exit=e;s.BoardRequested=false;s.Owner=a.UtilityGoals.Actor;
                        s.Trip.Begin(s.Owner,offer,World(original.Stand.Value),World(b),World(e),now,
                            ZiplineCatalogue.Progress(s.Path!,offer.EntryRope),ZiplineCatalogue.Progress(s.Path!,offer.ExitRope));
                        BeginZiplineMetrics(a,s,World(pawn.Position),World(original.Stand.Value),now);
                    }
                    else s.Reason="NoQualifiedGroundBoardAndExit;WalkFallback";
                }
                else s.Reason="GroundLevelUnknown;WalkFallback";
            }
        }
        if(!s.Trip.Active){EmitZiplineTravel(a,s,tick);return false;}
        bool committed=ZiplineTripHoldEnabled&&s.Trip.Stage is ZiplineTravelStage.Boarding or ZiplineTravelStage.Riding or ZiplineTravelStage.Detaching;
        if(committed)
        {
            // Run 125: the 4,000 u drift / lane / stand checks still failed the trip ~0.3 s into the ride (the
            // opening LanePresence goal jumps when the first wave spawns). A committed trip now needs only the same
            // actor and life; the ride policy's own aborts (WrongDirection, RideTimeout, landing safety) decide the rest.
            // Receipt-only: which of the old checks would have failed.
            bool owner=s.Owner==a.UtilityGoals.Actor,lane=s.Route.Lane==a.Lane,stand=original.Stand.HasValue,
                drift=stand&&Vector3.Distance(original.Stand.Value,Vector(s.Trip.Goal))<=TripHoldGoalDrift;
            scope=owner&&PositionEstimate.Finite(pawn.Position);
            if(!(lane&&stand&&drift)&&tick>=s.NextReceipt)
                EvidenceJournalWorker.EnqueueDiagnostic("N5_ZIPLINE_TRIP_HOLD",new{actor=a.Handle,life=a.Life,tick,stage=s.Trip.Stage.ToString(),owner,lane,stand,drift,
                    goalDistance=stand?Vector3.Distance(original.Stand.Value,Vector(s.Trip.Goal)):(float?)null,activity=a.Activity.ToString(),
                    scope="committed zipline trip kept although the lane/stand/4,000 u goal checks would have failed it"});
        }
        else scope&=original.Stand.HasValue&&s.Trip.SameGoal(World(original.Stand.Value));
        bool landingSafe=safetyFresh&&s.Route.Exit>=0&&s.Route.Exit<s.Safety.Count&&s.Safety[s.Route.Exit].Safe==true;
        var physical=pawn.Schema as Schema.CCitadelPlayerPawn;
        bool grounded=physical?.m_hGroundEntity is{IsValid:true};
        int? state=zip is null?null:(int)zip.m_eAttachState;
        s.Command=s.Trip.Tick(new(a.UtilityGoals.Actor,tick,now,scope,usingZipline,state,zip?.m_iAttachedZipLineLane,
            World(pawn.Position),grounded,ready,landingSafe,s.Path==null?0:ZiplineCatalogue.Progress(s.Path,World(pawn.Position))));
        s.Frame=tick;s.Reason=s.Command.Reason;
        if(s.Command.RequestBoard)
        {
            // R4 (N5_OWN_ZIPLINE): no native schedule; our own usercmd Zipline hold (OwnZiplineCommand).
            string schedule=OwnZiplineEnabled?"OWN_USERCMD_ZIPLINE_HOLD":ZiplineTravelPolicy.BoardingSchedule(s.Path!,a.Team,s.Route.Direction);
            bool accepted=OwnZiplineEnabled||pawn.BotBrain is{IsValid:true} brain&&brain.SetSchedule(schedule);
            s.BoardRequested=accepted;s.Boards++;a.NativeOrder.Clear();
            RecordZiplineMetricRequest(a,true,accepted);
            EvidenceJournalWorker.EnqueueDiagnostic("N5_ZIPLINE_BOARD_REQUEST",new{actor=a.Handle,life=a.Life,tick,schedule,accepted,
                path=s.Route.Path,s.Route.Entry,s.Route.Exit,s.Route.Direction,
                scope="one native named schedule request; native task owns Zipline input/readiness/facing; return is not attachment"});
            if(!accepted){s.Trip.Abort(now);s.Reason="NativeScheduleRefused;WalkFallback";EmitZiplineTravel(a,s,tick,true);return false;}
        }
        if(s.Trip.Stage==ZiplineTravelStage.Approach)
            routed=original with{Stand=PositionEstimate.From(s.Board,SourceId.NativeRouteSample,estimated:true)};
        EmitZiplineTravel(a,s,tick);
        return s.Command.OwnMovement;
    }
    private static void EmitZiplineTravel(Actor a,ZiplineTravelHost s,int tick,bool force=false)
    {
        if(!force&&tick<s.NextReceipt)return;s.NextReceipt=tick+64;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_ZIPLINE_TRAVEL",new{actor=a.Handle,life=a.Life,tick,phase=a.PhaseDecision?.Phase.ToString(),activity=a.Activity.ToString(),
            stage=s.Trip.Stage.ToString(),s.Reason,path=s.Route.Path,s.Route.Entry,s.Route.Exit,s.Route.Direction,s.Route.WalkSeconds,s.Route.RideSeconds,s.Route.Saving,
            board=World(s.Board),exit=World(s.Exit),s.Boards,s.Dismounts,nativeSeen=ZiplineNativeRideGuardEnabled?s.NativeRideGuard.Blocking:LegacyNativeZiplineAlreadyObserved,
            nativeGuardFix=ZiplineNativeRideGuardEnabled,nativeGuardScope=ZiplineNativeRideGuardEnabled?"current actor/life own attachment":"legacy match-global history",
            s.NativeUsing,s.NativeAttach,adapterOwnsRide=ZiplineNativeRideGuardEnabled?(bool?)s.NativeRideGuard.AdapterOwnsRide:null,
            scope="estimated transport option for existing utility goal; static geometry does not grant current node ownership; arrival only on actual detach+own grounded exit; defaultOFF/HELD"});
    }
    internal static void ApplyZiplineTravelPort(AbilityAttemptEvent e)
    {
        if(!ZiplineTravelEnabled)return;
        var c=e.Controller;if(c is not{IsValid:true}||!Controllers.TryGetValue(c.EntityHandle,out var seat))return;
        var pawn=c.GetHeroPawn();if(pawn is not{IsValid:true,IsAlive:true}||!Actors.TryGetValue(pawn.EntityHandle,out var a)
            ||a.Controller!=c.EntityHandle||a.Life!=seat.Life||!ZiplineTrips.TryGetValue(a,out var s))return;
        int tick=GlobalVars.TickCount;
        if(OwnZiplineEnabled)return;   // R4: our usercmd owns board and dismount input; the Force below is the flag-OFF path only
        // A pulse cannot turn into a ground hop after an unobserved detach.
        if(!ZiplineTravelPolicy.DismountAllowed(s.Owner,a.UtilityGoals.Actor,s.Frame,tick,s.Trip.Active,
            s.Command.RequestDismount,s.Command.Pulse,s.ConsumedPulse,pawn.ModifierProp?.HasModifierState(EModifierState.UsingZipline)))return;
        s.ConsumedPulse=s.Command.Pulse;s.Dismounts++;e.Force(InputButton.Mantle);
        RecordZiplineMetricRequest(a,false);
        ObserveZiplineTripMetrics(e,true);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_ZIPLINE_DISMOUNT_REQUEST",new{actor=a.Handle,life=a.Life,tick,frame=s.Frame,s.ConsumedPulse,s.Dismounts,
            scope="single fresh Mantle bit48 in actual pre-AbilityThink while CURRENT own UsingZipline; native detach lock can refuse; no success from mount release"});
    }
    // Receipt only (run 114: 7,656 "NoFasterSafeRoute", no gate named). The FIRST ZiplineTravelPolicy.Choose gate that
    // fails, plus the path's node safety counts; computed from the same inputs, decides nothing.
    private static string ZiplineDeclineGate(Actor a,CCitadelPlayerPawn pawn,ZiplineTravelHost s,LeashCommand original,bool ready,bool usingZipline)
    {
        if(s.Path is null)return "gate=NoPath";
        var self=World(pawn.Position);var goal=World(original.Stand!.Value);
        int safe=0,unsafeN=0,unknown=0;for(int i=0;i<s.Safety.Count;i++){var v=s.Safety[i].Safe;if(v==true)safe++;else if(v==false)unsafeN++;else unknown++;}
        string nodes=$"nodes={s.Path.Nodes.Count},safe={safe},unsafe={unsafeN},unknown={unknown}";
        if(usingZipline)return "gate=NativeRiding;"+nodes;
        if(!ready)return "gate=AbilityNotReady;"+nodes;
        if(!(s.HealthFraction>=.6f))return "gate=HealthBelow60;"+nodes;
        if(s.Path.Lane!=a.Lane)return "gate=WrongLane;"+nodes;
        float d=ZiplineTravelPolicy.Distance(self,goal);
        if(d<ZiplineTravelPolicy.FarDistance)return $"gate=GoalNear({d:0});"+nodes;
        float nearest=float.PositiveInfinity;for(int i=0;i<s.Path.Nodes.Count;i++)nearest=MathF.Min(nearest,ZiplineTravelPolicy.Distance(self,s.Path.Nodes[i].Position));
        if(nearest>1800)return $"gate=NoEntryWithin1800({nearest:0});"+nodes;
        return $"gate=SafetyOrSaving(goal {d:0});"+nodes;
    }
    private static bool NodeInStructureDanger(Actor a,Vector3 point)
    {
        var p=a.DangerProfile;float margin=p.HullMargin+p.PositionMargin+p.EscapeSpeed*p.EscapeLatency;
        foreach(var h in a.StructureHazards)
        {
            float d=Vector2.Distance(new(point.X,point.Y),new(h.Position.X,h.Position.Y));
            if(!h.Walker){if(!h.Tanked&&d<=MathF.Max(1300,h.GuardianRange)+p.GuardianMargin+margin)return true;}
            else if(d<=StructureDanger.BarrageRadius+margin)return true;
        }
        return false;
    }
    // Nav ground below a rope node (no FindPath): nearest nav point to a spot 250 u under the rope, kept only if it lies
    // within the 2-D mount distance of the rope and not above it.
    private static Vector3? ZiplineGroundBelow(Actor a,Vector3 rope)
    {
        a.Snaps++;
        if(Nav.GetNearestPoint(new(rope.X,rope.Y,rope.Z-250),maxDistance:400,hull:0) is not{} g||!PositionEstimate.Finite(g))return null;
        float h=MathF.Sqrt((g.X-rope.X)*(g.X-rope.X)+(g.Y-rope.Y)*(g.Y-rope.Y));
        return h<=OwnMountDistance&&g.Z<=rope.Z+50?g:null;
    }
}