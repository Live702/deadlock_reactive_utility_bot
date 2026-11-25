using System.Numerics;
using System.Text.Json;
namespace MetaBot.Model;
// Payload construction is shared so synthetic serialization warms the actual rare-branch types.
public static class LaneBranchEvidence
{
    public static readonly JsonSerializerOptions Json=new(){IncludeFields=true};
    public static string Serialize(float time,string kind,object value)=>JsonSerializer.Serialize(new{time,kind,value},Json);
    public static object EnemyFront(uint actor,int lane,float progress,float? friendly,float? enemy,string action)=>
        new{actor,lane,actorProgress=progress,friendlyFront=friendly,enemyFront=enemy,action,approachMargin=EnemyWaveGuard.ApproachMargin,
            source="n2 09.25.06 hard guard; admitted grounded fronts; classifier unchanged"};
    public static object Escape(uint actor,int lane,float from,float to,float goal,float? friendly,float? enemy)=>
        new{actor,lane,fromProgress=from,toProgress=to,finalGoalProgress=goal,friendlyFront=friendly,enemyFront=enemy,strictlyBackward=to<from,
            source="game-frame intent composition; native usercmd hook applies cached scalar input; no usercmd I/O"};
    public static object Backward(uint actor,int lane,int candidate,float front,float actorRuleProgress,RetreatPathDecision result,string status)=>
        new{actor,lane,candidate,targetProgress=WaveRetreatPolicy.BackwardGoal(front,candidate),actorRuleProgress,
            firstProgress=result.FirstProgress,complete=result.Complete,backward=result.Backward,status,firstWaypoint=result.First,
            outcome=result.Backward?"accepted":candidate==3?"rejected; pin next":"rejected; next150 backward candidate"};
    public static object Losing(uint actor,int lane,bool losing,int friendly,int enemy,float progress,float? guardian)=>
        new{actor,lane,action=losing?"trigger":"cancel",groundedFriendly=friendly,groundedEnemy=enemy,actorRuleProgress=progress,guardianProgress=guardian,
            authority="n2 06.23.09 developer default: <=1 friendly or <=2 with enemy>=friendly+2; latch until recovery; native counts via current admission"};
    public static object Clamp(uint actor,int lane,Vector3 original,Vector3 clamped)=>new{actor,lane,original,clamped,clampDistance=Vector3.Distance(original,clamped),
        rule="004 laning max(runtime/entity range,1300)+100; goal adds25 follower-arrival margin",reason="tower pushing deferred to016/017"};
}
