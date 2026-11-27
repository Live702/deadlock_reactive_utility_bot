using MetaBot.Decision.Fixtures;
namespace MetaBot.Decision.Activities;
public readonly record struct PressureStructureValue(bool Eligible,float Dealt,float Taken,float Objective,float Net,float Score,string Reason);
public static class PressureStructureOpportunity
{
    public const float AvailabilityPrior=.5f;
    // A planning objective, NOT shot utility or permission to fire.
    public static PressureStructureValue Evaluate(bool wave,bool alive,bool inRange,bool weaponBound,float dps,float horizon,float travel,float incoming,float? hp,float weight)
    {
        if(!wave||!alive||!inRange||!weaponBound)return new(false,0,0,0,0,0,"wave/current objective/weapon prerequisite missing");
        if(!float.IsFinite(dps)||dps<=0||!float.IsFinite(horizon)||horizon<=0||!float.IsFinite(travel)||travel<0||!float.IsFinite(incoming)||incoming<0||!float.IsFinite(weight)||weight<0||hp.HasValue&&(!float.IsFinite(hp.Value)||hp<=0))return new(false,0,0,0,0,0,"invalid model input");
        float dealt=dps*MathF.Max(0,horizon-travel)*AvailabilityPrior;
        if(hp is{} health)dealt=MathF.Min(dealt,health);
        float taken=incoming*horizon,objective=dealt,net=dealt+objective-taken;
        return new(net>0,dealt,taken,objective,net,weight*net,net>0?"positive projected wave-backed objective exchange":"nonpositive projected exchange");
    }
    public static bool PositionModel(LeashMovementExecutor executor,bool pose,bool towerFlag,bool tradeFlag)
        =>pose&&(executor==LeashMovementExecutor.Delegation||towerFlag||tradeFlag);
}
