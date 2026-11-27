using System.Numerics;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Scheduling;
using MetaBot.Model;
if(args is ["--geometry-replay",var input,var output]){RetainedGeometryReplay.Run(input,output);return;}
if(args is ["--birth-preflight",var captured,var profile,var report]){RetainedGeometryReplay.RunProfile(captured,profile,report);return;}
if(args is ["--recorded-birth",var captureFile,var profileFile,var reportFile]){RecordedBirthReplay.Run(captureFile,profileFile,reportFile);return;}
if(args is ["--recorded-roster",var captureRoster,var profileRoster,var provenance,var contextRoot,var reportRoster]){RecordedRosterReplay.Run(captureRoster,profileRoster,provenance,contextRoot,reportRoster);return;}
int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
var birthLane=new LaneGeometry(1,2,new[]{Vector3.Zero,new Vector3(2000,0,0)},"synthetic guard boundaries");
var birthGuardian=new Vector3(1000,0,0);
ActorGroundReference BirthGround(float y)=>new(250,new Dictionary<int,ActorGroundLane>{[1]=new(new[]{new NativeRailChord(new(0,y,0),new(2000,y,0))},new Dictionary<int,float>(),Array.Empty<GroundLevelAnchor>())});
string? BirthFailure(Vector3 seed,Vector3? snap,float railY=10000)=>FixedBirthSnapChecks.Failure(seed,snap,birthLane,2,birthGuardian,BirthGround(railY),1);
Check(BirthFailure(Vector3.Zero,null)=="snap-unavailable","missing snap keeps first veto");
Check(BirthFailure(Vector3.Zero,new Vector3(51,0,0))=="snap-displacement-exceeds-50","displacement veto retained");
Check(BirthFailure(Vector3.Zero,new Vector3(50,0,0))==null,"exact50 displacement remains accepted");
Check(BirthFailure(new(851,0,0),new Vector3(851,0,0))=="own-side","own-side veto retained");
Check(BirthFailure(new(850,0,0),new Vector3(850,0,0))==null,"exact own-side margin accepted");
Check(BirthFailure(Vector3.Zero,Vector3.Zero,100)=="rail-clearance","exact100 rail distance vetoed");
Check(BirthFailure(Vector3.Zero,Vector3.Zero,101)==null,"rail distance above100 accepted");
Check(BirthFailure(new(0,0,151),new Vector3(0,0,151))=="guardian-height","height veto retained");
Check(BirthFailure(new(0,0,150),new Vector3(0,0,150))==null,"exact150 height accepted");
Check(BirthFailure(Vector3.Zero,new Vector3(1000,0,151),0)=="snap-displacement-exceeds-50","displacement precedes remaining failures");
Check(BirthFailure(new(1000,0,151),new Vector3(1000,0,151),0)=="own-side","own-side precedes rail/height");
Check(BirthFailure(new(0,0,151),new Vector3(0,0,151),0)=="guardian-height","3D rail distance remains unchanged");
var six=LeashingFixture.Seats.ToArray();var seats=LeashingFixture.TwelveSeats.ToArray();
Check(six.Length==6&&six.All(s=>s.Ordinal==0)&&six.All(s=>s.Mode==$"leash-{s.Team}-{s.Lane}"),"legacy six labels/cardinality unchanged");
Check(seats.Length==12&&seats.Distinct().Count()==12&&seats.Select(s=>s.Mode).Distinct().Count()==12,"12 typed seats and unique external modes");
foreach(var group in seats.GroupBy(s=>(s.Team,s.Lane)))Check(group.Select(s=>s.Ordinal).Order().SequenceEqual(new[]{0,1}),"two seats for every team/lane");
var roster=new SeatRoster(seats);
for(int i=0;i<12;i++)
{
 uint p=(uint)(i+100),c=(uint)(i+500);if(i%2==0)roster.Initialized(p);
 Check(roster.Bind(seats[i],p,c,i*3),"all slots observed, not sequential, bind unique");
 if(i%2!=0)roster.Initialized(p);
 Check(roster.Ready(p,seats[i].Team,seats[i].Lane),"both initialization orders reconcile");
 Check(roster.Bind(seats[i],p,c,i*3),"duplicate bind idempotent");
}
Check(roster.Complete,"complete12 seat/controller/slot bijection");
Check(!roster.Bind(new(2,1,2),999,999,63)&&roster.LastRejection==SeatRejection.UnexpectedSeat,"unexpected13th seat rejected");
var second=new SeatRoster(seats);Check(!second.Bind(seats[0],0,500,0)&&second.LastRejection==SeatRejection.InvalidHandle,"zero full handle rejected");
Check(!second.Bind(seats[0],100,500,64)&&second.LastRejection==SeatRejection.InvalidSlot,"invalid SDK slot rejected");
Check(second.Bind(seats[0],100,500,5)&&!second.Complete,"partial native creation does not imply complete fixture");
Check(!second.Bind(seats[1],100,501,6)&&second.LastRejection==SeatRejection.DuplicatePawn,"one pawn cannot claim two ordinals");
Check(!second.Bind(seats[1],101,500,6)&&second.LastRejection==SeatRejection.DuplicateController,"controller seat unique");
Check(!second.Bind(seats[1],101,501,5)&&second.LastRejection==SeatRejection.DuplicateSlot,"slot seat unique");
second.Initialized(100);Check(!second.Ready(100,3,1)&&second.LastRejection==SeatRejection.NativeIdentity,"native identity mismatch never ready");
Check(roster.RetirePawn(100)&&roster.TryController(500,out var old)&&old.Pawn==0,"pawn retirement preserves verified controller/seat");
roster.Initialized(900);Check(roster.Bind(seats[0],900,500,40)&&roster.Ready(900,2,1),"natural new-pawn rebind uses same ordinal, observed changed slot");
Check(roster.TryPawn(900,out var rebound)&&rebound.Generation==2&&roster.Expected==12,"rebind increments once, never seat13");
Check(!roster.RetirePawn(100)&&roster.TryPawn(900,out _),"late old-pawn delete cannot retire replacement");
Check(!roster.Alive(900,false)&&roster.Alive(900,true)&&!roster.Alive(900,true),"same-pawn revival exactly once");
Check(roster.TryPawn(900,out var revived)&&revived.Generation==3&&!revived.Ready,"revived generation requires native ready confirmation");
Check(roster.Ready(900,2,1)&&roster.Complete,"ready revival retains12 seat bijection");
Check(roster.DeleteController(500)&&!roster.Complete&&!roster.Bind(seats[0],901,500,40),"lost controller cannot silently mint/adopt a replacement binding");
var scheduler=new WorkScheduler(12);for(uint a=1;a<=12;a++)Check(scheduler.Reserve(a),"reserve expected scheduler seats");
Check(scheduler.Occupancy==12&&!scheduler.Reserve(13)&&scheduler.LastRejection==WorkRejection.Capacity,"13th scheduler handle disclosed capacity failure");
Check(!scheduler.MarkDirty(0,DirtyReason.Damage,1)&&scheduler.LastRejection==WorkRejection.InvalidActor,"invalid actor differentiated");
Check(!scheduler.MarkDirty(1,DirtyReason.None,1)&&scheduler.LastRejection==WorkRejection.InvalidReason,"invalid reason differentiated");
var service=new Dictionary<uint,int>();int maxWait=0;
for(int tick=0;tick<240;tick++)
{
 for(uint a=1;a<=12;a++)Check(scheduler.MarkDirty(a,tick%2==0?DirtyReason.Damage:DirtyReason.Admission,tick),"storm coalescing admitted");
 Check(scheduler.TryRun(tick,true,out var work),"one service slot per frame");maxWait=Math.Max(maxWait,tick-work.RequestedTick);service[work.Actor]=service.GetValueOrDefault(work.Actor)+1;
 Check(!scheduler.TryRun(tick,true,out _),"cannot service twice in frame");
}
Check(maxWait<=12&&service.Count==12&&service.Values.Max()-service.Values.Min()<=1,"storm fairness and earliest dirty age bounded by12ticks");
Check(scheduler.Pending(1,out var before)&&scheduler.MarkDirty(1,DirtyReason.Outcome,999)&&scheduler.Pending(1,out var after)&&before.RequestedTick==after.RequestedTick&&before.Sequence==after.Sequence,"repeated event preserves earliest request and sequence");
scheduler.Remove(1);Check(scheduler.Reserve(13)&&scheduler.Occupancy==12&&!scheduler.Pending(1,out _),"old queued handle removed before new-generation reserve");
var budget=new SharedTraceBudget();var actors=Enumerable.Range(1,12).Select(i=>(uint)i).ToArray();var consumers=SharedTraceBudget.RegisteredConsumers.ToArray();
for(int tick=0;tick<10;tick++)
{
 budget.BeginTick(tick,actors);var all=budget.AllStatistics();Check(all.Count==120,"all per-seat consumers including zero quota disclosed");
 foreach(uint a in actors){var own=all.Where(s=>s.Actor==a).ToArray();Check(own.Sum(s=>s.Share)==8&&own.Count(s=>s.Share==0)==2,"8slots and2rotating zero consumers, unchanged96ceiling");}
 foreach(uint a in actors)foreach(string c in consumers)for(int i=0;i<2;i++)budget.Spend(a,c,tick);
 Check(budget.GlobalUsed==96,"no trace ceiling increase at12 actors");
}
budget.BeginTick(20,actors);budget.Store(1,99,20,new(Visibility.Visible,20,"synthetic"));int used=budget.GlobalUsed;Check(budget.TryCached(1,"leash-plan",1,99,20,out _)&&budget.GlobalUsed==used,"same-tick cache hit does not consume fresh trace");
budget.BeginTick(20,actors.Append(13u));Check(!budget.ActorAllocation.ContainsKey(13),"new handle cannot borrow into frozen roster slice");
var nav=new NativePathBudget();int calls=0;for(int a=0;a<12;a++)if(nav.Admit(1,Vector3.Zero,new(0,500,0),0,false,true)=="admitted")calls++;
Check(calls==1&&nav.Calls==1,"one global controlled path token across12actors");
Check(nav.Admit(2,Vector3.Zero,new(0,1001,0),0,false,true)!="admitted","ordinary1000u leg cap retained");
Check(!BirthSeparation.TryRadius(Vector3.Zero,Vector3.Zero,out _),"missing/zero own bounds never safe");
Check(BirthSeparation.TryRadius(new(-20,-20,0),new(20,20,80),out float full)&&full>80,"unknown rotation uses full3D enclosing radius");
Check(BirthSeparation.TryOrientedRadius(new(-20,-20,0),new(20,20,80),new(0,90,0),out float flat)&&flat<30,"verified upright hull uses enclosing XY radius");
Check(!BirthSeparation.Clear(Vector3.Zero,50,new(116,0,0),50)&&BirthSeparation.Clear(Vector3.Zero,50,new(117,0,0),50),"actual pair clearance is strict sum radii plus16");
Check(!BirthSeparation.Clear(Vector3.Zero,float.NaN,new(1000,0,0),50),"unknown radius cannot pass");
var box=new BirthBounds(1,"trigger",new(100,100,0),new(-10,-10,0),new(10,10,50),Vector3.Zero,1,5);
Check(BirthGeometry.TryWorldBox(box,out var bmin,out var bmax)&&bmin==new Vector3(85,85,-5)&&bmax==new Vector3(115,115,55),"unit axis-aligned enclosure includes trigger bloat");
Check(BirthGeometry.Overlaps(new(100,100,0),20,0,80,bmin,bmax),"positive enclosure witness vetoes birth");
Check(!BirthGeometry.Overlaps(new(250,100,0),20,0,80,bmin,bmax)&&!BirthGeometry.Overlaps(new(100,100,500),20,0,80,bmin,bmax),"separation checked with whole body and actual vertical interval");
Check(!BirthGeometry.TryWorldBox(box with {AbsoluteScale=2},out _,out _)&&!BirthGeometry.TryWorldBox(box with {TriggerBloat=-1},out _,out _),"unsupported scale/bloat stays unknown");
Check(BirthGeometry.TryWorldBox(box with {Rotation=new(0,45,0)},out var rotatedMin,out var rotatedMax)&&rotatedMin.Z< -5&&rotatedMin.Z>= -6&&rotatedMax.Z>55&&rotatedMax.Z<=56,"upright trigger retains real vertical interval plus bloat under yaw");
Check(BirthGeometry.TryWorldBox(box with {Rotation=new(1,45,0)},out rotatedMin,out rotatedMax)&&rotatedMin.Z<-50&&rotatedMax.Z>50,"tilted trigger retains conservative3D fallback");
Check(BirthGeometry.Overlaps(new(float.NaN,0,0),20,0,80,bmin,bmax),"invalid body cannot establish clearance");
var timed=new WorkScheduler(12,trackWallTime:true);timed.MarkDirty(1,DirtyReason.Damage,1);timed.Pending(1,out var firstTime);timed.MarkDirty(1,DirtyReason.Admission,2);timed.TryRun(2,true,out var endTime);
Check(firstTime.RequestedUtcTicks>0&&firstTime.RequestedStamp>0&&firstTime.RequestedUtcTicks==endTime.RequestedUtcTicks&&firstTime.RequestedStamp==endTime.RequestedStamp,"earliest native-free wall timing retained across coalescence");
var untimed=new WorkScheduler(6);untimed.MarkDirty(1,DirtyReason.Scheduled,1);untimed.Pending(1,out var defaultTime);Check(defaultTime.RequestedUtcTicks==0&&defaultTime.RequestedStamp==0,"legacy scheduler has no additional wall-clock reads");
Span<float> encoded=stackalloc float[32];Span<ulong?> maskValues=stackalloc ulong?[6]{ulong.MaxValue,0,0x123456789abcdef0UL,null,1,0xfedcba9876543210UL};
uint encodedValid=TwelveCommandRow.Write(encoded,maskValues,180,1,-.5f,true,2,null,uint.MaxValue);
for(int m=0;m<6;m++){ulong decoded=0;for(int l=0;l<4;l++)decoded|=(ulong)(ushort)encoded[m*4+l]<<(16*l);Check(maskValues[m] is{} expected?decoded==expected&&(encodedValid>>(m*4)&15)==15:(encodedValid>>(m*4)&15)==0,"production command encoder exact64bit masks and absent distinction");}
Check((encodedValid>>29&1)==0&&(encodedValid>>30&3)==3&&encoded[30]==65535&&encoded[31]==65535,"unknown pitch and exact32bit command counter");
uint malformed=TwelveCommandRow.Write(encoded,maskValues,float.NaN,float.NaN,0,false,2,null,(long)uint.MaxValue+1);Check((malformed>>24&3)==0&&(malformed>>30&3)==0,"invalid yaw/axes/overflowcounter remain unknown, not fabricated0");
// Actual failed native receipt: twelve-diag-2026.11.26-08.41.36, tick226.
var patron=new BirthBounds(2281703108,"structure",new(1280,8048,632),new(-346.8134f,-574.3089f,-212.909f),new(500.99997f,574.309f,2135.0747f),new(0,270,0),.8f,0,6,1);
Check(BirthGeometry.TryWorldBox(patron,out var patronMin,out var patronMax),"retained Patron.8scale now has supported conservative bounds; body is not skipped");
Check(BirthGeometry.Overlaps(patron.Origin,20,0,80,patronMin,patronMax),"scaled body still vetoes a nearby synthetic spawn");
Check(!BirthGeometry.Overlaps(new(38.835467f,2606.1305f,376.03125f),20,0,80,patronMin,patronMax),"retained Patron enclosure is separate from synthetic20radius80height body at public Sapphire-mid seed; not native birth proof");
foreach(float scale in new[]{0f,-1f,float.NaN,float.PositiveInfinity})Check(!BirthGeometry.TryWorldBox(patron with{AbsoluteScale=scale},out _,out _),"invalid structure scale stays unsupported");
Check(!BirthGeometry.TryWorldBox(patron with{Kind="hero"},out _,out _)&&!BirthGeometry.TryWorldBox(patron with{Kind="trigger"},out _,out _),"hero and trigger non-unit scale remain fail-closed");
Check(!BirthGeometry.TryWorldBox(patron with{AbsoluteScale=float.MaxValue},out _,out _),"enclosure overflow cannot establish clearance");
foreach(float scale in new[]{.8f,1.2f,2f})
{
    // Deliberately off-centre local box: shrinking its raw translated AABB
    // would be unsafe if the native values were already scaled.
    var structure=patron with{Min=new(10,20,30),Max=new(40,50,60),AbsoluteScale=scale,Rotation=Vector3.Zero};
    Check(BirthGeometry.TryWorldBox(structure,out var lo,out var hi),"positive finite non-unit structure supported conservatively");
    foreach(float x in new[]{structure.Min.X,structure.Max.X})foreach(float y in new[]{structure.Min.Y,structure.Max.Y})foreach(float z in new[]{structure.Min.Z,structure.Max.Z})foreach(float multiplier in new[]{1f,scale})
    {
        var corner=Vector3.Transform(new Vector3(x,y,z)*multiplier,Quaternion.CreateFromAxisAngle(Vector3.Normalize(new(1,2,3)),.73f))+structure.Origin;
        Check(corner.X>=lo.X&&corner.X<=hi.X&&corner.Y>=lo.Y&&corner.Y<=hi.Y&&corner.Z>=lo.Z&&corner.Z<=hi.Z,"enclosure contains raw and scaled corners under arbitrary orthonormal rotation without assuming native Euler convention");
    }
}
// Retained high trigger from twelve-scale-a-2026.11.26-09.00.53.
var highTrigger=new BirthBounds(1123091085,"trigger",new(0,7360,2560),new(-10752.002f,-4928,-1024),new(10752.002f,7359.994f,1024),new(0,180.00003f,0),1,0,6,0);
Check(BirthGeometry.TryWorldBox(highTrigger,out var highMin,out var highMax)&&highMin.Z<=1536&&highMin.Z>=1535&&highMax.Z>=3584&&highMax.Z<=3585,"retained high upright trigger no longer projects wide XY extent into vertical domain");
Check(!BirthGeometry.Overlaps(new(-8167.9062f,-2384.3125f,255.84375f),30,0,100,highMin,highMax),"retained first initialized Amber1pose below trigger with labelled synthetic30radius100height; actual native hull validation still required");
Check(!BirthGeometry.Overlaps(new(-8167.9062f,-2384.3125f,2000),30,0,100,highMin,highMax),"prior synthetic XY positive was another circle-envelope false positive, now separated");
Check(BirthGeometry.Overlaps(new(0,7360,2000),30,0,100,highMin,highMax),"body really inside the high trigger still vetoed");
Check(BirthGeometry.Overlaps(new(0,7360,1430),30,0,100,highMin,highMax),"whole body plus existing16margin touching high trigger still vetoes");
foreach(float yaw in new[]{0f,45f,90f,180.00003f,270f})
{
    var rotated=highTrigger with{Rotation=new(0,yaw,0)};Check(BirthGeometry.TryWorldBox(rotated,out var lo,out var hi),"all upright yaw enclosures supported without angle rounding");
    foreach(float x in new[]{rotated.Min.X,rotated.Max.X})foreach(float y in new[]{rotated.Min.Y,rotated.Max.Y})foreach(float z in new[]{rotated.Min.Z,rotated.Max.Z})
    {
        var corner=Vector3.Transform(new(x,y,z),Quaternion.CreateFromAxisAngle(Vector3.UnitZ,yaw*MathF.PI/180))+rotated.Origin;
        Check(corner.X>=lo.X&&corner.X<=hi.X&&corner.Y>=lo.Y&&corner.Y<=hi.Y&&corner.Z>=lo.Z&&corner.Z<=hi.Z,"upright trigger enclosure contains every transformed native-local corner");
    }
}
foreach(var tilt in new[]{new Vector3(.001f,180,0),new Vector3(0,180,.001f)})
    Check(BirthGeometry.TryWorldBox(highTrigger with{Rotation=tilt},out var lo,out var hi)&&lo.Z<0,"nonzero pitch/roll uses previous3D conservative fallback, no tolerance relaxation");
Check(!BirthGeometry.TryWorldBox(highTrigger with{AbsoluteScale=.8f},out _,out _),"upright trigger non-unit scale remains unsupported");
// Actual huge bounds from twelve-upright-retry-a-2026.11.26-09.18.00.
// Class strings below are supplied test inputs, corroborated by pinned map/schema;
// the failed capture did NOT retain their native runtime classname fields.
BirthBounds[] renderVolumes=[
    new(1498482385,"trigger",new(0,-5376,1024),new(-9984,-10816,-1536),new(10752,4352,12768),Vector3.Zero,1),
    new(3824748239,"trigger",new(4,0,256),new(-10240,-1024,-768),new(10752,1024,13536),Vector3.Zero,1),
    new(1095304912,"trigger",new(0,5376,1024),new(-9984,-4352,-1536),new(10752,8448,12768),Vector3.Zero,1)];
foreach(var volume in renderVolumes)
{
    string cpp="CPostProcessingVolume",designer="post_processing_volume";
    Check(cpp!="post_processing_volume","old Classname-only FGD literal would exclude NONE of the three rendering volumes");
    Check(BirthGeometry.IsRenderingVolume(cpp,designer),"exact native C++ and designer pair identifies rendering volume");
    Check(BirthGeometry.TryWorldBox(volume,out var lo,out var hi)&&BirthGeometry.Overlaps(volume.Origin,30,0,100,lo,hi),"captured volume still geometrically overlaps a synthetic body before classification");
    var samePose=new[]{(Bounds:volume,Cpp:cpp,Designer:designer),(Bounds:volume with{Handle=volume.Handle+1},Cpp:"CTriggerMultiple",Designer:"trigger_multiple")};
    var kept=samePose.Where(e=>!BirthGeometry.IsRenderingVolume(e.Cpp,e.Designer)).ToArray();
    Check(kept.Length==1&&kept[0].Cpp=="CTriggerMultiple","only rendering entity excluded; gameplay trigger at identical pose retained");
    Check(BirthGeometry.TryWorldBox(kept[0].Bounds,out lo,out hi)&&BirthGeometry.Overlaps(volume.Origin,30,0,100,lo,hi),"gameplay trigger at same pose still vetoes the same body");
}
foreach(var names in new (string? Cpp,string? Designer)[]{
    (null,"post_processing_volume"),("CPostProcessingVolume",null),("","post_processing_volume"),("CPostProcessingVolume",""),
    ("post_processing_volume","post_processing_volume"),("CPostProcessingVolume","trigger_hurt"),("CTriggerMultiple","post_processing_volume"),
    ("CPostProcessingVolume ","post_processing_volume"),("CPostProcessingVolume","POST_PROCESSING_VOLUME"),("CPostProcessingVolume","post_processing_volume ")})
    Check(!BirthGeometry.IsRenderingVolume(names.Cpp,names.Designer),"unknown, unreadable, mismatched, nonexact name pair remains in checked inventory");
// Retained district3 blocker from twelve-render-resume-a, complete geometry tick263.
// Body pose is native; radii/heights below are explicit fixture inputs, not a measured native hull.
var district=new BirthBounds(2365589515,"trigger",new(-6911.999f,896,1536),new(-639.999f,-2815.9995f,-1792),new(2687.9995f,2687.999f,1792),new(0,179.99995f,0),1,0,6,0);
var firstPose=new Vector3(-8167.9062f,-2384.3125f,255.84375f);
Check(BirthGeometry.TryWorldBox(district,out var districtMin,out var districtMax),"retained district box supported without class exclusion");
Check(districtMin.Y> -1793&&districtMin.Y< -1791,"true south face near -1792, not origin-centred circle -2997");
float districtGap=districtMin.Y-firstPose.Y;
Check(districtGap>591&&districtGap<593,"retained first body is about592u south of the actual rotated enclosure");
foreach(float radius in new[]{16f,24f,32f,64f,128f})Check(!BirthGeometry.Overlaps(firstPose,radius,0,100,districtMin,districtMax),"retained birth clears district for labelled finite body fixture; native hull not invented");
Check(!BirthGeometry.IsRenderingVolume(null,"citadel_trigger_in_map_district"),"unknown runtime district class never becomes rendering exclusion");
foreach(float yaw in new[]{0f,45f,90f,179.99995f,180f,270f})
foreach(float pitch in new[]{0f,BirthGeometry.UprightToleranceDegrees*.5f,-BirthGeometry.UprightToleranceDegrees})
foreach(float roll in new[]{0f,BirthGeometry.UprightToleranceDegrees*.5f,-BirthGeometry.UprightToleranceDegrees})
{
 var shape=district with{Rotation=new(pitch,yaw,roll)};
 Check(BirthGeometry.TryWorldBox(shape,out var lo,out var hi),"upright tolerance explicitly bounded");
 // Independent full-Euler transform, including tolerated pitch/roll; all8 actual corners must be enclosed.
 var matrix=Matrix4x4.CreateRotationX(roll*MathF.PI/180)*Matrix4x4.CreateRotationY(pitch*MathF.PI/180)*Matrix4x4.CreateRotationZ(yaw*MathF.PI/180);
 foreach(float x in new[]{shape.Min.X,shape.Max.X})foreach(float y in new[]{shape.Min.Y,shape.Max.Y})foreach(float z in new[]{shape.Min.Z,shape.Max.Z})
 {
  var corner=Vector3.Transform(new Vector3(x,y,z),matrix)+shape.Origin;
  Check(corner.X>=lo.X&&corner.X<=hi.X&&corner.Y>=lo.Y&&corner.Y<=hi.Y&&corner.Z>=lo.Z&&corner.Z<=hi.Z,"rotated local corners remain inside padded enclosure including small tilt");
 }
 var centre=Vector3.Transform((shape.Min+shape.Max)*.5f,matrix)+shape.Origin;
 Check(BirthGeometry.Overlaps(centre,30,0,100,lo,hi),"body genuinely inside rotated trigger still vetoed");
}
foreach(var tilt in new[]{new Vector3(BirthGeometry.UprightToleranceDegrees*2,180,0),new Vector3(0,180,-BirthGeometry.UprightToleranceDegrees*2)})
{
 var tilted=district with{Rotation=tilt};Check(BirthGeometry.TryWorldBox(tilted,out var lo,out var hi)&&lo.Z<0,"outside explicit tolerance keeps original3D fallback");
}
var huge=district with{Min=new(-1e8f,-1e8f,-1e8f),Max=new(1e8f,1e8f,1e8f)};
Check(BirthGeometry.TryWorldBox(huge,out var hugeLo,out var hugeHi)&&hugeLo.Z< -1e8f,"unbounded numerical inflation retains3D fallback rather than under-enclosing");
foreach(var invalid in new[]{district with{Min=new(float.NaN,0,0)},district with{Min=new(3000,0,0)},district with{AbsoluteScale=.8f},district with{TriggerBloat=-1},district with{Rotation=new(float.PositiveInfinity,0,0)}})
 Check(!BirthGeometry.TryWorldBox(invalid,out _,out _),"malformed/unverified bounds remain unavailable");
Check(BirthGeometry.IsMapDistrict(null,"citadel_trigger_in_map_district")&&BirthGeometry.IsMapDistrict("CCitadelMapDistrictTrigger","citadel_trigger_in_map_district"),"approved exact district label accepts missing server-only or correct native class");
foreach(var names in new (string? Cpp,string? Name)[]{(null,null),(null,"citadel_trigger_in_map_district "),("CTriggerHurt","citadel_trigger_in_map_district"),(null,"citadel_trigger_teleport"),(null,"ignore_out_of_play_area"),(null,"hotel_exit"),(null,"shop_tunnel"),(null,"tunnel"),(null,"interior"),(null,"citadel_trigger_capture_zipline")})
    Check(!BirthGeometry.IsMapDistrict(names.Cpp,names.Name),"unapproved gameplay trigger or mismatched district class keeps its veto");
foreach(int team in new[]{2,3})
{
    Check(BirthGeometry.IsOwnTeamDetector(null,"trigger_trooper_detector",team,team)&&BirthGeometry.IsOwnTeamDetector("CTriggerTrooperDetector","trigger_trooper_detector",team,team),"exact own-team radius sensor receives approved per-birth exception");
    Check(!BirthGeometry.IsOwnTeamDetector(null,"trigger_trooper_detector",team==2?3:2,team),"enemy detector retains veto");
    Check(!BirthGeometry.IsOwnTeamDetector(null,"trigger_trooper_detector",null,team)&&!BirthGeometry.IsOwnTeamDetector(null,"trigger_trooper_detector",0,team),"unknown detector team retains veto");
    Check(!BirthGeometry.IsOwnTeamDetector("CTriggerHurt","trigger_trooper_detector",team,team)&&!BirthGeometry.IsOwnTeamDetector(null,"trigger_trooper_detector ",team,team),"misnamed/misclassed detector retains veto");
}
Check(!BirthGeometry.IsOwnTeamDetector(null,"trigger_trooper_detector",0,0),"unknown birth team cannot turn unknown detector into own team");
var detectorFixture=new BirthBounds(999,"trigger",Vector3.Zero,new(-100,-100,-10),new(100,100,100),Vector3.Zero,1);
Check(BirthGeometry.TryWorldBox(detectorFixture,out var detectorLo,out var detectorHi)&&BirthGeometry.Overlaps(Vector3.Zero,32,0,100,detectorLo,detectorHi),"detector fixture genuinely overlaps before scoped classification");
bool DetectorVeto(int? detectorTeam,int birthTeam)=>!BirthGeometry.IsOwnTeamDetector(null,"trigger_trooper_detector",detectorTeam,birthTeam)&&BirthGeometry.Overlaps(Vector3.Zero,32,0,100,detectorLo,detectorHi);
Check(!DetectorVeto(2,2)&&DetectorVeto(3,2)&&DetectorVeto(null,2),"identical detector geometry skips ONLY own team, never enemy or unknown");
Console.WriteLine($"PASS {checks} twelve fixture/lifecycle/scheduler/fairness/nav/trace/birth checks; native-free");
