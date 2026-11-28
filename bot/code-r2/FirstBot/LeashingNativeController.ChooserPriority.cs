using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
using System.Numerics;
// Option B chooser (USER 03:55; n1 04:07 to n4). N5_CHOOSER_PRIORITY, default OFF, needs N5_TARGET_CHOICE and
// N5_TARGET_KILL_VALUE. The chooser runs in EVERY activity (not only LanePresence). Candidates: heroes, troopers,
// camp neutrals, enemy structures that the existing gates admit, and shootable soul orbs. USER's priority order
// is the band of ChooserPriority; V inside a band is the one value unit. Plain values only, read inside the call.
internal static partial class LeashingNativeController
{
    internal static readonly bool ChooserPriorityEnabled=Environment.GetEnvironmentVariable("N5_CHOOSER_PRIORITY")=="1";
    private static bool ChooserPriorityActive=>ChooserPriorityEnabled&&TargetKillValueEnabled;

    // Combat is open in every activity under the flag; retreat and Buy shoot only what is hurting us (survive filter).
    private static bool ChooserCombatAllowed(Actor a)=>ChooserPriorityActive?a.Activity!=ActivityKind.Buy:a.Activity==ActivityKind.LanePresence;
    private static float ChooserOwnHealth(Actor a)
        =>a.Activity==ActivityKind.RetreatHeal?0:OwnHealthFraction(a)??1;

    // The tiers our own structures say an enemy at `at` threatens (own-team structures: always known to the team).
    private static OwnStructureTier ThreatensOwn(Actor a,PolicyFrame frame,Vector3 at)
    {
        var tier=OwnStructureTier.None;
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Team!=a.Team||e.Kind is not("Structure" or "NeutralUnit")||e.Alive==false||!e.Fields.HasFlag(PolicyField.StructureIdentity)||!e.Fields.HasFlag(PolicyField.Position))continue;
            tier=ChooserPriority.Max(tier,ChooserPriority.Threatens(e.StructureRole,Vector3.Distance(e.Position,at),e.Fields.HasFlag(PolicyField.StructureRange)?e.StructureRange:null));
        }
        return tier;
    }

    // A structure is a candidate only when an existing gate admits it: it is the activity's own gated focus (tower
    // plan, ENDING, shrine 430 u cap), or a lane tower our wave is tanking, that is not targeting us, that we can
    // hit, and that the ENDING focus rule allows. Shrines and the Patron only through the activity's own focus.
    private static bool ChooserStructureAdmitted(Actor a,LeashTarget t,ObservedEntity e,uint activityFocus)
    {
        if(t.Handle==activityFocus)return true;
        if(e.StructureRole is "shrine" or "patron" or "mid-boss")return false;
        if(EndingContentEnabled&&!EndingAttackAdmission.AllowsFocus(e))return false;
        return t.InPrimaryRange&&e.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&e.StructureTankedByFriendly==true&&e.StructureTargetsSelf!=true;
    }
    private static float ChooserStructureValue(Actor a,ObservedEntity e)
    {
        float? hp=e.Fields.HasFlag(PolicyField.VisibleResources)&&e.VisibleHealth is int h&&h>0?h:null;
        float share=Math.Clamp(a.Dps*OneValueUnitPolicy.Priors.ClearSeconds/(hp??OneValueUnitPolicy.Priors.StructureHealth),0,1);
        return OneValueUnitPolicy.Value(OneValueUnitPolicy.Priors.StructureSoulsFor(e.StructureRole)*share,0,OneValueUnitPolicy.Priors.ClearSeconds);
    }

    private static (int Band,float? Value) ChooserBand(Actor a,PolicyFrame frame,LeashTarget t,ObservedEntity e,float? incoming,uint activityFocus,List<object>? receipt)
    {
        bool damagingUs=incoming is{} d&&float.IsFinite(d)&&d>0;
        ChooserFacts f;float? value=null;
        switch(t.Class)
        {
            case LeashTargetClass.Hero:
                float? seen=e.Fields.HasFlag(PolicyField.VisibleResources)&&e.VisibleHealthFraction is float fr&&float.IsFinite(fr)?fr:null;
                f=new(ChooserClass.Hero,seen,ThreatensOwn(a,frame,e.Position),damagingUs,false);break;
            case LeashTargetClass.Minion:f=new(ChooserClass.Trooper,null,OwnStructureTier.None,damagingUs,false);break;
            case LeashTargetClass.Objective:f=new(ChooserClass.Neutral,null,OwnStructureTier.None,damagingUs,false);break;
            default:
                bool admitted=ChooserStructureAdmitted(a,t,e,activityFocus);
                f=new(ChooserClass.Structure,null,OwnStructureTier.None,damagingUs,admitted);
                if(admitted)value=ChooserStructureValue(a,e);break;
        }
        var band=ChooserPriority.Band(f,ChooserOwnHealth(a));
        if(receipt is{Count:<10})receipt.Add(new{target=t.Handle,cls=f.Class.ToString(),band=band.ToString(),f.SeenHealthFraction,threatens=f.ThreatensOwn.ToString(),f.DamagingUs,f.StructureAdmitted,value});
        return ((int)band,value);
    }

    // Shootable soul orbs from the step-1 observe stage (last scan, at most 0.1 s old). Secure ours; deny theirs only
    // above the deny health floor. Same eligibility as SoulHintPolicy.
    private static List<(uint,EntityKind,float,int,float)>? ChooserExtras(Actor a,List<object>? receipt)
    {
        if(!SoulOrbsEnabled||!SoulObserves.TryGetValue(a,out var s)||s.LastOrbs is not{Length:>0} orbs||GlobalVars.CurTime-s.LastOrbsAt>.15f)return null;
        float now=GlobalVars.CurTime,own=ChooserOwnHealth(a);var list=new List<(uint,EntityKind,float,int,float)>();
        foreach(var o in orbs)
        {
            if(!SoulHintPolicy.Shootable(o,now))continue;
            var action=SoulHintPolicy.ActionFor(a.Team,o.OriginTeam);
            if(action==SoulHintAction.None||action==SoulHintAction.Deny&&own<=SoulHintPolicy.DenyHealthFloor)continue;
            var band=ChooserPriority.Band(new(ChooserClass.SoulOrb,null,OwnStructureTier.None,false,false),own);
            if(band==PriorityBand.None)continue;
            float window=o.AttackableUntil is{} end?end-now:.7f;
            list.Add((o.Handle,EntityKind.SoulOrb,o.Distance,(int)band,ChooserPriority.OrbValue(window)));
            if(receipt is{Count:<10})receipt.Add(new{target=o.Handle,cls="SoulOrb",band=band.ToString(),action=action.ToString(),window});
        }
        return list;
    }
}
