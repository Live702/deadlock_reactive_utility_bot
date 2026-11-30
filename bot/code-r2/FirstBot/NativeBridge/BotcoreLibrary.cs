using System.Runtime.InteropServices;

namespace MetaBot.NativeBridge;

// One loaded botcore DLL: its resolved entry points and its lifetime. Disposing shuts the
// core down (if it was started) and unloads the DLL. Not thread-safe; use from the game
// thread only.
internal sealed unsafe class BotcoreLibrary : IDisposable
{
    private readonly delegate* unmanaged<uint> _getAbiVersion;
    private readonly delegate* unmanaged<BotcoreHostTable*, uint, int> _init;
    private readonly delegate* unmanaged<void> _shutdown;
    private readonly delegate* unmanaged<BotcoreFrame*, void> _frame;
    private readonly delegate* unmanaged<int, BotcoreUsercmd*, int> _usercmd;
    private nint _handle;

    private BotcoreLibrary(string path, nint handle)
    {
        Path = path;
        _handle = handle;
        _getAbiVersion = (delegate* unmanaged<uint>)Export("botcore_get_abi_version");
        _init = (delegate* unmanaged<BotcoreHostTable*, uint, int>)Export("botcore_init");
        _shutdown = (delegate* unmanaged<void>)Export("botcore_shutdown");
        _frame = (delegate* unmanaged<BotcoreFrame*, void>)Export("botcore_frame");
        _usercmd = (delegate* unmanaged<int, BotcoreUsercmd*, int>)Export("botcore_usercmd");
    }

    public string Path { get; }

    public bool Initialized { get; private set; }

    public bool Loaded => _handle != 0;

    // Loads the DLL and resolves every export. Throws if the file cannot be loaded or an
    // export is missing; the DLL is unloaded again in that case.
    public static BotcoreLibrary Load(string path)
    {
        BotcoreAbi.ValidateLayout();
        nint handle = NativeLibrary.Load(path);
        try
        {
            return new BotcoreLibrary(path, handle);
        }
        catch
        {
            NativeLibrary.Free(handle);
            throw;
        }
    }

    public uint AbiVersion
    {
        get
        {
            ThrowIfUnloaded();
            return _getAbiVersion();
        }
    }

    // Starts the core with the host table for ABI `abiVersion` (the host's version unless a
    // test deliberately passes another). Returns a BotcoreAbi status code.
    public int Init(in BotcoreHostTable table, uint abiVersion = BotcoreAbi.Version)
    {
        ThrowIfUnloaded();
        BotcoreHostTable copy = table;
        int status = _init(&copy, abiVersion);
        Initialized |= status == BotcoreAbi.Ok;
        return status;
    }

    public void Frame(in BotcoreFrame frame)
    {
        if (!Initialized)
            return;
        BotcoreFrame copy = frame;
        _frame(&copy);
    }

    // Returns true when the core wrote `cmd` and the host should apply it.
    public bool Usercmd(int slot, ref BotcoreUsercmd cmd)
    {
        if (!Initialized)
            return false;
        fixed (BotcoreUsercmd* pointer = &cmd)
            return _usercmd(slot, pointer) != 0;
    }

    public void Shutdown()
    {
        if (!Initialized)
            return;
        Initialized = false;
        _shutdown();
    }

    public void Dispose()
    {
        if (_handle == 0)
            return;
        Shutdown();
        NativeLibrary.Free(_handle);
        _handle = 0;
    }

    private nint Export(string name) => NativeLibrary.TryGetExport(_handle, name, out nint address)
        ? address
        : throw new EntryPointNotFoundException($"{Path} does not export {name}");

    private void ThrowIfUnloaded() => ObjectDisposedException.ThrowIf(_handle == 0, this);
}
