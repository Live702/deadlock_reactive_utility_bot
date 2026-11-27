"""Mutation runners must re-exec in an isolated source copy, leaving review trees clean."""
from pathlib import Path
import sys,os,json,subprocess,tempfile,shutil,hashlib

def require_disposable(script):
    root=Path(script).resolve().parents[2]
    marker=root/'.mutation-sandbox.json'
    if os.environ.get('BOT_MUTATION_SANDBOX')==str(root):
        if (root/'.git').exists() or not marker.is_file():raise SystemExit('Refusing mutation: not a disposable tree')
        provenance=json.loads(marker.read_text())
        if provenance['source']==str(root):raise SystemExit('Refusing mutation in source review tree')
        return
    before=subprocess.check_output(['git','status','--porcelain'],cwd=root)
    if before.strip():raise SystemExit('Refusing mutation: commit/review source worktree must be clean first')
    if '--output' not in sys.argv:raise SystemExit('Explicit --output outside the source tree is required')
    output=Path(sys.argv[sys.argv.index('--output')+1]).resolve()
    if output.is_relative_to(root):raise SystemExit('Mutation output must stay outside source review tree')
    revision=subprocess.check_output(['git','rev-parse','HEAD'],cwd=root,text=True).strip()
    scratch=Path(tempfile.mkdtemp(prefix='bot-disposable-mutations-'))/'source';scratch.mkdir()
    for part in ['FirstBot','src','config','tests']:
        if (root/part).exists():shutil.copytree(root/part,scratch/part,ignore=shutil.ignore_patterns('bin','obj','__pycache__','.git'))
    for pattern in ['*.props','*.targets','NuGet.Config','nuget.config','global.json']:
        for item in root.glob(pattern):shutil.copy2(item,scratch/item.name)
    hashes={str(f.relative_to(root)):hashlib.sha256(f.read_bytes()).hexdigest() for part in ['FirstBot','src'] for f in (root/part).rglob('*') if f.is_file() and 'bin' not in f.parts and 'obj' not in f.parts}
    (scratch/'.mutation-sandbox.json').write_text(json.dumps({'source':str(root),'revision':revision,'productionHashes':hashes},indent=2)+'\n')
    env=dict(os.environ,BOT_MUTATION_SANDBOX=str(scratch));print('Disposable mutation source: '+str(scratch)+' (review '+revision+')',flush=True)
    result=subprocess.run([sys.executable,str(scratch/Path(script).resolve().relative_to(root)),*sys.argv[1:]],cwd=scratch,env=env)
    after=subprocess.check_output(['git','status','--porcelain'],cwd=root)
    changed=[name for name,expected in hashes.items() if hashlib.sha256((root/name).read_bytes()).hexdigest()!=expected]
    if after!=before or changed:raise SystemExit('REVIEW TREE CHANGED DURING SCRATCH RUN: '+str(changed))
    print('Review tree remained CLEAN and production byte-identical: '+revision,flush=True)
    raise SystemExit(result.returncode)
