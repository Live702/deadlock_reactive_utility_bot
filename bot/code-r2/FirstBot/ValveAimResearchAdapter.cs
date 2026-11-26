using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;

// Explicitly called research support only: no hooks, settings, entity discovery or native RVA calls.
public sealed class ValveAimResearchAdapter
{
    private readonly Dictionary<uint, (uint Brain, uint? Enemy)> previous = new();
    public sealed record TargetReceipt(string Status, int Tick, float Time, uint Pawn, uint? Brain,
        uint? Chosen, uint? EnemyBefore, uint? EnemyAfter, bool? DisagreesBefore,
        bool? DisagreesAfter, bool? EnemyChangedBetweenSamples, bool SetEnemyIssued,
        float? EnemyChangedTime, string EnemyChangedTimeStatus);
    public sealed record CommandReceipt(string Status, float? NativeYaw, ulong? ButtonsBefore1,
        ulong? ButtonsBefore2, ulong? ButtonsBefore3, ulong? ButtonsAfter1, ulong? ButtonsAfter2,
        ulong? ButtonsAfter3, bool MovementAxesWritten);

    // Caller supplies its own current admitted choice. Null means explicitly no chosen target.
    // A disagreement is observed before correcting it; it is not proof who changed the enemy.
    public TargetReceipt TickTarget(CCitadelPlayerPawn pawn, CBaseEntity? chosen)
    {
        int tick = GlobalVars.TickCount; float time = GlobalVars.CurTime;
        uint? brainHandle = null, before = null, after = null;
        uint? choice = chosen?.EntityHandle;
        bool? disagreement = null, changedBetween = null;
        bool issued = false;
        if (!pawn.IsValid || !pawn.IsAlive) return Unknown("invalid or dead pawn");
        var brain = pawn.BotBrain;
        if (brain is not { IsValid: true }) return Unknown("brain unavailable");
        brainHandle = brain.EntityHandle;
        Schema.CAI_EnemyServices? services;
        try { services = (brain.Schema as Schema.CAI_BaseNPC)?.m_pEnemyServices; }
        catch (Exception error) { return Unknown("enemy-services " + error.GetType().Name); }
        if (services is null) return Unknown("enemy-services unavailable; no setter issued");
        before = brain.Enemy?.EntityHandle;
        if (previous.TryGetValue(pawn.EntityHandle, out var last) && last.Brain == brain.EntityHandle)
            changedBetween = last.Enemy != before;
        if (chosen is { IsValid: false }) return Unknown("chosen entity invalid; no setter issued");
        disagreement = before != choice;
        if (disagreement == true)
        {
            brain.SetEnemy(chosen);
            issued = true;
        }
        after = brain.Enemy?.EntityHandle;
        previous[pawn.EntityHandle] = (brain.EntityHandle, after);
        float? changedTime = null; string changedStatus = "UNKNOWN: enemy-services/schema unavailable";
        try
        {
            float value = (float)services.m_flTimeEnemyChanged;
            if (float.IsFinite(value)) { changedTime = value; changedStatus = "KNOWN"; }
            else changedStatus = "UNKNOWN: nonfinite enemy-change time";
        }
        catch (Exception error) { changedStatus = "UNKNOWN: " + error.GetType().Name; }
        return new("KNOWN", tick, time, pawn.EntityHandle, brainHandle, choice, before, after,
            disagreement, after != choice, changedBetween, issued, changedTime, changedStatus);

        TargetReceipt Unknown(string reason) => new("UNKNOWN: " + reason, tick, time,
            pawn.EntityHandle, brainHandle, choice, before, after, disagreement, null,
            changedBetween, issued, null, "UNKNOWN: not read");
    }

    public void Forget(uint pawnHandle) => previous.Remove(pawnHandle);

    // AI-on Valve executor: request only our goal through the existing bound method.
    // Caller chooses re-order cadence. REQUESTED is not arrival, acceptance or adherence.
    public static string RequestValveMove(CCitadelPlayerPawn pawn, Vector3 goal,
        bool run = true, float tolerance = 0)
    {
        if (!pawn.IsValid || !pawn.IsAlive || !Finite(goal) || !float.IsFinite(tolerance) || tolerance < 0)
            return "UNKNOWN: invalid pawn/goal/tolerance; no MoveTo issued";
        var brain = pawn.BotBrain;
        if (brain is not { IsValid: true }) return "UNKNOWN: brain unavailable; no MoveTo issued";
        brain.MoveTo(goal, run, tolerance);
        return "REQUESTED: MoveTo; completion/adherence unobserved";
    }

    // Null ourWorldMove means Valve executor: preserve native axes. Vector2.Zero means OUR stop.
    // For our executor, magnitude below1 is analog throttle; larger vectors are normalized.
    // Native view is never created or written, and no attack bit is synthesized.
    public static CommandReceipt ComposeNative(CCitadelUserCmdPB command, Vector2? ourWorldMove)
    {
        var native = command.Base;
        if (native is null)
            return new("UNKNOWN: native command base absent", null, null, null, null, null, null, null, false);
        var view = native.Viewangles;
        float? yaw = view is not null && float.IsFinite(view.Y) ? view.Y : null;
        var buttons = native.ButtonsPb;
        ulong? b1 = buttons?.Buttonstate1, b2 = buttons?.Buttonstate2, b3 = buttons?.Buttonstate3;
        if (buttons is not null)
        {
            buttons.Buttonstate1 = MaskButtons(buttons.Buttonstate1);
            buttons.Buttonstate2 = MaskButtons(buttons.Buttonstate2);
            buttons.Buttonstate3 = MaskButtons(buttons.Buttonstate3);
        }
        string status = buttons is null ? "UNKNOWN: native buttons absent" : "KNOWN";
        bool written = false;
        if (ourWorldMove is { } move)
        {
            written = true;
            if (yaw is { } nativeYaw && TryProjectAxes(move, nativeYaw, out var axes))
            { native.Forwardmove = axes.X; native.Leftmove = axes.Y; }
            else
            {
                native.Forwardmove = 0; native.Leftmove = 0;
                status = "UNKNOWN: native yaw or movement invalid; our axes stopped";
            }
        }
        if (yaw is null && status == "KNOWN") status = "UNKNOWN: native yaw absent/nonfinite";
        return new(status, yaw, b1, b2, b3, buttons?.Buttonstate1, buttons?.Buttonstate2,
            buttons?.Buttonstate3, written);
    }

    // Delegation owns GOALS only. Even an existing PB triple is left untouched.
    public static CommandReceipt ObserveCommand(CCitadelUserCmdPB command)
    {
        var native=command.Base;var view=native?.Viewangles;var buttons=native?.ButtonsPb;
        float? yaw=view is not null&&float.IsFinite(view.Y)?view.Y:null;
        return new(buttons is null?"UNKNOWN: raw native buttons unobserved; PB absent":"OBSERVED: PB only; native command not modified",
            yaw,buttons?.Buttonstate1,buttons?.Buttonstate2,buttons?.Buttonstate3,
            buttons?.Buttonstate1,buttons?.Buttonstate2,buttons?.Buttonstate3,false);
    }

    // RUN40 optional movement lease: preserve EVERY non-direction bit and native view.
    public static CommandReceipt ComposeRetreatMovement(CCitadelUserCmdPB command,Vector2 worldMove)
    {
        var before=ObserveCommand(command);var b=command.Base;var buttons=b?.ButtonsPb;var view=b?.Viewangles;
        if(b==null||buttons==null||view==null||!TryProjectAxes(worldMove,view.Y,out var axes))
            return before with{Status="UNKNOWN: retreat movement unavailable; native command untouched"};
        var encoded=MetaBot.Decision.Motor.DirectionalInput.Encode(axes.X,axes.Y);
        b.Forwardmove=encoded.Forward;b.Leftmove=encoded.Left;
        ulong mask=MetaBot.Decision.Motor.DirectionalInput.Mask;
        buttons.Buttonstate1=(buttons.Buttonstate1&~mask)|encoded.Buttons;
        buttons.Buttonstate2=(buttons.Buttonstate2&~mask)|encoded.Buttons;
        buttons.Buttonstate3&=~mask;
        return new("RETREAT_WINDOW: movement only; native view/nonmovement preserved",view.Y,before.ButtonsBefore1,before.ButtonsBefore2,before.ButtonsBefore3,buttons.Buttonstate1,buttons.Buttonstate2,buttons.Buttonstate3,true);
    }

    public static ulong MaskButtons(ulong nativeButtons) =>
        nativeButtons & (ulong)(InputButton.Attack | InputButton.Reload);

    // +Left is the same convention used by pinned Bots.SetMoveInput / WriteMove.
    public static bool TryProjectAxes(Vector2 worldMove, float nativeYawDegrees, out Vector2 axes)
    {
        axes = Vector2.Zero;
        if (!float.IsFinite(worldMove.X) || !float.IsFinite(worldMove.Y) ||
            !float.IsFinite(nativeYawDegrees)) return false;
        float length = worldMove.Length();
        if (!float.IsFinite(length)) return false;
        if (length > 1) worldMove /= length;
        float yaw = (nativeYawDegrees % 360) * (MathF.PI / 180);
        float c = MathF.Cos(yaw), s = MathF.Sin(yaw);
        axes = new(worldMove.X * c + worldMove.Y * s, -worldMove.X * s + worldMove.Y * c);
        return true;
    }

    private static bool Finite(Vector3 v) =>
        float.IsFinite(v.X) && float.IsFinite(v.Y) && float.IsFinite(v.Z);
}
