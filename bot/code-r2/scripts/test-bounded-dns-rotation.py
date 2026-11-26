import importlib.util,json,unittest,datetime,threading
from pathlib import Path
s=importlib.util.spec_from_file_location('dns',Path(__file__).with_name('steam-reresolution.py'));dns=importlib.util.module_from_spec(s);s.loader.exec_module(dns)
class Clock:
 def __init__(self):self.now=0
 def clock(self):return self.now
 def sleep(self,n):self.now+=n
class Tests(unittest.TestCase):
 def gate(self,answers,names=(dns.HOST,)):
  self.clock=Clock();self.calls=[];lock=threading.Lock();counts={}
  def probe(address,**kw):
   h=kw['host']
   with lock:i=counts.get(h,0);counts[h]=i+1;self.calls.append((h,i,kw['attempts'],kw['timeout'],self.clock.now))
   result=answers(h,i)
   if isinstance(result,Exception):raise result
   return result
  return dns.SteamReResolution(probe=probe,allowed_names=names,clock=self.clock.clock,sleep=self.clock.sleep)
 def answer(self,h,values):return dict(answers=[dict(requestedName=h,addresses=values)],cache={})
 def test_rotation_161_missing_then_matches(self):
  g=self.gate(lambda h,i:self.answer(h,['23.210.216.138'] if i==0 else ['23.210.216.161']))
  self.assertTrue(g.admit('23.210.216.161',dns.utc()));self.assertEqual(len(self.calls),2);self.assertEqual(self.calls[1][4],2)
 def test_unmatched_all_five_rounds_denied(self):
  g=self.gate(lambda h,i:self.answer(h,['23.210.216.138']));self.assertFalse(g.admit('23.210.216.161',dns.utc()));self.assertEqual(len(self.calls),5);self.assertEqual([x[4] for x in self.calls],[0,2,4,6,8]);self.assertLessEqual(self.clock.now,10)
 def test_fifth_round_match(self):
  g=self.gate(lambda h,i:self.answer(h,['23.210.216.161'] if i==4 else []));self.assertTrue(g.admit('23.210.216.161',dns.utc()));self.assertEqual(len(self.calls),5)
 def test_other_already_allowed_name_can_match(self):
  g=self.gate(lambda h,i:self.answer(h,['203.0.113.1'] if h=='ca.example' else []),[dns.HOST,'ca.example']);self.assertTrue(g.admit('203.0.113.1',dns.utc()));self.assertEqual(set(x[0] for x in self.calls),{dns.HOST,'ca.example'});self.assertTrue(all(x[2]==1 for x in self.calls))
 def test_returned_foreign_name_not_authority(self):
  g=self.gate(lambda h,i:self.answer('private.example',['203.0.113.1']));self.assertFalse(g.admit('203.0.113.1',dns.utc()));self.assertNotIn('private.example',json.dumps(g.events))
 def test_cache_alone_no_longer_authority(self):
  g=self.gate(lambda h,i:dict(answers=[],cache=dict(allowedEntries=[dict(name=h,address='203.0.113.1')])));self.assertFalse(g.admit('203.0.113.1',dns.utc()))
 def test_private_cache_and_exception_never_logged(self):
  g=self.gate(lambda h,i:RuntimeError('private.example'));self.assertFalse(g.admit('203.0.113.1',dns.utc()));self.assertNotIn('private.example',json.dumps(g.events))
 def test_invalid_address_no_resolution(self):
  g=self.gate(lambda h,i:{});self.assertFalse(g.admit('bad',dns.utc()));self.assertEqual(self.calls,[])
 def test_expired_no_resolution(self):
  g=self.gate(lambda h,i:{});old=(datetime.datetime.now(datetime.timezone.utc)-datetime.timedelta(seconds=11)).isoformat();self.assertFalse(g.admit('203.0.113.1',old));self.assertEqual(self.calls,[])
 def test_cap_and_cached_admission(self):
  g=self.gate(lambda h,i:self.answer(h,['203.0.113.'+str(x) for x in range(1,6)]))
  for x in range(1,5):self.assertTrue(g.admit('203.0.113.'+str(x),dns.utc()))
  n=len(self.calls);self.assertTrue(g.admit('203.0.113.1',dns.utc()));self.assertFalse(g.admit('203.0.113.5',dns.utc()));self.assertEqual(len(self.calls),n)
 def test_answer_after_deadline_rejected(self):
  def answer(h,i):self.clock.now=11;return self.answer(h,['203.0.113.1'])
  g=self.gate(answer);self.assertFalse(g.admit('203.0.113.1',dns.utc()))
 def test_probe_failure_can_recover(self):
  g=self.gate(lambda h,i:RuntimeError('secret') if i==0 else self.answer(h,['203.0.113.1']));self.assertTrue(g.admit('203.0.113.1',dns.utc()));self.assertNotIn('secret',json.dumps(g.events))
 def test_ipv6_normalization(self):
  g=self.gate(lambda h,i:self.answer(h,['2001:0db8::1']));self.assertTrue(g.admit('2001:db8::1',dns.utc()))
 def test_endpoint_restrictions_unchanged(self):
  s=importlib.util.spec_from_file_location('oldtests',Path(__file__).with_name('test-steam-reresolution.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m);m.FreshTests('test_443_only_and_forbidden_inbound_precedence').debug()
if __name__=='__main__':unittest.main()
