// Generated exact production helper bodies; do not edit.
#nullable enable
using MetaBot.Model;
using System.Diagnostics.CodeAnalysis;
internal static class ReadSubject
{
    private static bool CaptureInvalidTarget(string name,uint requestedHandle,CBaseEntity? value,[NotNullWhen(false)]out CBaseEntity? target)
    {
        target=UtilityBoundaryCapture.TapResolved(name,requestedHandle,value);
        return target==null||!UtilityBoundaryCapture.TapEntity("target.IsValid",target,target.IsValid);
    }
    private static bool CapturePawnRunning(CCitadelPlayerPawn? pawn)
    {
        if(pawn==null)return false;
        if(!UtilityBoundaryCapture.TapEntity("command-pawn.IsValid",pawn,pawn.IsValid))return false;
        return UtilityBoundaryCapture.TapEntity("command-pawn.IsAlive",pawn,pawn.IsAlive);
    }
    internal static bool Invalid(string name,uint handle,CBaseEntity? entity,out CBaseEntity? target)=>CaptureInvalidTarget(name,handle,entity,out target);
    internal static bool Running(CCitadelPlayerPawn? pawn)=>CapturePawnRunning(pawn);
}
