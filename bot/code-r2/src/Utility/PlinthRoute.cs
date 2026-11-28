namespace Bot.Utility;

// J20b (run 116: 0 bot-seconds within 450 u of a shrine; the closest was 788 u and 360 u BELOW the plinth, while all 16
// plinth snaps were SnappedOnTop). The stand was right but not walkable from where the bot stood. Flag
// N5_PLINTH_ROUTE: keep the plinth top only if a full nav path reaches it; else the nearest path-reachable stand
// within the shrine's live 3-D damage cap; else no shrine offer (no stalling below it).
public static class PlinthRoute
{
    public const float CheckRadius=1000f;          // GlobalNav endpoint bound (<= 1000 u)
    public static readonly float[] Radii=[150f,250f,350f];public const int Angles=8;
    public const double RecheckSeconds=10;
    // Candidate stands around the shrine: rings at the plinth-top z and at our ground z, kept only within the cap.
    public static IEnumerable<(float X,float Y,float Z)> Ring(float sx,float sy,float sz,float groundZ,float cap)
    {
        foreach(float z in new[]{sz,groundZ})
            foreach(float r in Radii)
                for(int k=0;k<Angles;k++)
                {
                    double t=2*Math.PI*k/Angles;float x=sx+(float)(r*Math.Cos(t)),y=sy+(float)(r*Math.Sin(t));
                    if(WithinCap(x,y,z,sx,sy,sz,cap))yield return (x,y,z);
                }
    }
    public static bool WithinCap(float x,float y,float z,float sx,float sy,float sz,float cap)
    {
        if(!float.IsFinite(cap))return true;float dx=x-sx,dy=y-sy,dz=z-sz;
        return dx*dx+dy*dy+dz*dz<=cap*cap;
    }
}
