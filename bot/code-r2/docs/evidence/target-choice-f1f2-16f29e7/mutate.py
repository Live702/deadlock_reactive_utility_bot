import concurrent.futures,hashlib,io,json,pathlib,re,shutil,subprocess,tarfile,tempfile
p=pathlib.Path(__file__).resolve().parent;r=p.parent/'n4-target-choice-policy'
def git(*a):return subprocess.check_output(['git',*a],cwd=r)
assert not git('status','--porcelain');rev=git('rev-parse','HEAD').decode().strip();data=git('archive','--format=tar',rev);sha=hashlib.sha256(data).hexdigest()
m=json.loads((r/'tests/TargetChoice.Tests/mutations.json').read_text());scratch=pathlib.Path(tempfile.mkdtemp(prefix='mutants-',dir=p));base=scratch/'baseline';base.mkdir()
with tarfile.open(fileobj=io.BytesIO(data)) as t:
 selected=[x for x in t.getmembers() if x.name.startswith(('src/Contracts/','src/Utility/','tests/TargetChoice.Tests/')) or '/' not in x.name and x.name.endswith(('.props','.targets','.json'))]
 t.extractall(base,members=selected,filter='data')
assert not any(base.rglob('.git'))
project='tests/TargetChoice.Tests/TargetChoice.Tests.csproj'
def run(tree):
 b=subprocess.run(['dotnet','build',project,'--nologo','-v:q'],cwd=tree,capture_output=True,text=True)
 if b.returncode:return 'INVALID_BUILD',b.stdout+b.stderr
 z=subprocess.run(['dotnet','test',project,'--no-build','--nologo','-v:q'],cwd=tree,capture_output=True,text=True);out=z.stdout+z.stderr
 n=re.search(r'Total:\s*(\d+)',out)
 if not n or int(n.group(1))!=26:return 'INVALID_EXECUTION',out
 return ('PASS' if z.returncode==0 else 'KILLED' if 'Failed:' in out and 'Passed:' in out else 'INVALID_EXECUTION'),out
v,o=run(base);assert v=='PASS',o
for row in m['mutations']:assert (base/row['file']).read_text().count(row['anchor'])==1,row['id']
def mutate(row):
 tree=scratch/row['id'];shutil.copytree(base,tree,ignore=shutil.ignore_patterns('bin','obj'));target=tree/row['file'];s=target.read_text();target.write_text(s.replace(row['anchor'],row['replace']))
 assert not any(tree.rglob('.git'))
 v,o=run(tree);result=dict(id=row['id'],verdict='SURVIVED' if v=='PASS' else v,output=o);print(result['id'],result['verdict'],flush=True);return result
with concurrent.futures.ThreadPoolExecutor(max_workers=4) as e:rows=list(e.map(mutate,m['mutations']))
assert not git('status','--porcelain') and git('rev-parse','HEAD').decode().strip()==rev and hashlib.sha256(git('archive','--format=tar',rev)).hexdigest()==sha
report=dict(schema='mm-v1',sourceRevision=rev,sourceArchiveSHA256=sha,baseline='PASS',baselineTests=26,sourceStayedClean=True,sourceRevisionUnchanged=True,scope='Pure Utility/Contracts/test project closure extracted from pinned full git archive; no SDK or host mutation; disposable compiled copies only',mutations=rows,scratch=str(scratch),verdict='PASS' if all(x['verdict']=='KILLED' for x in rows) else 'FAIL')
(p/'mutations.json').write_text(json.dumps(report,indent=2)+'\n')
assert report['verdict']=='PASS'
