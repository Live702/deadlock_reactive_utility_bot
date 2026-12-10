from pathlib import Path
import hashlib,json,os,platform,subprocess,tarfile,urllib.request,zipfile,shutil
E=Path.cwd()/'2026.11.25-23.58_effort_modern-game-decompilation'
stamp=subprocess.check_output(['date','+%Y.%m.%d-%H.%M.%S'],text=True).strip()
run=E/'analysis'/f'{stamp}-native-pilot';run.mkdir(parents=True)
Path('/tmp/n4-approved-run.json').write_text(json.dumps({'run':str(run),'effort':str(E),'tools':str(Path.home()/'tools')}))
tools=Path.home()/'tools';gh=tools/'ghidra-12.2';jd=tools/'jdk-25'
assert platform.system()=='Linux' and platform.machine()=='x86_64'
assert not gh.exists() and not gh.is_symlink() and not jd.exists() and not jd.is_symlink(), 'Refuse existing installations'
# First-party environment observations recorded before acquisition/use.
envstamp=subprocess.check_output(['date','+%Y.%m.%d-%H.%M'],text=True).strip()
(E/f'{envstamp}_env_ghidra-approved-install.md').write_text(f'''**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{{username}}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** {envstamp}
**Updated:** {envstamp}
**Purpose:** Record scoped first-party Ghidra acquisition and tool locations under USER approval.
**Audience:** n1, n2 and n8.
**PII Exposure:** 0
**Machine Exposure:** 2 (required scrubbed Author path and /home/{username} tool root)

```tags
RM.doc.kind: env
RM.lifecycle.stage: implementation
RM.prov.author: from 2026.11.24-18.25_deadlock-bot-mod-v1_4_codex_servitor_primary-implementor|
RM.prov.grounding: first-party host/path observations; USER install approval relayed by n1
```

Host observed Linux x86_64. Home tools root resolved to `/home/{username}/tools`; absent before this task. Planned isolated tool directories are `/home/{username}/tools/ghidra-12.2` and `/home/{username}/tools/jdk-25`, verified absent before acquisition. They are outside repository and game installations. Python supplied by existing toolchain. Installation receipt and Java version output will record the installed state after checksum validation and extraction. No system profile or package configuration will be changed.
''')
tools.mkdir(exist_ok=True);acq=tools/'n4-acquisition'/stamp;acq.mkdir(parents=True)
meta=json.loads((E/'instruments/official-release-metadata.json').read_text())
receipt={'approval':'USER Sure approve Ghidra; relayed n1 current task','run':str(run),'tools':str(tools),'downloads':[]}
for release,target in zip(meta['releases'],(gh,jd)):
 with urllib.request.urlopen(release['api_url'],timeout=60) as response: fresh=json.load(response)
 (run/(release['tag'].replace('/','_')+'-release.json')).write_text(json.dumps(fresh,indent=2))
 asset=release['assets'][0]; actual=next(x for x in fresh['assets'] if x['name']==asset['name'])
 assert actual['digest']==asset['digest'] and actual['size']==asset['size'], 'Official release metadata changed'
 if target==jd:
  checksum=urllib.request.urlopen(asset['url']+'.sha256.txt',timeout=60).read().decode()
  assert checksum.split()[0]==asset['digest'].split(':')[1]
  (run/'jdk-official-checksum.txt').write_text(checksum)
 else: assert asset['digest'].split(':')[1] in fresh['body']
 dest=acq/asset['name'];h=hashlib.sha256();size=0
 print('Downloading official',asset['name'],flush=True)
 with urllib.request.urlopen(asset['url'],timeout=90) as src,dest.open('xb') as out:
  while block:=src.read(4*1024*1024): out.write(block);h.update(block);size+=len(block)
 digest=h.hexdigest();assert digest==asset['digest'].split(':')[1] and size==asset['size'], 'Checksum/size mismatch; DO NOT UNPACK'
 receipt['downloads'].append(dict(url=asset['url'],release_page=release['release_page'],archive=str(dest),expected_sha256=asset['digest'].split(':')[1],actual_sha256=digest,size=size,install_path=str(target),verified_before_unpack=True))
 (run/'installation-receipt.json').write_text(json.dumps(receipt,indent=2))
 print('Verified SHA256',digest,'before unpack',flush=True)
 if target==gh:
  stage=tools/('ghidra-staging-'+stamp);stage.mkdir()
  with zipfile.ZipFile(dest) as z:
   for info in z.infolist():
    p=Path(info.filename);assert not p.is_absolute() and '..' not in p.parts
    assert (info.external_attr>>16)&0o170000 != 0o120000, 'Unexpected zip symlink'
   z.extractall(stage)
   for info in z.infolist():
    perm=(info.external_attr>>16)&0o777
    if perm:(stage/info.filename).chmod(perm)
  (stage/'ghidra_12.2_PUBLIC').rename(target);stage.rmdir()
 else:
  stage=tools/('jdk-staging-'+stamp);stage.mkdir()
  with tarfile.open(dest) as t:t.extractall(stage,filter='data')
  entries=list(stage.iterdir());assert len(entries)==1 and entries[0].is_dir()
  entries[0].rename(target);stage.rmdir()
print('Install paths',gh,jd,flush=True)
v=subprocess.run([str(jd/'bin/java'),'-version'],capture_output=True,text=True,check=True)
(run/'java-version.txt').write_text(v.stdout+v.stderr)
receipt['java_version']=v.stdout+v.stderr;receipt['completed']=True
(run/'installation-receipt.json').write_text(json.dumps(receipt,indent=2));print(v.stderr,flush=True)
src=Path.cwd()/'bot/server/game/citadel/bin/win64/server.dll'; expected='d45cffb92be550e2e11f75de93dc033df2c723c6870e911e076adec20b483940'
source_hash=hashlib.sha256(src.read_bytes()).hexdigest();assert source_hash==expected
inputs=run/'inputs';inputs.mkdir();copy=inputs/'server.dll';shutil.copyfile(src,copy);copy.chmod(0o444)
assert hashlib.sha256(copy.read_bytes()).hexdigest()==expected
(run/'input-provenance.json').write_text(json.dumps({'source':str(src),'copy':str(copy),'sha256_source_before':source_hash,'sha256_copy':expected,'copied_read_only':True,'source_is_isolated_bot_server':True},indent=2))
print('Verified read-only analysis copy',copy,flush=True)
