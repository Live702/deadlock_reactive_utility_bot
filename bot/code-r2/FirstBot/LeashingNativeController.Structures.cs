using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Scheduling;
using MetaBot.Decision.Trace;
internal static partial class LeashingNativeController
{
    private static void RefreshStructureHazards(Actor a,PolicyFrame frame,CCitadelPlayerPawn pawn)
    {
        a.StructureHazards.Clear();a.VisibleWalkerAt.Clear();float windupStrength=0;float now=GlobalVars.CurTime;
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="Structure"||e.Team==a.Team||e.Alive==false||!PositionEstimate.Finite(e.Position))continue;
            bool walker=e.StructureRole=="walker";if(!walker&&e.StructureRole!="guardian")continue;
            if(walker&&e.Fields.HasFlag(PolicyField.StructureWindup))a.VisibleWalkerAt[e.Handle]=frame.Time;
            bool windup=walker&&((e.Fields.HasFlag(PolicyField.StructureWindup)&&e.StructureWindup==true)||a.SeenStompUntil.GetValueOrDefault(e.Handle)>now);
            bool tanked=TowerWavePressure&&WaveSupports(a,e.Handle)||e.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&e.StructureTankedByFriendly==true;
            a.StructureHazards.Add(new(e.Handle,e.Position,walker,tanked,windup,e.StructureRange??1300));
            windupStrength=MathF.Max(windupStrength,StructureDanger.WindupStrength(pawn.Position,a.StructureHazards[^1],a.DangerProfile));
        }
        foreach(uint key in a.SeenStompUntil.Where(p=>p.Value<=now).Select(p=>p.Key).ToArray())a.SeenStompUntil.Remove(key);
        a.StructureIncomingBonus=StructureDanger.RetreatBonus(now,a.LastStructureDamage,0,a.DangerProfile);
        a.StructureWindupBonus=windupStrength*a.DangerProfile.WindupRetreatWeight;
        a.StructureRetreatBonus=a.StructureIncomingBonus+a.StructureWindupBonus;
        a.StructureRouteCost=ScoreStructureRoute(a,pawn.Position);
    }
    private static StructureDangerTerms ScoreStructurePoint(Actor a,Vector3 start,Vector3 end)
    {
        StructureDangerTerms terms=default;
        foreach(var hazard in a.StructureHazards)terms+=StructureDanger.Score(start,end,hazard,a.DangerProfile);
        return terms with {NativeRoute=a.Follower is{IsFinished:false}&&Vector3.Distance(end,a.PathGoal)<=a.DangerProfile.RouteMatchDistance?a.StructureRouteCost:0};
    }
    private static float ScoreStructureRoute(Actor a,Vector3 start)
    {
        float route=0;
        if(a.Follower is not{IsFinished:false} follower)return route;
        var from=start;
        for(int i=follower.Index;i<follower.Path.Waypoints.Count;i++)
        {
            var to=follower.Path.Waypoints[i].Position;float segment=0;
            foreach(var hazard in a.StructureHazards)
            {var t=StructureDanger.Score(from,to,hazard,a.DangerProfile);segment+=t.GuardianPath+t.StompPath+t.MeleePath+t.RangedPath;}
            route=MathF.Max(route,segment);from=to;
        }
        return route; // Managed path already available to our movement executor; no additional native path request.
    }
    private static void AddStructureEscapeProposals(Actor a,Vector3 self)
    {
        if(a.StructureHazards.Count==0)return;
        StructureHazard nearest=default;float max=-1;
        foreach(var hazard in a.StructureHazards)
        {float risk=StructureDanger.Score(self,self,hazard,a.DangerProfile).Total;if(risk>max){max=risk;nearest=hazard;}}
        var away=new Vector2(self.X-nearest.Position.X,self.Y-nearest.Position.Y);
        if(away.LengthSquared()<.001f)away=a.Home.HasValue?new(a.Home.Value.X-self.X,a.Home.Value.Y-self.Y):new(0,a.Team==2?-1:1);
        if(away.LengthSquared()<.001f)away=Vector2.UnitY;away=Vector2.Normalize(away);
        // Two additional soft proposals replace side proposals; ordinary native snap/path validity still applies.
        a.Proposals[6]=self+new Vector3(away.X,away.Y,0)*a.DangerProfile.EscapeStep;
        var side=new Vector2(-away.Y,away.X);
        a.Proposals[7]=self+new Vector3(away.X+side.X*.5f,away.Y+side.Y*.5f,0)*a.DangerProfile.EscapeStep;
    }
    private static Estimate ScoreStructureResponse(Actor a,int activity,Estimate score)
    {
        float ordinaryIncoming=a.StructureIncomingBonus;
        if(TradeDiveAccounting){var trade=a.Trade.Read(a.Life,GlobalVars.CurTime);var selectedPoint=activity==2?a.Scene.RetreatPoint:activity==1?a.Scene.TowerPoint:a.Scene.LanePoint;if(trade.Value>=0&&trade.Dealt>0||selectedPoint.Point.HasValue&&ApprovedDive(a,selectedPoint.Point.Value))ordinaryIncoming=0;}
        float contribution=(activity==2?1:-1)*(ordinaryIncoming+a.StructureWindupBonus);
        float sign=activity==2?1:-1;
        a.ActivityTerms[activity*ActivityTraceTermCount+7]=sign*ordinaryIncoming;
        a.ActivityTerms[activity*ActivityTraceTermCount+8]=sign*a.StructureWindupBonus;
        a.ActivityApproximate[activity]|=3u<<7;
        Span<float> values=stackalloc float[4]{activity,sign*ordinaryIncoming,sign*a.StructureWindupBonus,a.LastStructureDamage};
        // A missing damage timestamp is not serialized as infinity.
        values[3]=float.IsFinite(a.LastStructureDamage)?a.LastStructureDamage:-1;Emit(a,TraceRowType.Terms,values,1410);
        return score.TryValue(out float value)?Estimate.From(value+contribution,SourceId.Utility,score.Spread,score.Age,estimated:true):score;
    }
    private static void EmitStructurePoint(Actor a,int candidate,Vector3 point)
    {
        var t=a.DangerTerms[candidate];var p=a.DangerProfile;
        Span<float> values=stackalloc float[27]{candidate,t.Guardian,t.GuardianMargin,t.Stomp,t.HullMargin,t.PositionMargin,t.EscapeLatency,t.Windup,t.Melee,t.Laser,t.Barrage,t.GuardianPath,t.StompPath,t.MeleePath,t.RangedPath,t.Total,p.HullMargin,p.PositionMargin,p.EscapeSpeed*p.EscapeLatency,p.GuardianMargin,point.X,point.Y,point.Z,t.NativeRoute,t.GuardianHullMargin,t.GuardianPositionMargin,t.GuardianEscapeLatency};
        Emit(a,TraceRowType.Terms,values,1400);
    }
    private static void EmitStructureProfile(Actor a)
    {
        var p=a.DangerProfile;
        Span<float> values=stackalloc float[19]{p.HullMargin,p.PositionMargin,p.EscapeSpeed,p.EscapeLatency,p.GuardianMargin,p.Falloff,p.GuardianWeight,p.GuardianTankedScale,p.StompWeight,p.MeleeWeight,p.LaserWeight,p.BarrageWeight,p.PathWeight,p.WindupMultiplier,p.IncomingRetreatWeight,p.WindupRetreatWeight,p.IncomingMemorySeconds,p.EscapeStep,p.RouteMatchDistance};
        Emit(a,TraceRowType.Parameter,values,1402);
    }
    private static void RecordStructureDamage(Actor a,CBaseEntity? attacker)
    {
        if(attacker?.Schema is not(Schema.CNPC_TrooperBoss or Schema.CNPC_Boss_Tier2))return;
        a.LastStructureDamage=GlobalVars.CurTime;a.NextPlan=GlobalVars.CurTime;
        Scheduler.MarkDirty(a.Handle,DirtyReason.Damage,GlobalVars.TickCount);
        Span<float> value=stackalloc float[1]{a.LastStructureDamage};var h=Header(a,TraceRowType.Terms,1411) with {Target=attacker.EntityHandle,Valid=1};Trace?.Append(in h,value);
    }
    private static void ObserveStructureSignal(ModifierEvent e)
    {
        if(!Enabled||e.Event!=EModifierEvent.AbilityCastStarted||e.Ability is not{} cast||cast.Caster is not{} caster)return;
        uint handle=caster.EntityHandle;float now=GlobalVars.CurTime;
        Span<float> value=stackalloc float[2]{now,now+StructureDanger.NominalWindup};
        foreach(var a in Actors.Values)
        {
            // Typed event data is projected only for this actor's current visible structure capability.
            if(!a.VisibleWalkerAt.TryGetValue(handle,out var at)||now<at||now-at>TeamKnowledge.MaximumNativeAge)continue;
            if(cast.Ability?.AbilityName!="citadel_ability_tier2boss_stomp")continue;
            a.SeenStompUntil[handle]=now+StructureDanger.NominalWindup;a.NextPlan=now;
            Scheduler.MarkDirty(a.Handle,DirtyReason.Admission,GlobalVars.TickCount);
            var h=Header(a,TraceRowType.Terms,1412) with {Target=handle,Valid=3};Trace?.Append(in h,value);
        }
    }
}
