"""Compile pinned actual recorder hook methods as a constructed producer fixture.
The primary replay still compiles actual original source, including real mutants.
Only hook method names and transport/root scaffolding change in this test clone.
"""
from pathlib import Path
import re,json,hashlib
here=Path(__file__).resolve().parent;src=here/'PinnedRecorder';pins=json.loads((src/'pins.json').read_text())
texts={}
for name,sha in pins['files'].items():
 raw=(src/(name+'.source')).read_bytes();assert hashlib.sha256(raw).hexdigest()==sha
 texts[name]=raw.decode()
erasure_file=src/'check_boundary_erasure.py.source'
assert hashlib.sha256(erasure_file.read_bytes()).hexdigest()==pins['erasureScriptSHA256']
namespace={'__name__':'replay_pinned_erasure'}
exec(compile(erasure_file.read_text(),str(erasure_file),'exec'),namespace)
for name,expected in pins['erasedBaselineSHA256'].items():
 assert hashlib.sha256(namespace['erase'](texts[name]).encode()).hexdigest()==expected, 'Hook erasure not baseline: '+name
def block(name,signature):
 text=texts[name];start=text.index(signature);opening=text.index('{',start);depth=0
 for m in re.finditer(r'//[^\n]*|/\*[\s\S]*?\*/|@"(?:""|[^"])*"|"(?:\\.|[^"\\])*"|\x27(?:\\.|[^\x27\\])*\x27|[{}]',text[opening:]):
  if m.group()=='{':depth+=1
  elif m.group()=='}':depth-=1
  if depth==0:return text[start:opening+m.end()]
 raise ValueError(signature)
names=['Own','Plan','PreparePoints','ChoosePoint','OwnPosition','RefreshStructureHazards','ScoreStructurePoint','ScoreStructureRoute','AddStructureEscapeProposals','ScoreStructureResponse','RefreshHotStove','AddHotStoveEscapeProposals','ReactHotStoveFromCopiedPoints','ScoreHotStoveResponse','CurrentPositionShots','CapturePrimarySchema']
parts=[]
for name,signatures in {
 'LeashingNativeController.cs':['private static void Own(','private static void Plan(','private static void PreparePoints(','private static PositionChoice ChoosePoint('],
 'LeashingNativeController.Structures.cs':['private static void RefreshStructureHazards(','private static StructureDangerTerms ScoreStructurePoint(','private static float ScoreStructureRoute(','private static void AddStructureEscapeProposals(','private static Estimate ScoreStructureResponse('],
 'LeashingNativeController.HotStove.cs':['private static void RefreshHotStove(','private static void AddHotStoveEscapeProposals(','private static void ReactHotStoveFromCopiedPoints(','private static Estimate ScoreHotStoveResponse('],
 'LeashingNativeController.PositionValue.cs':['private static PositionShot[] CurrentPositionShots('],
 'LeashingNativeController.Capture.cs':['private static T CapturePrimarySchema<T>(']}.items():
 for sig in signatures:parts.append(block(name,sig))
parts.append(next(line.strip() for line in texts['LeashingNativeController.cs'].splitlines() if 'private static PositionEstimate OwnPosition(' in line))
text='\n\n'.join(parts)
# Remove transport/state-export scaffolding, keeping the actual identity taps.
text=re.sub(r'/\* CAPTURE_ONLY_BEGIN \*/(.*?)/\* CAPTURE_ONLY_END \*/',lambda m:'!' if m.group(1)=='!' else '',text,flags=re.S)
text='\n'.join(line for line in text.splitlines() if '// CAPTURE_ONLY' not in line)
for name in names:text=re.sub(r'(?<![.\w])'+name+r'\b','Hook'+name,text)
header=(here/'Subject.Generated.cs').read_text().split('internal static partial class ProductionSubject')[0]
generated=header+'internal static partial class ProductionSubject\n{\n'+text+'\n}\n'
p=here/'HookSubject.Generated.cs'
if p.exists() and p.read_text()!=generated:raise SystemExit('UNREVIEWED HOOK SUBJECT DRIFT')
p.write_text(generated);print('Pinned actual-hook producer methods:',len(parts))
