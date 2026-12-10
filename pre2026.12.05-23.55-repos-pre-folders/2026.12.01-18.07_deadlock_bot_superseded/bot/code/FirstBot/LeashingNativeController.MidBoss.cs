using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision.Selection;
using System.Numerics;
using System.Runtime.CompilerServices;

internal static partial class LeashingNativeController
{
    internal static readonly bool MidBossOptionEnabled=Environment.GetEnvironmentVariable("N5_MID_BOSS")=="1";
    // n1 16:11: first-pass utility-chosen Mid Boss (remembered own-team sighting + bounded lift). Default OFF; needs N5_MID_BOSS.
    internal static readonly bool MidBossUtilityEnabled=Environment.GetEnvironmentVariable("N5_MID_BOSS_UTILITY")=="1";
    // One memory per (match, team): teammates share sight in game, and a new match id starts empty.
    private static readonly Dictionary<(Bot.Contracts.MatchId Match,int Team),MidBossMemory> MidBossMemories=[];
    private static MidBossMemory MidBossMemoryFor(Actor a)
    {
        var key=(a.UtilityMatch,a.Team);
        if(!MidBossMemories.TryGetValue(key,out var memory)){memory=new();MidBossMemories[key]=memory;}
        return memory;
    }
    private sealed class MidBossState
    {
        internal uint Life,Boss;internal uint? LastNativeEnemy;internal MidBossFireLease Lease;internal int NextReceipt;
        internal bool? Window,Pit,Damageable;internal int? Hp,MaximumHp;
        internal long Selected,BlockedPrimary,PermittedPrimary,Shots;internal string Last="";
    }
    private static readonly ConditionalWeakTable<Actor,MidBossState> MidBossStates=new();
    private static MidBossState MidBossFor(Actor a)
    {
        var s=MidBossStates.GetValue(a,_=>new());
        if(s.Life!=a.Life){MidBossStates.Remove(a);s=new(){Life=a.Life};MidBossStates.Add(a,s);}
        return s;
    }
    private static void SelectMidBoss(Actor a,uint boss)
    {
        var s=MidBossFor(a);s.Boss=boss;s.Selected++;
    }
    private static void PlanMidBossFire(Actor a,CCitadelPlayerPawn pawn)
    {
        if(!MidBossOptionEnabled||a.Activity!=ActivityKind.MidBoss)return;
        var s=MidBossFor(a);int tick=GlobalVars.TickCount;
        var boss=new EntityRef(new(s.Boss),new(1),a.UtilityMatch);
        bool seenAlive=false;float? distance=null;s.Window=s.Pit=s.Damageable=null;s.Hp=s.MaximumHp=null;
        bool open=MidBossFireRules.Open(EndingContentEnabled,a.PhaseDecision);
        if(open&&CBaseEntity.FromHandle(s.Boss) is{IsValid:true} target&&target.Schema is Schema.CNPC_MidBoss)
        {
            var frame=PolicyPerception.Capture(pawn,[target],"native-aim-utility-target",requireSelfShot:true);
            var seen=frame.AdmittedEntities.FirstOrDefault(e=>e.Handle==s.Boss&&e.Fields.HasFlag(PolicyField.EndingObjective)
                &&e.Fields.HasFlag(PolicyField.SelfLineOfFire)&&e.SelfLineOfFire&&e.Observer==a.Handle);
            if(seen!=null&&PolicyPerception.Use(frame,"native-aim-utility-target",seen.Handle))
            {
                seenAlive=seen.Alive==true;var facts=seen.EndingObjective;
                s.Window=facts?.MidBossDamageWindow;s.Pit=facts?.OwnPitEligible;s.Damageable=facts?.Damageable;
                distance=Vector3.Distance(pawn.EyePosition,seen.Position);
                if(seen.Fields.HasFlag(PolicyField.VisibleResources)){s.Hp=seen.VisibleHealth;s.MaximumHp=seen.VisibleMaximumHealth;}
            }
        }
        s.Lease=MidBossFireRules.Assess(new(a.UtilityGoals.Actor,boss,tick,seenAlive,s.Damageable,s.Window,s.Pit,distance,a.WeaponRangeVerified?a.Range:null));
        if(tick>=s.NextReceipt||s.Last!=s.Lease.Reason)
        {
            s.NextReceipt=tick+64;s.Last=s.Lease.Reason;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_MID_BOSS_OPTION",new{actor=a.Handle,life=a.Life,tick,clock=GameRules.GameClock,
                phase=a.PhaseDecision?.Phase.ToString(),open,boss=s.Boss,s.Selected,seenAlive,s.Window,s.Pit,s.Damageable,s.Hp,s.MaximumHp,
                distance,workingRange=MidBossFireRules.WorkingRange,lease=s.Lease,s.LastNativeEnemy,s.BlockedPrimary,s.PermittedPrimary,s.Shots,
                scope="current OWN sight damage-window/pit/HP facts and primary permission only; idle shield and unknown gate forbid utility fire; no kill, reward or claim inferred"});
        }
    }
    internal static void ApplyMidBossFirePort(AbilityAttemptEvent e)
    {
        if(!MidBossOptionEnabled)return;
        var c=e.Controller;if(c is not{IsValid:true}||!Controllers.TryGetValue(c.EntityHandle,out var seat))return;
        var pawn=c.GetHeroPawn();if(pawn is not{IsValid:true,IsAlive:true}||!Actors.TryGetValue(pawn.EntityHandle,out var a)
            ||a.Controller!=c.EntityHandle||a.Life!=seat.Life||a.Activity!=ActivityKind.MidBoss)return;
        var s=MidBossFor(a);var boss=new EntityRef(new(s.Boss),new(1),a.UtilityMatch);
        s.LastNativeEnemy=pawn.BotBrain is{IsValid:true} brain?brain.Enemy?.EntityHandle:null;
        ulong block=MidBossButtonAdapter.Compose(true,true,MidBossFireRules.Open(EndingContentEnabled,a.PhaseDecision),
            s.Lease,a.UtilityGoals.Actor,boss,GlobalVars.TickCount,a.Focus==s.Boss&&a.NativeChosen==s.Boss&&s.LastNativeEnemy==s.Boss);
        bool allow=(block&(ulong)InputButton.Attack)==0;
        // This option requests ordinary bullets only. No new force, view, movement,
        // damage or state setter. Reload and every locomotion button remain untouched.
        e.Block((InputButton)block);
        if(((ulong)e.HeldButtons&(ulong)InputButton.Attack)!=0)
        {if(allow)s.PermittedPrimary++;else s.BlockedPrimary++;}
    }
    private static void ObserveMidBossShot(Actor a)
    {
        if(!MidBossOptionEnabled||a.Activity!=ActivityKind.MidBoss)return;
        var s=MidBossFor(a);s.Shots++;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_MID_BOSS_SHOT",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,boss=s.Boss,
            chosen=a.NativeChosen,focus=a.Focus,lastPreThinkEnemy=s.LastNativeEnemy,lease=s.Lease,s.Window,s.Pit,s.Shots,
            scope="native owned GunFired event during MidBoss activity; chosen/lease are contemporaneous intent, not actual hit target or positive HP loss"});
    }
}
