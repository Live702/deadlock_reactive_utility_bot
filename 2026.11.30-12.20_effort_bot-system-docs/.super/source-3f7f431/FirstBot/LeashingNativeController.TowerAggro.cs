using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;
using Bot.Utility;
// N5_TOWER_AGGRO_ESCAPE (default OFF; USER instant override "tower fire"). THINK STEP: from the plan's admitted facts,
// decide (TowerAggroEscape.Decide) and store PLAIN DATA (tower position, Nav-snapped exit, expiry). USERCMD: execute
// the stored exit with the same native move as the curse-wave escape. No admitted-fact read at usercmd time.
internal static partial class LeashingNativeController
{
    internal static readonly bool TowerAggroEscapeEnabled=Environment.GetEnvironmentVariable("N5_TOWER_AGGRO_ESCAPE")=="1";
    private sealed class TowerBlock{internal uint Tower;internal Vector3 Position;internal float Range,EndedAt;internal bool BeamOnUs;internal int Clamps;}
    private static readonly Dictionary<uint,TowerBlock> TowerBlocks=new();
    private sealed class TowerAggroState{internal uint Tower;internal Vector3 TowerPosition;internal float Range;internal Vector3 Exit;internal float Until,NextOrder,StartedAt;internal int HpAtStart;internal string Reason="";internal bool Owned;}
    private static readonly Dictionary<uint,TowerAggroState> TowerAggro=new();
    internal const float TowerAggroHoldSeconds=.5f;
    private static void SnapshotTowerAggro(Actor a)
    {
        if(!TowerAggroEscapeEnabled||CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle) is not{IsValid:true,IsAlive:true} pawn)return;
        var self=pawn.Position;bool heroHit=HitEnemyHeroWithin(pawn,TowerAggroEscape.AggroSeconds);
        // n2 09:23 (3) data: whether the blocked tower's beam is still on us (plain data for the usercmd-time block).
        // A tower no longer admitted has no visible beam: it reads OFF, so the block then ends on its 3 s timer.
        if(TowerBlocks.TryGetValue(a.Handle,out var block))
            block.BeamOnUs=a.Admitted.TryGetValue(block.Tower,out var blocked)&&blocked.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&blocked.StructureTargetsSelf==true;
        // n2 09:23 (2): base peel at OUR base and a confirm on an enemy at <= 1/8 HP keep priority over the step-out.
        float? confirm=a.Activity is MetaBot.Decision.Selection.ActivityKind.FightHero or MetaBot.Decision.Selection.ActivityKind.Gank&&a.Focus!=0&&
            a.Admitted.TryGetValue(a.Focus,out var focus)&&focus.Kind=="EnemyHero"?focus.VisibleHealthFraction:null;
        if(TowerAggroEscape.Excepted(a.Activity==MetaBot.Decision.Selection.ActivityKind.BaseDefense,confirm))return;
        foreach(var e in a.Admitted.Values)
        {
            if(e.Kind!="Structure"||e.Team==a.Team||e.Alive!=true||!e.Fields.HasFlag(PolicyField.Position))continue;
            if(e.StructureRole is not("guardian" or "walker" or "barrack"))continue;
            float range=e.Fields.HasFlag(PolicyField.StructureRange)&&e.StructureRange is>0?e.StructureRange.Value:1300;
            float d=Vector3.Distance(self,e.Position);
            bool? targetsUs=e.Fields.HasFlag(PolicyField.VisibleStructureTarget)?e.StructureTargetsSelf==true:null;
            bool trooper=a.Admitted.Values.Any(t=>t.Kind=="Trooper"&&t.Team==a.Team&&t.Alive==true&&Vector3.Distance(t.Position,e.Position)<=range);
            var reason=TowerAggroEscape.Decide(d<=range,targetsUs,trooper,heroHit,d);
            if(reason==TowerAggroReason.None||TowerAggroEscape.ExitPoint(self,e.Position,range) is not{} raw)continue;
            var exit=raw;var snap=Nav.GetNearestPoint(raw,maxDistance:250,hull:0);
            if(snap is{} snapped&&float.IsFinite(snapped.X)&&float.IsFinite(snapped.Y)&&float.IsFinite(snapped.Z)&&Vector3.Distance(snapped,e.Position)>range)exit=snapped; // keep raw if the snap lands back inside
            bool fresh=!TowerAggro.TryGetValue(a.Handle,out var s)||s.Tower!=e.Handle||GlobalVars.CurTime>s.Until;
            if(fresh)TowerAggro[a.Handle]=s=new(){Tower=e.Handle,StartedAt=GlobalVars.CurTime,HpAtStart=(int)pawn.Health};
            s!.Exit=exit;s.TowerPosition=e.Position;s.Range=range;s.Until=GlobalVars.CurTime+TowerAggroHoldSeconds;s.Reason=reason.ToString();
            if(fresh)EvidenceJournalWorker.EnqueueDiagnostic("N5_TOWER_AGGRO_ESCAPE",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,tower=e.Handle,role=e.StructureRole,
                reason=s.Reason,distance=d,range,friendlyTrooperInRange=trooper,targetReadable=targetsUs.HasValue,exit=new{exit.X,exit.Y,exit.Z},
                scope="instant step-out: seen beam on us without trooper cover, or n8 aggro rule (hero damage within 3 s inside 600 u) when unreadable"});
            return;
        }
    }
    // Usercmd time: plain data only (stored exit + expiry) and our own pawn.
    private static bool TowerAggroEmergency(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB cmd)
    {
        if(!TowerAggroEscapeEnabled||!TowerAggro.TryGetValue(a.Handle,out var s))return false;
        if(GlobalVars.CurTime>s.Until)
        {
            if(s.Owned){s.Owned=false;a.NativeOrder.Clear();a.NextPath=GlobalVars.CurTime;
                TowerBlocks[a.Handle]=new(){Tower=s.Tower,Position=s.TowerPosition,Range=s.Range,EndedAt=GlobalVars.CurTime,BeamOnUs=true}; // blocked until 3 s AND the beam is off us
                EvidenceJournalWorker.EnqueueDiagnostic("N5_TOWER_AGGRO_OUTCOME",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,tower=s.Tower,reason=s.Reason,
                    seconds=GlobalVars.CurTime-s.StartedAt,hpAtStart=s.HpAtStart,hpNow=(int)pawn.Health,scope="step-out ended (outside range or no longer predicted); hp includes all sources"});}
            TowerAggro.Remove(a.Handle);return false;
        }
        if(pawn.ModifierProp?.HasModifierState(EModifierState.Stunned)==true)return false;
        s.Owned=true;var brain=pawn.BotBrain;
        if(brain is{IsValid:true}&&!LeashAiGuard.Stopped)
        {
            if(GlobalVars.CurTime>=s.NextOrder){brain.MoveTo(s.Exit,run:true,tolerance:40);s.NextOrder=GlobalVars.CurTime+.25f;}
            if(!LeashAiGuard.NativeAim)brain.ApplyMovement(cmd,lookAt:s.Exit);
        }
        return true;
    }
    // Usercmd time, plain data only: while the re-entry block holds, a move goal inside that tower's range is moved to its
    // edge. The block ends after 3 s once the think step no longer sees the beam on us.
    private static Vector3 ApplyTowerReentryBlock(Actor a,Vector3 move)
    {
        if(!TowerAggroEscapeEnabled||!TowerBlocks.TryGetValue(a.Handle,out var b))return move;
        if(!TowerAggroEscape.BlockActive(GlobalVars.CurTime,b.EndedAt,b.BeamOnUs))
        {
            EvidenceJournalWorker.EnqueueDiagnostic("N5_TOWER_REENTRY_BLOCK",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,tower=b.Tower,seconds=GlobalVars.CurTime-b.EndedAt,clamps=b.Clamps,
                scope="re-entry block ended (>= 3 s and the beam off us); clamps = move goals moved to the range edge"});
            TowerBlocks.Remove(a.Handle);return move;
        }
        var clamped=TowerAggroEscape.ClampOutside(move,b.Position,b.Range);if(clamped!=move)b.Clamps++;
        return clamped;
    }
}
