import ast,ipaddress,unittest
from pathlib import Path
source=Path(__file__).resolve().parents[2]/'scripts/runtime-settled.py';tree=ast.parse(source.read_text());g={'ipaddress':ipaddress};exec(compile(ast.Module(body=[n for n in tree.body if isinstance(n,ast.FunctionDef) and n.name in ('loopback_address','endpoint_errors')],type_ignores=[]),str(source),'exec'),g)
class Join(unittest.TestCase):
 def sample(self,local,remote,port=27067,remoteport=54000,state=5):return {'udp':[],'tcp':[dict(LocalAddress=local,LocalPort=port,RemoteAddress=remote,RemotePort=remoteport,StateCode=state)]}
 def test_loopback_joins_and_listeners(self):
  for address in ('127.0.0.1','::1','::ffff:127.0.0.1'):
   self.assertEqual(g['endpoint_errors'](self.sample(address,address),[],allow_local_demo=True),[])
   self.assertEqual(g['endpoint_errors'](self.sample(address,'::',state=2),[],allow_local_demo=True),[])
 def test_nonlocal_inbound_remains_refused(self):self.assertTrue(g['endpoint_errors'](self.sample('127.0.0.1','10.0.0.9'),[],allow_local_demo=True))
 def test_actual_run80_unknown_outbound_remains_refused(self):self.assertTrue(g['endpoint_errors'](self.sample('10.0.0.3','23.196.229.152',53664,443),[],allow_local_demo=True))
 def test_disabled_join_scope_does_not_admit_inbound(self):self.assertTrue(g['endpoint_errors'](self.sample('127.0.0.1','127.0.0.1'),[],allow_local_demo=False))
if __name__=='__main__':unittest.main()
