// Exact archived policy bodies; namespace/import wrappers and a budget-entry recorder are explicit test adapters.
#nullable enable
global using DeadworksManaged.Api;
namespace LegacyStep3 {
using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Motor;
// Dedicated self line-of-fire query: never reuses a visibility trace whose endpoints/filter differ.
internal static class LeashFiringAuthority
{
    private readonly record struct Query(uint Observer,uint Target,int Tick,Vector3 Origin,Vector3 Endpoint,ulong Filter);
    private static readonly Dictionary<Query,VisibilityEvidence> Cache=new();private static int CacheTick=-1;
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
        if(CacheTick!=tick){Cache.Clear();CacheTick=tick;}
        ulong filter=(ulong)(InteractionLayer.Solid|InteractionLayer.Hitbox);var key=new Query(pawn.EntityHandle,target.EntityHandle,tick,eye,endpoint,filter);
        if(!Cache.TryGetValue(key,out var evidence))
        {
            if(!TeamKnowledge.SpendFiringTrace(pawn.EntityHandle))
            {proof=proof with {AdmissionDenial=FireDenial.Deferred};return new(Visibility.Unknown,now,"leash firing: dedicated trace deferred");}
            var trace=CGameTrace.Create();trace.Fraction=float.NaN;
            Trace.SimpleTrace(eye,endpoint,RayType_t.Line,RnQueryObjectSet.All,InteractionLayer.Solid|InteractionLayer.Hitbox,InteractionLayer.None,InteractionLayer.None,CollisionGroup.Always,ref trace,pawn);
            bool valid=float.IsFinite(trace.Fraction)&&trace.Fraction>=0&&trace.Fraction<=1;
            bool clear=valid&&!trace.StartInSolid&&(trace.Fraction>=.999f||trace.HitEntity?.EntityHandle==target.EntityHandle);
            evidence=new(!valid?Visibility.Unknown:clear?Visibility.Visible:Visibility.Hidden,now,"leash firing: fresh own-eye Solid|Hitbox line query",PolicyFields.Seen|PolicyField.SelfLineOfFire,
                Observer:pawn.EntityHandle,SelfLineOfFire:clear,Range:TeamKnowledge.ObserverRange,Fov:fov);
            Cache[key]=evidence;
        }
        var primary=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary);
        bool ready=primary is{IsValid:true}&&primary.Schema is Schema.CCitadel_Ability_PrimaryWeapon weapon&&weapon.m_iClip>0&&!weapon.m_bInReload;
        proof=proof with {ClearLOS=evidence.SelfLineOfFire,NativeReady=ready,
            AdmissionDenial=evidence.State==Visibility.Unknown?FireDenial.Invalid:evidence.SelfLineOfFire?FireDenial.None:FireDenial.Occluded};return evidence;
    }
}

}
namespace CurrentStep3 {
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

}
namespace LegacyStep4 {
using MetaBot.Decision;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Activities;
using System.Numerics;


public enum MoveOrderReason : ushort { None=0, Goal=114, Stall=115 }
// Mechanical retry bookkeeping only; the utility policy supplies every goal.
public struct NativeMovementOrder
{
    public bool Active {get;private set;}
    private uint life,brain;private Vector3 goal,progress;private float progressAt;
    public void Clear()=>Active=false;
    public MoveOrderReason Update(uint currentLife,uint currentBrain,Vector3 self,Vector3 destination,float now,float? retryOutsideArrivalRadius=null)
    {
        bool changed=!Active||life!=currentLife||brain!=currentBrain||Vector3.Distance(goal,destination)>=150||now<progressAt;
        if(!changed&&Vector3.Distance(progress,self)>=100){progress=self;progressAt=now;}
        // OUR follower uses XY arrival at its declared radius. Its CURRENT goal
        // can move <150u without a new order, so do not test the cached goal.
        // Omitted radius preserves the existing native-executor/facing contract.
        bool stalled=false;
        if(!changed&&now-progressAt>=3)
        {
            float radius=retryOutsideArrivalRadius??300;
            float remaining=retryOutsideArrivalRadius.HasValue
                ?Vector2.Distance(new(self.X,self.Y),new(destination.X,destination.Y)):Vector3.Distance(self,goal);
            stalled=float.IsFinite(radius)&&radius>=0&&remaining>radius;
        }
        if(changed||stalled)
        {Active=true;life=currentLife;brain=currentBrain;goal=destination;progress=self;progressAt=now;return stalled?MoveOrderReason.Stall:MoveOrderReason.Goal;}
        return MoveOrderReason.None;
    }
}
public static class LeashExecutionRules
{
    public static bool AiOff(bool? aiByte,bool? soloBotMatch)=>aiByte==false&&soloBotMatch==false;
    public static bool InRange(Vector3 eye,Vector3 point,float range)=>PositionEstimate.Finite(eye)&&PositionEstimate.Finite(point)&&
        float.IsFinite(range)&&range>=0&&Vector3.DistanceSquared(eye,point)<=range*range;
    // Reconstruct a point from ALREADY rate-limited motor angles. Never feed the raw target into ApplyMovement.
    public static Vector3 LookPoint(Vector3 eye,in MotorOutput motor)
    {
        float pitch=motor.Pitch*MathF.PI/180,yaw=motor.Yaw*MathF.PI/180;
        return eye+new Vector3(MathF.Cos(pitch)*MathF.Cos(yaw),MathF.Cos(pitch)*MathF.Sin(yaw),-MathF.Sin(pitch))*1000;
    }
}

}
namespace LegacyStep4 {
using MetaBot.Decision;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Activities;
using System.Numerics;
using MetaBot.Model;


// Inputs are scoped belief facts from the actor's PolicyFrame, never the raw inventory.
// Wave support/rail membership is intentionally not combat-target eligibility.
public static class LeashTargetProducer
{
    public static LeashTarget? Create(in BeliefEntity fact,int team,Vector3 eye,float observerRange,float primaryRange,int tick,
        Estimate tank=default,Estimate relativeTtk=default)
    {
        if(fact.Team==team||!fact.Position.HasValue||!fact.Alive.TryValue(out float alive)||alive<=0||
            !LeashExecutionRules.InRange(eye,fact.Position.Value,observerRange))return null;
        var cls=fact.Kind switch {EntityKind.Hero=>LeashTargetClass.Hero,EntityKind.Trooper=>LeashTargetClass.Minion,EntityKind.Structure=>LeashTargetClass.Tower,_=>LeashTargetClass.None};
        return cls==LeashTargetClass.None?null:new(fact.Handle,cls,fact.Position,fact.Health,tick,
            LeashExecutionRules.InRange(eye,fact.Position.Value,primaryRange),tank,true,RelativeTtk:relativeTtk);
    }
}

}
internal static partial class TeamKnowledge {
private static void BeginBudget(float now)
    {if(Budget.SliceTime!=now)Budget.BeginTick(now,BotOwnership.Snapshot().Where(BotOwnership.IsInitialized));}
private static bool SpendFiringTraceCore(uint actor)
    {if(LeashAiGuard.NativeAim)return false;BeginBudget(GlobalVars.CurTime);return Budget.Spend(actor,"leash-firing",GlobalVars.CurTime);}
}
namespace LegacyDiagnostic {
using MetaBot.Decision.Selection;
using MetaBot.Decision.Motor;
using LeashExecutionRules=LegacyStep4.LeashExecutionRules;
internal static class Subject {internal static bool Proposal(DiagnosticActor a,DeadworksManaged.Api.CCitadelPlayerPawn pawn,FiringLease proof) {
        bool proposed=false;
        if(a.Activity!=ActivityKind.RetreatHeal&&a.Focus!=0&&proof.AdmissionDenial!=FireDenial.OutsideObserverRange)foreach(var plannedTarget in a.Targets)
            if(plannedTarget.Handle==a.Focus&&plannedTarget.InPrimaryRange&&LeashExecutionRules.InRange(pawn.EyePosition,plannedTarget.Position.Value,TeamKnowledge.ObserverRange)){proposed=true;break;}
return proposed;
}}}
namespace CurrentDiagnostic {
using MetaBot.Decision.Selection;
using MetaBot.Decision.Motor;
internal static class Subject {internal static bool Proposal(DiagnosticActor a,DeadworksManaged.Api.CCitadelPlayerPawn pawn,FiringLease proof) {
        bool proposed=false;
        if(a.Activity!=ActivityKind.RetreatHeal&&a.Focus!=0&&proof.AdmissionDenial!=FireDenial.OutsideObserverRange)foreach(var plannedTarget in a.Targets)
            if(plannedTarget.Handle==a.Focus&&plannedTarget.InPrimaryRange&&PerceptionRange.InRange(pawn.EyePosition,plannedTarget.Position.Value,TeamKnowledge.ObserverRange)){proposed=true;break;}
return proposed;
}}}
