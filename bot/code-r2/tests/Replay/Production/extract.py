"""Compile verbatim production static methods; providers contain no scoring glue."""
from pathlib import Path
import re,hashlib,json,argparse
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[2]
parser=argparse.ArgumentParser();parser.add_argument('--review-repin',action='store_true');parser.add_argument('--reason');args=parser.parse_args()
if args.review_repin and not args.reason:raise SystemExit('Explicit review reason required')
pins=json.loads((HERE/'source-pins.json').read_text())
paths=set(pins['files'])|{'FirstBot/LeashingNativeController.CommonUtility.cs','FirstBot/Perception/Legacy/LegacyPerceptionFacade.cs','FirstBot/Perception/Legacy/LegacyNativeFocusReader.cs'}
paths|={str(p.relative_to(ROOT)) for p in (ROOT/'src').rglob('*.cs') if 'obj' not in p.parts and 'bin' not in p.parts}
paths|={str(p.relative_to(ROOT)) for base in ['FirstBot/Decision','FirstBot/Model'] for p in (ROOT/base).rglob('*.cs')}
paths|={str(p.relative_to(ROOT)) for p in HERE.glob('*.cs') if p.name!='Subject.Generated.cs'}
paths.add(str(Path(__file__).resolve().relative_to(ROOT)))
paths|={str(p.relative_to(ROOT)) for p in (ROOT/'tests/Replay').glob('*.cs')}
if args.review_repin:
 pins={'schema':'real-controller-source-pins-v2','reviewReason':args.reason,'files':{path:hashlib.sha256((ROOT/path).read_bytes()).hexdigest() for path in sorted(paths)}}
 (HERE/'source-pins.json').write_text(json.dumps(pins,indent=2)+'\n')
for path,expected in pins['files'].items():
 actual=hashlib.sha256((ROOT/path).read_bytes()).hexdigest()
 if actual!=expected:raise SystemExit('UNREVIEWED SOURCE HASH DRIFT: '+path)
parts=[];manifest=[]
def block(path,signature):
 text=(ROOT/path).read_text();start=text.index(signature);opening=text.index('{',start);depth=0
 for m in re.finditer(r'//[^\n]*|/\*[\s\S]*?\*/|@"(?:""|[^"])*"|"(?:\\.|[^"\\])*"|\x27(?:\\.|[^\x27\\])*\x27|[{}]',text[opening:]):
  if m.group()=='{':depth+=1
  elif m.group()=='}':depth-=1
  if depth==0:return text[start:opening+m.end()]
 raise ValueError(signature)
def add(path,signature):
 body=block(path,signature);parts.append(body);manifest.append({'path':path,'signature':signature,'sha256':hashlib.sha256(body.encode()).hexdigest()})
main='FirstBot/LeashingNativeController.cs'
add(main,'private sealed class Actor')
for sig in ['private static void Own(','private static void Plan(','private static void PreparePoints(','private static PositionChoice ChoosePoint(']:add(main,sig)
for line in (ROOT/main).read_text().splitlines():
 if any(sig in line for sig in ['private static Estimate K(','private static Estimate Prior(','private static PositionEstimate OwnPosition(','private static ActivityContext Context(']):parts.append(line.strip())
structure='FirstBot/LeashingNativeController.Structures.cs'
for sig in ['private static void RefreshStructureHazards(','private static StructureDangerTerms ScoreStructurePoint(','private static void AddStructureEscapeProposals(','private static Estimate ScoreStructureResponse(','private static void RecordStructureDamage(']:add(structure,sig)
hot='FirstBot/LeashingNativeController.HotStove.cs'
for sig in ['private static void RefreshHotStove(','private static void AddHotStoveEscapeProposals(','private static void ReactHotStoveFromCopiedPoints(','private static Estimate ScoreHotStoveResponse(','private static void RecordHotStoveDamage(']:add(hot,sig)
position='FirstBot/LeashingNativeController.PositionValue.cs'
add(position,'private static PositionShot[] CurrentPositionShots(')
parts.append(next(l.strip() for l in (ROOT/position).read_text().splitlines() if 'private static bool PositionValueEnabled(' in l))
# Exact common Utility class members, replacing the intentionally removed backend-private branch.
common='FirstBot/LeashingNativeController.CommonUtility.cs'
body=block(common,'internal static partial class LeashingNativeController')
members=body[body.index('{')+1:body.rindex('}')];parts.append(members)
manifest.append({'path':common,'signature':'verbatim common utility class members','sha256':hashlib.sha256(members.encode()).hexdigest()})
focus='FirstBot/Perception/Legacy/LegacyNativeFocusReader.cs'
parts.append(next(line for line in (ROOT/focus).read_text().splitlines() if 'internal readonly record struct NativeFocusContext(' in line))
add(focus,'internal sealed class LegacyNativeFocusReader')
native='FirstBot/LeashingNativeController.NativeAim.cs'
for sig in ['private static void RefreshNativeTarget(','private static void SetNativeEnemy(']:add(native,sig)
# Exact utility prefix of Apply. Stop only at the movement/aim actuator boundary.
body=block(main,'internal static bool Apply(');prefix=body[:body.index('        FiringLease proof=')]
parts.append(prefix+'        throw new InvalidOperationException("Only native-aim utility prefix is supported by this tape");\n    }')
manifest.append({'path':main,'signature':'Apply prefix through native-aim dispatch','sha256':hashlib.sha256(prefix.encode()).hexdigest()})
body=block(native,'private static bool ApplyNativeAim(');prefix=body[:body.index('        if(a.Executor==LeashMovementExecutor.Delegation)')]
parts.append(prefix+'        _ = hotOrderCancelled; LastIntent=intent; if(OwnArrivalActuatorEvidence.Enabled&&a.Executor==LeashMovementExecutor.Ours)RunOwnArrivalActuator(a,pawn,intent,hotOrderCancelled); return true;\n    }')
manifest.append({'path':native,'signature':'ApplyNativeAim prefix through real Runner.Tick; actuator tail excluded','sha256':hashlib.sha256(prefix.encode()).hexdigest()})
# Exact actuator suffix on the SAME Actor after the production utility Tick.
# Its native reads/request services are inert and explicit, never a utility oracle.
source=(ROOT/native).read_text();start=source.index('        Vector3 destination=intent.Stand.HasValue?');end=source.index('        a.ExecutorMs=',start)
actuator=source[start:end]
parts.append(next(line for line in source.splitlines() if 'private static readonly bool OwnArrivalInhibitEnabled=' in line))
parts.append('private static void RunOwnArrivalActuator(Actor a,CCitadelPlayerPawn pawn,in LeashCommand intent,bool hotOrderCancelled)\n{\nvar before=OwnArrivalActuatorEvidence.Before();\n'+actuator+'\nOwnArrivalActuatorEvidence.Record(a.Handle,a.Life,GlobalVars.TickCount,a.NativeWorldMove,a.NeedsJump,OwnArrivalInhibitEnabled,before);\n}')
manifest.append({'path':native,'signature':'exact own-actuator movement suffix through NativeWorldMove; same Actor, inert route-unavailable and request services','sha256':hashlib.sha256(actuator.encode()).hexdigest()})
header='''// GENERATED exact production methods/blocks. Provider stubs are separate.
#nullable enable
#pragma warning disable CS0649, CS0169, CS0414
using System.Numerics;
using Stopwatch=System.Diagnostics.Stopwatch;
using System.Text.Json;
using Bot.Contracts;
using EntityKind=MetaBot.Decision.EntityKind;
using Bot.Utility;
using MetaBot.Perception.Legacy;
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
generated=header+'\n\n'.join(parts)+'\n}\n'
if args.review_repin:(HERE/'Subject.Generated.cs').write_text(generated)
if (HERE/'Subject.Generated.cs').exists() and (HERE/'Subject.Generated.cs').read_text()!=generated:
 raise SystemExit('UNREVIEWED GENERATED SUBJECT DRIFT; explicit reviewed re-pin required')
(HERE/'Subject.Generated.cs').write_text(generated)
# This is an audit of exact methods actually compiled, not authorization to change them.
(HERE/'extraction-current.json').write_text(json.dumps({'schema':'real-controller-extraction-v1','methods':manifest},indent=2)+'\n')
print('Real controller extraction:',len(manifest),'methods/blocks')
