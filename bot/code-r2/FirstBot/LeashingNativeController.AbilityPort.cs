using DeadworksManaged.Api;
using Bot.Contracts;
using MetaBot.Decision.Selection;

internal static partial class LeashingNativeController
{
    // Default OFF. ON: utility emits an AbilityIntent; the adapter presses it through
    // the pre-AbilityThink button masks and blocks Valve's own ability presses.
    internal static readonly bool AbilityPortEnabled=Environment.GetEnvironmentVariable("N5_ABILITY_PORT")=="1";
    private sealed class AbilityPortState
    {
        internal readonly Bot.Utility.AbilityCastPolicy Policy=new(new(Enabled:true));
        internal uint Life;internal AbilityIntent? Intent;internal AbilityApproval? Approval;internal long Requests,Forced,Blocked,PassedNative;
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
        var target=a.Focus!=0?CBaseEntity.FromHandle<CBaseEntity>(a.Focus):null;
        bool? alive=target is{IsValid:true}?target.Health>0:null;
        float? distance=target is{IsValid:true}&&pawn.IsValid?System.Numerics.Vector3.Distance(pawn.EyePosition,target.Position):null;
        // No native cast-range field is read here: weapon range is a declared proxy.
        float? range=a.WeaponRangeVerified&&float.IsFinite(a.Range)&&a.Range>0?a.Range:null;
        var ability=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.Signature1);
        bool? ready=ability is not{IsValid:true}?null:ability.IsUnlocked&&!ability.IsOnCooldown&&!ability.IsChanneling
            &&!(ability.MaxCharges>0&&ability.RemainingCharges<=0);
        var intent=s.Policy.Choose(new(tick,a.Focus,alive,distance,range,ready));
        bool combat=a.Activity is not(ActivityKind.RetreatHeal or ActivityKind.Buy or ActivityKind.TakeRune);
        s.Approval=s.Policy.Approve(tick,combat);
        if(intent is not null){s.Intent=intent;s.Requests++;}
        else if(s.Intent is{} old&&tick>old.ExpiresAfterTick)s.Intent=null;
    }

    // Adapter side: the pre-AbilityThink hook for the owning bot.
    internal static void ApplyAbilityPort(AbilityAttemptEvent e)
    {
        if(!AbilityPortEnabled)return;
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
