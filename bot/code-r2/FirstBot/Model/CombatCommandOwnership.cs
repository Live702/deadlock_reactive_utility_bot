namespace MetaBot.Model;
public readonly record struct CommandOwnershipDecision(bool Controls,bool ReleaseHeld,bool LogYield);
public sealed class CombatCommandOwnership
{
    private bool _yielded;
    public CommandOwnershipDecision Evaluate(bool nativeAiEnabled)
    {
        if(!nativeAiEnabled){_yielded=false;return new(true,false,false);}
        bool first=!_yielded;_yielded=true;return new(false,first,first);
    }
}
public static class CombatReach
{
    public static bool CanMove(bool admitted,bool routeAvailable)=>admitted && routeAvailable;
    public static bool CanAttack(bool admitted,bool alive,bool permitted,float distance,float range)
        =>admitted && alive && permitted && float.IsFinite(distance) && distance>=0 && distance<=range;
}
