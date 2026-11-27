#!/usr/bin/env python3
"""mm-v1 controls in disposable git archives ONLY. Source must remain clean."""
import argparse,hashlib,json,pathlib,re,shutil,subprocess,tarfile,tempfile

def main():
    ap=argparse.ArgumentParser();ap.add_argument('--dotnet',required=True);ap.add_argument('--output',type=pathlib.Path,required=True)
    ap.add_argument('--matrix',default='tests/TowerTrade.Tests/mutation-matrix.json')
    ap.add_argument('--minimum-tests',type=int,default=38)
    ap.add_argument('--scratch-root',type=pathlib.Path,help='existing writable directory for disposable archives')
    a=ap.parse_args();root=pathlib.Path(__file__).resolve().parents[2]
    def status():return subprocess.check_output(['git','status','--porcelain'],cwd=root,text=True)
    if status():raise SystemExit('REFUSE dirty review tree: commit checkpoint first')
    matrix=json.loads((root/a.matrix).read_text());revision=subprocess.check_output(['git','rev-parse','HEAD'],cwd=root,text=True).strip()
    for row in matrix['mutations']:
        if (root/row['file']).read_text().count(row['anchor'])!=1:raise RuntimeError('Nonunique mutation anchor: '+row['id'])
    work=pathlib.Path(tempfile.mkdtemp(prefix='n6-tower-mm-',dir=a.scratch_root));archive=work/'source.tar';base=work/'baseline';base.mkdir()
    subprocess.run(['git','archive','--format=tar','-o',str(archive),revision],cwd=root,check=True)
    archive_hash=hashlib.sha256(archive.read_bytes()).hexdigest()
    with tarfile.open(archive) as tar:tar.extractall(base,filter='data')
    def refuse_git(tree):
        if any(tree.rglob('.git')):raise RuntimeError('REFUSE mutation in any tree containing .git')
    refuse_git(base)
    project='tests/TowerTrade.Tests/TowerTrade.Tests.csproj'
    def run(tree):
        built=subprocess.run([a.dotnet,'build',project,'--nologo','-v:q'],cwd=tree,text=True,capture_output=True)
        if built.returncode:return 'INVALID_BUILD',built.stdout+built.stderr
        tests=subprocess.run([a.dotnet,'test',project,'--no-build','--nologo','-v:q'],cwd=tree,text=True,capture_output=True)
        out=tests.stdout+tests.stderr
        summary=re.search(r'Total:\s*(\d+)',out)
        if not summary or int(summary.group(1))<a.minimum_tests:return 'INVALID_EXECUTION',out
        if tests.returncode==0:return 'PASS',out
        return ('KILLED' if 'Failed:' in out and 'Passed:' in out else 'INVALID_EXECUTION'),out
    rows=[]
    try:
        verdict,output=run(base)
        if verdict!='PASS':raise RuntimeError('Baseline failed: '+output)
        for row in matrix['mutations']:
            tree=work/row['id'];shutil.copytree(base,tree,ignore=shutil.ignore_patterns('bin','obj','__pycache__'));refuse_git(tree)
            target=tree/row['file'];source=target.read_text()
            if source.count(row['anchor'])!=1:raise RuntimeError('Nonunique mutation anchor: '+row['id'])
            target.write_text(source.replace(row['anchor'],row['replace']))
            verdict,out=run(tree);record=dict(id=row['id'],verdict='SURVIVED' if verdict=='PASS' else verdict,output=out)
            rows.append(record);print(row['id'],record['verdict'],flush=True)
        report=dict(schema='mm-v1',sourceRevision=revision,baseline='PASS',sourceStayedClean=not bool(status()),
            sourceArchiveSHA256=archive_hash,sourceRevisionUnchanged=subprocess.check_output(['git','rev-parse','HEAD'],cwd=root,text=True).strip()==revision,
            scope=matrix['scope'],mutations=rows,verdict='PASS' if all(x['verdict']=='KILLED' for x in rows) else 'FAIL',scratch=str(work))
        a.output.write_text(json.dumps(report,indent=2)+'\n')
        if report['verdict']!='PASS':raise SystemExit(1)
    finally:
        same_revision=subprocess.check_output(['git','rev-parse','HEAD'],cwd=root,text=True).strip()==revision
        current_archive=subprocess.check_output(['git','archive','--format=tar',revision],cwd=root)
        if status() or not same_revision or hashlib.sha256(current_archive).hexdigest()!=archive_hash:raise RuntimeError('Review tree changed during disposable matrix run')
if __name__=='__main__':main()
