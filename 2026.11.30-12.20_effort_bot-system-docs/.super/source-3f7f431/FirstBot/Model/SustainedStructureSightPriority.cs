namespace MetaBot.Model;
// Producer scheduling only. Selection does not confer visibility, aggro or attack permission.
public static class SustainedStructureSightPriority
{
    public static bool Promote<T>(List<T> candidates,Func<T,bool> enemyStructure,Func<T,float> distanceSquared,float observerRange)
    {
        if(!float.IsFinite(observerRange)||observerRange<=0)return false;
        int nearest=-1;float best=observerRange*observerRange;
        for(int i=0;i<candidates.Count;i++)
        {
            if(!enemyStructure(candidates[i]))continue;
            float d=distanceSquared(candidates[i]);
            if(!float.IsFinite(d)||d<0||d>best)continue;
            if(nearest>=0&&d==best)continue;
            nearest=i;best=d;
        }
        if(nearest<0)return false;
        var target=candidates[nearest];candidates.RemoveAt(nearest);candidates.Insert(0,target);return true;
    }
}
