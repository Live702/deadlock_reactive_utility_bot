import unittest,base64,json
from recover_priority_chunks import recover
class RecoveryTests(unittest.TestCase):
 def lines(self):
  value={'journal':'snapshot','marker':'N5_CLOCK_READBACK','line':'x'*10000};encoded=base64.b64encode(json.dumps(value).encode()).decode();parts=[encoded[i:i+512] for i in range(0,len(encoded),512)]
  return ['[native] N5_PRIORITY_CHUNK '+json.dumps({'id':1,'part':i,'parts':len(parts),'base64':part}) for i,part in enumerate(parts)]
 def test_exact(self):self.assertEqual(recover(self.lines())['records'][0]['line'],'x'*10000)
 def test_missing(self):self.assertEqual(recover(self.lines()[1:])['status'],'UNCOVERED')
 def test_conflict(self):
  lines=self.lines();v=json.loads(lines[0].split('N5_PRIORITY_CHUNK ',1)[1]);v['base64']='eA==';lines.append('N5_PRIORITY_CHUNK '+json.dumps(v));self.assertEqual(recover(lines)['status'],'UNCOVERED')
 def test_all_parts_missing(self):self.assertEqual(recover(['N5_PRIORITY_FALLBACK {"id":1,"parts":3,"chunked":true}'])['status'],'UNCOVERED')
 def test_truncated_legacy(self):self.assertEqual(recover(['N5_PRIORITY_FALLBACK {"line":"cut'])['status'],'UNCOVERED')
if __name__=='__main__':unittest.main()
