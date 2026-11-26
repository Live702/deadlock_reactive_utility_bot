"""Prospective v4 denominator eligibility; frozen v3 classifier outputs stay intact."""
import hashlib,json,math
from pathlib import Path

MEASURE_FILES=('check-004.py','check-laning.py','wave_measure_004.py','series_004.py','acceptance_004.py','runtime-run.py','run-headless.sh','native-env.ps1')
def hashes(root):
 return {'scripts/'+name:hashlib.sha256((Path(root)/'scripts'/name).read_bytes()).hexdigest() for name in MEASURE_FILES}

def point(value):
 if not isinstance(value,dict) or any(type(value[k]) not in (int,float) for k in ('x','y','z')):raise ValueError('invalid position')
 p=tuple(float(value[k]) for k in ('x','y','z'))
 if not all(math.isfinite(x) for x in p):raise ValueError('nonfinite position')
 return p

def segment(p,a,b,xy=False):
 delta=tuple(y-x for x,y in zip(a,b));axes=2 if xy else 3
 length2=sum(delta[i]**2 for i in range(axes))
 t=max(0,min(1,sum((p[i]-a[i])*delta[i] for i in range(axes))/length2)) if length2 else 0
 q=tuple(a[i]+t*delta[i] for i in range(3))
 return math.sqrt(sum((p[i]-q[i])**2 for i in range(axes))),t,q

class Eligibility:
 def __init__(self,geometry,reference):
  self.lanes={};self.refs={r['lane']:r for r in reference['lanes']}
  if reference['railRadius']!=100 or not reference.get('excludeInTransitFront'):raise ValueError('v4 requires frozen transit definition')
  for row in geometry['lanes']:
   points=[point(p) for p in row['points']];segments=[];prefix=0
   for a,b in zip(points,points[1:]):
    length=math.dist(a,b);segments.append((a,b,prefix,length));prefix+=length
   self.lanes[row['lane']]=(row['teamAtStart'],segments,prefix)
  self.guardians={};self.chords={}
  for lane,ref in self.refs.items():
   self.chords[lane]=[(point(c['start']),point(c['end'])) for c in ref['railChords']]
   for guardian in ref['guardians']:
    team=guardian['team'];self.guardians[lane,team]=self.actor_projection(lane,team,point(guardian['position']))[0]

 @classmethod
 def load(cls,root):
  root=Path(root)
  return cls(json.loads((root/'config/lane-selected.json').read_text(encoding='utf-8-sig')),json.loads((root/'config/classifier-ground-reference-v3.json').read_text(encoding='utf-8-sig')))

 def project(self,lane,team,p,xy=False):
  start,segments,length=self.lanes[lane];best=None
  for a,b,prefix,size in segments:
   distance,t,q=segment(p,a,b,xy)
   if best is None or distance<best[0]:best=(distance,prefix+t*size,q)
  distance,progress,q=best
  return (progress if team==start else length-progress),distance,q

 def transit(self,lane,p):return any(segment(p,a,b)[0]<=100 for a,b in self.chords[lane])

 def actor_projection(self,lane,team,p):
  original=self.project(lane,team,p)
  return self.project(lane,team,p,True) if self.transit(lane,original[2]) else original

 def decide(self,snapshot,hero,lane):
  """Unknown evidence never justifies removing a second from the denominator."""
  try:
   if hero is None or type(hero.get('assignedLane')) is not int or hero.get('assignedLane')!=lane:return False,{'reason':'actor-or-native-lane-evidence-unavailable'}
   team=hero['team']
   if team not in (2,3):return False,{'reason':'actor-team-evidence-unavailable'}
   guardian=self.guardians[lane,team];bot=self.actor_projection(lane,team,point(hero['position']))[0]
   evidence=dict(ownGuardianProgress=guardian,botProgress=bot)
   if bot>guardian:return False,dict(evidence,reason='bot-beyond-own-guardian')
   troops=snapshot['trooperEntities']
   if not isinstance(troops,list):raise ValueError('trooper evidence unavailable')
   grounded=[];transit=0
   for troop in troops:
    if type(troop['lane']) is not int or type(troop['team']) is not int or type(troop['dormant']) is not bool or type(troop['health']) not in (int,float) or not math.isfinite(troop['health']):raise ValueError('invalid trooper evidence')
    if troop['lane']!=lane or troop['team']!=team or troop['health']<=0 or troop['dormant']:continue
    p=point(troop['position'])
    if self.transit(lane,p):transit+=1;continue
    progress,lateral,_=self.project(lane,team,p)
    if lateral<=500:grounded.append(progress)
   evidence.update(groundedFriendlyCount=len(grounded),friendlyInTransit=transit,friendlyGroundedFront=max(grounded,default=None))
   if any(p>guardian for p in grounded):return False,dict(evidence,reason='grounded-friendly-beyond-own-guardian')
   return True,dict(evidence,reason='waiting-at-or-behind-own-guardian-no-grounded-friendly-beyond')
  except (KeyError,TypeError,ValueError,OverflowError):return False,{'reason':'eligibility-evidence-unavailable-or-invalid'}
