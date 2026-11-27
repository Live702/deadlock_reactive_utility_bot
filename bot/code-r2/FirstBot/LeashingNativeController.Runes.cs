using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Positioning;
using System.Numerics;
using System.Runtime.CompilerServices;

internal static partial class LeashingNativeController
{
    internal static readonly bool RuneCollectionFixEnabled=Environment.GetEnvironmentVariable("N5_RUNE_COLLECTION_FIX")=="1";
    internal static readonly bool RuneApproachEnabled=Environment.GetEnvironmentVariable("N5_RUNE_APPROACH")=="1";
    internal static readonly bool RuneOptionEnabled=Environment.GetEnvironmentVariable("N5_PHASE_RUNE")=="1";
    private sealed class RuneHost
    {
        internal readonly RunePlatformHost[] Platforms=[new(),new()];
        internal uint Life;internal readonly RuneMeleeState[] Sites=[new(),new()];
        internal readonly RuneVisitState[] Visits=[new(),new()];
        internal readonly RuneClimbProgress[] Climbs=[new(),new()];
        internal BotSession Owner;internal EntityRef LeasePickup;internal EntityRef Pickup;internal int Site,Frame=-100,NextReceipt;internal RuneMeleeAction Action;
        internal int HeavyBlockedAttempt=-1;internal EntityRef HeavyBlockedPickup,HeavyWindowPickup;
        internal float HeavyWindowStarted;internal long HeavyWindow,HeavyWindowCommands,HeavyMissingPB;internal RuneIncoming? HeavyFirstIncoming;
        internal uint FacingPickup;internal BotSession FacingOwner;internal int FacingFrame=-100;
        internal int NextCollectionReceipt;internal string LastCollectionBlocker="";
        internal int NextBuffTick;internal bool OwnedButton;internal long Wins,Holds,Releases,ForceCallbacks,BlockCallbacks;internal int BuffMask;internal string Reason="NoSelection";
    }
    private static readonly ConditionalWeakTable<Actor,RuneHost> Runes=new();
    private static readonly RuneWindowKnowledge RuneConsumed=new();
    private static RuneHost RuneFor(Actor a)
    {
        var s=Runes.GetValue(a,_=>new());
        if(s.Life!=a.Life){CloseRuneWindows(a,s,"LifeChanged");Runes.Remove(a);s=new(){Life=a.Life};Runes.Add(a,s);}
        return s;
    }
    private static void AddRuneProducerCandidates(Actor a,Vector3 self)
    {
        if(!PhaseGateEnabled||!RuneOptionEnabled||GameRules.GameClock<300)return;
        // Identity discovery only, not pickup availability or hidden position knowledge.
        foreach(var e in NativeCandidateInventory.For(NativeCandidateInventory.Rune).Where(e=>e.IsValid)
            .OrderBy(e=>Vector3.DistanceSquared(self,e.Position)).Take(4))
            if(!a.Candidates.Any(x=>x.EntityHandle==e.EntityHandle))a.Candidates.Add(e);
    }
    private static void CollectRunePhaseCandidates(Actor a,PolicyFrame frame,PhaseGateDecision gate)
    {
        if(!RuneOptionEnabled||!gate.CanOffer(PhaseOption.Rune)||a.PhaseObservation is not{} phase
            ||!a.Scene.Health.TryValue(out float hp)||!a.Scene.MaximumHealth.TryValue(out float max))return;
        var s=RuneFor(a);RuneDecision best=default;bool bestPublic=false;float bestHazard=0;
        double clock=GameRules.GameClock;int window=RuneApproachPolicy.Window(clock);
        var troops=WaveFrontDefinition.Grounded(LanePositioning.Troops(frame),ApprovedGroundMovement.ClassifierReference).ToArray();
        var allies=frame.AdmittedEntities.Where(x=>x.Kind=="AlliedHero"&&x.Team==a.Team&&x.Alive==true).ToArray();
        var visible=frame.AdmittedEntities.Where(e=>e.Kind=="RunePickup"&&e.Fields.HasFlag(PolicyField.RuneAvailability)
            &&e.Fields.HasFlag(PolicyField.SelfLineOfFire)&&e.SelfLineOfFire&&e.Observer==a.Handle).ToArray();
        var refusals=new List<object>(2);
        (PhaseSafetyState Safety,float Wave,float? Damage,float Hazard) Costs(Vector3 destination)
        {
            float? lag=null;
            if(LaneGeometryCatalog.Current.TryGetValue(a.Lane,out var path))
            {
                var wave=troops.Where(t=>t.Team==a.Team&&t.Lane==a.Lane).Select(t=>path.ProjectXY(t.Position,a.Team).Progress).ToArray();
                bool waveNearby=troops.Any(t=>t.Team==a.Team&&t.Lane==a.Lane&&Vector3.Distance(t.Position,destination)<=1200);
                if(wave.Length>0&&waveNearby)lag=wave.Max()-path.ProjectXY(destination,a.Team).Progress;
            }
            float? ally=allies.Length==0?null:allies.Min(x=>Vector3.Distance(x.Position,destination));
            bool threat=frame.AdmittedEntities.Any(x=>x.Kind=="EnemyHero"&&x.Alive==true&&Vector3.Distance(x.Position,destination)<1000);
            var safety=PhaseSafeArea.Assess(new(lag,ally,null,threat,null));
            var field=MetaBot.Decision.Assessments.Fields.At(destination,a.Team,
                System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
            float? damage=field.UnknownThreats==0&&field.ExpectedDamage.TryValue(out float expected)?Math.Max(0,expected):null;
            float waveCost=troops.Any(t=>t.Team!=a.Team&&t.Lane==a.Lane&&Vector3.Distance(t.Position,frame.Self.Position)<1800)?5:0;
            float hazard=ScoreStructurePoint(a,frame.Self.Position,destination).Total+HotStoveCost.At(frame.Self.Position,destination,a.HotView,a.HotProfile);
            return(safety.State,waveCost,damage,hazard);
        }
        for(int site=0;site<2;site++)
        {
            Vector3 anchor=NativeRuneFacts.Sites[site].Position;
            var own=visible.Where(e=>Vector3.Distance(e.Position,anchor)<=200&&e.Rune is{Active:true,Interactive:true}).OrderBy(e=>e.Handle).FirstOrDefault();
            var visit=s.Visits[site];var climb=s.Climbs[site];
            bool selectedSite=s.Wins>0&&a.Activity==ActivityKind.TakeRune&&s.Site==site;
            if(RuneCollectionFixEnabled&&climb.Observe(a.UtilityGoals.Actor,frame.Time,selectedSite,frame.Self.Position.Z))
            {
                visit.Refuse(frame.Time,"NoClimbProgress;SiteBackoff300s");
                EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_COLLECTION",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,site,
                    reason="NoClimbProgress",climb.Started,climb.HighestObservedZ,climb.EverAbove600,climb.RetryAfter,
                    scope="selected trip lacked observed ownZ>600 within20s; offer withdrawn/sitebackoff300s; no engine Stop or collection credit"});
            }
            bool climbAllowed=!RuneCollectionFixEnabled||climb.CanOffer(a.UtilityGoals.Actor,frame.Time);
            if(RuneApproachEnabled)
                visit.Observe(a.UtilityGoals.Actor,window,frame.Time,s.Wins>0&&a.Activity==ActivityKind.TakeRune&&s.Site==site,
                    Vector3.Distance(frame.Self.Position,anchor),own!=null);
            bool knownConsumed=RuneConsumed.Consumed(a.UtilityMatch,new(a.Controller),site,window);
            bool canVisit=!RuneApproachEnabled||!knownConsumed&&visit.CanOffer(a.UtilityGoals.Actor,window,frame.Time);
            if(RunePlatformAccessEnabled&&own==null&&!RunePlatformAccessPolicy.PublicVisitEligible(site,World(frame.Self.Position),World(NativeRuneFacts.Sites[0].Position),World(NativeRuneFacts.Sites[1].Position)))
            {refusals.Add(new{site,reason="PublicAccessNearestSiteWithin3000Only"});continue;}
            if(!climbAllowed){refusals.Add(new{site,reason=climb.Reason,climb.RetryAfter,climb.HighestObservedZ,climb.EverAbove600});continue;}
            if(!canVisit){refusals.Add(new{site,reason=knownConsumed?"ObservedOwnBuffGainThisPublicWindow":visit.Reason,visit.RetryAfter,visit.KnownConsumedThisWindow});continue;}
            if(own!=null)
            {
                var target=new EntityRef(new(own.Handle),new(1),a.UtilityMatch);
                if(s.Sites[site].CanOffer(a.UtilityGoals.Actor,target,frame.Time))
                {
                    var c=Costs(own.Position);var pickup=new RunePickupObservation(target,site,World(own.Position),true,true,true);
                    var candidate=RuneCollectionPolicy.Choose(RuneCollectionFixEnabled,new(phase.Envelope,true,clock,World(frame.Self.Position),hp,max,c.Safety,c.Wave,c.Damage,new([pickup])));
                    candidate=candidate with{Score=candidate.Score-c.Hazard};
                    if(candidate.Offer&&(!best.Offer||candidate.Score>best.Score)){best=candidate;bestPublic=false;bestHazard=c.Hazard;}
                }
                else
                {
                    refusals.Add(new{site,reason="KnownPickupMeleeBudgetExhausted"});
                    if(RuneApproachEnabled){visit.Refuse(frame.Time,"KnownPickupMeleeBudgetExhausted;ReturnToUtility");continue;}
                }
            }
            if(RuneApproachEnabled)
            {
                var c=Costs(anchor);
                var proposal=RuneApproachPolicy.Choose(true,new(phase.Envelope,clock,site,World(frame.Self.Position),World(anchor),hp,max,c.Safety,c.Wave,c.Damage,visit.KnownConsumedThisWindow));
                if(proposal.Offer)
                {
                    float score=proposal.Score-c.Hazard;
                    if(!best.Offer||score>best.Score){best=new(true,default,site,proposal.Destination,score,proposal.Reason);bestPublic=true;bestHazard=c.Hazard;}
                }
                else refusals.Add(new{site,reason="PublicPriorTimeHealthOrWindowUnavailable"});
            }
            else if(own==null)refusals.Add(new{site,reason="NoCurrentOwnSightActiveInteractivePickup;PublicApproachDisabled"});
        }
        bool offered=false;string routeReason="NoEligibleRuneOffer";float? snappedZ=null;bool? elevationQualified=null;
        if(best.Offer)
        {
            int radius=bestPublic?200:100;
            Vector3? ground;bool accessQualified=false;
            if(RunePlatformAccessEnabled)
            {
                ground=PrepareRunePlatform(a,frame,best,s,out routeReason);accessQualified=ground.HasValue;
                if(ground is{} accessPoint)
                {
                    var accessCosts=Costs(accessPoint);var originalCosts=Costs(Vector(best.Destination));
                    var prior=RunePolicy.Score(World(frame.Self.Position),best.Destination,hp,max,originalCosts.Safety,originalCosts.Wave,originalCosts.Damage);
                    var current=RunePolicy.Score(World(frame.Self.Position),best.Destination,hp,max,accessCosts.Safety,accessCosts.Wave,accessCosts.Damage);
                    var score=RunePlatformAccessPolicy.RouteScore(best.Score,bestHazard,accessCosts.Hazard,prior,current);
                    if(score is{} value)best=best with{Score=value};
                    else {ground=null;accessQualified=false;routeReason="NonfiniteOrUnknownRuneAccessCost";}
                }
            }
            else {a.Snaps++;ground=Nav.GetNearestPoint(Vector(best.Destination),maxDistance:radius,hull:0);}
            snappedZ=ground is{} observedGround&&PositionEstimate.Finite(observedGround)?observedGround.Z:null;
            if(RuneCollectionFixEnabled&&!RunePlatformAccessEnabled)elevationQualified=RuneCollectionPolicy.GroundAtPickupElevation(best.Destination,
                ground is{} g&&PositionEstimate.Finite(g)?new(true,World(g)):default,radius);
            if(ground is{} p&&PositionEstimate.Finite(p)&&(RunePlatformAccessEnabled?accessQualified:Vector3.Distance(p,Vector(best.Destination))<=radius&&(!RuneCollectionFixEnabled||elevationQualified==true)))
            {
                var point=new PositionChoice(true,0,PositionEstimate.From(p,SourceId.NativeRouteSample,estimated:true),Estimate.From(best.Score,SourceId.Utility),false,EstimateStatus.Estimated,HoldOnly:RunePlatformAccessEnabled&&s.Platforms[best.Site].Stage==RunePlatformStage.InMeleeRange);
                var selected=best;bool publicSelected=bestPublic;
                offered=OfferPhasePlan(a,new(PhaseOption.Rune,ActivityKind.TakeRune,point,0,false,best.Score,best.Reason,best.Site+1),()=>
                {
                    if(selected.Pickup.Id.Value!=0&&s.Pickup!=selected.Pickup&&CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle) is{IsValid:true} actor)
                    {s.BuffMask=OwnRuneBuffs(actor);s.NextBuffTick=GlobalVars.TickCount+16;}
                    if(s.Pickup!=selected.Pickup||s.Site!=selected.Site||s.Wins==0)
                        EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_SELECTED",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,
                            pickup=selected.Pickup,site=selected.Site,publicApproach=publicSelected,selected.Score,selected.Reason,scope="winning utility callback; public approach has NO pickup/focus/fire or collection proof"});
                    s.Wins++;s.Pickup=selected.Pickup;s.Site=selected.Site;
                    if(RunePlatformAccessEnabled&&s.Platforms[s.Site].InputPolicy.Begin(a.UtilityGoals.Actor,s.Platforms[s.Site].Route.Rope,frame.Time))
                        {s.Platforms[s.Site].HasOwnedAttach=false;s.Platforms[s.Site].NativeClimbSeen=false;}
                    if(RuneApproachEnabled)s.Visits[s.Site].Selected(a.UtilityGoals.Actor,window,frame.Time);
                    if(RuneCollectionFixEnabled)s.Climbs[s.Site].Selected(a.UtilityGoals.Actor,frame.Time,frame.Self.Position.Z);
                    if(s.Pickup.Id.Value!=0)s.Sites[s.Site].Selected(a.UtilityGoals.Actor,s.Pickup,frame.Time);
                },UtilityWinnerLabel.Roam(RoamingOptionKind.Rune,"Rune"));
                routeReason=offered?"Registered;SelectionStillCompetes":"SharedOfferCapacityOrPhaseRefused";
            }
            else if(!RunePlatformAccessEnabled)routeReason=RuneCollectionFixEnabled?"UnreachableElevation":"NativeGroundSnapRefused";
        }
        if(GlobalVars.TickCount>=s.NextReceipt)
        {
            s.NextReceipt=GlobalVars.TickCount+64;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_OPTION",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,clock,
                phase=gate.Phase.ToString(),offered,publicApproach=bestPublic,approachEnabled=RuneApproachEnabled,collectionFixEnabled=RuneCollectionFixEnabled,platformAccessEnabled=RunePlatformAccessEnabled,trueHoldEnabled=RuneTrueHoldEnabled,ownQualifiedVisible=visible.Count(e=>e.Rune is{Active:true,Interactive:true}),occupancy=bestPublic?"Unknown":"OnlyOwnSightGrantsPickup",choice=best,
                hazard=bestHazard,routeReason,snappedZ,elevationQualified,requestedZ=best.Offer?(float?)best.Destination.Z:null,refusals=refusals.ToArray(),activity=a.Activity.ToString(),s.Wins,s.Holds,s.Releases,s.ForceCallbacks,s.BlockCallbacks,s.Reason,
                visits=s.Visits.Select((v,site)=>new{site,stage=v.Stage.ToString(),v.Reason,v.RetryAfter,v.KnownConsumedThisWindow}).ToArray(),
                snapBudget=RunePlatformAccessEnabled?2:1,scope="ALWAYS from300s: public map/time grants approach ONLY; own sight active+interactive still required for melee; no collection from empty/partial/disappearance"});
        }
    }
    private static int OwnRuneBuffs(CCitadelPlayerPawn pawn)
    {
        int result=0;for(int i=0;i<NativeRuneFacts.Pickups.Length;i++)
            if(pawn.ModifierProp?.HasModifier(NativeRuneFacts.Pickups[i])==true)result|=1<<i;
        return result;
    }
    private static void PlanRuneMelee(Actor a,CCitadelPlayerPawn pawn)
    {
        if(!RuneOptionEnabled)return;
        var s=RuneFor(a);PlanRunePlatformInput(a,pawn,s);s.FacingPickup=0;int tick=GlobalVars.TickCount;bool selected=a.Activity==ActivityKind.TakeRune&&s.Pickup.Id.Value!=0&&(!RuneApproachEnabled||s.Visits[s.Site].Active)
            &&(!RunePlatformAccessEnabled||s.Platforms[s.Site].Grounded==true&&s.Platforms[s.Site].ClimbState==0);
        if(!selected&&s.Pickup.Id.Value==0){s.Frame=tick;s.Action=RuneMeleeAction.None;EmitRuneCollectionGate(a,pawn,s,null,null,null,null,null);return;}
        bool own=false;bool? active=null,interactive=null;bool radius=false,facing=false;
        float? pickupDistance=null,yawDifference=null,pitchDifference=null;
        if(selected&&CBaseEntity.FromHandle((uint)s.Pickup.Id.Value) is{IsValid:true} pickup)
        {
            var consumer=RuneSightConsumer.For(RuneCollectionFixEnabled);
            var frame=PolicyPerception.Capture(pawn,[pickup],consumer);
            var seen=frame.AdmittedEntities.FirstOrDefault(x=>x.Handle==pickup.EntityHandle&&x.Fields.HasFlag(PolicyField.RuneAvailability)
                &&x.Fields.HasFlag(PolicyField.SelfLineOfFire)&&x.SelfLineOfFire&&x.Observer==a.Handle);
            if(seen!=null&&PolicyPerception.Use(frame,consumer,seen.Handle))
            {
                own=true;active=seen.Rune?.Active;interactive=seen.Rune?.Interactive;
                pickupDistance=Vector3.Distance(pawn.Position,seen.Position);radius=pickupDistance<=85;
                var delta=seen.Position-pawn.EyePosition;
                float yaw=MathF.Atan2(delta.Y,delta.X)*180/MathF.PI;
                float yawError=MathF.Abs(MathF.IEEERemainder(yaw-pawn.EyeAngles.Y,360));
                float pitch=-MathF.Atan2(delta.Z,new Vector2(delta.X,delta.Y).Length())*180/MathF.PI;
                yawDifference=float.IsFinite(yawError)?yawError:null;float pitchError=MathF.Abs(pitch-pawn.EyeAngles.X);pitchDifference=float.IsFinite(pitchError)?pitchError:null;
                facing=float.IsFinite(yawError)&&yawError<=30&&pitchDifference<=35;
            }
        }
        if(RunePlatformAccessEnabled&&RunePlatformAccessPolicy.MayFacePickup(selected,own,active,interactive,pickupDistance??float.NaN))
        {s.FacingPickup=(uint)s.Pickup.Id.Value;s.FacingOwner=a.UtilityGoals.Actor;s.FacingFrame=tick;}
        var melee=NativeTargetFacts.Melee(pawn);
        bool? ready=melee is{IsValid:true}?!melee.IsOnCooldown&&!melee.IsChanneling:null;
        var observation=new RuneMeleeObservation(a.UtilityGoals.Actor,tick,GlobalVars.CurTime,s.Pickup,selected,own,active,interactive,radius,facing,NativeTargetFacts.NativePunchBindingKnown(pawn),ready);
        var decision=s.Sites[s.Site].Tick(observation);
        EmitRuneCollectionGate(a,pawn,s,observation,pickupDistance,yawDifference,pitchDifference,decision);
        s.Owner=a.UtilityGoals.Actor;s.LeasePickup=s.Pickup;s.Frame=tick;s.Action=decision.Action;s.Reason=decision.Reason;
        if(decision.Action==RuneMeleeAction.HoldHeavy)s.Holds++;
        if(decision.Action==RuneMeleeAction.Release)s.Releases++;
        int gained=0;
        if(selected&&tick>=s.NextBuffTick)
        {s.NextBuffTick=tick+16;int buffs=OwnRuneBuffs(pawn);gained=buffs&~s.BuffMask;s.BuffMask=buffs;}
        if(selected&&decision.Attempts>0&&gained!=0)
        {
            if(RuneApproachEnabled)
            {
                int knownWindow=RuneApproachPolicy.Window(GameRules.GameClock);
                s.Visits[s.Site].ObserveOwnedBuffGain(a.UtilityGoals.Actor,knownWindow,GlobalVars.CurTime);
                RuneConsumed.ObserveOwnedBuffGain(a.UtilityMatch,new(a.Controller),s.Site,knownWindow);
            }
            EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_OWN_BUFF_GAIN",new{actor=a.Handle,life=a.Life,tick,pickup=s.Pickup,site=s.Site,gained,
                attempts=decision.Attempts,scope="new OWN exact subclass modifier presence during selected attempted trip; no qualified-hit join, refresh detection or collection certificate"});
        }
        if(selected&&(tick%64==0||decision.Action==RuneMeleeAction.Release))
            EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_MELEE",new{actor=a.Handle,life=a.Life,tick,pickup=s.Pickup,site=s.Site,own,active,interactive,radius,facing,ready,
                observedAttackType=(melee?.Schema as Schema.CCitadel_Ability_HoldMelee)?.m_eCurrentAttackType.ToString(),
                observedAttackState=(melee?.Schema as Schema.CCitadel_Ability_HoldMelee)?.m_eCurrentAttackState.ToString(),decision,
                scope="Weapon1 ordinary input .8s heavy candidate /1.2s recovery; max3 attempts/20s per site generation+life; no hit or collection credited"});
    }
    private static void EmitRuneCollectionGate(Actor a,CCitadelPlayerPawn pawn,RuneHost s,RuneMeleeObservation? observation,float? distance,float? yaw,float? pitch,RuneMeleeDecision? decision)
    {
        if(!RuneCollectionFixEnabled||a.Activity!=ActivityKind.TakeRune&&s.Pickup.Id.Value==0)return;
        string blocker=observation is{} gate?RuneCollectionPolicy.GateBlocker(gate):"PublicApproachOnly;NoSelectedCurrentPickup";
        int tick=GlobalVars.TickCount;if(tick<s.NextCollectionReceipt&&blocker==s.LastCollectionBlocker)return;
        s.NextCollectionReceipt=tick+64;s.LastCollectionBlocker=blocker;
        var p=pawn.Position;float siteDistance=Vector3.Distance(p,NativeRuneFacts.Sites[s.Site].Position);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_COLLECTION",new{actor=a.Handle,life=a.Life,tick,time=GlobalVars.CurTime,site=s.Site,
            activity=a.Activity.ToString(),pickup=s.Pickup.Id.Value,startGateBlocker=blocker,observation,decision,pickupDistance=distance,yawError=yaw,pitchError=pitch,
            ownPosition=PositionEstimate.Finite(p)?new{x=p.X,y=p.Y,z=p.Z}:null,siteDistance=float.IsFinite(siteDistance)?(float?)siteDistance:null,
            visit=s.Visits[s.Site].Stage.ToString(),
            climb=new{s.Climbs[s.Site].Active,s.Climbs[s.Site].Started,s.Climbs[s.Site].HighestObservedZ,s.Climbs[s.Site].EverAbove600,s.Climbs[s.Site].RetryAfter,s.Climbs[s.Site].Reason},
            enteredClimbRopeTrigger=(bool?)null,climbTriggerEvidence="Unknown: retained trigger origins lack volume bounds; no owned enter-output binding",s.Wins,s.Holds,s.Releases,s.ForceCallbacks,s.BlockCallbacks,
            scope="current own start-gate witness; Ready=false during an existing charge need not stop it, see decision; public position/time is NOT pickup knowledge; no input/hit/buff/pickup credited by this row"});
    }
    internal static void ObserveRunePickupEvent(CCitadelPlayerPawn pawn,string item)
    {
        ObserveUnfilteredOwnedRunePickup(pawn,item);
        if(!RuneOptionEnabled||!Actors.TryGetValue(pawn.EntityHandle,out var a)||!Runes.TryGetValue(a,out var s)
            ||s.Life!=a.Life||s.Pickup.Id.Value==0||s.Sites[s.Site].Attempts==0||a.Activity!=ActivityKind.TakeRune)return;
        bool close=Vector3.Distance(pawn.Position,NativeRuneFacts.Sites[s.Site].Position)<=200;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_PICKUP_EVENT",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,
            item,pickup=s.Pickup,site=s.Site,close,
            scope="native item_pickup exact rune subclass for current owned actor/trip; event lacks pickup handle, not an independently joined heavy-hit certificate"});
    }
    internal static void ApplyRuneMeleePort(AbilityAttemptEvent e)
    {
        if(!RuneOptionEnabled||RuneTrueHoldEnabled)return; // ON uses ordinary usercmd held/changed edges.
        var c=e.Controller;if(c is not{IsValid:true}||!Controllers.TryGetValue(c.EntityHandle,out var seat))return;
        var pawn=c.GetHeroPawn();if(pawn is not{IsValid:true,IsAlive:true}||!Actors.TryGetValue(pawn.EntityHandle,out var a)
            ||a.Controller!=c.EntityHandle||a.Life!=seat.Life)return;
        var s=RuneFor(a);
        var masks=RuneButtonDelivery.Compose(s.Owner,a.UtilityGoals.Actor,s.Frame,GlobalVars.TickCount,
            a.Activity==ActivityKind.TakeRune&&s.LeasePickup==s.Pickup,s.Action,s.OwnedButton);
        bool wasOwned=s.OwnedButton;
        if(masks.Force!=0){e.Force((InputButton)masks.Force);s.OwnedButton=true;s.ForceCallbacks++;}
        if(masks.Block!=0){e.Block((InputButton)masks.Block);s.OwnedButton=false;s.BlockCallbacks++;}
        if(masks.Force!=0&&!wasOwned||masks.Block!=0&&wasOwned)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_INPUT",new{actor=a.Handle,life=a.Life,frame=s.Frame,commandTick=GlobalVars.TickCount,
                pickup=s.Pickup,site=s.Site,masks.Block,masks.Force,s.ForceCallbacks,s.BlockCallbacks,
                scope="pre-AbilityThink Force/Block request returned; not proof of heavy strike, pickup damage or grant"});
    }
}
