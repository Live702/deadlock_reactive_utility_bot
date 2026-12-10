using Bot.Contracts;
using Bot.Utility;
using Bot.Perception;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Perception.Legacy;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
internal static partial class LeashingNativeController
{
    internal static bool TargetChoiceActive=>TargetChoiceEnabled;
    internal static readonly bool TargetChoiceLaneOwnsEnabled=Environment.GetEnvironmentVariable("N5_TARGET_CHOICE_LANE_OWNS")=="1";
    private static readonly bool TargetChoiceEnabled=Environment.GetEnvironmentVariable("N5_TARGET_CHOICE")=="1";
    // P1 (n2 02:01): rank hero and trooper candidates by the shared kill value (TargetKillValue); default OFF.
    internal static readonly bool TargetKillValueEnabled=Environment.GetEnvironmentVariable("N5_TARGET_KILL_VALUE")=="1";
    // P2 (n2 02:01): hold a lane pick through a sight gap of at most the native reveal 0.25 s (16 ticks); default OFF.
    internal static readonly bool TargetSightHoldEnabled=Environment.GetEnvironmentVariable("N5_TARGET_SIGHT_HOLD")=="1";
    internal const int SightHoldTicks=16;
    // P1: seen health only. Exact HP when the admitted entity carries it (troopers; heroes under own line of fire with the
    // exact binding), else a hero's admitted 10% bin times its admitted maximum (or the prior). No VisibleResources = unseen.
    private static TargetKillValueEstimate KillValueFor(Actor a,CCitadelPlayerPawn pawn,LeashTarget t,ObservedEntity e,float? incoming,int allies=0)
        =>KillValueFor(a,t.Class==LeashTargetClass.Hero,e,incoming,pawn.Health,allies);
    // allies: allied heroes near a HERO target (N5_FIGHT_FOCUS_FIRE); their DPS (our DPS prior each) enters time to kill.
    private static TargetKillValueEstimate KillValueFor(Actor a,bool hero,ObservedEntity e,float? incoming,float ownHealth,int allies=0)
    {
        float? seen=null,maximum=null;
        if(e.Fields.HasFlag(PolicyField.VisibleResources))
        {
            maximum=e.VisibleMaximumHealth is int m&&m>0?m:null;
            if(e.VisibleHealth is int h&&h>0)seen=h;
            else if(hero&&e.VisibleHealthFraction is float fraction&&float.IsFinite(fraction)&&fraction>=0)
                seen=MathF.Max(fraction,.05f)*(maximum??TargetKillValue.Priors.HeroHealth); // a 0 bin is alive: its lower half
        }
        return TargetKillValue.Assess(hero,seen,maximum,a.Dps*(hero&&FightFocusFireEnabled?1+Math.Max(0,allies):1),GameRules.GameClock,incoming??0,ownHealth);
    }
    private static uint ChooseUtilityTarget(Actor a,CCitadelPlayerPawn pawn,PolicyFrame frame,uint activityFocus)
    {
        a.ChoicePolicy??=new(new(Enabled:true,KillInProgressBonus:KillPreferenceEnabled?KillInProgressBonus:0,SharedKillValue:TargetKillValueEnabled,
            SightGapHoldSeconds:TargetSightHoldEnabled?TargetChoicePolicy.MaximumSightGapHoldSeconds:0,PriorityOrder:ChooserPriorityActive));a.ChoiceThreats??=new();
        List<object>? killValues=TargetKillValueEnabled?new():null;List<object>? bands=ChooserPriorityActive?new():null;BaseAssaultFacts? baseFacts=null;
        var now=UtilityNow();var revision=new Revision(checked(++a.UtilityObservation));
        var envelope=new MessageEnvelope(a.UtilityGoals.Actor,now,new(now.Tick.Value+16),revision,new(1),new(0));
        var snapshot=LegacyTargetChoiceCapture.Capture(envelope,pawn,frame,a.Targets,a.Team,a.Lane,a.Range,a.WeaponRangeVerified,
            ChooserCombatAllowed(a),a.ChoiceThreats,KillPreferenceEnabled?(handle,fraction)=>KillProgress(a,handle,fraction):null,
            TargetKillValueEnabled?(t,e,incoming)=>
            {
                var v=KillValueFor(a,pawn,t,e,incoming,FightFocusFireEnabled&&t.Class==LeashTargetClass.Hero?AlliedHeroesNear(a,frame,e.Position):0);
                if(killValues!.Count<8)killValues.Add(new{target=t.Handle,hero=t.Class==LeashTargetClass.Hero,v.Value,v.Souls,v.ThreatSouls,v.Health,v.HealthSeen,v.TimeToKill,v.KillProbability,v.ContactSeconds,v.DpsPrior});
                return v.Value;
            }:null,
            ChooserPriorityActive?(t,e,incoming)=>ChooserBand(a,pawn,frame,t,e,incoming,activityFocus,bands,ref baseFacts):null,
            ChooserPriorityActive?ChooserExtras(a,pawn,frame,bands):null);
        var choice=a.ChoicePolicy.Choose(snapshot);
        if(HeroFinisherAdmission.Enabled&&a.Activity==ActivityKind.LanePresence&&a.Trade?.HeroDecision is{} finisher)
            choice=HeroFinisherCompatibility.PromoteCommonFocus(a.Scene,snapshot,choice,finisher);
        uint focus=choice.Focus.Target.HasValue?checked((uint)choice.Focus.Target.Value.Id.Value):0;
        AdmitChosenExtra(a,focus);
        // J14 (n4, N5_TARGET_CHOICE_LANE_OWNS): the lane chooser owns the focus only where it chooses; other activities keep
        // their own target selection (camp members from CampTargetDelivery), as PressureStructure already did.
        bool ownsFocus=ChooserPriorityActive||a.Activity!=ActivityKind.PressureStructure&&!(TargetChoiceLaneOwnsEnabled&&a.Activity!=ActivityKind.LanePresence);
        a.ChoiceLife=a.Life;a.Scene.UtilityFocusEnabled=ownsFocus;a.Scene.UtilityAllActivities=ChooserPriorityActive;a.Scene.UtilityFocus=focus;a.Scene.UtilityFocusExpires=envelope.ExpiresAfterTick.Value;
        if(choice.Tier==TargetChoiceTier.ProjectedHeroFinisher)
            a.Scene.UtilityFocusExpires=Math.Min(a.Scene.UtilityFocusExpires,now.Tick.Value+Math.Max(0,(long)Math.Floor((a.Scene.HeroFinisherExpiresAt-now.Simulation.Value)*64)));
        a.Scene.UtilityFocusValue=choice.Value;a.Scene.UtilityFireRequested=choice.Fire==FireDisposition.Request;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_TARGET_CHOICE",new{actor=a.Handle,life=a.Life,tick=now.Tick.Value,decision=a.Decision+1,
            observation=revision.Value,focus,fire=choice.Fire.ToString(),tier=choice.Tier.ToString(),choice.Value,choice.Reason,expires=a.Scene.UtilityFocusExpires,
            killValue=TargetKillValueEnabled,killValues,chooserPriority=ChooserPriorityActive,band=ChooserPriorityActive?((PriorityBand)choice.PriorityBand).ToString():null,bands,activity=a.Activity.ToString(),killValueW=TargetKillValueEnabled?OneValueUnitPolicy.W:(float?)null,sightHold=TargetSightHoldEnabled,
            ownsFocus,laneOwns=TargetChoiceLaneOwnsEnabled,pressureFocusPreserved=ownsFocus?(uint?)null:activityFocus,killPreference=KillPreferenceEnabled,focusKillInProgress=KillPreferenceEnabled&&focus!=0?KillProgress(a,focus,null):null,eligibleInputs=snapshot.Candidates.Count,finisherFacts=choice.Tier==TargetChoiceTier.ProjectedHeroFinisher?"Qualified current hero policy + native health snapshot; producer age Unknown":"No authorized hero finisher; ordinary choice retained",
            scope="common Utility focus; SetEnemy submission/readback, shots and kills are separate; native cease/exclusivity unsupported"});
        // N5_CHOOSER_PRIORITY: with no eligible candidate, the activity keeps its own gated target (movement goal).
        if(ChooserPriorityActive&&focus==0)return activityFocus;
        return ownsFocus?focus:activityFocus;
    }
    private static void ExpireUtilityTarget(Actor a)
    {
        if(!TargetChoiceEnabled||!a.Scene.UtilityFocusEnabled||GlobalVars.TickCount<=a.Scene.UtilityFocusExpires&&a.ChoiceLife==a.Life)return;
        if(a.Focus==a.Scene.UtilityFocus){a.Focus=0;a.LastFace=default;a.NativeChosen=0;a.NativeAdmissionTick=-1;}
        a.Scene.UtilityFocus=0;a.Scene.UtilityFireRequested=false;
    }
    private static void ObserveChoiceDamage(Actor a,uint attacker,float hp)
    {
        if(!TargetChoiceEnabled||attacker==0)return;
        a.ChoiceThreats??=new();a.ChoiceThreats.Record(a.UtilityGoals.Actor,LegacyTargetChoiceCapture.Identity(attacker,a.UtilityMatch),GlobalVars.CurTime,hp);
    }
}
