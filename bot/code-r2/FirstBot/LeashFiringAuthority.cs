using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Motor;
// Dedicated self line-of-fire query: never reuses a visibility trace whose endpoints/filter differ.
internal static class LeashFiringAuthority
{
    private static readonly RayBinding Binding=new();
    // N5_FIRE_OCCLUDED (n2 05:04, receipt only): the last fire ray's hit entity, read back on an Occluded denial in the
    // same tick by the same observer. No behaviour reads it.
    internal readonly record struct RayHit(uint Observer,uint Target,int Tick,uint Hit,float Fraction,bool StartInSolid,bool HitTarget,Vector3 Endpoint,bool ThroughEnemy=false);
    internal static readonly bool FireThroughEnemyEnabled=Environment.GetEnvironmentVariable("N5_FIRE_THROUGH_ENEMY")=="1";
    // The current tick's ray for this observer and target passed only because an enemy unit stood in front.
    internal static uint ThroughEnemyBlocker(uint observer,uint target)
    {var r=LastRay;return r.ThroughEnemy&&r.Observer==observer&&r.Target==target&&r.Tick==GlobalVars.TickCount?r.Hit:0;}
    internal static RayHit LastRay;
    internal static object? DescribeOccluded(CCitadelPlayerPawn pawn,uint target)
    {
        var r=LastRay;if(r.Observer!=pawn.EntityHandle||r.Target!=target||r.Tick!=GlobalVars.TickCount)return null;
        var hit=r.Hit==0?null:CBaseEntity.FromHandle(r.Hit);var aimed=CBaseEntity.FromHandle(target);
        string designer=hit?.DesignerName??"";
        string kind=hit==null?(r.StartInSolid?"StartInSolid":"NoEntity"):
            designer is "worldent" or "world"?"World":
            designer.StartsWith("trigger",StringComparison.Ordinal)?"Trigger":
            hit.TeamNum==pawn.TeamNum?(hit is CCitadelPlayerPawn?"AllyHero":hit is CNPC_Trooper?"AllyTrooper":"AllyOther"):
            hit.TeamNum is 2 or 3?(hit is CCitadelPlayerPawn?"EnemyHeroOther":hit is CNPC_Trooper?"EnemyTrooper":NativeTargetFacts.Observe(hit,pawn.TeamNum).Kind=="Structure"?"EnemyStructure":"EnemyOther"):
            "NeutralOrProp";
        float travel=Vector3.Distance(pawn.EyePosition,r.Endpoint);
        return new{kind,hitHandle=r.Hit,designer,hitClass=hit?.GetType().Name,fraction=r.Fraction,startInSolid=r.StartInSolid,
            hitDistance=float.IsFinite(r.Fraction)?r.Fraction*travel:(float?)null,targetDistance=travel,
            targetClass=aimed?.GetType().Name};
    }
    private static readonly Bot.Contracts.ISynchronousFireRay Rays=new Bot.Perception.SynchronousFireRay(Binding,Binding);
    // Allocated identities are opaque. Native handle serial remains the binding key only.
    private sealed class RayBinding : Bot.Contracts.ISynchronousFireRayBudget, Bot.Contracts.IFireRayBinding
    {
        private readonly Dictionary<uint,Bot.Contracts.RaySubjectKey> identities=new();
        private readonly Dictionary<Bot.Contracts.RaySubjectKey,uint> handles=new();
        private int? identityTick;
        private ulong nextIdentity;
        // These keys only serve the current-tick ray cache. Retain no match-long handle history.
        // Monotonic opaque IDs also prevent a prior tick's key from aliasing a new handle.
        internal Bot.Contracts.RaySubjectKey Identify(uint handle)
        {
            int tick=GlobalVars.TickCount;
            if(identityTick!=tick){identities.Clear();handles.Clear();identityTick=tick;}
            if(identities.TryGetValue(handle,out var value))return value;
            value=new(++nextIdentity);
            identities.Add(handle,value);handles.Add(value,handle);return value;
        }
        public bool TrySpend(Bot.Contracts.RaySubjectKey observer,Bot.Contracts.EngineTick tick) =>
            tick.Value==GlobalVars.TickCount&&TeamKnowledge.SpendFiringTrace(handles[observer]);
        internal CCitadelPlayerPawn? CurrentObserver;
        public Bot.Contracts.FireRaySample Trace(in Bot.Contracts.FireRayQuery query)
        {
            var observer=CurrentObserver??throw new InvalidOperationException("Synchronous own-observer scope required");
            var eye=new Vector3(query.Origin.X,query.Origin.Y,query.Origin.Z);
            var endpoint=new Vector3(query.Endpoint.X,query.Endpoint.Y,query.Endpoint.Z);
            if(observer.TeamNum is not(2 or 3))return new(float.NaN,false,false);
            var trace=NativePlanningSight.SightLine(observer,eye,endpoint); // one source with planning sight
            bool hitTarget=trace.HitEntity?.EntityHandle==handles[query.Target];
            // N5_FIRE_THROUGH_ENEMY (run 110, default OFF): an enemy hero or trooper standing in front of the target
            // is not a wall. The shot lands on an enemy, so a player would take it. Structures, the world, nothing, allies
            // and triggers stay blockers (allies and triggers are already excluded by the one sight mask).
            bool throughEnemy=!hitTarget&&FireThroughEnemyEnabled&&!trace.StartInSolid&&trace.HitEntity is{IsValid:true} blocker&&
                blocker.TeamNum!=observer.TeamNum&&blocker.IsAlive&&(blocker is CCitadelPlayerPawn||blocker is CNPC_Trooper); // not the mid boss
            LastRay=new(observer.EntityHandle,handles[query.Target],GlobalVars.TickCount,trace.HitEntity?.EntityHandle??0,trace.Fraction,trace.StartInSolid,hitTarget,endpoint,throughEnemy);
            return new(trace.Fraction,trace.StartInSolid,hitTarget||throughEnemy);
        }
    }
    private static Bot.Contracts.FireRayResult CheckRay(CCitadelPlayerPawn pawn,in Bot.Contracts.FireRayQuery query,
        Bot.Contracts.EngineTick tick,float now,float fov)
    {
        Binding.CurrentObserver=pawn;
        try{return Rays.Check(query,tick,now,fov);}
        finally{Binding.CurrentObserver=null;}
    }
    internal static VisibilityEvidence Observe(CCitadelPlayerPawn pawn,CBaseEntity target,out FiringLease proof)
    {
        int tick=GlobalVars.TickCount;float now=GlobalVars.CurTime;Vector3 eye=pawn.EyePosition,endpoint=target.Position;
        proof=new(pawn.EntityHandle,target.EntityHandle,tick,eye,endpoint,false,false,false,FireDenial.Invalid);
        if(!DeveloperPerception.Enabled||DeveloperPerception.FieldOfView is not{} fov||!pawn.IsAlive||!target.IsValid||!target.IsAlive)
            return new(Visibility.Unknown,now,"leash firing: unavailable producer/observer/target");
        // ONE target point with planning sight (n7 05:11 replay of run 108: 97% of Occluded denials had no unit on the
        // line, 82% at troopers ~790 u away on flat ground, i.e. the ray clipped the ground near the target's feet).
        // NativePlanningSight.TryBodyPoint is the rotated, scaled bounds centre. No body point = Unknown, never the feet.
        // This is producer geometry, never a look input until the target is admitted.
        if(!NativePlanningSight.TryBodyPoint(target,out endpoint))
            return new(Visibility.Unknown,now,"leash firing: no target body point (bounds/scene node unavailable)");
        proof=proof with {Endpoint=endpoint};
        if(!PositionEstimate.Finite(eye)||!PositionEstimate.Finite(endpoint)||!PositionEstimate.Finite(pawn.EyeAngles))
            return new(Visibility.Unknown,now,"leash firing: invalid query geometry");
        if(Vector3.DistanceSquared(eye,endpoint)>TeamKnowledge.ObserverRange*TeamKnowledge.ObserverRange)
        {proof=proof with {AdmissionDenial=FireDenial.OutsideObserverRange};return new(Visibility.Hidden,now,"leash firing: outside own observer range");}
        if(!VisibilityRules.InFieldOfView(eye,endpoint,pawn.EyeAngles,fov))
        {proof=proof with {AdmissionDenial=FireDenial.OutsideFov};return new(Visibility.Hidden,now,"leash firing: outside own FOV");}
        var query=new Bot.Contracts.FireRayQuery(Binding.Identify(pawn.EntityHandle),Binding.Identify(target.EntityHandle),
            new(tick),new(eye.X,eye.Y,eye.Z),new(endpoint.X,endpoint.Y,endpoint.Z));
        var result=CheckRay(pawn,query,new(tick),now,fov);
        if(result.BudgetDenied)
        {proof=proof with {AdmissionDenial=FireDenial.Deferred};return new(Visibility.Unknown,now,"leash firing: dedicated trace deferred");}
        var evidence=new VisibilityEvidence(result.State==Bot.Contracts.KnowledgeState.Unknown?Visibility.Unknown:
            result.Clear?Visibility.Visible:Visibility.Hidden,result.ObservedAt,"leash firing: fresh own-eye Solid|Hitbox line query",PolicyFields.Seen|PolicyField.SelfLineOfFire,
            Observer:pawn.EntityHandle,SelfLineOfFire:result.Clear,Range:TeamKnowledge.ObserverRange,Fov:result.Fov);
        var primary=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary);
        bool ready=primary is{IsValid:true}&&primary.Schema is Schema.CCitadel_Ability_PrimaryWeapon weapon&&weapon.m_iClip>0&&!weapon.m_bInReload;
        proof=proof with {ClearLOS=evidence.SelfLineOfFire,NativeReady=ready,
            AdmissionDenial=evidence.State==Visibility.Unknown?FireDenial.Invalid:evidence.SelfLineOfFire?FireDenial.None:FireDenial.Occluded};return evidence;
    }
}
