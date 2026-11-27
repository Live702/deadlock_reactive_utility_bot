import ast,unittest
from pathlib import Path
class Tests(unittest.TestCase):
 def test_native_source_never_needs_utility_profile(self):
  tree=ast.parse(Path(__file__).with_name('runtime-6871.py').read_text());value=next(n.value for n in ast.walk(tree) if isinstance(n,ast.keyword) and n.arg=='profiles');expr=compile(ast.Expression(value),'<actual-manifest-profile-expression>','eval')
  def forbidden(*a):raise AssertionError('Native reference attempted utility profile read')
  result=eval(expr,{'native_baseline':True,'leash':False,'SOURCE_ROOT':Path('/tmp/n6-native-c-6871-source'),'digest':forbidden});self.assertEqual(result,[])
 def test_original_proto_branch_still_requires_profile(self):
  tree=ast.parse(Path(__file__).with_name('runtime-6871.py').read_text());value=next(n.value for n in ast.walk(tree) if isinstance(n,ast.keyword) and n.arg=='profiles');expr=compile(ast.Expression(value),'<manifest-profile-expression>','eval');seen=[]
  result=eval(expr,{'native_baseline':False,'leash':False,'SOURCE_ROOT':Path('/sample'),'digest':lambda p:seen.append(str(p)) or 'sha'});self.assertEqual(seen,['/sample/config/proto-profile-default.json']);self.assertEqual(result,[{'path':'config/proto-profile-default.json','sha256':'sha'}])
if __name__=='__main__':unittest.main()
