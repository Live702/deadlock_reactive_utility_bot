import importlib.util
from pathlib import Path
import unittest
spec=importlib.util.spec_from_file_location('runtime',Path(__file__).with_name('runtime-run.py'))
runtime=importlib.util.module_from_spec(spec);spec.loader.exec_module(runtime)
class ProtoEndpoints(unittest.TestCase):
 def check(self,local='127.0.0.1',remote='127.0.0.1',port=27067,enabled=False):
  row=dict(StateCode=5,LocalAddress=local,LocalPort=port,RemoteAddress=remote,RemotePort=50000)
  sample=dict(udp=[],tcp=[row])
  return runtime.endpoint_errors(sample,[],allow_local_demo=enabled)
 def test_regular_policy_still_refuses_loopback_inbound(self):self.assertTrue(self.check())
 def test_proto_allows_exact_loopback_game_connection(self):
  self.assertFalse(self.check(enabled=True));self.assertFalse(self.check(local='::1',remote='::1',enabled=True))
 def test_proto_rejects_lan_remote_or_other_listener(self):
  self.assertTrue(self.check(remote='10.0.0.20',enabled=True))
  self.assertTrue(self.check(port=29000,enabled=True))
 def test_proto_does_not_allow_wildcard_established_address(self):self.assertTrue(self.check(local='0.0.0.0',enabled=True))
if __name__=='__main__':unittest.main()
