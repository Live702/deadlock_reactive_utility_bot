using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using System.Numerics;
// Option B R4 (n1 04:16; n2 04:33 rework; n8 04:30 read of native boarding, re-implemented, no code copied).
// N5_OWN_ZIPLINE=1 (with N5_PHASE_ZIPLINE=1): the existing trip policy (ZiplineTravelPolicy) runs on the AI-off path for
// ANY executor (the native mover is the locomotion library under AI-off). All input is OUR usercmd, no Force:
// - Boarding: at the board point, face the entry rope and HOLD Zipline (bit 56) in the held mask, continuously from the
//   first tick through attach states 1 (AwaitingTether), 2 (Latched) until 3 (Attached) or UsingZipline. The press edge
//   is sent once; it is never re-pressed while the state is 1 or more (a fresh press while riding detaches).
//   Activation needs a 0.175 s minimum hold (n8): the hold lasts the whole boarding stage.
// - Riding: no move axes, no Jump, no Mantle, no Zipline; we look along the ride toward the exit.
// - Dismount: a FRESH usercmd Mantle press (edge), retried every 0.5 s until the attach state returns to 0.
// - Guard: while our own attach state is 1 or more, R3 unstick and every Jump/Mantle bit are suppressed (n8 trap).
internal static partial class LeashingNativeController
{
    // Read BOTH flags from the environment here. Run 113: "&&ZiplineTravelEnabled" read a static field of another
    // partial file whose initializer had not run yet (initializers run in compile order; OwnZipline.cs sorts first),
    // so this was always false and no trip ever ran (0 N5_ZIPLINE_TRAVEL rows).
    internal static readonly bool OwnZiplineEnabled=Environment.GetEnvironmentVariable("N5_OWN_ZIPLINE")=="1"&&Environment.GetEnvironmentVariable("N5_PHASE_ZIPLINE")=="1";
    // n1 06:3x (run 113 never left LANING; Valve's hybrid rides in laning: base->lane after respawn/shop, retreat home).
    // N5_OWN_ZIPLINE_LANING=1: our trip may also be offered in LANING, for the long legs of LanePresence (back to our
    // wave), Buy (to and from the shop) and RetreatHeal (home), all still under the trip's 60% HP floor and self-safe check.
    // The same ZiplineTravelPolicy decides: only a FASTER safe route is offered.
    internal static readonly bool OwnZiplineLaningEnabled=OwnZiplineEnabled&&Environment.GetEnvironmentVariable("N5_OWN_ZIPLINE_LANING")=="1";
    internal const ulong ZiplineBit=1UL<<56,MantleBit=1UL<<48;
    internal const int OwnDismountRetryTicks=32;
    // n8: MaxMountDistance2D "15m" is about 590 u only if 1 m = 39.37 u (units not decoded): an upper bound, so board closer.
    internal const float OwnMountDistance=400;
    private sealed class OwnZiplineInput{internal uint Life;internal bool Holding,EdgeSent;internal int HoldTicks,DismountPresses,NextDismountTick;internal string States="";internal int? LastState;internal int OrphanPresses,OrphanNextTick;internal double OrphanFailure=double.NaN;internal string? OrphanReason;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,OwnZiplineInput> OwnZiplineInputs=new();

    internal static int? OwnZiplineAttachState(CCitadelPlayerPawn pawn)
        =>pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.Ability_ZipLine)?.Schema is Schema.CCitadel_Ability_ZipLine zip?(int)zip.m_eAttachState:null;
    // R3 / traversal guard: on (or latching to) a zipline.
    internal static bool OwnOnZipline(CCitadelPlayerPawn pawn)
        =>OwnZiplineEnabled&&(OwnZiplineAttachState(pawn) is >=1||pawn.ModifierProp?.HasModifierState(EModifierState.UsingZipline)==true);

    private static void OwnZiplineCommand(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB cmd)
    {
        var b=cmd.Base!;b.Forwardmove=0;b.Leftmove=0;b.ButtonsPb!.Buttonstate1=0;b.ButtonsPb.Buttonstate2=0;b.ButtonsPb.Buttonstate3=0;
        if(a.NativeOrder.Active){CancelNativeOrder(a,pawn);a.NativeOrder.Clear();}
        if(!ZiplineTrips.TryGetValue(a,out var s))return;
        var z=OwnZiplineInputs.GetValue(a,_=>new());if(z.Life!=a.Life){OwnZiplineInputs.Remove(a);z=new(){Life=a.Life};OwnZiplineInputs.Add(a,z);}
        int tick=GlobalVars.TickCount;int? state=OwnZiplineAttachState(pawn);bool riding=pawn.ModifierProp?.HasModifierState(EModifierState.UsingZipline)==true||state==3;
        if(state!=z.LastState){z.States+=(z.States.Length>0?">":"")+(state?.ToString()??"?");z.LastState=state;}
        var stage=s.Trip.Stage;ulong held=0,edge=0;string action="none";
        if(stage==Bot.Contracts.ZiplineTravelStage.Boarding&&s.BoardRequested&&!riding)
        {
            // Hold from the first boarding tick through states 1 and 2; the edge exactly once.
            held=ZiplineBit;if(!z.EdgeSent&&(state??0)==0){edge=ZiplineBit;z.EdgeSent=true;}
            z.Holding=true;z.HoldTicks++;action=edge!=0?"ZiplinePress":"ZiplineHold";
            Look(b,pawn,Vector(s.Route.EntryRope),true);
        }
        else
        {
            if(z.Holding){z.Holding=false;action="ZiplineRelease";}
            if(stage==Bot.Contracts.ZiplineTravelStage.Detaching&&(state??0)!=0&&tick>=z.NextDismountTick)
            {held=MantleBit;edge=MantleBit;z.DismountPresses++;z.NextDismountTick=tick+OwnDismountRetryTicks;action="MantleDismountPress";}
            Look(b,pawn,s.Exit,false);
        }
        b.ButtonsPb.Buttonstate1=held;b.ButtonsPb.Buttonstate2=edge;
        if(action!="none"&&action!="ZiplineHold"||z.HoldTicks%16==1&&action=="ZiplineHold")
            EvidenceJournalWorker.EnqueueDiagnostic("N5_OWN_ZIPLINE_INPUT",new{actor=a.Handle,life=a.Life,tick,stage=stage.ToString(),action,attachState=state,riding,
                attachSequence=z.States,holdTicks=z.HoldTicks,dismountPresses=z.DismountPresses,distanceToBoard=Vector3.Distance(pawn.Position,s.Board),
                position=new{pawn.Position.X,pawn.Position.Y,pawn.Position.Z},path=s.Route.Path,s.Route.Direction,zipBitMatchesEnum=ZiplineBit==(ulong)InputButton.Zipline,
                scope="our usercmd zipline input (no Force): Zipline bit 56 held through attach 1/2 until 3, edge once; Mantle edge dismount retried 0.5 s until attach 0; input is not attachment"});
    }
    private static void Look(CBaseUserCmdPB b,CCitadelPlayerPawn pawn,Vector3 at,bool pitch)
    {
        var d=at-pawn.EyePosition;float flat=MathF.Sqrt(d.X*d.X+d.Y*d.Y);
        if(flat<1||b.Viewangles is not{} v)return;
        v.Y=MathF.Atan2(d.Y,d.X)*180/MathF.PI;v.X=pitch?-MathF.Atan2(d.Z,flat)*180/MathF.PI:0;
    }
    // Run 109 follow-up (WrongDirection etc.): our trip FAILED while we are still latched or riding. The trip releases
    // control, so without this we would ride to the end of the line. Drop off with a fresh usercmd Mantle press, retried
    // every 0.5 s until the attach state is 0; no axes, Jump or Attack meanwhile. Only after OUR trip failed.
    private static bool OwnZiplineOrphanRide(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB cmd)
    {
        if(!ZiplineTrips.TryGetValue(a,out var s)||s.Trip.Active||s.Trip.Stage!=Bot.Contracts.ZiplineTravelStage.Failed||!OwnOnZipline(pawn))return false;
        var z=OwnZiplineInputs.GetValue(a,_=>new());if(z.Life!=a.Life){OwnZiplineInputs.Remove(a);z=new(){Life=a.Life};OwnZiplineInputs.Add(a,z);}
        var b=cmd.Base!;b.Forwardmove=0;b.Leftmove=0;b.ButtonsPb!.Buttonstate1=0;b.ButtonsPb.Buttonstate2=0;b.ButtonsPb.Buttonstate3=0;
        if(a.NativeOrder.Active){CancelNativeOrder(a,pawn);a.NativeOrder.Clear();}
        int tick=GlobalVars.TickCount;int? state=OwnZiplineAttachState(pawn);
        // One failure = one RetryAfter stamp (s.Reason can change every tick after the trip lets go).
        if(z.OrphanFailure!=s.Trip.RetryAfter){z.OrphanFailure=s.Trip.RetryAfter;z.OrphanReason=s.Reason;z.OrphanPresses=0;z.OrphanNextTick=tick;}
        if(tick<z.OrphanNextTick)return true;
        z.OrphanNextTick=tick+OwnDismountRetryTicks;
        // n2 04:47 landing gate. LandingSafetyWithdrawn = the trip itself judged the landing unsafe: ride on. Any other
        // failure drops only where the existing safe-landing predicate holds at the CURRENT position: the trip's own
        // fresh (<=0.25 s) node safety (phase safe area + no admitted structure danger or hot stove) at the nearest
        // path node, and no admitted structure danger at the drop point itself. Otherwise ride on and re-test in 0.5 s.
        string? why=OrphanDropRefusal(a,pawn,s,z.OrphanReason);
        if(why!=null)
        {
            EvidenceJournalWorker.EnqueueDiagnostic("N5_OWN_ZIPLINE_ORPHAN_DISMOUNT",new{actor=a.Handle,life=a.Life,tick,failure=z.OrphanReason,attachState=state,presses=z.OrphanPresses,
                action="rode-on: "+why,position=new{pawn.Position.X,pawn.Position.Y,pawn.Position.Z},path=s.Route.Path,s.Route.Direction,
                scope="failed trip still attached; drop refused by the landing gate, re-tested every 0.5 s"});
            return true;
        }
        b.ButtonsPb.Buttonstate1=MantleBit;b.ButtonsPb.Buttonstate2=MantleBit;z.OrphanPresses++;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_OWN_ZIPLINE_ORPHAN_DISMOUNT",new{actor=a.Handle,life=a.Life,tick,failure=z.OrphanReason,attachState=state,presses=z.OrphanPresses,action="MantleDropPress",
            position=new{pawn.Position.X,pawn.Position.Y,pawn.Position.Z},path=s.Route.Path,s.Route.Direction,
            scope="our trip failed while still attached (e.g. WrongDirection, RideTimeout): fresh usercmd Mantle press every 0.5 s until attach 0; press is input, not detach"});
        return true;
    }
    private static string? OrphanDropRefusal(Actor a,CCitadelPlayerPawn pawn,ZiplineTravelHost s,string? failure)
    {
        if(failure?.StartsWith("LandingSafetyWithdrawn",StringComparison.Ordinal)==true)return "landing unsafe";
        if(s.Path is null||s.Safety.Count==0)return "landing safety unknown";
        double now=GlobalVars.CurTime;
        if(!(now>=s.SafetyAt&&now-s.SafetyAt<=.25))return "landing safety stale";
        var here=World(pawn.Position);int nearest=-1;float best=float.PositiveInfinity;
        for(int i=0;i<s.Path.Nodes.Count&&i<s.Safety.Count;i++){float d=Bot.Utility.ZiplineTravelPolicy.Distance(here,s.Path.Nodes[i].Position);if(d<best){best=d;nearest=i;}}
        if(nearest<0||s.Safety[nearest].Safe!=true)return "drop point unsafe (nearest node not safe)";
        // Run 124: Total>0 is ALWAYS true (the danger kernel never reaches 0), so every drop was refused. Under
        // N5_ZIPLINE_FRONT_SAFE use the radius test (inside an untanked Guardian range / Walker radius + margins).
        if(ZiplineFrontSafeEnabled?NodeInStructureDanger(a,pawn.Position):ScoreStructurePoint(a,pawn.Position,pawn.Position).Total>0)return "drop point inside admitted structure danger";
        return null;
    }
}