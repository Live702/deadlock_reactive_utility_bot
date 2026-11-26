using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;

// Opt-in only. Uses FirstBot's existing scalar-intent/usercmd owner; no second hook.
// COST ESTIMATE ONLY: Compose adds one dictionary lookup; fixed scalar input
// application between 5Hz decisions. Fixed identity index and reusable lists
// bound candidates to128 (overflow fails closed), share existing LOS quota,
// then O(T+S) pure selection/XY hold. Existing Capture/audit and SDK allocations
// are explicitly outside the new-own-code gate; no callback serialization. Zero new nav calls or command writers.
// Existing actor-composition budget measures this work; shared frame bar unchanged.
internal static class OpponentFixtureController
{
    private sealed class State(Vector3 spot)
    {
        internal Vector3 Spot=spot;internal float Next;internal OpponentDecision Decision=new(true,spot,null,false,"initial-hold");internal Vector3? Aim;internal bool Held;
        internal readonly List<CBaseEntity> NativeTargets=new(129),NativeStructures=new(129);
        internal readonly uint[] UsedHandles=new uint[1];
        internal readonly List<OpponentCandidate> Targets=new(129);
        internal readonly List<OpponentStructure> Structures=new(129);
    }
    private static readonly uint[] Inventory=new uint[16384];
    private static readonly byte[] Kinds=new byte[16384];
    private static bool Primed;
    internal static void Created(CBaseEntity entity)
    {
        if(Actors.Count==0 || !entity.IsValid)return;
        var schema=entity.Schema;byte kind=entity is CCitadelPlayerPawn or CNPC_Trooper || schema is Schema.CCitadelPlayerPawn or Schema.CNPC_Trooper?(byte)1:
            schema is Schema.CNPC_TrooperBoss or Schema.CNPC_Boss_Tier2 or Schema.CNPC_BarrackBoss or Schema.CNPC_Boss_Tier3?(byte)2:(byte)0;
        int index=entity.EntityIndex;if(index is >=0 and <16384){Inventory[index]=entity.EntityHandle;Kinds[index]=kind;}
    }
    internal static void Deleted(uint handle)
    {int index=(int)(handle&0x3fff);if(Inventory[index]==handle)Kinds[index]=0;}
    private static void Prime()
    {
        if(Primed)return;
        // Explicit initialization only; framework class queries allocate here.
        foreach(var entity in Entities.ByClass<CCitadelPlayerPawn>())Created(entity);
        foreach(var entity in Entities.ByClass<CNPC_Trooper>())Created(entity);
        for(int category=0;category<4;category++)foreach(var entity in StructureIdentityInventory.For(category))Created(entity);
        Primed=true;
    }
    private static readonly Dictionary<uint,State> Actors=new();
    internal static void Register(CCitadelPlayerPawn pawn)
    {
        if(pawn.TeamNum!=3 || !BotOwnership.IsInitialized(pawn.EntityHandle))throw new InvalidOperationException("initialized team3 fixture required");
        Actors.Add(pawn.EntityHandle,new(pawn.Position));Prime();
    }
    internal static void Remove(uint actor)=>Actors.Remove(actor);
    internal static void Clear(){Actors.Clear();Array.Clear(Inventory);Array.Clear(Kinds);Primed=false;}
    internal static bool Apply(CCitadelPlayerPawn pawn,CCitadelUserCmdPB cmd)
    {
        if(!Actors.TryGetValue(pawn.EntityHandle,out var state))return false;
        if(Bots.AiEnabled || !pawn.IsAlive || pawn.TeamNum!=3)return true;
        if(GlobalVars.CurTime>=state.Next)
        {
            state.Next=GlobalVars.CurTime+.2f;
            // Structure catalog uses existing map-public source; shooting requires
            // the opponent's own action visibility, not a subject/ally decision.
            state.NativeTargets.Clear();state.NativeStructures.Clear();state.Targets.Clear();state.Structures.Clear();
            bool overflow=false;
            try
            {
                for(int index=0;index<Kinds.Length;index++)
                {
                    if(Kinds[index]==0)continue;
                    var entity=CBaseEntity.FromHandle(Inventory[index]); // SDK wrapper allocation disclosed separately
                    if(entity is not {IsValid:true})continue;
                    var buffer=Kinds[index]==1?state.NativeTargets:state.NativeStructures;
                    if(buffer.Count==128){overflow=true;break;}
                    buffer.Add(entity);
                }
                if(overflow) {state.Decision=new(true,pawn.Position,null,false,"hold-candidate-budget");state.Aim=null;}
                else
                {
                    // Existing Capture/audit allocation is runtime-gated, not claimed zero.
                    var frame=PolicyPerception.Capture(pawn,state.NativeTargets,"combat-command",true);
                    var structureFrame=PolicyPerception.Capture(pawn,state.NativeStructures,"combat-command");
                    for(int i=0;i<frame.AdmittedEntities.Count;i++)
                    {var e=frame.AdmittedEntities[i];state.Targets.Add(new(e.Handle,e.Team,e.Position,e.Alive==true,e.SelfLineOfFire));}
                    float guardianRange=MathF.Max(1300,StructureSafetyObserver.RuntimeGuardianRange()??1300);
                    for(int i=0;i<structureFrame.AdmittedEntities.Count;i++)
                    {
                        var e=structureFrame.AdmittedEntities[i];if(e.Kind!="Structure")continue;
                        float range=e.StructureRole=="guardian"?MathF.Max(guardianRange,e.StructureRange??1300):e.StructureRange??float.NaN;
                        state.Structures.Add(new(e.Position,range,e.Alive==true,e.Team!=3));
                    }
                    state.Decision=OpponentFixtureModel.Decide(pawn.TeamNum,Bots.AiEnabled,pawn.IsAlive,GlobalVars.CurTime,pawn.Position,state.Spot,
                        state.Targets,state.Structures,state.NativeStructures.Count>0 && state.Structures.Count==state.NativeStructures.Count);
                    ObservedEntity? target=null;
                    for(int i=0;i<frame.AdmittedEntities.Count;i++)if(frame.AdmittedEntities[i].Handle==state.Decision.Target){target=frame.AdmittedEntities[i];break;}
                    if(target!=null)state.UsedHandles[0]=target.Handle;
                    state.Aim=target!=null && PolicyPerception.Use(frame,"combat-command",state.UsedHandles)?target.Position:null;
                    if(state.Aim==null)state.Decision=state.Decision with {Fire=false};
                }
            }
            finally {state.NativeTargets.Clear();state.NativeStructures.Clear();}
            Combat028Producer.OpponentDecision(pawn.EntityHandle,GlobalVars.TickCount,state.Decision);
        }
        if(!state.Decision.Controls)return true;
        var scalars=OpponentScalarInput.Compose(pawn.Position,pawn.EyePosition,state.Decision.Destination,state.Aim??state.Spot);
        // FirstBot.Motion.Scratch initializes all three messages before gameplay.
        var baseCommand=cmd.Base!;baseCommand.Forwardmove=scalars.Forward;baseCommand.Leftmove=scalars.Left;
        baseCommand.Viewangles!.X=scalars.Pitch;baseCommand.Viewangles.Y=scalars.Yaw;
        var b=baseCommand.ButtonsPb!;
        ulong directions=(MathF.Abs(scalars.Forward)>.01f?(ulong)(scalars.Forward>0?InputButton.Forward:InputButton.Back):0)|
            (MathF.Abs(scalars.Left)>.01f?(ulong)(scalars.Left>0?InputButton.MoveLeft:InputButton.MoveRight):0);
        b.Buttonstate1|=directions;b.Buttonstate2|=directions;
        ulong attack=(ulong)InputButton.Attack;
        if(state.Decision.Fire)b.Buttonstate1|=attack;
        if(state.Decision.Fire && !state.Held)b.Buttonstate2|=attack;
        if(!state.Decision.Fire && state.Held)b.Buttonstate3|=attack;
        state.Held=state.Decision.Fire;
        return true;
    }
}
