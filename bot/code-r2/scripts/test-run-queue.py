import importlib.util,json,pathlib,tempfile,unittest,subprocess,sys
from unittest.mock import patch
s=importlib.util.spec_from_file_location('queue',pathlib.Path(__file__).with_name('run-queue.py'));m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
class Queue(unittest.TestCase):
 def test_atomic_never_overwrites(self):
  with tempfile.TemporaryDirectory() as d:
   p=pathlib.Path(d)/'ready.json';m.write_new(p,dict(value=1))
   with self.assertRaises(FileExistsError):m.write_new(p,dict(value=2))
   self.assertEqual(json.loads(p.read_text())['value'],1)
 def test_ready_deduplicates_actor_handles(self):
  with tempfile.TemporaryDirectory() as d:
   p=pathlib.Path(d)/'server.log';p.write_text('REG {"Handle":1}\nREG {"Handle":1}\nREG {"Handle":2}\n')
   job=dict(ready=dict(file=str(p),marker='REG ',identity_key='Handle',count=2));_,ids,ready,_=m.ready_evidence(job,0,set());self.assertTrue(ready);self.assertEqual(ids,{'1','2'})
 def test_blocked_is_not_ready(self):
  with tempfile.TemporaryDirectory() as d:
   p=pathlib.Path(d)/'server.log';p.write_text('BLOCKED_NORMAL_PURCHASE_ROUTE\n')
   job=dict(ready=dict(file=str(p),marker='READY',count=1),blocked_markers=['BLOCKED_NORMAL_PURCHASE_ROUTE']);_,_,ready,blocked=m.ready_evidence(job,0,set());self.assertFalse(ready);self.assertEqual(blocked,'BLOCKED_NORMAL_PURCHASE_ROUTE')
 def test_busy_slot_waits(self):
  with tempfile.TemporaryDirectory() as d:
   base=pathlib.Path(d);plan=base/'plan.json';plan.write_text(json.dumps(dict(jobs=[dict(label='one')],slot_probe_command=['synthetic'])))
   def run(*args):plan.write_text(json.dumps(dict(jobs=[],slot_probe_command=['synthetic'])));return 'COMPLETE'
   with patch.object(m,'probe_slot',side_effect=[True,False]) as probe,patch.object(m,'run_job',side_effect=run) as launch,patch.object(m.time,'sleep'):
    m.serve(plan,base/'out',.1,once=True)
   self.assertEqual(probe.call_count,2);self.assertEqual(launch.call_count,1)
 def test_no_authorization_reference_rejected(self):
  with self.assertRaises(ValueError):m.validate(dict(label='one',source_root='.',runtime_root='.',n2_pass='',n1_announcement=''))
 def test_source_and_binary_pin(self):
  with tempfile.TemporaryDirectory() as d:
   p=pathlib.Path(d);dll=p/'FirstBot/bin/Release/net10.0/FirstBot.dll';dll.parent.mkdir(parents=True);dll.write_bytes(b'frozen')
   job=dict(label='one',source_root=str(p),runtime_root=str(p),n2_pass='review',n1_announcement='go',commit='a'*40,dll=str(dll),dll_sha256=m.digest(dll),command=['python3','-B',str(p/'scripts/runtime-run.py'),'480','one'])
   with patch.object(m.subprocess,'check_output',side_effect=['a'*40,'']):self.assertEqual(m.validate(job)[0],p)
   job['dll_sha256']='0'*64
   with patch.object(m.subprocess,'check_output',side_effect=['a'*40,'']):
    with self.assertRaises(ValueError):m.validate(job)
 def test_synthetic_launcher_writes_ready_without_model_turn(self):
  with tempfile.TemporaryDirectory() as d:
   base=pathlib.Path(d);source=base/'source';source.mkdir();(source/'scripts').mkdir();dll=source/'FirstBot/bin/Release/net10.0/FirstBot.dll';dll.parent.mkdir(parents=True);dll.write_bytes(b'synthetic')
   sha=m.digest(dll);(source/'.gitignore').write_text('FirstBot/bin/\nlogs/\n')
   code="import pathlib,json,time\np=pathlib.Path('logs');p.mkdir(exist_ok=True)\n(p/'one-server.log').write_text('REG '+json.dumps({'Handle':7})+'\\n')\ntime.sleep(.15)\n(p/'one-manifest.json').write_text(json.dumps({'outcome':'exited','liveUnchanged':True,'pluginSHA256':"+repr(sha)+"}))\n"
   (source/'scripts/runtime-run.py').write_text(code)
   subprocess.run(['git','init','-q',str(source)],check=True);subprocess.run(['git','-C',str(source),'add','.'],check=True);subprocess.run(['git','-C',str(source),'-c','user.name=queue-test','-c','user.email=queue-test@localhost','commit','-qm','synthetic'],check=True)
   commit=subprocess.check_output(['git','-C',str(source),'rev-parse','HEAD'],text=True).strip();out=base/'out';out.mkdir()
   job=dict(label='one',source_root=str(source),runtime_root=str(source),commit=commit,dll=str(dll),dll_sha256=sha,n2_pass='SYNTHETIC',n1_announcement='SYNTHETIC',command=[sys.executable,'-B',str(source/'scripts/runtime-run.py'),'1','one'],ready=dict(file=str(source/'logs/one-server.log'),marker='REG ',identity_key='Handle',count=1))
   self.assertEqual(m.run_job(job,out,.01),'COMPLETE');self.assertTrue((out/'one.READY.json').exists());self.assertTrue((out/'one.COMPLETE.json').exists())
if __name__=='__main__':unittest.main()
