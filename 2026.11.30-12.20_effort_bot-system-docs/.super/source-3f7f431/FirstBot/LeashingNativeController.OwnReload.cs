using Bot.Utility;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
// Option B R1 (n1 04:16 ruling): with the AI OFF nobody presses Reload (the AI-off button path zeroes every button and
// adds only movement, Jump and Attack). N5_OWN_RELOAD, default OFF: our own Reload press from the primary weapon's
// own clip state (m_iClip, m_bInReload; clip size from its VData m_iClipSize). OFF leaves the buttons untouched.
internal static partial class LeashingNativeController
{
    internal static readonly bool OwnReloadEnabled=Environment.GetEnvironmentVariable("N5_OWN_RELOAD")=="1";
    private sealed class OwnReloadState{internal float LastFireWanted=float.NegativeInfinity,Next;internal int Presses,Empty,TopUp,InReload,Unknown,Firing,Samples;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,OwnReloadState> OwnReloadStates=new();

    // Returns the Reload bit to OR into this command (0 when OFF or not wanted); clears `fire` when it reloads.
    private static ulong OwnReload(Actor a,CCitadelPlayerPawn pawn,bool fireWanted,ref bool fire)
    {
        if(!OwnReloadEnabled)return 0;
        var s=OwnReloadStates.GetValue(a,_=>new());float now=GlobalVars.CurTime;
        if(fireWanted)s.LastFireWanted=now;
        int? clip=null,size=null;bool? inReload=null;
        try
        {
            if(pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary) is{IsValid:true} primary&&primary.Schema is Schema.CCitadel_Ability_PrimaryWeapon weapon)
            {
                clip=weapon.m_iClip;inReload=weapon.m_bInReload;
                if(weapon.VData is{} data)foreach(var pair in data.m_mapWeaponInfos)if(pair.Key=="primary"&&pair.Value.m_iClipSize>0)size=pair.Value.m_iClipSize;
            }
        }
        catch(Exception){clip=null;inReload=null;}
        var reason=OwnReloadPolicy.Decide(clip,size,inReload,fireWanted,now-s.LastFireWanted);
        s.Samples++;
        switch(reason){case OwnReloadPolicy.Reason.Empty:s.Empty++;break;case OwnReloadPolicy.Reason.TopUp:s.TopUp++;break;case OwnReloadPolicy.Reason.InReload:s.InReload++;break;case OwnReloadPolicy.Reason.Unknown:s.Unknown++;break;case OwnReloadPolicy.Reason.Firing:s.Firing++;break;}
        bool press=OwnReloadPolicy.Press(reason);
        if(press){s.Presses++;fire=false;}
        if(now>=s.Next||now<s.Next-2)
        {
            s.Next=now+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_OWN_RELOAD",new{actor=a.Handle,life=a.Life,team=a.Team,tick=GlobalVars.TickCount,clip,clipSize=size,inReload,
                samples=s.Samples,presses=s.Presses,empty=s.Empty,topUp=s.TopUp,inReloadTicks=s.InReload,unknown=s.Unknown,firing=s.Firing,
                scope="our Reload press on the AI-off button path: empty clip, or below half after 1.5 s without wanting to fire; press = command bit, not proof the reload ran"});
            s.Samples=s.Presses=s.Empty=s.TopUp=s.InReload=s.Unknown=s.Firing=0;
        }
        return press?(ulong)InputButton.Reload:0;
    }
}
