using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Model;
using System.Numerics;
// A4a: tower re-entry gate wiring. Under N5_ANTI_OSCILLATION=1 AND N5_TOWER_REENTRY=1 (real flag, default OFF).
internal static partial class LeashingNativeController
{
    private sealed class ReentryState {internal readonly StructureReentryGate Gate=new();internal uint Life;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,ReentryState> ReentryStates=new();
    private static StructureReentryGate? ReentryGate(Actor a)
    {
        if(!AntiOscillationEnabled||!TowerReentryEnabled)return null;
        var s=ReentryStates.GetValue(a,_=>new());if(s.Life!=a.Life){s.Life=a.Life;s.Gate.Clear();}
        return s.Gate;
    }
    private static void OpenReentryGate(Actor a,CBaseEntity attacker)
    {
        var gate=ReentryGate(a);if(gate is null)return;
        // Damage-event context, OUTSIDE the plan lease: no perception entity is read here (native runtime range only).
        float range=StructureSafetyObserver.RuntimeGuardianRange() is>0 and var native?native:1300;
        var p=attacker.Position;gate.Hit(attacker.EntityHandle,p.X,p.Y,MathF.Max(1300,range),GlobalVars.CurTime);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_TOWER_REENTRY_GATE",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,structure=attacker.EntityHandle,state="open",range=MathF.Max(1300,range)+StructureReentryGate.RangeMargin,
            scope="stands inside this structure's range carry untanked danger until >=3 grounded friendly troopers tank it for >=2 s"});
    }
    // Inside the plan lease: update every open gate from the current grounded friendly troopers.
    private static void ObserveReentryGates(Actor a,IReadOnlyList<TrooperObservation> grounded)
    {
        var gate=ReentryGate(a);if(gate is null||gate.Count==0)return;
        foreach(var (structure,x,y,range) in gate.Active.ToArray())
        {
            int tanking=grounded.Count(t=>t.Team==a.Team&&t.Alive&&!t.Dormant&&Vector2.Distance(new(t.Position.X,t.Position.Y),new(x,y))<=range);
            bool alive=!(a.Admitted.TryGetValue(structure,out var seen)&&seen.Alive==false);
            if(gate.Observe(structure,tanking,alive,GlobalVars.CurTime))
                EvidenceJournalWorker.EnqueueDiagnostic("N5_TOWER_REENTRY_GATE",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,structure,state="cleared",tanking,alive});
        }
    }
    private static float ReentryCost(Actor a,Vector3 point)=>ReentryGate(a) is{} gate?gate.CostAt(point.X,point.Y):0;
}
