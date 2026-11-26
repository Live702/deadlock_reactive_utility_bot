using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Motor;
// Own-eye body visibility and actual outgoing-view alignment are separate current-frame proofs.
internal static class LeashFiringAuthority
{
    private readonly record struct Query(uint Observer,uint Target,int Tick,Vector3 Origin,Vector3 Endpoint,InteractionLayer Exclude,bool ViewRay);
    private readonly record struct Sample(float Fraction,bool StartSolid,SightHit Hit,uint HitHandle);
    private static readonly Dictionary<Query,Sample> Cache=new();private static int CacheTick=-1;
    private static readonly string? DiagnosticPath=Environment.GetEnvironmentVariable("N5_LEASH_TRACE_FILE") is{} path?path+".firing-sight.jsonl":null;
    internal static VisibilityEvidence Observe(CCitadelPlayerPawn pawn,CBaseEntity target,out FiringLease proof)
    {
        int tick=GlobalVars.TickCount;float now=GlobalVars.CurTime;Vector3 eye=pawn.EyePosition;
        proof=new(pawn.EntityHandle,target.EntityHandle,tick,eye,default,false,false,false,FireDenial.Invalid);
        if(!DeveloperPerception.Enabled||DeveloperPerception.FieldOfView is not{} fov||!pawn.IsAlive||!target.IsValid||!target.IsAlive||target.TeamNum==pawn.TeamNum||pawn.TeamNum is not(2 or 3))
            return new(Visibility.Unknown,now,"leash firing: unavailable producer/observer/target");
        if(!NativeAimGeometry.TryBodyPoint(target,out var endpoint)||!PositionEstimate.Finite(eye)||!PositionEstimate.Finite(pawn.EyeAngles))
            return new(Visibility.Unknown,now,"leash firing: unavailable or invalid body geometry");
        proof=proof with {Endpoint=endpoint};
        if(Vector3.DistanceSquared(eye,endpoint)>TeamKnowledge.ObserverRange*TeamKnowledge.ObserverRange)
        {proof=proof with {AdmissionDenial=FireDenial.OutsideObserverRange};return new(Visibility.Hidden,now,"leash firing: outside own observer range");}
        if(!VisibilityRules.InFieldOfView(eye,endpoint,pawn.EyeAngles,fov))
        {proof=proof with {AdmissionDenial=FireDenial.OutsideFov};return new(Visibility.Hidden,now,"leash firing: outside own FOV");}
        if(!TryTrace(pawn,target,eye,endpoint,false,out var sample))
        {proof=proof with {AdmissionDenial=FireDenial.Deferred};return new(Visibility.Unknown,now,"leash firing: dedicated trace deferred");}
        var state=SightRules.Line(sample.Fraction,sample.StartSolid,sample.Hit);bool clear=state==Visibility.Visible;
        var evidence=new VisibilityEvidence(state,now,"leash firing: fresh own-eye body line, friendly-team excluded, bullet interaction",PolicyFields.Seen|PolicyField.SelfLineOfFire,
            Observer:pawn.EntityHandle,SelfLineOfFire:clear,Range:TeamKnowledge.ObserverRange,Fov:fov);
        var primary=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary);
        bool ready=primary is{IsValid:true}&&primary.Schema is Schema.CCitadel_Ability_PrimaryWeapon weapon&&weapon.m_iClip>0&&!weapon.m_bInReload;
        proof=proof with {ClearLOS=clear,NativeReady=ready,AdmissionDenial=state==Visibility.Unknown?FireDenial.Invalid:clear?FireDenial.None:FireDenial.Occluded};return evidence;
    }
    internal static FireDenial ValidateView(CCitadelPlayerPawn pawn,CBaseEntity target,in FiringLease proof,Vector3 outgoingAngles,float primaryRange)
    {
        // Call after the outgoing view is composed. No later code may change that view before Attack is written.
        if(!DeveloperPerception.Enabled||pawn.TeamNum is not(2 or 3)||!target.IsValid||!target.IsAlive||target.TeamNum==pawn.TeamNum||!proof.Allows(pawn.EntityHandle,target.EntityHandle,GlobalVars.TickCount,pawn.EyePosition,proof.Endpoint))return FireDenial.QueryMismatch;
        if(!NativeAimGeometry.TryBodyPoint(target,out var body)||body!=proof.Endpoint)return FireDenial.QueryMismatch;
        if(!AimGeometry.TryRayEnd(pawn.EyePosition,outgoingAngles,MathF.Min(primaryRange,TeamKnowledge.ObserverRange),out var end))return FireDenial.Invalid;
        if(!TryTrace(pawn,target,pawn.EyePosition,end,true,out var sample))return FireDenial.Deferred;
        if(SightRules.Crosshair(sample.Fraction,sample.StartSolid,sample.Hit))return FireDenial.None;
        var state=SightRules.Line(sample.Fraction,sample.StartSolid,sample.Hit);
        return state==Visibility.Unknown?FireDenial.Invalid:sample.StartSolid||sample.Hit==SightHit.Other?FireDenial.Occluded:FireDenial.Alignment;
    }
    private static bool TryTrace(CCitadelPlayerPawn pawn,CBaseEntity target,Vector3 eye,Vector3 endpoint,bool viewRay,out Sample sample)
    {
        int tick=GlobalVars.TickCount;if(CacheTick!=tick){Cache.Clear();CacheTick=tick;}
        var team=pawn.TeamNum==2?InteractionLayer.CitadelTeamAmber:InteractionLayer.CitadelTeamSapphire;
        var key=new Query(pawn.EntityHandle,target.EntityHandle,tick,eye,endpoint,team,viewRay);
        if(Cache.TryGetValue(key,out sample))return true;
        // Each query spends the existing per-actor firing quota; no cap/share increase or borrowing.
        if(!TeamKnowledge.SpendFiringTrace(pawn.EntityHandle))return false;
        var trace=CGameTrace.Create();trace.Fraction=float.NaN;
        Trace.SimpleTrace(eye,endpoint,RayType_t.Line,RnQueryObjectSet.All,InteractionLayer.Solid|InteractionLayer.Hitbox,
            team,InteractionLayer.CitadelBullet|team,CollisionGroup.Always,ref trace,pawn);
        var hit=trace.HitEntity;
        bool targetHit=NativeAimGeometry.HitBelongsTo(hit,target,trace.ShapeAttributes.EntityId);
        SightHit kind=targetHit?SightHit.Target:trace.Fraction==1&&!trace.StartInSolid&&hit==null?SightHit.None:SightHit.Other;
        sample=new(trace.Fraction,trace.StartInSolid,kind,hit is{IsValid:true}?hit.EntityHandle:0);Cache[key]=sample;
        bool refused=viewRay?!SightRules.Crosshair(sample.Fraction,sample.StartSolid,sample.Hit):SightRules.Line(sample.Fraction,sample.StartSolid,sample.Hit)!=Visibility.Visible;
        if(refused)LogRefusal(pawn,target,key,trace,hit,kind);
        return true;
    }
    private static void LogRefusal(CCitadelPlayerPawn pawn,CBaseEntity target,in Query query,in CGameTrace trace,CBaseEntity? hit,SightHit kind)
    {
        if(DiagnosticPath==null)return;
        // Copied diagnostics only: hit identity/shape details never enter target ranking or perception admission.
        var point=PositionEstimate.Finite(trace.HitPoint)?trace.HitPoint:query.Origin;
        var line=JsonSerializer.Serialize(new{kind="custom-firing-sight-refused",tick=query.Tick,time=GlobalVars.CurTime,observer=query.Observer,target=query.Target,
            query=viewName(query.ViewRay),start=new[]{query.Origin.X,query.Origin.Y,query.Origin.Z},end=new[]{query.Endpoint.X,query.Endpoint.Y,query.Endpoint.Z},
            hitPoint=new[]{point.X,point.Y,point.Z},queryDistance=Vector3.Distance(query.Origin,query.Endpoint),hitDistance=trace.DidHit&&float.IsFinite(trace.Fraction)&&trace.Fraction>=0&&trace.Fraction<=1?(float?)(trace.Fraction*Vector3.Distance(query.Origin,query.Endpoint)):null,
            fraction=float.IsFinite(trace.Fraction)?(float?)trace.Fraction:null,startSolid=trace.StartInSolid,hit=hit is{IsValid:true}?hit.EntityHandle:0,
            hitClass=hit is{IsValid:true}?hit.DesignerName:null,hitTeam=hit is{IsValid:true}?(int?)hit.TeamNum:null,observerTeam=pawn.TeamNum,targetTeam=target.TeamNum,
            shapeEntity=trace.ShapeAttributes.EntityId,hitboxBone=trace.HitboxBoneIndex,hasNativeHitbox=trace.HitBox!=0,classification=kind.ToString(),
            interactsWith=(ulong)(InteractionLayer.Solid|InteractionLayer.Hitbox),interactsExclude=(ulong)query.Exclude,interactsAs=(ulong)(InteractionLayer.CitadelBullet|query.Exclude),
            scope="raw native query diagnostics, not policy inputs or runtime proof of the run4 hypothesis"});
        EvidenceJournalWorker.Enqueue(DiagnosticPath,line,"");
    }
    private static string viewName(bool ray)=>ray?"outgoing-view-hitbox-ray":"eye-to-body-sight";
}
