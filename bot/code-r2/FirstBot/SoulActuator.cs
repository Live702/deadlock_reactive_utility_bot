using System.Numerics;
using System.Diagnostics;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;

// No target-selection or visibility rule is invented here. A future policy must submit
// an explicitly admitted target each observation tick; unknown visibility never fires.
public static class SoulActuator
{
    private sealed record Target(uint Handle, Vector3 Point, float AdmittedAt, bool Fire,NavPathFollower? GroundRoute);
    private static readonly Dictionary<uint,Target> Targets = new();
    private static readonly Dictionary<uint,bool> AttackHeld = new();
    public const float MaximumAdmissionAge = .25f; // developer default, not a human reaction model
    private const ulong Direction = (ulong)(InputButton.Forward|InputButton.Back|InputButton.MoveLeft|InputButton.MoveRight);

    public static bool Submit(PolicyFrame frame, uint targetHandle, bool fire,bool collectGround=false)
    {
        if (!BotOwnership.IsInitialized(frame.Self.Handle) || !float.IsFinite(frame.Time)) return false;
        var admitted = frame.AdmittedEntities.SingleOrDefault(e => e.Handle == targetHandle);
        if (admitted == null) return false;
        var entity = CBaseEntity.FromHandle(targetHandle);
        if (entity == null || !entity.IsValid || entity.DesignerName is not ("citadel_item_punchable_gold" or "citadel_pickup_gold")) return false;
        NavPathFollower? route=null;
        if(collectGround)
        {
            if(Targets.TryGetValue(frame.Self.Handle,out var previous) && previous.Handle==targetHandle && previous.GroundRoute!=null)
                route=previous.GroundRoute;
            else
            {
                var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(frame.Self.Handle);
                if(pawn==null) return false;
                var start=Nav.GetNearestPoint(pawn.Position);
                var goal=Nav.GetNearestPoint(admitted.Position);
                if(start==null || goal==null) return false;
                var path=GlobalNav.FindPath(start.Value,goal.Value,hull:0,allowPartial:false);
                if(path==null || Vector3.Distance(path.End,goal.Value)>40f) return false;
                route=new NavPathFollower(path,arriveRadius:25f);
            }
        }
        bool changed=!Targets.TryGetValue(frame.Self.Handle,out var existing) || existing.Handle!=targetHandle ||
            existing.Fire!=fire || (existing.GroundRoute!=null)!=collectGround;
        Targets[frame.Self.Handle] = new(targetHandle,admitted.Position,frame.Time,fire,route);
        if(changed) Console.WriteLine("N5_SOUL_REQUEST " + JsonSerializer.Serialize(new {
            time=GlobalVars.CurTime,actor=frame.Self.Handle,target=targetHandle,fire,collectGround,
            aimPoint=new {x=admitted.Position.X,y=admitted.Position.Y,z=admitted.Position.Z},
            evidence="admitted policy observation; request is not hit or collection proof"
        }));
        return true;
    }
    internal static void Apply(CCitadelPlayerPawn pawn, CCitadelUserCmdPB command,bool preserveMovement=false,Func<Vector3,bool>? positionGate=null)
    {
        if (!BotOwnership.Contains(pawn.EntityHandle)) return;
        if (!Targets.ContainsKey(pawn.EntityHandle) && !AttackHeld.GetValueOrDefault(pawn.EntityHandle)) return;
        var cmd = command.Base ??= new CBaseUserCmdPB();
        var buttons = cmd.ButtonsPb ??= new CInButtonStatePB();
        bool active = Targets.TryGetValue(pawn.EntityHandle,out var target) &&
            target.AdmittedAt <= GlobalVars.CurTime && GlobalVars.CurTime-target.AdmittedAt <= MaximumAdmissionAge &&
            CBaseEntity.FromHandle(target.Handle) is { IsValid: true };
        string stopReason=target==null?"no-target":GlobalVars.CurTime<target.AdmittedAt || GlobalVars.CurTime-target.AdmittedAt>MaximumAdmissionAge
            ?"admission-expired-or-invalid-clock":"packed-handle-invalid-or-replaced";
        Vector3? observedPoint=null;
        double? admissionMs=null;
        if(active)
        {
            var live=CBaseEntity.FromHandle(target!.Handle);
            if(live==null || !live.IsValid) active=false;
            else
            {
                // Fresh server coordinates are consumed by the producer only. The actuator uses
                // the coordinate returned by PerceptionBoundary, never the raw live.Position.
                var cost=Stopwatch.StartNew();
                var policy=PolicyPerception.Capture(pawn,[live],"soul-command",true);
                var admission=AimAdmission.Evaluate(policy,target.Handle,target.AdmittedAt,GlobalVars.CurTime,
                    MaximumAdmissionAge,DeveloperPerception.Enabled,live.IsValid);
                active=admission.Allowed && PolicyPerception.Use(policy,"soul-command",target.Handle) &&
                    (positionGate==null || admission.ObservedPoint is {} admittedPoint && positionGate(admittedPoint));
                stopReason=admission.Reason;
                observedPoint=admission.ObservedPoint;
                admissionMs=cost.Elapsed.TotalMilliseconds;
            }
        }
        bool fire = active && target!.Fire;
        if (active && observedPoint is {} point && target is {} currentTarget)
        {
            if(!preserveMovement && currentTarget.GroundRoute is {} route)
            {
                var next=route.Update(pawn.Position);
                Bots.SetMoveInput(command,pawn,next??point,lookAt:point,jump:next!=null && route.ShouldJump(pawn.Position));
            }
            var aimed = Aim.At(pawn.EyePosition,point,cmd.Viewangles?.Y ?? 0,cmd.Forwardmove,cmd.Leftmove);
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
        SoulCommandTelemetry.Record(pawn.EntityHandle,target?.Handle,active,fire,stopReason,observedPoint,admissionMs);
        if (!active) Targets.Remove(pawn.EntityHandle);
    }
    internal static uint? RequestedGroundTarget(uint actor)=>Targets.TryGetValue(actor,out var target) && target.GroundRoute!=null?target.Handle:null;
    internal static bool HasRequest(uint actor)=>Targets.ContainsKey(actor) || AttackHeld.GetValueOrDefault(actor);
    internal static void ReleaseOwned(CCitadelPlayerPawn pawn,CCitadelUserCmdPB command)
    {
        Withdraw(pawn.EntityHandle);
        if(!AttackHeld.GetValueOrDefault(pawn.EntityHandle)) return;
        var buttons=(command.Base??=new CBaseUserCmdPB()).ButtonsPb??=new CInButtonStatePB();
        ulong attack=(ulong)InputButton.Attack;buttons.Buttonstate1&=~attack;buttons.Buttonstate2|=attack;buttons.Buttonstate3&=~attack;
        AttackHeld[pawn.EntityHandle]=false;
    }
    internal static void Withdraw(uint actor)=>Targets.Remove(actor); // next Apply releases held input
    internal static void Remove(uint handle) { Targets.Remove(handle);AttackHeld.Remove(handle);SoulCommandTelemetry.Remove(handle); }
    internal static void RevokeTargets()
    {
        foreach(var pair in Targets) SoulCommandTelemetry.Revoke(pair.Key,pair.Value.Handle,"producer-off-withdraws-admission");
        Targets.Clear(); // retain held flags until the next command releases them
    }
    internal static void Clear() { Targets.Clear();AttackHeld.Clear();SoulCommandTelemetry.Clear(); }
}
