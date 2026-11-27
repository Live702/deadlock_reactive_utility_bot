import json,hashlib,pathlib,subprocess,collections
root=pathlib.Path(__file__).resolve().parent
work=root.parent/'n4-hero-finisher-slice2'
matrix=json.loads((work/'tests/TowerTrade.Tests/hero-mutation-matrix.json').read_text())
parts=[json.loads((root/f'partition-{i}-result.json').read_text()) for i in range(1,5)]
pins={p['sourceRevision'] for p in parts};archives={p['sourceArchiveSHA256'] for p in parts}
assert len(pins)==len(archives)==1
assert all(p['baseline']=='PASS' and p['sourceStayedClean'] and p['sourceRevisionUnchanged'] for p in parts)
rows=[r for p in parts for r in p['mutations']];by={r['id']:r for r in rows}
assert len(rows)==len(by)==len(matrix['mutations'])==60
assert set(by)=={r['id'] for r in matrix['mutations']}
assert subprocess.check_output(['git','rev-parse','HEAD'],cwd=work,text=True).strip()==next(iter(pins))
assert not subprocess.check_output(['git','status','--porcelain'],cwd=work,text=True)
rows=[by[r['id']] for r in matrix['mutations']]
counts=dict(collections.Counter(r['verdict'] for r in rows))
report=dict(schema='mm-v1-partition-aggregate',sourceRevision=next(iter(pins)),sourceArchiveSHA256=next(iter(archives)),
 baseline='PASS',baselineMinimumTests=61,sourceStayedClean=True,sourceRevisionUnchanged=True,
 scope=matrix['scope'],partitions=[dict(file=f'partition-{i}-result.json',sha256=hashlib.sha256((root/f'partition-{i}-result.json').read_bytes()).hexdigest()) for i in range(1,5)],
 counts=counts,mutations=rows,verdict='PASS' if counts=={'KILLED':60} else 'FAIL',
 excluded='Interrupted initial serial run; no serial result counted. All partition archives retained under project _scratch.')
(root/'hero-60-mutants.json').write_text(json.dumps(report,indent=2)+'\n')
print(json.dumps({k:v for k,v in report.items() if k not in ('mutations',)},indent=2))
