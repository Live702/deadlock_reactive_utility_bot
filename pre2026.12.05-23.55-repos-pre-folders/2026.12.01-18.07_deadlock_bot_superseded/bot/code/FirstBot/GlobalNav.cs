using System.Diagnostics;
using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;

internal static class GlobalNav
{
    private static NativePathBudget Budget=new();
    internal static string LastStatus {get;private set;}="not-requested";
    internal static bool LastNativeFailed {get;private set;}
    internal static void Clear()=>Budget=new();
    internal static void SetRetreat(uint actor,bool pending)=>Budget.SetRetreat(actor,pending);
    internal static NavPath? FindPath(Vector3 from,Vector3 to,int hull=0,bool allowPartial=false,bool simplify=true,bool retreat=false,bool bootstrap=false)
    {
        int tick=GlobalVars.TickCount;
        LastNativeFailed=false;
        string status=Budget.Admit(tick,from,to,hull,allowPartial,simplify,retreat,bootstrap);LastStatus=status;
        if(status!="admitted")return null;
        PluginFrameCosts.RecordNavCall();
        long start=Stopwatch.GetTimestamp();NavPath? path=null;
        try
        {
            path=Nav.FindPath(from,to,hull:hull,allowPartial:allowPartial,simplify:simplify);
            LastNativeFailed=path==null || Vector3.Distance(path.End,to)>40;
            if(LastNativeFailed){Budget.Failed(from,to,hull,allowPartial,simplify);return null;}
            return path;
        }
        catch {LastNativeFailed=true;Budget.Failed(from,to,hull,allowPartial,simplify);throw;}
        finally
        {
            Console.WriteLine("N5_NATIVE_PATH "+JsonSerializer.Serialize(new{tick,time=GlobalVars.CurTime,from=new{x=from.X,y=from.Y,z=from.Z},to=new{x=to.X,y=to.Y,z=to.Z},hull,allowPartial,simplify,retreat,bootstrap,
                complete=!LastNativeFailed,length=path?.Length,elapsedMs=Stopwatch.GetElapsedTime(start).TotalMilliseconds,
                scope="shared global one-FindPath-per-frame token; native wrapper latency, including interop/result construction; <=1000-unit endpoints except n2 23.24.28 bounded per-life bootstrap; failed pairs retained for run"}));
        }
    }
}
