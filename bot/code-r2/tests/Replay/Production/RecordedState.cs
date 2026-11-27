using System.Reflection;
using MetaBot.Model;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
namespace Bot.Replay.Production;
internal sealed class ProductionExecutionException(Exception error):Exception(error.GetType().Name+": "+error.Message,error);
internal static partial class ProductionSubject
{
    private static void RestoreRecorded(Actor a,JsonElement state,JsonElement planned,JsonElement route)
    {
        var fields=Checkpoint.Fields(state);
        string[] required=["Handle","Team","Lane","Life","Decision","Activity","Focus","scene","parameters","runner","runnerRunning","runnerActivity","hold","hot","delegation","previousCommand","overBudget","WeaponBound","Range","Dps","Bullet"];
        foreach(string name in required)if(!fields.TryGetProperty(name,out _))throw new MissingAnswer("preState."+name);
        foreach(var property in fields.EnumerateObject())
        {
            string name=property.Name;
            var field=typeof(Actor).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic);
            if(field!=null){field.SetValue(a,Checkpoint.Read(field.FieldType,property.Value));continue;}
            switch(name)
            {
                case "scene":Checkpoint.Fill(a.Scene,property.Value);break;
                case "parameters":Checkpoint.Fill(a.Port.Parameters,property.Value);break;
                case "preview":Checkpoint.Fill(a.Preview,property.Value);break;
                case "overBudget":Checkpoint.AutoProperty(a.Port,"OverBudgetCost",property.Value);break;
                case "previousCommand":Checkpoint.AutoProperty(a.Port,"Command",property.Value);break;
                case "previousTargetChoice":Checkpoint.AutoProperty(a.Port,"TargetChoice",property.Value);break;
                case "runner":Checkpoint.Fill(a.Runner,property.Value);break;
                case "hold":Checkpoint.Fill(a.HoldHistory,property.Value);break;
                case "hot":Checkpoint.Fill(a.HotStove,property.Value);break;
                case "delegation":Checkpoint.Fill(a.Delegation,property.Value);break;
                case "scheduler":Checkpoint.Fill(Scheduler,property.Value);break;
                case "runnerRunning":case "runnerActivity":case "nativeAim":case "stopped":break;
                default:throw new MissingAnswer("unsupported preState key "+name);
            }
        }
        if(fields.GetProperty("runnerRunning").GetBoolean())
        {
            var kind=Checkpoint.Read<ActivityKind>(fields.GetProperty("runnerActivity"));
            var activity=a.Activities.SingleOrDefault(x=>x.Kind==kind)??throw new MissingAnswer("runner activity kind");
            Checkpoint.SetField(a.Runner,"current",activity);
        }
        else Checkpoint.SetField(a.Runner,"current",null);
        // A complete pointwise Tick checkpoint cannot borrow missing planned state from a different callback.
        string[] requiredPlanned=["Admitted","Targets","Combatants","Positions","Proposals","DangerTerms","CommitmentCosts","Options","ActivityTerms"];
        var plannedFields=Checkpoint.Fields(planned);
        foreach(string name in requiredPlanned)if(!plannedFields.TryGetProperty(name,out _))throw new MissingAnswer("plannedState."+name);
        foreach(var property in plannedFields.EnumerateObject())
        {
            var field=typeof(Actor).GetField(property.Name,BindingFlags.Instance|BindingFlags.NonPublic)
                ??throw new MissingAnswer("unsupported plannedState key "+property.Name);
            field.SetValue(a,Checkpoint.Read(field.FieldType,property.Value));
        }
        if(route.ValueKind==JsonValueKind.Null)a.Follower=null;
        else
        {
            var r=Checkpoint.Fields(route);var path=r.GetProperty("waypoints");
            a.Follower=new(){Index=r.GetProperty("Index").GetInt32(),IsFinished=r.GetProperty("IsFinished").GetBoolean(),ArriveRadius=r.GetProperty("ArriveRadius").GetSingle()};
            foreach(var point in path.EnumerateArray())a.Follower.Path.Waypoints.Add(new(Checkpoint.Read<System.Numerics.Vector3>(Checkpoint.Fields(point).GetProperty("Position"))));
        }
    }
    private static void RecordedOutputState(Actor actor)
    {
        if(UtilityBoundaryCapture.Current is not{} session)return;
        session.Add("replay-output-scene",actor.Scene);session.Add("replay-output-runner",actor.Runner);
        session.Add("replay-output-parameters",actor.Port.Parameters);session.Add("replay-output-running",actor.Runner.Running);
    }
    internal static ReplayRow ExecuteRecorded(ControllerFrame f,JsonElement profile,JsonElement state,JsonElement planned,JsonElement route)
    {
        ResetPass();Input.Set(f);
        var a=new Actor(JsonDocument.Parse(profile.GetRawText()),f.Actor,"offline-no-io");Actors[f.Actor]=a;
        RestoreRecorded(a,state,planned,route);
        // Execute must retain the explicitly restored state, not reinitialise it from scenario defaults.
        try
        {
            var row=Execute(f with{Reset=false},profile);
            if(!f.Plan)
            {
                RecordedOutputState(a);
                var node=System.Text.Json.Nodes.JsonNode.Parse(row.Controller!.Value.GetRawText())!.AsObject();
                node["NativeChosen"]=a.NativeChosen;node["NativeAdmissionTick"]=a.NativeAdmissionTick;
                row=row with{Controller=JsonSerializer.SerializeToElement(node,TapeJson.Options)};
            }
            return row;
        }
        catch(Exception error) when(error is not MissingAnswer){throw new ProductionExecutionException(error);}
    }
    internal static ReplayRow ExecuteRecordedCommand(ControllerFrame f,JsonElement profile,JsonElement state,JsonElement planned,JsonElement route,
        ScalarCommandIntent scalar,bool basePresent,bool guardStopped,bool windowEnded)
    {
        ResetPass();Input.Set(f);
        var actor=new Actor(JsonDocument.Parse(profile.GetRawText()),f.Actor,"offline-no-io");Actors[f.Actor]=actor;
        RestoreRecorded(actor,state,planned,route);
        bool previousStopped=LeashAiGuard.Stopped,previousWindow=PluginFrameCosts.RawWindowEnded;
        try
        {
            LeashAiGuard.Stopped=guardStopped;PluginFrameCosts.RawWindowEnded=windowEnded;
            try{ApplyNativeInput(f.Actor,scalar,new(){Base=basePresent?new object():null},f.Tick);}
            catch(Exception error) when(error is not MissingAnswer){throw new ProductionExecutionException(error);}
            if(f.Resolvers is{} answers&&Input.ResolverIndex!=answers.Length)throw new MissingAnswer("unconsumed native resolver answers");
            if(Input.SnapIndex!=f.Snaps.Length)throw new MissingAnswer("unconsumed native snap answers");
            RecordedOutputState(actor);
            var controller=JsonSerializer.SerializeToElement(new{actor.Focus,actor.Activity,actor.NativeChosen,actor.NativeAdmissionTick,actor.LastFace,actor.TargetAt},TapeJson.Options);
            return new("leash-slice-trace-v1",f.Run,f.Actor,f.Life,f.Tick,f.Phase,f.Ordinal,"COVERED",[],null,actor.Port.Command,
                actor.Options.ToArray(),null,actor.Runner.Released,actor.Runner.FaultCount,controller);
        }
        finally{LeashAiGuard.Stopped=previousStopped;PluginFrameCosts.RawWindowEnded=previousWindow;}
    }

    internal static (uint Chosen,int AdmissionTick,int Captures) ProbeCommandPrefix(bool basePresent,bool stopped,bool ended,bool resolved,bool valid,bool alive)
    {
        var frame=ControllerTests.Frame(64,123.25f,true) with{Apply=false};var profile=ControllerTests.Profile();
        ResetPass();Execute(frame,profile);
        var actor=Actors[frame.Actor];
        bool oldStopped=LeashAiGuard.Stopped,oldEnded=PluginFrameCosts.WindowEnded;
        try
        {
            LeashAiGuard.Stopped=stopped;PluginFrameCosts.WindowEnded=ended;
            if(!resolved)CBaseEntity.Entities.Remove(frame.Actor);
            else{var pawn=(CCitadelPlayerPawn)CBaseEntity.Entities[frame.Actor];pawn.IsValid=valid;pawn.IsAlive=alive;}
            ApplyNativeInput(frame.Actor,default,new(){Base=basePresent?new object():null},frame.Tick);
            return(actor.NativeChosen,actor.NativeAdmissionTick,Input.AimCaptures);
        }
        finally{LeashAiGuard.Stopped=oldStopped;PluginFrameCosts.WindowEnded=oldEnded;}
    }

}
