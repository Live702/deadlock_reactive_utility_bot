using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;

// No target-selection or visibility rule is invented here. A future policy must submit
// an explicitly admitted target each observation tick; unknown visibility never fires.
public static class SoulActuator
{
    private sealed record Target(uint Handle, Vector3 Point, float AdmittedAt, bool Fire);
    private static readonly Dictionary<uint,Target> Targets = new();
    private static readonly Dictionary<uint,bool> AttackHeld = new();
    public const float MaximumAdmissionAge = .25f; // developer default, not a human reaction model
    private const ulong Direction = (ulong)(InputButton.Forward|InputButton.Back|InputButton.MoveLeft|InputButton.MoveRight);

    public static bool Submit(PolicyFrame frame, uint targetHandle, bool fire)
    {
        if (!BotOwnership.Contains(frame.Self.Handle) || !float.IsFinite(frame.Time)) return false;
        var admitted = frame.VisibleEntities.SingleOrDefault(e => e.Handle == targetHandle);
        if (admitted == null) return false;
        var entity = CBaseEntity.FromHandle(targetHandle);
        if (entity == null || !entity.IsValid || entity.DesignerName is not ("citadel_item_punchable_gold" or "citadel_pickup_gold")) return false;
        Targets[frame.Self.Handle] = new(targetHandle,admitted.Position,frame.Time,fire);
        Console.WriteLine("N5_SOUL_REQUEST " + JsonSerializer.Serialize(new {
            time=GlobalVars.CurTime,actor=frame.Self.Handle,target=targetHandle,fire,
            aimPoint=new {x=admitted.Position.X,y=admitted.Position.Y,z=admitted.Position.Z},
            evidence="admitted policy observation; request is not hit or collection proof"
        }));
        return true;
    }
    internal static void Apply(CCitadelPlayerPawn pawn, CCitadelUserCmdPB command)
    {
        if (!BotOwnership.Contains(pawn.EntityHandle)) return;
        if (!Targets.ContainsKey(pawn.EntityHandle) && !AttackHeld.GetValueOrDefault(pawn.EntityHandle)) return;
        var cmd = command.Base ??= new CBaseUserCmdPB();
        var buttons = cmd.ButtonsPb ??= new CInButtonStatePB();
        bool active = Targets.TryGetValue(pawn.EntityHandle,out var target) &&
            target.AdmittedAt <= GlobalVars.CurTime && GlobalVars.CurTime-target.AdmittedAt <= MaximumAdmissionAge &&
            CBaseEntity.FromHandle(target.Handle) is { IsValid: true };
        bool fire = active && target!.Fire;
        if (active)
        {
            var aimed = Aim.At(pawn.EyePosition,target!.Point,cmd.Viewangles?.Y ?? 0,cmd.Forwardmove,cmd.Leftmove);
            cmd.Viewangles = new CMsgQAngle {X=aimed.Pitch,Y=aimed.Yaw,Z=0};
            cmd.Forwardmove=aimed.Forward;cmd.Leftmove=aimed.Left;
            ulong direction = 0;
            if (MathF.Abs(aimed.Forward)>.01f) direction |= (ulong)(aimed.Forward>0?InputButton.Forward:InputButton.Back);
            if (MathF.Abs(aimed.Left)>.01f) direction |= (ulong)(aimed.Left>0?InputButton.MoveLeft:InputButton.MoveRight);
            buttons.Buttonstate1=(buttons.Buttonstate1&~Direction)|direction;
            buttons.Buttonstate2=(buttons.Buttonstate2&~Direction)|direction;
        }
        bool previous=AttackHeld.GetValueOrDefault(pawn.EntityHandle);
        ulong attack=(ulong)InputButton.Attack;
        buttons.Buttonstate1=fire?buttons.Buttonstate1|attack:buttons.Buttonstate1&~attack;
        if (previous!=fire) buttons.Buttonstate2|=attack;
        else buttons.Buttonstate2&=~attack;
        AttackHeld[pawn.EntityHandle]=fire;
        if (!active) Targets.Remove(pawn.EntityHandle);
    }
    internal static void Remove(uint handle) { Targets.Remove(handle);AttackHeld.Remove(handle); }
    internal static void Clear() { Targets.Clear();AttackHeld.Clear(); }
}
