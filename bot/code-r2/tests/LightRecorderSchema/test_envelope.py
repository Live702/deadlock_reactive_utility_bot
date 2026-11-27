"""lr-v1 structural gate only; chain/hash/replay certification belongs to importer."""
import copy, hashlib, json, unittest
from pathlib import Path
from jsonschema import Draft202012Validator
from referencing import Registry, Resource
ROOT=Path(__file__).resolve().parents[2]
PIN='f75179fe903e31fa1ee14998afb3ca6404dc37112d88883b1527bcfac77ee890'
H='a'*64
class EnvelopeTests(unittest.TestCase):
 @classmethod
 def setUpClass(cls):
  cls.contract=json.loads((ROOT/'schemas/lr-v1-codec-v1.contract.json').read_bytes())
  logical=json.loads((ROOT/'schemas/utility-boundary-controller-v1.json').read_text())
  registry=Registry().with_resource('utility-boundary-controller-v1.json',Resource.from_contents(logical,default_specification=__import__('referencing.jsonschema',fromlist=['DRAFT202012']).DRAFT202012))
  cls.schemas={k:json.loads((ROOT/'schemas'/('utility-boundary-lr-'+k+'v1.json')).read_text()) for k in ('','manifest-')}
  for s in cls.schemas.values():Draft202012Validator.check_schema(s)
  cls.validators={k:Draft202012Validator(s,registry=registry) for k,s in cls.schemas.items()}
 def good(self,kind='summary'):
  p=dict(schema='utility-boundary-lr-v1',run='synthetic-only',kind=kind,actor=1,life=1,tick=10,planOrdinal=0,captureSequence=1,profileId=H)
  if kind=='summary':return dict(p,chosenActivity='LanePresence',intentHash=H)
  p.update(baseIdentity=dict(actor=1,life=1,checkpointTick=10,planOrdinal=0,checkpointCaptureSequence=1,checkpointId='1/1/0/1',profileId=H),phase='Plan.End' if kind=='plan' else 'Apply.End',phaseOrdinal=0,phaseSequence=0 if kind=='plan' else 1,previousPhaseSequence=-1 if kind=='plan' else 0,baseHash=None if kind=='plan' else H,logicalHash=H,baseCheckpointHash=H,preStateHash=H,previousCaptureSequence=-1 if kind=='plan' else 1)
  if kind=='plan':p['logical']=json.loads((ROOT/'tests/BoundarySchema/fixtures/constructed-plan.json').read_text())
  else:p['operations']=[dict(op='set',path='/inputs/route',valueType='null',value=None)]
  return p
 def errors(self,p,k=''):return list(self.validators[k].iter_errors(p))
 def test_pin_and_mechanical_field_inventory(self):
  self.assertEqual(PIN,hashlib.sha256((ROOT/'schemas/lr-v1-codec-v1.contract.json').read_bytes()).hexdigest())
  for kind in self.contract['proposedEnvelope']['kinds']:
   p=self.good(kind);branch=next(s for s in self.schemas['']['oneOf'] if s['properties']['kind']['const']==kind)
   self.assertEqual(self.contract['envelopeFields']['common']+self.contract['envelopeFields'][kind+'Extra'],branch['required'])
  for s in self.schemas.values():self.assertEqual(PIN,s['x-contractSHA256'])
 def test_positive_all_kinds(self):
  for kind in ('plan','delta','summary'):self.assertEqual([],self.errors(self.good(kind)),kind)
 def test_missing_or_unknown_field_every_kind(self):
  for kind in ('plan','delta','summary'):
   p=self.good(kind)
   for field in p:
    q=copy.deepcopy(p);del q[field];self.assertTrue(self.errors(q),(kind,field))
   p['surprise']=0;self.assertTrue(self.errors(p))
 def test_numeric_bounds_and_profile(self):
  for field,value in [('actor',0),('life',2**32),('tick',-1),('tick',2**31),('planOrdinal',2**64),('captureSequence',2**63),('actor',True),('profileId','A'*64)]:
   p=self.good();p[field]=value;self.assertTrue(self.errors(p),(field,value))
 def test_phase_shapes(self):
  for kind,field,value in [('plan','baseHash',H),('plan','previousCaptureSequence',0),('plan','phaseSequence',1),('delta','phase','Plan.End'),('delta','phaseSequence',0),('delta','baseHash',None)]:
   p=self.good(kind);p[field]=value;self.assertTrue(self.errors(p),(kind,field))
 def test_set_type_and_remove_exactness(self):
  for value_type,value in [('null',None),('boolean',True),('number',1.2),('string','x'),('array',[]),('object',{})]:
   p=self.good('delta');p['operations']=[dict(op='set',path='/x',valueType=value_type,value=value)];self.assertFalse(self.errors(p))
   p['operations'][0]['valueType']='number' if value_type!='number' else 'string';self.assertTrue(self.errors(p))
  p=self.good('delta');p['operations']=[dict(op='remove',path='/x')];self.assertFalse(self.errors(p));p['operations'][0]['value']=None;self.assertTrue(self.errors(p))
 def test_pointer_grammar_not_fake_array_semantics(self):
  for path,valid in [('/',True),('/a~1b',True),('/~0',True),('/0',True),('',False),('x',False),('/~2',False),('/~',False)]:
   p=self.good('delta');p['operations'][0]['path']=path;self.assertEqual(valid,not self.errors(p),path)
  # /0 may be an object key. Atomic-array traversal requires the base, hence importer ownership.
 def test_manifest_shapes(self):
  p=dict(schema='utility-boundary-lr-manifest-v1',run='synthetic-only',contractSHA256=PIN,complete=True,sealed=True,selector=dict(algorithm='lr-v1-splitmix-offset-0',n=2,seedHex='0'*16),phaseOrder=['Plan.End','Apply.End','ApplyNativeInput.End'],lifetimes=[dict(actor=1,life=1,profileId=H,planCount=1,sampledPhaseCounts=[dict(planOrdinal=0,phaseCount=2)])])
  self.assertFalse(self.errors(p,'manifest-'));self.assertEqual(self.contract['manifest']['required'],self.schemas['manifest-']['required'])
  for field in p:
   q=copy.deepcopy(p);del q[field];self.assertTrue(self.errors(q,'manifest-'),field)
  for path,value in [('sealed',False),('lifetimes',[]),('contractSHA256','b'*64)]:
   q=copy.deepcopy(p);q[path]=value;self.assertTrue(self.errors(q,'manifest-'))
 def test_incomplete_plan_never_passes_envelope(self):
  for field,value in [('complete',False),('missingInputs',['capture lost']),('phase','Apply.End')]:
   p=self.good('plan');p['logical'][field]=value;self.assertTrue(self.errors(p),field)
 def test_operation_limit(self):
  p=self.good('delta');p['operations']*=4097;self.assertTrue(self.errors(p))
if __name__=='__main__':unittest.main()
