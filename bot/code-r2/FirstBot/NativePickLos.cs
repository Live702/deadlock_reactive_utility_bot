using System.Numerics;
using System.Runtime.InteropServices;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using Bot.Utility.ValveReplica;


// n8 18:05 (n2 18:07 accepted): the final pick's LOS trace, re-run through the EXISTING Deadworks trace interface (Trace.TraceShape;
// no new hook). Flag N7_VALVE_PICK_LOS=1 (default OFF): OFF -> every LOS is Unknown (BaselineNotEstablished), never a default.
// Exact: sphere sweep of radius VData m_flBeamWeaponWidth (< 0.1 -> 1.0), interacts-with 0x1041, exclude/as 0, collision group 3,
// ignore entity = the brain, ignore owner = the bot pawn, hierarchy = the brain's, flag byte 0x49 (Deadworks' default equals
// (default & 0xc9) | 0x49), object set All (0x0f; read as n8's word 0x0f00 = TargetDetailLayer 0 | ObjectSetMask 0x0f).
// INTERPRETED (named in the row's losSource): the ids are entity indices (Deadworks' convention); the owner-skip flag (brain
// collision +0x5a bit 0x4) is taken as clear; the hit position is the trace end position; the filter's ShouldHitEntity is
// Deadworks' entity-index filter (Valve's filter class is not named). Only HERO candidates get an aim point; troopers with an
// aim attachment and other NPCs (no attachment / eye accessor) stay Unknown.
internal static class NativePickLos
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N7_VALVE_PICK_LOS")=="1";
    internal const string Source="derived:Trace.TraceShape sphere(VData m_flBeamWeaponWidth) mask 0x1041 group 3 ignore brain/pawn (n8 18:05)";
    internal sealed record Context(Vector3 Start,float Range,float SightPlayers,float SightNpcs,float Radius,int BrainIndex,int PawnIndex,ushort Hierarchy);
    internal static Context? Build(CCitadelPlayerPawn pawn,float? pickRange,List<string> errors)
    {
        if(!Enabled){errors.Add("PickLosFlagOff");return null;}
        if(NativeFieldReader.Refusal is not null){errors.Add("PickLosVersion");return null;}
        if(pickRange is not{} r){errors.Add("PickLosNoRange");return null;}
        var brain=pawn.BotBrain;if(brain is not{IsValid:true}){errors.Add("PickLosNoBrain");return null;}
        try
        {
            var vp=brain.SubclassVData?.Handle??0;if(vp==0){errors.Add("PickLosNoVData");return null;}
            var vd=SchemaObject.At<Schema.CAI_CitadelNPCVData>(vp);
            float sp=vd.m_flSightRangePlayers,sn=vd.m_flSightRangeNPCs,bw=vd.m_flBeamWeaponWidth;
            if(!(float.IsFinite(sp)&&sp>0&&float.IsFinite(sn)&&sn>0&&float.IsFinite(bw))){errors.Add($"PickLosVData({sp},{sn},{bw})");return null;}
            ushort hier=brain.Collision is{} c?c.Attribute.HierarchyId:(ushort)0;
            return new(ValvePickLos.Start(pawn.EyePosition,brain.Rotation),r,sp,sn,ValvePickLos.Radius(bw),brain.EntityIndex,pawn.EntityIndex,hier);
        }
        catch(Exception e){errors.Add("PickLos:"+e.GetType().Name);return null;}
    }
    // null = Unknown (not a hero, trace not run, or any read failed).
    internal static unsafe bool? Test(Context c,CBaseEntity cand,bool laneStructure)
    {
        try
        {
            var hero=cand.As<CCitadelPlayerPawn>();if(hero is null)return null;
            var m=hero.ModifierProp;if(m is null)return null;
            var end=ValvePickLos.HeroAim(hero.Position,hero.EyePosition,m.HasModifierState(EModifierState.ShrunkCharacter),m.HasModifierState(EModifierState.Sliding));
            if(!ValvePickLos.InRange(c.Start,end,c.Range,true,laneStructure,c.SightPlayers,c.SightNpcs))return false;
            var filter=new CTraceFilter(true){IterateEntities=true,QueryShapeAttributes=new RnQueryShapeAttr_t{
                InteractsWith=(InteractionLayer)ValvePickLos.InteractsWith,InteractsExclude=InteractionLayer.None,InteractsAs=InteractionLayer.None,
                CollisionGroup=(CollisionGroup)ValvePickLos.CollisionGroup,ObjectSetMask=RnQueryObjectSet.All,TargetDetailLayer=0}};
            filter.QueryShapeAttributes.EntityIdsToIgnore[0]=(uint)c.BrainIndex;
            filter.QueryShapeAttributes.OwnerIdsToIgnore[0]=(uint)c.PawnIndex;
            filter.QueryShapeAttributes.HierarchyIds[0]=c.Hierarchy;
            var ray=new Ray_t();ray.Init(Vector3.Zero,c.Radius);
            var tr=CGameTrace.Create();
            Trace.TraceShape(c.Start,end,ray,filter,ref tr);
            if(tr.StartPos==Vector3.Zero&&tr.EndPos==Vector3.Zero)return null;   // the trace did not run (interface not ready)
            var col=hero.Collision;if(col is null)return null;
            var centre=hero.Position+(col.Mins+col.Maxs)*0.5f;              // axis-aligned pawn hull (INTERPRETED: WorldSpaceCenter)
            return ValvePickLos.Pass(tr.StartInSolid,tr.Fraction,tr.pEntity==hero.Handle,tr.EndPos,centre,col.BoundingRadius);
        }
        catch(Exception){return null;}
    }
}
