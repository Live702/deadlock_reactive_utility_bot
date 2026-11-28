using System.Numerics;
using System.Reflection;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using Bot.Contracts;

// Four map-public weak rosters rechecked unchanged in n8's 6875 extraction.
// No global occupancy reads. Only visible, scoped health binds a roster member.
public sealed class PhaseCampProducer : N5PluginBase
{
    public override string Name=>"PhaseCampProducer";
    internal sealed record Camp(string Name,Vector3 Centre,Vector3[] Slots,string[] Subclasses);
    internal static Camp[] Camps=[];
    internal sealed record Member(uint Handle,Vector3 Position,float Hp,float At,bool Dead);
    internal sealed class Memory
    {
        internal readonly Dictionary<(int Camp,int Slot),Member> Members=new();
        internal uint Life;internal float NextReceipt;internal float LastTime=float.NegativeInfinity;
    }
    protected override void OnStartupServerCore()
    {
        Camps=[];if(!(LeashingNativeController.RoamingOptionsEnabled||LeashingNativeController.SideCampsEnabled))return;
        using var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.PhaseWeakCamps")??throw new InvalidDataException("Missing MetaBot.PhaseWeakCamps");
        Camps=Bot.Perception.WeakCampCatalogue.Load(input).Select(c=>new Camp(c.Name,new(c.Centre.X,c.Centre.Y,c.Centre.Z),
            c.Slots.AsSpan().ToArray().Select(p=>new Vector3(p.X,p.Y,p.Z)).ToArray(),c.Subclasses.AsSpan().ToArray())).ToArray();
        EvidenceJournalWorker.EnqueueDiagnostic("N5_PHASE_CAMP_CATALOGUE",new{camps=Camps.Length,slots=Camps.Sum(c=>c.Slots.Length),source="MetaBot.PhaseWeakCamps through production WeakCampCatalogue.Load; public static anchors, not live occupancy"});
    }
    internal static void Observe(Memory m,uint life,PolicyFrame frame)
    {
        if(m.Life!=life||frame.Time<m.LastTime){m.Members.Clear();m.Life=life;}m.LastTime=frame.Time;
        var observations=new List<(int Camp,int Slot,Member Value)>();
        foreach(var f in frame.AdmittedEntities)
        {
            const PolicyField required=PolicyField.Position|PolicyField.Kind|PolicyField.Alive|PolicyField.VisibleResources|PolicyField.AttackEligibility;
            if(f.Kind!="NeutralUnit"||!f.Fields.HasFlag(required)||f.Observer!=frame.Self.Handle||!f.SelfLineOfFire||f.EvidenceAt!=frame.Time||f.VisibleHealth is not{} hp)continue;
            var e=CBaseEntity.FromHandle(f.Handle);
            if(e is not{IsValid:true}||e.Schema is not Schema.CNPC_TrooperNeutral n||n.VData is not{} d||!d.m_bDamagedByBullets||d.m_bOnlyMelee)continue;
            string? subclass=e.SubclassVData?.Name;var matches=new List<(int Camp,int Slot)>();
            for(int c=0;c<Camps.Length;c++)for(int slot=0;slot<Camps[c].Slots.Length;slot++)
                if(subclass==Camps[c].Subclasses[slot]&&Vector3.DistanceSquared(n.m_vecSpawnOrigin,Camps[c].Slots[slot])<=64)matches.Add((c,slot));
            if(matches.Count!=1)continue;
            var match=matches[0];observations.Add((match.Camp,match.Slot,new(f.Handle,f.Position,Math.Max(0,hp),frame.Time,f.Alive==false||hp<=0)));
        }
        // New witnessed generation at an authored slot retires old death memory for THAT camp.
        var resets=observations.Where(x=>m.Members.TryGetValue((x.Camp,x.Slot),out var old)&&!x.Value.Dead&&(old.Dead||old.Handle!=x.Value.Handle)).Select(x=>x.Camp).ToHashSet();
        foreach(var key in m.Members.Keys.Where(k=>resets.Contains(k.Camp)).ToArray())m.Members.Remove(key);
        foreach(var x in observations)m.Members[(x.Camp,x.Slot)]=x.Value;
    }
    [GameEventHandler("entity_killed")]
    public HookResult CampKilled(GameEvent e)=>LeashingNativeController.CampPublicDeath(e);
    protected override void OnModifierEventCore(ModifierEvent e){LeashingNativeController.ObserveOwnDamage(e);LeashingNativeController.ObserveTowerDamageRange(e);LeashingNativeController.CampAppliedDamage(e);}
    [EntityOutputHook("info_neutral_trooper_camp","OnCampCleared",HookMode.Post)]
    public void CampCleared(EntityOutputEvent e)=>LeashingNativeController.CampNativeClear(e);
    internal static Member[] CurrentVisibleMembers(Memory m,int camp,PolicyFrame frame)
        =>m.Members.Where(p=>p.Key.Camp==camp&&p.Value.At==frame.Time&&!p.Value.Dead&&frame.AdmittedEntities.Any(e=>e.Handle==p.Value.Handle&&
            VisibleCampMemberFacts.Current(e,frame.Self.Handle,frame.Time))).Select(p=>p.Value).ToArray();
    internal static bool TryRoster(Memory m,int camp,float now,out Member[] members)
    {
        members=[];if(camp<0||camp>=Camps.Length)return false;
        var values=new List<Member>(3);
        for(int slot=0;slot<Camps[camp].Slots.Length;slot++)
        {
            if(!m.Members.TryGetValue((camp,slot),out var v)||now<v.At||!v.Dead&&now-v.At>1.52f)return false;
            values.Add(v);
        }
        if(values.Select(v=>v.Handle).Distinct().Count()!=values.Count)return false;
        members=values.ToArray();return true;
    }
}
