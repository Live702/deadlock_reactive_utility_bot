using System.Numerics;
using Bot.Contracts;
namespace Bot.Perception;

public sealed record HeroContact(bool Supported,double Seconds,int Samples,float SpeedReserve,string Reason);
// Conditional short-horizon motion prediction, NOT an ability-aware upper bound.
public sealed class HeroMotionPerception
{
    private BotSession owner;private bool begun;
    private readonly Dictionary<EntityRef,Queue<(double At,Vector3 Position)>> history=[];
    public HeroContact Observe(BotSession actor,EntityRef target,double at,Vector3 self,Vector3 enemy,float weaponRange)
    {
        if(!begun||owner!=actor){owner=actor;begun=true;history.Clear();}
        bool finite(Vector3 v)=>float.IsFinite(v.X)&&float.IsFinite(v.Y)&&float.IsFinite(v.Z);
        HeroContact No(string why,int count=0)=>new(false,0,count,0,why);
        if(!double.IsFinite(at)||!finite(self)||!finite(enemy)||!float.IsFinite(weaponRange)||weaponRange<=0)return No("MotionInputUnknown");
        if(!history.TryGetValue(target,out var q)){if(history.Count>=64)return No("MotionCapacity");history[target]=q=new();}
        if(q.Count>0&&(at<=q.Last().At||at-q.Last().At>.25))q.Clear();
        q.Enqueue((at,enemy));while(q.Count>3)q.Dequeue();
        if(q.Count<3)return No("MotionSamplesInsufficient",q.Count);
        float distance=Vector3.Distance(self,enemy),margin=weaponRange-distance-64;
        if(distance>weaponRange||margin<=0)return No("OutOfRangeOrMargin",q.Count);
        var samples=q.ToArray();float speed=0;
        for(int i=1;i<samples.Length;i++)speed=Math.Max(speed,Vector3.Distance(samples[i].Position,samples[i-1].Position)/(float)(samples[i].At-samples[i-1].At));
        if(!float.IsFinite(speed)||speed>1000)return No("UnsupportedDashOrMotion",q.Count);
        float reserve=Math.Max(400,speed*1.5f);
        double contact=Math.Min(.25,margin/reserve);
        return new(true,contact,q.Count,reserve,"ConditionalMotionPrediction_AbilitiesDashesEscapesUnsupported");
    }
}
