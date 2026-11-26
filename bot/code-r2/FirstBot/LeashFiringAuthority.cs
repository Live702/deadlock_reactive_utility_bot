using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision.Motor;
// Dedicated self line-of-fire query: never reuses a visibility trace whose endpoints/filter differ.
internal static class LeashFiringAuthority
{
    private readonly record struct Query(uint Observer,uint Target,int Tick,Vector3 Origin,Vector3 Endpoint,ulong Filter);
    private static readonly Dictionary<Query,VisibilityEvidence> Cache=new();private static int CacheTick=-1;
    internal static VisibilityEvidence Observe(CCitadelPlayerPawn pawn,CBaseEntity target,out FiringLease proof)
    {
        int tick=GlobalVars.TickCount;float now=GlobalVars.CurTime;Vector3 eye=pawn.EyePosition,endpoint=target.Position;
        proof=new(pawn.EntityHandle,target.EntityHandle,tick,eye,endpoint,false,false,false);
        if(!DeveloperPerception.Enabled||DeveloperPerception.FieldOfView is not{} fov||!pawn.IsAlive||!target.IsValid||!target.IsAlive)
            return new(Visibility.Unknown,now,"leash firing: unavailable producer/observer/target");
        if(!VisibilityRules.InFieldOfView(eye,endpoint,pawn.EyeAngles,fov)||Vector3.DistanceSquared(eye,endpoint)>TeamKnowledge.ObserverRange*TeamKnowledge.ObserverRange)
            return new(Visibility.Hidden,now,"leash firing: outside own view/range");
        if(CacheTick!=tick){Cache.Clear();CacheTick=tick;}
        ulong filter=(ulong)(InteractionLayer.Solid|InteractionLayer.Hitbox);var key=new Query(pawn.EntityHandle,target.EntityHandle,tick,eye,endpoint,filter);
        if(!Cache.TryGetValue(key,out var evidence))
        {
            if(!TeamKnowledge.SpendFiringTrace(pawn.EntityHandle))return new(Visibility.Unknown,now,"leash firing: dedicated trace deferred");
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
        proof=proof with {ClearLOS=evidence.SelfLineOfFire,NativeReady=ready};return evidence;
    }
}
