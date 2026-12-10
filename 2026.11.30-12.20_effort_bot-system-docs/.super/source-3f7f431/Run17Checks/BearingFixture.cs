using System.Text.Json;
using MetaBot.Model;
internal static class BearingFixture
{
 internal static void Run(string path)
 {
  var buffer=new BearingBuffer();var lines=new List<string>();
  for(int tick=0;tick<=156;tick+=13){
   bool admitted=tick<=65;object[] enemies=admitted?[new{handle=99,@class="Trooper",team=3,alive=true,fields=(int)(PolicyFields.Seen|PolicyField.SelfLineOfFire),selfLine=true,observer=1,admittedTick=tick,evidenceAt=tick/64f,bearing=0,distance3d=500,distanceXY=500}]:[];
   buffer.Add(1,new{observedTick=tick,observedTime=tick/64f,frameTick=tick,auditValid=true,auditId=tick+1,consumer="leash-plan",setComplete=true,ownAlive=true,ready=true,observerAvailable=true,sensingStatus="Ready",phase="gameframe-plan-after-selection",viewSource="own-native-eye-yaw",ownYaw=admitted?0:100,ownPitch=0,configuredFov=120,configuredFovSource="synthetic fixture explicit cone",weaponRange=1000,rangeValid=true,rangeSource="synthetic-verified-VData",weaponProfile="fixture",reasonKnownBits=15,reasonActiveBits=0,reasonTick=tick,reasonEpoch=1,epoch=1,enemies},enemies.Length,0);
   var envelope=buffer.Flush(1,1,2,1,tick,tick/64f)!;lines.Add("N5_ADMITTED_BEARING "+JsonSerializer.Serialize(envelope));
  }
  File.WriteAllLines(path,lines);Console.WriteLine("SYNTHETIC object-wire fixture via production buffer/converter; current admission then supported loss, frozen-bearing reader-only turn. No game calls.");
 }
}
