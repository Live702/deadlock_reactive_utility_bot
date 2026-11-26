using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision.Selection;
internal static partial class LeashingNativeController
{
    private static void FlushBearing(Actor a)
    {
        if(a.Bearings.Flush(a.Handle,a.Life,a.Team,a.Lane,GlobalVars.TickCount,GlobalVars.CurTime) is{} e&&
            !EvidenceJournalWorker.EnqueueDiagnostic("N5_ADMITTED_BEARING",e))a.Bearings.Rejected(e);
    }
    private static void CaptureBearing(Actor a,CCitadelPlayerPawn pawn,PolicyFrame frame)
    {
        // Capture already populated this exact-tick observer cache. No additional entity/trace query.
        var view=TeamKnowledge.CopyOwnView(pawn);var eye=view.Eye;var root=a.Scene.Self.Value;int tick=GlobalVars.TickCount;float now=GlobalVars.CurTime;
        if(!AimGeometry.Finite(eye)||!AimGeometry.Finite(view.Angles)||!a.Scene.Self.HasValue||!AimGeometry.Finite(root))
        {a.Bearings.Add(a.Life,new{observedTick=tick,observedTime=now,ownYaw=(float?)null,ready=false,setComplete=false,enemies=Array.Empty<object>()},0,0);return;}
        var entries=new List<object>(16);int omitted=0;
        const PolicyField required=PolicyField.Position|PolicyField.Team|PolicyField.Kind|PolicyField.Alive|PolicyField.SelfLineOfFire|PolicyField.VisibleResources;
        foreach(var e in frame.AdmittedEntities.OrderBy(e=>e.Handle))
        {
            if(!e.Fields.HasFlag(required)||e.Observer!=a.Handle||!e.SelfLineOfFire||e.Team!=(a.Team==2?3:2)||e.Alive!=true||e.Kind is not("EnemyHero" or "Trooper"))continue;
            if(entries.Count==16){omitted++;continue;}
            var delta=e.Position-eye;var rootDelta=e.Position-root;float distanceXY=new Vector2(rootDelta.X,rootDelta.Y).Length();
            if(!AimGeometry.Finite(delta)||!float.IsFinite(delta.Length())||!float.IsFinite(distanceXY)||distanceXY<=0){omitted++;continue;}
            entries.Add(new{handle=e.Handle,@class=e.Kind=="EnemyHero"?"Hero":"Trooper",team=e.Team,alive=true,fields=(int)e.Fields,selfLine=true,observer=e.Observer,admittedTick=tick,evidenceAt=e.EvidenceAt,bearing=MathF.Atan2(delta.Y,delta.X)*180/MathF.PI,distance3d=delta.Length(),distanceXY,elevation=MathF.Atan2(delta.Z,new Vector2(delta.X,delta.Y).Length())*180/MathF.PI,evidenceFov=e.VisionFov});
        }
        var selected=a.Activity==ActivityKind.FarmCamp?a.Scene.CampPoint:a.Activity==ActivityKind.PressureStructure?a.Scene.TowerPoint:a.Activity==ActivityKind.RetreatHeal?a.Scene.RetreatPoint:a.Scene.LanePoint;
        int known=3|(selected.HasChoice&&!selected.HoldOnly?4:0),active=(a.Activity==ActivityKind.RetreatHeal?1:0)|(a.HotView.Active?2:0);
        a.Bearings.Add(a.Life,new{observedTick=tick,observedTime=now,frameTick=tick,auditValid=frame.AuditId!=0,auditId=frame.AuditId,consumer="leash-plan",setComplete=omitted==0,
            ownAlive=a.Scene.Alive,ready=frame.Sensing==SensingStatus.Ready,observerAvailable=view.Alive,sensingStatus=frame.Sensing.ToString(),phase="gameframe-plan-after-selection",viewSource="own-native-eye-yaw",ownYaw=view.Angles.Y,ownPitch=view.Angles.X,
            persona=a.Profile.RootElement.GetProperty("name").GetString(),configuredFov=DeveloperPerception.FieldOfView,configuredFovSource="runtime producer configuration",weaponRange=a.Range,rangeValid=a.WeaponRangeVerified,rangeSource=a.WeaponRangeVerified?"verified-VData":"fallback",weaponProfile="Infernus-primary",
            reasonKnownBits=known,reasonActiveBits=active,reasonTick=tick,reasonEpoch=a.Port.Parameters.Epoch,epoch=a.Port.Parameters.Epoch,reasonSource="same-callback selected retreat/current own hot stove; unsupported hold and other native engagement UNKNOWN",holdOnly=selected.HoldOnly,
            enemies=entries.ToArray()},entries.Count,omitted);
    }
}
