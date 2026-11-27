"""Launch hold: a HOLD file stops a launch, checked by the launcher itself.

n2 2026.11.27-13.32 (run 91 hold breach): stopping the queue workers did not stop a
launcher already past its last wait. The launcher therefore checks for a hold
(a) before any swap or install and (b) immediately before it creates the server
process. A hold is the PRESENCE of either file:

  <attempt folder>/HOLD.json          holds this attempt (beside plan.json)
  <project>/_scratch/n5-HOLD.json     holds every n5 launch

Release is by renaming the file (e.g. HOLD-released-<stamp>.json), never by
editing it, so the record survives. The residual window is the time between the
final check and process creation inside the same Python statement sequence.
"""
from pathlib import Path

class HoldActive(RuntimeError):
    """A hold file was present at a launch check; nothing past this point ran."""

def hold_files(plan_path,project):
    return [Path(plan_path).resolve().parent/'HOLD.json',Path(project)/'_scratch'/'n5-HOLD.json']

def active_holds(plan_path,project):
    return [str(p) for p in hold_files(plan_path,project) if p.exists()]

def require_no_hold(plan_path,project,where):
    held=active_holds(plan_path,project)
    if held:raise HoldActive('HELD at '+where+': hold file present '+', '.join(held)+'; no launch')
