using System.Numerics;
using System.Runtime.InteropServices;
using DeadworksManaged.Api;
using Bot.Utility.ValveReplica;

// N1_VALVE_AIM_OBSERVE (default OFF; needs N5_NATIVE_BRAIN_OBSERVE=1). Read-only aim geometry of Valve's own bot aim, for
// a pure-Valve benchmark that can be compared with the native bridge's N1_NATIVE_AIM rows (run 184). Per observed bot it
// READS Valve's aim output in the brain (AimUpdate writes pitch/yaw/roll at +0x17a8/+0x17ac/+0x17b0 and the handle it
// aimed at at +0x176c; spec 2026.11.30-12.20_effort_bot-system-docs/native-bridge/aim-routine-6883.md section 1.3), the
// pawn's eye angles and eye position, Valve's current enemy and that entity's origin and eye. It writes nothing to native
// memory, hooks nothing and issues no command. Offsets are read only on the builds the native-field guard allows
// (NativeFieldReader.Refusal, 6882 and 6883). Two outputs: a valveAim object on every think row, and a compact
// N1_VALVE_AIM_OBSERVE row per bot at most every 0.25 s of game time, so the sample is uniform in time.
internal static class ValveAimObserve
{
    internal static readonly bool Enabled = Environment.GetEnvironmentVariable("N1_VALVE_AIM_OBSERVE") == "1";
    internal const float SampleInterval = 0.25f;

    // Brain offsets, CCitadelPlayerBotNPCBrain on 6882/6883 (aim spec section 1.3 and 2.1).
    private const int ViewPitch = 0x17a8;     // AimUpdate output, copied into the usercmd by the command builder 0x8092c0
    private const int ViewYaw = 0x17ac;
    private const int ViewRoll = 0x17b0;
    private const int TrackedPitch = 0x17b4;  // AimUpdate row 9
    private const int AimedHandle = 0x176c;   // AimUpdate row 4: the handle it aimed at, 0xffffffff with no target
    private const int AimSuppressed = 0x17b8; // AimUpdate row 1: nonzero returns at once
    private const int HeldButtons = 0x1730;   // bit 0 = Attack held this tick (AimUpdate row 10b: per-shot error)
    private const uint NoHandle = 0xffffffff;

    private static readonly Dictionary<uint, float> LastSample = new();

    internal static object? Read(CCitadelPlayerPawn pawn, uint? enemy)
    {
        var errors = new List<string>();
        float[]? view = null;
        float? trackedPitch = null;
        uint? aimed = null;
        int? suppressed = null;
        int? held = null;
        if (NativeFieldReader.Refusal is { } refusal)
            errors.Add(refusal);
        else
        {
            try
            {
                if (pawn.BotBrain is not { IsValid: true } brain || brain.Handle == IntPtr.Zero)
                    errors.Add("NoBrain");
                else
                {
                    IntPtr b = brain.Handle;
                    view = [F(b, ViewPitch), F(b, ViewYaw), F(b, ViewRoll)];
                    trackedPitch = F(b, TrackedPitch);
                    aimed = (uint)Marshal.ReadInt32(b, AimedHandle);
                    suppressed = Marshal.ReadByte(b, AimSuppressed);
                    held = Marshal.ReadInt32(b, HeldButtons);
                }
            }
            catch (Exception e)
            {
                errors.Add("Read:" + e.GetType().Name);
            }
        }

        var (enemyOrigin, enemyEye, enemyIsHero) = Entity(enemy);
        Vector3? aimedOrigin = null;
        Vector3? aimedEye = null;
        if (aimed is { } a && a != NoHandle && a != enemy)
            (aimedOrigin, aimedEye, _) = Entity(a);
        Vector3 eye = pawn.EyePosition;
        Vector3 eyeAngles = pawn.EyeAngles;
        return new
        {
            valveView = view,
            trackedPitch,
            aimedTarget = aimed,
            aimedIsEnemy = aimed is { } at && enemy is { } en ? at == en : (bool?)null,
            aimSuppressed = suppressed,
            attackHeld = held is { } h ? (h & 1) != 0 : (bool?)null,
            eyeAngles = P(eyeAngles),
            eye = P(eye),
            enemy,
            enemyIsHero,
            enemyOrigin = P(enemyOrigin),
            enemyEye = P(enemyEye),
            aimedOrigin = P(aimedOrigin),
            aimedEye = P(aimedEye),
            errors = errors.Count > 0 ? errors : null,
            source = "brain +0x17a8/+0x17ac/+0x17b0 view, +0x17b4 tracked pitch, +0x176c aimed handle, +0x17b8 suppressed, +0x1730 bit0 attack (read-only, version-guarded)",
        };
    }

    // One compact row per bot at most every SampleInterval of game time.
    internal static void Sample(uint handle, int tick)
    {
        float now = GlobalVars.CurTime;
        if (LastSample.TryGetValue(handle, out float last) && now - last < SampleInterval && now >= last)
            return;
        LastSample[handle] = now;
        var pawn = CBaseEntity.FromHandle<CCitadelPlayerPawn>(handle);
        if (pawn is not { IsValid: true } || !pawn.IsAlive)
            return;
        uint? enemy = pawn.BotBrain is { IsValid: true } brain ? brain.Enemy?.EntityHandle : null;
        EvidenceJournalWorker.EnqueueDiagnostic("N1_VALVE_AIM_OBSERVE", new
        {
            actor = handle,
            team = (int)pawn.TeamNum,
            tick,
            time = now,
            aim = Read(pawn, enemy),
            observeOnly = true,
            commands = 0,
        });
    }

    private static (Vector3? Origin, Vector3? Eye, bool? IsHero) Entity(uint? handle)
    {
        if (handle is not { } h || h == NoHandle)
            return (null, null, null);
        try
        {
            if (CBaseEntity.FromHandle<CCitadelPlayerPawn>(h) is { IsValid: true } hero)
                return (hero.Position, hero.EyePosition, true);
            if (CBaseEntity.FromHandle(h) is { IsValid: true } entity)
                return (entity.Position, null, false);
        }
        catch (Exception)
        {
        }
        return (null, null, null);
    }

    private static float F(IntPtr p, int offset) => BitConverter.Int32BitsToSingle(Marshal.ReadInt32(p, offset));

    private static float[]? P(Vector3? v) => v is { } p ? [p.X, p.Y, p.Z] : null;
}
