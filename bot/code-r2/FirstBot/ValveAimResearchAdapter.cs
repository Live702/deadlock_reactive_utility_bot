using System.Numerics;
using MetaBot.Decision.Motor;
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
    public sealed record ServiceButtons(ulong? Held,ulong? Changed,ulong? Scroll,string Status);
    public sealed record CommandReceipt(string Status, float? NativeYaw, ulong? ButtonsBefore1,
        ulong? ButtonsBefore2, ulong? ButtonsBefore3, ulong? ButtonsAfter1, ulong? ButtonsAfter2,
        ulong? ButtonsAfter3, bool MovementAxesWritten)
    {
        public bool DirectionKeysWritten {get;init;}
        public ulong? RequestedDirectionKeys {get;init;}
        public string FrameType {get;init;}="button-pass-through";
        public ServiceButtons? ServiceSnapshot {get;init;}
        public string ButtonSource {get;init;}="incoming PB untouched; raw CInButtonState unobserved";
        public bool PartialTraversalClearWritten {get;init;}
        public ulong? SnapshotTraversalHeld {get;init;}
        public string TraversalStatus {get;init;}="raw native Jump/Mantle UNKNOWN";
    }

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
    public static CommandReceipt ComposeNative(CCitadelUserCmdPB command,Vector2? ourWorldMove,
        ServiceButtons? serviceSnapshot=null,bool jumpRequested=false)
    {
        var native=command.Base;
        if(native is null)return new("UNKNOWN: native command base absent",null,null,null,null,null,null,null,false);
        var view=native.Viewangles;float? yaw=view is not null&&float.IsFinite(view.Y)?view.Y:null;
        var before=native.ButtonsPb;ulong? b1=before?.Buttonstate1,b2=before?.Buttonstate2,b3=before?.Buttonstate3;
        string status=before is null?"UNKNOWN: native PB buttons absent":"KNOWN: incoming PB snapshot";
        bool written=false,projectionKnown=false;ulong? directions=null;
        if(ourWorldMove is{} move)
        {
            written=true;
            if(yaw is{} nativeYaw&&TryProjectAxes(move,nativeYaw,out var axes))
            {
                projectionKnown=true;
                var encoded=DirectionalInput.Encode(axes.X,axes.Y);
                native.Forwardmove=encoded.Forward;native.Leftmove=encoded.Left;directions=encoded.Buttons;
            }
            else
            {native.Forwardmove=0;native.Leftmove=0;directions=0;status="UNKNOWN: native yaw or movement invalid; our axes stopped";}
        }
        bool keyWrite=directions is{} keys&&keys!=0,partialClear=false;
        ulong? traversalHeld=serviceSnapshot?.Held is{} held?held&(ulong)(InputButton.Jump|InputButton.Mantle):null;
        string traversalStatus="raw native Jump/Mantle UNKNOWN; Valve executor pass-through";
        if(keyWrite)
        {
            var buttons=native.ButtonsPb??=new CInButtonStatePB();
            ulong jump=jumpRequested?(ulong)InputButton.Jump:0;
            // n2 03.05.02: ONLY observed service Attack/Reload may be carried.
            // This is NOT the incoming command's raw state; command age UNKNOWN.
            buttons.Buttonstate1=MaskButtons(serviceSnapshot?.Held??0)|directions!.Value|jump;
            buttons.Buttonstate2=MaskButtons(serviceSnapshot?.Changed??0)|directions.Value|jump;
            buttons.Buttonstate3=MaskButtons(serviceSnapshot?.Scroll??0);
            status=serviceSnapshot is{Held:not null,Changed:not null,Scroll:not null}
                ?"RESEARCH: native fire carried from movement-service snapshot; age UNKNOWN, potentially prior processed input"
                :"UNKNOWN: movement-service buttons unavailable; native fire suppressed on key-write frame";
            traversalStatus="OUR keys replace traversal; only own grounded obstacle pulse may add Jump; raw native traversal UNKNOWN";
        }
        else if(ourWorldMove.HasValue)
        {
            // n2 03.19.41/03.23.43: no invented bit to force a zero-axis clear.
            // A REAL snapshot fire bit may make the PB triple differ, allowing
            // the SDK hook to replace raw Jump/Mantle. Not current fire intent.
            ulong fire1=MaskButtons(serviceSnapshot?.Held??0),fire2=MaskButtons(serviceSnapshot?.Changed??0),fire3=MaskButtons(serviceSnapshot?.Scroll??0);
            bool hookDelta=(b1??0)!=fire1||(b2??0)!=fire2||(b3??0)!=fire3;
            if(projectionKnown&&traversalHeld is >0&&(fire1|fire2|fire3)!=0&&hookDelta)
            {
                var buttons=native.ButtonsPb??=new CInButtonStatePB();
                buttons.Buttonstate1=fire1;buttons.Buttonstate2=fire2;buttons.Buttonstate3=fire3;
                partialClear=true;
                status="RESEARCH: zero-axis snapshot fire-only traversal clear; age UNKNOWN, potentially prior processed input";
                traversalStatus="partial native Jump/Mantle clear requested via changed PB; incoming raw state/behavior UNKNOWN";
            }
            else traversalStatus=!projectionKnown?"native jump/mantle not clearable: own movement or native yaw invalid; PB untouched":traversalHeld==0
                ?"no Jump/Mantle held in service snapshot; incoming raw traversal UNKNOWN; PB untouched"
                :"native jump/mantle not clearable: service traversal UNKNOWN, fire bits zero, or PB triple unchanged; PB untouched";
        }
        // Valve executor is untouched. Zero-axis PB is touched ONLY by the
        // approved snapshot-fire partial clear above; never synthetic direction.
        var after=native.ButtonsPb;
        return new(status,yaw,b1,b2,b3,after?.Buttonstate1,after?.Buttonstate2,after?.Buttonstate3,written)
        {DirectionKeysWritten=keyWrite,RequestedDirectionKeys=directions,FrameType=keyWrite?"key-write":partialClear?"traversal-clear":"button-pass-through",
            ServiceSnapshot=serviceSnapshot,PartialTraversalClearWritten=partialClear,SnapshotTraversalHeld=traversalHeld,TraversalStatus=traversalStatus,
            ButtonSource=keyWrite?"movement-service snapshot Attack|Reload + OUR motion; command age UNKNOWN":partialClear?"movement-service snapshot Attack|Reload only; command age UNKNOWN":"incoming PB untouched; raw CInButtonState unobserved"};
    }

    public static bool NeedsDirectionKeys(CCitadelUserCmdPB command,Vector2? ourWorldMove)
        =>ourWorldMove is{} move&&command.Base?.Viewangles is{} view&&TryProjectAxes(move,view.Y,out var axes)
            &&DirectionalInput.Encode(axes.X,axes.Y).Buttons!=0;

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
