"""Read-only pins against the approved e328b4e classifier, never a new classifier definition."""
import hashlib,json,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
FROZEN_PATHS={'config/classifier-ground-reference-v3.json','config/lane-selected.json',*('FirstBot/Model/'+n+'.cs' for n in ['Lanes','ActorGroundReference','WaveFrontDefinition','SnapshotClassifier','WaveEvidence'])}
def capture():
 pins=json.loads((ROOT/'config/classifier-acceptance-pins.json').read_text());rows={}
 if pins['reference']!='e328b4e':raise ValueError('classifier freeze authority changed')
 if set(pins['sha256'])!=FROZEN_PATHS:raise ValueError('classifier freeze pin set incomplete')
 for name,expected in pins['sha256'].items():
  baseline=hashlib.sha256(subprocess.check_output(['git','-C',str(ROOT),'show','e328b4e:'+name])).hexdigest()
  actual=hashlib.sha256((ROOT/name).read_bytes()).hexdigest()
  if baseline!=expected or actual!=expected:raise ValueError('frozen classifier mismatch: '+name)
  rows[name]=actual
 return rows
