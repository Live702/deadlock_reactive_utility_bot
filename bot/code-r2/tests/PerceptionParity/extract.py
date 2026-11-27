from pathlib import Path
import json,hashlib,re,argparse
here=Path(__file__).resolve().parent;root=here.parents[1]
p=argparse.ArgumentParser();p.add_argument('--review-repin',action='store_true');p.add_argument('--reason');a=p.parse_args()
if a.review_repin and not a.reason:raise SystemExit('Reason required')
def block(text,signature):
 start=text.index(signature);opening=text.index('{',start);depth=0
 for token in re.finditer(r'//[^\n]*|/\*[\s\S]*?\*/|@"(?:""|[^"])*"|"(?:\\.|[^"\\])*"|[{}]',text[opening:]):
  if token.group()=='{':depth+=1
  elif token.group()=='}':depth-=1
  if depth==0:return text[start:opening+token.end()]
 raise ValueError(signature)
legacy=json.loads((here/'legacy-pins.json').read_text());old={}
for path,item in legacy['files'].items():
 data=(here/item['file']).read_bytes();assert hashlib.sha256(data).hexdigest()==item['sha256'],path;old[path]=data.decode()
paths={str(x.relative_to(root)) for folder in ['FirstBot/Decision','FirstBot/Model','src/Contracts','src/Perception'] for x in (root/folder).rglob('*.cs') if 'bin' not in x.parts and 'obj' not in x.parts}
paths|={'FirstBot/LeashingNativeController.cs','FirstBot/LeashFiringAuthority.cs','FirstBot/PerceptionRange.cs','FirstBot/ApprovedGroundMovement.cs'}
paths|={str(x.relative_to(root)) for x in here.glob('*.cs') if x.name!='Subject.Generated.cs'}
pin=here/'source-pins.json'
if a.review_repin:pin.write_text(json.dumps({'reason':a.reason,'files':{path:hashlib.sha256((root/path).read_bytes()).hexdigest() for path in sorted(paths)}},indent=2)+'\n')
expected=json.loads(pin.read_text())
for path,sha in expected['files'].items():
 if hashlib.sha256((root/path).read_bytes()).hexdigest()!=sha:raise SystemExit('UNREVIEWED SOURCE HASH DRIFT: '+path)
chunks=[]
for ns,path,text in [('LegacyStep3','FirstBot/LeashFiringAuthority.cs',old['FirstBot/LeashFiringAuthority.cs']),('CurrentStep3','FirstBot/LeashFiringAuthority.cs',(root/'FirstBot/LeashFiringAuthority.cs').read_text())]:
 chunks.append('namespace '+ns+' {\n'+text+'\n}\n')
for path in ['FirstBot/Decision/Motor/NativeMovementOrder.cs','FirstBot/Decision/Activities/LeashTargetProducer.cs']:
 text=old[path].replace('namespace MetaBot.Decision.Motor;','').replace('namespace MetaBot.Decision.Activities;','')
 text=text.replace('using MetaBot.Decision.Motor;','')
 chunks.append('namespace LegacyStep4 {\nusing MetaBot.Decision;\nusing MetaBot.Decision.Motor;\nusing MetaBot.Decision.Activities;\n'+text+'\n}\n')
team=old['FirstBot/TeamKnowledge.cs']
chunks.append('internal static partial class TeamKnowledge {\n'+block(team,'private static void BeginBudget(')+'\n'+block(team,'internal static bool SpendFiringTrace(').replace('internal static bool SpendFiringTrace(', 'private static bool SpendFiringTraceCore(',1)+'\n}\n')
# G04 is an exact diagnostic-only block, after the firing permit; never a decision gate.
for ns,text in [('LegacyDiagnostic',old['FirstBot/LeashingNativeController.cs']),('CurrentDiagnostic',(root/'FirstBot/LeashingNativeController.cs').read_text())]:
 start=text.index('        bool proposed=false;');end=text.index('        if(proposed||intent.FireRequested)',start)
 code=text[start:end]
 alias='using LeashExecutionRules=LegacyStep4.LeashExecutionRules;\n' if ns=='LegacyDiagnostic' else ''
 chunks.append('namespace '+ns+' {\nusing MetaBot.Decision.Selection;\nusing MetaBot.Decision.Motor;\n'+alias+'internal static class Subject {internal static bool Proposal(DiagnosticActor a,DeadworksManaged.Api.CCitadelPlayerPawn pawn,FiringLease proof) {\n'+code+'return proposed;\n}}}\n')
out='// Exact archived policy bodies; namespace/import wrappers and a budget-entry recorder are explicit test adapters.\n#nullable enable\nglobal using DeadworksManaged.Api;\n'+''.join(chunks)
generated=here/'Subject.Generated.cs'
if a.review_repin:generated.write_text(out)
if not generated.exists() or generated.read_text()!=out:raise SystemExit('UNREVIEWED GENERATED SUBJECT DRIFT')
print('Pinned legacy/current authorities and legacy range/producer extracted exactly')
