import copy,importlib.util,unittest
from pathlib import Path
spec=importlib.util.spec_from_file_location('select_geometry',Path(__file__).with_name('select-lane-geometry.py'));module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
def fixture():
 fitted=dict(lanes=[dict(lane=lane,kind='ground-lane-centerline',teamAtStart=2,points=[dict(x=lane*2000,y=0,z=0),dict(x=lane*2000,y=3000,z=0)],provenance='synthetic fixture') for lane in (1,4,6)])
 records=[dict(kind='begin',data=dict(map='dl_midtown')),dict(kind='complete',data=dict(queriesFinished=True))]
 for lane in (1,4,6):
  records.append(dict(kind='path',data=dict(lane=lane,complete=True,capacityReached=False,points=[dict(position=copy.deepcopy(p)) for p in fitted['lanes'][(1,4,6).index(lane)]['points']],fromHandle=1,toHandle=2,hull=0,allowPartial=False,simplify=True,routeLength=3000,waypointCount=2,endDistance=0)))
 return fitted,records
class ChoiceTests(unittest.TestCase):
 def test_native_aligned_selected(self):
  fitted,records=fixture();result=module.select(fitted,records);self.assertTrue(all(l['selection']['kind']=='native' for l in result['lanes']))
 def test_misaligned_falls_back(self):
  fitted,records=fixture()
  for record in [r for r in records if r['kind']=='path']:
   for point in record['data']['points']:point['position']['x']+=1000
  result=module.select(fitted,records);self.assertTrue(all(l['selection']['kind']=='fitted' for l in result['lanes']))
 def test_capacity_hit_falls_back(self):
  fitted,records=fixture()
  for record in [r for r in records if r['kind']=='path']:record['data']['capacityReached']=True
  self.assertTrue(all(l['selection']['kind']=='fitted' for l in module.select(fitted,records)['lanes']))
 def test_incomplete_diagnosis_rejected(self):
  fitted,records=fixture()
  with self.assertRaises(ValueError):module.select(fitted,[r for r in records if r['kind']!='complete'])
 def test_partial_route_rejected(self):
  fitted,records=fixture()
  for record in [r for r in records if r['kind']=='path']:record['data']['complete']=False
  self.assertTrue(all(l['selection']['kind']=='fitted' for l in module.select(fitted,records)['lanes']))
if __name__=='__main__':unittest.main()
