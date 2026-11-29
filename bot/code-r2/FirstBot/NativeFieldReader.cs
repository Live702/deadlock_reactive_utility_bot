using System.Runtime.InteropServices;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using Bot.Utility.ValveReplica;
// READ-ONLY native field reads for the observer (n8 16:41; n1 re-rule, n2 16:41 conditions 1-4). Only Marshal.Read* on the
// brain's own native pointer at the offsets in ValveNativeOffsets, and schema reads on the zipline ability. No writes.
internal static class NativeFieldReader
{
    // Run 149 fix: steam.inf located from the process exe first (deadworks.exe, game/bin/win64), every path tried is logged.
    internal static readonly ValveVersionGuard.Probe VersionProbe=ValveVersionGuard.Resolve(Environment.ProcessPath,AppContext.BaseDirectory,
        null,File.Exists,File.ReadAllText);   // Assembly.Location is NOT used (empty under Deadworks' loader: run 149)
    private static readonly int? Version=VersionProbe.Version;
    internal static int? ServerVersion=>Version;   // the game build the decode is guarded to (row contract: replicaGameBuild)
    internal static readonly string? Refusal=ValveVersionGuard.Refusal(Version);
    private static bool _probeLogged;
    // resolvePerGroup=true is the OLD resolution (pawn.BotBrain and its schema view once per group), kept for IdentityCheck.
    internal static ValveNativeFields Read(CCitadelPlayerPawn pawn,bool resolvePerGroup=false)
    {
        if(!_probeLogged){_probeLogged=true;EvidenceJournalWorker.EnqueueDiagnostic("N5_VERSION_PROBE",new{version=Version,refusal=Refusal,path=VersionProbe.Path,tried=VersionProbe.Tried,
            allowed=ValveNativeOffsets.AllowedServerVersions,scope="steam.inf lookup for the native-field version guard; no default version"});}
        if(Refusal is not null)return new(){ServerVersion=Version,Skipped=Refusal+"; tried: "+string.Join(" | ",VersionProbe.Tried)};
        var errors=new List<string>();
        // tip19f (same reads, cheaper): the brain entity and its CAI schema view are resolved ONCE per call instead of once per
        // group. A resolution failure is rethrown inside each group's own try, so every group still records its own named
        // error exactly as before; a schema-view failure is retried per group (as before).
        Exception? brainFault=null;var brainOnce=default(CBaseEntity);
        try{brainOnce=pawn.BotBrain;}catch(Exception e){brainFault=e;}
        Schema.CAI_BaseNPC? npcOnce=null;
        Schema.CAI_BaseNPC? Npc()
        {
            if(resolvePerGroup){brainOnce=pawn.BotBrain;return brainOnce is{IsValid:true} fb&&fb.Schema is Schema.CAI_BaseNPC fn?fn:null;}
            if(brainFault is not null)throw brainFault;if(npcOnce is null&&brainOnce is{IsValid:true} bb&&bb.Schema is Schema.CAI_BaseNPC n)npcOnce=n;return npcOnce;
        }
        System.Numerics.Vector3? target=null;int? pending=null;bool? reeval=null;float? lastAbility=null;ulong? held=null,pressed=null;
        try
        {
            if(brainFault is not null&&!resolvePerGroup)throw brainFault;var brain=resolvePerGroup?pawn.BotBrain:brainOnce;
            if(brain is{IsValid:true}&&brain.Handle is var b&&b!=IntPtr.Zero)
            {
                target=new(F(b,ValveNativeOffsets.TargetSlot),F(b,ValveNativeOffsets.TargetSlot+4),F(b,ValveNativeOffsets.TargetSlot+8));
                pending=(ushort)Marshal.ReadInt16(b,ValveNativeOffsets.PendingAbility);
                reeval=Marshal.ReadByte(b,ValveNativeOffsets.Reevaluate)!=0;
                lastAbility=F(b,ValveNativeOffsets.LastAbilityTime);
                held=(ulong)Marshal.ReadInt64(b,ValveNativeOffsets.HeldMask);
                pressed=(ulong)Marshal.ReadInt64(b,ValveNativeOffsets.PressedMask);
            }
            else errors.Add("NoBrain");
        }catch(Exception e){errors.Add("Brain:"+e.GetType().Name);target=null;pending=null;reeval=null;lastAbility=null;held=null;pressed=null;}
        int? laneObjective=null;float? lastLaneChange=null;int? workingLane=null,assignedLane=null;float? recentDamage=null,nextRoll=null;bool? unseenA=null,unseenB=null;int? takeover=null;float? takeoverTime=null;int? g4ac0=null,g4aa8=null,g4948=null;long? g4be0=null;uint? g4940=null,orb=null;
        // n8 17:28: the "C+0x..." lane fields live on the CCitadelPlayerBot object at pawn.m_pBot (schema 0x1f00), NOT on the
        // controller (run 150 read garbage there). Reached through the existing schema field; read-only.
        try
        {
            var bot=(pawn.Schema as Schema.CCitadelPlayerPawn)?.m_pBot;
            if(bot is{IsValid:true}&&bot.Handle is var bp&&bp!=IntPtr.Zero)
            {
                laneObjective=Marshal.ReadInt32(bp,ValveNativeOffsets.BotLaneObjective);lastLaneChange=F(bp,ValveNativeOffsets.BotLastLaneChange);
                workingLane=Marshal.ReadInt32(bp,ValveNativeOffsets.BotWorkingLane);assignedLane=Marshal.ReadInt32(bp,ValveNativeOffsets.BotAssignedLane);
                recentDamage=F(bp,ValveNativeOffsets.BotRecentDamage);nextRoll=F(bp,ValveNativeOffsets.BotNextRoll);
                unseenA=Marshal.ReadByte(bp,ValveNativeOffsets.BotUnseenA)!=0;unseenB=Marshal.ReadByte(bp,ValveNativeOffsets.BotUnseenB)!=0;
                orb=(uint)Marshal.ReadInt32(bp,ValveNativeOffsets.BotOrbTarget);
                takeover=Marshal.ReadByte(bp,ValveNativeOffsets.BotTakeover);takeoverTime=F(bp,ValveNativeOffsets.BotTakeoverTime);
                g4ac0=Marshal.ReadInt32(bp,ValveNativeOffsets.BotGate4ac0);g4aa8=Marshal.ReadInt32(bp,ValveNativeOffsets.BotGate4aa8);g4be0=Marshal.ReadInt64(bp,ValveNativeOffsets.BotGate4be0);
                g4940=(uint)Marshal.ReadInt32(bp,ValveNativeOffsets.BotGate4940);g4948=Marshal.ReadInt32(bp,ValveNativeOffsets.BotGate4948);
            }
            else errors.Add("NoPlayerBot");
        }catch(Exception e){errors.Add("PlayerBot:"+e.GetType().Name);laneObjective=null;lastLaneChange=null;workingLane=null;assignedLane=null;recentDamage=null;nextRoll=null;unseenA=null;unseenB=null;takeover=null;takeoverTime=null;g4ac0=null;g4aa8=null;g4be0=null;g4940=null;g4948=null;orb=null;}
        // n7: the condition bitset by its SCHEMA field (CAI_BaseNPC.m_Conditions); the embedded struct's own address, read-only.
        uint[]? conditions=null;
        try
        {
            if(Npc() is{} npc&&npc.m_Conditions.Handle is var cb&&cb!=IntPtr.Zero)
            {var w=new uint[ValveNativeOffsets.ConditionWords];for(int i=0;i<w.Length;i++)w[i]=(uint)Marshal.ReadInt32(cb,4*i);conditions=w;}
            else errors.Add("NoConditions");
        }catch(Exception e){errors.Add("Conditions:"+e.GetType().Name);conditions=null;}
        // n7 (n8 18:02): the enemy memory through the SCHEMA pointer m_pEnemyServices; read-only, plausibility-checked.
        List<ValveMemoryRaw>? memory=null;float? grace=null,pickRange=null,repick=null;bool? dirty=null;
        try
        {
            if(Npc() is{} npc2&&brainOnce is{} br2&&npc2.m_pEnemyServices is{} es&&es.Handle is var ep&&ep!=IntPtr.Zero)
            {
                int count=Marshal.ReadInt32(ep,ValveNativeOffsets.MemCount),cap=Marshal.ReadInt32(ep,ValveNativeOffsets.MemCapacity);float g=F(ep,ValveNativeOffsets.MemGrace);
                var list=new List<ValveMemoryRaw>();
                if(count>0&&count<=ValveNativeOffsets.MemoryMax&&count<=cap)
                {
                    var arr=Marshal.ReadIntPtr(ep,ValveNativeOffsets.MemEntries);
                    if(arr==IntPtr.Zero)errors.Add("MemoryNullEntries");
                    else for(int i=0;i<count;i++){var at=arr+i*ValveNativeOffsets.MemStride;list.Add(new((uint)Marshal.ReadInt32(at,ValveNativeOffsets.MemHandle),F(at,ValveNativeOffsets.MemLastSeen)));}
                }
                var bad=ValveMemoryPlausibility.Check(count,cap,g,list,GlobalVars.CurTime);
                if(bad is null){memory=list;grace=g;}else errors.Add(bad);
                pickRange=F(br2.Handle,ValveNativeOffsets.PickRange);
                var dl=F(br2.Handle,ValveNativeOffsets.RepickDeadline);
                if(float.IsFinite(dl)&&dl>=0&&dl<GlobalVars.CurTime+10)repick=dl;else errors.Add($"RepickDeadline({dl})");
                var db=Marshal.ReadByte(ep,ValveNativeOffsets.MemDirty);if(db<=1)dirty=db==1;else errors.Add($"EnemyDirty({db})");
                if(!(pickRange is{} pr&&float.IsFinite(pr)&&pr>=0&&pr<100000)){errors.Add($"PickRange({pickRange})");pickRange=null;}
            }
            else errors.Add("NoEnemyServices");
        }catch(Exception e){errors.Add("Memory:"+e.GetType().Name);memory=null;grace=null;pickRange=null;}
        // n7 (n8 19:09): the SEEN list through the SCHEMA pointer m_pSenses; read-only, bounded, plausibility-checked.
        List<uint>? seen=null;float? lastLook=null;
        try
        {
            if(Npc() is{} npc3&&npc3.m_pSenses is{} sn&&sn.Handle is var sp&&sp!=IntPtr.Zero)
            {
                int count=Marshal.ReadInt32(sp,ValveNativeOffsets.SeenCount);float ll=F(sp,ValveNativeOffsets.SeenLastLook);var list=new List<uint>();
                if(count>0&&count<=ValveNativeOffsets.SeenMax)
                {
                    var arr=Marshal.ReadIntPtr(sp,ValveNativeOffsets.SeenHandles);
                    if(arr==IntPtr.Zero)errors.Add("SeenNullHandles");
                    else for(int i=0;i<count;i++)list.Add((uint)Marshal.ReadInt32(arr,4*i));
                }
                var bad=ValveSeenPlausibility.Check(count,ll,list,GlobalVars.CurTime);
                if(bad is null){seen=list;lastLook=ll;}else errors.Add(bad);
            }
            else errors.Add("NoSenses");
        }catch(Exception e){errors.Add("Seen:"+e.GetType().Name);seen=null;lastLook=null;}
        float? damaged=null;int? attach=null;
        try
        {
            var z=pawn.AbilityComponent?.GetAbilityBySlot((EAbilitySlot)9);
            if(z is{IsValid:true}&&z.Schema is Schema.CCitadel_Ability_ZipLine zip){damaged=GlobalVars.CurTime-zip.m_flDamagedTime.Elapsed;attach=(int)zip.m_eAttachState;}
            else errors.Add("NoZiplineAbility");
        }catch(Exception e){errors.Add("Zipline:"+e.GetType().Name);damaged=null;attach=null;}
        // n2 17:29: every raw value passes the plausibility test; a wrong-object read is dropped and named in Errors (loudly).
        return ValveNativePlausibility.Check(new(){ServerVersion=Version,TargetSlot=target,PendingAbility=pending,Reevaluate=reeval,LastAbilityTime=lastAbility,
            HeldMask=held,PressedMask=pressed,ZiplineDamagedTime=damaged,ZiplineAttachState=attach,Conditions=conditions,EnemyMemory=memory,SeenGrace=grace,PickRange=pickRange,RepickDeadline=repick,EnemyChoiceDirty=dirty,SeenUnits=seen,TimeLastLook=lastLook,LaneObjective=laneObjective,OrbTargetHandle=orb,LastLaneChangeTime=lastLaneChange,TakeoverByte=takeover,TakeoverTime=takeoverTime,
            WorkingLane=workingLane,AssignedLane=assignedLane,RecentDamage=recentDamage,NextRollTime=nextRoll,UnseenA=unseenA,UnseenB=unseenB,Gate4ac0=g4ac0,Gate4aa8=g4aa8,Gate4be0=g4be0,Gate4940=g4940,Gate4948=g4948,Errors=errors},GlobalVars.CurTime);
    }
    private static float F(IntPtr p,int off)=>BitConverter.Int32BitsToSingle(Marshal.ReadInt32(p,off));
    // EXACT inputs (N5_VALVE_REPLICA_EXACT_INPUTS): Valve's own home vector and base entity, read through the EXISTING
    // GameRules.Pointer accessor (n2 16:41: allowed only via that path), version-guarded, read-only. Null + error on failure.
    // A read-only int field of CCitadelGameRules through GameRules.Pointer (version-guarded); null on any failure.
    // The brain re-evaluate flag (+0x1898) alone, cheap enough to read every frame for the re-selection cause (n2 18:22).
    internal static bool? ReevaluateFlag(CCitadelPlayerPawn pawn,List<string>? errors=null)
    {
        if(Refusal is not null){errors?.Add("Reevaluate:"+Refusal);return null;}
        try{var b=pawn.BotBrain;if(b is not{IsValid:true}||b.Handle==IntPtr.Zero){errors?.Add("NoBrain");return null;}return Marshal.ReadByte(b.Handle,ValveNativeOffsets.Reevaluate)!=0;}
        catch(Exception e){errors?.Add("Reevaluate:"+e.GetType().Name);return null;}
    }
    // A read-only byte of an ENTITY at a decoded offset (version-guarded): the zipline node's +0x946 (lane gate, n8 18:47).
    internal static int? EntityByte(CBaseEntity e,int offset,List<string>? errors=null)
    {
        if(Refusal is not null){errors?.Add("EntityByte:"+Refusal);return null;}
        try{if(e is not{IsValid:true}||e.Handle==IntPtr.Zero){errors?.Add("NoEntity");return null;}return Marshal.ReadByte(e.Handle,offset);}
        catch(Exception x){errors?.Add("EntityByte:"+x.GetType().Name);return null;}
    }
    // The three brain words alone (+0x1890 pending ability u16, +0x1880 last ability time float, +0x1898 reevaluate byte),
    // cheap enough for EVERY frame (n2 19:13). Raw values; null + error on failure.
    internal static (int? Pending,float? LastAbility,int? Reevaluate) BrainWords(CCitadelPlayerPawn pawn,List<string> errors)
    {
        if(Refusal is not null){errors.Add("BrainWords:"+Refusal);return (null,null,null);}
        try
        {
            var b=pawn.BotBrain;if(b is not{IsValid:true}||b.Handle==IntPtr.Zero){errors.Add("NoBrain");return (null,null,null);}
            return ((ushort)Marshal.ReadInt16(b.Handle,ValveNativeOffsets.PendingAbility),F(b.Handle,ValveNativeOffsets.LastAbilityTime),Marshal.ReadByte(b.Handle,ValveNativeOffsets.Reevaluate));
        }catch(Exception e){errors.Add("BrainWords:"+e.GetType().Name);return (null,null,null);}
    }
    internal static float? GameRulesFloat(int offset,List<string>? errors=null)=>GameRulesInt(offset,errors) is{} v?BitConverter.Int32BitsToSingle(v):null;
    internal static int? GameRulesByte(int offset,List<string>? errors=null)
    {
        if(Refusal is not null){errors?.Add("GameRulesByte:"+Refusal);return null;}
        try{var g=GameRules.Pointer;if(g==IntPtr.Zero){errors?.Add("NoGameRules");return null;}return Marshal.ReadByte(g,offset);}
        catch(Exception e){errors?.Add("GameRulesByte:"+e.GetType().Name);return null;}
    }
    internal static int? GameRulesInt(int offset,List<string>? errors=null)
    {
        if(Refusal is not null){errors?.Add("GameRulesInt:"+Refusal);return null;}
        try{var g=GameRules.Pointer;if(g==IntPtr.Zero){errors?.Add("NoGameRules");return null;}return Marshal.ReadInt32(g,offset);}
        catch(Exception e){errors?.Add("GameRulesInt:"+e.GetType().Name);return null;}
    }
    internal static System.Numerics.Vector3? ValveHome(int team,List<string> errors)
    {
        if(Refusal is not null){errors.Add(Refusal);return null;}
        try
        {
            if(ValveInputSelect.HomeOffset(team) is not{} off){errors.Add("HomeTeam");return null;}
            var g=GameRules.Pointer;if(g==IntPtr.Zero){errors.Add("NoGameRules");return null;}
            return new(F(g,off),F(g,off+4),F(g,off+8));
        }catch(Exception e){errors.Add("Home:"+e.GetType().Name);return null;}
    }
    // n8 20:31 CLOSURE: the team BASE POINT B_T (0xa1e7f0) = schema CCitadelGameRules.m_hTowerAmber (+0x100, team 2) /
    // m_hTowerSapphire (+0x104, team 3): that entity's position. Read through the citadel_gamerules proxy's m_pGameRules (the
    // existing path), version-guarded, read-only; an invalid entity or a non-finite position is refused and named.
    internal static System.Numerics.Vector3? ValveBase(int team,List<string> errors)
    {
        if(Refusal is not null){errors.Add(Refusal);return null;}
        try
        {
            if(Entities.ByDesignerName("citadel_gamerules").FirstOrDefault(e=>e is{IsValid:true})?.Schema is not Schema.CCitadelGameRulesProxy px||px.m_pGameRules is not{} gr){errors.Add("NoGameRules");return null;}
            var tower=team switch{2=>gr.m_hTowerAmber,3=>gr.m_hTowerSapphire,_=>null};
            if(team is not(2 or 3)){errors.Add("BaseTeam");return null;}
            var e=tower?.Entity;
            if(e is not{IsValid:true}){errors.Add("BaseEntityInvalid");return null;}
            var p=e.Position;
            if(!float.IsFinite(p.X)||!float.IsFinite(p.Y)||!float.IsFinite(p.Z)||MathF.Abs(p.X)>1e5f||MathF.Abs(p.Y)>1e5f){errors.Add("BasePositionImplausible");return null;}
            return p;
        }catch(Exception ex){errors.Add("Base:"+ex.GetType().Name);return null;}
    }
}
