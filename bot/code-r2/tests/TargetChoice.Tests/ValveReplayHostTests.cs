using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// Offline replay hosting (n1 14:4x): LaneGoal and DefendBase computed from recorded snapshots with the replica's own rules.
public class ValveReplayHostTests
{
 // One straight lane 1 along +y from team 2's base (y = -10000) to team 3's (y = +10000), nodes every 1000 u.
 static readonly Dictionary<int,Vector3[]> Lanes=new(){[1]=Enumerable.Range(-10,21).Select(i=>new Vector3(0,i*1000,0)).ToArray(),[4]=Enumerable.Range(-10,21).Select(i=>new Vector3(5000,i*1000,0)).ToArray()};
 static List<ValveReplayStructure> S(bool ownGuardianAlive=true)=>[
  new(2,"patron",true,new(0,-9500,0)),new(3,"patron",true,new(0,9500,0)),
  new(2,"guardian",ownGuardianAlive,new(0,-3000,0)),new(2,"walker",true,new(0,-6000,0)),
  new(3,"guardian",true,new(0,3000,0)),new(3,"walker",true,new(0,6000,0)),
  new(3,"guardian",true,new(5000,3000,0))];
 [Fact]public void AStructuresLaneIsTheNearestCenterline()
 {var h=new ValveReplayHost(Lanes);Assert.Equal(1,h.LaneOf(new(100,0,0)));Assert.Equal(4,h.LaneOf(new(4800,0,0)));}
 [Fact]public void TheHostedFrontIsSpec12()
 {
  var h=new ValveReplayHost(Lanes);
  Assert.Equal(-3000,h.Front(S(),2,1,0)!.Value.Y,1);                        // 0:00: our outermost tower (the guardian)
  Assert.Equal(1000,h.Front(S(),2,1,600)!.Value.Y,1);                       // 10:00: 2000 u short of their guardian (first node >= 1338.58)
  Assert.Equal(-6000,h.Front(S(ownGuardianAlive:false),2,1,0)!.Value.Y,1);  // our guardian dead: the walker
  Assert.Equal(3000,h.Front(S(),3,1,0)!.Value.Y,1);                         // team 3's own outermost
 }
 sealed class Mid:IValveRandom{public float Float(float lo,float hi)=>(lo+hi)/2;public int Int(int lo,int hi)=>lo;}   // side 0, SafeSpot 1 sample at 118 u
 [Fact]public void APawnAtItsStandHasNoLaneGoalAndAFarPawnHasOne()
 {
  var h=new ValveReplayHost(Lanes);var d=ValveDifficulty.Hard;   // 0 m pull-back
  var near=h.Host(2,1,new(0,-3000,0),0,S(),[],d,new Mid());
  Assert.Equal("Hosted",near.Note);Assert.False(near.LaneGoal);Assert.Equal(ValveLaneGoal.Verdict.Arrived,near.Verdict);
  var far=h.Host(2,1,new(0,-8000,0),0,S(),[],d,new Mid());
  Assert.True(far.LaneGoal);Assert.Equal(ValveLaneGoal.Verdict.PushLeg,far.Verdict);
 }
 [Fact]public void DefendBaseUsesTheDispatcherOnlyTheKNearestAlliesRespond()
 {
  var h=new ValveReplayHost(Lanes);var d=ValveDifficulty.Hard;
  ValveReplayHero me=new(1,2,true,new(0,-8000,0)),closer=new(2,2,true,new(0,-9000,0)),threat=new(9,3,true,new(0,-8500,0));
  Assert.True(h.Host(2,1,me.Position,0,S(),[me,threat],d,new ValveRandom(1),self:1).DefendBase);              // 1 threat, I am nearest
  // n4 composition (tip13): the accepted dispatch is n6's LITERAL k+1 (d3a5969, n2): with 1 threat the 2 nearest respond,
  // so I still respond with one nearer ally. n7's original expectation (k nearest) is the alternative reading.
  Assert.True(h.Host(2,1,me.Position,0,S(),[me,closer,threat],d,new ValveRandom(1),self:1).DefendBase);
  Assert.False(h.Host(2,1,me.Position,0,S(),[me,new(9,3,true,new(0,-7000,0))],d,new ValveRandom(1),self:1).DefendBase);   // 2500 u: no threat
  Assert.True(h.Host(2,1,me.Position,0,S(),[me,threat],d,new ValveRandom(1)).DefendBase);                     // self unknown: n6's pre-dispatch any-threat read (NoSelfId)
 }
 [Fact]public void FlagFAndDefendLaneAreHostedFromOurStructures()
 {
  var d=ValveDifficulty.Hard;
  // n8 19:53: F = one of OUR bosses / buildings within 787 u of the ENEMY front (team 3's guardian at (0,3000)); heroes do not set it.
  ValveReplayHero me=new(1,2,true,new(0,2500,0),1),e1=new(8,3,true,new(0,4000,0),1),e2=new(9,3,true,new(0,4200,0),1);
  var pushed=S();pushed.Add(new(2,"building",true,new(0,2400,0)));
  Assert.Null(new ValveReplayHost(Lanes).Host(2,1,me.Position,0,pushed,[me,e1,e2],d,new ValveRandom(1),self:1).FlagF);   // substitute lane nodes: Unknown
  var h=new ValveReplayHost(Lanes,laneNodesExact:true);
  var r=h.Host(2,1,me.Position,0,pushed,[me,e1,e2],d,new ValveRandom(1),self:1);
  Assert.True(r.FlagF);Assert.True(r.DefendLane);
  var heroOnly=h.Host(2,1,me.Position,0,S(),[me,e1,e2],d,new ValveRandom(1),self:1);
  Assert.False(heroOnly.FlagF);Assert.False(heroOnly.DefendLane);                                         // our hero near the enemy front is not F
 }
 [Fact]public void ALane0BotTakesTheNearestCenterline()
 {var r=new ValveReplayHost(Lanes).Host(2,0,new(4900,-8000,0),0,S(),[],ValveDifficulty.Hard,new ValveRandom(1));Assert.Equal("Hosted:LaneFromPosition",r.Note);Assert.NotNull(r.LaneGoal);}
 [Fact]public void HomeIsTheSpawnCentroidAndFountainIsNearIt()
 {
  var h=new ValveReplayHost(Lanes);
  Assert.Equal(new Vector3(-1280,-10016,1231),ValveReplayHost.Home[2]);Assert.Equal(new Vector3(1280,10208,1218),ValveReplayHost.Home[3]);
  Assert.True(h.InFountain(2,new(-1280,-9500,1231)));Assert.False(h.InFountain(2,new(-1280,-9000,1231)));Assert.Null(h.InFountain(null,new(0,0,0)));
  Assert.Equal(1016,ValveReplayHost.HomeDistance(2,new(-1280,-9000,0))!.Value,1);
 }
 [Fact]public void NoStructuresMeansNothingHosted()
  =>Assert.Null(new ValveReplayHost(Lanes).Host(2,1,new(0,0,0),0,[],[],ValveDifficulty.Hard,new ValveRandom(1)).LaneGoal);
 [Fact]public void HostedFactsReplaceTheShadowsAssumptions()
 {
  var o=new ValveShadowObservation(true,900,1000,null,false,false,false,5000,false,false,false,null,null,null);
  var plain=ValveShadow.Think(ValveDifficulty.Medium,o);
  Assert.Equal(ValveSchedule.BotPushLane,plain.Assumed.Schedule);                       // assumed LaneGoal = true
  var hosted=ValveShadow.Think(ValveDifficulty.Medium,o,f=>f with{LaneGoal=false});
  Assert.Equal(ValveSchedule.MoveWithoutGoal,hosted.Assumed.Schedule);Assert.Equal(ValveSchedule.MoveWithoutGoal,hosted.Strict.Schedule);
 }
 [Fact]public void ConfusionCountsOnlyValveChosenReselections()
 {
  ValveReplayRow R(string v,string? y,bool re=true,bool ex=false)=>new(){Schedule=v,ReplicaSchedule=y,ReplicaScheduleAssumed=y,Reselect=re,Excluded=ex};
  var c=ValveReplay.Confusion([R("A","A"),R("A","B"),R("A","B"),R("C","B",re:false),R("SCHED_FORCED_GO","B",ex:true)],assumed:false);
  Assert.Equal(1,c[("A","A")]);Assert.Equal(2,c[("A","B")]);Assert.Equal(2,c.Count);
 }
}

// N5_VALVE_REPLICA_NATIVE_FRONT_DROP (n2 09:29:56, n8 09:29 spec): the front's ground drop matches native: +128, trace from z+8 down 2000, a hit returns the hit point, a miss the raised point.
public class ValveGroundDropTests
{
    static readonly System.Numerics.Vector3 Raised=new(-63,-1853,1138+128);
    [Fact] public void HitReturnsTheHitPoint_AndTheTraceRunsFromZPlus8DownBy2000()
    {
        System.Numerics.Vector3 s=default,e=default;
        var r=Bot.Utility.ValveReplica.ValveGroundDrop.Drop(Raised,(a,b)=>{s=a;e=b;return new(0.4f,new(-63,-1853,380));});
        Assert.Equal(380f,r.Z);Assert.Equal(Raised.Z+8,s.Z);Assert.Equal(s.Z-2000,e.Z);Assert.Equal(Raised.X,s.X);Assert.Equal(Raised.Y,e.Y);
    }
    [Fact] public void MissReturnsTheRaisedPoint()
    {
        Assert.Equal(Raised,Bot.Utility.ValveReplica.ValveGroundDrop.Drop(Raised,(a,b)=>new(1f,b)));
        Assert.Equal(Raised,Bot.Utility.ValveReplica.ValveGroundDrop.Drop(Raised,(a,b)=>null));
        Assert.Equal(Raised,Bot.Utility.ValveReplica.ValveGroundDrop.Drop(Raised,(a,b)=>new(0.5f,new(float.NaN,0,0))));
    }
    [Fact] public void DirectorFrontUsesTheDropAfterTheRaise_ButTheOldNodeZSubstituteIgnoredIt()
    {
        var s=new System.Numerics.Vector3(0,-3000,500);var b=new System.Numerics.Vector3(0,-7000,500);var o=new System.Numerics.Vector3(0,3000,500);
        float seen=float.NaN;
        var f=Bot.Utility.ValveReplica.ValveDirectorFront.Compute(s,b,o,0,p=>System.Numerics.Vector3.Zero,p=>{seen=p.Z;return Bot.Utility.ValveReplica.ValveGroundDrop.Drop(p,(a,c)=>new(0.2f,new(p.X,p.Y,380)));});
        Assert.Equal(628f,seen);Assert.Equal(380f,f.Front.Z);
    }
    // n1 178: per-drop diagnostics (start z, hit fraction, StartInSolid, end z, raised point kept).
    [Fact] public void DetailReportsAHit()
    {
        var d=Bot.Utility.ValveReplica.ValveGroundDrop.Detail(Raised,(a,b)=>new(0.4f,new(-63,-1853,380)){StartInSolid=false});
        Assert.Equal(Raised.Z+8,d.StartZ);Assert.Equal(0.4f,d.Fraction);Assert.False(d.StartInSolid);Assert.Equal(380f,d.EndZ);Assert.False(d.RaisedKept);Assert.Equal(380f,d.Point.Z);
    }
    [Fact] public void DetailReportsAMissAndAStartInSolidAndATraceThatDidNotRun()
    {
        var miss=Bot.Utility.ValveReplica.ValveGroundDrop.Detail(Raised,(a,b)=>new(1f,b));
        Assert.True(miss.RaisedKept);Assert.Equal(Raised,miss.Point);Assert.Equal(1f,miss.Fraction);
        var solid=Bot.Utility.ValveReplica.ValveGroundDrop.Detail(Raised,(a,b)=>new(1f,a){StartInSolid=true});
        Assert.True(solid.StartInSolid);Assert.True(solid.RaisedKept);
        var none=Bot.Utility.ValveReplica.ValveGroundDrop.Detail(Raised,(a,b)=>null);
        Assert.True(none.RaisedKept);Assert.Null(none.Fraction);Assert.Null(none.EndZ);Assert.Null(none.StartInSolid);
    }
    // n8 10:09 spec (0xc65da0): start z+8, DOWN 2000 then UP 2000 from the same start; an up hit replaces the down hit only if strictly nearer (|dz|); double miss returns the input point.
    static ValveGroundDrop.Hit? Surf(Vector3 a,Vector3 b,float z)
    {
        bool down=b.Z<a.Z;float lo=Math.Min(a.Z,b.Z),hi=Math.Max(a.Z,b.Z);
        return z>=lo&&z<=hi?new(Math.Abs(a.Z-z)/Math.Abs(b.Z-a.Z),new(a.X,a.Y,z)):new(1f,b);
    }
    [Fact] public void UpTrace_ANearerSurfaceAboveReplacesTheDownHit()
    {
        // start = raised+8 = 1274; down surface at 380 (894 away), up surface at 1500 (226 away): the up hit is nearer
        var d=ValveGroundDrop.Detail(Raised,(a,b)=>b.Z<a.Z?Surf(a,b,380):Surf(a,b,1500),upTrace:true);
        Assert.Equal(1500f,d.Point.Z);Assert.False(d.RaisedKept);
    }
    [Fact] public void UpTrace_ANearerDownHitKeepsTheDownHit_AndATieKeepsTheDownHit()
    {
        Assert.Equal(1200f,ValveGroundDrop.Detail(Raised,(a,b)=>b.Z<a.Z?Surf(a,b,1200):Surf(a,b,1500),upTrace:true).Point.Z);
        Assert.Equal(1200f,ValveGroundDrop.Detail(Raised,(a,b)=>b.Z<a.Z?Surf(a,b,1200):Surf(a,b,1348),upTrace:true).Point.Z);   // 74 down vs 74 up: strictly nearer replaces, a tie does not
    }
    [Fact] public void UpTrace_OffIsTheDownOnlyDrop_AndADoubleMissKeepsTheRaisedPoint()
    {
        Assert.Equal(380f,ValveGroundDrop.Detail(Raised,(a,b)=>b.Z<a.Z?Surf(a,b,380):Surf(a,b,1500)).Point.Z);
        var miss=ValveGroundDrop.Detail(Raised,(a,b)=>new(1f,b),upTrace:true);Assert.True(miss.RaisedKept);Assert.Equal(Raised,miss.Point);
        Assert.Equal(1500f,ValveGroundDrop.Detail(Raised,(a,b)=>b.Z<a.Z?new(1f,b):Surf(a,b,1500),upTrace:true).Point.Z);   // down misses, up hits
    }
    [Fact] public void UpTrace_TheUpRayRunsFromTheSameStartByTheSameDepth()
    {
        var calls=new System.Collections.Generic.List<(Vector3,Vector3)>();
        ValveGroundDrop.Detail(Raised,(a,b)=>{calls.Add((a,b));return new(1f,b);},upTrace:true);
        Assert.Equal(2,calls.Count);Assert.Equal(calls[0].Item1,calls[1].Item1);Assert.Equal(calls[0].Item1.Z-2000,calls[0].Item2.Z);Assert.Equal(calls[1].Item1.Z+2000,calls[1].Item2.Z);
    }
    [Fact] public void UpTrace_FlagIsDefaultOffAndWired()
    {
        string R(string f)=>System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Path.Combine(Root(),"FirstBot",f)),@"//[^\n]*","");
        Assert.Contains("FrontDropUpTrace=NativeFrontDrop&&Environment.GetEnvironmentVariable(\"N5_VALVE_REPLICA_FRONT_DROP_UP_TRACE\")==\"1\"",R("ValveReplicaFlag.cs"));
        Assert.Contains("ValveGroundDrop.Detail(raised,Trace1,MetaBot.ValveReplicaFlag.FrontDropUpTrace)",R("NativeFrontDrop.cs"));
    }
    static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
}

public class ValveFrontDropWiringTests
{
    static string Src(string rel){var d=new System.IO.DirectoryInfo(System.AppContext.BaseDirectory);while(d!=null&&!System.IO.Directory.Exists(System.IO.Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return System.IO.File.ReadAllText(System.IO.Path.Combine(d!.FullName,rel));}
    [Fact] public void HostUsesTheSuppliedDropElseTheNodeZSubstitute_AndTheFlagIsDefaultOff()
    {
        var h=Src("src/Utility/ValveReplica/ValveReplayHost.cs");
        Assert.Contains("drop??(p=>new Vector3(p.X,p.Y,path[Nearest(path,p)].Z))",h);
        Assert.Contains("FrontDrop=ValveReplicaFlag.NativeFrontDrop?NativeFrontDrop.Drop:null",Src("FirstBot/NativeBrainObserver.cs"));
        Assert.Contains("NativeFrontDrop=Environment.GetEnvironmentVariable(\"N5_VALVE_REPLICA_NATIVE_FRONT_DROP\")==\"1\"",Src("FirstBot/ValveReplicaFlag.cs"));
    }
}
