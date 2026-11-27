using MetaBot.Decision.Fixtures;
int n=0;void Check(bool v){n++;if(!v)throw new Exception("check"+n);}
Check(LeashingFixture.ResolvePersona(2,"leash-aggressive","leash-cautious")=="leash-aggressive");
Check(LeashingFixture.ResolvePersona(3,"leash-aggressive","leash-cautious")=="leash-cautious");
foreach(var p in new string?[]{null,"","aggressive","invalid"}){bool bad=false;try{LeashingFixture.ResolvePersona(2,p,"leash-cautious");}catch(ArgumentException){bad=true;}Check(bad);}
bool invalid=false;try{LeashingFixture.ResolvePersona(1,"leash-aggressive","leash-cautious");}catch(ArgumentOutOfRangeException){invalid=true;}Check(invalid);
Environment.SetEnvironmentVariable("N5_LEASH_TEAM2_PERSONA","leash-aggressive");Environment.SetEnvironmentVariable("N5_LEASH_TEAM3_PERSONA","leash-cautious");
Check(new LeashingSeat(2,1).Persona=="leash-aggressive"&&new LeashingSeat(3,6).Persona=="leash-cautious");
Check(LeashingFixture.ExecutorForTeam(2,"ours","valve")==LeashMovementExecutor.Ours);
Check(LeashingFixture.ExecutorForTeam(3,"ours","valve")==LeashMovementExecutor.Valve);
Console.WriteLine($"PASS {n} explicit persona/no-default/team/executor checks");
