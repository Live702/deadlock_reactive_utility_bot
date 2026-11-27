"""Recover critical console chunks; missing/conflicting parts stay UNCOVERED."""
import argparse,base64,json
from pathlib import Path

def recover(lines):
    groups={};errors=[];legacy=[]
    for line in lines:
        if 'N5_PRIORITY_CHUNK ' in line:
            try:v=json.loads(line.split('N5_PRIORITY_CHUNK ',1)[1]);identity=v['id'];part=v['part'];total=v['parts'];data=v['base64']
            except (ValueError,KeyError):errors.append('invalid chunk JSON');continue
            if not isinstance(identity,int) or not isinstance(part,int) or not isinstance(total,int) or not 0<=part<total<=100000 or not isinstance(data,str):errors.append('invalid chunk shape');continue
            group=groups.setdefault(identity,{'total':total,'parts':{},'bad':False})
            if group['total']!=total or part in group['parts'] and group['parts'][part]!=data:group['bad']=True
            group['parts'][part]=data
        elif 'N5_PRIORITY_FALLBACK ' in line:
            try:v=json.loads(line.split('N5_PRIORITY_FALLBACK ',1)[1])
            except ValueError:errors.append('truncated legacy fallback');continue
            if v.get('chunked'):
                identity=v.get('id');total=v.get('parts')
                if type(identity) is not int or type(total) is not int or not 0<total<=100000:errors.append('invalid chunk overview');continue
                group=groups.setdefault(identity,{'total':total,'parts':{},'bad':False})
                if group['total']!=total:group['bad']=True
            elif isinstance(v.get('line'),str):legacy.append(v)
    records=list(legacy)
    for identity,group in sorted(groups.items()):
        if group['bad'] or set(group['parts'])!=set(range(group['total'])):errors.append(f'{identity}: missing/conflicting chunk');continue
        try:
            raw=base64.b64decode(''.join(group['parts'][i] for i in range(group['total'])),validate=True);value=json.loads(raw)
            if not isinstance(value.get('line'),str) or not isinstance(value.get('journal'),str):raise ValueError('missing envelope')
        except (ValueError,KeyError):errors.append(f'{identity}: invalid encoded envelope');continue
        records.append(value)
    return {'status':'RECOVERED' if not errors else 'UNCOVERED','records':records,'errors':errors}

if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('log',type=Path);p.add_argument('output',type=Path);a=p.parse_args()
    with a.log.open(errors='replace') as f:result=recover(f)
    with a.output.open('x') as f:json.dump(result,f,indent=2)
    raise SystemExit(0 if result['status']=='RECOVERED' else 2)
