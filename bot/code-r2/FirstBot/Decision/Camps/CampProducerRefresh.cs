namespace MetaBot.Decision.Camps;
// n1-directed producer experiment. Budgets schedule work; they grant no observation.
public sealed class CampRefreshLimiter
{
    public const int PerSecond=32,PerCapture=2;
    private readonly float[] starts=new float[PerSecond];private int head,count,lastTick=-1;private float lastTime=float.NegativeInfinity;
    public bool TryStart(int tick,float now,bool fullPlan)
    {
        if(tick<0||!float.IsFinite(now)||fullPlan)return false;
        if(tick<lastTick||now<lastTime){head=count=0;lastTick=-1;}
        if(tick==lastTick)return false;
        while(count>0&&now-starts[head]>=1){head=(head+1)%PerSecond;count--;}
        if(count==PerSecond)return false;
        starts[(head+count)%PerSecond]=now;count++;lastTick=tick;lastTime=now;return true;
    }
}
public sealed class CampRefreshOrder
{
    private readonly uint[] attemptedHandles=new uint[3];private readonly float[] attemptedAt=new float[3];
    public int Select(CampSensingCohort cohort,ReadOnlySpan<CampMember> members,float now,Span<uint> output)
    {
        if(!float.IsFinite(now)||cohort.CampId<=0)return 0;
        Span<int> slots=stackalloc int[3];int count=0;
        for(int i=0;i<3;i++)
        {
            uint handle=cohort.Handles[i];if(handle==0||members[i].Handle==handle&&members[i].Dead)continue;
            if(attemptedHandles[i]!=handle||now<attemptedAt[i]){attemptedHandles[i]=handle;attemptedAt[i]=float.NegativeInfinity;}
            slots[count++]=i;
        }
        // A denied/unseen member must not monopolize every probe. Successful
        // admission and attempted work both move it behind older work, ONLY here.
        float Recency(int slot,ReadOnlySpan<CampMember> known)=>MathF.Max(attemptedAt[slot],known[slot].Handle==cohort.Handles[slot]?known[slot].SeenAt:float.NegativeInfinity);
        for(int i=0;i<count;i++)for(int j=i+1;j<count;j++)if(Recency(slots[j],members)<Recency(slots[i],members))
        {int swap=slots[i];slots[i]=slots[j];slots[j]=swap;}
        int take=Math.Min(Math.Min(output.Length,CampRefreshLimiter.PerCapture),count);
        for(int i=0;i<take;i++){int slot=slots[i];output[i]=cohort.Handles[slot];attemptedAt[slot]=now;}
        return take;
    }
}
