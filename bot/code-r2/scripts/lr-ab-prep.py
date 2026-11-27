#!/usr/bin/env python3
"""Prepare held lighter-recorder arms. This program never installs or launches."""
import argparse,copy,datetime,hashlib,importlib.util,json,os,shutil,subprocess,sys
from pathlib import Path
from paired_profile import PROJECT,read,sha,source_guard,stage_guard
HERE=Path(__file__).resolve().parent
IMPORTER='38dda41'
SIGNED_BASE='e613ce1f563602ade0385f8e75644e01241445a3'
CONTRACT='f75179fe903e31fa1ee14998afb3ca6404dc37112d88883b1527bcfac77ee890'
FRAME=dict(authority='n2 20.03.34/20.34.56; n1 lighter A/B',seconds=60,window='tick>=1024',p95Ms=5,maxMs=15.6,p99OnMinusOffMs=1,report=['p50','p95','p99','maximum'],not480SecondEnvelope=True)
def write_new(path,data):
 with Path(path).open('x') as f:json.dump(data,f,indent=2);f.write('\n')
def versions(path):
 import re
 return dict(re.findall(r'^(ClientVersion|ServerVersion)=(.*)$',Path(path).read_text(),re.M))
def importer_guard(source):
 source=Path(source).resolve()
 commit=subprocess.check_output(['git','-C',str(source),'rev-parse','HEAD'],text=True).strip()
 expected=subprocess.check_output(['git','-C',str(PROJECT/'bot'),'rev-parse',IMPORTER],text=True).strip()
 if commit!=expected or subprocess.check_output(['git','-C',str(source),'status','--porcelain'],text=True).strip():raise ValueError('Importer must be clean exact38dda41')
 contract=source/'schemas/lr-v1-codec-v1.contract.json'
 if sha(contract)!=CONTRACT:raise ValueError('Canonical contract drift')
 return dict(root=str(source),commit=commit,contract=str(contract),contractSHA256=CONTRACT,cli=['dotnet',str(source/'tests/Replay/bin/Release/net10.0/Replay.dll'),'lr-replay','<sealed-manifest>','<tape>','<profiles>','<new-output>',str(contract)])
def command(plan):
 argv=[sys.executable,'-B',str(HERE/'runtime-settled.py'),'60',plan['label'],'--mode','native-aim','--team2-persona','leash-aggressive','--team3-persona','leash-cautious']
 if plan['recorder']=='ON':argv+=['--capture-utility-boundary','--boundary-seats','2:6,3:6']
 return argv

def make_plans(after,importer,recipe,host=None,stage=None):
 shared=dict(schema='n5-lr-ab-held-v1',role='post-landing',status='HELD_NO_LAUNCH',launchAuthorized=False,durationSeconds=60,mode='native-aim',joinable=True,connect='connect 127.0.0.1:27067',frameEnvelope=FRAME,importer=importer,contractSHA256=CONTRACT,
  configReference=recipe['post-landing']['source']['configSHA256'],personas={'2':'leash-aggressive','3':'leash-cautious'},executors={'2':'ours','3':'valve'},scopeSeats='2:6,3:6',
  gates=dict(streamLoss=0,workerDrainComplete=True,skips=0,minimumFreeBytes=20*1024**3,diskCapBytes=4*1024**3,capHit='BLOCKER; hitting before30s is an immediate abort',reconstruction='sealed sampled ordinal chain Plan/Apply/Command, base hashes, missing command -> UNCOVERED',summaries='never coverage',replay='38dda41; measured phase coverage separately; UNCOVERED is never PASS'),
  releaseRequirements=['postlanding run52 reviewed','n8 exact host pin and n2 erasure/ABI review','verified settled-version staging','USER exact-path Block rule and n1 read-only PASS','n2 pair-plan GO','JOINABLE announcement and explicit per-run release'],expectedOutputs='pending n8 pinned host-interface receipt; do not assume filenames from WIP')
 blockers=[]
 if host is None:blockers.append('N8_PINNED_HOST_RELEASE_PENDING')
 else:
  if host.get('contractSHA256')!=CONTRACT:raise ValueError('Host codec contract mismatch')
  if host.get('signedBaseCommit')!=SIGNED_BASE:raise ValueError('Host must be signed e613ce1 plus recorder-only delta')
  for name in ['n8Ready','n2Review','erasure']:
   ref=host[name]
   if sha(ref['path'])!=ref['sha256']:raise ValueError('Host release reference drift: '+name)
  if host['source']['configSHA256']!=shared['configReference']:raise ValueError('Host differs from run48 config')
  probe=dict(role='post-landing',source=host['source'],bundle=host['bundle']);source_guard(probe)
  shared.update(source=host['source'],bundle=host['bundle'],hostPin=host)
 if stage is None:blockers.append('VERIFIED_SETTLED_STAGING_PENDING')
 else:shared.update(runtime=stage['runtime'],staging=stage['staging'])
 plans=[]
 for offset,capture in enumerate(['ON','OFF'],1):
  p=copy.deepcopy(shared);number=after+offset;p.update(runNumber=number,numberProvisional=True,recorder=capture,label='run'+str(number)+'-lr-'+capture.lower()+'-HELD',announcement='JOINABLE: RUN '+str(number)+' (60 s lighter-recorder '+capture+', not the demo)',blockedOn=list(blockers))
  p['command']=command(p)
  if not blockers:p['fileDryRun']=stage_guard(p,prospective=True)
  plans.append(p)
 if plans[0].get('source')!=plans[1].get('source') or plans[0].get('bundle')!=plans[1].get('bundle'):raise ValueError('A/B must use identical binary and config')
 return plans

def main():
 p=argparse.ArgumentParser();p.add_argument('--output',type=Path,required=True);p.add_argument('--after',type=int,default=52);p.add_argument('--importer',type=Path,required=True);p.add_argument('--recipe',type=Path,required=True);p.add_argument('--host-pin',type=Path);p.add_argument('--staged-plan',type=Path);a=p.parse_args()
 out=a.output.resolve()
 if not out.is_relative_to((PROJECT/'_scratch').resolve()):raise ValueError('New preparation outputs must be project-local _scratch')
 importer=importer_guard(a.importer);host=read(a.host_pin) if a.host_pin else None;staged=read(a.staged_plan) if a.staged_plan else None
 if subprocess.check_output(['git','-C',str(HERE.parent),'status','--porcelain'],text=True).strip():raise ValueError('Commit preparation tooling before pinning held plans')
 plans=make_plans(a.after,importer,read(a.recipe),host,staged)
 tooling=dict(commit=subprocess.check_output(['git','-C',str(HERE.parent),'rev-parse','HEAD'],text=True).strip(),files={str(HERE/name):sha(HERE/name) for name in ['lr-ab-prep.py','lr-ab-dry.py','lr-ab-frame-gate.py','runtime-settled.py','paired_profile.py']})
 for plan in plans:plan['tooling']=tooling
 out.mkdir(exist_ok=False,parents=True)
 for plan in plans:
  path=out/('run'+str(plan['runNumber'])+'.json');write_new(path,plan);path.with_suffix('.sha256').write_text(sha(path)+'\n')
 write_new(out/'PREPARED_HELD.json',dict(status='PREPARED_HELD_DEPENDENCIES_PENDING' if plans[0]['blockedOn'] else 'PINNED_FILE_GUARDS_PASS_HELD_FOR_REVIEW',runs=[p['runNumber'] for p in plans],blockedOn=plans[0]['blockedOn'],serverLaunched=False,installed=False,firewallModified=False,frameEnvelope=FRAME))
 print(out/'PREPARED_HELD.json')
if __name__=='__main__':main()
