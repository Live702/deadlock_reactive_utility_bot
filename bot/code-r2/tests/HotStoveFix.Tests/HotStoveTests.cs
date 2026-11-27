using System.Numerics;
using System.Text.Json;
using MetaBot.Decision.Positioning;
using Xunit;
public sealed class HotStoveTests
{
    private static readonly HotStoveProfile P=new(.4f,.3f,.15f,2,2,450,150,900,100000,100000,.1f);
    private static HotStoveState Fixed()=>new(P,new BoundedHotStovePolicy());
    [Theory]
    [InlineData(false,325.0625f)]
    [InlineData(true,320.796875f)]
    public void Run48DamageReproducesLegacyLatchAndBoundedRelease(bool currentPoseKnownSafe,float expectedRelease)
    {
        using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"run48-damage-events.json")));
        var events=json.RootElement.GetProperty("events").EnumerateArray().ToArray();
        Assert.Equal(40,events.Length);
        var old=new HotStoveState(P);var fixedState=Fixed();int index=0;HotStoveView view=default;
        for(int tick=0;tick<=30795;tick++)
        {
            float now=tick/64f-1.265625f;
            while(index<events.Length&&events[index].GetProperty("time").GetSingle()<=now)
            {
                var e=events[index++];float at=e.GetProperty("time").GetSingle(),hp=e.GetProperty("maxHealth").GetSingle(),loss=e.GetProperty("applied").GetSingle();
                old.Record(at,loss,hp,Vector3.Zero);
                fixedState.RecordObserved(e.GetProperty("id").GetUInt64(),at,at,loss,hp,Vector3.Zero);
            }
            if(now>=314.90625f)Assert.True(old.Read(now,1466,false).Active);
            // Exact recorded 13tick phase for the first expiry observation.
            if(tick>=20235&&(tick-20235)%13==0)view=fixedState.Read(now,1466,currentPoseKnownSafe);
            if(tick==20329)Assert.True(view.Active);
        }
        Assert.False(view.Active);Assert.Equal(currentPoseKnownSafe?HotStoveReleaseReason.CurrentPoseSafe:HotStoveReleaseReason.EvidenceExpired,view.LastReleaseReason);
        Assert.Equal(324.96875f,view.AuthorityExpiresAt);Assert.Equal(expectedRelease,view.LastReleaseAt);
        Assert.True(old.Read(480,1466,false).Active); // constructed continuation past165s, not a new runtime witness
        Assert.True(480-314.90625f>165);
        Assert.False(fixedState.Read(480,1466,false).Active);
    }
    [Fact] public void CurrentPoseSafeReleasesDespiteOldDangerZoneAndKeepsFiniteSpatialMemory()
    {
        var s=Fixed();s.RecordObserved(1,1,1,120,1000,Vector3.Zero);
        Assert.True(s.Read(2.99f,1000,true).Active);
        var v=s.Read(3,1000,true);
        Assert.False(v.Active);Assert.True(v.SpatialMemoryActive);
        Assert.Equal(HotStoveReleaseReason.CurrentPoseSafe,v.LastReleaseReason);
        Assert.Equal(new Vector3(3000,0,0),HotStoveSafety.AssessmentPoint(new(3000,0,0),v,true));
        Assert.Equal(Vector3.Zero,HotStoveSafety.AssessmentPoint(new(3000,0,0),v,false));
        Assert.True(HotStoveCost.At(Vector3.Zero,Vector3.Zero,v,P)>0);
        Assert.Equal(0,HotStoveCost.At(Vector3.Zero,Vector3.Zero,s.Read(11,1000),P));
    }
    [Fact] public void ReconstructedGuardianVetoIsRemovedWithoutChangingOrdinaryRisk()
    {
        using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"leash-cautious.json")));
        var profile=StructureDangerProfile.Read(json.RootElement.GetProperty("structureDanger"));
        var zone=new Vector3(7890.15625f,-374.53125f,128);
        var guardian=new StructureHazard(1,new(7040,-1984,128),false,false,false);
        float before=StructureDanger.Score(zone,zone,guardian,profile).Total;
        Assert.InRange(before,15.84f,15.87f);
        Assert.True(StructureDanger.Score(zone,zone,guardian with{Tanked=true},profile).Total>1);
        var old=new HotStoveState(P);var fixedState=Fixed();
        old.Record(1,120,1000,zone);fixedState.Record(1,120,1000,zone);
        Assert.True(old.Read(166,1000,before<=1).Active);
        Assert.False(fixedState.Read(11,1000,false).Active);
        Assert.Equal(before,StructureDanger.Score(zone,zone,guardian,profile).Total);
    }
    [Fact] public void ChipDamageAndCachedReadsNeverRenewEvidenceLease()
    {
        var s=Fixed();s.RecordObserved(1,1,1,120,1000,Vector3.Zero);
        for(int i=1;i<=30;i++)Assert.Equal(11,s.Read(1+i*.01f,1000).AuthorityExpiresAt);
        for(int i=2;i<=10;i++)
        {s.RecordObserved((ulong)i,i,i,1,1000,Vector3.Zero);Assert.Equal(11,s.Read(i,1000).AuthorityExpiresAt);}
        Assert.False(s.Read(11,1000).Active);
        s.RecordObserved(11,12,12,1,1000,Vector3.Zero);Assert.False(s.Read(12,1000).Active);
    }
    [Fact] public void NewQualifyingEvidenceWinsAtExpiryBoundaryAndDuplicateCannotRenew()
    {
        var s=Fixed();s.RecordObserved(1,1,1,120,1000,Vector3.Zero);
        s.RecordObserved(2,11,11,120,1000,Vector3.One);
        Assert.True(s.Read(11,1000,true).Active);Assert.Equal(21,s.Read(11,1000).AuthorityExpiresAt);
        Assert.False(s.RecordObserved(2,12,12,120,1000,Vector3.One));
        Assert.Equal(21,s.Read(12,1000).AuthorityExpiresAt);
        Assert.False(s.RecordObserved(3,11,20,120,1000,Vector3.One));
        Assert.False(s.Read(21,1000).Active);
    }
    [Fact] public void AcceptedDelayedEvidenceUsesEventTimeNotArrivalTime()
    {
        var s=Fixed();s.RecordObserved(1,1,1.2f,120,1000,Vector3.Zero);
        Assert.Equal(11,s.Read(1.2f,1000).AuthorityExpiresAt);
    }
    [Fact] public void LifeAndClockResetClearEmergencyAndMemory()
    {
        var s=Fixed();s.Record(10,120,1000,Vector3.Zero);s.Clear();
        Assert.False(s.Read(10,1000).Active);Assert.False(s.Read(10,1000).SpatialMemoryActive);
        s.Record(20,120,1000,Vector3.Zero);Assert.False(s.Read(1,1000).Active);
    }
    [Fact] public void ObservationOverflowCannotCreateImmortalAuthority()
    {
        var s=Fixed();for(int i=0;i<129;i++)s.RecordObserved((ulong)i+1,1+i*.001f,1+i*.001f,1,1000,Vector3.Zero);
        Assert.True(s.Read(1.129f,1000).Overflow);Assert.True(s.Read(1.129f,1000).Active);
        Assert.False(s.Read(12,1000).Active);
    }
}
