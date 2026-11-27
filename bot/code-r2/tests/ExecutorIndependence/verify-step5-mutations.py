from pathlib import Path
import argparse
import subprocess,json,os,shutil,tempfile
parser=argparse.ArgumentParser();parser.add_argument('--output',type=Path,required=True);args=parser.parse_args()
import sys
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
from MutationSandbox import require_disposable
require_disposable(__file__)
r=Path(__file__).resolve().parents[2];dotnet=os.environ.get('DOTNET') or shutil.which('dotnet') or '/home/{username}/.dotnet/dotnet'
# Parent review tree stays clean; mutations run sequentially inside the disposable copy.
scratch=tempfile.TemporaryDirectory(prefix='step5-mutations-')
env=os.environ.copy();env.update(DOTNET_CLI_HOME='/tmp/n7-twelve-build-cli',DOTNET_CLI_TELEMETRY_OPTOUT='1')
control=Path(scratch.name)/'control.json'
subprocess.run([dotnet,'run','--project','tests/ExecutorIndependence/ExecutorIndependence.csproj','-c','Release','--','--migration-step','5','--output',str(control)],cwd=r,env=env,check=True,stdout=subprocess.DEVNULL)
control_rows={x['Scenario']:x for x in json.loads(control.read_text())['scenarios']}
rows=[]
def mutate(name,path,old,new,project,typed=False):
    p=r/path;original=p.read_text();assert old in original,name
    audit={f:(r/'tests/ExecutorIndependence'/f).read_bytes() for f in ['source-pins.json','Subject.Generated.cs','source-manifest.json']}
    resultpath=Path(scratch.name)/(name+'.json')
    try:
        p.write_text(original.replace(old,new,1))
        if typed:subprocess.run(['python3','tests/ExecutorIndependence/extract.py','--review-repin','--reason','Controlled mutation '+name],cwd=r,check=True,stdout=subprocess.DEVNULL)
        args=[dotnet,'run','--project',project,'-c','Release']
        if typed:args+=['--','--migration-step','5','--output',str(resultpath)]
        result=subprocess.run(args,cwd=r,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
        receipt=json.loads(resultpath.read_text()) if typed and resultpath.exists() else None
        killed=result.returncode==1 and (receipt and receipt['verdict']=='DIVERGED' if typed else 'DIVERGED:' in result.stdout)
        row=dict(mutation=name,exit=result.returncode,killed=bool(killed),typedVerdict=receipt['verdict'] if receipt else ('DIVERGED' if 'DIVERGED:' in result.stdout else None),failures=[x['Scenario'] for x in receipt['scenarios'] if x['Verdict']=='SCENARIO_DIVERGED'] if receipt else [],output=result.stdout[-1800:]);
        if receipt and name in ['X3-ignore-threat-in-hold','X8-disable-threat-nearby-reacquire']:
            row['intentWitnesses']=[{'scenario':x['Scenario'],'control':control_rows[x['Scenario']]['Variants']['Delegation']['UtilityIntents'],'mutant':x['Variants']['Delegation']['UtilityIntents']} for x in receipt['scenarios'] if x['Verdict']=='SCENARIO_DIVERGED']
        rows.append(row);print(json.dumps({k:v for k,v in row.items() if k!='intentWitnesses'}),flush=True)
    finally:
        p.write_text(original)
        for f,value in audit.items():(r/'tests/ExecutorIndependence'/f).write_bytes(value)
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
mutate('X3-ignore-threat-in-hold','FirstBot/LeashingNativeController.CommonUtility.cs','=>!a.UtilityGoals.ThreatOverride&&a.SelfPoseKnown&&a.Scene.Self.HasValue','=>a.SelfPoseKnown&&a.Scene.Self.HasValue','tests/ExecutorIndependence/ExecutorIndependence.csproj',True)
mutate('X8-disable-threat-nearby-reacquire','FirstBot/LeashingNativeController.CommonUtility.cs','(a.UtilityGoals.ThreatOverride||Vector3.Distance(a.Scene.Self.Value,point)>CommonReacquireDistance)','(Vector3.Distance(a.Scene.Self.Value,point)>CommonReacquireDistance)','tests/ExecutorIndependence/ExecutorIndependence.csproj',True)
mutate('X4-evict-newest','src/Utility/CommonGoalState.cs','Array.Copy(retired,1,retired,0,retiredCount-1);retiredCount--;','retiredCount--;','tests/UtilityGoalState/UtilityGoalState.csproj')
mutate('X12-remove-position-hysteresis','FirstBot/Decision/Positioning/PositionalScorer.cs','maximum<=old+weights.Hysteresis','maximum<old','tests/ExecutorIndependence/ExecutorIndependence.csproj',True)
mutate('L6-zero-common-urgency','src/Utility/CommonGoalState.cs','UrgentRevision=checked(UrgentRevision+1);','UrgentRevision=checked(UrgentRevision+0);','tests/ExecutorIndependence/ExecutorIndependence.csproj',True)
mutate('X15-half-position-hysteresis','FirstBot/Decision/Positioning/PositionalScorer.cs','maximum<=old+weights.Hysteresis','maximum<=old+weights.Hysteresis*.5f','tests/ExecutorIndependence/ExecutorIndependence.csproj',True)
args.output.write_text(json.dumps(dict(schema='step5-corrective-mutations-v1',mutations=rows),indent=2)+'\n')
subprocess.run(['python3','tests/ExecutorIndependence/extract.py'],cwd=r,check=True)
raise SystemExit(0 if all(x['killed'] for x in rows) else 1)
