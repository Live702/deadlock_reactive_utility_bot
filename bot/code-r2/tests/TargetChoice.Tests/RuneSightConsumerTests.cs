using System.Text.RegularExpressions;
using System.Numerics;
using Bot.Contracts;
using Bot.Utility;
using MetaBot.Model;
using Xunit;
public class RuneSightConsumerTests
{
    static SharedTraceBudget Budget(){var b=new SharedTraceBudget();b.BeginTick(1,Enumerable.Range(1,12).Select(i=>(uint)i));return b;}
    [Fact]public void UncachedRuneRefreshGetsExistingShareOnlyInFixedModeAndCanStartQualifiedHeavy()
    {
        var old=Budget();var current=Budget();string legacy=RuneSightConsumer.For(false),name=RuneSightConsumer.For(true);
        Assert.False(old.TryCached(1,legacy,1,7,1,out _));Assert.False(old.Spend(1,legacy,1));Assert.Equal(0,old.GlobalUsed);
        Assert.False(current.TryCached(1,name,1,7,1,out _));SharedTraceBudget.RequireRegisteredConsumer(name);
        Assert.True(current.Spend(1,name,1));Assert.Equal(1,current.GlobalUsed);Assert.False(current.Spend(1,name,1));
        // Controlled successful OWN trace response, not a claim that run72 actually had clear LOS.
        var raw=new ObservedEntity(7,0,new(20,0,0),"RunePickup",Alive:true){Rune=new(true,true)};
        var seen=PolicyFields.Scope(raw,new(Visibility.Visible,1,"controlled own ray",PolicyFields.Seen|PolicyField.RuneAvailability|PolicyField.SelfLineOfFire,1,true));
        Assert.NotNull(seen.Rune);
        var actor=new BotSession(new(1),new(1),new(1),new(1));var target=new EntityRef(new(7),new(1),new(1));var melee=new RuneMeleeState();melee.Selected(actor,target,1);
        var decision=melee.Tick(new(actor,64,1,target,true,seen.SelfLineOfFire,seen.Rune!.Active,seen.Rune.Interactive,true,true,true,true));
        Assert.Equal(RuneMeleeAction.HoldHeavy,decision.Action);Assert.Equal(1,decision.Attempts);
        Assert.Equal((0UL,RuneButtonDelivery.Weapon1),RuneButtonDelivery.Compose(actor,actor,64,65,true,decision.Action,false));
    }
    [Fact]public void UnknownConsumerFailsLoudlyBeforeAnyAllocationOrSilentUnknownSight()
    {
        var error=Assert.Throws<InvalidOperationException>(()=>SharedTraceBudget.RequireRegisteredConsumer("rune-observatioN"));
        Assert.Contains("rune-observatioN",error.Message);
        Assert.Throws<InvalidOperationException>(()=>PerceptionConsumerRegistry.Validate([RuneSightConsumer.Registered,"not-registered"]));
        Assert.False(SharedTraceBudget.IsRegisteredConsumer(RuneSightConsumer.Legacy));
    }
    [Fact]public void EffectiveFixedSourceNamesRegisteredAndPhaseStateRemainsNoRay()
    {
        PerceptionConsumerRegistry.Validate(PerceptionConsumerRegistry.Effective(true));
        Assert.Contains("phase-state",PerceptionConsumerRegistry.Effective(true));Assert.True(SharedTraceBudget.IsNoRayConsumer("phase-state"));
        var b=Budget();Assert.False(b.Spend(1,"phase-state",1));Assert.Equal(0,b.GlobalUsed);
        Assert.Equal(10,SharedTraceBudget.RegisteredConsumers.Length);Assert.Equal(96,SharedTraceBudget.GlobalLimit);Assert.Equal(24,SharedTraceBudget.Share(RuneSightConsumer.Registered));
        Assert.True(SharedTraceBudget.IsRegisteredConsumer("native-aim-utility-target"));Assert.Equal("leash-firing",SharedTraceBudget.BudgetConsumer("native-aim-utility-target"));
    }
    [Fact]public void LegacyOffSelectorIsExplicitAndDoesNotGetAHiddenAliasOrNewQuota()
    {Assert.Equal("rune-observation",RuneSightConsumer.For(false));Assert.Equal("rune-plan",RuneSightConsumer.For(true));Assert.Equal("rune-observation",SharedTraceBudget.BudgetConsumer(RuneSightConsumer.Legacy));Assert.Equal(0,SharedTraceBudget.Share(RuneSightConsumer.Legacy));}
    [Fact]public void SourceLiteralConsumerInventoryCannotOutgrowStartupManifestSilently()
    {
        var root=new DirectoryInfo(AppContext.BaseDirectory);
        while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","PolicyPerception.cs")))root=root.Parent;
        Assert.NotNull(root);
        var names=new HashSet<string>(StringComparer.Ordinal);
        var calls=new Regex(@"(?<owner>PolicyPerception|Audit)\.(?<method>Capture|Issue|Use)\s*\(");
        foreach(string path in Directory.EnumerateFiles(Path.Combine(root!.FullName,"FirstBot"),"*.cs",SearchOption.AllDirectories))
        {
            string source=File.ReadAllText(path);
            foreach(Match match in calls.Matches(source))
            {
                var args=CallArguments(source,match.Index+match.Length);int consumer=match.Groups["method"].Value=="Capture"?2:1;
                if(args.Count<=consumer)continue;string expression=args[consumer].Trim();
                if(expression.Length>=2&&expression[0]=='"'&&expression[^1]=='"')names.Add(expression[1..^1]);
            }
        }
        Assert.Contains("leash-plan",names);Assert.Contains("phase-state",names);Assert.Contains("native-aim-utility-target",names);Assert.Contains("leash-firing",names);
        var manifest=PerceptionConsumerRegistry.Effective(true).ToHashSet(StringComparer.Ordinal);
        foreach(string name in names){Assert.Contains(name,manifest);SharedTraceBudget.RequireRegisteredConsumer(name);}
        Assert.Contains(RuneSightConsumer.For(true),manifest); // both variable rune callers use the tested effective selector
    }
    // Test-only balanced argument reader: never mistakes a following exception string for a consumer.
    static List<string> CallArguments(string source,int start)
    {
        var result=new List<string>();int paren=0,square=0,brace=0,at=start;bool quoted=false,escaped=false;
        for(int i=start;i<source.Length;i++)
        {
            char c=source[i];
            if(quoted){if(escaped)escaped=false;else if(c=='\\')escaped=true;else if(c=='"')quoted=false;continue;}
            if(c=='"'){quoted=true;continue;}
            if(c=='(')paren++;else if(c==')')
            {if(paren==0){result.Add(source[at..i]);break;}paren--;}
            else if(c=='[')square++;else if(c==']')square--;else if(c=='{')brace++;else if(c=='}')brace--;
            else if(c==','&&paren==0&&square==0&&brace==0){result.Add(source[at..i]);at=i+1;}
        }
        return result;
    }
}
