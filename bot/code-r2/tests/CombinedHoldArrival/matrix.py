"""Run semantic faults on isolated commit archives; errors never count as kills."""
import argparse, hashlib, io, json, os, shutil, subprocess, tarfile
from pathlib import Path

p=argparse.ArgumentParser()
p.add_argument('--scratch-root',required=True)
p.add_argument('--dotnet',default=os.environ.get('DOTNET') or shutil.which('dotnet') or os.path.expanduser('~/.local/bin/dotnet'))
p.add_argument('--ids',default='')
p.add_argument('--suite',choices=['seam','w1'],default='seam')
a=p.parse_args()
root=Path(__file__).resolve().parents[2]
scratch=Path(a.scratch_root).resolve()
if not scratch.is_relative_to(root.parents[1]/'_scratch'):
    raise SystemExit('REFUSED: scratch must be inside the project _scratch directory')
if scratch.exists():raise SystemExit('REFUSED: use a new scratch directory')
if subprocess.check_output(['git','status','--porcelain'],cwd=root,text=True).strip():
    raise SystemExit('REFUSED: source must be committed and clean')
head=subprocess.check_output(['git','rev-parse','HEAD'],cwd=root,text=True).strip()
archive=subprocess.check_output(['git','archive',head,'FirstBot','src/Contracts','tests/CombinedHoldArrival','tests/CombinedHoldIntentWitness'],cwd=root)
archive_hash=hashlib.sha256(archive).hexdigest()
scratch.mkdir(parents=True)
(scratch/'source.tar').write_bytes(archive)
rows=json.loads((root/'tests/CombinedHoldArrival/mutations.json').read_text()) if a.suite=='seam' else json.loads((root/'tests/CombinedHoldIntentWitness/mutations.json').read_text())['rows']
if a.suite=='w1':
    rows=[dict(id=row['id'],edits=[dict(path=e['file'],anchor=e['anchor'],replace=e['replace']) for e in row['edits']]) for row in rows]
if a.ids:
    selected=set(a.ids.split(','))
    if not selected <= {row['id'] for row in rows}:raise SystemExit('unknown mutation ID')
    rows=[row for row in rows if row['id'] in selected]
results=[]
def execute(identity,edits):
    tree=scratch/identity;tree.mkdir()
    with tarfile.open(fileobj=io.BytesIO(archive)) as t:t.extractall(tree,filter='data')
    if any(tree.rglob('.git')):raise RuntimeError('archive contains repository metadata')
    for edit in edits:
        path=tree/edit['path'];text=path.read_text()
        if text.count(edit['anchor'])!=1:raise RuntimeError('anchor is not unique: '+edit['path'])
        path.write_text(text.replace(edit['anchor'],edit['replace'],1))
    project=tree/'tests/CombinedHoldArrival'
    subject=project if a.suite=='seam' else tree/'tests/CombinedHoldIntentWitness'
    name='CombinedHoldArrival' if a.suite=='seam' else 'CombinedHoldIntentWitness'
    env=os.environ.copy();env['TMPDIR']=str(scratch)
    regen=subprocess.run(['python3',str(project/'extract.py'),'--review-repin','--reason','disposable combined seam '+identity],capture_output=True,text=True,env=env)
    if regen.returncode:raise RuntimeError(regen.stdout+regen.stderr)
    build=subprocess.run([a.dotnet,'build',str(subject/(name+'.csproj')),'-c','Release','--nologo'],capture_output=True,text=True,env=env)
    (scratch/(identity+'-build.log')).write_text(build.stdout+build.stderr)
    if build.returncode:raise RuntimeError('invalid build; see persisted build log')
    runs=[]
    for hold,arrival,w1 in ([(False,False,False),(True,False,False),(False,True,False),(True,True,False)] if a.suite=='seam' else [(True,True,False),(True,True,True)]):
        env.update(N5_HOLD_DELIVERY=str(int(hold)),N5_OWN_ARRIVAL_INHIBIT=str(int(arrival)),N5_HOLD_RETASK_W1=str(int(w1)))
        run=subprocess.run([a.dotnet,str(subject/('bin/Release/net10.0/'+name+'.dll'))],capture_output=True,text=True,env=env)
        try:report=json.loads(run.stdout)
        except ValueError:raise RuntimeError('invalid execution, no verdict: '+run.stdout+run.stderr)
        if (run.returncode,report.get('verdict')) not in [(0,'PASS'),(1,'KILLED'),(1,'DIVERGED')]:
            raise RuntimeError('invalid execution verdict: '+str(report))
        if report.get('verdict')=='DIVERGED' and not report.get('failures'):raise RuntimeError('missing behavioral differences')
        runs.append(dict(hold=hold,arrival=arrival,w1=w1,exit=run.returncode,report=report))
    return runs
control=execute('baseline',[])
if any(r['exit'] for r in control):raise SystemExit('BASELINE FAIL: '+json.dumps(control))
for row in rows:
    result=dict(id=row['id'],verdict='ERROR')
    try:
        runs=execute(row['id'],row['edits'])
        result.update(runs=runs,verdict='KILLED' if any(r['exit']==1 for r in runs) else 'SURVIVED')
    except Exception as error:result['error']=str(error)
    results.append(result);print(row['id'],result['verdict'],flush=True)
clean=not subprocess.check_output(['git','status','--porcelain'],cwd=root,text=True).strip()
same_revision=subprocess.check_output(['git','rev-parse','HEAD'],cwd=root,text=True).strip()==head
same_archive=hashlib.sha256(subprocess.check_output(['git','archive',head,'FirstBot','src/Contracts','tests/CombinedHoldArrival','tests/CombinedHoldIntentWitness'],cwd=root)).hexdigest()==archive_hash
report=dict(suite=a.suite,sourceRevision=head,archiveSHA256=archive_hash,sourceStayedClean=clean,sourceRevisionUnchanged=same_revision,archiveUnchanged=same_archive,baseline=control,results=results,
    verdict='PASS' if clean and same_revision and same_archive and all(r['verdict']=='KILLED' for r in results) else 'FAIL',scope='isolated production actuator extraction; no native or physical movement proof')
(scratch/'results.json').write_text(json.dumps(report,indent=2)+'\n')
print('EVIDENCE',scratch,flush=True)
raise SystemExit(0 if report['verdict']=='PASS' else 1)
