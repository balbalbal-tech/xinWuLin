#!/usr/bin/env python3
"""Validate both frozen independent specifications; optional deterministic regeneration.
Never execute/interpret the original GS, use SDK, or load production modules.
"""
import argparse,collections,gzip,hashlib,json,os,pathlib,shutil,subprocess,tempfile
from fixture_transport import read_packed
D=pathlib.Path(__file__).resolve().parent;S=D/'source'
p=argparse.ArgumentParser(description=__doc__);p.add_argument('--regenerate',action='store_true');a=p.parse_args()
sha=lambda b:hashlib.sha256(b).hexdigest()
rows=[]
for manifest,script in [('ORACLE_FREEZE.json','build_oracle_fixtures.py'),('CHAIN_FREEZE.json','build_chain_fixtures.py')]:
 m=json.loads((S/manifest).read_text());b=read_packed(S,m);raw=gzip.decompress(b)
 assert len(b)==m['gzip_bytes'] and sha(b)==m['gzip_sha256']
 assert len(raw)==m['uncompressed_bytes'] and sha(raw)==m['uncompressed_sha256']
 assert sha((S/'spec_oracle.py').read_bytes())==m['spec_sha256'] and sha((S/script).read_bytes())==m['generator_sha256']
 x=json.loads(raw);assert x['schema']==m['schema']
 if 'case_count' in m:
  assert len(x['cases'])==m['case_count']==1093
  assert dict(collections.Counter(c['group'] for c in x['cases']))==m['groups']
  for key,file in [('contract_sha256','CONTRACT.json'),('source_evidence_sha256','SOURCE_EVIDENCE.json')]:assert sha((S/file).read_bytes())==m[key]
 else:
  assert len(x['chains'])==m['chains']==7 and sum(len(c['steps']) for c in x['chains'])==m['steps']==40
  assert sum(sum(s['op']=='run' for s in c['steps']) for c in x['chains'])==m['run_steps']==22
 rows.append({'file':m['gzip_file'],'gzip_bytes':len(b),'gzip_sha256':sha(b),'uncompressed_bytes':len(raw),'uncompressed_sha256':sha(raw)})
if a.regenerate:
 with tempfile.TemporaryDirectory(prefix='slot0-oracle-') as td:
  root=pathlib.Path(td);target=root/'source';target.mkdir()
  for f in ['spec_oracle.py','build_oracle_fixtures.py','build_chain_fixtures.py','CONTRACT.json','SOURCE_EVIDENCE.json','ORACLE_FREEZE.json']:
   shutil.copy2(S/f,target/f)
  rel='gs-attribute-helper-closure-20261013/init/INIT_CONTRACT.json';out=root/rel;out.parent.mkdir(parents=True);shutil.copy2(D/rel,out)
  env=os.environ.copy();env['PYTHONDONTWRITEBYTECODE']='1'
  for script in ['build_oracle_fixtures.py','build_chain_fixtures.py']:
   q=subprocess.run(['python3',str(target/script)],env=env,capture_output=True,text=True);assert q.returncode==0,q.stdout+q.stderr
  for row in rows:assert sha((target/row['file']).read_bytes())==row['gzip_sha256']
print(json.dumps({'result':'PASS','main_cases':1093,'chains':7,'chain_steps':40,'chain_caller_runs':22,'deterministic_regeneration':a.regenerate,'files':rows,'original_gs_executed_or_emulated':False},indent=2))
