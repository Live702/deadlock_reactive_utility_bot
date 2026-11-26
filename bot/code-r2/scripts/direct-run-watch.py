from pathlib import Path
import json,time,subprocess,datetime,os,argparse
from direct_run_status import verdict
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--label',required=True);ap.add_argument('--queue-output',type=Path,required=True);args=ap.parse_args()
R=args.root;L=R/'bot/logs';label=args.label;Q=args.queue_output;pid=json.loads((Q/(label+'.STARTING.json')).read_text())['launcherPid'];ready=False
mail=lambda title,body:subprocess.run(['bash','command/scripts/send.sh','to-claude','codex-servitor-5',title],cwd=R,input=body,text=True)
def read(p):
 try:return json.loads(p.read_text(encoding='utf-8-sig'))
 except (OSError,ValueError):return {}
while True:
 log=L/(label+'-server.log');actors=set()
 if log.exists():
  for line in log.read_text(errors='replace').splitlines():
   if 'N5_LEASH_REGISTER ' in line:
    try:actors.add(str(json.loads(line.split('N5_LEASH_REGISTER ',1)[1])['Handle']))
    except (ValueError,KeyError):pass
 proof=read(L/(label+'-native-effective-environment.json'));flag=proof.get('n5',{}).get('N5_RETREAT_MOVEMENT_WINDOW')
 if len(actors)>=6 and flag=='1' and not ready:
  r={'label':label,'actors':sorted(actors),'flag':flag,'connect':'connect 127.0.0.1:27067','utc':datetime.datetime.now(datetime.timezone.utc).isoformat()};(Q/(label+'.READY.json')).write_text(json.dumps(r,indent=2));mail(label+' READY; n3 announce connect line', 'To n1/n2 and n3 (USER-facing relay authorized):\n'+json.dumps(r,indent=2)+'\nIsolated6868 only; USER live6871 cannot join this headless6868 server. Do not imply compatible client join. Native flag1 verified; count as UNTESTED if no lease window opens.\n');ready=True
 try:state=Path('/proc/'+str(pid)+'/stat').read_text().rsplit(')',1)[1].split()[0];running=state!='Z'
 except OSError:running=False
 if not running:
  m=read(L/(label+'-manifest.json'));out={'label':label,'outcome':m.get('outcome'),'readyObserved':ready,'scope':'transport completion only; lease exposure and behavior pending review'};kind=verdict(m);(Q/(label+'.'+kind+'.json')).write_text(json.dumps(out,indent=2));mail(label+' '+kind,'To n1/n2:\n'+json.dumps(out,indent=2)+'\nNo automatic6871 release; swap plan review and APPLIED remain required.');break
 time.sleep(.5)
