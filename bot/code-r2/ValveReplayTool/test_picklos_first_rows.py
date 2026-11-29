import json,os,subprocess,sys,tempfile
H=os.path.join(os.path.dirname(os.path.abspath(__file__)),'picklos_first_rows.py')
def run(rows):
    d=tempfile.mkdtemp(dir='/var/tmp');p=os.path.join(d,'diag.log')
    with open(p,'w') as f:
        for r in rows:f.write('x N5_NATIVE_BRAIN_OBSERVE '+json.dumps(r)+'\n')
    return subprocess.run([sys.executable,'-I',H,p],capture_output=True).returncode
assert run([{'event':'think','pickLosSelfHits':0}])==0
assert run([{'event':'think','pickLosSelfHits':1}])==2
assert run([{'event':'think','pickLosSelfHits':0,'enemyMemory':[{'handle':5,'trace':{'hitIsSelf':True}}]}])==2
assert run([{'event':'think'}])==3
print('ok 4')
