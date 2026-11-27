"""Read-only profile verification plus explicitly released isolated bundle install."""
import copy,hashlib,importlib.util,json,re,shutil,subprocess
from pathlib import Path
PROJECT=Path('/mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1')
PLUGIN='game/bin/win64/managed/plugins/'
GENERATED={'game/bin/win64/configs/AdminPlugin/AdminPlugin.jsonc','game/bin/win64/configs/content_hashes.json','game/bin/win64/configs/penalties/penalties.jsonc','game/bin/win64/configs/permissions/generated/AdminPlugin.jsonc','game/bin/win64/configs/permissions/generated/FirstBot.jsonc','game/bin/win64/configs/permissions/generated/deadworks.jsonc','game/bin/win64/configs/permissions/overrides.jsonc','game/bin/win64/configs/permissions/players.jsonc','game/bin/win64/configs/permissions/roles.jsonc','game/citadel/cfg/boot.vcfg'}
SMOKE_BUNDLE={'FirstBot.dll','FirstBot.deps.json','FirstBot.runtimeconfig.json'}
BUNDLE={'FirstBot.dll','FirstBot.deps.json','FirstBot.runtimeconfig.json','Bot.Contracts.dll','Bot.Host.dll','Bot.Perception.dll','Microsoft.Extensions.DependencyInjection.dll','Microsoft.Extensions.DependencyInjection.Abstractions.dll'}
def sha(path):
 with Path(path).open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def read(path):return json.loads(Path(path).read_text(encoding='utf-8-sig'))
def root_guard(plan):
 version=str(plan['runtime']['build']);root=Path(plan['runtime']['root']).resolve()
 if not re.fullmatch('[0-9]+',version) or (root!=PROJECT/('bot-'+version) and not (root==PROJECT/'bot' and version=='6875' and plan.get('fixedSwap'))):raise ValueError('Wrong settled runtime root')
 if Path(plan['runtime']['executable']).resolve()!=root/'server/game/bin/win64/deadworks.exe':raise ValueError('Wrong exact executable')
 return root

def source_guard(plan):
 source=Path(plan['source']['root'])
 if subprocess.check_output(['git','-C',str(source),'rev-parse','HEAD'],text=True).strip()!=plan['source']['commit']:raise ValueError('Source commit drift')
 if subprocess.check_output(['git','-C',str(source),'status','--porcelain'],text=True).strip():raise ValueError('Source worktree dirty')
 if sha(source/'FirstBot/bin/Release/net10.0/FirstBot.dll')!=plan['source']['pluginSHA256']:raise ValueError('Source DLL drift')
 for name,wanted in plan['source']['configSHA256'].items():
  if sha(source/name)!=wanted:raise ValueError('Run48 configuration drift: '+name)
 if plan.get('bundle'):
  wanted=SMOKE_BUNDLE if plan['role']=='smoke' else BUNDLE
  if set(plan['bundle']['files'])!=wanted:raise ValueError('Incomplete L4 resolver bundle')
  for name,fact in plan['bundle']['files'].items():
   file=Path(plan['bundle']['root'])/name
   if sha(file)!=fact['sha256'] or file.stat().st_size!=fact['bytes']:raise ValueError('Frozen bundle drift: '+name)
  if plan['role']=='post-landing':
   deps=read(Path(plan['bundle']['root'])/'FirstBot.deps.json')['libraries']
   for name in ('Microsoft.Extensions.DependencyInjection','Microsoft.Extensions.DependencyInjection.Abstractions'):
    if name+'/10.0.0' not in deps:raise ValueError('DI10.0.0 dependency pin missing')
  if plan['bundle']['files']['FirstBot.dll']['sha256']!=plan['source']['pluginSHA256']:raise ValueError('Selected product/source DLL mismatch')

def stage_guard(plan,installed=False,prospective=False):
 if plan.get('skipStagingWalk'):return dict(status='USER_ORDER_STAGING_WALK_SKIPPED',authority='USER 01:5x no unneeded checks',serverWrites=False)
 root=root_guard(plan);source_guard(plan);stage=plan['staging']
 if sha(stage['receipt'])!=stage['receiptSHA256']:raise ValueError('Staging receipt drift')
 if sha(stage['filePreflight'])!=stage['filePreflightSHA256']:raise ValueError('Staging verifier drift')
 spec=importlib.util.spec_from_file_location('settled_files',stage['filePreflight']);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
 pins_root=Path(stage['filePreflight']).parent if plan.get('fixedSwap') else root/'prep'
 if sha(pins_root/'staging-pins.json')!=stage['pinManifestSHA256']:raise ValueError('Staging pins drift')
 pins=m.read_pins()
 if plan.get('fixedSwap'):
  from fixed_swap_profile import validate_active_swap
  validate_active_swap(plan)
  pins=copy.deepcopy(pins);pins.update(runtimeRoot=str(root),executable=str(root/'server/game/bin/win64/deadworks.exe'),executableWindows=plan['runtime']['executableWindows'])
 adjusted=copy.deepcopy(pins)
 selected=plan.get('bundle') if installed or prospective else plan.get('priorBundle')
 if selected:
  for name,fact in selected['files'].items():
   relative=PLUGIN+name;adjusted['files'][relative]={'bytes':fact['bytes'],'sha256':fact['sha256']}
   if relative not in adjusted['hashOnEveryPreflight']:adjusted['hashOnEveryPreflight'].append(relative)
 observed=m.collect(root,pins if prospective else adjusted)
 # Native-generated stores are presence-only: never open, copy or hash them.
 observed['inventoryErrors']=[e for e in observed['inventoryErrors'] if not(e.startswith('extra:') and e[6:] in GENERATED)]
 if plan['role']=='smoke' and not plan.get('bundle') and sha(root/'server'/PLUGIN/'FirstBot.dll')!=plan['source']['pluginSHA256']:raise ValueError('Smoke product is not installed')
 if prospective:
  m.validate(observed,pins) # Cannot hide any unrelated drift in the future-state projection.

  # Dry-run only: validate the exact reviewed future plugin state without
  # replacing the smoke DLL or creating any file in the server copy.
  observed=copy.deepcopy(observed)
  for name,fact in plan['bundle']['files'].items():observed['files'][PLUGIN+name]={'bytes':fact['bytes'],'sha256':fact['sha256']}
  observed['inventoryErrors']=[]
  m.validate(observed,adjusted)
 else:m.validate(observed,adjusted)
 versions=observed['versions'];expected=str(plan['runtime']['build'])
 if any(versions[s].get(k)!=expected for s in ('live','isolated') for k in ('ClientVersion','ServerVersion')):raise ValueError('Live/isolated settled version mismatch')
 return dict(status='PROSPECTIVE_BUNDLE_GUARD_PASS_NOT_INSTALLED' if prospective else 'ACTUAL_FILE_GUARD_PASS',versions=versions,files=len(observed['files']),serverWrites=False)

def install_bundle(plan,backup):
 """Called ONLY inside the lease after the fresh exact firewall/slot guard."""
 if not plan.get('bundle'):return
 if plan.get('skipLaunchRehash') and plan.get('stagedSignedBundleAlreadyInstalled'):return # signed e613ce1 bundle already staged; USER says no re-hash/re-install
 backup=Path(backup);root=root_guard(plan)
 if plan.get('skipLaunchRehash'):
  backup.mkdir(exist_ok=False)
  (backup/'added-files.json').write_text(__import__('json').dumps([name for name in plan['bundle']['files'] if not(root/'server'/PLUGIN/name).exists()]))
  for name in plan['bundle']['files']:
   target=root/'server'/PLUGIN/name
   if target.exists():shutil.copy2(target,backup/name)
   shutil.copy2(Path(plan['bundle']['root'])/name,target)
  return # reviewed capsule copied, no game-file rehash
 stage_guard(plan,installed=False)
 if all((root/'server'/PLUGIN/name).is_file() and sha(root/'server'/PLUGIN/name)==fact['sha256'] for name,fact in plan['bundle']['files'].items()):
  stage_guard(plan,installed=True);return
 if not backup.resolve().is_relative_to((root/'prep').resolve()):raise ValueError('Backup outside isolated prep')
 backup.mkdir(exist_ok=False);installed=[]
 try:
  for name,fact in plan['bundle']['files'].items():
   target=root/'server'/PLUGIN/name;source=Path(plan['bundle']['root'])/name
   existed=target.exists()
   if existed:shutil.copy2(target,backup/name)
   incoming=backup/(name+'.incoming');shutil.copyfile(source,incoming)
   if sha(incoming)!=fact['sha256']:raise ValueError('Incoming bundle hash mismatch')
   target.parent.mkdir(parents=True,exist_ok=True);incoming.replace(target);installed.append((target,existed))
  stage_guard(plan,installed=True)
 except BaseException:
  for target,existed in reversed(installed):
   if existed:shutil.copy2(backup/target.name,target)
   else:target.unlink()
  raise


def configure_kinematic_capture(plan, env):
 """Own-movement 1x six-seat tests use the existing unsampled worker path."""
 full=(plan.get('hostTimescale')==1 and plan.get('fixture',{}).get('actors')==6
       and plan.get('executors',{}).get('2')=='ours')
 if full:env['N5_EVIDENCE_PRIORITY']='0'
 return full
