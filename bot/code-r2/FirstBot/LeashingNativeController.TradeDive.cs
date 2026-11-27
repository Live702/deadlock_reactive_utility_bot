using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Engagements;
using MetaBot.Decision.Positioning;
internal static partial class LeashingNativeController
{
    private static readonly bool TradeDiveAccounting=Environment.GetEnvironmentVariable("N5_TRADE_DIVE_ACCOUNTING")=="1";
    private static float SegmentDistance(Vector3 from,Vector3 point,Vector3 hazard)
    {var a=new Vector2(from.X-hazard.X,from.Y-hazard.Y);var d=new Vector2(point.X-from.X,point.Y-from.Y);float t=d.LengthSquared()>0?Math.Clamp(-Vector2.Dot(a,d)/d.LengthSquared(),0,1):0;return (a+d*t).Length();}
    private static bool IsDivePoint(Actor a,Vector3 from,Vector3 point)
        =>a.StructureHazards.Any(h=>!h.Walker&&!WaveSupports(a,h.Handle)&&!(Vector3.Distance(from,h.Position)<h.GuardianRange+100&&Vector3.Distance(point,h.Position)>Vector3.Distance(from,h.Position)+1)&&SegmentDistance(from,point,h.Position)<h.GuardianRange+100);
    private static bool ApprovedDive(Actor a,Vector3 point,uint target=0,int? currentHp=null)
    {
        if(!TradeDiveAccounting||a.HotView.Active||GlobalVars.CurTime<a.DiveAt||GlobalVars.CurTime-a.DiveAt>.25f||!a.Dives.TryGetValue(point,out var p)||!p.Allowed||target!=0&&p.Input.Target!=target)return false;
        return currentHp is not{} hp||p.HpAtExit-(p.Input.OwnHp-hp)>=p.Input.MaxHp*DiveModel.RequiredExitFraction;
    }
    private static bool ActiveDiveTarget(Actor a,uint target,int hp)
    {
        var point=a.Activity==MetaBot.Decision.Selection.ActivityKind.PressureStructure?a.Scene.TowerPoint:a.Scene.LanePoint;
        return a.Activity!=MetaBot.Decision.Selection.ActivityKind.RetreatHeal&&point.Point.HasValue&&ApprovedDive(a,point.Point.Value,target,hp);
    }
    private static float GuardianCost(StructureDangerTerms t)=>t.Guardian+t.GuardianMargin+t.GuardianPath+t.GuardianHullMargin+t.GuardianPositionMargin+t.GuardianEscapeLatency;
    private static void PrepareTradeDives(Actor a,CCitadelPlayerPawn pawn)
    {
        a.Dives.Clear();a.DiveAt=GlobalVars.CurTime;
        // Own-attributed lethal -> next-frame full-handle dead witness; no bonus from a forecast or lethal alone.
        foreach(var pending in a.TradeLethals.ToArray())
        {
            if(pending.Value.Life!=a.Life){a.TradeLethals.Remove(pending.Key);continue;}
            if(GlobalVars.TickCount<=pending.Value.Tick)continue;
            var victim=CBaseEntity.FromHandle(pending.Key);
            bool publicDeath=pending.Value.Tower&&PolicyPerception.ObjectiveDeaths.Any(d=>d.Handle==pending.Key);
            if((victim is{IsValid:true,IsAlive:false}||publicDeath)&&a.Trade.Secure(a.Life,GlobalVars.CurTime,pending.Key,pending.Value.Tower))
                EvidenceJournalWorker.EnqueueDiagnostic("N5_TRADE_KILL_CONFIRMED",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,target=pending.Key,lethalTick=pending.Value.Tick,tower=pending.Value.Tower,source=publicDeath?"own lethal plus public objective death":"own lethal plus next-frame full-handle dead witness"});
            if(victim is not{IsValid:true}||!victim.IsAlive||GlobalVars.CurTime-pending.Value.At>1)a.TradeLethals.Remove(pending.Key);
        }
        var trade=a.Trade.Read(a.Life,GlobalVars.CurTime);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_TRADE_ENGAGEMENT",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,trade,quietSeconds=EngagementTrade.QuietSeconds,currentDpsFraction=a.HotView.DamageFractionPerSecond,scope="own applied outcomes; same engagement survives target switches; secured means own lethal plus serial-checked dead witness"});
        var combatants=System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants);
        var defenders=a.Combatants.Where(c=>!a.StructureHazards.Any(h=>!h.Walker&&h.Handle==c.Handle)).ToArray();
        Vector3? exit=null;float best=float.PositiveInfinity;
        foreach(var c in a.Positions)
        {
            if(!c.NativeSnapConfirmed||!c.Point.HasValue||a.StructureHazards.Any(h=>StructureDanger.Score(c.Point.Value,c.Point.Value,h,a.DangerProfile).Total>1))continue;
            var f=Fields.At(c.Point.Value,a.Team,combatants,1,500);
            if(f.UnknownThreats>0||!f.ExpectedDamage.TryValue(out var damage)||damage+f.ExpectedDamage.Spread>0)continue;
            float distance=Vector3.Distance(a.Scene.Self.Value,c.Point.Value);if(distance<best){exit=c.Point.Value;best=distance;}
        }
        bool ready=a.OwnWeaponReady;
        a.Scene.Health.TryValue(out float ownHp);a.Scene.MaximumHealth.TryValue(out float ownMax);
        var targets=a.Targets.Where(t=>t.Class is LeashTargetClass.Hero or LeashTargetClass.Tower&&t.Alive)
            .Where(t=>a.Admitted.TryGetValue(t.Handle,out var e)&&PolicyFields.VisibleHealthIfAdmitted(e)>0&&CurrentShotAdmission.Own(e,a.Handle,GlobalVars.CurTime))
            .OrderBy(t=>t.Health.TryValue(out var hp)?hp:float.MaxValue).Take(2).ToArray();
        var logs=new List<object>();
        foreach(var candidate in a.Positions)
        {
            if(!candidate.NativeSnapConfirmed||!candidate.Point.HasValue||!IsDivePoint(a,a.Scene.Self.Value,candidate.Point.Value))continue;
            var point=candidate.Point.Value;DiveProjection chosen=default;bool has=false;
            foreach(var target in targets.DefaultIfEmpty())
            {
                var at=Fields.At(point,a.Team,defenders,1,500);var here=Fields.At(a.Scene.Self.Value,a.Team,defenders,1,500);
                bool known=ready&&a.WeaponBound&&target.Handle!=0&&exit.HasValue&&at.UnknownThreats==0&&here.UnknownThreats==0&&at.ExpectedDamage.HasValue&&here.ExpectedDamage.HasValue;
                float dps=0;at.ExpectedDamage.TryValue(out float ahead);here.ExpectedDamage.TryValue(out float current);dps=MathF.Max(ahead+at.ExpectedDamage.Spread,current+here.ExpectedDamage.Spread);
                // Full untanked Guardian DPS added even if the earlier wave/aggro model downweighted it.
                                if(exit is{} sampleExit)foreach(var sample in new[]{Vector3.Lerp(a.Scene.Self.Value,point,.5f),Vector3.Lerp(point,sampleExit,.5f),sampleExit})
                {var f=Fields.At(sample,a.Team,defenders,1,500);known&=f.UnknownThreats==0&&f.ExpectedDamage.HasValue;if(f.ExpectedDamage.TryValue(out var v))dps=MathF.Max(dps,v+f.ExpectedDamage.Spread);}
                dps+=116*a.StructureHazards.Count(h=>!h.Walker&&(SegmentDistance(a.Scene.Self.Value,point,h.Position)<h.GuardianRange+100||exit is{} ex&&SegmentDistance(point,ex,h.Position)<h.GuardianRange+100));
                dps=MathF.Max(dps,a.HotView.DamageFractionPerSecond*ownMax);
                float hp=a.Admitted.TryGetValue(target.Handle,out var fact)?PolicyFields.VisibleHealthIfAdmitted(fact)??0:0;
                Vector3? targetSafety=target.Class==LeashTargetClass.Tower?target.Position.Value:a.StructureHazards.Where(h=>!h.Walker).OrderBy(h=>Vector2.Distance(new(target.Position.Value.X,target.Position.Value.Y),new(h.Position.X,h.Position.Y))).Select(h=>(Vector3?)h.Position).FirstOrDefault();
                float? targetEscape=target.Class==LeashTargetClass.Tower?a.NetProfile.HorizonSeconds:targetSafety is{} safety?Vector2.Distance(new(target.Position.Value.X,target.Position.Value.Y),new(safety.X,safety.Y))/DiveModel.TargetSpeedPrior:null;
                known&=targetEscape.HasValue&&target.Position.HasValue&&Vector3.Distance(point,target.Position.Value)<=a.Range;
                float window=MathF.Min(a.NetProfile.HorizonSeconds,targetEscape??0);
                var input=new DiveInput(target.Handle,known,hp*1.25f,ownHp,ownMax,a.Dps*.5f,dps,
                    Vector3.Distance(a.Scene.Self.Value,point)/a.NetProfile.MoveSpeed,exit is{} safe?Vector3.Distance(point,safe)/a.NetProfile.MoveSpeed:0,
                    window,exit.HasValue,a.HotView.Active,target.Class==LeashTargetClass.Tower);
                var projection=DiveModel.Evaluate(input);
                logs.Add(new{candidate=candidate.Id,point=new{x=point.X,y=point.Y,z=point.Z},safeExit=exit is{} e?new{x=e.X,y=e.Y,z=e.Z}:null,projection,targetSpeedPrior=DiveModel.TargetSpeedPrior,targetEscapeSeconds=targetEscape,targetSafety=targetSafety is{} ts?new{x=ts.X,y=ts.Y,z=ts.Z}:null,aimLatencySeconds=DiveModel.AimLatencySeconds,exitMarginFraction=DiveModel.ExitMargin,
                    priors="HPx1.25; effective DPSx0.5; full116DPS per Guardian plus field upper estimate; straight distance/320 exit; opportunity=min(horizon3s,target-to-nearest-public-Guardian XY distance/600); immobile towers use horizon; not observed lifetime; no future LOS/route guarantee"});
                if(!has||projection.Allowed&&(!chosen.Allowed||projection.TradeValue>chosen.TradeValue)){chosen=projection;has=true;}
            }
            if(has)a.Dives[point]=chosen;
        }
        if(logs.Count>0)EvidenceJournalWorker.EnqueueDiagnostic("N5_DIVE_DECISIONS",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,episode=trade.Episode,decisions=logs,scope="every considered candidate/target pair; estimates only; no kill credit or fire/admission grant"});
    }
    private static Estimate ScoreTrade(Actor a,int activity,Estimate original,PositionChoice choice)
    {
        if(!TradeDiveAccounting)return original;
        var trade=a.Trade.Read(a.Life,GlobalVars.CurTime);
        int incumbent=a.Activity==MetaBot.Decision.Selection.ActivityKind.PressureStructure?1:a.Activity==MetaBot.Decision.Selection.ActivityKind.RetreatHeal?2:0;
        if(!a.Targets.Any(t=>t.Alive&&t.AdmittedTick==GlobalVars.TickCount&&t.InPrimaryRange&&(incumbent!=1||t.Class==LeashTargetClass.Tower)))incumbent=-1;
        float term=EngagementTrade.ActivityTerm(trade,activity,incumbent,a.NetProfile.DamageScoreWeight);
        a.TradeActivityTerms[activity]=term;
        return original.TryValue(out var score)?Estimate.From(score+term,SourceId.Utility,original.Spread,original.Age,estimated:true):original;
    }
}
