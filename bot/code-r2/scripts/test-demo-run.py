import copy,importlib.util,unittest,ast
from pathlib import Path
from unittest.mock import patch
spec=importlib.util.spec_from_file_location('demo',Path(__file__).with_name('demo-run.py'));demo=importlib.util.module_from_spec(spec);spec.loader.exec_module(demo)

def tcp(remote='127.0.0.1',port=27067,state=5):
 return dict(LocalAddress='127.0.0.1',LocalPort=port,RemoteAddress=remote,RemotePort=50000,StateCode=state)
class Demo(unittest.TestCase):
 def test_only_tcp_loopback_game_port_allowed_and_logged(self):
  for address in ['127.0.0.1','::1']:
   sample=dict(tcp=[tcp(address)],udp=[])
   self.assertFalse(demo.endpoint_errors(sample,set(),listener_ports={27067}));self.assertEqual(len(sample['demoLoopbackConnections']),1)
 def test_other_inbound_fails(self):
  for row in [tcp('192.0.2.1'),tcp('::ffff:127.0.0.1'),tcp(port=29000),tcp(port=12345)]:
   sample=dict(tcp=[row],udp=[]);self.assertTrue(demo.endpoint_errors(sample,set(),listener_ports={27067,29000,12345}))
 def test_offlist_and_unexpected_listener_still_fail(self):
  for row in [dict(tcp('192.0.2.1',50000),RemotePort=443),dict(tcp(port=9999,state=2),LocalAddress='0.0.0.0')]:
   self.assertTrue(demo.endpoint_errors(dict(tcp=[row],udp=[]),set()))
 def test_normal_outbound_allowance_retained(self):
  row=dict(tcp('192.0.2.1',50000),RemotePort=443)
  self.assertFalse(demo.endpoint_errors(dict(tcp=[row],udp=[]),{'192.0.2.1'}))
 def test_build_mismatch_refuses(self):
  class File:
   def __truediv__(self,other):return self
   def read_text(self):return 'ClientVersion=2\nServerVersion=2\n'
  with patch.object(demo,'ROOT',File()),patch.object(demo,'live_versions',return_value=dict(ClientVersion='1',ServerVersion='1')):
   with self.assertRaises(RuntimeError):demo.build_parity()
 def test_full_environment_cleanup_and_wslenv_guard(self):
  env=demo.pinned_environment(dict(N5_DEV_FOV='1',N5_EVIL='yes',N5_NATIVE_BUILD_KV3='bad',WSLENV='WT_SESSION:N5_EVIL/u:N5_DEV_FOV/p'),dict(N5_DEV_FOV=None,N5_COLLISION_DIAGNOSTIC='1',N5_RUN_SECONDS='612'))
  self.assertNotIn('N5_DEV_FOV',env);self.assertNotIn('N5_EVIL',env);self.assertNotIn('N5_NATIVE_BUILD_KV3',env)
  self.assertEqual(env['N5_COLLISION_DIAGNOSTIC'],'1');self.assertEqual(env['WSLENV'],'WT_SESSION')
 def test_config_is_enforced_against_candidate(self):
  with patch.object(demo,'git',return_value='config/missing.json'),patch.object(demo.subprocess,'check_output',return_value=b'expected'):
   with self.assertRaises(RuntimeError):demo.verify_config()
 def test_no_ledger_or_deployment_calls(self):
  tree=ast.parse(Path(__file__).with_name('demo-run.py').read_text())
  names=[n.func.id for n in ast.walk(tree) if isinstance(n,ast.Call) and isinstance(n.func,ast.Name)]
  self.assertNotIn('preflight',names);self.assertNotIn('seal',names)
  text=Path(__file__).with_name('demo-run.py').read_text();self.assertNotIn('plugin.write_bytes',text);self.assertNotIn('dotnet',text)
  self.assertIn('logs.mkdir(exist_ok=False)',text);self.assertIn('a.seconds!=1800',text)
if __name__=='__main__':unittest.main(verbosity=2)
