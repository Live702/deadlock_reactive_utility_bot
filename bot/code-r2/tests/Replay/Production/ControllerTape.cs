using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MetaBot.Decision.Activities;
namespace Bot.Replay.Production;
public sealed record ControllerProfile(string Kind,string Run,uint Actor,uint Life,string ProfileId,string Sha256,JsonElement Profile);
public sealed record ControllerEnvelope(string Kind,ControllerFrame Frame);
public sealed class ControllerDriver
{
    private readonly Dictionary<(string Run,uint Actor,uint Life,string Id),JsonElement> profiles=[];
    private readonly Dictionary<uint,(uint Life,int Tick,int Phase,int Ordinal)> previous=[];
    private readonly HashSet<uint> tainted=[];
    public ControllerDriver(){if(TowerReplayScope.UnsupportedReason is null)ProductionSubject.ResetPass();}
    public static string ProfileHash(JsonElement profile)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(TapeJson.Write(profile))));
    public void AddProfile(ControllerProfile profile)
    {
        if(profile.Kind!="profile"||profile.Actor==0||profile.Life==0||string.IsNullOrEmpty(profile.ProfileId)||ProfileHash(profile.Profile)!=profile.Sha256)
            throw new InvalidDataException("Invalid profile definition/hash");
        var key=(profile.Run,profile.Actor,profile.Life,profile.ProfileId);
        if(profiles.Keys.Any(k=>k.Run==profile.Run&&k.Actor==profile.Actor&&k.Life==profile.Life))
            throw new InvalidDataException("Profile must be emitted exactly once per actor/life");
        profiles.Add(key,profile.Profile.Clone());
    }
    public ReplayRow Step(ControllerFrame f)
    {
        if(TowerReplayScope.UnsupportedReason is{} unsupported)return Missing(f,[unsupported]);
        if(f.Schema!=ControllerFrame.Version||f.Actor==0||f.Life==0||f.Tick<0||f.Phase<0||f.Ordinal<0||
            !float.IsFinite(f.CurTime)||!float.IsFinite(f.FrameTime)||f.FrameTime<0)
            throw new InvalidDataException("Invalid real-controller identity/clock/schema");
        if(previous.TryGetValue(f.Actor,out var prior)&&(f.Life<prior.Life||(f.Tick,f.Phase,f.Ordinal).CompareTo((prior.Tick,prior.Phase,prior.Ordinal))<=0))
            throw new InvalidDataException("Duplicate or reversed callback identity");
        previous[f.Actor]=(f.Life,f.Tick,f.Phase,f.Ordinal);
        if(f.Reset)tainted.Remove(f.Actor);
        if(!f.Complete||f.MissingInputs.Length>0||tainted.Contains(f.Actor))
        {tainted.Add(f.Actor);return Missing(f,f.MissingInputs.Length>0?f.MissingInputs:["state after uncovered callback"]);}
        if(!profiles.TryGetValue((f.Run,f.Actor,f.Life,f.ProfileId),out var profile))
        {tainted.Add(f.Actor);return Missing(f,["profile definition/hash"]);}
        try{return ProductionSubject.Execute(f,profile);}
        catch(MissingAnswer error){tainted.Add(f.Actor);return Missing(f,[error.Message]);}
    }
    private static ReplayRow Missing(ControllerFrame f,string[] reasons)=>new("leash-slice-trace-v1",f.Run,f.Actor,f.Life,f.Tick,f.Phase,f.Ordinal,"UNCOVERED",reasons,null,null,[],null,Channel.None,0);
    public IEnumerable<ReplayRow> Read(string path)
    {
        foreach(string line in File.ReadLines(path))
        {
            if(string.IsNullOrWhiteSpace(line))continue;
            using var doc=JsonDocument.Parse(line);
            string? kind=doc.RootElement.GetProperty("Kind").GetString();
            if(kind=="profile"){AddProfile(TapeJson.Read<ControllerProfile>(line));continue;}
            if(kind!="frame")throw new InvalidDataException("Unsupported controller tape record; historical/boundary packets need their own validated importer");
            yield return Step(TapeJson.Read<ControllerEnvelope>(line).Frame);
        }
    }
}
