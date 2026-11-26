using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Decision.Fixtures;
internal static class TwelveFixtureRuntime
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_LEASH_TWELVE")=="1";
    internal static SeatRoster Roster=new(LeashingFixture.TwelveSeats.ToArray());
    internal static bool Ready,Failed;internal static string Failure="";
    internal static int Expected=>Enabled?12:6;
    internal static readonly string RunId=Environment.GetEnvironmentVariable("N5_LEASH_RUN_ID")??"unlabelled";
    internal static readonly Dictionary<uint,uint> Registered=new();
    internal static void Reset(){Roster=new(LeashingFixture.TwelveSeats.ToArray());Ready=Failed=false;Failure="";Registered.Clear();Perceptions.Clear();}
    internal static void Fail(string reason,object detail)
    {if(Failed)return;Failed=true;Ready=false;Failure=reason;EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_FAILURE",new{runId=RunId,reason,detail});EvidenceJournalWorker.Invalidate("twelve fixture: "+reason);}
    internal static void Receipt(string kind,SeatBinding b,object detail)=>EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_"+kind,new{runId=RunId,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,seat=b.Seat,pawn=b.Pawn,controller=b.Controller,slot=b.Slot,generation=b.Generation,b.Initialized,b.Ready,detail});
    internal static string PersonaHash(string name)
    {using var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.Persona."+name)??throw new InvalidOperationException("persona absent");return Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();}
    private sealed class Counts{internal long Candidates,Visible,Unknown,Hidden,Admitted,Passes;}
    private static readonly Dictionary<(uint Actor,string Consumer),Counts> Perceptions=new();
    internal static void Perception(uint actor,string consumer,int candidates,int visible,int unknown,int hidden,int admitted)
    {if(!Enabled)return;var k=(actor,consumer);if(!Perceptions.TryGetValue(k,out var c))Perceptions[k]=c=new();c.Passes++;c.Candidates+=candidates;c.Visible+=visible;c.Unknown+=unknown;c.Hidden+=hidden;c.Admitted+=admitted;}
    internal static void FlushPerception()=>EvidenceJournalWorker.EnqueueDiagnostic("N5_TWELVE_PERCEPTION",new{runId=RunId,scope="diagnostic counters only, never policy absence/fact authority",seats=Roster.Bindings.ToArray(),consumers=Perceptions.Select(p=>new{actor=p.Key.Actor,consumer=p.Key.Consumer,p.Value.Passes,p.Value.Candidates,p.Value.Visible,p.Value.Unknown,p.Value.Hidden,p.Value.Admitted}).ToArray(),budget=TeamKnowledge.Counters()});
}
