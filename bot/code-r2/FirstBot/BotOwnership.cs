internal static class BotOwnership
{
    private static readonly HashSet<uint> Handles = new();
    internal static void Register(uint handle) => Handles.Add(handle);
    internal static bool Contains(uint handle) => Handles.Contains(handle);
    internal static void Remove(uint handle) { Handles.Remove(handle); SoulActuator.Remove(handle); }
    internal static void Clear() { Handles.Clear(); SoulActuator.Clear(); }
    internal static uint[] Snapshot() => Handles.ToArray();
}
