using DeadworksManaged.Api;
internal static class BotOwnership
{
    private static readonly HashSet<uint> Handles = new();
    private static readonly HashSet<uint> Initialized = new();
    private static readonly Dictionary<uint,BotDifficulty?> Difficulties=new();
    internal static void Register(uint handle,bool initialized=false,BotDifficulty? difficulty=null)
    { Handles.Add(handle);Difficulties[handle]=difficulty;if(initialized) Initialized.Add(handle); }
    internal static BotDifficulty? DifficultyAtCreation(uint handle)=>Difficulties.GetValueOrDefault(handle);
    internal static bool IsInitialized(uint handle) => Handles.Contains(handle) && Initialized.Contains(handle);
    internal static void MarkInitialized(uint handle) { if(Handles.Contains(handle)) Initialized.Add(handle); }
    internal static bool Contains(uint handle) => Handles.Contains(handle);
    internal static void Remove(uint handle) { OpponentFixtureController.Remove(handle);Handles.Remove(handle);Initialized.Remove(handle);Difficulties.Remove(handle);SoulActuator.Remove(handle);CombatController.Remove(handle);LaningController.Remove(handle);PhaseController.Remove(handle);EngagementObserver.Remove(handle);ProactiveExitObserver.Remove(handle);RuneObserver.RemoveOwned(handle); }
    internal static void Clear() { OpponentFixtureController.Clear();Handles.Clear();Initialized.Clear();Difficulties.Clear();SoulActuator.Clear();CombatController.Clear();LaningController.Clear();PhaseController.ClearHeroes();EngagementObserver.ClearActors();ProactiveExitObserver.ClearActors();RuneObserver.RemoveAllOwned(); }
    internal static uint[] Snapshot() => Handles.ToArray();
}
