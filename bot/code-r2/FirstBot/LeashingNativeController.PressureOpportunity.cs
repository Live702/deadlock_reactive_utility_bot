using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Trace;
internal static partial class LeashingNativeController
{
    private static LeashTargetChoice PressureObjective(Actor a,CCitadelPlayerPawn pawn,PositionChoice point,LeashTargetChoice original)
    {
        a.PressureValue=default;
        if(!TowerWavePressure||!point.HasChoice||point.HoldOnly||!point.Point.HasValue)return original;
        foreach(var target in a.Targets)
        {
            if(target.Class!=LeashTargetClass.Tower||!target.Alive||target.AdmittedTick!=GlobalVars.TickCount||!target.Position.HasValue||!WaveSupports(a,target.Handle))continue;
            var field=Fields.At(point.Point.Value,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
            bool known=field.ExpectedDamage.TryValue(out float incoming);
            incoming=MathF.Max(0,incoming)+(field.UnknownThreats>0?field.UnknownThreats:known?0:1)*a.NetProfile.UnknownIncomingPerThreat;
            float? hp=target.Health.TryValue(out float health)?health:(float?)null;
            var value=PressureStructureOpportunity.Evaluate(true,true,Vector3.Distance(point.Point.Value,target.Position.Value)<=a.Range,a.WeaponBound,a.Dps,a.NetProfile.HorizonSeconds,
                Vector3.Distance(pawn.Position,point.Point.Value)/a.NetProfile.MoveSpeed,incoming,hp,a.NetProfile.DamageScoreWeight);
            if(!value.Eligible||a.PressureValue.Eligible&&value.Score<=a.PressureValue.Score)continue;
            a.PressureValue=value;
            original=new(true,target,value.Score,true);
        }
        return original;
    }
    // One compact existing-format binary row per eligible near-tower actor/tick.
    // Selected activity is carried between 5Hz plans, NOT a claim of 64Hz planning.
    private static void RecordTowerActivityTick(Actor a)
    {
        if(!(TowerWavePressure||TradeDiveAccounting)||a.NearTowerTick==GlobalVars.TickCount||!a.Scene.Self.HasValue)return;
        float distance=float.PositiveInfinity;uint guardian=0;float range=0;
        foreach(var h in a.StructureHazards)if(!h.Walker){float d=Vector3.Distance(a.Scene.Self.Value,h.Position);if(d<distance){distance=d;guardian=h.Handle;range=h.GuardianRange;}}
        if(distance>MathF.Max(3000,range+100))return;
        a.NearTowerTick=GlobalVars.TickCount;a.NearTowerRows++;
        if(a.Activity==MetaBot.Decision.Selection.ActivityKind.PressureStructure)a.NearTowerPressureTicks++;
        float Score(int i)=>a.Options[i].Score.TryValue(out var value)?value:float.NaN;
        Emit(a,TraceRowType.Parameter,stackalloc float[16]{(float)a.Activity,Score(0),Score(1),Score(2),a.Options[1].Score.HasValue?1:0,(float)a.Options[1].Reason,
            a.PressureValue.Score,a.PressureValue.Dealt,a.PressureValue.Taken,a.PressureValue.Objective,WaveSupports(a,guardian)?1:0,
            distance,(GlobalVars.TickCount-a.LastFullPlanTick)/64f,(GlobalVars.TickCount-a.Scene.Tick)/64f,(float)a.Executor,range},1490);
    }
}
