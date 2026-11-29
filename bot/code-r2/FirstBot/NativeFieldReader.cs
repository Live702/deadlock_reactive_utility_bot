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
        int? laneObjective=null;float? lastLaneChange=null;int? takeover=null;float? takeoverTime=null;int? g4ac0=null,g4aa8=null,g4948=null,workLane=null;long? g4be0=null;uint? g4940=null,orb=null;
        // n8 17:28: the "C+0x..." lane fields live on the CCitadelPlayerBot object at pawn.m_pBot (schema 0x1f00), NOT on the
        // controller (run 150 read garbage there). Reached through the existing schema field; read-only.
        try
        {
            var bot=(pawn.Schema as Schema.CCitadelPlayerPawn)?.m_pBot;
            if(bot is{IsValid:true}&&bot.Handle is var bp&&bp!=IntPtr.Zero)
            {laneObjective=Marshal.ReadInt32(bp,ValveNativeOffsets.BotLaneObjective);lastLaneChange=F(bp,ValveNativeOffsets.BotLastLaneChange);
             takeover=Marshal.ReadByte(bp,ValveNativeOffsets.BotTakeover);takeoverTime=F(bp,ValveNativeOffsets.BotTakeoverTime);
             workLane=Marshal.ReadInt32(bp,ValveNativeOffsets.BotWorkingLane);orb=(uint)Marshal.ReadInt32(bp,ValveNativeOffsets.BotOrbTarget);
             g4ac0=Marshal.ReadInt32(bp,ValveNativeOffsets.BotGate4ac0);g4aa8=Marshal.ReadInt32(bp,ValveNativeOffsets.BotGate4aa8);g4be0=Marshal.ReadInt64(bp,ValveNativeOffsets.BotGate4be0);
             g4940=(uint)Marshal.ReadInt32(bp,ValveNativeOffsets.BotGate4940);g4948=Marshal.ReadInt32(bp,ValveNativeOffsets.BotGate4948);}
            else errors.Add("NoPlayerBot");
        }catch(Exception e){errors.Add("PlayerBot:"+e.GetType().Name);laneObjective=null;lastLaneChange=null;takeover=null;takeoverTime=null;g4ac0=null;g4aa8=null;g4be0=null;g4940=null;g4948=null;workLane=null;orb=null;}
        float? damaged=null;int? attach=null;
        try
        {
            var z=pawn.AbilityComponent?.GetAbilityBySlot((EAbilitySlot)9);
            if(z is{IsValid:true}&&z.Schema is Schema.CCitadel_Ability_ZipLine zip){damaged=GlobalVars.CurTime-zip.m_flDamagedTime.Elapsed;attach=(int)zip.m_eAttachState;}
            else errors.Add("NoZiplineAbility");
        }catch(Exception e){errors.Add("Zipline:"+e.GetType().Name);damaged=null;attach=null;}
        // n2 17:29: every raw value passes the plausibility test; a wrong-object read is dropped and named in Errors (loudly).
        return ValveNativePlausibility.Check(new(){ServerVersion=Version,TargetSlot=target,PendingAbility=pending,Reevaluate=reeval,LastAbilityTime=lastAbility,
            HeldMask=held,PressedMask=pressed,ZiplineDamagedTime=damaged,ZiplineAttachState=attach,LaneObjective=laneObjective,OrbTargetHandle=orb,LastLaneChangeTime=lastLaneChange,TakeoverByte=takeover,TakeoverTime=takeoverTime,Gate4ac0=g4ac0,Gate4aa8=g4aa8,Gate4be0=g4be0,Gate4940=g4940,Gate4948=g4948,WorkingLane=workLane,Errors=errors},GlobalVars.CurTime);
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
