import datetime,importlib.util,unittest,json
from unittest.mock import patch
from pathlib import Path

def module(name,file):
 spec=importlib.util.spec_from_file_location(name,Path(__file__).with_name(file));value=importlib.util.module_from_spec(spec);spec.loader.exec_module(value);return value
fresh=module('fresh','steam-reresolution.py');runtime=module('runtime','runtime-run.py')
class Clock:
 def __init__(self):self.now=0
 def clock(self):return self.now
 def sleep(self,n):self.now+=n
OriginalGate=fresh.SteamReResolution
def fast_gate(*a,**kw):
 clock=Clock();return OriginalGate(*a,**kw,clock=clock.clock,sleep=clock.sleep)
fresh.SteamReResolution=fast_gate
class FreshTests(unittest.TestCase):
 def test_first_matching_fresh_round_admits(self):
  gate=fresh.SteamReResolution(lambda:['203.0.113.1'])
  self.assertTrue(gate.admit('203.0.113.1',fresh.utc()));event=gate.events[0]
  self.assertEqual(len(event['answers']),1);self.assertEqual(event['reason'],'admitted by exact allowed-name fresh answer')
  self.assertTrue(all(row['completedUTC'] for row in event['answers']))
 def test_absent_stops(self):self.assertFalse(fresh.SteamReResolution(lambda:['203.0.113.2']).admit('203.0.113.1',fresh.utc()))
 def test_fifth_admission_stops(self):
  gate=fresh.SteamReResolution(lambda:['203.0.113.'+str(i) for i in range(1,6)])
  for i in range(1,5):self.assertTrue(gate.admit('203.0.113.'+str(i),fresh.utc()))
  self.assertFalse(gate.admit('203.0.113.5',fresh.utc()));self.assertEqual(len(gate.admitted),4)
 def test_stale_first_seen_stops_without_resolution(self):
  def bad():raise AssertionError('must not resolve expired request')
  stamp=(datetime.datetime.now(datetime.timezone.utc)-datetime.timedelta(seconds=11)).isoformat()
  self.assertFalse(fresh.SteamReResolution(bad).admit('203.0.113.1',stamp))
 def test_failed_resolution_stops(self):
  def bad():raise OSError('resolver failed')
  self.assertFalse(fresh.SteamReResolution(bad).admit('203.0.113.1',fresh.utc()))
 def test_443_only_and_forbidden_inbound_precedence(self):
  def sample(port=443,local=50001):return dict(udp=[],tcp=[dict(StateCode=5,LocalAddress='192.0.2.1',LocalPort=local,RemoteAddress='203.0.113.1',RemotePort=port)])
  def admit(row):return True
  self.assertFalse(runtime.endpoint_errors(sample(),set(),re_resolution=admit))
  self.assertTrue(runtime.endpoint_errors(sample(27018),set(),re_resolution=admit))
  self.assertTrue(runtime.endpoint_errors(sample(),set(),forbidden={'203.0.113.1'},re_resolution=admit))
  self.assertTrue(runtime.endpoint_errors(sample(local=29000),set(),re_resolution=admit))
class WindowsCacheTests(unittest.TestCase):
 def probe(self,private=True):
  return dict(answers=[dict(index=i,addresses=['203.0.113.2'],records=[dict(address='203.0.113.2',ttl=30)]) for i in range(5)],cache=dict(allowedEntries=[dict(name='api.steampowered.com',address='203.0.113.1',ttl=20)]+([dict(name='private-browsing.example',address='203.0.113.1',ttl=20)] if private else []),nonAllowedNamesMappedIP=0))
 def test_cache_only_exact_api_mapping_is_not_fresh_authority(self):
  gate=fresh.SteamReResolution(probe=lambda *a,**kw:self.probe())
  self.assertFalse(gate.admit('203.0.113.1',fresh.utc()))
  encoded=json.dumps(gate.events);self.assertNotIn('private-browsing.example',encoded);self.assertNotIn('cache',gate.events[0])
 def test_nonallowed_only_denies_and_hides_name(self):
  result=self.probe();result['cache']['allowedEntries']=result['cache']['allowedEntries'][1:]
  gate=fresh.SteamReResolution(probe=lambda *a,**kw:result)
  self.assertFalse(gate.admit('203.0.113.1',fresh.utc()));self.assertNotIn('private-browsing.example',json.dumps(gate.events))
 def test_aia_cache_is_not_443_authority(self):
  result=self.probe(False);result['cache']['allowedEntries'][0]['name']='ca.example'
  gate=fresh.SteamReResolution(probe=lambda *a,**kw:result,allowed_names=['api.steampowered.com','ca.example'])
  self.assertFalse(gate.admit('203.0.113.1',fresh.utc()))
 def test_matching_cache_never_bypasses_missing_fresh_match(self):
  gate=fresh.SteamReResolution(probe=lambda *a,**kw:self.probe())
  self.assertFalse(gate.admit('203.0.113.1',fresh.utc())) # cache alone never admits
 def test_windows_admission_cap(self):
  calls=[]
  def probe(address,**kwargs):
   calls.append(address);return dict(answers=[dict(addresses=[address]) for _ in range(5)],cache={})
  gate=fresh.SteamReResolution(probe=probe)
  for i in range(4):self.assertTrue(gate.admit('203.0.113.'+str(i+1),fresh.utc()))
  self.assertFalse(gate.admit('203.0.113.5',fresh.utc()));self.assertEqual(len(calls),4)
if __name__=='__main__':unittest.main()
