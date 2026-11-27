using System.Numerics;
using System.Reflection;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Decision.Fixtures;
using MetaBot.Model;
public sealed partial class FirstBot
{
    private JsonDocument? twelveConfig;private readonly Dictionary<LeashingSeat,Vector3> twelveSnaps=new();private readonly Dictionary<uint,float> twelveRadii=new();
    private TwelveBirthGeometry twelveGeometry=new();private readonly Dictionary<uint,Vector3> twelveCreated=new(),twelveInitialized=new();
    private float? twelveStart;private float nextTwelveSummary;private int twelveSnapIndex,twelveSnapFailures;private float trustedRadius;private float trustedMinZ,trustedMaxZ;
    private static IEnumerable<CCitadelPlayerPawn> TwelveHeroes()
    {
        // The identity inventory stores plain CBaseEntity wrappers. Resolve the
        // full packed handle through the typed API; OfType would silently omit all.
        foreach(var candidate in NativeCandidateInventory.For(NativeCandidateInventory.Hero))
            if(CBaseEntity.FromHandle<CCitadelPlayerPawn>(candidate.EntityHandle) is{IsValid:true} pawn)yield return pawn;
    }
    private void StopTwelveIfFailed()
    {
        if(!TwelveFixtureRuntime.Failed||_quitRequested)return;
        _quitRequested=true;_inputs.Clear();try{Cleanup();LeashAiGuard.Restore();}finally{PluginFrameCosts.EndWindow();EvidenceJournalWorker.DrainForQuit();Server.ExecuteCommand("quit");}
    }
    private void RecordTwelveInitialization(CCitadelPlayerPawn pawn)
    {
        if(twelveInitialized.ContainsKey(pawn.EntityHandle))return;
        bool valid=pawn.BodyComponent?.SceneNode is{IsValid:true}&&float.IsFinite(pawn.Position.LengthSquared());
        if(valid)twelveInitialized.Add(pawn.EntityHandle,pawn.Position);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_INITIALIZATION_CALLBACK",new{runId=TwelveFixtureRuntime.RunId,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,
            pawn=pawn.EntityHandle,controller=pawn.Controller?.EntityHandle,slot=pawn.Controller?.Slot,valid,position=valid?Point(pawn.Position):null,
            scope="earliest observed initialized callback, may precede owned insertion; no native readiness or seat invented"});
    }
    private bool AdvanceTwelveFixture()
    {
        try
        {
            if(TwelveFixtureRuntime.Failed){StopTwelveIfFailed();return false;}
            if(twelveStart==null)
            {
                if(!LeashingNativeController.Enabled||!LeashAiGuard.NativeAim||Environment.GetEnvironmentVariable("N5_TWELVE_BIRTHS_APPROVED")!="1"&&Environment.GetEnvironmentVariable("N5_TWELVE_VALIDATE_ONLY")!="1")throw new InvalidOperationException("Explicit Valve-aim twelve mode and reviewed birth approval required");
                if(Server.MapName!="dl_midtown"||_owned.Count!=0||TwelveHeroes().Any(p=>p.IsValid))throw new InvalidOperationException("Empty sourced map required before twelve setup");
                using var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.LeashTwelve")??throw new InvalidOperationException("twelve profile missing");twelveConfig=JsonDocument.Parse(stream);
                twelveStart=GlobalVars.CurTime;
                EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_SETUP",new{runId=TwelveFixtureRuntime.RunId,start=twelveStart,expected=12,profile=twelveConfig.RootElement.Clone(),approval="explicit reviewed-birth launch flag, not prior navigation-anchor authority",phaseRule="seat index/64seconds; maximum11ticks; one planning actor per tick",nativeActions="Valve aim and engine abilities possible; no left-click enforcement claim"});
            }
            if(!LeashAiGuard.Verify())throw new InvalidOperationException("native AI guard failed");
            if(!TwelveFixtureRuntime.Ready&&GlobalVars.CurTime-twelveStart.Value>15)throw new InvalidOperationException("READY12 not reached within15s of fixture start");
            LaneGeometryCatalog.Update();if(!new[]{1,4,6}.All(LaneGeometryCatalog.Current.ContainsKey))return false;
            if(!twelveGeometry.Advance())return false;
            StructureIdentityInventory.Prime();NativeCandidateInventory.Prime();
            var expected=LeashingFixture.TwelveSeats.ToArray();
            // One nearest-point validation per simulation callback; never search replacement seeds.
            if(twelveSnapIndex<expected.Length)
            {
                var seat=expected[twelveSnapIndex];var entry=twelveConfig!.RootElement.GetProperty("seats").EnumerateArray().Single(e=>e.GetProperty("team").GetInt32()==seat.Team&&e.GetProperty("lane").GetInt32()==seat.Lane&&e.GetProperty("ordinal").GetInt32()==seat.Ordinal);
                var xyz=entry.GetProperty("xyz");var seed=new Vector3(xyz[0].GetSingle(),xyz[1].GetSingle(),xyz[2].GetSingle());
                var snap=Nav.GetNearestPoint(seed,maxDistance:500,hull:0);var lane=LaneGeometryCatalog.Current[seat.Lane];var guardian=ApprovedGroundMovement.ClassifierReference.Guardian(seat.Lane,seat.Team)??throw new InvalidOperationException("public Guardian reference absent");
                InvalidOperationException RejectBirth(string check,Vector3? observed,float? distance)
                {
                    static float? F(float value)=>float.IsFinite(value)?value:null;
                    static object? V(Vector3? value)=>value is{} p?new{x=F(p.X),y=F(p.Y),z=F(p.Z)}:null;
                    EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_BIRTH_CHECK_FAILURE",new{
                        runId=TwelveFixtureRuntime.RunId,check,seat,seed=V(seed),snapped=V(observed),
                        displacement=distance is{} d?F(d):null,hasSnap=observed.HasValue,
                        snapRadius=500,maximumDisplacement=50,guardian=V(guardian),
                        scope="one existing fixed-seed query; failure-only receipt; all existing vetoes retained"});
                    return new InvalidOperationException("fixed birth "+check+": "+seat.Mode);
                }
                bool validateAll=Environment.GetEnvironmentVariable("N5_TWELVE_VALIDATE_ONLY")=="1";
                string? failure=FixedBirthSnapChecks.Failure(seed,snap,lane,seat.Team,guardian,ApprovedGroundMovement.ClassifierReference,seat.Lane);
                if(validateAll)EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_SNAP_VALIDATION",new{runId=TwelveFixtureRuntime.RunId,seat,passed=failure==null,check=failure??"all-five-passed",created=0,scope="diagnostic snap guards only; no body/touch/birth certification"});
                if(failure!=null)
                {
                    var rejection=RejectBirth(failure,snap,snap is{} failed?Vector3.Distance(failed,seed):null);
                    if(!validateAll)throw rejection;
                    twelveSnapFailures++;twelveSnapIndex++;return false;
                }
                var point=snap!.Value;
                twelveSnaps.Add(seat,point);twelveSnapIndex++;
                EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_BIRTH_SNAP",new{runId=TwelveFixtureRuntime.RunId,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,hull=0,snapRadius=500,maximumDisplacement=50,seat,seed=Point(seed),snapped=Point(point),displacement=Vector3.Distance(seed,point),source=entry.GetProperty("source").GetString(),groundAuthority="reviewed seed and sourced Guardian groundZ; native hull0 nearest point; frozen rail exclusion",approval="review required; no alternate spawn search"});return false;
            }
            if(Environment.GetEnvironmentVariable("N5_TWELVE_VALIDATE_ONLY")=="1")
            {
                EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_SNAP_VALIDATION_COMPLETE",new{runId=TwelveFixtureRuntime.RunId,evaluated=twelveSnapIndex,passed=twelveSnaps.Count,failed=twelveSnapFailures,created=0,ready12=false,policyCommands=0,scope="all fixed seeds examined; no bot creation; actual hull/touch/common-pose validation remains pending"});
                _quitRequested=true;Cleanup();LeashAiGuard.Restore();PluginFrameCosts.EndWindow();EvidenceJournalWorker.DrainForQuit();Server.ExecuteCommand("quit");return false;
            }
            // Reconcile initialization before adding the next actor. Ordinal0 is normally created first for actual own bounds.
            foreach(var b in TwelveFixtureRuntime.Roster.Bindings.ToArray())
            {
                var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(b.Pawn);
                if(pawn is not{IsValid:true})continue;
                if(!pawn.IsAlive&&!b.Dead)
                {
                    if(_owned.TryGetValue(b.Pawn,out var dead))dead.Ready=false;
                    _inputs.Remove(b.Slot);LeashingNativeController.SuspendTwelvePawn(b.Pawn);TwelveFixtureRuntime.Registered.Remove(b.Pawn);
                    TwelveFixtureRuntime.Receipt("DIED",b,new{tick=GlobalVars.TickCount,time=GlobalVars.CurTime});
                }
                bool revived=TwelveFixtureRuntime.Roster.Alive(b.Pawn,pawn.IsAlive);
                if(revived){LeashingNativeController.Deleted(b.Pawn);_inputs.Remove(b.Slot);if(_owned.TryGetValue(b.Pawn,out var old))old.Ready=false;TwelveFixtureRuntime.Receipt("REVIVED",TwelveFixtureRuntime.Roster.Bindings.Single(x=>x.Pawn==b.Pawn),new{cause="same pawn alive transition"});}
                if(!pawn.IsAlive||!TwelveFixtureRuntime.Roster.TryPawn(b.Pawn,out var current)||current.Ready||!current.Initialized)continue;
                ReadyTwelvePawn(pawn,current);
            }
            foreach(var hero in TwelveHeroes().Where(p=>p.IsValid))
            {
                if(TwelveFixtureRuntime.Roster.TryPawn(hero.EntityHandle,out _))continue;
                if(hero.Controller is{} controller&&TwelveFixtureRuntime.Roster.TryController(controller.EntityHandle,out _)){TryTwelveRebind(hero);continue;}
                throw new InvalidOperationException("unregistered hero/controller in twelve fixture");
            }
            if(!TwelveFixtureRuntime.Ready)
            {
                var missing=expected.OrderBy(s=>s.Ordinal).ThenBy(s=>s.Team).ThenBy(s=>s.Lane).Where(s=>!TwelveFixtureRuntime.Roster.TrySeat(s,out _)).ToArray();
                if(missing.Length>0)
                {
                    var seat=missing[0];if(seat.Ordinal==1&&trustedRadius<=0)return false;
                    if(trustedRadius>0)ValidateAllTwelveSnaps();
                    var point=twelveSnaps[seat];if(trustedRadius>0)ValidateTwelveOccupancy(point,trustedRadius,0,seat.Team);
                    var pawn=Bots.Add(Heroes.Inferno,seat.Team,point,BotDifficulty.Easy,assignLane:false);if(pawn==null){Log("twelve-add-retry",new{seat,reason="native creation refused; only this missing seat retried"});return false;}
                    // Own the pawn immediately, including a malformed return, for ordinary cleanup.
                    _owned[pawn.EntityHandle]=new(){Start=point,Goal=point,Mode=seat.Mode,Seat=seat,IntendedLane=seat.Lane,Ready=false,LastProgress=GlobalVars.CurTime};BotOwnership.Register(pawn.EntityHandle,false,BotDifficulty.Easy);
                    var controller=pawn.Controller;if(controller==null||!TwelveFixtureRuntime.Roster.Bind(seat,pawn.EntityHandle,controller.EntityHandle,controller.Slot))throw new InvalidOperationException("seat binding refused: "+TwelveFixtureRuntime.Roster.LastRejection);
                    if(_initialized.Contains(pawn.EntityHandle))TwelveFixtureRuntime.Roster.Initialized(pawn.EntityHandle);
                    bool assigned=pawn.SetBotLane((LaneColor)seat.Lane);
                    if(pawn.BodyComponent?.SceneNode is not{IsValid:true}||pawn.TeamNum!=seat.Team||Vector3.Distance(pawn.Position,point)>50)throw new InvalidOperationException("created pawn team/lane/position readback mismatch");
                    twelveCreated[pawn.EntityHandle]=pawn.Position;
                    TwelveFixtureRuntime.Receipt("CREATED",TwelveFixtureRuntime.Roster.Bindings.Single(b=>b.Pawn==pawn.EntityHandle),new{requested=Point(point),actual=Point(pawn.Position),hero="Infernus",difficulty="Easy",assigned,laneReadback=(int)pawn.BotLane,controllerLane=(int)controller.AssignedLane,initialOnly=true});return false;
                }
                if(TwelveFixtureRuntime.Roster.Complete&&TwelveFixtureRuntime.Registered.Count==12)
                {
                    if(TwelveHeroes().Count(p=>p.IsValid)!=12)throw new InvalidOperationException("initial pawn cardinality is not12");
                    foreach(var b in TwelveFixtureRuntime.Roster.Bindings)ValidateTwelveOccupancy(CBaseEntity.FromHandle<CCitadelPlayerPawn>(b.Pawn)!.Position,twelveRadii[b.Pawn],b.Pawn,b.Seat.Team);
                    EmitTwelveCommonPose();
                    TwelveFixtureRuntime.Ready=true;EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_READY12",new{runId=TwelveFixtureRuntime.RunId,readyAt=GlobalVars.CurTime,fixtureStart=twelveStart,seats=TwelveFixtureRuntime.Roster.Bindings.ToArray(),nativeAi=Bots.AiEnabled,initialRegisterCount=12,scope="native readiness and non-overlap only, not smoke/frame/fidelity acceptance"});
                }
            }
            if(GlobalVars.CurTime>=nextTwelveSummary){nextTwelveSummary=GlobalVars.CurTime+1;TwelveFixtureRuntime.FlushPerception();}
            return TwelveFixtureRuntime.Ready;
        }
        catch(Exception error){TwelveFixtureRuntime.Fail(error.Message,new{stage="staged fixture",created=_owned.Count,snapped=twelveSnaps.Count});StopTwelveIfFailed();return false;}
    }
    private void ValidateAllTwelveSnaps()
    {
        var pairs=twelveSnaps.ToArray();for(int i=0;i<pairs.Length;i++)for(int j=i+1;j<pairs.Length;j++)if(!BirthSeparation.Clear(pairs[i].Value,trustedRadius,pairs[j].Value,trustedRadius))throw new InvalidOperationException("actual snapped birth pair overlaps conservative own hulls: "+pairs[i].Key.Mode+" / "+pairs[j].Key.Mode);
    }
    private void EmitTwelveCommonPose()
    {
        var bodies=new List<(SeatBinding Binding,Vector3 Position,BirthBounds Hull,float Radius)>();
        foreach(var binding in TwelveFixtureRuntime.Roster.Bindings)
        {
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(binding.Pawn);
            if(pawn is not{IsValid:true,IsAlive:true}||!TwelveBirthGeometry.TryRead(pawn,"hero",out var hull)||!BirthSeparation.TryOrientedRadius(hull.Min,hull.Max,hull.Rotation,out float radius))throw new InvalidOperationException("final common pose/hull unavailable");
            twelveGeometry.Validate(pawn.Position,radius,hull.Min.Z,hull.Max.Z,pawn.EntityHandle,binding.Seat.Team);
            bodies.Add((binding,pawn.Position,hull,radius));
        }
        float minimum=float.PositiveInfinity;int pairs=0;
        for(int i=0;i<bodies.Count;i++)for(int j=i+1;j<bodies.Count;j++)
        {
            var a=bodies[i];var b=bodies[j];pairs++;
            float gap=Vector2.Distance(new(a.Position.X,a.Position.Y),new(b.Position.X,b.Position.Y))-a.Radius-b.Radius-16;minimum=Math.Min(minimum,gap);
            if(!BirthSeparation.Clear(a.Position,a.Radius,b.Position,b.Radius))throw new InvalidOperationException("final simultaneous pawn envelopes overlap");
        }
        if(pairs!=66)throw new InvalidOperationException("final pair cardinality is not66");
        EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_COMMON_POSE",new{runId=TwelveFixtureRuntime.RunId,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,pairs,minimumSignedGap=minimum,
            bodies=bodies.Select(b=>new{seat=b.Binding.Seat,pawn=b.Binding.Pawn,controller=b.Binding.Controller,slot=b.Binding.Slot,generation=b.Binding.Generation,position=Point(b.Position),mins=Point(b.Hull.Min),maxs=Point(b.Hull.Max),rotation=Point(b.Hull.Rotation),absoluteScale=b.Hull.AbsoluteScale,radius=b.Radius,initialized=twelveInitialized.TryGetValue(b.Binding.Pawn,out var at)?Point(at):null}).ToArray(),
            scope="one game-thread pose set; conservative envelopes; trigger/vent completeness UNKNOWN, not a full volume certificate"});
    }
    private void ValidateTwelveOccupancy(Vector3 point,float radius,uint except,int birthTeam)
    {
        // Provisional same-hero envelope before creation; every actual body is checked again.
        if(except==0)twelveGeometry.Validate(point,radius,trustedMinZ,trustedMaxZ,0,birthTeam);
        foreach(var pawn in TwelveHeroes().Where(p=>p.IsValid&&p.EntityHandle!=except))
        {
            float other=twelveRadii.GetValueOrDefault(pawn.EntityHandle,trustedRadius);if(other<=0||!BirthSeparation.Clear(point,radius,pawn.Position,other))throw new InvalidOperationException("birth/live pawn overlap or missing bounds");
        }
    }
    private void ReadyTwelvePawn(CCitadelPlayerPawn pawn,SeatBinding b)
    {
        if(pawn.Controller is not{} controller||controller.EntityHandle!=b.Controller||controller.Slot!=b.Slot||pawn.TeamNum!=b.Seat.Team||pawn.HeroID!=Heroes.Inferno||!pawn.SetBotLane((LaneColor)b.Seat.Lane)||(int)pawn.BotLane!=b.Seat.Lane)throw new InvalidOperationException("ready native identity/lane readback failed");
        var collision=pawn.Collision;if(collision is not{IsValid:true}||!TwelveBirthGeometry.TryRead(pawn,"hero",out var hull)||Nav.GetHull(pawn)!=0||!BirthSeparation.TryOrientedRadius(hull.Min,hull.Max,hull.Rotation,out float radius))throw new InvalidOperationException("own Infernus bounds/orientation missing/invalid; no second birth authority");
        if(b.Generation==1)
        {
            if(!twelveInitialized.TryGetValue(pawn.EntityHandle,out var earliest)||Vector3.Distance(earliest,twelveSnaps[b.Seat])>50)throw new InvalidOperationException("initialized placement differs from supplied snap; no relocation repair");
            if(!twelveInitialized.TryGetValue(pawn.EntityHandle,out var initializedAt))throw new InvalidOperationException("earliest initialized pose missing");
            TwelveFixtureRuntime.Receipt("INITIALIZED_POSE",b,new{tick=GlobalVars.TickCount,time=GlobalVars.CurTime,supplied=Point(twelveSnaps[b.Seat]),created=twelveCreated.TryGetValue(b.Pawn,out var cp)?Point(cp):null,initialized=Point(initializedAt),actualReadyPose=Point(pawn.Position),controllerLane=(int)controller.AssignedLane,botLane=(int)pawn.BotLane,absoluteScale=hull.AbsoluteScale,hull=Nav.GetHull(pawn),displacementFromSnap=Vector3.Distance(initializedAt,twelveSnaps[b.Seat]),readyDriftFromInitialized=Vector3.Distance(pawn.Position,initializedAt)});
        }
        if(b.Generation==1)twelveGeometry.Validate(pawn.Position,radius,hull.Min.Z,hull.Max.Z,pawn.EntityHandle,b.Seat.Team);
        TwelveFixtureRuntime.Receipt("HULL",b,new{mins=Point(collision.Mins),maxs=Point(collision.Maxs),rotation=Point(pawn.Rotation),radius,authority=pawn.Rotation.X==0&&pawn.Rotation.Z==0?"verified upright horizontal enclosing circle":"conservative full3D enclosing radius"});
        twelveRadii[pawn.EntityHandle]=radius;if(trustedRadius<=0){trustedRadius=radius;trustedMinZ=hull.Min.Z;trustedMaxZ=hull.Max.Z;ValidateAllTwelveSnaps();}
        if(b.Generation==1)ValidateTwelveOccupancy(pawn.Position,radius,pawn.EntityHandle,b.Seat.Team);
        if(!TwelveFixtureRuntime.Roster.Ready(pawn.EntityHandle,pawn.TeamNum,(int)pawn.BotLane))throw new InvalidOperationException("ready binding refused");
        _owned[pawn.EntityHandle].Ready=true;BotOwnership.MarkInitialized(pawn.EntityHandle);LeashingNativeController.Register(pawn,b.Seat.Lane);if(TwelveFixtureRuntime.Failed)throw new InvalidOperationException(TwelveFixtureRuntime.Failure);
    }
    private bool TryTwelveRebind(CCitadelPlayerPawn pawn)
    {
        if(pawn.Controller is not{} controller||!TwelveFixtureRuntime.Roster.TryController(controller.EntityHandle,out var old))return false;
        if(old.Pawn==pawn.EntityHandle)return true;
        if(old.Pawn!=0)
        {
            var previous=CBaseEntity.FromHandle<CCitadelPlayerPawn>(old.Pawn);if(previous is{IsValid:true,IsAlive:true})throw new InvalidOperationException("two live pawns on one seat controller");
            TwelveFixtureRuntime.Registered.Remove(old.Pawn);LeashingNativeController.Deleted(old.Pawn);_owned.Remove(old.Pawn);_inputs.Remove(old.Slot);BotOwnership.Remove(old.Pawn);TeamKnowledge.Remove(old.Pawn);_initialized.Remove(old.Pawn);TwelveFixtureRuntime.Roster.RetirePawn(old.Pawn);twelveRadii.Remove(old.Pawn);
        }
        if(!TwelveFixtureRuntime.Roster.Bind(old.Seat,pawn.EntityHandle,controller.EntityHandle,controller.Slot))throw new InvalidOperationException("respawn binding refused: "+TwelveFixtureRuntime.Roster.LastRejection);
        _owned[pawn.EntityHandle]=new(){Start=pawn.Position,Goal=pawn.Position,Mode=old.Seat.Mode,Seat=old.Seat,IntendedLane=old.Seat.Lane,Ready=false,LastProgress=GlobalVars.CurTime};BotOwnership.Register(pawn.EntityHandle,false,BotDifficulty.Easy);
        if(_initialized.Contains(pawn.EntityHandle))TwelveFixtureRuntime.Roster.Initialized(pawn.EntityHandle);
        TwelveFixtureRuntime.Receipt("REBIND",TwelveFixtureRuntime.Roster.Bindings.Single(b=>b.Pawn==pawn.EntityHandle),new{oldPawn=old.Pawn,cause="same verified controller; no initial creation/relocation"});return true;
    }
    private void TwelveDeleted(uint handle)
    {
        if(TwelveFixtureRuntime.Roster.TryPawn(handle,out _)){TwelveFixtureRuntime.Roster.RetirePawn(handle);TwelveFixtureRuntime.Registered.Remove(handle);twelveRadii.Remove(handle);return;}
        if(TwelveFixtureRuntime.Roster.TryController(handle,out var binding))
        {
            LeashingNativeController.Deleted(binding.Pawn);_owned.Remove(binding.Pawn);_inputs.Remove(binding.Slot);BotOwnership.Remove(binding.Pawn);TwelveFixtureRuntime.Roster.DeleteController(handle);TwelveFixtureRuntime.Fail("seat controller deleted",new{binding});
        }
    }
}
