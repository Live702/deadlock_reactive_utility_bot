"""Permanent mutation regression. Only a new scratch tree is changed; never production."""
from pathlib import Path
import argparse,json,subprocess,tempfile,shutil
p=argparse.ArgumentParser();p.add_argument('--dotnet',default='dotnet');a=p.parse_args()
root=Path(__file__).resolve().parents[2]
scratch=Path(tempfile.mkdtemp(prefix='n5-hotstove-mutation-'));mutant=scratch/'mutant';mutant.mkdir()
for part in ('FirstBot','config','tests/Replay'):
 shutil.copytree(root/part,mutant/part,ignore=shutil.ignore_patterns('bin','obj','__pycache__'))
path=mutant/'FirstBot/Decision/Positioning/HotStove.cs';s=path.read_text();start=s.index('public static float At(');opening=s.index('{',start);depth=1;i=opening+1
while depth:
 depth+=(s[i]=='{')-(s[i]=='}');i+=1
path.write_text(s[:opening]+'{ return 1_000_000f; }'+s[i:])
build=subprocess.run([a.dotnet,'build',str(mutant/'tests/Replay/Replay.csproj'),'-c','Release','--nologo'],text=True,capture_output=True)
assert build.returncode==0,(build.stdout,build.stderr)
exe=lambda folder:[a.dotnet,str(folder/'tests/Replay/bin/Release/net10.0/Replay.dll')]
failed=subprocess.run(exe(mutant)+['self-test'],text=True,capture_output=True)
assert failed.returncode==1 and 'Frozen production Plan/Tick golden differs' in failed.stderr,(failed.returncode,failed.stdout,failed.stderr)
subprocess.run(exe(root)+['example',str(scratch/'input.jsonl')],check=True,capture_output=True)
for label,tree in [('baseline',root),('mutant',mutant)]:
 result=subprocess.run(exe(tree)+['replay',str(scratch/'input.jsonl'),str(scratch/(label+'.jsonl')),'same-backend'],text=True,capture_output=True)
 assert result.returncode==0,(label,result.stdout,result.stderr)
comparison=subprocess.run(exe(root)+['compare',str(scratch/'baseline.jsonl'),str(scratch/'mutant.jsonl')],text=True,capture_output=True)
report=json.loads(comparison.stdout)
assert comparison.returncode==1 and report['Verdict']=='DIVERGED',report
out={'verdict':'PASS','mutation':'PRODUCTION HotStoveCost.At -> 1e6','mutantBuild':'PASS','mutantSelfTestExit':failed.returncode,'comparisonVerdict':report['Verdict'],'firstDifference':report['Difference'],'evidence':str(scratch)}
(scratch/'result.json').write_text(json.dumps(out,indent=2)+'\n');print(json.dumps(out,indent=2))
