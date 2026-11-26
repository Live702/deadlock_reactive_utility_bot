"""Offline exact-evidence replay; no DNS, native calls, firewall operations or playback."""
import argparse,json,hashlib,ipaddress,datetime
from pathlib import Path
from dns_answer_history import AnswerHistory,seconds
RUNS=['twelve-upright-a-2026.11.26-09.11.08','twelve-render-a-2026.11.26-09.52.36','rec-smoke-24b','rec-smoke-27']
def digest(p):
 with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def replay(root):
 logs=root/'bot/logs';results=[];sources=[];all_records=[]
 for run in RUNS:
  mp=logs/(run+'-manifest.json');sp=logs/(run+'-socket-list.json');np=logs/(run+'-dns-allowed-names.json');m=json.loads(mp.read_text());samples=json.loads(sp.read_text());names=json.loads(np.read_text());assert 'api.steampowered.com' in names and 'api.deadworks.net' not in names
  sources.extend(dict(path=str(p),sha256=digest(p)) for p in [mp,sp,np]);records=[]
  for name,v in m.get('windowsDNSAtLaunch',{}).items():
   if name not in names:continue
   for a in v.get('answers',[]):records.append((name,a))
  for event in m.get('dnsReResolution',[]):
   for a in event.get('answers',[]):
    name=a.get('requestedName',event.get('hostname'))
    if name in names:records.append((name,a))
  records=[(n,a) for n,a in records if a.get('completedUTC') and not a.get('error')];records.sort(key=lambda row:seconds(row[1]['completedUTC']));all_records.extend((run,n,a) for n,a in records)
  case_results=[]
  for sample in samples:
   rejects=[e['socket'] for e in sample.get('unexpected',[]) if e.get('socket',{}).get('RemotePort')==443]
   for row in rejects:
    events=[e for e in sample.get('dnsReResolution',[]) if e.get('address')==row['RemoteAddress']];decision=max([sample['utc'],*[e.get('completedUTC',sample['utc']) for e in events]],key=seconds);history=AnswerHistory(run,names,m['utc']);observed=[]
    for n,a in records:
     if seconds(a['completedUTC'])<=seconds(decision):history.observe(run,n,a);observed.append((n,a))
    pids={p['ProcessId'] for p in sample['owned']};assert row['OwningProcess'] in pids and len(pids)==1
    witness=history.authorize_endpoint(run,row,decision,next(iter(pids)));eligible={ip for (n,ip),t in history.entries.items() if n=='api.steampowered.com' and history.witness(run,ip,decision)}
    # Exhaust all recorded addresses plus unseen and adjacent addresses. Compare ONLY exact eligible witnesses.
    candidates={v for n,a in records for v in a.get('addresses',[])}|{'203.0.113.254','2001:db8::ffff',str(ipaddress.ip_address(int(ipaddress.ip_address(row['RemoteAddress']))+1))}
    accepted=[]
    for ip in sorted(candidates):
     probe=dict(row,RemoteAddress=ip);admitted=history.authorize_endpoint(run,probe,decision,next(iter(pids))) is not None;assert admitted==(ip in eligible)
     if admitted:accepted.append(ip)
    for key,value in [('OwningProcess',-1),('RemotePort',80),('StateCode',2),('LocalPort',27067)]:
     if eligible:assert history.authorize_endpoint(run,dict(row,**{key:value},RemoteAddress=next(iter(eligible))),decision,next(iter(pids))) is None
    case_results.append(dict(address=row['RemoteAddress'],localPort=row['LocalPort'],firstSeenUTC=sample['utc'],decisionUTC=decision,oldGuardRejected=True,historyAdmits=witness is not None,witness=witness,priorSameRunApiAnswerMatches=[a['completedUTC'] for n,a in observed if n=='api.steampowered.com' and row['RemoteAddress'] in a.get('addresses',[])],exactEligibleControls=accepted,negativeControlsChecked=len(candidates)-len(accepted),forbiddenScopeControls=4))
  results.append(dict(run=run,cases=case_results,uniqueRejectedIPs=sorted({x['address'] for x in case_results}),historyRepairedUniqueIPs=sorted({x['address'] for x in case_results if x['historyAdmits']})))
 for result in results:
  for case in result['cases']:
   case['earlierOtherRunApiAnswersNotAuthority']=[dict(run=run,completedUTC=a['completedUTC']) for run,n,a in all_records if run!=result['run'] and n=='api.steampowered.com' and case['address'] in a.get('addresses',[]) and seconds(a['completedUTC'])<seconds(case['decisionUTC'])]
 return dict(limits=dict(maxAgeSeconds=120,maxEntries=128,maxPerName=32,maxAllowedNames=32,authority443='api.steampowered.com only; preserves existing protocol scope',boundsStatus='n5 proposal, not deployed'),runs=results,inputHashes=sources,conclusion='None of these four rejected IPs has a same-run fresh API answer witness in the recorded evidence. No cross-run answers, TTL guesses, IP neighbours or rejected socket itself become authority. Synthetic rotate-after-observation fixture passes, but historical stops are NOT repaired by this evidence.',deployment='NONE; old helper remains3dda3759')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('root',type=Path);p.add_argument('--output',required=True,type=Path);a=p.parse_args();result=replay(a.root)
 with a.output.open('x') as f:json.dump(result,f,indent=2)
 print(json.dumps({r['run']:dict(rejected=r['uniqueRejectedIPs'],repaired=r['historyRepairedUniqueIPs'],negativeControls=sum(c['negativeControlsChecked'] for c in r['cases'])) for r in result['runs']},indent=2))
