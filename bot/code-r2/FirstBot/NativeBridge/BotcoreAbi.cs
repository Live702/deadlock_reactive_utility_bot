using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MetaBot.NativeBridge;

// Managed mirror of native/botcore/include/botcore_abi.h. Layouts are pinned by
// BotcoreAbi.ValidateLayout and by the static_asserts in native/botcore/src/exports.cpp;
// both must change together with BOTCORE_ABI_VERSION.

[StructLayout(LayoutKind.Sequential)]
internal struct BotcoreVec3
{
    public float X;
    public float Y;
    public float Z;

    public BotcoreVec3(Vector3 value) => (X, Y, Z) = (value.X, value.Y, value.Z);

    public readonly Vector3 ToVector3() => new(X, Y, Z);
}

[StructLayout(LayoutKind.Sequential)]
internal struct BotcoreBotState
{
    public int Slot;
    public uint PawnHandle;
    public int Team;
    public uint Flags;
    public int Lane;
    public BotcoreVec3 Position;
    public BotcoreVec3 EyePosition;
    public BotcoreVec3 EyeAngles;
    public BotcoreVec3 Goal;
}

[StructLayout(LayoutKind.Sequential)]
internal struct BotcoreHero
{
    public uint Handle;
    public int Team;
    public BotcoreVec3 Position;
    public BotcoreVec3 EyePosition;
    public uint Flags;
}

[StructLayout(LayoutKind.Sequential)]
internal struct BotcoreFrame
{
    public uint StructSize;
    public int Tick;
    public float CurTime;
    public float FrameTime;
    public uint Flags;
}

[StructLayout(LayoutKind.Sequential)]
internal struct BotcoreUsercmd
{
    public uint StructSize;
    public float ForwardMove;
    public float LeftMove;
    public BotcoreVec3 ViewAngles;
    public ulong ButtonState1;
    public ulong ButtonState2;
    public ulong ButtonState3;
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct BotcoreHostTable
{
    public uint StructSize;
    public uint ConfigFlags;
    public BotcoreVec3 TestGoal;
    public uint Reserved;
    public delegate* unmanaged<int, byte*, void> Log;
    public delegate* unmanaged<BotcoreBotState*, int, int> GetOwnedBots;
    public delegate* unmanaged<int, BotcoreVec3*, BotcoreVec3*, BotcoreVec3*, int, float*, int> FindPath;
    public delegate* unmanaged<int, BotcoreVec3*, int, float, int> MoveTo;
    public delegate* unmanaged<int, int> Stop;
    public delegate* unmanaged<int, byte*, int, int> GetSchedule;
    public delegate* unmanaged<int, BotcoreVec3*, BotcoreUsercmd*, int> ApplyMovement;
    public delegate* unmanaged<byte*, byte*, void> EmitReceipt;
    public delegate* unmanaged<BotcoreHero*, int, int> GetHeroes;
    public delegate* unmanaged<int, void**, void**, int> GetNativeObjects;
    public delegate* unmanaged<int, uint, int> SetEnemy;
    public delegate* unmanaged<uint, BotcoreVec3*, int> GetEntityPosition;
}

internal static class BotcoreAbi
{
    public const uint Version = 4;

    public const int Ok = 0;
    public const int ErrorAbiVersion = -1;
    public const int ErrorHostTable = -2;
    public const int ErrorAlreadyInitialized = -3;
    public const int ErrorInternal = -4;

    public const int LogInfo = 0;
    public const int LogWarning = 1;
    public const int LogError = 2;

    public const uint BotAlive = 0x1;
    public const uint BotHasBrain = 0x2;
    public const uint BotHasGoal = 0x4;

    public const uint HeroAlive = 0x1;

    public const uint NoHandle = 0xFFFFFFFF;

    public const uint FrameSimulating = 0x1;
    public const uint FrameFirstTick = 0x2;
    public const uint FrameLastTick = 0x4;

    public const uint ConfigMoveToTestGoal = 0x1;
    public const uint ConfigNativeAim = 0x2;
    public const uint ConfigGoalsFromHost = 0x4;
    public const uint ConfigAimReconstructCompare = 0x8;
    public const uint ConfigAimReconstructDrive = 0x10;
    public const uint ConfigAimReconstructObserve = 0x20;
    public const uint ConfigAimReconstructDrawCapture = 0x40;

    public const int ApplyNotInUsercmd = -1;

    public static string DescribeStatus(int status) => status switch
    {
        Ok => "ok",
        ErrorAbiVersion => "ABI version mismatch",
        ErrorHostTable => "host table rejected",
        ErrorAlreadyInitialized => "already initialized",
        ErrorInternal => "internal error",
        _ => $"unknown status {status}",
    };

    // Throws when a managed mirror no longer matches the native layout.
    public static unsafe void ValidateLayout()
    {
        Expect(sizeof(BotcoreVec3), 12, nameof(BotcoreVec3));
        Expect(sizeof(BotcoreBotState), 68, nameof(BotcoreBotState));
        Expect(sizeof(BotcoreHero), 36, nameof(BotcoreHero));
        Expect(sizeof(BotcoreFrame), 20, nameof(BotcoreFrame));
        Expect(sizeof(BotcoreUsercmd), 48, nameof(BotcoreUsercmd));
        Expect(sizeof(BotcoreHostTable), 120, nameof(BotcoreHostTable));
        BotcoreUsercmd cmd = default;
        Expect((int)((byte*)&cmd.ButtonState1 - (byte*)&cmd), 24, "BotcoreUsercmd.ButtonState1");
        BotcoreHostTable table = default;
        Expect((int)((byte*)&table.Log - (byte*)&table), 24, "BotcoreHostTable.Log");
        Expect((int)((byte*)&table.ApplyMovement - (byte*)&table), 72, "BotcoreHostTable.ApplyMovement");
        Expect((int)((byte*)&table.EmitReceipt - (byte*)&table), 80, "BotcoreHostTable.EmitReceipt");
        Expect((int)((byte*)&table.SetEnemy - (byte*)&table), 104, "BotcoreHostTable.SetEnemy");
        BotcoreBotState bot = default;
        Expect((int)((byte*)&bot.Goal - (byte*)&bot), 56, "BotcoreBotState.Goal");
        Expect((int)((byte*)&table.GetEntityPosition - (byte*)&table), 112, "BotcoreHostTable.GetEntityPosition");

        static void Expect(int actual, int expected, string what)
        {
            if (actual != expected)
                throw new InvalidOperationException($"botcore ABI layout drift: {what} is {actual}, native expects {expected}");
        }
    }

    public static BotcoreUsercmd NewUsercmd() => new() { StructSize = (uint)Unsafe.SizeOf<BotcoreUsercmd>() };

    public static BotcoreFrame NewFrame(int tick, float curTime, float frameTime, uint flags) => new()
    {
        StructSize = (uint)Unsafe.SizeOf<BotcoreFrame>(),
        Tick = tick,
        CurTime = curTime,
        FrameTime = frameTime,
        Flags = flags,
    };
}
