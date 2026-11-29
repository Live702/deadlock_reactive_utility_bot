using DeadworksManaged.Api;
using DeadworksManaged.Game;

// N5_NATIVE_OBSERVE_EXTRA=1 (default OFF; needs N5_NATIVE_BRAIN_OBSERVE=1). USER 16:38 via n3 / n1: richer logging through
// EXISTING interfaces only (schema fields by name, the ability component, the modifier prop). OBSERVE ONLY: no hook, no
// write, no command. Two additions for the replica's differential cases (n7):
//  1. N5_NATIVE_PATH_GOAL: one row per new native path (CAI_BaseNPC.m_pNavigator.m_pPath.m_nSerialNumber change): Valve's
//     OWN goal for the leg (m_vGoalBasePos_Initial = the chooser's target, m_vGoalActualPos_Initial = after snapping), the
//     creation time, success / failure code and success radius, with the schedule, task, brain lane and pawn position.
//     This is Valve's PUSH_LANE stand (or 1300 u leg) per leg: the ground truth for the MWG-to-PUSH stand mismatch.
//  2. Zipline usable / attached on the think row (n8 spec 13, schema names): zipAttachState (m_eAttachState),
//     zipDamagedTime (m_flDamagedTime), zipCooldownEnd (m_flCooldownEnd), zipUsable (the fair test), inFountain,
//     usingZipline, holdingIdol (modifier states 52 / 89 / 155).
internal static class NativeObserveExtras
{
    // Valve's HasModifierState (n8 18:38): ENABLED OR ENABLED-PREDICTED mask, read through the schema (CBaseEntity.m_pModifierProp),
    // read-only. Used for EVERY modifier-state input of the replica (n2 18:39); null when the property is unreadable.
    internal static bool? ModState(CCitadelPlayerPawn pawn,EModifierState state)
    {
        try
        {
            if((pawn.Schema as DeadworksManaged.Game.Schema.CBaseEntity)?.m_pModifierProp is not{} mp)return null;
            int w=(int)state>>5;
            Span<uint> en=stackalloc uint[w+1],pr=stackalloc uint[w+1];
            for(int i=0;i<=w;i++){en[i]=mp.m_bvEnabledStateMask[i];pr[i]=mp.m_bvEnabledPredictedStateMask[i];}
            return Bot.Utility.ValveReplica.ValveModifierState.Has(en,pr,(int)state);
        }
        catch{return null;}
    }
    // 3. N5_NATIVE_LANE_MARKERS (n1 17:3x: replace the laneNodes SUBSTITUTE): one row per map, listing every CLaneMarkerPath
    //    entity (schema m_iLane, m_iPath) with its entity index and world position, read through Entities.All + the schema.
    //    These are the map's own lane path markers. Whether Valve's lane-node registry (0xc3f1a0) is built from exactly
    //    these entities is pending n8 (asked 17:3x); the row records them so the replay and shadow can use them.
    private static string? _laneMarkersMap;
    internal static IReadOnlyList<(int Index,int Lane,int Path,System.Numerics.Vector3 Position)> LaneMarkers{get;private set;}=[];
    internal static void CaptureLaneMarkers()
    {
        if(!Enabled||Server.MapName==_laneMarkersMap)return;
        _laneMarkersMap=Server.MapName;
        var list=new List<(int,int,int,System.Numerics.Vector3)>();
        foreach(var e in Entities.All)
            if(e is{IsValid:true}&&e.Schema is Schema.CLaneMarkerPath m)list.Add((e.EntityIndex,m.m_iLane,m.m_iPath,e.Position));
        LaneMarkers=list;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_LANE_MARKERS",new{map=Server.MapName,tick=GlobalVars.TickCount,count=list.Count,
            markers=list.Select(x=>new{index=x.Item1,lane=x.Item2,path=x.Item3,x=x.Item4.X,y=x.Item4.Y,z=x.Item4.Z}).ToArray(),
            observeOnly=true,policyInput=false,commands=0,
            scope="OBSERVE-ONLY: every CLaneMarkerPath map entity (schema m_iLane / m_iPath), once per map; the replica's laneNodes source (native map entities)"});
    }
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_NATIVE_OBSERVE_EXTRA")=="1";
    private static readonly Dictionary<uint,uint> LastSerial=new();
    internal static void Path(uint handle,uint life,int tick,CCitadelPlayerPawn pawn,string? schedule,int? task,int? brainLane)
    {
        if(!Enabled||pawn.BotBrain is not{IsValid:true} brain||brain.Schema is not Schema.CAI_BaseNPC npc)return;
        if(npc.m_pNavigator?.m_pPath is not{} path)return;
        uint serial=path.m_nSerialNumber;
        if(LastSerial.TryGetValue(handle,out var last)&&last==serial)return;
        LastSerial[handle]=serial;
        var gb=path.m_vGoalBasePos_Initial.m_vWorldSpacePos;var ga=path.m_vGoalActualPos_Initial.m_vWorldSpacePos;var p=pawn.Position;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_PATH_GOAL",new{actor=handle,life,tick,time=GlobalVars.CurTime,clock=GameRules.GameClock,
            team=(int)pawn.TeamNum,brainLane,schedule,task,serial,
            goalBase=new{gb.X,gb.Y,gb.Z},goalActual=new{ga.X,ga.Y,ga.Z},created=path.m_flPathCreationTime.Value,success=path.m_bSuccess,
            failure=(int)path.m_nFailureCode,successRadius=path.m_goal.m_flGoalSuccessRadius,x=p.X,y=p.Y,z=p.Z,
            observeOnly=true,policyInput=false,commands=0,
            scope="OBSERVE-ONLY native path goal per new path serial (schema names; no hook, write or command)"});
    }
    internal readonly record struct Zip(int? AttachState,float? DamagedTime,float? CooldownEnd,bool? Usable,bool? InFountain,bool? UsingZipline,bool? HoldingIdol);
    internal static Zip ZipFacts(CCitadelPlayerPawn pawn)
    {
        if(!Enabled)return default;
        var mods=pawn.ModifierProp;
        bool? inFountain=ModState(pawn,EModifierState.InFountain);
        var ability=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.Ability_ZipLine);
        if(ability?.Schema is not Schema.CCitadel_Ability_ZipLine zip)
            return new(null,null,null,null,inFountain,ModState(pawn,EModifierState.UsingZipline),ModState(pawn,EModifierState.HoldingIdol));
        float damaged=zip.m_flDamagedTime.Value,cooldown=zip.m_flCooldownEnd.Value;
        bool? usable=Bot.Utility.ValveReplica.ValveZiplineData.UsableFair(inFountain,GlobalVars.CurTime,cooldown,damaged);
        return new((int)zip.m_eAttachState,damaged,cooldown,usable,inFountain,ModState(pawn,EModifierState.UsingZipline),ModState(pawn,EModifierState.HoldingIdol));
    }
}
