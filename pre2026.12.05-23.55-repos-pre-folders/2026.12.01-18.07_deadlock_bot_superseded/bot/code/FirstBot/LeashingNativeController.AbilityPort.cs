using DeadworksManaged.Api;
using Bot.Contracts;
using MetaBot.Decision.Selection;

internal static partial class LeashingNativeController
{
    // Default OFF. ON: utility emits an AbilityIntent; the adapter presses it through
    // the pre-AbilityThink button masks and blocks Valve's own ability presses.
    internal static readonly bool AbilityPortEnabled=Environment.GetEnvironmentVariable("N5_ABILITY_PORT")=="1"&&!MetaBot.ReplicaDisable.Abilities;
    private sealed class AbilityPortState
    {
        internal readonly Bot.Utility.AbilityCastPolicy Policy=new(new(Enabled:true));
        internal int NextReceipt;internal uint Life;internal AbilityIntent? Intent;internal AbilityApproval? Approval;internal long Requests,Forced,Blocked,PassedNative;
    }
    private static readonly Dictionary<uint,AbilityPortState> AbilityPort=new();
    private static AbilityPortState AbilityStateFor(Actor a)
    {
        if(!AbilityPort.TryGetValue(a.Handle,out var s)||s.Life!=a.Life)AbilityPort[a.Handle]=s=new(){Life=a.Life};
        return s;
    }

    // Utility side: once per frame, from current focus and own ability facts.
    private static void PlanAbility(Actor a,CCitadelPlayerPawn pawn)
    {
        if(!AbilityPortEnabled)return;
        var s=AbilityStateFor(a);int tick=GlobalVars.TickCount;
        // No native cast-range field is read here: weapon range is a declared proxy.
        float? range=a.WeaponRangeVerified&&float.IsFinite(a.Range)&&a.Range>0?a.Range:null;
        var ability=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.Signature1);
        bool? ready=ability is not{IsValid:true}?null:ability.IsUnlocked&&!ability.IsOnCooldown&&!ability.IsChanneling
            &&!(ability.MaxCharges>0&&ability.RemainingCharges<=0);
        var observed=MetaBot.Decision.Activities.AbilityObservationCapture.Capture(tick,a.Focus,pawn.EyePosition,a.Scene.Targets,range,ready);
        bool combat=a.Activity is not(ActivityKind.RetreatHeal or ActivityKind.Buy or ActivityKind.TakeRune);
        var opportunity=AbilityIntentEnabled?UtilityAbilityIntentSource.Read(a.Handle,tick):null;
        bool permitted=!AbilityIntentEnabled||opportunity is{Disposition:AbilityUseDisposition.Request}&&opportunity.Focus.Target.HasValue&&opportunity.Focus.Target.Value.Id.Value==a.Focus;
        permitted&=!(MidBossOptionEnabled&&a.Activity==ActivityKind.MidBoss); // This option is ordinary primary fire only.
        var intent=permitted?s.Policy.Choose(observed):null;
        combat&=permitted;
        if(!permitted)s.Intent=null; // Permission withdrawal must not retain the previous pulse.
        s.Approval=s.Policy.Approve(tick,combat);
        if(intent is not null){s.Intent=intent;s.Requests++;}
        else if(s.Intent is{} old&&tick>old.ExpiresAfterTick)s.Intent=null;
        if(tick>=s.NextReceipt)
        {
            s.NextReceipt=tick+64;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_ABILITY_PORT",new{actor=a.Handle,life=a.Life,tick,
                enabled=AbilityPortEnabled,utilityOpportunityEnabled=AbilityIntentEnabled,permitted,activity=a.Activity.ToString(),focus=a.Focus,currentAdmission=observed.TargetAlive==true,
                s.Requests,s.Forced,s.Blocked,s.PassedNative,intent=s.Intent,approval=s.Approval,
                scope="approval and mask requests; native cast events and applied damage are separate evidence"});
        }
    }

    // Adapter side: the pre-AbilityThink hook for the owning bot.
    internal static void ApplyAbilityPort(AbilityAttemptEvent e)
    {
        if(!AbilityPortEnabled)return;
        if(e.Controller is{IsValid:true} lc&&lc.GetHeroPawn() is{IsValid:true} lp&&LevelUpInputWindow(lp.EntityHandle,GlobalVars.TickCount))return; // level-up input owns the ability buttons
        var controller=e.Controller;
        if(controller is not{IsValid:true}||!Controllers.TryGetValue(controller.EntityHandle,out var seat))return;
        var pawn=controller.GetHeroPawn();
        if(pawn is not{IsValid:true,IsAlive:true}||!Actors.TryGetValue(pawn.EntityHandle,out var a)
            ||a.Controller!=controller.EntityHandle||a.Life!=seat.Life)return;
        var s=AbilityStateFor(a);
        var (block,force,passed)=AbilityButtonAdapter.Compose(true,s.Intent,s.Approval,a.Focus,GlobalVars.TickCount,(ulong)e.HeldButtons|(ulong)e.ChangedButtons);
        if(block!=0){e.Block((InputButton)block);if(((ulong)e.HeldButtons&block)!=0)s.Blocked++;}
        if(force!=0){e.Force((InputButton)force);s.Forced++;}
        if(passed!=0)s.PassedNative++;
    }
}
