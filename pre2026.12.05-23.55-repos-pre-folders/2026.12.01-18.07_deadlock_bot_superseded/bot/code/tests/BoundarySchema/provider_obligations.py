#!/usr/bin/env python3
"""Pin provider DTO declarations and refuse unmapped fields; never invent native values."""
import argparse,hashlib,json,re,sys
from pathlib import Path
HERE=Path(__file__).resolve().parent
# Explicit adapter obligations: names are checked against real provider declarations.
FRAME={
 'Schema':'root.schema + reviewed legacy tape adapter','Run':'external pinned run manifest',
 'Actor':'root.actor','Life':'root.life','Tick':'inputs.clocks.nativeTickCount',
 'Phase':'root.phase','Ordinal':'root.ordinal','CurTime':'inputs.clocks.curTime','FrameTime':'inputs.clocks.frameTime',
 'Reset':'explicit lifecycle/preState restoration, never inferred','Complete':'root.complete','MissingInputs':'root.missingInputs',
 'ProfileId':'inputs.profileRef.profileId','Team':'inputs.preState.Team','Lane':'inputs.preState.Lane',
 'Executor':'inputs.preState.Executor','Home':'inputs.preState.Home','Plan':'root.phase discriminator','Apply':'root.phase discriminator',
 'Pawn':'ordered getter taps + inputs.ownPrepared + inputs.ownWeaponBind',
 'Inventory':'ordered producerOnly native-inventory/entity taps, not admitted facts',
 'PlanObservation':'inputs.policyFrame','AimObservation':'inputs.nativeTargetRefresh + inputs.admission:native-aim-utility-target',
 'LanePoints':'inputs.laneGeometry._points','Snaps':'inputs.navSnaps',
 'ConstructedIdentitySnaps':'forbidden for recorded captures; importer must refuse identity snapping',
 'GuardianRange':'actual conditional ordered runtime-guardian-range tap, fail on absent access',
 'Damage':'ordered damage events OR reviewed complete preState/risk checkpoint restoration',
 'Velocity':'actual conditional native-delegation-state velocity; no default on access',
 'NativeSchedule':'actual conditional native-delegation-state schedule; legacy migration only',
 'NativeTaskIndex':'actual conditional native-delegation-state task; legacy migration only'}
OTHER={
 'SnapAnswer':{'Query':'navSnaps[].query','MaximumDistance':'navSnaps[].maxDistance','Hull':'navSnaps[].hull','Result':'navSnaps[].result'},
 'PawnValue':{'Handle':'preState.Handle','Team':'preState.Team','Position':'ordered pawn.Position','Eye':'ordered pawn.EyePosition','Health':'ordered pawn.Health','MaximumHealth':'ordered pawn.GetMaxHealth()', 'Alive':'ordered pawn.IsAlive','PoseKnown':'ordered own-scene-node','Range':'conditional w.m_flRange','BulletDamage':'conditional w.m_flBulletDamage','CycleTime':'conditional w.m_flCycleTime; no fabricated unused answer','Bullets':'conditional w.m_iBullets; no fabricated unused answer'},
 'EntityValue':{'Handle':'per-session identity resolution','Team':'producer-only ordered entity team','Position':'producer-only ordered entity position','Kind':'producer-only category/schema','Valid':'producer-only ordered validity'},
 'DamageValue':{'Applied':'recorded applied own damage/checkpoint','Structure':'recorded damage source category/checkpoint'}}
def declarations(source):
    result={}
    for name,mapping in {'ControllerFrame':FRAME,**OTHER}.items():
        match=re.search(r'public\s+sealed\s+record\s+'+name+r'\s*\(',source)
        if not match:raise ValueError('provider declaration missing: '+name)
        at=match.end();depth=1
        while depth:
            char=source[at];depth+=int(char=='(')-int(char==')');at+=1
        declaration=source[match.start():at];raw=source[match.end():at-1]
        fields=[];start=level=0
        pieces=[]
        for i,char in enumerate(raw):
            if char in '<[(':level+=1
            elif char in '>])':level-=1
            elif char==',' and level==0:pieces.append(raw[start:i]);start=i+1
        pieces.append(raw[start:])
        for piece in pieces:
            field=re.fullmatch(r'\s*(.+?)\s+(\w+)(?:\s*=.*)?\s*',piece)
            if not field:raise ValueError('unsupported provider field: '+piece)
            typ,key=field.groups()
            if key not in mapping:raise ValueError('UNMAPPED provider input: '+name+'.'+key)
            fields.append(dict(name=key,type=typ,obligation=mapping[key]))
        if {f['name'] for f in fields}!=set(mapping):raise ValueError('mapping/provider mismatch: '+name)
        result[name]=dict(declaration=declaration,sha256=hashlib.sha256(declaration.encode()).hexdigest(),fields=fields)
    return dict(schema='provider-input-obligations-v1',records=result,
        scope='Declared provider DTO drift only. Does not prove Actor state/source-read completeness; missing/unused native answers still require real-provider validation.')
def main():
    ap=argparse.ArgumentParser(description=__doc__);ap.add_argument('--providers',type=Path,required=True)
    ap.add_argument('--write',action='store_true',help='explicitly generate a proposed pin for review')
    args=ap.parse_args();pin=HERE/'provider-input-pin.json'
    try:
        actual=declarations(args.providers.read_text())
        if args.write:pin.write_text(json.dumps(actual,indent=2)+'\n')
        elif actual!=json.loads(pin.read_text()):raise ValueError('provider declaration drift; review mapping and regenerate explicitly')
        print('PASS provider obligations' if not args.write else 'WROTE proposed provider pin')
    except (ValueError,OSError) as error:print(str(error),file=sys.stderr);return 2
    return 0
if __name__=='__main__':sys.exit(main())
