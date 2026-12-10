using Bot.Contracts;
using Bot.Perception;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Decision.Activities;
using MetaBot.Model;
using System.Numerics;
namespace MetaBot.Perception.Legacy;
internal static class LegacyTargetChoiceCapture
{
    internal static TargetChoiceObservation Capture(MessageEnvelope envelope,CCitadelPlayerPawn pawn,PolicyFrame frame,
        IReadOnlyList<LeashTarget> targets,int team,int lane,float range,bool verifiedRange,bool combat,TargetChoiceThreatHistory threats,Func<uint,float?,float?>? killProgress=null,Func<LeashTarget,ObservedEntity,float?,float?>? killValue=null,
        Func<LeashTarget,ObservedEntity,float?,(int Band,float? Value)>? priority=null,IReadOnlyList<(uint Handle,EntityKind Kind,float Distance,int Band,float Value)>? extra=null)
    {
        var stamp=new EvidenceStamp(new(envelope.Issued,envelope.ExpiresAfterTick,envelope.Observation),EvidenceSource.SharedAssessment,new(new(envelope.Observation.Value),new(envelope.Observation.Value),envelope.Observation));
        Fact<T> K<T>(T value)=>new(KnowledgeState.Known,new(true,value),default,stamp);
        Fact<T> U<T>()=>new(KnowledgeState.Unknown,default,default,stamp);
        var primary=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary);
        var ready=primary is{IsValid:true}&&primary.Schema is DeadworksManaged.Game.Schema.CCitadel_Ability_PrimaryWeapon weapon
            ?K(weapon.m_iClip>0&&!weapon.m_bInReload):U<bool>(); // existing readiness binding, no new virtual
        var values=new List<TargetChoiceCandidate>();var eye=pawn.EyePosition;
        foreach(var t in targets)
        {
            if(!(t.Class is LeashTargetClass.Hero or LeashTargetClass.Minion||priority!=null&&t.Class is LeashTargetClass.Tower or LeashTargetClass.Objective)||t.AdmittedTick!=envelope.Issued.Tick.Value||!t.Position.HasValue)continue;
            var admitted=frame.AdmittedEntities.FirstOrDefault(e=>e.Handle==t.Handle);
            if(admitted is null)continue;
            var id=Identity(t.Handle,envelope.Actor.Match);float distance=Vector3.Distance(eye,t.Position.Value);
            var incoming=threats.ObservedLowerDps(envelope.Actor,id,envelope.Issued.Simulation.Value);
            bool current=admitted.EvidenceAt is{} seen&&float.IsFinite(seen)&&frame.Time>=seen&&frame.Time-seen<=.25f;
            bool geometry=current&&verifiedRange&&float.IsFinite(range)&&range>0&&float.IsFinite(distance);
            // Dimensionless observed proximity, not an aim result or an activity score.
            Fact<float> proximity=geometry?K(-distance/range):U<float>();
            var wave=t.Class==LeashTargetClass.Minion&&admitted.Lane==lane&&geometry
                ?K(new Fraction(Math.Clamp(1-distance/range,.001f,1))):U<Fraction>();
            var kindOf=t.Class switch{LeashTargetClass.Hero=>EntityKind.Hero,LeashTargetClass.Minion=>EntityKind.Trooper,LeashTargetClass.Objective=>EntityKind.Neutral,
                _=>admitted.StructureRole switch{"guardian"=>EntityKind.Guardian,"walker"=>EntityKind.Walker,_=>EntityKind.OtherStructure}};
            // N5_CHOOSER_PRIORITY: USER's band and, for structures, the one-unit value; heroes/troopers/neutrals keep P1's kill value.
            (int Band,float? Value) pr=priority?.Invoke(t,admitted,incoming)??(0,null);
            if(pr.Value is{} pv&&float.IsFinite(pv))proximity=K(pv);
            values.Add(new(id,K(kindOf),K(current),K(admitted.Team!=team),K(t.Alive&&admitted.Alive==true),
                geometry?K(t.InPrimaryRange):U<bool>(),proximity,U<Hp>(),U<HpPerSecond>(),U<Seconds>(),U<Seconds>(),
                incoming is{} dps?K(new HpPerSecond(dps)):U<HpPerSecond>(),wave)
                {KillProgress=t.Class==LeashTargetClass.Minion&&killProgress?.Invoke(t.Handle,admitted.VisibleHealthFraction) is{} progress?K(new Fraction(progress)):U<Fraction>(),
                 // P1: computed from the CURRENT admitted entity only (current=false -> Unknown, never a remembered HP).
                 KillValue=killValue is null?null:current&&t.Class is not LeashTargetClass.Tower&&killValue(t,admitted,incoming) is{} kv&&float.IsFinite(kv)?K(kv):U<float>(),
                 PriorityBand=priority is null?null:pr.Band});
        }
        // Soul orbs and boxes come from their own admitted scans (plain views, read inside the same call).
        if(priority!=null&&extra!=null)foreach(var x in extra)
            values.Add(new(Identity(x.Handle,envelope.Actor.Match),K(x.Kind),K(true),K(true),K(true),K(float.IsFinite(x.Distance)&&x.Distance<=range),K(x.Value),
                U<Hp>(),U<HpPerSecond>(),U<Seconds>(),U<Seconds>(),U<HpPerSecond>(),U<Fraction>()){PriorityBand=x.Band});
        return new(envelope,K(combat&&frame.Sensing==SensingStatus.Ready),ready,new(values.ToArray()));
    }
    internal static EntityRef Identity(uint handle,MatchId match)=>new(new(handle),new(handle>>16),match);
}
