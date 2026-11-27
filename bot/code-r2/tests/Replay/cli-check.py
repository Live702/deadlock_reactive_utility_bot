import subprocess,tempfile,pathlib,json,time,argparse
parser=argparse.ArgumentParser(description="Offline replay CLI regressions and constructed throughput sample")
parser.add_argument("--dotnet", default="dotnet")
parser.add_argument("--benchmark-rows",type=int,default=1000)
args=parser.parse_args()
assert args.benchmark_rows>0
base=pathlib.Path(tempfile.mkdtemp(prefix='n5-step0-replay-check-'))
cmd=[args.dotnet,str(pathlib.Path(__file__).resolve().parent/'bin/Release/net10.0/Replay.dll')]
results=[]
def run(args,expected=0):
 p=subprocess.run(cmd+list(map(str,args)),text=True,capture_output=True)
 assert p.returncode==expected,(args,p.returncode,p.stdout,p.stderr)
 results.append({'args':list(map(str,args)),'exit':p.returncode,'stdout':p.stdout.strip(),'stderr':p.stderr.strip()});return p
run(['example',base/'input.jsonl'])
run(['replay',base/'input.jsonl',base/'own.jsonl','own'])
run(['replay',base/'input.jsonl',base/'valve.jsonl','valve-delegation'])
run(['compare',base/'own.jsonl',base/'valve.jsonl'])
previous=(base/'own.jsonl').read_bytes()
run(['replay',base/'input.jsonl',base/'own.jsonl','own'],1)
assert (base/'own.jsonl').read_bytes()==previous
lines=(base/'own.jsonl').read_text().splitlines();bad=json.loads(lines[0]);bad['Intent']['Target']=999
(base/'mutated.jsonl').write_text(json.dumps(bad)+'\n'+'\n'.join(lines[1:])+'\n')
run(['compare',base/'own.jsonl',base/'mutated.jsonl'],1)
(base/'empty.jsonl').write_text('')
run(['compare',base/'empty.jsonl',base/'empty.jsonl'],2)
frames=(base/'input.jsonl').read_text().splitlines();missing=json.loads(frames[1]);missing['Complete']=False;missing['MissingInputs']=['targets']
(base/'missing.jsonl').write_text(frames[0]+'\n'+json.dumps(missing)+'\n'+'\n'.join(frames[2:])+'\n')
run(['replay',base/'missing.jsonl',base/'uncovered.jsonl','own'],2)
run(['compare',base/'uncovered.jsonl',base/'uncovered.jsonl'],2)
# Matching truncated files must not receive PASS.
(base/'truncated.jsonl').write_text('\n'.join(lines[:-1])+'\n')
run(['compare',base/'truncated.jsonl',base/'truncated.jsonl'],1)
footer=json.loads(lines[-1]);footer['rows']+=1
(base/'bad-count.jsonl').write_text('\n'.join(lines[:-1])+'\n'+json.dumps(footer)+'\n')
run(['compare',base/'bad-count.jsonl',base/'bad-count.jsonl'],1)
footer=json.loads(lines[-1]);footer['runtime']='different-runtime'
(base/'bad-runtime.jsonl').write_text('\n'.join(lines[:-1])+'\n'+json.dumps(footer)+'\n')
run(['compare',base/'bad-runtime.jsonl',base/'bad-runtime.jsonl'],1)
# An explicitly CONSTRUCTED throughput slice; never a reconstructed match.
first=json.loads(frames[0])
with (base/'throughput.jsonl').open('w') as out:
 for i in range(args.benchmark_rows):
  first['Tick']=64+i;first['Reset']=i==0
  for t in first['Targets']:t['AdmittedTick']=64+i
  out.write(json.dumps(first,separators=(',',':'))+'\n')
run(['replay',base/'throughput.jsonl',base/'throughput-a.jsonl','own'])
run(['replay',base/'throughput.jsonl',base/'throughput-b.jsonl','valve'])
run(['compare',base/'throughput-a.jsonl',base/'throughput-b.jsonl'])
report={'verdict':'PASS','cliChecks':len(results),'folder':str(base),'results':results,'inputBytes':(base/'throughput.jsonl').stat().st_size}
(base/'result.json').write_text(json.dumps(report,indent=2));print(json.dumps({'verdict':'PASS','cliChecks':len(results),'result':str(base/'result.json'),'benchmarkRows':args.benchmark_rows,'inputBytes':report['inputBytes'],'benchmark':[json.loads(x['stdout']) for x in results if x['args'][0]=='replay' and 'throughput' in x['args'][1]]},indent=2))
