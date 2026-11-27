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
            var trace=CGameTrace.Create();trace.Fraction=float.NaN;
            DeadworksManaged.Api.Trace.SimpleTrace(eye,endpoint,RayType_t.Line,RnQueryObjectSet.All,
                InteractionLayer.Solid|InteractionLayer.Hitbox,InteractionLayer.None,InteractionLayer.None,
                CollisionGroup.Always,ref trace,observer);
            return new(trace.Fraction,trace.StartInSolid,trace.HitEntity?.EntityHandle==handles[query.Target]);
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
        // Feet may be below the traversable surface. Use the physical body's vertical
        // centre when native bounds exist; yaw rotation does not change this height.
        // This is producer geometry, never a look input until the target is admitted.
        if(target.Collision is{IsValid:true} collision)
        {
            var min=collision.Mins;var max=collision.Maxs;
            if(!PositionEstimate.Finite(min)||!PositionEstimate.Finite(max)||max.Z<min.Z)
                return new(Visibility.Unknown,now,"leash firing: invalid target collision bounds");
            endpoint.Z+=(min.Z+max.Z)*.5f;
        }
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
