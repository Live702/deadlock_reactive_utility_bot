using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Decision;
using MetaBot.Decision.Selection;
// Fix B (USER 14.08 rulings): elimination preference and camp stickiness. Removes pathological
// camp interactions (shooting a camp without killing, leaving a creep about to die). It is not
// the anti-oscillation fix (Fix A). Default OFF; N5_KILL_PREFERENCE=1 enables it.
// Developer priors (USER: guidelines, not numbers).
internal static partial class LeashingNativeController
{
    internal static readonly bool KillPreferenceEnabled=Environment.GetEnvironmentVariable("N5_KILL_PREFERENCE")=="1";
    internal const float KillInProgressBonus=.6f;       // TargetChoice value units (ordinary -1..0, wave 0..1)
    internal const float CampCommitDamage=25f;          // USER: 25 damage to any creep of the camp
    internal const float CampCommitBonus=8f;            // B2: was 4; run 92 CatchOwnWave reached ~19.7 against a ~13.8 camp
    internal const float StructureChunkBonus=1f;        // activity score units; chunks count toward the kill
    internal const double KillProgressSeconds=2,StructureChunkSeconds=8,OwnDamageMemorySeconds=10;
    private sealed class OwnDamageMemory {internal uint Life;internal readonly Dictionary<uint,(double First,double Last,float Dealt)> Victims=new();}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,OwnDamageMemory> OwnDamage=new();
    // Native applied damage from an owned actor; observation only (no policy read of hidden state).
    internal static void ObserveOwnDamage(ModifierEvent e)
    {
        if(!KillPreferenceEnabled||e.EventData==0||e.Event!=EModifierEvent.DamageTaken||e.Damage is not{} d||d.HealthLost<=0||
            d.Attacker is not{IsValid:true} attacker||d.Victim is not{} victim||!Actors.TryGetValue(attacker.EntityHandle,out var actor))return;
        var memory=OwnDamage.GetValue(actor,_=>new());double now=GlobalVars.CurTime;
        if(memory.Life!=actor.Life){memory.Life=actor.Life;memory.Victims.Clear();}
        if(memory.Victims.Count>=64)foreach(var stale in memory.Victims.Where(p=>now-p.Value.Last>OwnDamageMemorySeconds).Select(p=>p.Key).ToArray())memory.Victims.Remove(stale);
        uint handle=victim.EntityHandle;
        memory.Victims[handle]=memory.Victims.TryGetValue(handle,out var old)&&now-old.Last<=OwnDamageMemorySeconds?(old.First,now,old.Dealt+d.HealthLost):(now,now,d.HealthLost);
    }
    // n8 06:23 aggro rule input: did this owned hero damage an enemy HERO in the last `seconds` (own damage events only).
    internal static bool HitEnemyHeroWithin(CCitadelPlayerPawn pawn,double seconds)
    {
        if(!Actors.TryGetValue(pawn.EntityHandle,out var a)||!OwnDamage.TryGetValue(a,out var memory)||memory.Life!=a.Life)return false;
        double now=GlobalVars.CurTime;
        foreach(var (victim,rec) in memory.Victims)
            if(now-rec.Last<=seconds&&CBaseEntity.FromHandle<CCitadelPlayerPawn>(victim) is{IsValid:true} hero&&hero.TeamNum!=pawn.TeamNum)return true;
        return false;
    }
    private static bool DamagedRecently(Actor a,uint handle,double seconds,out (double First,double Last,float Dealt) record)
    {
        record=default;
        return handle!=0&&OwnDamage.TryGetValue(a,out var memory)&&memory.Life==a.Life&&memory.Victims.TryGetValue(handle,out record)&&GlobalVars.CurTime-record.Last<=seconds;
    }
    // 0..1: how far a unit we are currently damaging is down; null when we are not damaging it.
    private static float? KillProgress(Actor a,uint handle,float? healthFraction)
    {
        if(!DamagedRecently(a,handle,KillProgressSeconds,out _))return null;
        return healthFraction is{} f&&float.IsFinite(f)?Math.Clamp(1-f,.25f,1):.5f;
    }
    private static void RecordCampDamage(Actor a,int camp,float healthLost)
    {
        if(!KillPreferenceEnabled||!CampTrips.TryGetValue(a,out var trip)||trip.Life!=a.Life)return;
        var state=trip.State;if(state.ActiveCamp!=camp||state.Phase is not(CampTripPhase.Approaching or CampTripPhase.Farming))return;
        if(trip.DamageCamp!=camp||trip.DamageBegan!=state.BeganAt){trip.DamageCamp=camp;trip.DamageBegan=state.BeganAt;trip.Damage=0;}
        trip.Damage+=healthLost;
    }
    private static bool CampCommitted(Actor a)
    {
        if(!KillPreferenceEnabled||!CampTrips.TryGetValue(a,out var trip)||trip.Life!=a.Life)return false;
        var state=trip.State;
        return state.Phase is CampTripPhase.Approaching or CampTripPhase.Farming&&trip.DamageCamp==state.ActiveCamp&&trip.DamageBegan==state.BeganAt&&trip.Damage>=CampCommitDamage;
    }
    // Score terms before Select: a committed camp strongly wants to be finished (resistant, not
    // impossible); continued structure damage counts toward a chunked kill. Heroes unchanged.
    private static void ApplyKillPreference(Actor a)
    {
        if(!KillPreferenceEnabled||!OscillationStates.TryGetValue(a,out var s))return;
        bool committed=CampCommitted(a);int camp=committed&&CampTrips.TryGetValue(a,out var trip)?trip.State.ActiveCamp:-1;
        for(int i=0;i<a.PhaseOptionCount&&i<32;i++)
        {
            var score=a.Options[i].Score;if(!score.TryValue(out float value))continue;
            float bonus=0;var id=s.Ids[i];
            if(committed&&id.Kind==(int)ActivityKind.FarmCamp&&id.Subject==camp+1)bonus+=CampCommitBonus;
            if(id.Kind==(int)ActivityKind.PressureStructure&&(DamagedRecently(a,a.Options[i].Key.Target,StructureChunkSeconds,out _)||i==1&&DamagedRecently(a,a.Scene.PressureOverrideTarget,StructureChunkSeconds,out _)))bonus+=StructureChunkBonus;
            if(bonus!=0)a.Options[i]=a.Options[i] with{Score=Estimate.From(value+bonus,SourceId.Utility,score.Spread,score.Age,estimated:true)};
        }
    }
}
