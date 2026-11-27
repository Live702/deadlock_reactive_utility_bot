from pathlib import Path
import subprocess,json,os,shutil,tempfile
r=Path(__file__).resolve().parents[2];dotnet=os.environ.get('DOTNET') or shutil.which('dotnet') or '/home/{username}/.dotnet/dotnet'
# Run exclusively in an editable, held worktree: mutations are sequential and restored in finally.
scratch=tempfile.TemporaryDirectory(prefix='step5-mutations-')
env=os.environ.copy();env.update(DOTNET_CLI_HOME='/tmp/n7-twelve-build-cli',DOTNET_CLI_TELEMETRY_OPTOUT='1')
rows=[]
def mutate(name,path,old,new,project,typed=False):
    p=r/path;original=p.read_text();assert old in original,name
    resultpath=Path(scratch.name)/(name+'.json')
    try:
        p.write_text(original.replace(old,new,1))
        args=[dotnet,'run','--project',project,'-c','Release']
        if typed:args+=['--','--migration-step','5','--output',str(resultpath)]
        result=subprocess.run(args,cwd=r,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
        receipt=json.loads(resultpath.read_text()) if typed and resultpath.exists() else None
        killed=result.returncode==1 and (receipt and receipt['verdict']=='DIVERGED' if typed else 'DIVERGED:' in result.stdout)
        row=dict(mutation=name,exit=result.returncode,killed=bool(killed),typedVerdict=receipt['verdict'] if receipt else ('DIVERGED' if 'DIVERGED:' in result.stdout else None),failures=[x['Scenario'] for x in receipt['scenarios'] if x['Verdict']=='SCENARIO_DIVERGED'] if receipt else [],output=result.stdout[-1800:]);rows.append(row);print(json.dumps(row),flush=True)
    finally:p.write_text(original)
# n9 mm-v1 E1-E4 remapped to the current step5 source. The original replay golden is untouched.
mutate('E1-reintroduce-executor-branch','FirstBot/LeashingNativeController.PositionValue.cs','=>a.SelfPoseKnown;','=>a.Executor==LeashMovementExecutor.Delegation&&a.SelfPoseKnown;','tests/ExecutorIndependence/ExecutorIndependence.csproj',True)
mutate('E2-disable-current-hold','FirstBot/LeashingNativeController.CommonUtility.cs','=>!a.UtilityGoals.ThreatOverride&&a.SelfPoseKnown&&a.Scene.Self.HasValue','=>a.UtilityGoals.ThreatOverride&&a.SelfPoseKnown&&a.Scene.Self.HasValue','tests/ExecutorIndependence/ExecutorIndependence.csproj',True)
mutate('E3-disable-retirement-exclusion','FirstBot/LeashingNativeController.CommonUtility.cs','=>a.UtilityGoals.CanPropose(Objective(purpose),World(point))||','=>Bot.Utility.CommonGoalState.Finite(World(point))||','tests/ExecutorIndependence/ExecutorIndependence.csproj',True)
mutate('E4-default-capacity-one-host','src/Utility/CommonGoalState.cs','int retirementCapacity=256','int retirementCapacity=1','tests/ExecutorIndependence/ExecutorIndependence.csproj',True)
mutate('default-capacity-one','src/Utility/CommonGoalState.cs','int retirementCapacity=256','int retirementCapacity=1','tests/UtilityGoalState/UtilityGoalState.csproj')
mutate('restore-full-history-veto','src/Utility/CommonGoalState.cs','=>initialized&&Finite(point)&&!IsRetired(key,point);','=>initialized&&retiredCount<retired.Length&&Finite(point)&&!IsRetired(key,point);','tests/UtilityGoalState/UtilityGoalState.csproj')
mutate('remove-retirement-expiry','src/Utility/CommonGoalState.cs','if(now.Simulation.Value-retired[i].CompletedAt<RetirementMemorySeconds)','if(true)','tests/UtilityGoalState/UtilityGoalState.csproj')
mutate('remove-quiet-hold','FirstBot/LeashingNativeController.CommonUtility.cs','=>!a.UtilityGoals.ThreatOverride&&a.SelfPoseKnown&&a.Scene.Self.HasValue','=>!a.UtilityGoals.ThreatOverride&&a.SelfPoseKnown&&a.Scene.Self.HasValue&&CurrentPositionShots(a).Length>0','tests/ExecutorIndependence/ExecutorIndependence.csproj',True)
mutate('remove-public-chord','FirstBot/Perception/Legacy/LegacyPerceptionFacade.cs','terms+=StructureDanger.Score(start,end,hazard,profile);','terms+=default(StructureDangerTerms);','tests/ExecutorIndependence/ExecutorIndependence.csproj',True)
(r/'tests/ExecutorIndependence/step5-corrective-mutations.json').write_text(json.dumps(dict(schema='step5-corrective-mutations-v1',mutations=rows),indent=2)+'\n')
subprocess.run(['python3','tests/ExecutorIndependence/extract.py'],cwd=r,check=True)
raise SystemExit(0 if all(x['killed'] for x in rows) else 1)
