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
    private static readonly bool TargetChoiceEnabled=Environment.GetEnvironmentVariable("N5_TARGET_CHOICE")=="1";
    private static uint ChooseUtilityTarget(Actor a,CCitadelPlayerPawn pawn,PolicyFrame frame,uint activityFocus)
    {
        a.ChoicePolicy??=new(new(Enabled:true,KillInProgressBonus:KillPreferenceEnabled?KillInProgressBonus:0));a.ChoiceThreats??=new();
        var now=UtilityNow();var revision=new Revision(checked(++a.UtilityObservation));
        var envelope=new MessageEnvelope(a.UtilityGoals.Actor,now,new(now.Tick.Value+16),revision,new(1),new(0));
        var snapshot=LegacyTargetChoiceCapture.Capture(envelope,pawn,frame,a.Targets,a.Team,a.Lane,a.Range,a.WeaponRangeVerified,
            a.Activity==ActivityKind.LanePresence,a.ChoiceThreats,KillPreferenceEnabled?(handle,fraction)=>KillProgress(a,handle,fraction):null);
        var choice=a.ChoicePolicy.Choose(snapshot);
        if(HeroFinisherAdmission.Enabled&&a.Activity==ActivityKind.LanePresence&&a.Trade?.HeroDecision is{} finisher)
            choice=HeroFinisherCompatibility.PromoteCommonFocus(a.Scene,snapshot,choice,finisher);
        uint focus=choice.Focus.Target.HasValue?checked((uint)choice.Focus.Target.Value.Id.Value):0;
        bool ownsFocus=a.Activity!=ActivityKind.PressureStructure;
        a.ChoiceLife=a.Life;a.Scene.UtilityFocusEnabled=ownsFocus;a.Scene.UtilityFocus=focus;a.Scene.UtilityFocusExpires=envelope.ExpiresAfterTick.Value;
        if(choice.Tier==TargetChoiceTier.ProjectedHeroFinisher)
            a.Scene.UtilityFocusExpires=Math.Min(a.Scene.UtilityFocusExpires,now.Tick.Value+Math.Max(0,(long)Math.Floor((a.Scene.HeroFinisherExpiresAt-now.Simulation.Value)*64)));
        a.Scene.UtilityFocusValue=choice.Value;a.Scene.UtilityFireRequested=choice.Fire==FireDisposition.Request;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_TARGET_CHOICE",new{actor=a.Handle,life=a.Life,tick=now.Tick.Value,decision=a.Decision+1,
            observation=revision.Value,focus,fire=choice.Fire.ToString(),tier=choice.Tier.ToString(),choice.Value,choice.Reason,expires=a.Scene.UtilityFocusExpires,
            ownsFocus,pressureFocusPreserved=ownsFocus?(uint?)null:activityFocus,killPreference=KillPreferenceEnabled,focusKillInProgress=KillPreferenceEnabled&&focus!=0?KillProgress(a,focus,null):null,eligibleInputs=snapshot.Candidates.Count,finisherFacts=choice.Tier==TargetChoiceTier.ProjectedHeroFinisher?"Qualified current hero policy + native health snapshot; producer age Unknown":"No authorized hero finisher; ordinary choice retained",
            scope="common Utility focus; SetEnemy submission/readback, shots and kills are separate; native cease/exclusivity unsupported"});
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
