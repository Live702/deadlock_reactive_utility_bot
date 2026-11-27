import tempfile,unittest
from pathlib import Path
import outcome_recording as tv
class OutcomeTests(unittest.TestCase):
 def test_flags(self):
  flags=tv.pin_flags(['-dedicated','+tv_enable','0','+map','dl_midtown'])
  self.assertEqual(flags[-3:],['+tv_enable','1','+tv_status'])
  self.assertEqual(tv.TV_PINS['tv_maxclients'],0);self.assertEqual(tv.TV_PINS['tv_broadcast'],0)
  self.assertLess(flags.index('+tv_maxclients'),flags.index('+map'))
 def test_exact_owner_only(self):
  exe=r'C:\isolated\server\game\bin\win64\deadworks.exe';sample={'owned':[{'ProcessId':4,'ExecutablePath':exe}]}
  row={'LocalPort':27068,'OwningProcess':4,'LocalAddress':'0.0.0.0'}
  self.assertTrue(tv.tv_udp(row,sample,exe,True))
  with self.assertRaises(ValueError):tv.tv_udp(dict(row,OwningProcess=9),sample,exe,True)
  with self.assertRaises(ValueError):tv.tv_udp(row,sample,exe,False)
 def test_no_spectator_tcp_or_prompts(self):
  sample={'recordingGuardMode':'non-admin-sockets','firewallPromptWindows':[],'recordingPortUdp':[],'recordingPortTcp':[]}
  tv.firewall_check(sample);tv.recording_socket_check(sample,'x')
  with self.assertRaises(ValueError):tv.firewall_check(dict(sample,firewallPromptWindows=[{'Id':1}]))
  with self.assertRaises(ValueError):tv.recording_socket_check(dict(sample,recordingPortTcp=[{}]),'x')
 def test_preserve_native_demo(self):
  with tempfile.TemporaryDirectory() as d:
   root=Path(d);source=root/'server/game/citadel/demos/outcome-test.dem';source.parent.mkdir(parents=True);source.write_bytes(b'PBDEMS2\0native-payload')
   value=tv.preserve_outcome(root,'test',root/'result')
   self.assertTrue(value['source2Header']);self.assertFalse(value['playbackProven']);self.assertEqual(Path(value['savedDemo']).read_bytes(),source.read_bytes())
   with self.assertRaises(FileExistsError):tv.preserve_outcome(root,'test',root/'result2')
 def test_missing_is_not_success(self):
  with tempfile.TemporaryDirectory() as d:
   v=tv.preserve_outcome(d,'missing',Path(d)/'report');self.assertFalse(v['exists']);self.assertNotIn('savedDemo',v)
if __name__=='__main__':unittest.main()
