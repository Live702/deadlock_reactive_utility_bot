using System.Numerics;
using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Decision;
// N5_CURSE_WAVE_EMERGENCY (USER 23:03-23:05; n1 23:04/23:07). Default OFF. A hard emergency, not a utility term:
// detection reads the enemy Patron's native aoe_wave cast state directly every tick (a telegraphed, visible windup;
// NOT gated on our own line of fire), and every owned bot within the exit radius of the wave centre (the Patron, until
// n8 says otherwise) is moved out NOW with a direct native MoveTo, preempting every ordinary objective. Only a stun
// exempts. After the wave the ordinary utility resumes. Shrines: pending n8 (no native shrine curse is read yet).
internal static partial class LeashingNativeController
{
    internal static readonly bool CurseWaveEmergencyEnabled=Environment.GetEnvironmentVariable("N5_CURSE_WAVE_EMERGENCY")=="1";
    private sealed class CurseWave{internal uint Source;internal int Team;internal string Kind="";internal WorldPoint[] Centres=[];internal bool Casting;internal double LastCasting=double.NaN;internal int Episode;internal int StartTick;internal bool Announced;}
    private sealed class CurseEscapeState{internal int Episode=-1;internal uint Source;internal Vector3 Exit;internal float NextOrder;internal float CommandAt;internal int HpAtCommand;internal bool OutcomeDone;internal bool Stunned;internal float DistanceAtCommand;internal WorldPoint[] Centres=[];}
    // Generic telegraphed curse sources (n1 23:12): any hostile AoE whose cast state is readable from game state. Today only
    // the Patron's aoe_wave (n8 23:10: shrines have NO AoE). Its true centre is not decoded and it is cast during the
    // Patron's shrine attack, so the candidate centres are the Patron AND its team's living shrines (conservative).
    private readonly record struct CurseSource(string Kind,int Category,Func<CBaseEntity,bool?> Casting,Func<CBaseEntity,WorldPoint[]> Centres);
    private static readonly CurseSource[] CurseSources=[new("patron",NativeCandidateInventory.Patron,NativeEndingObservation.PatronCurseWaveCasting,PatronCurseCentres)];
    // N5_CURSE_SHRINE_TARGET (n8 09:36): the wave's centre is likely the Patron's networked m_vShrineAttackTargetPos (radius
    // 79-472 u, height 400). When it reads finite and non-zero it is ADDED to the conservative Patron + living-shrine
    // candidates (n2 09:39: the union, never a replacement). The distance from it to the nearest shrine is logged.
    internal static readonly bool CurseShrineTargetEnabled=Environment.GetEnvironmentVariable("N5_CURSE_SHRINE_TARGET")=="1";
    private static readonly Dictionary<uint,(WorldPoint Target,float NearestShrine)> CurseShrineTargets=new();
    private static WorldPoint[] PatronCurseCentres(CBaseEntity patron)
    {
        CurseShrineTargets.Remove(patron.EntityHandle);
        if(CurseShrineTargetEnabled&&patron.Schema is Schema.CNPC_Boss_Tier3 boss)
        {
            var t=boss.m_vShrineAttackTargetPos;
            if(float.IsFinite(t.X)&&float.IsFinite(t.Y)&&float.IsFinite(t.Z)&&(t.X!=0||t.Y!=0||t.Z!=0))
            {
                float nearest=float.PositiveInfinity;var target=new System.Numerics.Vector3(t.X,t.Y,t.Z);
                foreach(var b in NativeCandidateInventory.For(NativeCandidateInventory.Building))
                    if(b is{IsValid:true}&&b.IsAlive&&b.TeamNum==patron.TeamNum&&b.Schema is Schema.CCitadel_Destroyable_Building)nearest=MathF.Min(nearest,System.Numerics.Vector3.Distance(b.Position,target));
                CurseShrineTargets[patron.EntityHandle]=(World(target),nearest);
            }
        }
        // n2 09:39: the UNION, never a replacement. The decoded target is ADDED to the conservative Patron + shrine centres.
        var centres=new List<WorldPoint>(4){World(patron.Position)};
        if(CurseShrineTargets.TryGetValue(patron.EntityHandle,out var decoded))centres.Add(decoded.Target);
        foreach(var b in NativeCandidateInventory.For(NativeCandidateInventory.Building))
            if(b is{IsValid:true}&&b.IsAlive&&b.TeamNum==patron.TeamNum&&b.Schema is Schema.CCitadel_Destroyable_Building shrine&&!shrine.m_bDestroyed)centres.Add(World(b.Position));
        return centres.ToArray();
    }
    private static readonly Dictionary<uint,CurseWave> CurseWaves=new();
    private static readonly Dictionary<uint,CurseEscapeState> CurseEscapes=new();
    private static int CurseWaveTick=-1,CurseEpisodes;
    private static void TickCurseWaves()
    {
        if(CurseWaveTick==GlobalVars.TickCount)return;CurseWaveTick=GlobalVars.TickCount;double now=GlobalVars.CurTime;
        foreach(var source in CurseSources)
        foreach(var e in NativeCandidateInventory.For(source.Category))
        {
            if(e is not{IsValid:true}||!e.IsAlive)continue;
            bool casting=source.Casting(e)==true;
            if(!CurseWaves.TryGetValue(e.EntityHandle,out var w))CurseWaves[e.EntityHandle]=w=new(){Source=e.EntityHandle};
            bool wasActive=CurseWaveEscape.Active(w.Casting,w.LastCasting,now);
            w.Team=e.TeamNum;w.Kind=source.Kind;if(casting||w.Centres.Length==0)w.Centres=source.Centres(e);w.Casting=casting;if(casting)w.LastCasting=now;
            if(casting&&!wasActive){w.Episode=++CurseEpisodes;w.StartTick=GlobalVars.TickCount;w.Announced=false;}
            if(casting&&!w.Announced)
            {
                w.Announced=true;int inside=0;
                foreach(var a in Actors.Values){var p=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle);if(p is{IsValid:true,IsAlive:true}&&p.TeamNum!=w.Team&&CurseWaveEscape.InsideAny(World(p.Position),w.Centres))inside++;}
                EvidenceJournalWorker.EnqueueDiagnostic("N5_CURSE_WAVE_DETECTED",new{episode=w.Episode,source=w.Source,kind=w.Kind,team=w.Team,tick=GlobalVars.TickCount,centres=w.Centres.Select(c=>new{c.X,c.Y,c.Z}).ToArray(),shrineAttackTarget=CurseShrineTargets.TryGetValue(w.Source,out var st)?new{st.Target.X,st.Target.Y,st.Target.Z,nearestShrine=st.NearestShrine}:null,
                    exitRadius=CurseWaveEscape.ExitRadius,ownedEnemiesInside=inside,scope="native aoe_wave m_bInCastDelay read directly (telegraphed windup); candidate centres = the Patron and its team's living shrines until n8 decodes the true centre"});
            }
        }
    }
    private static float Nearest(WorldPoint self,WorldPoint[] centres){float d=float.PositiveInfinity;foreach(var c in centres)d=MathF.Min(d,CurseWaveEscape.Horizontal(self,c));return d;}
    // Returns true when the emergency owns this bot's movement this tick.
    private static bool CurseWaveEmergency(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB cmd)
    {
        if(!CurseWaveEmergencyEnabled)return false;
        TickCurseWaves();double now=GlobalVars.CurTime;var self=World(pawn.Position);
        CurseEscapes.TryGetValue(a.Handle,out var s);
        if(s!=null&&!s.OutcomeDone&&now-s.CommandAt>=3.5)
        {
            s.OutcomeDone=true;int hp=(int)pawn.Health;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_CURSE_WAVE_OUTCOME",new{actor=a.Handle,life=a.Life,episode=s.Episode,source=s.Source,tick=GlobalVars.TickCount,secondsAfterCommand=now-s.CommandAt,
                distanceAtCommand=s.DistanceAtCommand,distanceNow=Nearest(self,s.Centres),outsideNow=!CurseWaveEscape.InsideAny(self,s.Centres),outsideRingNow=!CurseWaveEscape.InRingAny(self,s.Centres),stunnedAtCommand=s.Stunned,
                hpAtCommand=s.HpAtCommand,hpNow=hp,hpLost=Math.Max(0,s.HpAtCommand-hp),scope="position and own HP 3.5 s after the escape command; hpLost includes all damage sources; 'cursed' debuff receipt pending n8's modifier name"});
        }
        CurseWave? wave=null;
        foreach(var w in CurseWaves.Values)
            if(w.Team!=a.Team&&CurseWaveEscape.Active(w.Casting,w.LastCasting,now)&&CurseWaveEscape.InsideAny(self,w.Centres)){wave=w;break;}
        bool stunned=pawn.ModifierProp?.HasModifierState(EModifierState.Stunned)==true;
        var action=CurseWaveEscape.Decide(wave!=null,wave!=null,stunned);
        if(action==CurseWaveAction.None)
        {
            if(s!=null&&s.Episode>=0&&a.CurseEscapeOwned){a.CurseEscapeOwned=false;a.NativeOrder.Clear();a.NextPath=GlobalVars.CurTime;} // hand back to the ordinary path
            return false;
        }
        if(s==null||s.Episode!=wave!.Episode)
        {
            var exit=Vector(CurseWaveEscape.ExitPoint(self,wave!.Centres));
            var snapped=Nav.GetNearestPoint(exit,maxDistance:250,hull:0);
            if(snapped.HasValue&&PositionEstimate.Finite(snapped.Value)&&!CurseWaveEscape.InsideAny(World(snapped.Value),wave.Centres))exit=snapped.Value; // keep the raw point if the snap lands back inside
            CurseEscapes[a.Handle]=s=new(){Episode=wave.Episode,Source=wave.Source,Exit=exit,CommandAt=(float)now,HpAtCommand=(int)pawn.Health,Stunned=stunned,
                DistanceAtCommand=Nearest(self,wave.Centres),Centres=wave.Centres};
            EvidenceJournalWorker.EnqueueDiagnostic("N5_CURSE_WAVE_COMMAND",new{actor=a.Handle,life=a.Life,episode=wave.Episode,source=wave.Source,tick=GlobalVars.TickCount,ticksAfterDetection=GlobalVars.TickCount-wave.StartTick,
                action=action.ToString(),distance=s.DistanceAtCommand,exit=new{exit.X,exit.Y,exit.Z},snapped=snapped.HasValue,activity=a.Activity.ToString(),
                scope="hard emergency: direct native MoveTo out of the curse radius, preempting the utility; stunned = no move possible"});
        }
        if(action==CurseWaveAction.StunnedCannotMove)return false;
        a.CurseEscapeOwned=true;
        var brain=pawn.BotBrain;
        if(brain is{IsValid:true}&&!LeashAiGuard.Stopped)
        {
            if(GlobalVars.CurTime>=s.NextOrder){brain.MoveTo(s.Exit,run:true,tolerance:40);s.NextOrder=GlobalVars.CurTime+.25f;}
            if(!LeashAiGuard.NativeAim)brain.ApplyMovement(cmd,lookAt:s.Exit);
        }
        return true;
    }
}
