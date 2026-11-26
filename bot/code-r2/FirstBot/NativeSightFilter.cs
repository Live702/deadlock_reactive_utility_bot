using System.Runtime.CompilerServices;
using System.Numerics;
using System.Runtime.InteropServices;
using DeadworksManaged.Api;
// Mirrors the SDK's two-entry CTraceFilter vtable; no game-object offsets or pointer dereferences.
// Query context is scoped to the synchronous trace, and contains only exact current entity pointers.
internal static unsafe class NativeSightFilter
{
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_LEARNING_SIGHT_FILTER")=="1"&&Environment.GetEnvironmentVariable("N5_LEASHING_SLICE")=="1"&&Environment.GetEnvironmentVariable("N5_PROTO")!="1";
    [ThreadStatic] internal static bool LastUsed;
    private static int Tick=-1;
    private static readonly HashSet<nint> Nav=new(),AmberGuardians=new(),SapphireGuardians=new();
    [ThreadStatic] private static HashSet<nint>? ActiveGuardians;
    [ThreadStatic] private static bool ActiveNav;
    [ThreadStatic] private static nint ActiveObserver;
    internal static readonly bool Supported=Unsafe.SizeOf<CTraceFilter>()==72&&Marshal.OffsetOf<CTraceFilter>(nameof(CTraceFilter.QueryShapeAttributes)).ToInt32()==8;
    private static void Refresh()
    {
        if(Tick==GlobalVars.TickCount)return;
        Nav.Clear();AmberGuardians.Clear();SapphireGuardians.Clear();
        foreach(var e in Entities.ByDesignerName("func_nav_markup"))if(e.Handle is var ptr&&ptr!=0)Nav.Add(ptr);
        foreach(var e in NativeCandidateInventory.For(NativeCandidateInventory.Guardian))
            if(e.Handle is var ptr&&ptr!=0&&e.TeamNum is 2 or 3)(e.TeamNum==2?AmberGuardians:SapphireGuardians).Add(ptr);
        Tick=GlobalVars.TickCount;
    }
    [UnmanagedCallersOnly] private static void Destroy(CTraceFilter* filter,byte flags){}
    [UnmanagedCallersOnly] private static byte ShouldHit(CTraceFilter* filter,nint entity)
        =>entity==0||entity==ActiveObserver||ActiveGuardians?.Contains(entity)==true||ActiveNav&&Nav.Contains(entity)?(byte)0:(byte)1;
    internal static void Run(CBaseEntity observer,bool viewRay,ref CTraceFilter filter,Vector3 eye,Vector3 endpoint,ref CGameTrace trace)
    {
        Refresh();var previous=ActiveGuardians;bool previousNav=ActiveNav;nint previousObserver=ActiveObserver;
        nint* table=stackalloc nint[2]{(nint)(delegate* unmanaged<CTraceFilter*,byte,void>)&Destroy,(nint)(delegate* unmanaged<CTraceFilter*,nint,byte>)&ShouldHit};
        // Offset0 is the SDK-documented CTraceFilter vtable, checked with the typed layout above.
        Unsafe.As<CTraceFilter,nint>(ref filter)=(nint)table;
        ActiveObserver=observer.Handle;ActiveGuardians=observer.TeamNum==2?AmberGuardians:SapphireGuardians;ActiveNav=viewRay;
        try{Trace.TraceShape(eye,endpoint,new Ray_t{Type=RayType_t.Line},filter,ref trace);}finally{ActiveObserver=previousObserver;ActiveGuardians=previous;ActiveNav=previousNav;}
    }
}
