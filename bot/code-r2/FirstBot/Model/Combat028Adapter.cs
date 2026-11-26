using System.Text.Json;
using System.Text.Json.Nodes;
namespace MetaBot.Model;

public readonly record struct Combat028Identity(int index,int generation)
{
    // Pinned CBaseEntity.EntityIndex uses mask0x3fff; packed handle retains serial.
    public static Combat028Identity FromPacked(uint handle)=>handle==uint.MaxValue?throw new ArgumentException("invalid handle"):new((int)(handle&0x3fff),(int)(handle>>14));
    public bool Valid=>index>=0 && index<16384 && generation>=0;
}
// Lifecycle archive is run-local and bounded. Index-only native terminal events
// cannot disambiguate reuse: keep the tombstone and return unknown, never guess.
public sealed class Combat028IdentityArchive
{
    private readonly Combat028Identity?[] _known=new Combat028Identity?[16384];
    private readonly bool[] _ambiguous=new bool[16384];
    public void Observe(Combat028Identity id)
    {
        if(!id.Valid)throw new ArgumentException("invalid identity");
        if(_known[id.index] is {} previous && previous!=id)_ambiguous[id.index]=true;
        _known[id.index]=id;
    }
    public Combat028Identity? Resolve(int index)=>index is >=0 and <16384 && !_ambiguous[index]?_known[index]:null;
    public void Deleted(Combat028Identity id){Observe(id);} // preserve saved pair
}
public readonly record struct Combat028RewardProof(Combat028Identity SourceEntity,Combat028Identity Recipient,Combat028Identity Breaker,
    bool HeavyMelee,bool PostOriginal,string CurrencySource,int Requested,int BalanceBefore,int BalanceAfter,string BreakEvent);
public static class Combat028Adapter
{
    public static readonly string[] Branches=["028-opponent-visible-hidden-nearest-strafe-hold-yield","028-damage-positive-pre-only-unknown-source",
        "028-kill-saved-deleted-reused-unknown","028-camp-sourced-complete-partial-unknown","028-box-heavy-break-reward-unknown","028-fixed-packet-worker-format-and-scalar-input"];
    private static JsonNode? Node<T>(T value)=>JsonSerializer.SerializeToNode(value);
    public static JsonObject Identity(Combat028Identity? id)=>id is {} value && value.Valid?new(){["index"]=value.index,["generation"]=value.generation}:new();
    public static JsonObject Record(string id,int tick,string kind,string channel,string role,Combat028Identity? actor,Combat028Identity? target,string? episode,string source)
    {
        if(string.IsNullOrWhiteSpace(id) || tick<0 || role is not("subject" or "opponent" or "unknown"))throw new ArgumentException("invalid record metadata");
        return new(){["id"]=id,["tick"]=tick,["kind"]=kind,["channel"]=channel,["role"]=role,
            ["actor"]=actor is {} a && a.Valid?Identity(a):null,["target"]=target is {} t && t.Valid?Identity(t):null,
            ["episode"]=episode,["native"]=true,["nativeSource"]=source,["attribution"]=actor==null||target==null?"unknown":"explicit-saved-identities"};
    }
    public static JsonObject Damage(string id,int tick,string role,Combat028Identity? actor,Combat028Identity? target,string? episode,
        int healthLost,string damageSource,string? execution,bool applied=true,int? healthBefore=null)
    {
        var row=Record(id,tick,applied?"applied-damage":"pre-damage","native-damage",role,actor,target,episode,"DamageTaken/CTakeDamageResult.HealthLost");
        row["healthLost"]=healthLost;row["healthBefore"]=healthBefore;row["damageSource"]=damageSource;row["execution"]=execution;
        if(actor==null || target==null) {row["native"]=false;row["attribution"]="unknown";}
        return row;
    }
    public static JsonObject KillRecord(string id,int tick,string role,Combat028Identity? actor,Combat028Identity? target,string? episode,string cause="combat")
    {var row=Record(id,tick,"index-kill","native-index-corroboration",role,actor,target,episode,"entity_killed index-only corroboration; never terminal proof");row["cause"]=cause;row["native"]=false;row["attribution"]="diagnostic-only; indices lack generation";return row;}
    public static JsonObject DeathWitness(string id,int tick,Combat028Identity? target,string witness,long callbackSequence,bool serialChecked,bool notAliveOrInvalid,bool diagnosticOnly=false)
    {
        var row=Record(id,tick,"death-witness",diagnosticOnly?"N5_028_DIAGNOSTIC":"native-death","unknown",null,target,null,
            witness=="developer-liveness"?"later callback serial-checked FromHandle; weaker developer liveness witness":"PRE OnKilled/OnDeath actual native Caller; returns Continue");
        row["witness"]=witness;row["callbackSequence"]=callbackSequence;row["serialChecked"]=serialChecked;row["notAliveOrInvalid"]=notAliveOrInvalid;
        row["weaker"]=witness=="developer-liveness";row["attribution"]=target==null?"unknown-victim":"full-generation victim witness; killer comes from unique lethal applied damage";return row;
    }
    public static JsonObject CampClear(string id,int tick,string role,Combat028Identity? actor,string? camp,Combat028Identity? controller=null,int? epoch=null)
    {
        var row=Record(id,tick,"camp-cleared","native-camp",role,actor,null,null,"OnCampCleared; archived native Caller, observed Activator");
        row["camp"]=camp;row["controller"]=controller==null?null:Identity(controller);row["campEpoch"]=epoch==null?null:"developer-epoch-"+epoch;
        row["activatorAttribution"]=actor==null?"unknown":"observed-native-activator; not sole-clearer proof";
        row["attribution"]=controller==null || epoch==null?"unknown-controller-epoch":"archived-controller-immutable-developer-epoch";return row;
    }
    public static JsonObject CampMembership(string camp,IReadOnlyList<Combat028Identity> members,string nativeSource,Combat028Identity? controller=null,int? epoch=null,string? nativeName=null,string? targetName=null,string? resolution=null,IReadOnlyList<int>? memberLives=null)
    {
        if(string.IsNullOrWhiteSpace(camp)||string.IsNullOrWhiteSpace(nativeSource)||members.Count==0||members.Any(m=>!m.Valid)||members.Distinct().Count()!=members.Count)
            throw new ArgumentException("sourced nonempty unique camp membership required");
        return new(){["id"]=camp,["members"]=new JsonArray(members.Select(m=>(JsonNode)Identity(m)).ToArray()),["membershipSource"]=nativeSource,
            ["controller"]=controller==null?null:Identity(controller),["campEpoch"]=epoch==null?null:"developer-epoch-"+epoch,["epochSource"]="developer-generated; immutable roster, not native counter",
            ["rawNativeName"]=nativeName,["rawTargetName"]=targetName,["resolution"]=resolution,
            ["memberLives"]=new JsonArray(members.Select((member,index)=>(JsonNode)new JsonObject{["identity"]=Identity(member),["lifeEpoch"]=memberLives==null?0:memberLives[index]}).ToArray())};
    }
    public static JsonObject Break(string id,int tick,string role,Combat028Identity? actor,Combat028Identity? target,string? episode,bool heavyOnly,string? execution)
    {var row=Record(id,tick,"break","native-break",role,actor,target,episode,"OnBreak; native breaker and heavy-only VData");row["heavyOnly"]=heavyOnly;row["execution"]=execution;return row;}
    public static JsonObject Reward(string id,int tick,string role,Combat028Identity? actor,Combat028Identity? box,string? episode,string? breakEvent,int? amount,string? source,Combat028RewardProof? proof=null)
    {
        var row=Record(id,tick,"reward","native-reward",role,actor,box,episode,source??"unknown-native-reward-source");row["breakEvent"]=breakEvent;row["amount"]=amount;
        bool proved=proof is {} p && actor is {} a && box is {} b && p.SourceEntity==b && p.Recipient==a && p.Breaker==a &&
            p.HeavyMelee && p.PostOriginal && p.CurrencySource=="EBreakablePickup" && p.Requested>0 && p.BalanceBefore>=0 && p.BalanceAfter>=0 &&
            (long)p.BalanceAfter-p.BalanceBefore==p.Requested && amount==p.Requested && p.BreakEvent==breakEvent && !string.IsNullOrWhiteSpace(source) && !string.IsNullOrWhiteSpace(breakEvent);
        row["creditProof"]=proof==null?null:JsonSerializer.SerializeToNode(proof);
        if(!proved) {row["native"]=false;row["attribution"]="unknown";}
        return row;
    }
    // Synthetic harness dispatches the SAME terminal adapter methods. Nonterminal
    // inputs are passed through verbatim, never upgraded to native proof.
    public static JsonObject AdaptSynthetic(JsonObject raw)
    {
        string Text(string key)=>raw[key]?.GetValue<string>()??"";
        Combat028Identity? Id(string key)=>raw[key] is JsonObject node && node["index"] is {} index && node["generation"] is {} gen?new(index.GetValue<int>(),gen.GetValue<int>()):null;
        Combat028RewardProof? proof=null;
        if(raw["creditProof"] is JsonObject credit)
        {
            Combat028Identity Required(string key)=>new(credit[key]!["index"]!.GetValue<int>(),credit[key]!["generation"]!.GetValue<int>());
            proof=new(Required("sourceEntity"),Required("recipient"),Required("breaker"),credit["heavyMelee"]!.GetValue<bool>(),credit["postOriginal"]!.GetValue<bool>(),
                credit["currencySource"]!.GetValue<string>(),credit["requested"]!.GetValue<int>(),credit["balanceBefore"]!.GetValue<int>(),credit["balanceAfter"]!.GetValue<int>(),credit["breakEvent"]!.GetValue<string>());
        }
        JsonObject output=Text("kind") switch {
            "applied-damage" or "pre-damage"=>Damage(Text("id"),raw["tick"]!.GetValue<int>(),Text("role"),Id("actor"),Id("target"),Text("episode"),raw["healthLost"]?.GetValue<int>()??0,Text("damageSource"),raw["execution"]?.GetValue<string>(),Text("kind")=="applied-damage",raw["healthBefore"]?.GetValue<int>()),
            "kill"=>KillRecord(Text("id"),raw["tick"]!.GetValue<int>(),Text("role"),Id("actor"),Id("target"),Text("episode"),Text("cause")),
            "camp-cleared"=>CampClear(Text("id"),raw["tick"]!.GetValue<int>(),Text("role"),Id("actor"),Text("camp"),Id("controller"),raw["developerEpochNumber"]?.GetValue<int>()),
            "break"=>Break(Text("id"),raw["tick"]!.GetValue<int>(),Text("role"),Id("actor"),Id("target"),Text("episode"),raw["heavyOnly"]?.GetValue<bool>()==true,raw["execution"]?.GetValue<string>()),
            "reward"=>Reward(Text("id"),raw["tick"]!.GetValue<int>(),Text("role"),Id("actor"),Id("target"),Text("episode"),raw["breakEvent"]?.GetValue<string>(),raw["amount"]?.GetValue<int>(),raw["nativeSource"]?.GetValue<string>(),proof),
            _=>(JsonObject)raw.DeepClone()};
        // Never erase an explicit negative epoch or damaged native receipt.
        foreach(var field in new[]{"scripted","native","channel","nativeSource","executed","callbackSequence","lifeEpoch","actorCategory"})
            if(raw.ContainsKey(field) && (field!="native" || raw[field]?.GetValue<bool>()==false))output[field]=raw[field]?.DeepClone();
        return output;
    }
}
