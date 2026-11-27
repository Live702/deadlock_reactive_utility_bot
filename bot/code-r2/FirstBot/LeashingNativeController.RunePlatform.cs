using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Positioning;
using System.Numerics;

internal static partial class LeashingNativeController
{
    internal static readonly bool RuneTrueHoldEnabled=Environment.GetEnvironmentVariable("N5_RUNE_TRUE_HOLD")=="1";
    internal static readonly bool RunePlatformAccessEnabled=Environment.GetEnvironmentVariable("N5_RUNE_PLATFORM_ACCESS")=="1";
    private sealed record RuneIncoming(bool Present,ulong? Held,ulong? Changed,ulong? Scroll);
    private sealed class RunePlatformHost
    {
        internal readonly RuneRopeInputPolicy InputPolicy=new();internal RuneRopeInput Input;
        internal bool NativeClimbSeen,HasOwnedAttach,OwnedButtons;
        internal ulong WindowRope;internal float WindowStarted;internal long Window,WindowCommands,WindowMissingPB;internal RuneIncoming? FirstIncoming;internal ulong DeliveredButtons,RequestedButtons;internal long AttachPresses,HeldCommands,ReleaseCommands;internal int InputFrame=-100;internal BotSession InputOwner;
        internal RunePlatformRoute Route;internal RuneRopeBounds Bounds;internal bool Prepared;
        internal float RetryAt;internal int Frame=-100,NextReceipt;internal BotSession Owner;
        internal RunePlatformStage Stage;internal string Reason="Unprepared";
        internal bool AbilityReady;internal int? ClimbState;internal bool? NearRope,Grounded;internal bool RopeMatches;
        internal RunePlatformStage EmittedStage;internal int? EmittedClimb;internal bool? EmittedGround;
        internal Vector3? LowerSearch,ExpectedBottom,ExpectedTop;internal string? PhysicsError;internal Vector3? NativeBottom,NativeTop;internal Vector3 Destination;
    }
    private static readonly Vector3[][] RuneRopeAnchors=[
        [new(-3944,-560,680),new(-3944,823.999f,680)],
        [new(3944,560,680),new(3944,-824,680)]];
    private static Vector3? PrepareRunePlatform(Actor a,PolicyFrame frame,RuneDecision choice,RuneHost host,out string reason)
    {
        try{return PrepareRunePlatformCore(a,frame,choice,host,out reason);}
        catch(Exception ex)
        {
            var s=host.Platforms[choice.Site];s.Prepared=false;s.RetryAt=frame.Time+5;
            s.PhysicsError=ex.GetType().Name;s.Reason=reason="NativeRuneAccessReadFailed;Unknown";
            EmitRunePlatform(a,host,choice.Site,s,frame.Self.Position,true);return null;
        }
    }
    private static Vector3? PrepareRunePlatformCore(Actor a,PolicyFrame frame,RuneDecision choice,RuneHost host,out string reason)
    {
        var s=host.Platforms[choice.Site];var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle);
        reason="OwnPhysicsUnavailable";if(pawn is not{IsValid:true,IsAlive:true})return null;
        var self=frame.Self.Position;var target=Vector(choice.Destination);
        if(s.Prepared&&(s.Route.Rope==0&&MathF.Abs(self.Z-s.Route.Upper.Z)>80||Vector3.Distance(Vector(s.Route.Pickup),target)>25
            ||s.Route.Rope!=0&&CBaseEntity.FromHandle((uint)s.Route.Rope) is not{IsValid:true}))s.Prepared=false;
        if(!s.Prepared&&frame.Time>=s.RetryAt)
        {
            s.RetryAt=frame.Time+5;
            a.Snaps++;var upper=Nav.GetNearestPoint(target,maxDistance:RunePlatformAccessPolicy.FinalSnapRadius,hull:0);
            if(upper is not{} top||!PositionEstimate.Finite(top)||Vector3.Distance(top,target)>RunePlatformAccessPolicy.FinalSnapRadius)
            {s.Reason=reason="UpperPickup25uSnapUnknown";EmitRunePlatform(a,host,choice.Site,s,self,true);return null;}
            if(pawn.IsOnGround&&MathF.Abs(self.Z-top.Z)<=80&&Vector3.Distance(self,top)<=1000)
            {s.Route=new(choice.Site,0,World(self),World(top),choice.Destination);s.Prepared=true;}
            else
            {
                // Static map geometry only: native bounds around an authored search
                // anchor. Neither an origin nor a lower face is treated as attachment.
                var ropes=new List<(CBaseEntity Entity,RuneRopeBounds Bounds)>();
                foreach(var rope in GameEntities.OfType<Schema.CCitadelClimbRopeTrigger>())
                {
                    var e=rope.Entity;
                    if(e is not{IsValid:true}||rope.m_bDisabled||!RuneRopeAnchors[choice.Site].Any(p=>Vector3.Distance(p,e.Position)<=16)
                        ||e.Collision is not{} collision||e.BodyComponent?.SceneNode is not{} node)continue;
                    if(RunePlatformAccessPolicy.Bounds(World(e.Position),World(collision.Mins),World(collision.Maxs),World(node.AbsRotation),node.Scale,out var bounds)
                        &&MathF.Abs(bounds.Upper.Z-top.Z)<=200)ropes.Add((e,bounds));
                }
                var nearest=ropes.OrderBy(r=>Vector3.DistanceSquared(self,Vector(r.Bounds.Lower))).FirstOrDefault();
                if(nearest.Entity!=null)
                {
                    var climb=pawn.AbilityComponent.GetAbilityBySlot(EAbilitySlot.Ability_ClimbRope)?.Schema as Schema.CCitadel_Ability_Climb_Rope;
                    var data=climb?.VData;
                    if(data==null){s.Reason=reason="OwnClimbRopeVDataUnknown";return null;}
                    var lowerSearch=Vector(nearest.Bounds.Lower)+new Vector3(0,0,data.m_flBottomOffset-data.m_flAttachOffset);
                    s.LowerSearch=lowerSearch;s.ExpectedBottom=Vector(nearest.Bounds.Lower)+new Vector3(0,0,data.m_flBottomOffset);
                    s.ExpectedTop=Vector(nearest.Bounds.Upper)-new Vector3(0,0,data.m_flTopOffset);
                    a.Snaps++;var entry=Nav.GetNearestPoint(lowerSearch,maxDistance:RunePlatformAccessPolicy.EntrySnapRadius,hull:0);
                    if(entry is{} lower&&RunePlatformAccessPolicy.QualifiedRoute(nearest.Bounds,World(lower),World(top),choice.Destination))
                    {s.Bounds=nearest.Bounds;s.Route=new(choice.Site,nearest.Entity.EntityHandle,World(lower),World(top),choice.Destination);s.Prepared=true;}
                }
            }
            if(!s.Prepared){s.Reason=reason="NoObservedUprightRopeBoundsAndLowerNavAccess";EmitRunePlatform(a,host,choice.Site,s,self,true);return null;}
        }
        if(!s.Prepared){reason=s.Reason;return null;}
        ReadRunePlatformPhysics(pawn,s);
        if(s.ClimbState is 1 or 2&&!s.RopeMatches)
        {s.Reason=reason="OtherOrUnmatchedNativeRope;NoOverride";EmitRunePlatform(a,host,choice.Site,s,self);return null;}
        var step=RunePlatformAccessPolicy.Step(s.Route,World(self),s.Grounded,s.NearRope,s.ClimbState);
        s.Stage=step.Stage;s.Reason=reason=step.Reason;s.Destination=Vector(step.Destination);s.Frame=GlobalVars.TickCount;s.Owner=a.UtilityGoals.Actor;
        EmitRunePlatform(a,host,choice.Site,s,self);
        return step.Offer?s.Destination:null;
    }
    private static void ReadRunePlatformPhysics(CCitadelPlayerPawn pawn,RunePlatformHost s)
    {
        try{ReadRunePlatformPhysicsCore(pawn,s);s.PhysicsError=null;}
        catch(Exception ex)
        {s.PhysicsError=ex.GetType().Name;s.AbilityReady=false;s.ClimbState=null;s.NearRope=null;s.Grounded=null;s.RopeMatches=false;s.NativeBottom=s.NativeTop=null;}
    }
    private static void ReadRunePlatformPhysicsCore(CCitadelPlayerPawn pawn,RunePlatformHost s)
    {
        var wrapper=pawn.AbilityComponent.GetAbilityBySlot(EAbilitySlot.Ability_ClimbRope);
        var ability=wrapper?.Schema as Schema.CCitadel_Ability_Climb_Rope;
        s.AbilityReady=ability!=null&&wrapper is{IsValid:true}&&!wrapper.IsOnCooldown&&!wrapper.IsChanneling;
        s.ClimbState=ability==null?null:(int)ability.m_eClimbState;
        s.NearRope=pawn.ModifierProp?.HasModifierState(EModifierState.NearClimbableRope);
        s.Grounded=pawn.IsOnGround;s.RopeMatches=false;s.NativeBottom=s.NativeTop=null;
        if(ability!=null&&s.ClimbState is 1 or 2)
        {
            var b=ability.m_vBottom;var t=ability.m_vTop;
            s.NativeBottom=new(b.m_vecX,b.m_vecY,b.m_vecZ);s.NativeTop=new(t.m_vecX,t.m_vecY,t.m_vecZ);
            var center=Vector(s.Bounds.Lower);
            s.RopeMatches=s.Route.Rope!=0&&PositionEstimate.Finite(s.NativeBottom.Value)&&PositionEstimate.Finite(s.NativeTop.Value)
                &&s.NativeTop.Value.Z>s.NativeBottom.Value.Z&&Vector2.Distance(new(center.X,center.Y),new(s.NativeBottom.Value.X,s.NativeBottom.Value.Y))<=128
                &&Vector2.Distance(new(center.X,center.Y),new(s.NativeTop.Value.X,s.NativeTop.Value.Y))<=128;
        }
    }
    private static void EmitRunePlatform(Actor a,RuneHost host,int site,RunePlatformHost s,Vector3 self,bool immediate=false)
    {
        int tick=GlobalVars.TickCount;
        bool transition=s.Stage!=s.EmittedStage||s.ClimbState!=s.EmittedClimb||s.Grounded!=s.EmittedGround;
        if(!immediate&&!transition&&tick<s.NextReceipt)return;s.NextReceipt=tick+64;
        s.EmittedStage=s.Stage;s.EmittedClimb=s.ClimbState;s.EmittedGround=s.Grounded;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_PLATFORM",new{actor=a.Handle,life=a.Life,tick,site,
            stage=s.Stage.ToString(),s.Reason,s.Prepared,route=s.Prepared?s.Route:(RunePlatformRoute?)null,
            triggerBounds=s.Prepared&&s.Route.Rope!=0?s.Bounds:(RuneRopeBounds?)null,
            lowerSearch=s.LowerSearch is{} search?World(search):(WorldPoint?)null,
            expectedBottom=s.ExpectedBottom is{} eb?World(eb):(WorldPoint?)null,expectedTop=s.ExpectedTop is{} et?World(et):(WorldPoint?)null,
            ownPosition=World(self),s.PhysicsError,s.Grounded,s.NearRope,s.ClimbState,s.RopeMatches,
            nativeBottom=s.NativeBottom is{} bottom?World(bottom):(WorldPoint?)null,nativeTop=s.NativeTop is{} top?World(top):(WorldPoint?)null,
            selected=a.Activity==ActivityKind.TakeRune&&host.Site==site,
            bindingKnown=RuneClimbBindingKnown,deliveryEnabled=RuneTrueHoldEnabled,input=s.Input,attempts=s.InputPolicy.Attempts,s.RequestedButtons,s.HasOwnedAttach,s.AttachPresses,s.HeldCommands,s.ReleaseCommands,
            scope="observed static bounds/nav candidates and OWN native physics; preparation is not complete-path, attach, ascent, arrival or pickup proof"});
    }
    // n8 6877: activation + held ascent; never repeat a pressed edge while attached.
    private const bool RuneClimbBindingKnown=true;
    private const float RopeHoldLimitSeconds=20,HeavyHoldLimitSeconds=1;
    private static void PlanRunePlatformInput(Actor a,CCitadelPlayerPawn pawn,RuneHost host)
    {
        if(!RunePlatformAccessEnabled)return;
        int tick=GlobalVars.TickCount;
        for(int site=0;site<host.Platforms.Length;site++)
        {
            var s=host.Platforms[site];s.RequestedButtons=0;s.InputFrame=tick;s.InputOwner=a.UtilityGoals.Actor;
            bool selected=s.Prepared&&a.Activity==ActivityKind.TakeRune&&host.Wins>0&&host.Site==site
                &&(!RuneApproachEnabled||host.Visits[site].Active)&&!a.HotCancelNative;
            if(selected)
            {
                ReadRunePlatformPhysics(pawn,s);
                if(s.ClimbState is 1 or 2&&s.HasOwnedAttach)s.NativeClimbSeen=true;
                var step=RunePlatformAccessPolicy.Step(s.Route,World(pawn.Position),s.Grounded,s.NearRope,s.ClimbState);
                s.Stage=step.Stage;s.Reason=step.Reason;s.Destination=Vector(step.Destination);
            }
            bool available=selected&&s.AbilityReady;
            s.Input=s.InputPolicy.Tick(a.UtilityGoals.Actor,GlobalVars.CurTime,selected,s.Stage,RuneClimbBindingKnown&&RuneTrueHoldEnabled,available,s.NearRope,s.RopeMatches&&s.HasOwnedAttach);
            s.RequestedButtons=s.Input.Attach||s.Input.Ascend?RuneRopeInputPolicy.UpHeld:0;
            if(selected&&(s.Input.Reason=="ClimbInputBudget;ReleaseOwnedInput"
                ||s.InputPolicy.Attempts>=RuneRopeInputPolicy.MaximumAttachAttempts&&!s.Input.Attach&&s.ClimbState==0))
            {host.Visits[site].Refuse(GlobalVars.CurTime,s.Input.Reason);s.RequestedButtons=0;}
            if(selected)EmitRunePlatform(a,host,site,s,pawn.Position);
        }
    }
    private static bool RunePlatformOwnsClimb(Actor a)
    {
        if(!RunePlatformAccessEnabled||!Runes.TryGetValue(a,out var host)||host.Life!=a.Life)return false;
        var s=host.Platforms[host.Site];
        return s.ClimbState is 1 or 2&&RunePlatformAccessPolicy.Fresh(s.InputOwner,a.UtilityGoals.Actor,s.InputFrame,
            GlobalVars.TickCount,a.Activity==ActivityKind.TakeRune);
    }
    private static void ApplyRunePlatformCommand(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB command,int tick,bool running)
    {
        if(!RuneTrueHoldEnabled||!Runes.TryGetValue(a,out var host)||host.Life!=a.Life)return;
        bool pending=host.Platforms.Any(p=>p.OwnedButtons||p.RequestedButtons!=0)||host.Action==RuneMeleeAction.HoldHeavy||host.OwnedButton;
        if(!pending||command.Base is not{} b)return;
        var before=b.ButtonsPb;
        var incoming=new RuneIncoming(before!=null,before?.Buttonstate1,before?.Buttonstate2,before?.Buttonstate3);
        var buttons=b.ButtonsPb??=new CInButtonStatePB();
        for(int site=0;site<host.Platforms.Length;site++)
        {
            var s=host.Platforms[site];
            if(!s.OwnedButtons&&s.RequestedButtons==0)continue;
            bool selected=running&&a.Activity==ActivityKind.TakeRune&&host.Site==site
                &&(!RuneApproachEnabled||host.Visits[site].Active)&&!a.HotCancelNative;
            // Current own command-time state closes the T-1/T attachment race.
            ReadRunePlatformPhysics(pawn,s);
            bool attached=s.ClimbState is 1 or 2;
            if(attached&&s.HasOwnedAttach)s.NativeClimbSeen=true;
            bool roofDetached=s.HasOwnedAttach&&s.NativeClimbSeen&&!attached;
            bool timeout=s.OwnedButtons&&GlobalVars.CurTime-s.WindowStarted>=RopeHoldLimitSeconds;
            if(roofDetached&&pawn.Position.Z<s.Route.Upper.Z-120)host.Visits[site].Refuse(GlobalVars.CurTime,"DetachedBelowUpperPlatform;ReturnToUtility");
            var delivery=RuneRopeInputPolicy.Compose(s.InputOwner,a.UtilityGoals.Actor,s.InputFrame,tick,selected&&s.PhysicsError==null&&!timeout,
                s.RequestedButtons,s.OwnedButtons,s.DeliveredButtons,attached,roofDetached,
                buttons.Buttonstate1,buttons.Buttonstate2,buttons.Buttonstate3);
            bool wasOwned=s.OwnedButtons;
            if(delivery.Applied)
            {
                buttons.Buttonstate1=delivery.Held;buttons.Buttonstate2=delivery.Changed;buttons.Buttonstate3=delivery.Scroll;
                if(!wasOwned&&delivery.Owned)
                {s.AttachPresses++;s.HasOwnedAttach=true;s.Window++;s.WindowRope=s.Route.Rope;s.WindowStarted=GlobalVars.CurTime;s.WindowCommands=0;s.WindowMissingPB=0;s.FirstIncoming=incoming;}
                s.WindowCommands++;if(!incoming.Present)s.WindowMissingPB++;
                if(delivery.Owned)s.HeldCommands++;else if(wasOwned)s.ReleaseCommands++;
            }
            s.OwnedButtons=delivery.Owned;s.DeliveredButtons=delivery.Delivered;
            if(wasOwned!=delivery.Owned||!delivery.Applied)
                EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_PLATFORM_INPUT",new{actor=a.Handle,life=a.Life,site,
                    frame=s.InputFrame,commandTick=tick,delivery,s.ClimbState,s.RopeMatches,
                    mask=RuneRopeInputPolicy.Control,rope=s.WindowRope,window=s.Window,start=s.WindowStarted,end=delivery.Owned?(float?)null:GlobalVars.CurTime,
                    commandsWritten=s.WindowCommands,missingIncomingPB=s.WindowMissingPB,firstIncoming=s.FirstIncoming,incoming,
                    limitSeconds=RopeHoldLimitSeconds,timeout,roofDetached,
                    s.AttachPresses,s.HeldCommands,s.ReleaseCommands,attempts=s.InputPolicy.Attempts,
                    scope="ordinary usercmd rope hold; preserves other incoming PB bits when present; missing PB deliberately replaces unknown native bits with our minimal triple in this bounded window; no axes or AbilityThink Force; not ascent/pickup proof"});
        }
        // Keep the existing heavy state machine and permission gates; only the
        // transport changes from repeated Force edges to ordinary held input.
        if(host.Action==RuneMeleeAction.HoldHeavy||host.OwnedButton)
        {
            var physical=host.Platforms[host.Site];if(RunePlatformAccessEnabled)ReadRunePlatformPhysics(pawn,physical);
            bool selected=running&&a.Activity==ActivityKind.TakeRune&&host.LeasePickup==host.Pickup
                &&(!RuneApproachEnabled||host.Visits[host.Site].Active)&&(!RunePlatformAccessEnabled||physical.Grounded==true&&physical.ClimbState==0);
            int attempt=host.Sites[host.Site].Attempts;
            bool timedOut=host.OwnedButton&&GlobalVars.CurTime-host.HeavyWindowStarted>=HeavyHoldLimitSeconds;
            if(timedOut){host.HeavyBlockedAttempt=attempt;host.HeavyBlockedPickup=host.Pickup;}
            bool blockedAttempt=host.HeavyBlockedAttempt==attempt&&host.HeavyBlockedPickup==host.Pickup;
            var melee=RuneHeldButtonPolicy.Compose(host.Owner,a.UtilityGoals.Actor,host.Frame,tick,selected&&!timedOut&&!blockedAttempt,
                host.Action==RuneMeleeAction.HoldHeavy,host.OwnedButton,(ulong)InputButton.Weapon1,
                buttons.Buttonstate1,buttons.Buttonstate2,buttons.Buttonstate3);
            bool was=host.OwnedButton;
            if(melee.Applied){buttons.Buttonstate1=melee.Held;buttons.Buttonstate2=melee.Changed;buttons.Buttonstate3=melee.Scroll;}
            if(melee.Applied)
            {
                if(!was&&melee.Owned){host.HeavyWindow++;host.HeavyWindowPickup=host.LeasePickup;host.HeavyWindowStarted=GlobalVars.CurTime;host.HeavyWindowCommands=0;host.HeavyMissingPB=0;host.HeavyFirstIncoming=incoming;}
                host.HeavyWindowCommands++;if(!incoming.Present)host.HeavyMissingPB++;
            }
            host.OwnedButton=melee.Owned;
            if(was!=melee.Owned)EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_MELEE_COMMAND",new{actor=a.Handle,life=a.Life,site=host.Site,
                frame=host.Frame,commandTick=tick,pickup=host.HeavyWindowPickup,melee,
                mask=(ulong)InputButton.Weapon1,window=host.HeavyWindow,start=host.HeavyWindowStarted,end=melee.Owned?(float?)null:GlobalVars.CurTime,
                commandsWritten=host.HeavyWindowCommands,missingIncomingPB=host.HeavyMissingPB,firstIncoming=host.HeavyFirstIncoming,incoming,
                limitSeconds=HeavyHoldLimitSeconds,timedOut,
                scope="existing heavy intent via ordinary Weapon1 press/hold/release; other incoming PB bits preserved when present, absent PB deliberately replaces unknown native bits with minimal triple; no axes; not native heavy or pickup proof"});
        }
    }
    private static void CloseRuneWindows(Actor a,RuneHost host,string reason)
    {
        if(!RuneTrueHoldEnabled)return;
        for(int site=0;site<host.Platforms.Length;site++)
        {
            var s=host.Platforms[site];
            if(!s.OwnedButtons)continue;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_WINDOW_CENSORED",new{actor=a.Handle,life=host.Life,currentLife=a.Life,kind="Rope",site,rope=s.WindowRope,
                window=s.Window,start=s.WindowStarted,end=(float?)null,censoredAt=GlobalVars.CurTime,reason,
                commandsWritten=s.WindowCommands,missingIncomingPB=s.WindowMissingPB,firstIncoming=s.FirstIncoming,
                scope="window release not observed; no write to an expired or missing actor"});s.OwnedButtons=false;
        }
        if(host.OwnedButton)
        {
            EvidenceJournalWorker.EnqueueDiagnostic("N5_RUNE_WINDOW_CENSORED",new{actor=a.Handle,life=host.Life,currentLife=a.Life,kind="HeavyMelee",
                window=host.HeavyWindow,pickup=host.HeavyWindowPickup,start=host.HeavyWindowStarted,end=(float?)null,censoredAt=GlobalVars.CurTime,reason,
                commandsWritten=host.HeavyWindowCommands,missingIncomingPB=host.HeavyMissingPB,firstIncoming=host.HeavyFirstIncoming,
                scope="window release not observed; no write to an expired or missing actor"});host.OwnedButton=false;
        }
    }
    private static void FinishRuneWindows()
    {if(RuneTrueHoldEnabled)foreach(var actor in Actors.Values)if(Runes.TryGetValue(actor,out var host))CloseRuneWindows(actor,host,"RunEnd");}
    private static bool TryRuneFacingTarget(Actor a,CCitadelPlayerPawn pawn,int tick,out CBaseEntity? target)
    {
        target=null;
        if(!RunePlatformAccessEnabled||!Runes.TryGetValue(a,out var s)||s.Life!=a.Life||s.FacingPickup==0
            ||!RunePlatformAccessPolicy.Fresh(s.FacingOwner,a.UtilityGoals.Actor,s.FacingFrame,tick,a.Activity==ActivityKind.TakeRune))return false;
        var pickup=CBaseEntity.FromHandle(s.FacingPickup);
        if(pickup is not{IsValid:true}||Vector3.Distance(pawn.Position,pickup.Position)>85)return false;
        target=pickup;return true;
    }
}
