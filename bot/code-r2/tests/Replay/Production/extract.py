"""Compile verbatim production static methods; providers contain no scoring glue."""
from pathlib import Path
import re,hashlib,json,argparse
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[2]
parser=argparse.ArgumentParser();parser.add_argument('--review-repin',action='store_true');parser.add_argument('--reason');args=parser.parse_args()
if args.review_repin and not args.reason:raise SystemExit('Explicit review reason required')
# Capture changes are checked as the signed product's exact source erasure.
# The replay subject remains the product; the new producer has its own actual
# host fixture. A policy mutation survives erasure and still fails these pins.
import importlib.util
ERASURE_SHA="8dde238a04633bbaed6370507629853abf1f4c4764483d5c6be7f221aa2babfb"
erasure_path=ROOT/'scripts/check_boundary_erasure.py'
if hashlib.sha256(erasure_path.read_bytes()).hexdigest()!=ERASURE_SHA:raise SystemExit('UNREVIEWED ERASURE TOOL DRIFT')
spec=importlib.util.spec_from_file_location('reviewed_capture_erasure',erasure_path)
erasure=importlib.util.module_from_spec(spec);spec.loader.exec_module(erasure)
CAPTURE_PATHS={'FirstBot/FirstBot.cs','FirstBot/LeashingNativeController.cs','FirstBot/LeashingNativeController.Delegation.cs','FirstBot/LeashingNativeController.HotStove.cs','FirstBot/LeashingNativeController.NativeAim.cs','FirstBot/LeashingNativeController.Structures.cs','FirstBot/Perception/Legacy/LegacyNativeFocusReader.cs'}
def source_text(path):
 text=(ROOT/path).read_text()
 return erasure.erase(text) if path in CAPTURE_PATHS else text

pins=json.loads((HERE/'source-pins.json').read_text())
paths=set(pins['files'])-{'tests/Replay/Production/LegacyHelpers.Generated.cs'}
if args.review_repin:paths={p for p in paths if (ROOT/p).exists()}
paths|={p for p in ['FirstBot/PerceptionRange.cs','FirstBot/LeashingNativeController.MovementReports.cs'] if (ROOT/p).exists()}
paths|={str(p.relative_to(ROOT)) for base in ['FirstBot/Decision','FirstBot/Model','src/Contracts','src/Perception','FirstBot/Perception','FirstBot/Movement'] for p in (ROOT/base).rglob('*.cs') if 'bin' not in p.parts and 'obj' not in p.parts}
paths|={str(p.relative_to(ROOT)) for p in HERE.glob('*.cs') if p.name not in ('Subject.Generated.cs','LegacyHelpers.Generated.cs')}
if args.review_repin:
 pins={'schema':'real-controller-source-pins-v2','reviewReason':args.reason,'files':{path:hashlib.sha256(source_text(path).encode()).hexdigest() for path in sorted(paths)}}
 (HERE/'source-pins.json').write_text(json.dumps(pins,indent=2)+'\n')
for path,expected in pins['files'].items():
 actual=hashlib.sha256(source_text(path).encode()).hexdigest()
 if actual!=expected:raise SystemExit('UNREVIEWED SOURCE HASH DRIFT: '+path)
codec=json.loads((HERE/'capture-codec-pin.json').read_text())
if hashlib.sha256((HERE/'CaptureCodec.Pinned.cs').read_bytes()).hexdigest()!=codec['sha256']:
 raise SystemExit('UNREVIEWED CAPTURE CODEC HASH DRIFT')
parts=[];manifest=[]
def block(path,signature):
 text=source_text(path);start=text.index(signature);opening=text.index('{',start);depth=0
 for m in re.finditer(r'//[^\n]*|/\*[\s\S]*?\*/|@"(?:""|[^"])*"|"(?:\\.|[^"\\])*"|\x27(?:\\.|[^\x27\\])*\x27|[{}]',text[opening:]):
  if m.group()=='{':depth+=1
  elif m.group()=='}':depth-=1
  if depth==0:return text[start:opening+m.end()]
 raise ValueError(signature)
def add(path,signature):
 body=block(path,signature);parts.append(body);manifest.append({'path':path,'signature':signature,'sha256':hashlib.sha256(body.encode()).hexdigest()})
main='FirstBot/LeashingNativeController.cs'
add(main,'private sealed class Actor')
add('FirstBot/LeashingNativeController.MovementReports.cs','private static LegacyRouteContribution CaptureMovementRoute(')
for sig in ['private static void Own(','private static void Plan(','private static void PreparePoints(','private static PositionChoice ChoosePoint(']:add(main,sig)
for line in source_text(main).splitlines():
 if any(sig in line for sig in ['private static Estimate K(','private static Estimate Prior(','private static PositionEstimate OwnPosition(','private static ActivityContext Context(']):parts.append(line.strip())
structure='FirstBot/LeashingNativeController.Structures.cs'
for sig in ['private static void RefreshStructureHazards(','private static StructureDangerTerms ScoreStructurePoint(','private static void AddStructureEscapeProposals(','private static Estimate ScoreStructureResponse(','private static void RecordStructureDamage(']:add(structure,sig)
hot='FirstBot/LeashingNativeController.HotStove.cs'
for sig in ['private static void RefreshHotStove(','private static void AddHotStoveEscapeProposals(','private static void ReactHotStoveFromCopiedPoints(','private static Estimate ScoreHotStoveResponse(','private static void RecordHotStoveDamage(']:add(hot,sig)
position='FirstBot/LeashingNativeController.PositionValue.cs'
add(position,'private static PositionShot[] CurrentPositionShots(')
parts.append(next(l.strip() for l in source_text(position).splitlines() if 'private static bool PositionValueEnabled(' in l))
for sig in ['internal static void InvalidateDelegatedGoal(','internal static void SetDelegatedThreatOverride(']:add('FirstBot/LeashingNativeController.Delegation.cs',sig)
native='FirstBot/LeashingNativeController.NativeAim.cs'
for sig in ['private static void RefreshNativeTarget(','private static void SetNativeEnemy(']:add(native,sig)
# Exact utility prefix of Apply. Stop only at the movement/aim actuator boundary.
body=block(main,'internal static bool Apply(');prefix=body[:body.index('        FiringLease proof=')]
parts.append(prefix+'        throw new InvalidOperationException("Only native-aim utility prefix is supported by this tape");\n    }')
manifest.append({'path':main,'signature':'Apply prefix through native-aim dispatch','sha256':hashlib.sha256(prefix.encode()).hexdigest()})
body=block(native,'private static bool ApplyNativeAim(');prefix=body[:body.index('        if(a.Executor==LeashMovementExecutor.Delegation)')]
parts.append(prefix+'        if(a.Executor==LeashMovementExecutor.Delegation)return ApplyDelegatedMovement(a,pawn,scratch,intent,hotOrderCancelled);\n        _ = hotOrderCancelled; LastIntent=intent; return true;\n    }')
manifest.append({'path':native,'signature':'ApplyNativeAim prefix through real Runner.Tick; actuator tail excluded','sha256':hashlib.sha256(prefix.encode()).hexdigest()})
body=block(native,'internal static void ApplyNativeInput(')
prefix=body[:body.index('        Vector2? world=')]
parts.append(prefix+'    }')
manifest.append({'path':native,'signature':'ApplyNativeInput exact utility prefix through real SetNativeEnemy; composition/actuation suffix excluded','sha256':hashlib.sha256(prefix.encode()).hexdigest()})
delegation='FirstBot/LeashingNativeController.Delegation.cs'
body=block(delegation,'private static bool ApplyDelegatedMovement(')
prefix=body[:body.index('        string request="NONE";')]
parts.append(prefix+'        _ = started; _ = activeRequestBefore; _ = sinceMoveBefore; _ = hotOrderCancelled; _ = scratch; LastDelegationBoundary=new{recentStructureDamage,threatOverride,order,cancelBeforeMove=order.CancelBeforeMove(threatOverride)}; LastIntent=intent; return true;\n    }')
manifest.append({'path':delegation,'signature':'ApplyDelegatedMovement managed goal-state prefix; native actuator tail excluded','sha256':hashlib.sha256(prefix.encode()).hexdigest()})
header='''// GENERATED exact production methods/blocks. Provider stubs are separate.
#nullable enable
#pragma warning disable CS0649, CS0169, CS0414, CS0618
using System.Numerics;
using MetaBot.Perception.Legacy;
using Bot.Contracts;
using EntityKind=MetaBot.Decision.EntityKind;
using NavPath=Bot.Replay.Production.Route;
using System.Diagnostics;
using ActivityKind=MetaBot.Decision.Selection.ActivityKind;
using ActivityContext=MetaBot.Decision.Activities.ActivityContext;
using System.Text.Json;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Scheduling;
using MetaBot.Decision.Trace;
using MetaBot.Decision.Fixtures;
namespace Bot.Replay.Production;
internal static partial class ProductionSubject
{
'''
helperParts=[]
for path in ['FirstBot/Movement/Legacy/LegacyMovementRouteReporter.cs','FirstBot/Perception/Legacy/LegacyNativeFocusReader.cs']:
 source=source_text(path)
 body=source[source.index('namespace '):].split(';',1)[1]
 helperParts.append(body)
 manifest.append({'path':path,'signature':'exact helper declarations; namespace rebound to inert SDK providers','sha256':hashlib.sha256(body.encode()).hexdigest()})
helperHeader=header.split('internal static partial class ProductionSubject')[0]
helpers=helperHeader+''.join(helperParts)
helperFile=HERE/'LegacyHelpers.Generated.cs'
if args.review_repin:helperFile.write_text(helpers)
if not helperFile.exists() or helperFile.read_text()!=helpers:raise SystemExit('UNREVIEWED GENERATED HELPER DRIFT')
generated=header+'\n\n'.join(parts)+'\n}\n'
if args.review_repin:(HERE/'Subject.Generated.cs').write_text(generated)
if (HERE/'Subject.Generated.cs').exists() and (HERE/'Subject.Generated.cs').read_text()!=generated:
 raise SystemExit('UNREVIEWED GENERATED SUBJECT DRIFT; explicit reviewed re-pin required')
(HERE/'Subject.Generated.cs').write_text(generated)
# This is an audit of exact methods actually compiled, not authorization to change them.
(HERE/'extraction-current.json').write_text(json.dumps({'schema':'real-controller-extraction-v1','methods':manifest},indent=2)+'\n')
print('Real controller extraction:',len(manifest),'methods/blocks')
