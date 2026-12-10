using Bot.Contracts;
using MetaBot.Model;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
internal static partial class LeashingNativeController
{
    internal static readonly bool WalkerSlamIdentityFixEnabled=Environment.GetEnvironmentVariable("N5_WALKER_SLAM_IDENTITY_FIX")=="1";
    internal static readonly bool WalkerDamageEvidenceEnabled=Environment.GetEnvironmentVariable("N5_WALKER_DAMAGE_EVIDENCE")=="1";
    private sealed class WalkerDamageMemory
    {
        internal uint Life;internal long Events,HpLossEvents,InfoMissing,Errors,WalkerEvents,StompEvents,StompApplied,StompHpHits,UnknownWalker;
        internal long StompNameApplied,StompDesignerApplied,StompSchemaApplied;
        internal float NextReceipt;
    }
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,WalkerDamageMemory> WalkerDamageMemories=new();
    private static void ArmWalkerDamageEvidence(Actor actor)
    {
        if(!WalkerDamageEvidenceEnabled)return;
        var memory=WalkerDamageMemories.GetValue(actor,_=>new());memory.Life=actor.Life;
        EmitWalkerDamageSummary(actor,memory,"armed");
    }
    private static void ObserveWalkerStompCastEvidence(ModifierEvent e)
    {
        if(!WalkerDamageEvidenceEnabled||!Enabled||e.EventData==0||e.Event!=EModifierEvent.AbilityCastStarted||e.Ability is not{} cast||
            cast.Caster is not{IsValid:true} caster||caster.Schema is not Schema.CNPC_Boss_Tier2||cast.Ability?.AbilityName!=MetaBot.Model.WalkerDamageEvidence.StompAbility)return;
        var publicPosition=caster.Position;
        var ownedPoses=Actors.Values.Where(a=>a.Scene.Alive&&a.Scene.Self.HasValue).Select(a=>new{actor=a.Handle,life=a.Life,team=a.Team,poseTick=a.Scene.Tick,
            position=new{x=a.Scene.Self.Value.X,y=a.Scene.Self.Value.Y,z=a.Scene.Self.Value.Z}}).ToArray();
        EvidenceJournalWorker.EnqueueDiagnostic("N5_WALKER_STOMP_CAST",new{tick=GlobalVars.TickCount,time=GlobalVars.CurTime,walker=caster.EntityHandle,walkerTeam=caster.TeamNum,
            publicPosition=new{x=publicPosition.X,y=publicPosition.Y,z=publicPosition.Z},ownedPoses,
            ability=cast.Ability.EntityHandle,name=cast.Ability.AbilityName,policyInput=false,
            scope="native cast-start diagnostic only; global cast is NOT own sight, own exposure, hit or avoidance success"});
    }
    private static void RecordAdmittedWalkerStomp(Actor actor,uint walker,float now)
    {
        if(!WalkerDamageEvidenceEnabled)return;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_WALKER_STOMP_TELEGRAPH",new{actor=actor.Handle,life=actor.Life,tick=GlobalVars.TickCount,time=now,walker,
            until=now+MetaBot.Decision.Positioning.StructureDanger.NominalWindup,policyInput=false,
            scope="existing actor-current visibility admitted cast-start; telemetry only, not a new perception capability or damage proof"});
    }
    private static DamageParty CopyDamageParty(CBaseEntity? entity)
    {
        if(entity is not{IsValid:true})return new(null,null,null,null);
        var schema=entity.Schema;
        string? ability=schema is Schema.CCitadelBaseAbility?entity.As<CCitadelBaseAbility>()?.AbilityName:null;
        return new(entity.EntityHandle,entity.DesignerName,schema?.GetType().Name,ability,schema is Schema.CNPC_Boss_Tier2);
    }
    private static void ObserveWalkerDamageEvidence(ModifierEvent e)
    {
        if(!WalkerDamageEvidenceEnabled||!Enabled||e.EventData==0||e.Event!=EModifierEvent.DamageTaken||e.Damage is not{} d||
            d.Victim is not{} victim||!Actors.TryGetValue(victim.EntityHandle,out var actor))return;
        var memory=WalkerDamageMemories.GetValue(actor,_=>new());
        if(memory.Life!=actor.Life){EmitWalkerDamageSummary(actor,memory,"life-end");memory.Life=actor.Life;}
        memory.Events++;if(d.HealthLost>0)memory.HpLossEvents++;
        try
        {
            // These wrappers are borrowed and callback-scoped. Only detached scalar/string records leave here.
            var attacker=CopyDamageParty(d.Attacker);var info=d.Info;
            bool captured=info is not null&&info.Handle!=0;
            var observation=new OwnedDamageSnapshot(attacker,captured?CopyDamageParty(info!.Ability):new(null,null,null,null),
                captured?CopyDamageParty(info!.Inflictor):new(null,null,null,null),captured?CopyDamageParty(info!.Originator):new(null,null,null,null),
                d.HealthBefore,d.HealthLost,d.DamageDealt,float.IsFinite(d.PreModifiedDamage)?d.PreModifiedDamage:null,d.DamageType,captured?(int)info!.CitadelDamageType:null,
                captured?unchecked((ulong)info!.DamageFlags):null,captured)
                {InfoAttacker=captured?CopyDamageParty(info!.Attacker):null,InfoDamageType=captured?info!.DamageType:null};
            if(!captured)memory.InfoMissing++;
            var classification=MetaBot.Model.WalkerDamageEvidence.Classify(observation,WalkerSlamIdentityFixEnabled);
            string? identitySource=MetaBot.Model.WalkerDamageEvidence.StompIdentitySource(observation,WalkerSlamIdentityFixEnabled);
            if(classification!=WalkerDamageClassification.NotWalker)
            {
                memory.WalkerEvents++;
                if(classification==WalkerDamageClassification.ExactStompAbility)
                {memory.StompEvents++;if(MetaBot.Model.WalkerDamageEvidence.Applied(observation))memory.StompApplied++;if(MetaBot.Model.WalkerDamageEvidence.Applied(observation)&&d.HealthLost>0)memory.StompHpHits++;}
                if(classification==WalkerDamageClassification.ExactStompAbility&&MetaBot.Model.WalkerDamageEvidence.Applied(observation))
                {if(identitySource=="Info.Ability.AbilityName")memory.StompNameApplied++;else if(identitySource=="Info.Ability.Designer")memory.StompDesignerApplied++;else if(identitySource=="Info.Ability.Schema")memory.StompSchemaApplied++;}
                if(classification==WalkerDamageClassification.UnknownWalkerDamage)memory.UnknownWalker++;
                uint? walker=new[]{observation.Attacker,observation.Inflictor,observation.Originator,observation.InfoAttacker}.FirstOrDefault(p=>p?.Walker==true)?.Handle;
                float? seen=walker is{} seenHandle&&actor.VisibleWalkerAt.TryGetValue(seenHandle,out var seenAt)?seenAt:null;
                float? telegraph=walker is{} castHandle&&actor.SeenStompUntil.TryGetValue(castHandle,out var until)?until:null;
                var ownedPosition=victim.Position;
                EvidenceJournalWorker.EnqueueDiagnostic("N5_WALKER_DAMAGE_EVIDENCE",new{actor=actor.Handle,life=actor.Life,tick=GlobalVars.TickCount,
                    time=GlobalVars.CurTime,clock=GameRules.GameClock,eventOrdinal=memory.Events,classification=classification.ToString(),countsAsAppliedHit=MetaBot.Model.WalkerDamageEvidence.Applied(observation),
                    observation,stompIdentitySource=identitySource,slamIdentityFix=WalkerSlamIdentityFixEnabled,lastAdmittedWalkerAt=seen,admittedStompUntil=telegraph,ownPosition=new{x=ownedPosition.X,y=ownedPosition.Y,z=ownedPosition.Z},
                    policyInput=false,scope="existing native DamageTaken on owned victim; exact ability identity or explicitly unknown Walker attack; no hit inferred from amount/cadence/geometry"});
            }
        }
        catch(Exception ex)
        {
            memory.Errors++;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_WALKER_DAMAGE_EVIDENCE_ERROR",new{actor=actor.Handle,life=actor.Life,tick=GlobalVars.TickCount,
                error=ex.GetType().Name,ex.Message,policyInput=false,scope="native damage identity capture failed; zero confirmed hits is not a zero-hit certificate"});
        }
        if(GlobalVars.CurTime>=memory.NextReceipt){memory.NextReceipt=GlobalVars.CurTime+1;EmitWalkerDamageSummary(actor,memory,"periodic");}
    }
    private static void EmitWalkerDamageSummary(Actor actor,WalkerDamageMemory memory,string phase)
    {
        if(memory.Life==0)return;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_WALKER_DAMAGE_COVERAGE",new{actor=actor.Handle,life=phase=="life-end"?memory.Life:actor.Life,lastDamageLife=memory.Life,tick=GlobalVars.TickCount,phase,
            ownedDamageEvents=memory.Events,positiveHpEvents=memory.HpLossEvents,expectedPositiveHpCallbacks=actor.HotDamageRecordCalls,
            callbackParityAtFinish=phase is "finish" or "removed"?(bool?)(memory.HpLossEvents==actor.HotDamageRecordCalls):null,infoMissing=memory.InfoMissing,captureErrors=memory.Errors,walkerEvents=memory.WalkerEvents,
            slamIdentityFix=WalkerSlamIdentityFixEnabled,nameAppliedStompHits=memory.StompNameApplied,designerAppliedStompHits=memory.StompDesignerApplied,schemaAppliedStompHits=memory.StompSchemaApplied,exactStompEvents=memory.StompEvents,appliedStompHits=memory.StompApplied,hpDamagingStompHits=memory.StompHpHits,unknownWalkerEvents=memory.UnknownWalker,
            policyInput=false,scope="cumulative actor counters across lives: take final/max, never sum periodic rows; independent of binary sampling; callback parity only final; worker loss or missing/unknown identity qualifies any zero claim"});
    }
    private static void CloseWalkerDamageEvidence(Actor actor,string phase)
    {
        if(!WalkerDamageEvidenceEnabled)return;
        var memory=WalkerDamageMemories.GetValue(actor,_=>new());if(memory.Life==0)memory.Life=actor.Life;
        EmitWalkerDamageSummary(actor,memory,phase);
    }
    private static void FinishWalkerDamageEvidence()
    {
        if(!WalkerDamageEvidenceEnabled)return;
        foreach(var actor in Actors.Values)
            CloseWalkerDamageEvidence(actor,"finish");
    }
}
