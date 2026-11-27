using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision.Selection;
using System.Numerics;
using System.Runtime.CompilerServices;

internal static partial class LeashingNativeController
{
    private static readonly bool ZiplineObserveEnabled=Environment.GetEnvironmentVariable("N5_ZIPLINE_OBSERVE")=="1";
    private sealed class ZiplineWitness
    {
        internal uint Life;internal int NextReceipt;internal bool? Previous;
        internal readonly ZiplineWitnessCounts Counts=new();
    }
    private static readonly ConditionalWeakTable<Actor,ZiplineWitness> ZiplineWitnesses=new();
    internal static void ObserveNativeZipline(AbilityAttemptEvent e)
    {
        ObserveZiplineTripMetrics(e);
        if(!ZiplineObserveEnabled)return;
        var c=e.Controller;if(c is not{IsValid:true}||!Controllers.TryGetValue(c.EntityHandle,out var seat))return;
        var pawn=c.GetHeroPawn();if(pawn is not{IsValid:true,IsAlive:true}||!Actors.TryGetValue(pawn.EntityHandle,out var a)
            ||a.Controller!=c.EntityHandle||a.Life!=seat.Life)return;
        var s=ZiplineWitnesses.GetValue(a,_=>new());
        if(s.Life!=a.Life){ZiplineWitnesses.Remove(a);s=new(){Life=a.Life};ZiplineWitnesses.Add(a,s);}
        int tick=GlobalVars.TickCount;bool? usingZipline=pawn.ModifierProp?.HasModifierState(EModifierState.UsingZipline);
        var goal=a.Port.Command;int age=tick-goal.Tick;
        float? distance=goal.Stand.HasValue?Vector3.Distance(pawn.Position,goal.Stand.Value):null;
        bool longGoal=a.PhaseDecision?.Phase>=Bot.Contracts.GamePhase.ROAMING&&age is >=0 and <=1&&goal.MoveRequested&&!goal.HoldOnly
            &&a.Activity is ActivityKind.FarmCamp or ActivityKind.CatchWave or ActivityKind.DefendStructure&&distance>=3000;
        if(!s.Counts.Add(tick,usingZipline,longGoal))return;
        bool changed=usingZipline!=s.Previous;s.Previous=usingZipline;
        if(tick<s.NextReceipt&&!changed)return;
        s.NextReceipt=tick+64;
        var zip=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.Ability_ZipLine)?.Schema as Schema.CCitadel_Ability_ZipLine;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_ZIPLINE_NATIVE",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick,
            time=GlobalVars.CurTime,clock=GameRules.GameClock,phase=a.PhaseDecision?.Phase.ToString(),activity=a.Activity.ToString(),
            goalAgeTicks=age,distance,longGoal,usingZipline,attachState=zip is null?(int?)null:(int)zip.m_eAttachState,
            attachedLane=zip?.m_iAttachedZipLineLane,speed=zip?.m_flCasterSpeed,
            nativeZiplineHeld=((ulong)e.HeldButtons&(ulong)InputButton.Zipline)!=0,nativeMantleHeld=((ulong)e.HeldButtons&(ulong)InputButton.Mantle)!=0,
            nativeZiplineChanged=((ulong)e.ChangedButtons&(ulong)InputButton.Zipline)!=0,
            schedule=pawn.BotBrain is{IsValid:true} brain?brain.Schedule:null,
            counts=new{s.Counts.Samples,s.Counts.Unknown,s.Counts.Using,s.Counts.LongGoalSamples,s.Counts.LongGoalUnknown,s.Counts.LongGoalUsing,s.Counts.UnobservedTicks,s.Counts.LastTick},
            transportFlag=Environment.GetEnvironmentVariable("N5_PHASE_ZIPLINE")=="1",policyInput=false,
            scope="PASSIVE owned raw pre-AbilityThink/native-state observation; no control. Unknown/gaps/death not zero; inventory is not ride. Native-only baseline requires transportFlag=false; trip and arrival not inferred."});
    }
}
