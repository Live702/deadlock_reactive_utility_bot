import datetime,importlib.util,unittest
from pathlib import Path

def module(name,file):
 spec=importlib.util.spec_from_file_location(name,Path(__file__).with_name(file));value=importlib.util.module_from_spec(spec);spec.loader.exec_module(value);return value
fresh=module('fresh','steam-reresolution.py');runtime=module('runtime','runtime-run.py')
class FreshTests(unittest.TestCase):
 def test_present_admits_five_answers_with_unavailable_ttl(self):
  gate=fresh.SteamReResolution(lambda:['203.0.113.1'])
  self.assertTrue(gate.admit('203.0.113.1',fresh.utc()));event=gate.events[0]
  self.assertEqual(len(event['answers']),5);self.assertEqual(event['reason'],'admitted by re-resolution')
  self.assertTrue(all(row['ttl'] is None and row['completedUTC'] for row in event['answers']))
 def test_absent_stops(self):self.assertFalse(fresh.SteamReResolution(lambda:['203.0.113.2']).admit('203.0.113.1',fresh.utc()))
 def test_fifth_admission_stops(self):
  gate=fresh.SteamReResolution(lambda:['203.0.113.'+str(i) for i in range(1,6)])
  for i in range(1,5):self.assertTrue(gate.admit('203.0.113.'+str(i),fresh.utc()))
  self.assertFalse(gate.admit('203.0.113.5',fresh.utc()));self.assertEqual(len(gate.admitted),4)
 def test_stale_first_seen_stops_without_resolution(self):
  def bad():raise AssertionError('must not resolve expired request')
  stamp=(datetime.datetime.now(datetime.timezone.utc)-datetime.timedelta(seconds=3)).isoformat()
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
if __name__=='__main__':unittest.main()
