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
    internal static ValveNativeFields Read(CCitadelPlayerPawn pawn)
    {
        if(!_probeLogged){_probeLogged=true;EvidenceJournalWorker.EnqueueDiagnostic("N5_VERSION_PROBE",new{version=Version,refusal=Refusal,path=VersionProbe.Path,tried=VersionProbe.Tried,
            allowed=ValveNativeOffsets.AllowedServerVersions,scope="steam.inf lookup for the native-field version guard; no default version"});}
        if(Refusal is not null)return new(){ServerVersion=Version,Skipped=Refusal+"; tried: "+string.Join(" | ",VersionProbe.Tried)};
        var errors=new List<string>();
        System.Numerics.Vector3? target=null;int? pending=null;bool? reeval=null;float? lastAbility=null;ulong? held=null,pressed=null;
        try
        {
            var brain=pawn.BotBrain;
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
        int? laneObjective=null;float? lastLaneChange=null;int? workingLane=null,assignedLane=null;float? recentDamage=null,nextRoll=null;bool? unseenA=null,unseenB=null;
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
            }
            else errors.Add("NoPlayerBot");
        }catch(Exception e){errors.Add("PlayerBot:"+e.GetType().Name);laneObjective=null;lastLaneChange=null;workingLane=null;assignedLane=null;recentDamage=null;nextRoll=null;unseenA=null;unseenB=null;}
        // n7: the condition bitset by its SCHEMA field (CAI_BaseNPC.m_Conditions); the embedded struct's own address, read-only.
        uint[]? conditions=null;
        try
        {
            if(pawn.BotBrain is{IsValid:true} br&&br.Schema is Schema.CAI_BaseNPC npc&&npc.m_Conditions.Handle is var cb&&cb!=IntPtr.Zero)
            {var w=new uint[ValveNativeOffsets.ConditionWords];for(int i=0;i<w.Length;i++)w[i]=(uint)Marshal.ReadInt32(cb,4*i);conditions=w;}
            else errors.Add("NoConditions");
        }catch(Exception e){errors.Add("Conditions:"+e.GetType().Name);conditions=null;}
        // n7 (n8 18:02): the enemy memory through the SCHEMA pointer m_pEnemyServices; read-only, plausibility-checked.
        List<ValveMemoryRaw>? memory=null;float? grace=null,pickRange=null,repick=null;bool? dirty=null;bool rangeUnset=false;
        try
        {
            if(pawn.BotBrain is{IsValid:true} br2&&br2.Schema is Schema.CAI_BaseNPC npc2&&npc2.m_pEnemyServices is{} es&&es.Handle is var ep&&ep!=IntPtr.Zero)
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
                // n1 roadmap 7 (runs 154 / 155: 131 / 160 rows): brain +0x1710 reads EXACTLY -1 before the weapon range is set (spawn,
                // zipline / from-base schedules). That is an UNSET sentinel, not a bad read: the memory list is fine on those rows.
                // Fail-closed: no range (LOS Unknown, cause PickRangeUnset), and it is kept OUT of the read-error list.
                if(pickRange==-1f){pickRange=null;rangeUnset=true;}
                else if(!(pickRange is{} pr&&float.IsFinite(pr)&&pr>=0&&pr<100000)){errors.Add($"PickRange({pickRange})");pickRange=null;}
            }
            else errors.Add("NoEnemyServices");
        }catch(Exception e){errors.Add("Memory:"+e.GetType().Name);memory=null;grace=null;pickRange=null;}
        // n7 (n8 19:09): the SEEN list through the SCHEMA pointer m_pSenses; read-only, bounded, plausibility-checked.
        List<uint>? seen=null;float? lastLook=null;
        try
        {
            if(pawn.BotBrain is{IsValid:true} br3&&br3.Schema is Schema.CAI_BaseNPC npc3&&npc3.m_pSenses is{} sn&&sn.Handle is var sp&&sp!=IntPtr.Zero)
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
            HeldMask=held,PressedMask=pressed,ZiplineDamagedTime=damaged,ZiplineAttachState=attach,Conditions=conditions,EnemyMemory=memory,SeenGrace=grace,PickRange=pickRange,PickRangeUnset=rangeUnset,RepickDeadline=repick,EnemyChoiceDirty=dirty,SeenUnits=seen,TimeLastLook=lastLook,LaneObjective=laneObjective,LastLaneChangeTime=lastLaneChange,Errors=errors},GlobalVars.CurTime);
    }
    private static float F(IntPtr p,int off)=>BitConverter.Int32BitsToSingle(Marshal.ReadInt32(p,off));
    // EXACT inputs (N5_VALVE_REPLICA_EXACT_INPUTS): Valve's own home vector and base entity, read through the EXISTING
    // GameRules.Pointer accessor (n2 16:41: allowed only via that path), version-guarded, read-only. Null + error on failure.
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
    internal static System.Numerics.Vector3? ValveBase(int team,List<string> errors)
    {
        if(Refusal is not null){errors.Add(Refusal);return null;}
        try
        {
            if(ValveInputSelect.BaseHandleOffset(team) is not{} off){errors.Add("BaseTeam");return null;}
            var g=GameRules.Pointer;if(g==IntPtr.Zero){errors.Add("NoGameRules");return null;}
            uint h=(uint)Marshal.ReadInt32(g,off);
            var e=CBaseEntity.FromHandle(h);
            if(e is not{IsValid:true}){errors.Add("BaseEntityInvalid");return null;}
            return e.Position;
        }catch(Exception ex){errors.Add("Base:"+ex.GetType().Name);return null;}
    }
}
