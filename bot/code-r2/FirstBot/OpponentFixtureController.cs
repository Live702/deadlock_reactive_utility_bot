using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Opt-in only. Uses FirstBot's existing scalar-intent/usercmd owner; no second hook.
// COST ESTIMATE ONLY: Compose adds one dictionary lookup; fixed scalar input
// application between 5Hz decisions. Decisions bound native candidates to129
// (129 means fail-closed), reuse the existing shared LOS quota and map inventory,
// then O(T+S) pure selection/XY hold. Admission arrays allocate per 5Hz decision;
// nothing is serialized in the callback. Zero new nav calls or command writers.
// Existing actor-composition budget measures this work; shared frame bar unchanged.
internal static class OpponentFixtureController
{
    private sealed class State(Vector3 spot)
    {internal Vector3 Spot=spot;internal float Next;internal OpponentDecision Decision=new(true,spot,null,false,"initial-hold");internal Vector3? Aim;internal bool Held;}
    private static readonly Dictionary<uint,State> Actors=new();
    internal static void Register(CCitadelPlayerPawn pawn)
    {
        if(pawn.TeamNum!=3 || !BotOwnership.IsInitialized(pawn.EntityHandle))throw new InvalidOperationException("initialized team3 fixture required");
        Actors.Add(pawn.EntityHandle,new(pawn.Position));
    }
    internal static void Remove(uint actor)=>Actors.Remove(actor);
    internal static void Clear()=>Actors.Clear();
    internal static bool Apply(CCitadelPlayerPawn pawn,CCitadelUserCmdPB cmd)
    {
        if(!Actors.TryGetValue(pawn.EntityHandle,out var state))return false;
        if(Bots.AiEnabled || !pawn.IsAlive || pawn.TeamNum!=3)return true;
        if(GlobalVars.CurTime>=state.Next)
        {
            state.Next=GlobalVars.CurTime+.2f;
            // Structure catalog uses existing map-public source; shooting requires
            // the opponent's own action visibility, not a subject/ally decision.
            var candidates=Entities.ByClass<CCitadelPlayerPawn>().Cast<CBaseEntity>()
                .Concat(Entities.ByClass<CNPC_Trooper>()).Take(129).ToArray();
            var structures=Enumerable.Range(0,4).SelectMany(StructureIdentityInventory.For).ToArray();
            var frame=PolicyPerception.Capture(pawn,candidates,"combat-command",true);
            var structureFrame=PolicyPerception.Capture(pawn,structures,"combat-command");
            var targets=frame.AdmittedEntities.Where(e=>e.Kind!="Structure").Select(e=>new OpponentCandidate(e.Handle,e.Team,e.Position,e.Alive==true,e.SelfLineOfFire)).ToArray();
            float guardianRange=MathF.Max(1300,StructureSafetyObserver.RuntimeGuardianRange()??1300);
            var defenses=structureFrame.AdmittedEntities.Where(e=>e.Kind=="Structure").Select(e=>new OpponentStructure(e.Position,e.StructureRole=="guardian"?MathF.Max(guardianRange,e.StructureRange??1300):e.StructureRange??float.NaN,e.Alive==true,e.Team!=3)).ToArray();
            state.Decision=OpponentFixtureModel.Decide(pawn.TeamNum,Bots.AiEnabled,pawn.IsAlive,GlobalVars.CurTime,pawn.Position,state.Spot,targets,defenses,candidates.Length<=128 && structures.Length>0 && defenses.Length==structures.Length);
            var target=frame.AdmittedEntities.FirstOrDefault(e=>e.Handle==state.Decision.Target);
            state.Aim=target!=null && PolicyPerception.Use(frame,"combat-command",target.Handle)?target.Position:null;
            if(state.Aim==null)state.Decision=state.Decision with {Fire=false};
            Combat028Producer.OpponentDecision(pawn.EntityHandle,GlobalVars.TickCount,state.Decision);
        }
        if(!state.Decision.Controls)return true;
        Bots.SetMoveInput(cmd,pawn,state.Decision.Destination,lookAt:state.Aim??state.Spot);
        var b=(cmd.Base??=new CBaseUserCmdPB()).ButtonsPb??=new CInButtonStatePB();
        ulong attack=(ulong)InputButton.Attack;
        if(state.Decision.Fire)b.Buttonstate1|=attack;
        if(state.Decision.Fire && !state.Held)b.Buttonstate2|=attack;
        if(!state.Decision.Fire && state.Held)b.Buttonstate3|=attack;
        state.Held=state.Decision.Fire;
        return true;
    }
}
