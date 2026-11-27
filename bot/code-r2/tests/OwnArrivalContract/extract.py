"""Verify verbatim source slices used by the constructed arrival-boundary diagnosis."""
from pathlib import Path
import hashlib,json,sys
here=Path(__file__).resolve().parent;root=here.parents[1]
pins=json.loads((here/'source-pins.json').read_text())
for path,sha in pins['sources'].items():
 if hashlib.sha256((root/path).read_bytes()).hexdigest()!=sha:raise SystemExit('SOURCE DRIFT: '+path)
source=(root/'FirstBot/LeashingNativeController.NativeAim.cs').read_text()
start=source.index('        Vector3 destination=intent.Stand.HasValue?');end=source.index('        a.ExecutorMs=',start)
prefix=source[start:end]
flag=next(line for line in source.splitlines() if 'private static readonly bool OwnArrivalInhibitEnabled=' in line)
order=(root/'FirstBot/Decision/Motor/NativeMovementOrder.cs').read_text().split('public static class LeashExecutionRules')[0]
# Class-only copy from pinned SDK; path/service value providers remain inert.
sdk=(here/'PinnedNavFollower.cs').read_text()
header='''// GENERATED exact execution prefix; all engine/value providers inert. Not a live adapter.
using System.Numerics;
using System.Diagnostics;
using MetaBot.Decision.Motor;
internal static partial class LegacySubject
{
internal static Vector2 Execute(Actor a,Pawn pawn,Intent intent,bool hotOrderCancelled=false)
{
'''
text=header.replace('internal static Vector2 Execute',flag+'\ninternal static Vector2 Execute')+prefix+'\nreturn a.NativeWorldMove;\n}\n}\n'+order.replace('using System.Numerics;','').replace('namespace MetaBot.Decision.Motor;','namespace MetaBot.Decision.Motor {')+'\n}\n'
if '--materialize' in sys.argv:
 (here/'LegacyPrefix.Generated.cs').write_text(text)
elif (here/'LegacyPrefix.Generated.cs').read_text()!=text:raise SystemExit('GENERATED DRIFT; explicit reviewed extraction required')
print('Verified source/extraction: exact native-aim movement prefix, NativeMovementOrder and pinned SDK follower')
