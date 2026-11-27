using System.Text.Json;
using MetaBot.Decision.Activities;
namespace Bot.Replay.Production;
public static class TowerReplayScopeTests
{
    public static object Run()
    {
        int checks=0;void Require(bool value,string why){checks++;if(!value)throw new InvalidOperationException(why);}
        string[] keys=["N5_TOWER_TRADE_FIX","N5_PROJECTED_TOWER_KILL","N5_TOWER_TRADE_GAME_BUILD"];
        var old=keys.Select(Environment.GetEnvironmentVariable).ToArray();
        try
        {
            foreach(var key in keys)Environment.SetEnvironmentVariable(key,null);
            Require(TowerReplayScope.UnsupportedReason is null,"historical OFF scope");
            foreach(var key in keys.Take(2))
            {
                Environment.SetEnvironmentVariable(key,"1");
                // No build provenance is supplied: guard must run BEFORE production type initialization.
                var frame=ControllerTests.Frame(64,1,true);
                Require(new ControllerDriver().Step(frame).Verdict=="UNCOVERED","ON constructed refusal before initialization");
                using var packet=JsonDocument.Parse("{\"actor\":1,\"life\":1,\"tick\":64,\"phase\":\"Plan\"}");
                Require(new BoundaryImporter().Replay(packet.RootElement,"scope-test").Verdict=="UNCOVERED","ON native refusal before initialization");
                Environment.SetEnvironmentVariable(key,null);
            }
            Require(TowerReplayScope.IsHistoricalOffField(new LeashScene(),"PressureOverrideRank"),"only declared OFF extension fields");
            Require(!TowerReplayScope.IsHistoricalOffField(new LeashScene(),"Health"),"ordinary missing input not waived");
            foreach(string json in new[]{"{\"Trade\":{}}","{\"PressureOverrideEnabled\":true}","{\"PressureOverrideTarget\":1}","{\"PressureOverrideRank\":2}","{\"PressureOverrideRank\":true}"})
            {
                using var state=JsonDocument.Parse(json);bool refused=false;
                try{TowerReplayScope.RequireOffState(state.RootElement,state.RootElement);}catch(MissingAnswer){refused=true;}
                Require(refused,"enabled state is not an OFF checkpoint: "+json);
            }
            using var off=JsonDocument.Parse("{\"Trade\":null,\"PressureOverrideEnabled\":false,\"PressureOverrideTarget\":0,\"PressureOverrideRank\":0}");
            TowerReplayScope.RequireOffState(off.RootElement,off.RootElement);Require(true,"explicit OFF state supported");
            return new{verdict="PASS",checks,scope="historical OFF only; no native tower observation or forecast invented"};
        }
        finally{for(int i=0;i<keys.Length;i++)Environment.SetEnvironmentVariable(keys[i],old[i]);}
    }
}
