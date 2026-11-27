using System.Reflection;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
namespace Bot.Replay.Production;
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
    internal static ReplayRow ExecuteRecorded(ControllerFrame f,JsonElement profile,JsonElement state,JsonElement planned,JsonElement route)
    {
        ResetPass();Input.Set(f);
        var a=new Actor(JsonDocument.Parse(profile.GetRawText()),f.Actor,"offline-no-io");Actors[f.Actor]=a;
        RestoreRecorded(a,state,planned,route);
        // Execute must retain the explicitly restored state, not reinitialise it from scenario defaults.
        return Execute(f with{Reset=false},profile);
    }
}
