using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;

// Headless adaptation of the source-checked FirstBot exercise. This is a probe,
// not a claim that the gameplay policy or server compatibility has passed.
public sealed class FirstBot : DeadworksPluginBase
{
    public override string Name => "FirstBot";
    private sealed class Motion
    {
        public required Vector3 Goal;
        public required Vector3 Start;
        public NavPathFollower? Follower;
        public required string Mode;
        public bool Ordered;
        public bool Arrived;
        public bool Stalled;
        public long Commands;
        public long Applied;
        public float BestDistance;
        public float LastProgress;
        public bool? FirstApply;
        public bool Ready;
    }
    private readonly Dictionary<uint, Motion> _owned = new();
    private readonly HashSet<uint> _initialized = new();
    private bool? _previousAi;
    private float _nextReport;
    private float _nextAttempt;
    private int _attempts;
    private bool _autostartDone;
    private float? _runStarted;
    private bool _quitRequested;

    private static object Point(Vector3 p) => new { x = p.X, y = p.Y, z = p.Z };
    private static void Log(string kind, object data) =>
        Console.WriteLine("N5_PROBE " + JsonSerializer.Serialize(new { kind, time = GlobalVars.CurTime, data }));

    public override void OnLoad(bool isReload) =>
        Log("load", new { candidate = "firstbot-headless-1", framework = "v0.6.5", isReload,
            autostart = Environment.GetEnvironmentVariable("N5_PROBE_AUTOSTART") == "1" });

    [Command("probe_bots", Description = "Headless movement probe: both|path|brain")]
    public void Add(Caller caller, string mode = "both")
    {
        if (mode is not ("both" or "path" or "brain")) throw new CommandException("Use both, path or brain.");
        Log("trigger", new { source = caller.Player == null ? "server-console" : "player-console", mode });
        if (!TryAdd(mode)) caller.Reply("Probe refused; inspect N5_PROBE refusal log.");
    }

    private bool TryAdd(string mode)
    {
        if (!GameRules.IsValid) { Log("refused", new { reason = "game-rules-unready" }); return false; }
        // Resolve an actual map entity each attempt; never infer an origin from zero coordinates.
        var origins = Entities.All.Where(e => e.IsValid &&
            (e.DesignerName.Contains("spawn", StringComparison.OrdinalIgnoreCase) ||
             e.Classname.Contains("Spawn", StringComparison.OrdinalIgnoreCase)))
            .Select(e => e.DesignerName).Distinct()
            .SelectMany(Entities.ByDesignerName)
            .Where(e => e.IsValid).OrderBy(e => e.EntityHandle).ToList();
        foreach (var origin in origins)
        {
            var start = Nav.GetNearestPoint(origin.Position);
            if (start == null) continue;
            var goal = Nav.GetRandomPoint(start.Value, minDistance: 300f, maxDistance: 700f);
            if (goal == null || Vector3.Distance(start.Value, goal.Value) < 250f) continue;
            var path = Nav.FindPath(start.Value, goal.Value, hull: 0, allowPartial: false);
            if (path == null || Vector3.Distance(path.End, goal.Value) > 40f) continue;
            Log("origin", new { origin.DesignerName, origin.Classname, origin.Name,
                entityPosition = Point(origin.Position), snapped = Point(start.Value),
                goal = Point(goal.Value), routeLength = path.Length });
            _previousAi ??= Bots.AiEnabled;
            if (!Bots.SetAiEnabled(false)) { Log("refused", new { reason = "ai-switch-unavailable" }); return false; }
            var modes = mode == "both" ? new[] { "path", "brain" } : new[] { mode };
            bool success = true;
            foreach (var selected in modes)
            {
                if (_owned.Values.Any(m => m.Mode == selected)) continue;
                var bot = Bots.Add(Heroes.Inferno, team: 2, position: start.Value,
                    difficulty: BotDifficulty.Easy, assignLane: false);
                if (bot == null) { Log("refused", new { reason = "bot-add-null", mode = selected }); success = false; continue; }
                _owned[bot.EntityHandle] = new Motion {
                    Start = start.Value, Goal = goal.Value, Mode = selected,
                    Follower = selected == "path" ? new NavPathFollower(path, arriveRadius: 40f) : null,
                    BestDistance = Vector3.Distance(start.Value, goal.Value), LastProgress = GlobalVars.CurTime,
                    Ready = _initialized.Contains(bot.EntityHandle)
                };
                Log("added", new { handle = bot.EntityHandle, mode = selected, start = Point(start.Value), goal = Point(goal.Value) });
            }
            return success;
        }
        Log("refused", new { reason = "no-map-spawn-with-complete-nav-route", spawnCandidates = origins.Count });
        return false;
    }

    public override void OnProcessUsercmds(ProcessUsercmdsEvent e)
    {
        if (e.Paused) return;
        var pawn = e.Controller?.GetHeroPawn();
        if (pawn == null || !pawn.IsValid || pawn.Health <= 0 ||
            !_owned.TryGetValue(pawn.EntityHandle, out var state) || !state.Ready) return;
        // Clear held movement on arrival. Never alter commands for unowned handles.
        foreach (var cmd in e.Usercmds)
        {
            state.Commands++;
            if (state.Arrived || state.Stalled)
            {
                Bots.SetMoveInput(cmd, pawn, pawn.Position, lookAt: state.Goal);
                continue;
            }
            if (state.Mode == "brain")
            {
                var brain = pawn.BotBrain;
                if (brain == null) continue;
                if (!state.Ordered)
                {
                    brain.MoveTo(state.Goal, run: true, tolerance: 40f);
                    state.Ordered = true;
                    Log("move-request", new { handle = pawn.EntityHandle, mode = state.Mode });
                }
                bool applied = brain.ApplyMovement(cmd, lookAt: state.Goal);
                if (state.FirstApply == null)
                {
                    state.FirstApply = applied;
                    Log("first-apply", new { handle = pawn.EntityHandle, applied });
                }
                if (applied) state.Applied++;
            }
            else if (state.Follower is { } follower)
            {
                var next = follower.Update(pawn.Position);
                Bots.SetMoveInput(cmd, pawn, next ?? pawn.Position, lookAt: state.Goal,
                    jump: next != null && follower.ShouldJump(pawn.Position));
                if (next != null) state.Applied++;
            }
        }
    }

    public override void OnGameFrame(bool simulating, bool firstTick, bool lastTick)
    {
        if (!simulating) return;
        _runStarted ??= GlobalVars.CurTime;
        if (!_quitRequested && float.TryParse(Environment.GetEnvironmentVariable("N5_RUN_SECONDS"),
            System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture,
            out var duration) && float.IsFinite(duration) && duration >= 10f &&
            GlobalVars.CurTime - _runStarted >= duration)
        {
            _quitRequested = true;
            Log("run-ended", new { duration, reason = "operator-requested-bounded-probe" });
            Server.ExecuteCommand("quit");
        }
        if (!_autostartDone && Environment.GetEnvironmentVariable("N5_PROBE_AUTOSTART") == "1" &&
            GameRules.IsValid && GlobalVars.CurTime >= _nextAttempt)
        {
            _nextAttempt = GlobalVars.CurTime + 5f;
            Log("trigger", new { source = "autostart", attempt = ++_attempts });
            _autostartDone = TryAdd("both") || _attempts >= 12;
        }
        if (GlobalVars.CurTime < _nextReport) return;
        _nextReport = GlobalVars.CurTime + 1f;
        foreach (var id in _owned.Keys.ToArray())
        {
            var pawn = CBaseEntity.FromHandle<CCitadelPlayerPawn>(id);
            if (pawn == null || !pawn.IsValid) { Log("removed", new { handle = id }); _owned.Remove(id); continue; }
            var state = _owned[id];
            float distance = Vector3.Distance(pawn.Position, state.Goal);
            float moved = Vector3.Distance(pawn.Position, state.Start);
            if (distance < state.BestDistance - 5f) { state.BestDistance = distance; state.LastProgress = GlobalVars.CurTime; }
            Log("sample", new { handle = id, mode = state.Mode, position = Point(pawn.Position), distance,
                moved, pawn.Health, commands = state.Commands, applied = state.Applied });
            if (state.Ready && !state.Arrived && !state.Stalled)
            {
                if (distance <= 55f && moved >= 195f)
                {
                    state.Arrived = true;
                    Log("arrival", new { handle = id, mode = state.Mode, distance, moved });
                }
                else if (GlobalVars.CurTime - state.LastProgress >= 5f)
                {
                    state.Stalled = true;
                    Log("stall", new { handle = id, mode = state.Mode, distance, moved, commands = state.Commands });
                }
            }
        }
    }

    public override void OnEntityDeleted(EntityDeletedEvent e)
    {
        _owned.Remove(e.Entity.EntityHandle);
        _initialized.Remove(e.Entity.EntityHandle);
    }
    public override void OnPawnHeroInitialized(CCitadelPlayerPawn pawn)
    {
        _initialized.Add(pawn.EntityHandle);
        if (!_owned.TryGetValue(pawn.EntityHandle, out var state)) return;
        state.Ready = true;
        state.LastProgress = GlobalVars.CurTime;
        Log("hero-ready", new { handle = pawn.EntityHandle, mode = state.Mode });
    }
    public override void OnStartupServer()
    {
        _owned.Clear(); _initialized.Clear(); _previousAi = null; _nextReport = 0; _nextAttempt = 0; _attempts = 0; _autostartDone = false;
        _runStarted = null; _quitRequested = false;
    }
    [Command("probe_clear", Description = "Remove owned probe bots and restore AI")]
    public void Clear(Caller caller) { Cleanup(); caller.Reply("Probe bots removed."); }
    private void Cleanup()
    {
        foreach (var id in _owned.Keys.ToArray())
        {
            var controller = CBaseEntity.FromHandle<CCitadelPlayerPawn>(id)?.Controller;
            if (controller != null) Server.Kick(controller.Slot);
        }
        _owned.Clear();
        if (_previousAi is { } previous) Bots.SetAiEnabled(previous);
        _previousAi = null;
    }
    public override void OnUnload() => Cleanup();
}
