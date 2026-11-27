using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using MetaBot.Model;
namespace Bot.Replay.Production;
internal static partial class ProductionSubject
{
    internal static (JsonElement Packet,string ProfileLine) RecordConstructedPlan(bool retained=false,string bindStatus="AlreadyBound",bool actualHooks=false)
    {
        var f=ControllerTests.ExampleFrames()[0] with{Apply=false};var profile=ControllerTests.Profile();
        var tower=new ObservedEntity(4,3,new(1800,0,0),"Structure",Alive:true,Lane:1,StructureRange:1300,
            Fields:PolicyFields.MapPublic|PolicyField.VisibleResources,EvidenceAt:f.CurTime)
            {StructureRole="guardian",VisibleHealth=1000,VisibleMaximumHealth=1000};
        var observation=f.PlanObservation with{AdmittedEntities=f.PlanObservation.AdmittedEntities.Append(tower).ToArray()};
        f=f with{PlanObservation=observation,Inventory=[..f.Inventory,new(4,3,tower.Position,"guardian")],
            Executor=retained?MetaBot.Decision.Fixtures.LeashMovementExecutor.Delegation:f.Executor};
        f=f with{Pawn=f.Pawn with{PrimaryStatus=bindStatus,WeaponMapKeys=bindStatus=="Bound"?["secondary","primary"]:bindStatus=="MapEntryMissing"?["secondary","utility"]:null}};
        ResetPass();Input.Set(f);
        var a=new Actor(JsonDocument.Parse(profile.GetRawText()),f.Actor,"offline-no-io")
        {Team=f.Team,Lane=f.Lane,Life=f.Life,Executor=f.Executor,Home=f.Home,WeaponBound=bindStatus=="AlreadyBound",
            Range=f.Pawn.Range,Bullet=f.Pawn.BulletDamage,Dps=f.Pawn.BulletDamage*Math.Max(1,f.Pawn.Bullets)/f.Pawn.CycleTime};
        if(retained)
        {
            a.CommittedLife=f.Life;a.CommittedAt=f.CurTime;a.CommittedGoal=MetaBot.Decision.PositionEstimate.From(new(600,0,0),MetaBot.Decision.SourceId.Admission);
            a.Delegation.Update(f.Life,9999,1,f.Tick,f.CurTime,MetaBot.Decision.PositionEstimate.From(f.Pawn.Position,MetaBot.Decision.SourceId.OwnNative),a.CommittedGoal,true,false);
        }
        Actors[f.Actor]=a;Input.WeaponBoundBefore=a.WeaponBound;
        string raw=profile.GetRawText(),id=Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
        string sidecar=TapeJson.Write(new{schema="utility-boundary-profile-v1",actor=f.Actor,life=f.Life,profileId=id,profileSHA256=id,profileRawUtf8=raw,profile});
        var session=new UtilityBoundaryCapture.Session("Plan.End",1,0);UtilityBoundaryCapture.Current=session;
        try
        {
            session.Add("clocks",new{nativeTickCount=f.Tick,curTime=f.CurTime,frameTime=f.FrameTime});
            session.Add("profileRef",new{profileId=id});
        session.Add("preState",new{
            a.Handle,a.Controller,a.Team,a.Lane,a.Life,a.Decision,a.Activity,a.Focus,a.LastFace,a.TargetAt,a.EnteredAt,
            a.CommittedGoal,a.CommittedLife,a.CommittedAt,a.SelfPoseKnown,a.WasAlive,a.NextPlan,
            a.Front,a.FrontObservedTick,a.FrontObservedTime,a.FrontAuditId,a.Wave,a.OwnGuardian,a.EnemyGuardian,a.Home,
            a.Range,a.Dps,a.Bullet,a.WeaponBound,a.WeaponRangeVerified,
            scene=a.Scene,parameters=a.Port.Parameters,preview=a.Preview,overBudget=a.Port.OverBudgetCost,
            previousCommand=a.Port.Command,previousTargetChoice=a.Port.TargetChoice,
            runner=a.Runner,runnerRunning=a.Runner.Running,runnerActivity=a.Activity,
            hold=a.HoldHistory,hot=a.HotStove,a.HotView,a.HotLife,a.HotPending,a.HotCancelNative,a.HotTriggerTick,a.HotResponseTick,
            a.SeenStompUntil,a.VisibleWalkerAt,a.LastStructureDamage,a.StructureRetreatBonus,a.StructureIncomingBonus,a.StructureWindupBonus,a.StructureRouteCost,
            a.Executor,a.DelegationUrgentRevision,a.DelegationThreatOverride,delegation=a.Delegation,
            a.NativeAdmissionTick,a.NativeChosen,a.NativeInputTick,a.NativeInputCalls,a.NativeWorldMove,a.NextContext,
            a.NativeOrder,a.NativeFacingOrder,a.PathGoal,a.RouteActivity,a.NavLife,a.BootstrapDone,a.BootstrapActive,a.BootstrapAttempts,a.NeedsJump,a.NextPath,
            nativeAim=LeashAiGuard.NativeAim,stopped=LeashAiGuard.Stopped,scheduler=Scheduler});
            session.Add("plannedState",new{a.Admitted,a.Targets,a.Combatants,a.Positions,a.Proposals,a.PositionTrace,a.DangerTerms,
                a.CommitmentCosts,a.Options,a.ActivityTerms,a.ActivityApproximate,a.OptionTrace});
            session.Add("route",null);session.Add("laneGeometry",LaneGeometryCatalog.Current[f.Lane]);
            session.BeginWeaponBinding(a.WeaponBound);
            Input.UtilityReads=!actualHooks;
            if(actualHooks)HookPlan(a,(CCitadelPlayerPawn)CBaseEntity.Entities[f.Actor]);else Plan(a,(CCitadelPlayerPawn)CBaseEntity.Entities[f.Actor]);
            session.EndWeaponBinding(a.WeaponBound);
            session.Add("output",new{command=a.Port.Command,selected=LastSelection,options=a.Options,a.Focus});
            var packet=session.Finish(a.Handle,a.Life,a.Decision,f.Tick,f.CurTime);
            using var document=JsonDocument.Parse(packet.FormatOnWorker());
            return(document.RootElement.Clone(),sidecar);
        }
        finally{UtilityBoundaryCapture.Current=null;Input.UtilityReads=true;}
    }
}
internal static class RecordedFixtureTests
{
    internal static object Run()
    {
        var fixture=ProductionSubject.RecordConstructedPlan();
        string directory=Path.Combine(Path.GetTempPath(),"n5-provider-capture-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(directory);
        string profiles=Path.Combine(directory,"profiles.jsonl");File.WriteAllText(profiles,fixture.ProfileLine+"\n");
        File.WriteAllText(Path.Combine(directory,"packet.jsonl"),fixture.Packet.GetRawText()+"\n");
        var importer=new BoundaryImporter();importer.ReadProfiles(profiles);var actual=importer.Replay(fixture.Packet,"constructed-recorded-shape");
        int checks=0;
        void Verdict(JsonElement packet,string expected,string name)
        {
            var result=importer.Replay(packet,"constructed-recorded-shape");
            if(result.Verdict!=expected)throw new InvalidDataException(name+": "+TapeJson.Write(result));checks++;
        }
        Verdict(fixture.Packet,"PASS","ordinary recorded Plan");
        JsonElement Changed(Action<System.Text.Json.Nodes.JsonObject> change)
        {
            var node=System.Text.Json.Nodes.JsonNode.Parse(fixture.Packet.GetRawText())!.AsObject();change(node);
            return JsonSerializer.SerializeToElement(node,TapeJson.Options);
        }
        JsonElement Drop(string name)=>Changed(node=>
        {
            var taps=node["taps"]!.AsArray();
            for(int i=taps.Count-1;i>=0;i--)if(taps[i]!["name"]!.GetValue<string>()==name)taps.RemoveAt(i);
            for(int i=0;i<taps.Count;i++)taps[i]!["ordinal"]=i;
            node["inputs"]!["utilityTapCount"]=taps.Count;node["tapCapture"]!["count"]=taps.Count;
        });
        Verdict(Drop("runtime-guardian-range"),"UNCOVERED","dropped guardian answer");
        Verdict(Drop("pawn.EyePosition"),"UNCOVERED","dropped eye answer");
        Verdict(Drop("candidate.Position"),"UNCOVERED","dropped candidate position");
        Verdict(Changed(node=>{var snaps=node["inputs"]!["navSnaps"]!.AsArray();snaps.Add(snaps[0]!.DeepClone());}),"UNCOVERED","phantom snap");
        Verdict(Changed(node=>{var snaps=node["inputs"]!["navSnaps"]!.AsArray();var first=snaps[0]!.DeepClone();var last=snaps[^1]!.DeepClone();snaps[0]=last;snaps[^1]=first;}),"UNCOVERED","reordered snap");
        Verdict(Changed(node=>{var taps=node["taps"]!.AsArray();var extra=taps.First(t=>t!["name"]!.GetValue<string>()=="pawn.Position")!.DeepClone();extra["ordinal"]=taps.Count;taps.Add(extra);node["inputs"]!["utilityTapCount"]=taps.Count;node["tapCapture"]!["count"]=taps.Count;}),"UNCOVERED","extra known getter tap");
        var retained=ProductionSubject.RecordConstructedPlan(true);
        Verdict(retained.Packet,"PASS","retained ninth candidate recorded Plan");
        if(retained.Packet.GetProperty("inputs").GetProperty("navSnaps").GetArrayLength()!=9)throw new InvalidDataException("retained fixture did not exercise ninth snap");checks++;
        foreach(string status in new[]{"Bound","AbilityComponentUnavailable","PrimaryUnavailable","PrimaryInvalid","PrimarySchemaMismatch","VDataUnavailable","MapEntryMissing"})
        {
            var binding=ProductionSubject.RecordConstructedPlan(bindStatus:status);
            Verdict(binding.Packet,"PASS","weapon bind "+status);
        }
        var hooked=ProductionSubject.RecordConstructedPlan(actualHooks:true);
        File.WriteAllText(Path.Combine(directory,"actual-hook-packet.jsonl"),hooked.Packet.GetRawText()+"\n");
        Verdict(hooked.Packet,"PASS","actual n8 hook producer Plan");
        foreach(string status in new[]{"Bound","AbilityComponentUnavailable","PrimaryUnavailable","PrimaryInvalid","PrimarySchemaMismatch","VDataUnavailable","MapEntryMissing"})
            Verdict(ProductionSubject.RecordConstructedPlan(bindStatus:status,actualHooks:true).Packet,"PASS","actual n8 hook bind "+status);
        Verdict(ProductionSubject.RecordConstructedPlan(retained:true,actualHooks:true).Packet,"PASS","actual n8 hook ninth snap");
        Verdict(Changed(node=>{var tap=node["taps"]!.AsArray().First(t=>t!["name"]!.GetValue<string>()=="GlobalVars.CurTime")!;tap["value"]=1;}),"UNCOVERED","clock answer disagrees with entry");
        Verdict(Changed(node=>node["taps"]![0]!["name"]="unknown-native-read"),"UNCOVERED","unknown tap vocabulary");
        Verdict(Changed(node=>node["inputs"]!["ConstructedSnapOracle"]="first-null-then-query-plus12"),"UNCOVERED","recorded packet cannot enable constructed oracle");
        return new{verdict="PASS",checks,evidence=directory,readVocabulary=ReadVocabulary.Version,scope="provider-backed real Plan recording and pointwise replay; not native/game/perception coverage"};
    }
}
