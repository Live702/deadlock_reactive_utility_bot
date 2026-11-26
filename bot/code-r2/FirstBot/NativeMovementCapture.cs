using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
// Read-only native research. Only copied managed primitives leave the callback.
internal sealed class NativeMovementCapture
{
    internal static bool Enabled=>Environment.GetEnvironmentVariable("N5_NATIVE_MOVEMENT_CAPTURE")=="1";
    private long sequence;
    private static object Vec(Vector3 v)=>new float?[]{float.IsFinite(v.X)?v.X:null,float.IsFinite(v.Y)?v.Y:null,float.IsFinite(v.Z)?v.Z:null};
    private static object? Copy(object? value)=>value switch {
        null=>null, Vector3 v=>Vec(v), CBaseEntity e=>e.EntityHandle,
        GameTime t=>(float)t, Enum e=>Convert.ToInt64(e),
        float f=>float.IsFinite(f)?f:null, double d=>double.IsFinite(d)?d:null,
        string or bool or byte or sbyte or short or ushort or int or uint or long or ulong=>value,
        _=>throw new InvalidOperationException("Uncopied schema value")};
    private static void Read(Dictionary<string,object?> row,string name,Func<object?> read)
    {try{row[name]=Copy(read());}catch(Exception e){row[name]=null;row[name+"Error"]=e.GetType().Name;}}
    private static void Section(Dictionary<string,object?> row,string name,Func<object?> read)
    {try{row[name]=read();}catch(Exception e){row[name]=null;row[name+"Error"]=e.GetType().Name;}}
    private static object? Snapshot(Schema.CRelativeLocation? x)
    {
        if(x==null)return null;var r=new Dictionary<string,object?>();
        Read(r,"m_Type",()=>x.m_Type);
        Read(r,"m_hEntity",()=>x.m_hEntity);
        Read(r,"m_nLastKnownNavAreaVersion",()=>x.m_nLastKnownNavAreaVersion);
        Read(r,"m_nNavAreaID",()=>x.m_nNavAreaID);
        Read(r,"m_nNavBlockID",()=>x.m_nNavBlockID);
        Read(r,"m_vRelativeOffset",()=>x.m_vRelativeOffset);
        Read(r,"m_vWorldSpacePos",()=>x.m_vWorldSpacePos);
        return r;
    }
    private static object? Snapshot(Schema.AI_PathGoal_t? x)
    {
        if(x==null)return null;var r=new Dictionary<string,object?>();
        Read(r,"m_hGoalEntity",()=>x.m_hGoalEntity);
        Read(r,"m_flGoalSuccessRadius",()=>x.m_flGoalSuccessRadius);
        Read(r,"m_flGoalSuccessRadiusWhenBlocked",()=>x.m_flGoalSuccessRadiusWhenBlocked);
        Read(r,"m_flWaypointSuccessRadius",()=>x.m_flWaypointSuccessRadius);
        Read(r,"m_flPathEndDistanceFromGoal",()=>x.m_flPathEndDistanceFromGoal);
        Read(r,"m_flPathEndDistanceFromGoal_Repathing",()=>x.m_flPathEndDistanceFromGoal_Repathing);
        Section(r,"location",()=>Snapshot(x.m_goalLocation));
        return r;
    }
    private static object? Snapshot(Schema.AI_Waypoint_t? x)
    {
        if(x==null)return null;var r=new Dictionary<string,object?>();
        Read(r,"m_vPos",()=>x.m_vPos);
        Read(r,"m_flYaw",()=>x.m_flYaw);
        Read(r,"m_flPathDistToLastWaypoint",()=>x.m_flPathDistToLastWaypoint);
        Read(r,"m_fWaypointFlags",()=>x.m_fWaypointFlags);
        Read(r,"m_nNavType",()=>x.m_nNavType);
        Read(r,"m_nNavTypeAfterTransition",()=>x.m_nNavTypeAfterTransition);
        Read(r,"m_nNavAreaId",()=>x.m_nNavAreaId);
        Read(r,"m_nNavAreaIdAfterTransition",()=>x.m_nNavAreaIdAfterTransition);
        Read(r,"m_nNavLinkSubMotorId",()=>x.m_nNavLinkSubMotorId);
        return r;
    }
    private static object? Snapshot(Schema.CAI_WaypointList? x)
    {
        if(x==null)return null;var r=new Dictionary<string,object?>();
        Section(r,"first",()=>Snapshot(x.m_pFirstWaypoint));
        Section(r,"last",()=>Snapshot(x.m_pLastWaypoint));
        return r;
    }
    private static object? Snapshot(Schema.CAI_Path? x)
    {
        if(x==null)return null;var r=new Dictionary<string,object?>();
        Read(r,"m_nSerialNumber",()=>x.m_nSerialNumber);
        Read(r,"m_nLocalPathHash",()=>x.m_nLocalPathHash);
        Read(r,"m_flPathCreationTime",()=>x.m_flPathCreationTime);
        Read(r,"m_bNeedsRebuild",()=>x.m_bNeedsRebuild);
        Read(r,"m_bUnbuilt",()=>x.m_bUnbuilt);
        Read(r,"m_bSuccess",()=>x.m_bSuccess);
        Read(r,"m_nFailureCode",()=>x.m_nFailureCode);
        Read(r,"m_bSuppressRepathing",()=>x.m_bSuppressRepathing);
        Read(r,"m_hBlockingEntity",()=>x.m_hBlockingEntity);
        Section(r,"m_goal",()=>Snapshot(x.m_goal));
        Section(r,"m_Waypoints",()=>Snapshot(x.m_Waypoints));
        Section(r,"m_WaypointsLocal",()=>Snapshot(x.m_WaypointsLocal));
        return r;
    }
    private static object? Snapshot(Schema.CAI_Navigator? x)
    {
        if(x==null)return null;var r=new Dictionary<string,object?>();
        Read(r,"m_flGoalChangeTime",()=>x.m_flGoalChangeTime);
        Read(r,"m_navType",()=>x.m_navType);
        Read(r,"m_bUpdatingPathQuery",()=>x.m_bUpdatingPathQuery);
        Read(r,"m_nPathSerialNumber",()=>x.m_nPathSerialNumber);
        Read(r,"m_queuedGoalFlags",()=>x.m_queuedGoalFlags);
        Read(r,"m_hLastBlockingEnt",()=>x.m_hLastBlockingEnt);
        Section(r,"m_pPath",()=>Snapshot(x.m_pPath));
        Section(r,"m_queuedGoal",()=>Snapshot(x.m_queuedGoal));
        Section(r,"m_motorQueuedGoal",()=>Snapshot(x.m_motorQueuedGoal));
        return r;
    }
    private static object? Snapshot(Schema.AIScheduleState_t? x)
    {
        if(x==null)return null;var r=new Dictionary<string,object?>();
        Read(r,"m_nCurTask",()=>x.m_nCurTask);
        Read(r,"m_nStartingTask",()=>x.m_nStartingTask);
        Read(r,"m_nTaskStatus",()=>x.m_nTaskStatus);
        Read(r,"m_taskFailureCode",()=>x.m_taskFailureCode);
        Read(r,"m_flTimeCurTaskStarted",()=>x.m_flTimeCurTaskStarted);
        Read(r,"m_flTimeStarted",()=>x.m_flTimeStarted);
        Read(r,"m_bScheduleWasInterrupted",()=>x.m_bScheduleWasInterrupted);
        return r;
    }
    private static object? Snapshot(Schema.CAI_Scheduler? x)
    {
        if(x==null)return null;var r=new Dictionary<string,object?>();
        Read(r,"m_sInterruptText",()=>x.m_sInterruptText);
        Section(r,"state",()=>Snapshot(x.m_ScheduleState));
        return r;
    }
    private static object? Snapshot(Schema.CAI_BaseNPC? x)
    {
        if(x==null)return null;var r=new Dictionary<string,object?>();
        Read(r,"m_hPathObstructor",()=>x.m_hPathObstructor);
        Read(r,"m_flTimeLastMovement",()=>x.m_flTimeLastMovement);
        Read(r,"m_nCurrentPathSerialNumber",()=>x.m_nCurrentPathSerialNumber);
        Read(r,"m_nLastPathSerialNumber",()=>x.m_nLastPathSerialNumber);
        Read(r,"m_sTaskWaitingForMovementId",()=>x.m_sTaskWaitingForMovementId);
        Section(r,"m_pNavigator",()=>Snapshot(x.m_pNavigator));
        Section(r,"m_Scheduler",()=>Snapshot(x.m_Scheduler));
        return r;
    }
    private static object? Snapshot(Schema.CPlayer_MovementServices? x)
    {
        if(x==null)return null;var r=new Dictionary<string,object?>();
        Read(r,"m_flCmdForwardMove",()=>x.m_flCmdForwardMove);
        Read(r,"m_flCmdLeftMove",()=>x.m_flCmdLeftMove);
        Read(r,"m_flCmdUpMove",()=>x.m_flCmdUpMove);
        Read(r,"m_flForwardMove",()=>x.m_flForwardMove);
        Read(r,"m_flLeftMove",()=>x.m_flLeftMove);
        Read(r,"m_flUpMove",()=>x.m_flUpMove);
        Read(r,"m_nLastCommandNumberProcessed",()=>x.m_nLastCommandNumberProcessed);
        Read(r,"m_nQueuedButtonChangeMask",()=>x.m_nQueuedButtonChangeMask);
        Read(r,"m_nQueuedButtonDownMask",()=>x.m_nQueuedButtonDownMask);
        Read(r,"m_nToggleButtonDownMask",()=>x.m_nToggleButtonDownMask);
        Read(r,"buttons0",()=>x.m_nButtons.m_pButtonStates[0]);
        Read(r,"buttons1",()=>x.m_nButtons.m_pButtonStates[1]);
        Read(r,"buttons2",()=>x.m_nButtons.m_pButtonStates[2]);
        return r;
    }
    internal void Capture(CCitadelPlayerPawn pawn,uint controller,int slot,uint life,int team,int lane,string phase,object? incoming=null,int index=-1,int batch=0,bool? simulating=null,bool? firstTick=null,bool? lastTick=null)
    {
        if(!Enabled)return;
        var row=new Dictionary<string,object?> {
            ["sequence"]=++sequence,["runId"]=Environment.GetEnvironmentVariable("N5_NATIVE_MOVEMENT_FILE"),
            ["phase"]=phase,["tick"]=GlobalVars.TickCount,["curTime"]=GlobalVars.CurTime,["gameClock"]=GameRules.GameClock,
            ["pawn"]=pawn.EntityHandle,["controller"]=controller,["slot"]=slot,["life"]=life,["team"]=team,["lane"]=lane,
            ["commandIndex"]=index,["batchCount"]=batch,["incoming"]=incoming,["simulating"]=simulating,["firstTick"]=firstTick,["lastTick"]=lastTick,
            ["scope"]="OMNISCIENT NATIVE RESEARCH; NEVER POLICY/FIT",["serviceCommandAge"]="UNKNOWN"};
        Read(row,"alive",()=>pawn.IsAlive);Read(row,"position",()=>pawn.Position);Read(row,"velocity",()=>pawn.AbsVelocity);
        Read(row,"flags",()=>pawn.Flags);Read(row,"onGround",()=>pawn.IsOnGround);Read(row,"groundEntity",()=>pawn.GroundEntity);
        Read(row,"moveType",()=>pawn.MoveType);Read(row,"eyeAngles",()=>pawn.EyeAngles);
        Section(row,"sceneNodeAvailable",()=> pawn.BodyComponent?.SceneNode!=null);
        Section(row,"service",()=>Snapshot((pawn.Schema as Schema.CBasePlayerPawn)?.m_pMovementServices));
        Section(row,"brain",()=>{
            var brain=pawn.BotBrain;if(brain==null)return null;
            var b=new Dictionary<string,object?>();
            Read(b,"handle",()=>brain.EntityHandle);Read(b,"state",()=>brain.State);Read(b,"idealState",()=>brain.IdealState);Read(b,"schedule",()=>brain.Schedule);
            Section(b,"native",()=>Snapshot(brain.Schema as Schema.CAI_BaseNPC));
            Section(b,"enemy",()=>{
                var enemy=brain.Enemy;if(enemy==null)return null;
                var e=new Dictionary<string,object?>();Read(e,"handle",()=>enemy.EntityHandle);Read(e,"class",()=>enemy.DesignerName);
                Read(e,"team",()=>enemy.TeamNum);Read(e,"position",()=>enemy.Position);
                Read(e,"delta",()=>enemy.Position-pawn.Position);Read(e,"distance",()=>Vector3.Distance(enemy.Position,pawn.Position));return e;});
            return b;});
        EvidenceJournalWorker.EnqueueJson(Environment.GetEnvironmentVariable("N5_NATIVE_MOVEMENT_FILE")!,row,"");
    }
    internal static object Incoming(CCitadelUserCmdPB command)
    {
        var b=command.Base;if(b==null)return new{basePresent=false};
        var p=b.ButtonsPb;var v=b.Viewangles;
        return new{basePresent=true,b.HasLegacyCommandNumber,b.LegacyCommandNumber,b.HasClientTick,b.ClientTick,
            b.HasForwardmove,b.Forwardmove,b.HasLeftmove,b.Leftmove,b.HasUpmove,b.Upmove,
            buttons=p==null?null:new{p.HasButtonstate1,p.Buttonstate1,p.HasButtonstate2,p.Buttonstate2,p.HasButtonstate3,p.Buttonstate3},
            view=v==null?null:new{v.HasX,v.X,v.HasY,v.Y,v.HasZ,v.Z}};
    }
}
