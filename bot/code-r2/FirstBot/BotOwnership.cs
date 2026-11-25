internal static class BotOwnership
{
    private static readonly HashSet<uint> Handles = new();
    private static readonly HashSet<uint> Initialized = new();
    internal static void Register(uint handle,bool initialized=false)
    { Handles.Add(handle);if(initialized) Initialized.Add(handle); }
    internal static bool IsInitialized(uint handle) => Handles.Contains(handle) && Initialized.Contains(handle);
    internal static void MarkInitialized(uint handle) { if(Handles.Contains(handle)) Initialized.Add(handle); }
    internal static bool Contains(uint handle) => Handles.Contains(handle);
    internal static void Remove(uint handle) { Handles.Remove(handle);Initialized.Remove(handle);SoulActuator.Remove(handle); }
    internal static void Clear() { Handles.Clear();Initialized.Clear();SoulActuator.Clear(); }
    internal static uint[] Snapshot() => Handles.ToArray();
}
