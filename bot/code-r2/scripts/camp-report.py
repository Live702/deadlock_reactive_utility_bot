"""Detached marker reader. Counts diagnostics; never certifies native survival/coverage."""
import argparse,json,math
from pathlib import Path

def report(lines):
    snapshots=[];events=[];issues=[]
    for index,line in enumerate(lines,1):
        for marker,rows in [('N5_SIDE_CAMP ',snapshots),('N5_CAMP_EVENT ',events)]:
            at=line.find(marker)
            if at<0:continue
            try:
                value=json.loads(line[at+len(marker):]);assert isinstance(value,dict)
                assert isinstance(value.get('actor'),int) and isinstance(value.get('life'),int)
                rows.append(value)
            except (ValueError,AssertionError):issues.append(dict(line=index,reason='malformed camp receipt'))
    starts=[e for e in events if e.get('kind')=='B9-start-applied-damage']
    unknown=[e for e in events if e.get('kind')=='B9-start-unknown-roster']+[e for e in starts if e.get('estimateSupported') is not True or e.get('safetySnapshotFresh') is not True]
    unsafe=[e for e in starts if e.get('estimateSupported') is True and isinstance(e.get('finishSurplus'),(int,float)) and math.isfinite(e['finishSurplus']) and e['finishSurplus']<0]
    active=[s for s in snapshots if s.get('activeCamp') is True]
    breaches=[s for s in active if not s.get('complete') or s.get('surplus') is None or s.get('surplus',0)<0]
    return dict(schema='camp-prep-report-v1',snapshotCount=len(snapshots),completeSnapshotCount=sum(s.get('complete') is True for s in snapshots),finiteSafetySnapshotCount=sum(s.get('surplus') is not None for s in snapshots),
        startsObservedLowerBound=len(starts),unsafeStartCandidates=unsafe,unsupportedStartCandidates=unknown,activeBreachSnapshots=breaches,
        fatalNeutralCandidates=[e for e in events if e.get('kind')=='B8-fatal-damage-candidate' and e.get('seenNeutral') is True],
        unresolvedFatalCandidates=[e for e in events if e.get('kind')=='B8-fatal-damage-candidate' and e.get('seenNeutral') is not True],
        issues=issues,verdict='NOT_EVALUATED',scope='snapshots are not starts; all-dead observations are not native camp-clear/reward credit; fatal damage requires same-life death join; cancel is not outward motion; worker loss/event coverage/model calibration/native actions unknown without full run evidence; zero exposure never pass')
def main():
    p=argparse.ArgumentParser();p.add_argument('journal');p.add_argument('--output',required=True);a=p.parse_args()
    with open(a.output,'x') as out:json.dump(report(Path(a.journal).read_text().splitlines()),out,indent=2,allow_nan=False)
if __name__=='__main__':main()
