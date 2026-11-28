using System.Numerics;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Scheduling;
// Option B (USER 03:55): N5_B_AIM=1 with the Valve brain OFF (N5_LEASH_NATIVE_AIM unset). Our view, fire and reload on the
// usercmd PB route; see ValveAimMotor for the model and its sources. Default OFF; nothing changes without the flag.
internal static partial class LeashingNativeController
{
    internal static readonly bool BAimEnabled=Environment.GetEnvironmentVariable("N5_B_AIM")=="1";
    static float EnvFloat(string name,float fallback)=>float.TryParse(Environment.GetEnvironmentVariable(name),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var v)?v:fallback;
    // Head chance and shot error are unauthored Valve difficulty values (n8: "UNKNOWN"); overridable without a rebuild.
    internal static readonly ValveAimProfile BAimProfile=new(ShotErrorDegrees:EnvFloat("N5_B_AIM_ERROR_DEG",3),HeadChance:EnvFloat("N5_B_AIM_HEAD",0));
    // n2 04:24: ONE reload owner. With n7's N5_OWN_RELOAD=1 its OwnReloadPolicy presses Reload and this path only reports.
    internal static readonly bool BAimReloadOwned=Environment.GetEnvironmentVariable("N5_OWN_RELOAD")!="1";
    private static ulong BAimReload(Actor a,CCitadelPlayerPawn pawn,bool fire,FireDenial denial,in ValveAimOutput aim)
    {
        float now=GlobalVars.CurTime;if(fire)a.BLastShot=now;
        var weapon=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary)?.Schema as Schema.CCitadel_Ability_PrimaryWeapon;
        string? why=null;
        if(BAimReloadOwned&&weapon!=null&&!fire&&!LeashAiGuard.Stopped)
        {
            if(a.BCapacity<=0||now>=a.BNextReceipt)
            {
                var sizes=weapon.VData?.m_mapWeaponInfos.Select(p=>p.Value.m_iClipSize).Where(n=>n>0).Distinct().ToArray();
                a.BCapacity=sizes is{Length:1}?sizes[0]:Math.Max(a.BCapacity,weapon.m_iClip); // ambiguous VData: the largest clip seen
            }
            float distance=a.BOrigin is{} o&&a.BOriginFocus==a.Focus?Vector3.Distance(pawn.Position,o):float.PositiveInfinity;
            why=ValveAimMotor.Reload(new(weapon.m_iClip,a.BCapacity,weapon.m_bInReload,a.Focus!=0,distance,now-a.BSeenAt,now-a.BLastShot),BAimProfile);
        }
        if(now>=a.BNextReceipt||why!=a.BReload&&why!=null)
        {
            a.BNextReceipt=now+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_B_AIM",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,focus=a.Focus,hero=a.BHero,phase=aim.Phase,
                errorDeg=aim.ErrorDegrees,head=aim.Head,ready=aim.ReactionReady,aligned=aim.AimAligned,fire,denial=denial.ToString(),reload=why,
                reloadOwner=BAimReloadOwned?"b-aim":"own-reload",clip=weapon?.m_iClip,capacity=a.BCapacity,reloading=weapon?.m_bInReload,
                evidence="requested input and observed native view; not hit proof"});
        }
        a.BReload=why;
        return why!=null?(ulong)InputButton.Reload:0;
    }
    // Per-tick target layer (Valve's enemy-choice dirty gate, n8 a.1): the planner re-ranks every 0.2 s; between plans a
    // focus that died, became invalid, or has not been seen for the 0.5 s LOS grace marks this actor dirty once, so the
    // next scheduler slot (one actor per tick) re-runs the choice (ChooseUtilityTarget / N5_TARGET_KILL_VALUE) at once.
    private static void BAimRerankGate(Actor a)
    {
        if(a.Focus==0||a.BDirtyFocus==a.Focus)return;
        float now=GlobalVars.CurTime,lastSeen=MathF.Max(a.BOriginFocus==a.Focus?a.BSeenAt:-1000,a.TargetAt);
        bool gone=CBaseEntity.FromHandle(a.Focus) is not{IsValid:true} e||e.Health<=0;
        if(!gone&&now-lastSeen<=.5f)return;
        a.BDirtyFocus=a.Focus;Scheduler.MarkDirty(a.Handle,DirtyReason.TargetChanged,GlobalVars.TickCount);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_B_RERANK",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,focus=a.Focus,
            reason=gone?"FocusGone":"UnseenPastGrace",sinceSeen=now-lastSeen});
    }
}
