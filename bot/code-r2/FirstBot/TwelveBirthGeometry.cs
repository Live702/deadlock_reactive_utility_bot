using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Decision.Fixtures;
// Bounded, diagnostic-only setup inventory. Stored identities/copies are never policy inputs.
internal sealed class TwelveBirthGeometry
{
    private const int EntitySlots=32768,ScanPerTick=256,CopyPerTick=8,Maximum=4096;
    private int cursor,copied,lastTick=-1;private readonly List<uint> handles=new();
    private readonly List<BirthBounds> bounds=new();private readonly List<object> unknown=new();
    private readonly Dictionary<uint,(string? NativeClass,string? DesignerName)> identities=new();private readonly List<uint> excludedRendering=new(),excludedDistricts=new(),disabledTriggers=new();
    private readonly Dictionary<uint,int?> teams=new();
    private readonly List<uint> triggers=new();private readonly HashSet<(int Team,int Lane)> guardians=new();
    internal bool Complete=>cursor==EntitySlots&&copied==handles.Count;
    internal bool Advance()
    {
        if(Complete)return true;
        if(lastTick==GlobalVars.TickCount)return Complete;lastTick=GlobalVars.TickCount;
        if(cursor<EntitySlots)
        {
            int end=Math.Min(EntitySlots,cursor+ScanPerTick);
            for(;cursor<end;cursor++)
            {
                var e=CBaseEntity.FromIndex(cursor);if(e is not{IsValid:true})continue;
                if(e.Schema is not(Schema.CBaseTrigger or Schema.CNPC_TrooperBoss or Schema.CNPC_Boss_Tier2 or Schema.CNPC_BarrackBoss or Schema.CNPC_Boss_Tier3)&&e.DesignerName!="destroyable_building")continue;
                if(handles.Count==Maximum)throw new InvalidOperationException("twelve geometry inventory overflow");
                handles.Add(e.EntityHandle);
            }
            return false;
        }
        int stop=Math.Min(handles.Count,copied+CopyPerTick);
        for(;copied<stop;copied++)
        {
            var e=CBaseEntity.FromHandle(handles[copied]);if(e is not{IsValid:true}||e.EntityHandle!=handles[copied]){unknown.Add(new{handle=handles[copied],nativeClass=(string?)null,designerName=(string?)null,reason="deleted during staged inventory"});continue;}
            var identity=ReadIdentity(e);identities.Add(e.EntityHandle,identity);
            teams.Add(e.EntityHandle,ReadTeam(e));
            if(BirthGeometry.IsRenderingVolume(identity.NativeClass,identity.DesignerName)){excludedRendering.Add(e.EntityHandle);continue;}
            if(BirthGeometry.IsMapDistrict(identity.NativeClass,identity.DesignerName)){excludedDistricts.Add(e.EntityHandle);continue;}
            bool trigger=e.Schema is Schema.CBaseTrigger;
            if(trigger){triggers.Add(e.EntityHandle);if(((Schema.CBaseTrigger)e.Schema!).m_bDisabled){disabledTriggers.Add(e.EntityHandle);continue;}}
            if(e.Schema is Schema.CNPC_TrooperBoss guardian&&e.SubclassVData?.Name is "npc_boss_tier1" or "alt_npc_boss_tier1")guardians.Add((e.TeamNum,guardian.m_iLane));
            if(TryRead(e,trigger?"trigger":"structure",out var b)&&BirthGeometry.TryWorldBox(in b,out _,out _))bounds.Add(b);
            else
            {
                var detail=DescribeFailure(e,in b,identity);unknown.Add(detail);
                if(!trigger)
                {
                    EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_GEOMETRY_REQUIRED_FAILURE",detail);
                    throw new InvalidOperationException("required structure bounds unavailable: "+e.EntityHandle+" "+identity.DesignerName);
                }
            }
        }
        if(Complete)
        {
            if(!new[]{2,3}.All(team=>new[]{1,4,6}.All(lane=>guardians.Contains((team,lane)))))throw new InvalidOperationException("required six-Guardian structure inventory incomplete");
            EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_GEOMETRY",new{tick=GlobalVars.TickCount,time=GlobalVars.CurTime,scanSlots=EntitySlots,scanPerTick=ScanPerTick,copyPerTick=CopyPerTick,inventory=handles.Count,guardians=guardians.Count,
                bounds=bounds.Select(b=>new{handle=b.Handle,b.Kind,team=teams[b.Handle],nativeClass=identities[b.Handle].NativeClass,designerName=identities[b.Handle].DesignerName,origin=P(b.Origin),min=P(b.Min),max=P(b.Max),rotation=P(b.Rotation),b.AbsoluteScale,b.TriggerBloat,b.SolidType,b.SolidFlags}).ToArray(),unknown=unknown.ToArray(),
                excludedRendering=excludedRendering.Select(handle=>new{handle,nativeClass=identities[handle].NativeClass,designerName=identities[handle].DesignerName,reason="native runtime post_processing_volume; rendering-only, not a gameplay spawn hazard"}).ToArray(),
                excludedDistricts=excludedDistricts.Select(handle=>new{handle,nativeClass=identities[handle].NativeClass,designerName=identities[handle].DesignerName,reason="exact runtime map-district position label; n2 13.23.42 classification"}).ToArray(),
                detectorBirthRule="exact trigger_trooper_detector and cpp null/CTriggerTrooperDetector; skip only when fresh native team equals this birth team2/3; enemy/unknown retained",
                disabledTriggers=disabledTriggers.Select(handle=>new{handle,nativeClass=identities[handle].NativeClass,designerName=identities[handle].DesignerName,reason="existing disabled-trigger rule; live touch check also requires enabled"}).ToArray(),
                scaledStructureEnvelope="non-unit structure radius=max(1,absoluteScale)*length(max(abs(mins),abs(maxs))); conservative over raw/already-scaled bounds and any rotation; hero/trigger unit requirement retained",triggerVentCoverage="UNKNOWN: typed CBaseTrigger inventory/enclosures/touch is not complete brush/vent/spawn-filter coverage; no absence-as-clearance claim",policyInput=false});
        }
        return Complete;
    }
    internal void Validate(Vector3 point,float radius,float minimumZ,float maximumZ,uint pawn,int birthTeam)
    {
        if(birthTeam is not(2 or 3))throw new InvalidOperationException("birth team unavailable for geometry validation");
        foreach(var b in bounds)
        {
            var current=CBaseEntity.FromHandle(b.Handle);
            if(current is not{IsValid:true}||current.EntityHandle!=b.Handle)throw new InvalidOperationException("setup geometry identity changed since bounded capture");
            var identity=identities[b.Handle];
            if(identity.DesignerName=="trigger_trooper_detector"&&BirthGeometry.IsOwnTeamDetector(identity.NativeClass,identity.DesignerName,ReadTeam(current),birthTeam))continue;
            if(current.BodyComponent?.SceneNode is not{IsValid:true} node||node.AbsOrigin!=b.Origin||node.AbsRotation!=b.Rotation)throw new InvalidOperationException("setup geometry pose changed since bounded capture");
            if(b.Kind=="structure"&&b.AbsoluteScale!=1&&(!TryRead(current,b.Kind,out var live)||live.AbsoluteScale!=b.AbsoluteScale||live.Min!=b.Min||live.Max!=b.Max))throw new InvalidOperationException("scaled structure geometry changed since bounded capture");
            if(BirthGeometry.TryWorldBox(in b,out var min,out var max)&&BirthGeometry.Overlaps(point,radius,minimumZ,maximumZ,min,max))
                throw OverlapFailure("conservative birth enclosure overlap",current,b,min,max,point,radius,minimumZ,maximumZ,pawn,birthTeam);
        }
        foreach(uint handle in triggers)
        {
            var current=CBaseEntity.FromHandle(handle);
            if(current is{IsValid:true}&&current.EntityHandle!=handle)throw new InvalidOperationException("trigger identity changed since bounded capture");
            if(current?.Schema is not Schema.CBaseTrigger t||t.m_bDisabled)continue;
            var identity=identities[handle];
            if(identity.DesignerName=="trigger_trooper_detector"&&BirthGeometry.IsOwnTeamDetector(identity.NativeClass,identity.DesignerName,ReadTeam(current),birthTeam))continue;
            var touching=t.m_hTouchingEntities;if(touching.Count>256)throw new InvalidOperationException("trigger touch-list validation bound exceeded");
            for(int i=0;pawn!=0&&i<touching.Count;i++)if(touching.RawHandle(i)==pawn)
            {
                bool copied=TryRead(current,"trigger",out var b);
                Vector3? min=null,max=null;if(copied&&BirthGeometry.TryWorldBox(in b,out var lo,out var hi)){min=lo;max=hi;}
                throw OverlapFailure("native trigger touch witness at birth",current,copied?b:null,min,max,point,radius,minimumZ,maximumZ,pawn,birthTeam);
            }
        }
    }
    private InvalidOperationException OverlapFailure(string reason,CBaseEntity entity,BirthBounds? bounds,Vector3? enclosureMin,Vector3? enclosureMax,Vector3 point,float radius,float minimumZ,float maximumZ,uint pawn,int birthTeam)
    {
        identities.TryGetValue(entity.EntityHandle,out var identity);
        static float? F(float value)=>float.IsFinite(value)?value:null;
        static object? V(Vector3? value)=>value is{} p?new{x=F(p.X),y=F(p.Y),z=F(p.Z)}:null;
        var detail=new{reason,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,handle=entity.EntityHandle,
            nativeClass=identity.NativeClass,designerName=identity.DesignerName,team=ReadTeam(entity),schemaClass=entity.Schema?.GetType().Name,kind=bounds?.Kind,
            origin=V(bounds?.Origin),min=V(bounds?.Min),max=V(bounds?.Max),rotation=V(bounds?.Rotation),
            absoluteScale=bounds is{} b?F(b.AbsoluteScale):null,triggerBloat=bounds is{} bl?F(bl.TriggerBloat):null,
            solidType=bounds?.SolidType,solidFlags=bounds?.SolidFlags,enclosureMin=V(enclosureMin),enclosureMax=V(enclosureMax),
            body=new{pawn,birthTeam,position=V(point),radius=F(radius),minimumZ=F(minimumZ),maximumZ=F(maximumZ)},
            scope="copied failure witness; unknown nativeClass/bounds stay null; veto remains fail-closed"};
        EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_BIRTH_OVERLAP",detail);
        // The existing failure/invalid record also carries this bounded witness into server.log.
        return new InvalidOperationException(reason+": "+entity.EntityHandle+" "+System.Text.Json.JsonSerializer.Serialize(detail));
    }
    private static (string? NativeClass,string? DesignerName) ReadIdentity(CBaseEntity e)
    {
        string? nativeClass=null,designerName=null;
        try{nativeClass=e.Classname;}catch{ } // Unknown native class must stay in the checked inventory.
        try{designerName=e.DesignerName;}catch{ }
        return(string.IsNullOrEmpty(nativeClass)?null:nativeClass,string.IsNullOrEmpty(designerName)?null:designerName);
    }
    private static int? ReadTeam(CBaseEntity e)
    {try{int team=e.TeamNum;return team is 2 or 3?team:null;}catch{return null;}}
    private static object DescribeFailure(CBaseEntity e,in BirthBounds b,(string? NativeClass,string? DesignerName) identity)
    {
        static float? F(float x)=>float.IsFinite(x)?x:null;
        static object V(Vector3 p)=>new{x=F(p.X),y=F(p.Y),z=F(p.Z)};
        bool copied=b.Handle==e.EntityHandle,collision=e.Collision is{IsValid:true},node=e.BodyComponent?.SceneNode is{IsValid:true},schema=e.Schema is Schema.CBaseEntity;
        string reason=!collision?"CollisionUnavailable":!node?"SceneNodeUnavailable":!schema?"BaseSchemaUnavailable":!copied?"BoundsNotCopied":!float.IsFinite(b.AbsoluteScale)?"NonfiniteAbsoluteScale":!BirthGeometry.SupportedScale(b.Kind,b.AbsoluteScale)?"UnsupportedAbsoluteScale":!BirthSeparation.TryRadius(b.Min,b.Max,out _)?"InvalidLocalBounds":"UnsupportedWorldEnclosure";
        return new{tick=GlobalVars.TickCount,time=GlobalVars.CurTime,handle=e.EntityHandle,name=identity.DesignerName,designerName=identity.DesignerName,nativeClass=identity.NativeClass,schemaClass=e.Schema?.GetType().Name,
            reason,collisionAvailable=collision,sceneNodeAvailable=node,baseSchemaAvailable=schema,boundsCopied=copied,
            origin=copied?V(b.Origin):null,mins=copied?V(b.Min):null,maxs=copied?V(b.Max):null,rotation=copied?V(b.Rotation):null,
            absoluteScale=copied?F(b.AbsoluteScale):null,triggerBloat=copied?F(b.TriggerBloat):null,solidType=copied?(int?)b.SolidType:null,solidFlags=copied?(int?)b.SolidFlags:null,
            scope="diagnostic copied values only; required geometry remains a fail-closed abort; nonfinite components null/UNKNOWN"};
    }
    internal static bool TryRead(CBaseEntity e,string kind,out BirthBounds b)
    {
        b=default;var c=e.Collision;var node=e.BodyComponent?.SceneNode;
        if(c is not{IsValid:true}||node is not{IsValid:true}||e.Schema is not Schema.CBaseEntity schema)return false;
        float scale=schema.m_CBodyComponent?.m_pSceneNode?.m_flAbsScale??float.NaN;
        float bloat=kind=="trigger"?schema.m_pCollision?.m_triggerBloat??0:0;
        b=new(e.EntityHandle,kind,node.AbsOrigin,c.Mins,c.Maxs,node.AbsRotation,scale,bloat,(int)c.SolidType,(int)c.SolidFlags);
        return BirthGeometry.SupportedScale(kind,scale)&&BirthSeparation.TryRadius(b.Min,b.Max,out _);
    }
    internal static object P(Vector3 p)=>new{x=p.X,y=p.Y,z=p.Z};
}
