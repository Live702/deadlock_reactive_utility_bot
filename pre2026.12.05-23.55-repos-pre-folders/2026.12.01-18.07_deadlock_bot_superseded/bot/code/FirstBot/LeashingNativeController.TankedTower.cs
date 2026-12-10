using System.Numerics;
using MetaBot.Model;
// N5_TANKED_TOWER_NOT_DIVE (n2 22:13; n7 22:11). Default OFF. Perception side of the tanked-tower classification.
internal static partial class LeashingNativeController
{
    internal static readonly bool TankedTowerNotDiveEnabled=Environment.GetEnvironmentVariable("N5_TANKED_TOWER_NOT_DIVE")=="1";
    // A (n2 08:32): price the losing HP exchange at a tanked tower in the one unit instead of refusing it. Default OFF.
    internal static readonly bool TowerExchangePricedEnabled=Environment.GetEnvironmentVariable("N5_TOWER_EXCHANGE_PRICED")=="1";
    // Disclosed priors: tower DPS = the trade capture's existing StructureDps prior (116); lane trooper HP when not admitted.
    internal const float TankTowerDpsPrior=116,TankTrooperHealthPrior=450;
    // Expected tank time, or null when the classification does not apply: the tower's current target must be an admitted
    // friendly trooper (observed), it must not be targeting us, and the stand must be inside the native damage limits.
    private static float? TankWindowSeconds(Actor a,PolicyFrame frame,ObservedEntity tower,Vector3 stand)
    {
        if(!tower.Fields.HasFlag(PolicyField.VisibleStructureTarget)||tower.StructureTankedByFriendly!=true||tower.StructureTargetsSelf==true)return null;
        string? role=tower.Fields.HasFlag(PolicyField.StructureIdentity)?tower.StructureRole:null;
        if(!Bot.Perception.SustainedFireGeometry.FireAdmitted(TowerLimitFor(tower.Handle,role),World(stand),World(tower.Position)))return null;
        float range=tower.StructureRange??1300;float hp=0;int n=0;
        foreach(var e in frame.AdmittedEntities)
            if(e.Team==a.Team&&e.Kind=="Trooper"&&e.Alive==true&&Vector3.Distance(e.Position,tower.Position)<=range)
            {n++;hp+=e.Fields.HasFlag(PolicyField.VisibleResources)&&e.VisibleHealth is int h&&h>0?h:TankTrooperHealthPrior;}
        return n==0?null:hp/TankTowerDpsPrior;
    }
}
