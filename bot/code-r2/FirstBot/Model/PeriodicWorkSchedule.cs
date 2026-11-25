namespace MetaBot.Model;
// Developer phases distribute existing polling cadences; no actor facts are carried between captures.
public static class PeriodicWorkSchedule
{
    public static float Next(float now,float period,float phase)
    {
        if(!float.IsFinite(now) || !float.IsFinite(period) || period<=0 || !float.IsFinite(phase))throw new ArgumentOutOfRangeException();
        phase=((phase%period)+period)%period;
        double next=(Math.Floor(((double)now-phase)/period)+1)*period+phase;
        float result=(float)next;
        if(result<=now)result=(float)(next+period);
        return result>now?result:MathF.BitIncrement(now);
    }
}
