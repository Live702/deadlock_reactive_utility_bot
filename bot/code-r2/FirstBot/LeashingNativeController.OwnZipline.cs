using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using System.Numerics;
// Option B R4 (n1 04:16; PHASE_ZIPLINE=0 in B until this lands): our own zipline trip with the AI OFF.
// N5_OWN_ZIPLINE=1 (with N5_PHASE_ZIPLINE=1): the existing trip policy (ZiplineTravelPolicy: safe faster route, board and
// exit ground points, 5 s boarding confirm, ride progress, Mantle dismount) runs on the AI-off path. Boarding is no
// longer a native schedule: we stand at the board point facing along the ride and press Zipline at pre-AbilityThink
// (the same e.Force route the dismount Mantle uses), one pulse every 0.25 s, at most 12, only while not attached.
// While the trip owns locomotion our command carries no move axes and no Attack, and looks along the ride.
internal static partial class LeashingNativeController
{
    internal static readonly bool OwnZiplineEnabled=Environment.GetEnvironmentVariable("N5_OWN_ZIPLINE")=="1"&&ZiplineTravelEnabled;
    internal const int OwnBoardPulseTicks=16,OwnBoardMaximumPulses=12;

    private static void OwnZiplineCommand(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB cmd)
    {
        var b=cmd.Base!;b.Forwardmove=0;b.Leftmove=0;b.ButtonsPb!.Buttonstate1=0;b.ButtonsPb.Buttonstate2=0;b.ButtonsPb.Buttonstate3=0;
        if(a.NativeOrder.Active){CancelNativeOrder(a,pawn);a.NativeOrder.Clear();}
        if(!ZiplineTrips.TryGetValue(a,out var s))return;
        // Look along the ride: from us toward the exit ground point (level), so the attach and the ride face the trip.
        var d=s.Exit-pawn.Position;d.Z=0;
        if(d.LengthSquared()>1&&b.Viewangles is{} v){v.Y=MathF.Atan2(d.Y,d.X)*180/MathF.PI;v.X=0;}
    }

    // Pre-AbilityThink: during the Boarding stage of our own trip, press Zipline (pulsed) until attached.
    private static bool OwnZiplineBoardPress(AbilityAttemptEvent e,Actor a,CCitadelPlayerPawn pawn,ZiplineTravelHost s,int tick)
    {
        if(!OwnZiplineEnabled||!s.Trip.Active||s.Trip.Stage!=Bot.Contracts.ZiplineTravelStage.Boarding||!s.BoardRequested)return false;
        if(pawn.ModifierProp?.HasModifierState(EModifierState.UsingZipline)==true)return false;
        if(s.OwnBoardPulses>=OwnBoardMaximumPulses||tick<s.OwnBoardNextTick)return true;
        s.OwnBoardPulses++;s.OwnBoardNextTick=tick+OwnBoardPulseTicks;e.Force(InputButton.Zipline);
        var zip=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.Ability_ZipLine)?.Schema as Schema.CCitadel_Ability_ZipLine;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_OWN_ZIPLINE_BOARD",new{actor=a.Handle,life=a.Life,tick,pulse=s.OwnBoardPulses,maximum=OwnBoardMaximumPulses,
            attachState=zip is null?(int?)null:(int)zip.m_eAttachState,distanceToBoard=Vector3.Distance(pawn.Position,s.Board),path=s.Route.Path,s.Route.Direction,
            scope="our Zipline press at pre-AbilityThink during our own boarding (no native schedule); press is input, not attachment; the trip confirms attach state 2/3 within 5 s or fails"});
        return true;
    }
}
