using Bot.Contracts;
using Bot.Utility;
using Xunit;
// N5_CHOOSER_PRIORITY (n4, Option B, USER 03:55 priority order).
public class ChooserPriorityTests
{
 static BotSession Actor()=>new(new(1),new(1),new(1),new(1));
 static Fact<T> K<T>(T value,double at=1)=>new(KnowledgeState.Known,new(true,value),default,new(new(new(new((long)(at*64)),new(at),default),new(100000),new(1)),EvidenceSource.SelfSeen,new(new(1),new(1),new(1))));
 static Fact<T> U<T>(double at=1)=>K(default(T)!,at) with{State=KnowledgeState.Unknown,Value=default};
 static TargetChoiceCandidate C(ulong id,EntityKind kind,float value,PriorityBand band,double at=1)
  =>new(new(new(id),new(1),new(1)),K(kind,at),K(true,at),K(true,at),K(true,at),K(true,at),K(value,at),U<Hp>(at),U<HpPerSecond>(at),U<Seconds>(at),U<Seconds>(at),U<HpPerSecond>(at),U<Fraction>(at))
   {KillValue=K(value,at),PriorityBand=(int)band};
 static TargetChoiceObservation F(double at,params TargetChoiceCandidate[] cs)=>new(new(Actor(),new(new((long)(at*64)),new(at),default),new(100000),new(1),new(1),new(6875)),K(true,at),K(true,at),new(cs));
 static ulong Id(TargetChoiceDecision d)=>d.Focus.Target.HasValue?d.Focus.Target.Value.Id.Value:0;
 static TargetChoicePolicy P(bool priority=true)=>new(new(Enabled:true,SharedKillValue:true,PriorityOrder:priority));
 static ChooserFacts H(float? seen=null,OwnStructureTier t=OwnStructureTier.None,bool hurting=false)=>new(ChooserClass.Hero,seen,t,hurting,false);

 [Fact] public void UserOrderIsTheBandOrder()
 {
  Assert.Equal(PriorityBand.BasePeel,ChooserPriority.Band(H(.9f,OwnStructureTier.Base),.05f)); // peel even at 1/8
  Assert.Equal(PriorityBand.Survive,ChooserPriority.Band(H(.2f,hurting:true),.1f));
  Assert.Equal(PriorityBand.None,ChooserPriority.Band(H(.2f),.1f));                           // at 1/8 only attackers
  Assert.Equal(PriorityBand.Confirm,ChooserPriority.Band(H(.25f,OwnStructureTier.Walker),.5f));
  Assert.Equal(PriorityBand.DefendWalker,ChooserPriority.Band(H(.9f,OwnStructureTier.Walker),.5f));
  Assert.Equal(PriorityBand.DefendT3,ChooserPriority.Band(H(.9f,OwnStructureTier.T3),.5f));
  Assert.Equal(PriorityBand.DefendGuardian,ChooserPriority.Band(H(.9f,OwnStructureTier.Guardian),.5f));
  Assert.Equal(PriorityBand.StructureDamage,ChooserPriority.Band(new(ChooserClass.Structure,null,0,false,true),.5f));
  Assert.Equal(PriorityBand.None,ChooserPriority.Band(new(ChooserClass.Structure,null,0,false,false),.5f)); // gate kept
  Assert.Equal(PriorityBand.Farm,ChooserPriority.Band(new(ChooserClass.SoulOrb,null,0,false,false),.5f));
  Assert.Equal(PriorityBand.HeroDamage,ChooserPriority.Band(H(.9f),.5f));
  Assert.Equal(PriorityBand.HeroDamage,ChooserPriority.Band(H(null),.5f)); // unseen HP is never a confirm
  Assert.True(PriorityBand.BasePeel>PriorityBand.Survive&&PriorityBand.Survive>PriorityBand.Confirm&&PriorityBand.Confirm>PriorityBand.DefendWalker
   &&PriorityBand.DefendWalker>PriorityBand.DefendT3&&PriorityBand.DefendT3>PriorityBand.DefendGuardian&&PriorityBand.DefendGuardian>PriorityBand.StructureDamage
   &&PriorityBand.StructureDamage>PriorityBand.Farm&&PriorityBand.Farm>PriorityBand.HeroDamage);
 }
 [Fact] public void ThreatTierFromOwnStructureRange()
 {
  Assert.Equal(OwnStructureTier.Walker,ChooserPriority.Threatens("walker",1500,1300));
  Assert.Equal(OwnStructureTier.None,ChooserPriority.Threatens("walker",1700,1300));
  Assert.Equal(OwnStructureTier.T3,ChooserPriority.Threatens("barrack",100,null));
  Assert.Equal(OwnStructureTier.Base,ChooserPriority.Threatens("patron",100,null));
  Assert.Equal(OwnStructureTier.None,ChooserPriority.Threatens("walker",float.NaN,1300));
 }
 [Fact] public void BandBeatsValue()
 {
  // A tanked tower (structure band) beats a richer trooper; a farm trooper beats a full-HP hero poke.
  Assert.Equal(2ul,Id(P().Choose(F(1,C(1,EntityKind.Trooper,50,PriorityBand.Farm),C(2,EntityKind.Guardian,5,PriorityBand.StructureDamage)))));
  Assert.Equal(1ul,Id(P().Choose(F(1,C(1,EntityKind.Trooper,5,PriorityBand.Farm),C(2,EntityKind.Hero,50,PriorityBand.HeroDamage)))));
  // A confirmable hero beats everything below it.
  var d=P().Choose(F(1,C(1,EntityKind.Guardian,90,PriorityBand.StructureDamage),C(2,EntityKind.Hero,1,PriorityBand.Confirm)));
  Assert.Equal(2ul,Id(d));Assert.Equal((int)PriorityBand.Confirm,d.PriorityBand);
  // Inside one band, V decides.
  Assert.Equal(3ul,Id(P().Choose(F(1,C(1,EntityKind.Trooper,5,PriorityBand.Farm),C(3,EntityKind.SoulOrb,9,PriorityBand.Farm)))));
 }
 [Fact] public void BandZeroIsNotACandidateAndOffIsUnchanged()
 {
  Assert.Equal(0ul,Id(P().Choose(F(1,C(1,EntityKind.Trooper,50,PriorityBand.None)))));
  // OFF: structures and orbs are not candidates; heroes/troopers rank by kill value as before.
  Assert.Equal(0ul,Id(P(false).Choose(F(1,C(2,EntityKind.Guardian,90,PriorityBand.StructureDamage)))));
  Assert.Equal(2ul,Id(P(false).Choose(F(1,C(1,EntityKind.Trooper,5,PriorityBand.Confirm),C(2,EntityKind.Hero,50,PriorityBand.HeroDamage)))));
 }
 [Fact] public void HigherBandBreaksTheDwell()
 {
  var p=P();
  Assert.Equal(1ul,Id(p.Choose(F(1,C(1,EntityKind.Trooper,5,PriorityBand.Farm)))));
  // 0.05 s later, inside the dwell, a hero drops to a confirm: it wins at once.
  Assert.Equal(2ul,Id(p.Choose(F(1.05,C(1,EntityKind.Trooper,5,PriorityBand.Farm,1.05),C(2,EntityKind.Hero,1,PriorityBand.Confirm,1.05)))));
 }
 [Fact] public void FarmValuesInTheOneUnit()
 {
  // Orbs: deny = the whole orb to us; secure only when an enemy could deny it (expired orbs pay 100%).
  Assert.Equal(.5f*(100+2*10),ChooserPriority.OrbSouls(600),3);
  float deny=ChooserPriority.OrbValue(SoulHintAction.Deny,600,.5f,false,0);
  Assert.True(deny>0);
  Assert.Equal(0,ChooserPriority.OrbValue(SoulHintAction.Secure,600,.5f,false,0));
  Assert.Equal(deny,ChooserPriority.OrbValue(SoulHintAction.Secure,600,.5f,true,0),3);
  Assert.True(ChooserPriority.OrbValue(SoulHintAction.Secure,600,.5f,true,1)<deny); // shared with a nearby ally
  Assert.Equal(0,ChooserPriority.OrbValue(SoulHintAction.None,600,.5f,true,0));
  Assert.True(ChooserPriority.OrbValue(SoulHintAction.Deny,600,float.NaN,false,0)>0);
  Assert.Equal(0,ChooserPriority.BoxValue(81));Assert.True(ChooserPriority.BoxValue(79)>0);
  Assert.Equal(0,ChooserPriority.BoxValue(float.NaN));
 }
 [Fact] public void ActivitiesOnlyNarrow()
 {
  // A fight shoots heroes, not the farm that outranks hero damage in the wave.
  Assert.False(ChooserPriority.Open(ActivityScope.Fight,ChooserClass.Trooper,PriorityBand.Farm,false));
  Assert.False(ChooserPriority.Open(ActivityScope.Fight,ChooserClass.Trooper,PriorityBand.Farm,true)); // a trooper hitting us never pulls aim off the fight
  Assert.True(ChooserPriority.Open(ActivityScope.Fight,ChooserClass.Hero,PriorityBand.HeroDamage,false));
  Assert.True(ChooserPriority.Open(ActivityScope.Wave,ChooserClass.Trooper,PriorityBand.Farm,false));
  // A camp shoots neutrals, boxes and orbs; a full-HP hero poke is closed, a confirm is open everywhere.
  Assert.False(ChooserPriority.Open(ActivityScope.Camp,ChooserClass.Hero,PriorityBand.HeroDamage,false));
  Assert.True(ChooserPriority.Open(ActivityScope.Camp,ChooserClass.Hero,PriorityBand.Confirm,false));
  Assert.True(ChooserPriority.Open(ActivityScope.Camp,ChooserClass.Box,PriorityBand.Farm,false));
  // Retreat: only attackers. Anything is closed at band None.
  Assert.False(ChooserPriority.Open(ActivityScope.Retreat,ChooserClass.Trooper,PriorityBand.Farm,false));
  Assert.True(ChooserPriority.Open(ActivityScope.Retreat,ChooserClass.Trooper,PriorityBand.Survive,true));
  Assert.False(ChooserPriority.Open(ActivityScope.Wave,ChooserClass.Trooper,PriorityBand.None,true));
  // A structure activity clears troopers and hits the gated structure.
  Assert.True(ChooserPriority.Open(ActivityScope.Structure,ChooserClass.Structure,PriorityBand.StructureDamage,false));
  Assert.False(ChooserPriority.Open(ActivityScope.Structure,ChooserClass.Neutral,PriorityBand.Farm,false));
 }
 static ObjectiveFacts O(string role,bool focus=false,bool range=true,bool? tanked=null,bool? us=null,bool ending=true,bool curse=false,float? d3=null,float cap=430,int defenders=0)
  =>new(role,focus,range,tanked,us,ending,curse,d3,cap,defenders);
 [Fact] public void TowerRuleInsideTheChooser()
 {
  Assert.Equal("AdmittedTankedByOurWave",ChooserPriority.Admit(O("guardian",tanked:true,us:false)));
  Assert.Equal("NotTanked",ChooserPriority.Admit(O("guardian",tanked:false)));          // never face-tank
  Assert.Equal("NotTanked",ChooserPriority.Admit(O("walker")));                        // unseen target = not tanked
  Assert.Equal("TowerTargetsUs",ChooserPriority.Admit(O("walker",tanked:true,us:true)));
  Assert.Equal("AdmittedByTowerPlan",ChooserPriority.Admit(O("guardian",focus:true,tanked:false,us:true))); // trade/dive plan admitted it
  Assert.Equal("OutOfRange",ChooserPriority.Admit(O("guardian",range:false,tanked:true)));
  Assert.Equal("EndingRule",ChooserPriority.Admit(O("barrack",tanked:true,ending:false)));
  Assert.Equal("CurseWave",ChooserPriority.Admit(O("barrack",tanked:true,curse:true)));
  Assert.Equal("OutOfScope_MidBoss",ChooserPriority.Admit(O("mid-boss",focus:true)));
 }
 [Fact] public void ShrineAndPatronRules()
 {
  Assert.Equal("AdmittedShrineWithin3DLimit",ChooserPriority.Admit(O("shrine",d3:420)));
  Assert.Equal("ShrineBeyond3DLimit",ChooserPriority.Admit(O("shrine",focus:true,d3:431)));   // even as the activity's focus
  Assert.Equal("ShrineBeyond3DLimit",ChooserPriority.Admit(O("shrine",d3:null)));
  Assert.Equal("ShrineBeyond3DLimit",ChooserPriority.Admit(O("shrine",d3:float.NaN)));
  Assert.Equal("CurseWave",ChooserPriority.Admit(O("shrine",d3:100,curse:true)));
  Assert.Equal("AdmittedPatron",ChooserPriority.Admit(O("patron",defenders:1)));
  Assert.Equal("FightTheDefenders",ChooserPriority.Admit(O("patron",defenders:2)));
  Assert.Equal("CurseWave",ChooserPriority.Admit(O("patron",curse:true)));
  Assert.Equal("EndingRule",ChooserPriority.Admit(O("patron",ending:false)));
  // Defenders take the Patron's band and are open in the structure activity.
  var band=ChooserPriority.Band(new(ChooserClass.Hero,.9f,OwnStructureTier.None,false,false,PitDefender:true),.8f);
  Assert.Equal(PriorityBand.StructureDamage,band);
  Assert.True(ChooserPriority.Open(ActivityScope.Structure,ChooserClass.Hero,band,false));
  Assert.False(ChooserPriority.Open(ActivityScope.Structure,ChooserClass.Hero,PriorityBand.HeroDamage,false));
  // A defender we can confirm is still a confirm.
  Assert.Equal(PriorityBand.Confirm,ChooserPriority.Band(new(ChooserClass.Hero,.2f,OwnStructureTier.None,false,false,PitDefender:true),.8f));
 }
 [Fact] public void StructureValueInTheOneUnit()
 {
  float walker=ChooserPriority.StructureValue("walker",100,3000),guardian=ChooserPriority.StructureValue("guardian",100,3000);
  Assert.True(walker>guardian&&guardian>0);
  Assert.True(ChooserPriority.StructureValue("guardian",100,500)>guardian); // low structure is worth more per second
  Assert.Equal(walker,ChooserPriority.StructureValue("patron",100,3000));
  Assert.Equal(0,ChooserPriority.StructureValue("guardian",0,3000));
  Assert.Equal(0,ChooserPriority.StructureValue("guardian",float.NaN,3000));
 }
}
