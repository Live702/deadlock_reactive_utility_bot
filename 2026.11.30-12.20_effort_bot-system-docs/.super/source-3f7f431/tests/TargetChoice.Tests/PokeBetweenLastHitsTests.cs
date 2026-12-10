using Bot.Contracts;
using Bot.Utility;
using Xunit;
// N5_POKE_BETWEEN_LASTHITS (n1 05:47).
public class PokeBetweenLastHitsTests
{
 static ChooserFacts T(bool? lastHit)=>new(ChooserClass.Trooper,null,OwnStructureTier.None,false,false,LastHittable:lastHit);
 static ChooserFacts H(float? seen=.9f,bool blocked=false)=>new(ChooserClass.Hero,seen,OwnStructureTier.None,false,false,PokeBlocked:blocked);
 [Fact] public void LastHitReachIsSeenHpWithinTheShortWindow()
 {
  Assert.True(ChooserPriority.LastHittable(40,100));   // 40 <= 100 x 0.5
  Assert.False(ChooserPriority.LastHittable(60,100));
  Assert.Null(ChooserPriority.LastHittable(null,100)); // unseen HP: not decided
  Assert.Null(ChooserPriority.LastHittable(40,0));
  Assert.Null(ChooserPriority.LastHittable(float.NaN,100));
 }
 [Fact] public void OrderIsConfirmThenLastHitThenPokeThenIdleTrooper()
 {
  var confirm=ChooserPriority.Band(H(.2f),.8f);var lastHit=ChooserPriority.Band(T(true),.8f);
  var poke=ChooserPriority.Band(H(),.8f);var idle=ChooserPriority.Band(T(false),.8f);
  Assert.Equal(PriorityBand.Confirm,confirm);Assert.Equal(PriorityBand.Farm,lastHit);
  Assert.Equal(PriorityBand.HeroDamage,poke);Assert.Equal(PriorityBand.WaveIdle,idle);
  Assert.True(confirm>lastHit&&lastHit>poke&&poke>idle&&idle>PriorityBand.None);
  Assert.Equal(PriorityBand.Farm,ChooserPriority.Band(T(null),.8f)); // flag OFF / unknown: unchanged
  Assert.True(ChooserPriority.Open(ActivityScope.Wave,ChooserClass.Trooper,PriorityBand.WaveIdle,false));
 }
 [Fact] public void PokeOnlyUnderTheExistingSafetyRules()
 {
  Assert.False(ChooserPriority.PokeBlocked(true,false,.8f,.3f));
  Assert.True(ChooserPriority.PokeBlocked(false,false,.8f,.3f)); // no own line of fire
  Assert.True(ChooserPriority.PokeBlocked(true,true,.8f,.3f));   // inside an untanked enemy tower
  Assert.True(ChooserPriority.PokeBlocked(true,false,.3f,.3f));  // at the retreat floor
  Assert.True(ChooserPriority.PokeBlocked(true,false,float.NaN,.3f));
  Assert.True(ChooserPriority.PokeBlocked(true,false,.8f,.3f,1201));Assert.False(ChooserPriority.PokeBlocked(true,false,.8f,.3f,1200));Assert.True(ChooserPriority.PokeBlocked(true,false,.8f,.3f,float.NaN));
  // A blocked poke is not a candidate; a blocked hero that is confirmable is still a confirm.
  Assert.Equal(PriorityBand.None,ChooserPriority.Band(H(blocked:true),.8f));
  Assert.Equal(PriorityBand.Confirm,ChooserPriority.Band(H(.2f,blocked:true),.8f));
 }
}
// n1 06:12: with no last-hit available, the poke build must never leave "no target"; fire share equals the
// farm-only baseline (run-111 behaviour), frame by frame.
public class PokeNeverNoTargetTests
{
 static BotSession Actor()=>new(new(1),new(1),new(1),new(1));
 static Fact<T> K<T>(T value,double at)=>new(KnowledgeState.Known,new(true,value),default,new(new(new(new((long)(at*64)),new(at),default),new(100000),new(1)),EvidenceSource.SelfSeen,new(new(1),new(1),new(1))));
 static Fact<T> U<T>(double at)=>K(default(T)!,at) with{State=KnowledgeState.Unknown,Value=default};
 static TargetChoiceCandidate C(ulong id,EntityKind kind,float value,PriorityBand band,double at)
  =>new(new(new(id),new(1),new(1)),K(kind,at),K(true,at),K(true,at),K(true,at),K(true,at),K(value,at),U<Hp>(at),U<HpPerSecond>(at),U<Seconds>(at),U<Seconds>(at),U<HpPerSecond>(at),U<Fraction>(at))
   {KillValue=K(value,at),PriorityBand=(int)band};
 static TargetChoiceObservation F(double at,params TargetChoiceCandidate[] cs)=>new(new(Actor(),new(new((long)(at*64)),new(at),default),new(100000),new(1),new(1),new(6875)),K(true,at),K(true,at),new(cs));
 static TargetChoicePolicy P()=>new(new(Enabled:true,SharedKillValue:true,PriorityOrder:true));
 static (int Targeted,int Fired) Run(Func<double,TargetChoiceObservation> frame)
 {
  var p=P();int t=0,f=0;
  for(int i=0;i<300;i++){var d=p.Choose(frame(1+i*.2));if(d.Focus.Target.HasValue)t++;if(d.Fire==FireDisposition.Request)f++;}
  return (t,f);
 }
 [Fact] public void NoLastHitStillTargetsAndFiresEveryFrame()
 {
  // Baseline (poke OFF): the wave troopers are Farm.
  var baseline=Run(at=>F(at,C(1,EntityKind.Trooper,8,PriorityBand.Farm,at),C(2,EntityKind.Trooper,9,PriorityBand.Farm,at)));
  // Poke ON, no last-hit, no hero: the same troopers are WaveIdle and still targeted and fired.
  var idle=Run(at=>F(at,C(1,EntityKind.Trooper,8,PriorityBand.WaveIdle,at),C(2,EntityKind.Trooper,9,PriorityBand.WaveIdle,at)));
  // Poke ON with a blocked hero (band None): the trooper still fires.
  var blocked=Run(at=>F(at,C(1,EntityKind.Trooper,8,PriorityBand.WaveIdle,at),C(3,EntityKind.Hero,2,PriorityBand.None,at)));
  // Poke ON with a pokeable hero: the hero fires.
  var poke=Run(at=>F(at,C(1,EntityKind.Trooper,8,PriorityBand.WaveIdle,at),C(3,EntityKind.Hero,2,PriorityBand.HeroDamage,at)));
  Assert.Equal((300,300),baseline);
  Assert.Equal(baseline,idle);Assert.Equal(baseline,blocked);Assert.Equal(baseline,poke);
 }
 [Fact] public void AlternatingLastHitWindowsNeverDropTheTarget()
 {
  // Every third frame a trooper enters last-hit reach (Farm); otherwise WaveIdle, with a pokeable hero present.
  var r=Run(at=>{bool lh=((int)Math.Round((at-1)/.2))%3==0;
   return F(at,C(1,EntityKind.Trooper,8,lh?PriorityBand.Farm:PriorityBand.WaveIdle,at),C(3,EntityKind.Hero,2,PriorityBand.HeroDamage,at));});
  Assert.Equal((300,300),r);
 }
}
