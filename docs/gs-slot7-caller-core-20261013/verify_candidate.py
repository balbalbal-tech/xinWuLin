#!/usr/bin/env python3
"""Read-only complete formal overlay inventory, source identity and evidence checks."""
import argparse,gzip,hashlib,json,pathlib,subprocess,sys
HERE=pathlib.Path(__file__).resolve().parent
p=argparse.ArgumentParser();p.add_argument('--manifest',type=pathlib.Path,required=True);p.add_argument('--overlay',type=pathlib.Path,default=HERE.parents[1]);a=p.parse_args();root=a.overlay.resolve()
sha=lambda b:hashlib.sha256(b).hexdigest()
m=json.loads(a.manifest.read_text());assert set(m)=={'overlay_files'}
rows=m['overlay_files'];assert len({x['path'] for x in rows})==len(rows)
actual={str(x.relative_to(root)) for x in root.rglob('*') if x.is_file()};assert actual=={x['path'] for x in rows}
for x in rows:
 path=root/x['path'];assert path.resolve().is_relative_to(root) and not path.is_symlink()
 assert not any(part in ['bin','obj','__pycache__','runtime','negative-tests','dotnet-home'] for part in path.relative_to(root).parts)
 b=path.read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256'],x['path']
source=HERE/'source';assert sha((source/'MANIFEST.json').read_bytes())=='8558b92edbcfa19c5b41acff81f1bbb57fea8a33d4b3d930c14d161f15c0881b'
for x in json.loads((source/'MANIFEST.json').read_text())['files']:
 b=(source/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256']
z=(HERE/'evidence/actual-slot7-results.json.gz').read_bytes();assert z[4:8]==bytes(4);v=json.loads(gzip.decompress(z))
assert [v[k] for k in ['case_count','epoch_count','hash_count','pair_count','assertions']]==[219,401,1280,121,3005]
assert len(v['extra_checks'])==12 and len(v['new_guards'])==7
negative_rows=[]
for name in ['negative-test-results.json','order-wrap-negative-results.json']:
 n=json.loads((HERE/'evidence'/name).read_text());assert n['result']=='PASS' and n['all_mutants_compiled']
 assert n['semantic_mutations']==len(n['results']);negative_rows+=n['results']
assert len(negative_rows)==len({x['name'] for x in negative_rows})==56
assert all(x['build_exit']==0 and x['test_exit']!=0 for x in negative_rows)
f=json.loads((HERE/'evidence/fixture-rejection-results.json').read_text());assert f['result']=='PASS' and f['healthy_copy_control']['exit']==0 and len(f['rows'])==6 and all(x['exit']!=0 and x['failure_matches_target'] and x['target_path'] in x['first_failure'] for x in f['rows'])
assets=json.loads((HERE/'evidence/offline-assets-audit.json').read_text());assert len(assets)==2 and all(not x['sources'] and x['package_count']==0 for x in assets)
review=HERE/'review/verify_actual.py';assert review.is_file()
review_run=subprocess.run([sys.executable,str(review),'--source-directory',str(source),'--actual',str(HERE/'evidence/actual-slot7-results.json.gz')],check=True,capture_output=True,text=True)
review_result=json.loads(review_run.stdout)
print(json.dumps({'result':'PASS','overlay_file_count':len(rows),'overlay_bytes':sum(x['bytes'] for x in rows),'manifest_sha256':sha(a.manifest.read_bytes()),'frozen_source_files':52,'assertions':3005,'semantic_mutations':56,'fixture_rejections':6,'independent_actual_review':review_result,'scope':'Read-only static/output verification; no SDK or original GS execution.'},indent=2))
