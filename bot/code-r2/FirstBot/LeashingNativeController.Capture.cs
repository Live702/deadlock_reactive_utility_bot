using System.Numerics;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using MetaBot.Model;
using System.Reflection;
using System.Text.Json;
using System.Security.Cryptography;
using System.Runtime.CompilerServices;
using System.Text;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using System.Diagnostics.CodeAnalysis;

internal static partial class LeashingNativeController
{
    private static MetaBot.Model.BoundaryRaw.LightRecorder? BoundaryRecorder;
    private static string BoundaryPath=>Environment.GetEnvironmentVariable("N5_UTILITY_BOUNDARY_FILE")
        ??(Environment.GetEnvironmentVariable("N5_LEASH_TRACE_FILE")??TracePath)+".boundary.lr.jsonl";
    internal static void WarmupBoundaryCapture()
    {
        if(!UtilityBoundaryCapture.Enabled)return;
        try
        {
            var scope=UtilityBoundaryScope.Parse(Environment.GetEnvironmentVariable("N5_BOUNDARY_SEATS"));
            if(!scope.Valid)throw new InvalidDataException(scope.Error);
            BoundaryRecorder=new(BoundaryPath,scope,Assembly.GetExecutingAssembly());
        }
        catch(Exception error){Console.WriteLine("N5_LR_START_FAILED "+error.GetType().Name);}
    }
    internal static void FinishBoundaryCapture()
    {
        if(!UtilityBoundaryCapture.Enabled||BoundaryRecorder is not{} recorder)return;
        bool complete=recorder.Drain();
        Console.WriteLine("N5_LR_DRAIN "+JsonSerializer.Serialize(recorder.ReceiptOnWorker()));
    }
    private static void BindBoundaryProfile(Actor a,string resource)
    {if(UtilityBoundaryCapture.Enabled)BoundaryRecorder?.Bind(a.Handle,resource);}
    private static UtilityBoundaryCapture.Session? BeginBoundaryCapture(Actor a,string phase="Plan.End")
    {
        if(!UtilityBoundaryCapture.Enabled||BoundaryRecorder is not{} recorder)return null;
        return BeginBoundaryCaptureAt(a,phase,GlobalVars.TickCount,GlobalVars.CurTime,GlobalVars.FrameTime);
    }
    private static UtilityBoundaryCapture.Session? BeginBoundaryCaptureAt(Actor a,string phase,int tick,float now,float dt)
    {
        if(!UtilityBoundaryCapture.Enabled||BoundaryRecorder is not{} recorder)return null;
        var session=recorder.Enter(a.Handle,a.Life,a.Team,a.Lane,phase,tick,now);
        if(session==null||!session.IsRecording)return session;
        try
        {
        session.Add("clocks",global::MetaBot.Model.BoundaryShapes.Makebd9b7af55742(tick,now,dt));
        if(tick<0||!float.IsFinite(now)||!float.IsFinite(dt)||dt<0)session.Missing("invalid native clock");
        string hash=recorder.ProfileId(session);
        session.Add("profileRef",global::MetaBot.Model.BoundaryShapes.Makea58685d6938e("utility-boundary-profile-v1",hash,hash,a.Handle,a.Life));
        session.Add("preState",global::MetaBot.Model.BoundaryShapes.Make2683b42c3f58(            a.Handle,a.Controller,a.Team,a.Lane,a.Life,a.Decision,a.Activity,a.Focus,a.LastFace,a.TargetAt,a.EnteredAt,            a.CommittedGoal,a.CommittedLife,a.CommittedAt,a.SelfPoseKnown,a.WasAlive,a.NextPlan,            a.Front,a.FrontObservedTick,a.FrontObservedTime,a.FrontAuditId,a.Wave,a.OwnGuardian,a.EnemyGuardian,a.Home,            a.Range,a.Dps,a.Bullet,a.WeaponBound,a.WeaponRangeVerified,a.Scene,a.Port.Parameters,a.Preview,a.Port.OverBudgetCost,a.Port.Command,a.Port.TargetChoice,a.Runner,a.Runner.Running,a.Activity,a.HoldHistory,a.HotStove,a.HotView,a.HotLife,a.HotPending,a.HotCancelNative,a.HotTriggerTick,a.HotResponseTick,            a.SeenStompUntil,a.VisibleWalkerAt,a.LastStructureDamage,a.StructureRetreatBonus,a.StructureIncomingBonus,a.StructureWindupBonus,a.StructureRouteCost,            a.Executor,a.DelegationUrgentRevision,a.DelegationThreatOverride,a.Delegation,            a.NativeAdmissionTick,a.NativeChosen,a.NativeInputTick,a.NativeInputCalls,a.NativeWorldMove,a.NextContext,            a.NativeOrder,a.NativeFacingOrder,a.PathGoal,a.RouteActivity,a.NavLife,a.BootstrapDone,a.BootstrapActive,a.BootstrapAttempts,a.NeedsJump,a.NextPath,LeashAiGuard.NativeAim,LeashAiGuard.Stopped,Scheduler,a.Perception,a.RouteReports,ReferenceEquals(RouteReportPreviousPath(a.RouteReports),a.Follower?.Path)));
        session.Add("plannedState",global::MetaBot.Model.BoundaryShapes.Make0ce6e7fb431a(a.Admitted,a.Targets,a.Combatants,a.Positions,a.Proposals,a.PositionTrace,            a.DangerTerms,a.CommitmentCosts,a.Options,a.ActivityTerms,a.ActivityApproximate,a.OptionTrace));
        CaptureFollowerBoundary(session,a.Follower);
        if(LaneGeometryCatalog.Current.TryGetValue(a.Lane,out var geometry))session.Add("laneGeometry",geometry);
        else session.Missing("laneGeometry unavailable");
        }
        catch(Exception){session.Missing("preState capture failed");}
        return session;
    }
    private static void InvalidatePlannedBoundary(Actor a) { } // No cache: every phase copies the actual current managed state.
    private static void CaptureApplyHandle(UtilityBoundaryCapture.Session? session)
    {if(session is{IsRecording:true})session.AddTap("pawn.EntityHandle",UtilityBoundaryCapture.ApplyHandle);}
    private static void CaptureOwnBoundary(Actor a)
    {
        if(UtilityBoundaryCapture.Current is not{IsRecording:true} session)return;
        session.EndWeaponBinding(a.WeaponBound);
        session.Add("ownPrepared",global::MetaBot.Model.BoundaryShapes.Make44f4c76b587f(a.Scene,a.SelfPoseKnown,a.CommittedGoal,a.CommittedLife,a.CommittedAt,            a.Range,a.Dps,a.Bullet,a.WeaponBound,a.WeaponRangeVerified,a.HotLife,a.HotView,a.HotStove,a.HoldHistory,a.HotPending,a.HotCancelNative,a.HotTriggerTick,a.HotResponseTick));
    }
    private static T CapturePrimarySchema<T>(T schema)
    {
        UtilityBoundaryCapture.Current?.WeaponStep("PrimarySchema",schema is Schema.CCitadel_Ability_PrimaryWeapon);
        return schema;
    }
    private static bool CaptureInvalidTarget(string name,uint requestedHandle,CBaseEntity? value,[NotNullWhen(false)]out CBaseEntity? target)
    {
        target=UtilityBoundaryCapture.TapResolved(name,requestedHandle,value);
        return target==null||!UtilityBoundaryCapture.TapEntity("target.IsValid",target,target.IsValid);
    }
    private static bool CapturePawnRunning(CCitadelPlayerPawn? pawn)
    {
        if(pawn==null)return false;
        if(!UtilityBoundaryCapture.TapEntity("command-pawn.IsValid",pawn,pawn.IsValid))return false;
        return UtilityBoundaryCapture.TapEntity("command-pawn.IsAlive",pawn,pawn.IsAlive);
    }
    private static void CapturePositionInputs(Actor a,int purpose,string evaluation,PositionEstimate reference,float attractionWeight,
        PositionWeights weights,bool enabled,bool ongoing,PositionShot[] shots,ReadOnlySpan<PositionNetTerms> net,ReadOnlySpan<HoldPositionTerms> hold)
    {
        if(UtilityBoundaryCapture.Current is not{IsRecording:true} session)return;
        string? inputName=PositionInputName(purpose,evaluation);if(inputName==null){session.Missing("unknown position input");return;}
        session.BeginFields(inputName);
        session.Field("purpose",purpose);session.Field("evaluation",evaluation);session.Field("reference",reference);
        session.Field("attractionWeight",attractionWeight);session.Field("weights",weights);session.Field("enabled",enabled);session.Field("ongoing",ongoing);
        session.Field("self",a.Scene.Self);session.Field("positions",a.Positions);session.Field("proposals",a.Proposals);session.Field("shots",shots);
        session.SpanField("net",net);session.SpanField("hold",hold);session.Field("DangerTerms",a.DangerTerms);session.Field("CommitmentCosts",a.CommitmentCosts);
        session.Field("CommittedGoal",a.CommittedGoal);session.Field("StructureRouteCost",a.StructureRouteCost);session.Field("HotView",a.HotView);
        session.Field("threatPrior",new UnknownContributionPrior(UncertainPolicy.Neutral,100,50,0));
        session.Field("supportPrior",new UnknownContributionPrior(UncertainPolicy.Neutral,0,1,2));
        session.Field("incumbent",ongoing&&a.Positions[8].Point.HasValue?(int?)8:null);session.EndFields();
    }
    private static void EndBoundaryCapture(Actor a,PolicyFrame frame,UtilityBoundaryCapture.Session? session,SelectionResult selected)
    {
        if(session==null)return;
        if(!session.IsRecording)return;
        try
        {
            session.Add("policyFrame",frame);
            session.Add("belief",a.Belief);
            session.Add("scene",a.Scene);
            session.Add("targets",a.Targets);
            session.Add("combatants",a.Combatants);
            session.Add("frontBundle",global::MetaBot.Model.BoundaryShapes.Makee0e4f64052ae(a.Front,a.FrontObservedTick,a.FrontObservedTime,a.FrontAuditId,a.Wave,a.OwnGuardian,a.EnemyGuardian,a.Home));
            session.Add("weapon",global::MetaBot.Model.BoundaryShapes.Makebd427256beee(a.Range,a.Dps,a.Bullet,a.WeaponBound,a.WeaponRangeVerified,a.Scene.WeaponDamage));
            session.Add("risk",global::MetaBot.Model.BoundaryShapes.Make0e081b39bf4d(a.StructureHazards,a.SeenStompUntil,a.VisibleWalkerAt,a.LastStructureDamage,                a.StructureRetreatBonus,a.StructureIncomingBonus,a.StructureWindupBonus,a.StructureRouteCost,a.HotView,a.HotStove,a.HoldHistory));
            session.Add("output",global::MetaBot.Model.BoundaryShapes.Make955141f9b9cf(selected,a.Options,a.OptionTrace,a.ActivityTerms,a.ActivityApproximate,                a.Activity,a.Focus,a.LastFace,a.TargetAt,a.EnteredAt,a.CommittedGoal,a.Runner,a.Port.Parameters,a.Port.Command));
            session.Require("clocks","profileRef","preState","plannedState","ownPrepared","ownWeaponBind","utilityTapCount","route","laneGeometry","policyFrame","belief","scene","targets","combatants","frontBundle","weapon","risk","output",
                "position:0:plan","position:1:plan","position:2:plan");
            EmitBoundary(a,session,a.Scene.Tick,frame.Time);
        }
        catch(Exception){session.Missing("Plan capture failed");}
    }
    private static void EmitBoundary(Actor a,UtilityBoundaryCapture.Session session,int tick,float time)
    {session.HostEnded=true;}
    private static void ClosePlanBoundary(Actor a,UtilityBoundaryCapture.Session? session)
    {
        if(session==null)return;
        if(session.IsRecording&&!session.HostEnded)session.Missing("Plan returned or failed before End");
        BoundaryRecorder?.Leave(session,a.Decision,(int)a.Activity,a.Port.Command);
    }
    internal static void CaptureAdmission(string name,PolicyFrame frame)
    {if(UtilityBoundaryCapture.Current is{IsRecording:true} session)session.Add("admission:native-aim-utility-target",frame);}
    internal static void CaptureRefreshStatus(string status,string? reason=null)
    {if(UtilityBoundaryCapture.Current is{IsRecording:true} session)session.Add("nativeTargetRefresh",global::MetaBot.Model.BoundaryShapes.Make08630d9f08a9(status,reason));}
    private static void CaptureRouteAnswer(string name,NavPath? path)
    {
        if(UtilityBoundaryCapture.Current is not{TapsActive:true} session)return;
        CapturePathBoundary(session,name,path);

    }
    private static void CaptureRunnerBoundary(Actor a,string phase)
    {
        if(UtilityBoundaryCapture.Current is not{IsRecording:true} session)return;
        session.Add(phase=="before"?"runner:before":"runner:after",global::MetaBot.Model.BoundaryShapes.Make33ece4caa4fe(a.Scene,a.Runner,a.Runner.Running,a.Port.Parameters,a.Port.Command,a.Activity,a.Focus,a.LastFace,a.TargetAt,a.EnteredAt));
        if(phase=="after"){session.Add("utilityTapCount",session.TapCount);session.TapsClosed=true;}
    }
    private static void PauseSetEnemyBoundary(bool noChoice)
    {
        if(UtilityBoundaryCapture.Current is not{IsRecording:true} session)return;
        if(noChoice)session.AddTap("chosen-resolve",global::MetaBot.Model.BoundaryShapes.Make458a9aa5b261(0u,false,false,"NotInvoked.NoChoice",(int?)null));
        session.Add("setNativeEnemyTapCount",session.TapCount);
        if(session.Phase=="ApplyNativeInput.End"){session.Add("utilityTapCount",session.TapCount);session.TapsClosed=true;}
        session.TapPause++;
    }
    private static void ResumeSetEnemyBoundary()
    {if(UtilityBoundaryCapture.Current is{} session&&session.TapPause>0)session.TapPause--;}
    private static void CapturePlanUtilityBoundary()
    {if(UtilityBoundaryCapture.Current is{} session){session.Add("utilityTapCount",session.TapCount);session.TapsClosed=true;}}
    private static void CaptureCommandUtilityBoundary(bool running)
    {
        if(UtilityBoundaryCapture.Current is not{IsRecording:true} session)return;
        if(!session.Contains("utilityTapCount"))session.Add("utilityTapCount",session.TapCount);session.TapsClosed=true;
        session.Add("utilityPrefixRunning",running);
    }
    private static void CaptureCommandBoundary(CCitadelUserCmdPB command,string phase)
    {
        if(UtilityBoundaryCapture.Current is not{IsRecording:true} session)return;
        var b=command.Base;var buttons=b?.ButtonsPb;var view=b?.Viewangles;
        session.Add(phase=="before"?"usercmd:before":"usercmd:after",global::MetaBot.Model.BoundaryShapes.Make22e4c825389c(b!=null,buttons!=null,view!=null,b?.Forwardmove,b?.Leftmove,b?.Upmove,buttons?.Buttonstate1,buttons?.Buttonstate2,buttons?.Buttonstate3,view?.X,view?.Y,view?.Z));
    }
    private static void EndTickBoundary(Actor a,UtilityBoundaryCapture.Session? session)
    {
        if(session==null)return;
        if(!session.IsRecording){BoundaryRecorder?.Leave(session,a.Decision,(int)a.Activity,a.Port.Command);return;}
        try
        {
            session.Add("scene",a.Scene);
            if(!session.Contains("nativeTargetRefresh"))CaptureRefreshStatus("Skipped","NotRunning");
            if(session.Phase=="Apply.End"&&!session.Contains("runner:before"))session.Add("applySkipped",global::MetaBot.Model.BoundaryShapes.Makebdb7b5bc47fc("actual Apply returned before Runner.Tick",a.WasAlive));
            if(!session.Contains("utilityTapCount"))session.Add("utilityTapCount",session.TapCount);
            session.Add("output",global::MetaBot.Model.BoundaryShapes.Make311e3764fb85(a.Activity,a.Focus,a.LastFace,a.TargetAt,a.EnteredAt,a.NativeAdmissionTick,a.NativeChosen,                a.NativeInputTick,a.NativeInputCalls,a.NativeWorldMove,a.NativeOrder,a.NativeFacingOrder,                a.CommittedGoal,a.CommittedLife,a.CommittedAt,a.PathGoal,a.RouteActivity,a.NavLife,                a.BootstrapDone,a.BootstrapActive,a.BootstrapAttempts,a.NeedsJump,a.NextPath,                a.HotView,a.HotPending,a.HotCancelNative,a.HotTriggerTick,a.HotResponseTick,a.Runner,a.Runner.Running,a.Port.Parameters,a.Port.Command,a.HotStove,a.HoldHistory,a.Delegation));
            session.Require("clocks","profileRef","preState","plannedState","route","laneGeometry","scene","output");
            if(session.Phase=="Apply.End")session.Require("ownPrepared","ownWeaponBind","nativeTargetRefresh");
            if(session.Phase=="ApplyNativeInput.End")session.Require("nativeTargetRefresh","usercmd:before","usercmd:after","scalarCommandIntent");
            EmitBoundary(a,session,session.Tick,session.Time);
        }
        catch(Exception){session.Missing("Tick capture failed");}
        finally{BoundaryRecorder?.Leave(session,a.Decision,(int)a.Activity,a.Port.Command);}
    }

    private static void CaptureRefreshTargetBoundary(Actor a,int tick)
    {if(UtilityBoundaryCapture.Current is{IsRecording:true} session)session.Add("refreshNativeTarget",global::MetaBot.Model.BoundaryShapes.Make771d794b6e9c(tick,a.NativeAdmissionTick,a.Focus,a.Activity,a.NativeAdmissionTick==tick));}
    private static string? PositionInputName(int purpose,string evaluation)=>(purpose,evaluation) switch
    {(0,"plan")=>"position:0:plan",(1,"plan")=>"position:1:plan",(2,"plan")=>"position:2:plan",
     (0,"hot-stove")=>"position:0:hot-stove",(1,"hot-stove")=>"position:1:hot-stove",(2,"hot-stove")=>"position:2:hot-stove",_=>null};
    private static void CaptureRetainedBoundary(bool requested,PositionEstimate previous,PositionEstimate committed)
    {if(UtilityBoundaryCapture.Current is{IsRecording:true} s)s.Add("retainedSnap",global::MetaBot.Model.BoundaryShapes.Make9e66a8e521f2(requested,previous,committed));}
    private static void CaptureNavSnapPlanBoundary(int proposalCount,bool retainedBranch,PositionEstimate committedGoal)
    {if(UtilityBoundaryCapture.Current is{IsRecording:true} s)s.Add("navSnapPlan",global::MetaBot.Model.BoundaryShapes.Make6ee0c3bb377a(proposalCount,retainedBranch,committedGoal));}
    private static void CaptureFollowerBoundary(UtilityBoundaryCapture.Session s,NavPathFollower? follower)
    {
        if(follower==null){s.Null("route");return;}
        s.BeginFields("route");s.Field("Index",follower.Index);s.Field("IsFinished",follower.IsFinished);s.Field("ArriveRadius",follower.ArriveRadius);
        s.Field("Length",follower.Path.Length);s.Field("End",follower.Path.End);CaptureWaypoints(s,follower.Path);s.EndFields();
    }
    private static void CapturePathBoundary(UtilityBoundaryCapture.Session s,string name,NavPath? path)
    {
        if(path==null){s.Null(name);return;}
        s.BeginFields(name);s.Field("Length",path.Length);s.Field("End",path.End);CaptureWaypoints(s,path);s.EndFields();
    }
    private static void CaptureWaypoints(UtilityBoundaryCapture.Session s,NavPath path)
    {
        if(path.Waypoints.Count>UtilityBoundaryCapture.Session.ElementLimit){s.Missing("path waypoint bound");return;}
        s.BeginFieldsArray("waypoints",path.Waypoints.Count);
        for(int i=0;i<path.Waypoints.Count;i++){var w=path.Waypoints[i];s.BeginArrayFields();s.Field("Position",w.Position);s.Field("Traverse",w.Traverse);s.EndFields();}
        s.EndFieldsArray();
    }
    [UnsafeAccessor(UnsafeAccessorKind.Field,Name="previousPath")]
    private static extern ref NavPath? RouteReportPreviousPath(MetaBot.Movement.Legacy.LegacyMovementRouteReporter report);
    private static void CaptureFocusGate(Actor a)
    {
        if(UtilityBoundaryCapture.Current is not{IsRecording:true})return;
        if(a.Activity==MetaBot.Decision.Selection.ActivityKind.RetreatHeal)CaptureRefreshStatus("Skipped","RetreatHeal");
        else if(a.Focus==0)CaptureRefreshStatus("Skipped","NoFocus");
    }

}
