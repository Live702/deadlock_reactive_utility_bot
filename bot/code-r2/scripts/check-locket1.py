#!/usr/bin/env python3
"""Read-only LOCKET-1 proof checker. Fixture receipts are evidence, not dispatch success."""
import argparse,json

def check(rows):
    def events(kind):return [r for r in rows if r.get('kind')==kind]
    finals=events('final')
    if not finals:return {'pass':False,'status':'INCOMPLETE','reasons':['no final receipt']}
    result=finals[-1]['data']['result']
    if result.startswith('BLOCKED_'):return {'pass':False,'status':result,'reasons':['fixture stopped at prerequisite; no farming or cast demonstration']}
    reasons=[]
    if result!='PASS' or finals[-1]['data'].get('passed') is not True:reasons.append('fixture did not report complete proof')
    actors={r.get('actor') for r in rows if r.get('actor')}
    if len(actors)!=1:reasons.append('one owned actor not identified')
    ready=events('READY')
    if len(ready)!=1 or not ready[0]['data'].get('oneBot'):reasons.append('single bot setup receipt missing')
    if any(events(k) for k in ['scope-violation','error','restore-failed']):reasons.append('scope, execution or restoration failure')
    if not any(r['data'].get('registered') and r['data'].get('itemExists') and r['data'].get('cost',0)>0 for r in events('purchase-preflight')):reasons.append('normal registered purchase preflight missing')
    if not any(r['data'].get('purpose')=='shop' and r['data'].get('result','').startswith('REQUESTED') for r in events('move-request')):reasons.append('shop movement request missing')
    farm=events('farm-verified')
    if not any(r['data']['farmDamage']>0 and r['data']['wallet']>r['data']['startingWallet'] for r in farm):reasons.append('own trooper damage and earned wallet increase missing')
    shop=events('shop-entered')
    if not any(r['data'].get('nativeInShop') for r in shop):reasons.append('native shop-zone entry missing')
    purchases=events('purchase-verified')
    good=[]
    for r in purchases:
        d=r['data'];b=d['before'];item=d['item']
        if b['Count']==0 and d['count']==1 and b['Cost']>0 and b['Wallet']+d['incomeRequests']-d['afterWallet']==b['Cost'] and item['AbilityName']=='upgrade_restorative_locket' and 4<=item['slot']<=7:good.append(r)
    if len(good)!=1:reasons.append('unique inventory entity/active slot and reconciled soul deduction missing')
    casts=events('cast-verified');proved=False
    for r in casts:
        d=r['data'];item=d['item'];handle=item['EntityHandle']
        identity=any(e['data'].get('ownedAbility')==handle and e['data'].get('name')=='upgrade_restorative_locket' and e['data'].get('identityResolved') and d['castAt']<=e['time']<=r['time'] for e in events('ability-executed'))
        bought=any(p['data']['item']['EntityHandle']==handle and p['time']<=d['castAt'] for p in good)
        if bought and identity and d.get('castEvent') and item['CooldownEnd']>max(d['cooldownBefore'],d['castAt']):proved=True
    if not proved:reasons.append('same purchased item execution event AND new cooldown missing')
    restores=events('restored')
    if not any(r['data'].get('restored') is True and r['data'].get('aiByte')==r['data'].get('previousAi') and r['data'].get('solo')==r['data'].get('previousSolo') for r in restores):reasons.append('native settings restoration receipt missing or disagrees')
    return {'pass':not reasons,'status':'PASS' if not reasons else 'UNVERIFIED','fixtureResult':result,'reasons':reasons}

if __name__=='__main__':
    parser=argparse.ArgumentParser();parser.add_argument('journal');args=parser.parse_args()
    with open(args.journal,encoding='utf-8') as stream:rows=[json.loads(line) for line in stream if line.strip()]
    result=check(rows);print(json.dumps(result,indent=2));raise SystemExit(0 if result['pass'] else 1)
