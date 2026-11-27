#!/usr/bin/env python3
"""Strict historical evidence extraction. No native imports or reconstructed policy facts."""
from __future__ import annotations
import argparse, base64, bisect, collections, gzip, hashlib, io, json, math, struct
from pathlib import Path

VERSION = "historical-replay-extraction-v1"
RUNS = {43:"bakeoff-a36-6871-retry-2026.11.26-16.18.48",44:"bakeoff-b41-6871-2026.11.26-16.19.36",45:"bakeoff-c42-6871-2026.11.26-16.19.36",46:"bakeoff-e-tower-wave-6871-2026.11.26-16.47.03",47:"run47-6871-2026.11.26-17.03.31",48:"run48-6871-2026.11.26-17.13.01"}
TYPES = {1:"context",2:"begin",3:"candidate",4:"end",5:"shot",6:"damage",7:"death",8:"fault",9:"parameter",10:"terms"}
KINDS = {0:"LanePresence",6:"PressureStructure",4:"RetreatHeal"}
MEASURED_MARKERS = {"N5_TARGET_UTILITY","N5_POSITION_VALUE","N5_ADMITTED_BEARING","N5_TOWER_WAVE_SUPPORT"}

class DecodeError(ValueError): pass

def strict_json(text):
    def bad(value): raise DecodeError("Nonfinite JSON number: " + value)
    def pairs(items):
        result={}
        for k,v in items:
            if k in result:raise DecodeError("Duplicate JSON key: "+k)
            result[k]=v
        return result
    return json.loads(text, parse_constant=bad, object_pairs_hook=pairs)

def sha(path):
    h=hashlib.sha256()
    with Path(path).open("rb") as f:
        for chunk in iter(lambda:f.read(1024*1024),b""):h.update(chunk)
    return h.hexdigest()

def integer(value, name, minimum=0, maximum=(1<<64)-1):
    if type(value) is not int or not minimum<=value<=maximum:raise DecodeError("Invalid "+name)
    return value

def decode_row(raw):
    if len(raw)!=256:raise DecodeError("Row length !=256")
    if struct.unpack_from("<IH",raw)!=(0x354e4454,1):raise DecodeError("Row magic/version")
    if raw[6] not in TYPES or raw[7]!=0 or struct.unpack_from("<I",raw,52)[0]!=1:raise DecodeError("Row type/reserved/feature-schema")
    result={"type":TYPES[raw[6]],"typeCode":raw[6],"reserved":raw[7]}
    for name,fmt,at in [("sequence","Q",8),("decision","Q",16),("belief","Q",24),("tick","I",32),("actor","I",36),("controller","I",40),("life","I",44),("actionEpoch","I",48),("featureSchema","I",52),("elapsedMs","I",60),("target","I",64),("kind","H",68),("candidate","H",70),("total","H",72),("recorded","H",74),("selected","H",76),("reason","H",78),("validMask","I",80),("approximateMask","I",84),("profile","I",116),("timeAnchor","I",120),("flags","I",124)]:result[name]=struct.unpack_from('<'+fmt,raw,at)[0]
    if result['approximateMask']&~result['validMask']:raise DecodeError("Approximate outside validity mask")
    bits={};floats={}
    for name,at in [("gameTime",56),("score",88),("logProbability",92),("goalX",96),("goalY",100),("goalZ",104),("param0",108),("param1",112)]:
        v=struct.unpack_from('<f',raw,at)[0]
        if not math.isfinite(v):raise DecodeError("Nonfinite header "+name)
        floats[name]=v;bits[name]=struct.unpack_from('<I',raw,at)[0]
    result.update(floats);result['headerFloatBits']=bits
    f=struct.unpack_from('<32f',raw,128);result['featureBits']=list(struct.unpack_from('<32I',raw,128));result['features']=[]
    for i,v in enumerate(f):
        known=bool(result['validMask']&(1<<i))
        if known and not math.isfinite(v):raise DecodeError("Nonfinite valid feature")
        result['features'].append(v if known else None)
    result['rawRowBase64']=base64.b64encode(raw).decode('ascii')
    return result

def decode_batch(envelope):
    if envelope.get('schema')!='n5-decision256-v1' or envelope.get('encoding')!='binary256-base64':raise DecodeError("Batch schema/encoding")
    count=integer(envelope.get('rows'),'batch rows',1,64)
    try:raw=base64.b64decode(envelope['payload'],validate=True)
    except (ValueError,TypeError,KeyError) as e:raise DecodeError("Batch base64") from e
    if len(raw)!=count*256:raise DecodeError("Batch byte count")
    for at in range(0,len(raw),256):yield decode_row(raw[at:at+256])

class TraceIntegrity:
    def __init__(self):self.previous=0;self.rows=0;self.gaps=[];self.final=None;self.stats=[]
    def row(self,row):
        if self.final is not None:raise DecodeError("Row after final trace counters")
        n=integer(row['sequence'],'row sequence',1)
        if n<=self.previous:raise DecodeError("Duplicate/backward trace sequence")
        if n!=self.previous+1:self.gaps.append([self.previous+1,n-1])
        self.previous=n;self.rows+=1
    def counters(self,event):
        if 'final' in event and type(event['final']) is not bool:raise DecodeError('Nonboolean final counter flag')
        c=event.get('counters',{})
        for k in ['Attempted','Queued','RowCap','PoolEmpty','QueueRejected','SinkFault']:integer(c.get(k),'counter '+k)
        if c['Queued']>c['Attempted']:raise DecodeError("Queued exceeds attempted")
        self.stats.append(event)
        if event.get('final'):
            if self.final is not None:raise DecodeError("Duplicate final counters")
            self.final=event
    def report(self):
        issues=[];tail=None
        if self.final is None:issues.append('missing final trace counters')
        else:
            c=self.final['counters']
            if self.previous>c['Attempted']:raise DecodeError("Sequence exceeds attempted")
            if self.rows!=c['Queued']:issues.append('decoded rows != final Queued')
            if c['Attempted']-c['Queued']!=sum(c[k] for k in ['RowCap','PoolEmpty','QueueRejected','SinkFault']):issues.append('loss counter arithmetic mismatch')
            if self.previous<c['Attempted']:tail=[self.previous+1,c['Attempted']]
            if c['Attempted']!=c['Queued'] or tail:issues.append('reported trace loss')
        if self.gaps:issues.append('trace sequence gaps')
        return dict(rows=self.rows,lastSequence=self.previous,gaps=self.gaps,tailGap=tail,stats=self.stats,complete=not issues,issues=issues)

def verified_envelope(envelope,limit=32*1024*1024):
    integer(envelope.get('sequence'),'envelope sequence',1)
    encoding=envelope.get('payloadEncoding','utf8')
    if encoding=='utf8':raw=envelope['payload'].encode('utf-8')
    elif encoding=='gzip-base64':
        try:
            compressed=base64.b64decode(envelope['payload'],validate=True)
            with gzip.GzipFile(fileobj=io.BytesIO(compressed)) as f:raw=f.read(limit+1)
        except (OSError,EOFError,ValueError,TypeError) as e:raise DecodeError("Compressed envelope") from e
    else:raise DecodeError("Unsupported envelope encoding")
    if len(raw)>limit:raise DecodeError("Envelope decompression limit")
    if hashlib.sha256(raw).hexdigest()!=envelope.get('sha256'):raise DecodeError("Envelope hash mismatch")
    payload=strict_json(raw.decode('utf-8'))
    if 'sequence' in payload and payload['sequence']!=envelope['sequence']:raise DecodeError("Envelope/payload sequence mismatch")
    return payload

def json_lines(path):
    with Path(path).open(encoding='utf-8') as stream:
        for line_no,line in enumerate(stream,1):
            try:yield line_no,strict_json(line)
            except (ValueError,UnicodeError) as e:raise DecodeError(f"{path}:{line_no}: {e}") from e

def diagnostics(paths):
    for path in paths:
        with path.open(encoding='utf-8',errors='replace') as f:
            for line_no,line in enumerate(f,1):
                at=line.find('N5_')
                if at<0:continue
                marker,space,raw=line[at:].partition(' ')
                if not space or not raw.lstrip().startswith('{'):continue
                try:payload=strict_json(raw)
                except ValueError as e:
                    if marker in MEASURED_MARKERS:raise DecodeError(f"Malformed measured diagnostic {path}:{line_no}:{marker}") from e
                    yield dict(marker=marker,payload=None,parseError=str(e),rawLine=line,coverage='UNCOVERED',source=dict(path=path.name,line=line_no))
                    continue
                yield dict(marker=marker,payload=payload,source=dict(path=path.name,line=line_no))

def source_repository_contains(path):
    for parent in [path,*path.parents]:
        dotgit=parent/'.git'
        if dotgit.is_dir() and (dotgit/'HEAD').is_file():return True
        if dotgit.is_file() and dotgit.read_text().startswith('gitdir:'):return True
    return False

def sink(path):
    path.parent.mkdir(parents=True,exist_ok=True)
    return io.TextIOWrapper(gzip.GzipFile(filename=str(path),mode='xb',compresslevel=1,mtime=0),encoding='utf-8',newline='\n')

def put(stream,value):
    if stream:stream.write(json.dumps(value,ensure_ascii=False,allow_nan=False,separators=(',',':'))+'\n')

def decision_packet(run,end,candidates,targets,ordinal):
    unique={r['candidate']:r for r in candidates};dup=len(unique)!=len(candidates)
    packets=[unique[i] for i in sorted(unique)]
    complete=not dup and len(packets)==end['total']==end['recorded'] and set(unique)==set(range(end['total'])) and all(r['total']==end['total'] for r in packets)
    scored=[r for r in packets if r['flags']&1];maxima=[]
    if scored:
        maximum=max(r['score'] for r in scored);maxima=[r for r in scored if r['score']==maximum]
    keys=[]
    for r in packets:
        name=KINDS.get(r['kind']);receipts=targets.get(name,[]);known=len(receipts)==1 and type(receipts[0].get('chosen')) is int
        keys.append(dict(candidate=r['candidate'],kind=r['kind'],activity=name,target=receipts[0].get('chosen') if known else None,targetCoverage='W' if known else 'UNCOVERED',goal=0,goalCoverage='S: legacy OptionKey goal constant; requires pinned source',evidence=receipts if known else [],candidateHeaderTarget=r['target'],headerTargetScope='selected-focus header, NEVER the losing option target'))
    unique_argmax=complete and len(maxima)==1
    expected=maxima[0]['candidate'] if unique_argmax else None
    return dict(schema=VERSION,key=dict(run=run,actor=end['actor'],life=end['life'],tick=end['tick'],phase='plan-end',ordinal=ordinal,decision=end['decision'],sequence=end['sequence']),recordedEnd=end,activityScorePackets=packets,optionKeys=keys,coverage=dict(fullDynamicInput='UNCOVERED',typedScoreMetadata='UNCOVERED',scorePackets='W' if complete else 'UNCOVERED',optionTargetKeys='W' if keys and all(k['targetCoverage']=='W' for k in keys) else 'UNCOVERED',incumbent='UNCOVERED',narrowSelector=dict(scope='unique maximum recorded activity index ONLY; not typed full-selector/end-to-end replay',covered=unique_argmax,verdict='PASS' if unique_argmax and expected==end['selected'] else 'FAIL' if unique_argmax else 'UNCOVERED',expectedCandidate=expected),prohibited=['inverse scoring','nearest-context policy filling','raw enemy promotion']),duplicateCandidates=dup)

def extract_run(run,prefix,output,events=True,pin=None):
    prefix=Path(prefix);output=Path(output);output.mkdir(parents=True,exist_ok=False)
    paths=[Path(str(prefix)+s) for s in ['-leash-trace.jsonl','-snapshots.jsonl','-perception-audit.jsonl','-manifest.json']]
    diag=sorted(prefix.parent.glob(prefix.name+'*.diagnostics.log')) or [Path(str(prefix)+'-server.log')]
    paths+=diag
    # Hash every input before interpretation; optionally compare the frozen corpus manifest.
    provenance=[]
    for p in paths:
        if not p.is_file() or p.is_symlink():raise DecodeError('Missing/nonordinary source '+str(p))
        h=sha(p);size=p.stat().st_size
        if pin is not None:
            meta=pin.get(str(p.resolve()))
            if meta is None or meta['sha256']!=h or meta['bytes']!=size:raise DecodeError('Corpus pin mismatch '+str(p))
        provenance.append(dict(path=p.name,sha256=h,bytes=size,verifiedAgainstCorpusIndex=pin is not None))
    event_stream=sink(output/'recorded-events.jsonl.gz') if events else None
    try:
        snapshots=collections.defaultdict(set);context_ticks=collections.defaultdict(list);contexts={};positions=collections.defaultdict(set);purpose_any=collections.defaultdict(set);bound={};weapon=set();front=set();bearings=set();tower=set();targets=collections.defaultdict(lambda:collections.defaultdict(list));markers=collections.Counter();diagnostic_count=0;malformed=collections.Counter();envelope_info={}
        for p in paths[1:3]:
            previous=0;gaps=[];n=0
            for line_no,envelope in json_lines(p):
                payload=verified_envelope(envelope);seq=envelope['sequence']
                if seq<=previous:raise DecodeError('Envelope sequence duplicate/backward')
                if seq!=previous+1:gaps.append([previous+1,seq-1])
                previous=seq;n+=1
                put(event_stream,dict(schema=VERSION,event='verified-envelope',channel='snapshot' if p==paths[1] else 'audit',policyInput=False,evidenceClass='W',source=dict(path=p.name,line=line_no),envelope=envelope,decodedPayload=payload))
                if p==paths[1]:
                    tick=round(payload['time']*64)
                    for hero in payload.get('heroes',[]):
                        if hero.get('ownedProbe') and 'health' in hero and 'position' in hero:snapshots[hero['handle']].add(tick)
            envelope_info[p.name]=dict(rows=n,lastSequence=previous,gaps=gaps,allHashesVerified=True)
        for record in diagnostics(diag):
            diagnostic_count+=1;put(event_stream,dict(schema=VERSION,event='diagnostic',policyInput=False,**record));marker=record['marker'];e=record['payload']
            if e is None:malformed[marker]+=1;continue
            if marker not in MEASURED_MARKERS:continue
            markers[marker]+=1
            if marker=='N5_ADMITTED_BEARING':
                for o in e.get('observations',[]):
                    if o.get('setComplete'):bearings.add((e.get('actor'),e.get('life'),o.get('frameTick')))
                continue
            k=(e.get('actor'),e.get('life'),e.get('tick'))
            if marker=='N5_TARGET_UTILITY':targets[k][e.get('activity')].append(e)
            elif marker=='N5_POSITION_VALUE' and e.get('evaluation')=='plan':
                if len(e.get('candidates',[]))==9:positions[k].add(e.get('purpose'))
                purpose_any[e.get('purpose')].add(k)
                if e.get('weaponVDataBound'):
                    weapon.add(k);al=k[:2];bound[al]=min(bound.get(al,e['tick']),e['tick'])
                if e.get('personaMetric',{}).get('frontKnown'):front.add(k)
            elif marker=='N5_TOWER_WAVE_SUPPORT':tower.add(k)
        integrity=TraceIntegrity();ends=set();ids=set();maxd=collections.defaultdict(int);cand_by_tick=collections.defaultdict(set);scored_by_tick=collections.defaultdict(dict);terms=collections.defaultdict(set);pending=collections.defaultdict(list);ordinals=collections.Counter();end_count=0;argmax_pass=argmax_fail=argmax_uncovered=0;duplicate_sets=0
        with sink(output/'decisions.jsonl.gz') as decisions:
            for line_no,event in json_lines(paths[0]):
                if event.get('kind')=='trace-stats':integrity.counters(event);put(event_stream,dict(schema=VERSION,event='trace-counters',payload=event));continue
                if event.get('kind')!='decision-batch':raise DecodeError('Unexpected trace envelope')
                for batch_index,r in enumerate(decode_batch(event)):
                    integrity.row(r);r['source']=dict(path=paths[0].name,line=line_no,batchIndex=batch_index);put(event_stream,dict(schema=VERSION,event='trace-row',row=r))
                    a,l,t=r['actor'],r['life'],r['tick'];k=(a,l,t);dk=(a,l,t,r['decision']);maxd[a]=max(maxd[a],r['decision']);f=r['features']
                    if r['type']=='context':contexts[k]=r['validMask'];context_ticks[a,l].append(t)
                    elif r['type']=='candidate':
                        cand_by_tick[k].add(r['candidate']);pending[dk].append(r)
                        if r['flags']&1:scored_by_tick[k][r['candidate']]=r['score']
                    elif r['type']=='terms' and r['reason']==1410:
                        if f[0] is None:raise DecodeError('Structure response slot missing')
                        terms[k].add(round(f[0]))
                    elif r['type']=='end':
                        end_count+=1;ends.add(k);ids.add((a,r['decision']));ordinals[k]+=1
                        packet=decision_packet(run,r,pending.pop(dk,[]),targets[k],ordinals[k]);put(decisions,packet)
                        verdict=packet['coverage']['narrowSelector']['verdict'];argmax_pass+=verdict=='PASS';argmax_fail+=verdict=='FAIL';argmax_uncovered+=verdict=='UNCOVERED';duplicate_sets+=packet['duplicateCandidates']
        count=lambda s:len(ends.intersection(s))
        counts=dict(threeScores=sum(len(cand_by_tick[k])==3 for k in ends),threeTargetSelections=sum(len(targets[k])==3 for k in ends),context=count(contexts),healthPosition=sum(k in contexts and contexts[k]&0x70003==0x70003 for k in ends),threatNumeric=sum(k in contexts and bool(contexts[k]&(1<<12)) for k in ends),onePurposeNinePositions=count(positions),allThreePurposes=sum(len(positions.get(k,()))==3 for k in ends),weaponBoundReceipt=count(weapon),frontKnownReceipt=count(front),structureThreeResponses=sum(len(terms[k])==3 for k in ends),completeBearingSubset=count(bearings),towerWaveReceipt=count(tower),healthWitness=sum(t in snapshots[a] or t in context_ticks[a,l] for a,l,t in ends),selfPositionWitness=sum(k in positions or t in snapshots[a] or t in context_ticks[a,l] for k in ends for a,l,t in [k]),weaponCacheAfterBound=sum(t>=bound.get((a,l),math.inf) for a,l,t in ends),snapshotOwnHealthPosition=sum(t in snapshots[a] for a,l,t in ends),contextAtMost13TicksOld=0,uniqueMaximumScores=0)
        for purpose in range(3):counts['positionPurpose'+str(purpose)]=count(purpose_any[purpose])
        for a,l,t in ends:
            ticks=context_ticks[a,l];i=bisect.bisect_right(ticks,t)-1
            if i>=0 and t-ticks[i]<=13:counts['contextAtMost13TicksOld']+=1
            sc=scored_by_tick[a,l,t]
            if len(sc)==3 and sum(v==max(sc.values()) for v in sc.values())==1:counts['uniqueMaximumScores']+=1
        missing=0
        if any(maximum>integrity.previous for maximum in maxd.values()):raise DecodeError('Decision prefix exceeds possible trace sequence; refuse unbounded missing-ID expansion')
        with sink(output/'missing-decision-prefix.jsonl.gz') as lost:
            for actor,maximum in sorted(maxd.items()):
                for decision in range(1,maximum+1):
                    if (actor,decision) not in ids:
                        missing+=1;put(lost,dict(schema=VERSION,key=dict(run=run,actor=actor,life=None,tick=None,phase='UNOBSERVED',ordinal=None,decision=decision,sequence=None),coverage='UNCOVERED',reason='missing End within known actor decision prefix; life/tick not imputed'))
        for p,meta in zip(paths,provenance):
            if p.stat().st_size!=meta['bytes'] or sha(p)!=meta['sha256']:raise DecodeError('Input changed during extraction '+str(p))
        if event_stream:event_stream.close();event_stream=None
        summary=dict(schema=VERSION,run=run,prefix=prefix.name,denominatorObservedEnds=len(ends),retainedEndRows=end_count,decisionPrefixLowerBound=sum(maxd.values()),actorCount=len(maxd),observedDecisionIds=len(ids),missingKnownPrefixDecisions=missing,stats=integrity.stats,markers=dict(markers),counts=counts,traceIntegrity=integrity.report(),envelopes=envelope_info,diagnostics=dict(records=diagnostic_count,files=[p.name for p in diag],unparsed=dict(malformed)),selectorIndexOnly=dict(passCount=argmax_pass,failCount=argmax_fail,uncoveredCount=argmax_uncovered,duplicateCandidateSets=duplicate_sets),fullDynamicInputCoverage=0,scope='R identity; S pinned source/config constants; W packet/value witnesses; A preceding-context statistic ONLY, never filled into decisions. Raw enemies/private native state never become policy facts.',inputs=provenance,outputs={p.name:dict(bytes=p.stat().st_size,sha256=sha(p)) for p in output.iterdir() if p.is_file()})
        (output/'coverage.json').write_text(json.dumps(summary,indent=2,allow_nan=False)+'\n');return summary
    finally:
        if event_stream:event_stream.close()

def main():
    p=argparse.ArgumentParser(description=__doc__);g=p.add_mutually_exclusive_group(required=True);g.add_argument('--logs',type=Path);g.add_argument('--corpus',type=Path);p.add_argument('--output',type=Path,required=True);p.add_argument('--runs',type=int,nargs='+',choices=list(RUNS),default=list(RUNS));p.add_argument('--expected-coverage',type=Path);p.add_argument('--no-events',action='store_true');a=p.parse_args()
    output=a.output.resolve()
    if output.exists():p.error('Output must be a NEW directory')
    if source_repository_contains(output):p.error('Derived evidence must stay outside git')
    pins=None;index=None
    if a.corpus:
        index=strict_json((a.corpus/'corpus-index.json').read_text());pins={str((a.corpus/path).resolve()):meta for path,meta in index['files'].items()}
    expected=strict_json(a.expected_coverage.read_text()) if a.expected_coverage else None;output.mkdir(parents=True,exist_ok=False);reports={}
    for run in a.runs:
        prefix=(a.corpus/'raw'/f'run{run}' if a.corpus else a.logs)/RUNS[run]
        report=extract_run(run,prefix,output/f'run{run}',not a.no_events,pins)
        if expected:
            for k in ['denominatorObservedEnds','decisionPrefixLowerBound','actorCount','observedDecisionIds','counts','markers']:
                if report[k]!=expected[str(run)][k]:raise DecodeError(f'Coverage parity mismatch run{run}: {k}')
        reports[str(run)]=report;print(json.dumps(dict(run=run,ends=report['retainedEndRows'],coverageParity='PASS' if expected else 'NOT_CHECKED',selector=report['selectorIndexOnly'],traceComplete=report['traceIntegrity']['complete'])),flush=True)
    (output/'summary.json').write_text(json.dumps(dict(schema=VERSION,runs=reports),indent=2)+'\n')

if __name__=='__main__':main()
