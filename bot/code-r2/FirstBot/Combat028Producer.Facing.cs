using DeadworksManaged.Api;
using MetaBot.Model;
using System.Numerics;
public sealed partial class Combat028Producer
{
    internal static void FacingObservation(CCitadelPlayerPawn pawn,PolicyFrame frame,float? range,string phase,int lane)
    {
        if(Path==null || !TrooperOnly)return;
        var eye=pawn.EyePosition;var angles=pawn.EyeAngles;int count=0,outside=0;
        if(range is{} r)foreach(var target in frame.AdmittedEntities)
        {
            if(target.Team==frame.Self.Team || target.Kind is not("Trooper" or "EnemyHero") || target.Alive!=true || target.Dormant==true ||
                Vector3.DistanceSquared(eye,target.Position)>r*r)continue;
            count++;var delta=target.Position-eye;float yaw=MathF.Atan2(delta.Y,delta.X)*180/MathF.PI;
            if(MathF.Abs(LaneFacingControl.Normalize(yaw-angles.Y))>60)outside++;
        }
        var packet=new Combat028Packet(Combat028PacketKind.Facing,++Sequence,GlobalVars.TickCount,"subject",Combat028Identity.FromPacked(pawn.EntityHandle),null,
            Source:phase,Amount:count,HealthBefore:outside,RawAttackerIndex:lane,Flag:range!=null,NativeRange:range??0,
            AimSample:new(eye,angles,frame.Self.Position,default,default));
        EnqueueStamped(Path,in packet);
    }
}
