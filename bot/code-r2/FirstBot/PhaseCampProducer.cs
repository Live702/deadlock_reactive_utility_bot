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
        internal uint Life;internal float NextReceipt;
    }
    protected override void OnStartupServerCore()
    {
        Camps=[];if(!LeashingNativeController.RoamingOptionsEnabled)return;
        using var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.PhaseWeakCamps");if(input==null)return;
        using var doc=JsonDocument.Parse(input);
        Vector3 Read(string text)
        {
            var n=text.Trim('[',']',' ').Split(' ',StringSplitOptions.RemoveEmptyEntries);
            return new(float.Parse(n[0],System.Globalization.CultureInfo.InvariantCulture),float.Parse(n[1],System.Globalization.CultureInfo.InvariantCulture),float.Parse(n[2],System.Globalization.CultureInfo.InvariantCulture));
        }
        Camps=doc.RootElement.GetProperty("weakCamps").EnumerateArray().Select(c=>new Camp(c.GetProperty("camp").GetProperty("targetname").GetString()!,Read(c.GetProperty("camp").GetProperty("origin").GetString()!),
            c.GetProperty("authoredSpawnSlots").EnumerateArray().Select(s=>Read(s.GetProperty("origin").GetString()!)).ToArray(),
            c.GetProperty("authoredSpawnSlots").EnumerateArray().Select(s=>s.GetProperty("neutralsubclass").GetString()!).ToArray())).ToArray();
    }
    internal static void Observe(Memory m,uint life,PolicyFrame frame)
    {
        if(m.Life!=life){m.Members.Clear();m.Life=life;}
        foreach(var f in frame.AdmittedEntities)
        {
            const PolicyField required=PolicyField.Position|PolicyField.Kind|PolicyField.Alive|PolicyField.VisibleResources|PolicyField.AttackEligibility;
            if(f.Kind!="NeutralUnit"||!f.Fields.HasFlag(required)||f.EvidenceAt!=frame.Time||f.VisibleHealth is not{} hp)continue;
            var e=CBaseEntity.FromHandle(f.Handle);
            if(e is not{IsValid:true}||e.Schema is not Schema.CNPC_TrooperNeutral n||n.VData is not{} d||!d.m_bDamagedByBullets||d.m_bOnlyMelee)continue;
            string? subclass=e.SubclassVData?.Name;
            var spawn=n.m_vecSpawnOrigin;
            for(int c=0;c<Camps.Length;c++)for(int s=0;s<Camps[c].Slots.Length;s++)
            {
                if(subclass!=Camps[c].Subclasses[s]||Vector3.DistanceSquared(spawn,Camps[c].Slots[s])>64)continue;
                m.Members[(c,s)]=new(f.Handle,f.Position,Math.Max(0,hp),frame.Time,f.Alive==false||hp<=0);
            }
        }
    }
    internal static bool TryRoster(Memory m,int camp,float now,out Member[] members)
    {
        members=[];if(camp<0||camp>=Camps.Length)return false;
        var values=new List<Member>(3);
        for(int slot=0;slot<Camps[camp].Slots.Length;slot++)
        {
            if(!m.Members.TryGetValue((camp,slot),out var v)||now<v.At||now-v.At>1.52f)return false;
            values.Add(v);
        }
        if(values.Select(v=>v.Handle).Distinct().Count()!=values.Count)return false;
        members=values.ToArray();return true;
    }
}
