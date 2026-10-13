#!/usr/bin/env python3
"""No SDK needed: validate compressed assets, full-view actuals and real PE/IL binding."""
from pathlib import Path
import argparse,gzip,json,hashlib,subprocess,importlib.util,sys,os
sys.dont_write_bytecode=True
P=Path(__file__).resolve().parent
p=argparse.ArgumentParser();p.add_argument('--out',type=Path,required=True);a=p.parse_args();O=a.out.resolve();O.mkdir(parents=True,exist_ok=True);env=dict(os.environ,PYTHONDONTWRITEBYTECODE='1')
from fixture_transport import materialize_tree
P=materialize_tree(P,O/'transport-docs')
def sha(b):return hashlib.sha256(b).hexdigest()
assets=json.loads((P/'COMPRESSED_ASSETS.json').read_text())['files']
for d in assets:
 f=P/d['path'];assert f.stat().st_size==d['bytes'] and sha(f.read_bytes())==d['sha256'];h=hashlib.sha256();n=0
 with gzip.open(f,'rb') as z:
  while b:=z.read(1024*1024):h.update(b);n+=len(b)
 assert (n,h.hexdigest())==(d['raw_bytes'],d['raw_sha256']),d['path']
for suite in ['source','new_guards']:
 subprocess.run(['python3',str(P/'independent/verify_actual.py'),'--suite',suite,'--actual',str(P/'evidence'/f'{suite}.actual.jsonl.gz'),'--output',str(O/f'{suite}.json')],env=env,check=True)
spec=importlib.util.spec_from_file_location('pe_methods',P/'independent/pe_methods.py');mod=importlib.util.module_from_spec(spec);spec.loader.exec_module(mod)
pechecks=[];dumps={}
for name in ['Candidate','Baseline']:
 path=O/f'GsInplaceCallers.{name}.dll';raw=gzip.decompress((P/'evidence'/f'GsInplaceCallers.{name}.dll.gz').read_bytes());path.write_bytes(raw);pe=mod.read_assembly(path)
 d=json.loads(gzip.decompress((P/'evidence'/f'{name.lower()}.il.json.gz').read_bytes()));assert pe['sha256']==d['assemblySha256'] and pe['mvid']==d['mvid']
 for m in d['methods']:
  methodname=m['signature'].split('(')[0].split()[-1];matches=[v for v in pe['methods'] if v['type']==m['type'] and v['name']==methodname and v['rawIlSha256']==m['rawIlSha256']];assert len(matches)==1
 dumps[name]=d;pechecks.append({'assembly':name,'sha256':pe['sha256'],'methodBodiesBound':len(d['methods'])})
 # Only small PE and IL files are materialized. Large actual/fixture gzip stays compressed.
 (O/(name.lower()+'.il.json')).write_text(json.dumps(d))
subprocess.run(['python3',str(P/'verify_identity.py'),'--logs',str(O),'--output',str(O/'old-methods.json')],env=env,check=True)
mut=json.loads((P/'evidence/mutants/RESULTS.json').read_text());assert mut['compiledSemanticMutants']==len(mut['mutants'])==12
for m in mut['mutants']:
 name=m['name'];folder=P/'evidence/mutants';assert sha(gzip.decompress((folder/f'{name}.dll.gz').read_bytes()))==m['dllSha256'];assert sha(gzip.decompress((folder/f'{name}.cs.gz').read_bytes()))==m['sourceSha256'];assert sha((folder/f'{name}.actual.jsonl.gz').read_bytes())==m['actualSha256'];assert sha((folder/f'slot{m["slot"]}.inputs.jsonl.gz').read_bytes())==m['inputSha256']
 cmd=['python3',str(P/'compare_actual.py'),str(folder/f'slot{m["slot"]}.expected.jsonl.gz'),str(folder/f'{name}.actual.jsonl.gz'),'--output',str(O/f'{name}.json')];r=subprocess.run(cmd,env=env,stdout=subprocess.DEVNULL);assert r.returncode==1;res=json.loads((O/f'{name}.json').read_text());assert res['mismatchedRows']==m['mismatchedRows']>0
result={'result':'PASS','gzipAssets':len(assets),'realPEBindings':pechecks,'independentSourceAndNewGuards':'PASS','oldMethods':'PASS','compiledMutantsRechecked':len(mut['mutants']),'largeGzipExpandedOnDisk':False,'sdkUsed':False};(O/'RESULT.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
