import pathlib,importlib.util,unittest
s=importlib.util.spec_from_file_location('cmd',pathlib.Path(__file__).with_name('native-command-binary.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
def row():
 f=[None]*32;f[1:6]=[.5,-.5,2,170,-12];f[22:27]=[1,1,2,1,1]
 for at,v in [(6,2**64-1),(10,2**63+1),(14,2**48),(18,2**62+7)]:
  for i in range(4):f[at+i]=float((v>>(16*i))&65535)
 return dict(type='parameter',reason=123,actor=12,life=3,tick=64,time=1,features=f)
class NativeCommand(unittest.TestCase):
 def test_exact_large_masks_and_counter(self):
  r=m.decode(row());self.assertEqual(r['masks'],[2**64-1,2**63+1,2**48]);self.assertEqual(r['command'],2**62+7);self.assertEqual(r['yaw'],170);self.assertTrue(r['running'])
 def test_missing_unknown(self):
  r=row();r['features'][6:18]=[None]*12;r['features'][25]=0;d=m.decode(r);self.assertEqual(d['masks'],[None]*3);self.assertFalse(d['pbPresent'])
 def test_invalid_limb(self):
  for value in [-1,65536,.5,float('nan')]:
   r=row();r['features'][6]=value;self.assertIsNone(m.decode(r)['masks'][0])
 def test_old_binary_unsupported(self):
  r=row();r['features'][24]=None;self.assertIsNone(m.decode(r))
 def test_missing_yaw_not_zero(self):
  r=row();r['features'][4]=None;self.assertIsNone(m.decode(r)['yaw'])
if __name__=='__main__':unittest.main()
