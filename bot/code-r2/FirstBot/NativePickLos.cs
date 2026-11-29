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
    internal const string Source="derived:Trace.TraceShape sphere(VData m_flBeamWeaponWidth) mask 0x1041 group 3 ignore brain/pawn HANDLES, owner skipped if brain m_usSolidFlags&4 (n8 18:05, 18:27)";
    internal const int NpcAimAttachment=0x16b4;   // raw byte on the NPC (n8 18:27 gap 7): != 0 -> an attachment-by-index aim point (no accessor -> Unknown)
    internal sealed record Context(Vector3 Start,float Range,float SightPlayers,float SightNpcs,float Radius,uint BrainId,uint? OwnerId,ushort Hierarchy);
    // Per-candidate trace detail for the row log (n9 18:30: 129 bit-5-SEES vs trace-BLOCKED rows to explain).
    internal readonly record struct Detail(bool? Pass,string Aim,float? Fraction,bool? StartSolid,uint? HitHandle,float? HitDistanceToCentre,float? BoundingRadius,string? Why){public string? HitClass{get;init;}}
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
            // n8 18:27 gap 3: the owner ignore is SKIPPED when the brain's m_usSolidFlags has bit 0x4 (read by name, never assumed).
            var bc=brain.Collision;if(bc is null){errors.Add("PickLosNoBrainCollision");return null;}
            bool skipOwner=((int)bc.SolidFlags&0x4)!=0;
            // Gap 2: ids are EHandle ints (the brain's; the owner = the bot pawn).
            return new(ValvePickLos.Start(pawn.EyePosition,brain.Rotation),r,sp,sn,ValvePickLos.Radius(bw),brain.EntityHandle,skipOwner?null:pawn.EntityHandle,bc.Attribute.HierarchyId);
        }
        catch(Exception e){errors.Add("PickLos:"+e.GetType().Name);return null;}
    }
    // WorldSpaceCenter (gap 5): local (mins + maxs) / 2 through the collision's transform; axis-aligned for BBox, rotated otherwise.
    internal static Vector3 Centre(CBaseEntity e,CCollisionProperty c)
    {
        var local=(c.Mins+c.Maxs)*0.5f;
        if(c.SolidType==SolidType.BBox)return e.Position+local;
        var a=e.Rotation;
        // Source angles (pitch, yaw, roll) -> rotation: yaw about Z, pitch about Y, roll about X.
        var m=Matrix4x4.CreateRotationX(a.Z*MathF.PI/180f)*Matrix4x4.CreateRotationY(a.X*MathF.PI/180f)*Matrix4x4.CreateRotationZ(a.Y*MathF.PI/180f);
        return e.Position+Vector3.Transform(local,m);
    }
    // The aim point by n8's 18:33 class table (vtable +0x610), matched on the entity's MOST-DERIVED schema class. EXACT where
    // hostable; any class not in the table, and every attachment-based aim point (no read-only attachment accessor), is
    // Unknown (n2 18:38), never a default aim.
    internal static readonly HashSet<string> CaiNpcFamily=["CNPC_Trooper","CNPC_TrooperNeutral","CNPC_TrooperBoss","CNPC_BarrackBoss","CNPC_MidBoss"];
    internal static readonly HashSet<string> CentreClasses=["CNPC_Boss_Tier3Core","CNPC_BaseDefenseSentry","CNPC_ShieldedSentry"];
    internal static (Vector3? Point,string Aim) Aim(CBaseEntity cand)
    {
        var cls=GameEntities.FromHandle(cand.EntityHandle)?.GetType().Name??"Unresolved";
        if(cand.As<CCitadelPlayerPawn>() is{} hero)
        {
            // n8 18:38 / n6 1451bbb: modifier states are Enabled OR EnabledPredicted (the shared OR-mask read).
            if(NativeObserveExtras.ModState(hero,EModifierState.ShrunkCharacter) is not{} shrunk||NativeObserveExtras.ModState(hero,EModifierState.Sliding) is not{} sliding)return (null,"HeroModifiersUnread");
            return (ValvePickLos.HeroAim(hero.Position,hero.EyePosition,shrunk,sliding),"Hero");
        }
        if(CaiNpcFamily.Contains(cls))
        {
            // attach_hitloc, else ability_apply, cached as the index byte +0x16b4: != 0 -> that attachment's world position (not hostable).
            int att=Marshal.ReadByte(cand.Handle,NpcAimAttachment);
            if(att!=0)
            {
                // n8 20:22: Valve's own cached attachment (attach_hitloc / ability_apply), only when the cache is FRESH.
                var r=NativeAttachmentCache.Attachment(cand,att);
                return r.Position is{} ap?(ap,"NpcAttachmentCache:"+cls):(null,"NpcAttachment:"+cls+":"+r.Why);
            }
            var vo=SchemaObject.At<Schema.CBaseModelEntity>(cand.Handle).m_vecViewOffset;
            var eye=cand.Position+new Vector3(vo.m_vecX,vo.m_vecY,vo.m_vecZ);
            var col=cand.Collision;var centre=col is null?cand.Position:Centre(cand,col);
            return (ValvePickLos.OtherNpcAim(centre,cand.Position,eye),"NpcDefault:"+cls);
        }
        // n2 18:53's fail-closed hold is superseded by n2 19:40 (byte 0 = the CAI default, EXACT) and n8 20:00 / 20:22 (all four
        // models carry attach_hitloc, cached at spawn as +0x16b4; Valve reads its own cached attachment, fresh-checked above).
        if(cls=="CNPC_Boss_Tier2")return (null,"WalkerAttachHitlocPlus12");   // attach_hitloc (+ (0,0,12) after a blocked probe): not hostable
        if(cls=="CNPC_Boss_Tier3")return (null,"Tier3AttachmentLoop");         // not fully decoded
        if(CentreClasses.Contains(cls)){var c=cand.Collision;return (c is null?cand.Position:Centre(cand,c),"WorldSpaceCenter:"+cls);}
        return (null,"NotInTable:"+cls);
    }
    // Cumulative over the process (all bots): traces whose hit entity was the tracing bot's own pawn. Counted at STORE time.
    static long _selfHits;
    internal static long SelfHits=>Interlocked.Read(ref _selfHits);
    internal static void NoteStored(in Detail d,uint self){if(d.HitHandle==self)Interlocked.Increment(ref _selfHits);}
    internal static unsafe Detail Test(Context c,CBaseEntity cand,bool laneStructure)
    {
        try
        {
            var (aim,kind)=Aim(cand);if(aim is not{} end)return new(null,kind,null,null,null,null,null,"NoAimPoint");
            bool player=cand.As<CCitadelPlayerPawn>() is not null;
            if(!ValvePickLos.InRange(c.Start,end,c.Range,player,laneStructure,c.SightPlayers,c.SightNpcs))return new(false,kind,null,null,null,null,null,"OutOfRange");
            // Gap 1: the stock CTraceFilter adds no test, so Deadworks' plain vtable (ShouldHitEntity = true); the engine applies the ignore ids.
            var filter=new CTraceFilter(false){IterateEntities=true,QueryShapeAttributes=new RnQueryShapeAttr_t{
                InteractsWith=(InteractionLayer)ValvePickLos.InteractsWith,InteractsExclude=InteractionLayer.None,InteractsAs=InteractionLayer.None,
                CollisionGroup=(CollisionGroup)ValvePickLos.CollisionGroup,ObjectSetMask=RnQueryObjectSet.All,TargetDetailLayer=0}};
            filter.QueryShapeAttributes.EntityIdsToIgnore[0]=c.BrainId;
            if(c.OwnerId is{} oid)filter.QueryShapeAttributes.OwnerIdsToIgnore[0]=oid;
            filter.QueryShapeAttributes.HierarchyIds[0]=c.Hierarchy;
            var ray=new Ray_t();ray.Init(Vector3.Zero,c.Radius);
            var tr=CGameTrace.Create();
            Trace.TraceShape(c.Start,end,ray,filter,ref tr);
            if(tr.StartPos==Vector3.Zero&&tr.EndPos==Vector3.Zero)return new(null,kind,null,null,null,null,null,"TraceNotRun");
            var col=cand.Collision;var centre=col is null?cand.Position:Centre(cand,col);float br=col?.BoundingRadius??0;
            var he=tr.HitEntity;uint? hit=he?.EntityHandle;string? hitClass=he?.DesignerName;
            bool pass=ValvePickLos.Pass(tr.StartInSolid,tr.Fraction,tr.pEntity==cand.Handle,tr.EndPos,centre,br);
            return new(pass,kind,tr.Fraction,tr.StartInSolid,hit,Vector3.Distance(tr.EndPos,centre),br,null){HitClass=hitClass};
        }
        catch(Exception e){return new(null,"Error",null,null,null,null,null,e.GetType().Name);}
    }
}
