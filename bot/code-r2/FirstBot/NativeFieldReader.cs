using System.Runtime.InteropServices;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using Bot.Utility.ValveReplica;
// READ-ONLY native field reads for the observer (n8 16:41; n1 re-rule, n2 16:41 conditions 1-4). Only Marshal.Read* on the
// brain's own native pointer at the offsets in ValveNativeOffsets, and schema reads on the zipline ability. No writes.
internal static class NativeFieldReader
{
    private static readonly int? Version=ReadVersion();
    internal static int? ServerVersion=>Version;   // the game build the decode is guarded to (row contract: replicaGameBuild)
    internal static readonly string? Refusal=ValveVersionGuard.Refusal(Version);
    private static int? ReadVersion()
    {
        try
        {
            var dir=new DirectoryInfo(Path.GetDirectoryName(typeof(NativeFieldReader).Assembly.Location)??AppContext.BaseDirectory);
            for(int i=0;i<8&&dir!=null;i++,dir=dir.Parent)
            {var f=Path.Combine(dir.FullName,"citadel","steam.inf");if(File.Exists(f))return ValveVersionGuard.ParseServerVersion(File.ReadAllText(f));}
        }catch{}
        return null;
    }
    internal static ValveNativeFields Read(CCitadelPlayerPawn pawn)
    {
        if(Refusal is not null)return new(){ServerVersion=Version,Skipped=Refusal};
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
        float? damaged=null;int? attach=null;
        try
        {
            var z=pawn.AbilityComponent?.GetAbilityBySlot((EAbilitySlot)9);
            if(z is{IsValid:true}&&z.Schema is Schema.CCitadel_Ability_ZipLine zip){damaged=GlobalVars.CurTime-zip.m_flDamagedTime.Elapsed;attach=(int)zip.m_eAttachState;}
            else errors.Add("NoZiplineAbility");
        }catch(Exception e){errors.Add("Zipline:"+e.GetType().Name);damaged=null;attach=null;}
        return new(){ServerVersion=Version,TargetSlot=target,PendingAbility=pending,Reevaluate=reeval,LastAbilityTime=lastAbility,
            HeldMask=held,PressedMask=pressed,ZiplineDamagedTime=damaged,ZiplineAttachState=attach,Errors=errors};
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
