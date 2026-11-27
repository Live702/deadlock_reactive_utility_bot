#!/usr/bin/env python3
"""Compile real raw-kernel source mutations only in disposable source copies."""
from concurrent.futures import ThreadPoolExecutor
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import tempfile

ROOT=Path(__file__).resolve().parents[1]
RAW=Path('FirstBot/Model/BoundaryRaw')
MUTATIONS=[
    ('S1',RAW/'RawPlanSelector.cs','internal const string Algorithm=',
     'internal static int Outcome;\n    internal const string Algorithm=', 'selector has mutable outcome/global state'),
    ('S2',RAW/'RawPlanSelector.cs','return ordinal==0||ordinal%(uint)n==(ulong)offset;',
     'return ordinal%(uint)n==(ulong)offset;', 'manifest schedule mismatch'),
    ('S4',RAW/'RawStateDelta.cs','changes.Add(new(start,after[start..at].ToArray()));',
     'if(changes.Count>0)changes.Add(new(start,after[start..at].ToArray()));','reconstructed state hash mismatch'),
    ('S5',RAW/'RawStateDelta.cs','delta.Base!=expectedCheckpoint||delta.PreviousSequence!=expectedPreviousSequence',
     'delta.PreviousSequence!=expectedPreviousSequence','wrong checkpoint identity accepted'),
    ('S6',RAW/'RawCapturePool.cs','if(!Matches(in lease,1)){LeaseViolations++;return false;}',
     'if(!Matches(in lease,1)&&!Matches(in lease,2)){LeaseViolations++;return false;}','queued buffer recycled before serialization'),
    ('S7',RAW/'RawCapturePool.cs','BinaryPrimitives.WriteUInt32LittleEndian(span,BitConverter.SingleToUInt32Bits(value));',
     'BinaryPrimitives.WriteUInt32LittleEndian(span,value==0?0u:BitConverter.SingleToUInt32Bits(value));','negative zero lost'),
    ('S8',RAW/'RawCapturePool.cs','frame.Taps[sequence]=new(sequence,name,reference,kind,x,y,z);',
     'frame.Taps[sequence]=new(0,name,reference,kind,x,y,z);','global tap index missing'),
    ('S10',RAW/'RawSamplingCursor.cs','return sampled&&returned&&checkpoint.Actor==actor',
     'return returned&&checkpoint.Actor==actor','unsampled Plan borrowed earlier same-tick base'),
]


def copy_source(destination):
    def ignore(directory,names):
        return [n for n in names if n in ('bin','obj','__pycache__','.git')]
    for relative in ['FirstBot/Decision','FirstBot/Model','tests/RawBoundaryKernel','config/personas']:
        shutil.copytree(ROOT/relative,destination/relative,ignore=ignore)
    target=destination/'replay/capture-cost-run50-51';target.mkdir(parents=True)
    shutil.copyfile(ROOT/'replay/capture-cost-run50-51/domain-layout.json',target/'domain-layout.json')


def run(directory):
    p=subprocess.run(['/home/{username}/.local/bin/dotnet','run','--project','tests/RawBoundaryKernel/RawBoundaryKernel.csproj','-c','Release'],
                     cwd=directory,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
    with (directory/'result.txt').open('x') as stream:stream.write(p.stdout)
    return p


def main():
    output=ROOT/'replay/capture-cost-run50-51/raw-mutations.json'
    if output.exists():raise FileExistsError(output)
    scratch=Path(tempfile.mkdtemp(prefix='n8-raw-mutations-'))
    pins={str(p.relative_to(ROOT)):hashlib.sha256(p.read_bytes()).hexdigest() for p in
          [*ROOT.joinpath(RAW).glob('*.cs'),*ROOT.joinpath('tests/RawBoundaryKernel').glob('*.cs')]}
    baseline=scratch/'baseline';copy_source(baseline);control=run(baseline)
    if control.returncode or '"verdict":"PASS"' not in control.stdout:
        print(control.stdout);raise RuntimeError('clean baseline did not PASS')
    def mutate(spec):
        name,path,before,after,reason=spec
        destination=scratch/name;copy_source(destination);source=destination/path;text=source.read_text()
        if before not in text:raise ValueError(name+' source anchor absent')
        source.write_text(text.replace(before,after,1))
        result=run(destination)
        killed=result.returncode!=0 and reason in result.stdout and 'build failed' not in result.stdout.lower()
        return dict(id=name,verdict='KILLED' if killed else 'SURVIVED_OR_INFRASTRUCTURE_ERROR',rc=result.returncode,
                    reason=reason,source=str(path),output=str(destination/'result.txt'),tail=result.stdout[-1800:])
    with ThreadPoolExecutor(max_workers=2) as executor:
        results=list(executor.map(mutate,MUTATIONS))
    for name,sha in pins.items():
        assert hashlib.sha256((ROOT/name).read_bytes()).hexdigest()==sha,'review source modified: '+name
    report=dict(scope='kernel mutation controls only; host S3/S9/S11/S12 and native/consumer gates remain unproven',
                baseline=dict(rc=control.returncode,result=control.stdout,output=str(baseline/'result.txt')),
                sourceSHA256=pins,results=results,scratch=str(scratch))
    with output.open('x') as stream:json.dump(report,stream,indent=2);stream.write('\n')
    print(json.dumps(dict(baseline='PASS',results=[dict(id=r['id'],verdict=r['verdict']) for r in results],output=str(output))))
    return 0 if all(r['verdict']=='KILLED' for r in results) else 2


if __name__=='__main__':
    raise SystemExit(main())
