using DeadworksManaged.Api;
using MetaBot.Model;
internal static class CombatAbilities
{
    private sealed class State {public float RetryAt,ReleaseAt;public ulong Button;public uint Target;}
    private static readonly Dictionary<uint,State> States=new();
    internal static void Remove(uint actor)=>States.Remove(actor);
    internal static void Clear()=>States.Clear();
    internal static ulong Input(CCitadelPlayerPawn pawn,ObservedEntity target,float distance)
    {
        // Opt-in for a fixture; ordinary gun combat remains available without it.
        if(Environment.GetEnvironmentVariable("N5_ABILITY_FIXTURE")!="infernus" || pawn.PlayerData==null) return 0;
        var fixture=AbilityConservation.ForHero((uint)pawn.PlayerData.HeroID);
        if(fixture==null) return 0;
        if(!States.TryGetValue(pawn.EntityHandle,out var state)) States[pawn.EntityHandle]=state=new();
        if(GlobalVars.CurTime<state.ReleaseAt && state.Target==target.Handle) return state.Button;
        if(GlobalVars.CurTime<state.RetryAt) return 0;
        var slots=new[]{(Slot:EAbilitySlot.Signature4,Number:4,Button:InputButton.Ability4),(Slot:EAbilitySlot.Signature1,Number:1,Button:InputButton.Ability1)};
        foreach(var slot in slots)
        {
            if(!AbilityConservation.Allows(fixture,slot.Number,target.Kind)) continue;
            // Local fixture range, not native cast range, damage radius, or combat safety.
            if(distance>(slot.Number==4?200:600)) continue;
            var ability=pawn.AbilityComponent?.GetAbilityBySlot(slot.Slot);
            if(ability==null || !ability.IsValid || !ability.IsUnlocked || ability.IsOnCooldown || ability.IsChanneling ||
                ability.MaxCharges>0 && ability.RemainingCharges<=0) continue;
            state.Button=(ulong)slot.Button;state.Target=target.Handle;
            state.ReleaseAt=GlobalVars.CurTime+.1f;state.RetryAt=GlobalVars.CurTime+2;
            CombatController.Log("ability-input-request",new{actor=pawn.EntityHandle,target=target.Handle,targetClass=target.Kind,
                ability=ability.AbilityName,slot=slot.Number,fixture.Label,fixture.HeroId,
                conservedOnCamps=fixture.CampConserveSlots,button=state.Button,
                authority="developer fixture; .1s pulse / 2s retry and 200/600 range are developer defaults; request is not cast proof"});
            return state.Button;
        }
        return 0;
    }
}
