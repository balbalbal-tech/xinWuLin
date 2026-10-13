#!/usr/bin/env python3
"""SDK-free check of the self-contained compressed actual/PE/IL evidence.
The 43 MB oracle is read in memory by the independent comparator, never unpacked to disk.
"""
from pathlib import Path
import argparse,gzip,hashlib,json,subprocess,sys,tempfile
D=Path(__file__).resolve().parent;ap=argparse.ArgumentParser(description=__doc__);ap.add_argument('--out',type=Path,required=True);a=ap.parse_args();a.out.mkdir(parents=True,exist_ok=True);review=D/'gs-byte-count-helper-review-20261013';e=D/'evidence';results=[]
for row in json.loads((review/'FINAL_REVIEW_MANIFEST.json').read_text())['files']:
 b=(review/row['name']).read_bytes();assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256']
for row in json.loads((D/'COMPRESSED_ASSETS.json').read_text()):
 b=(D/row['path']).read_bytes();raw=gzip.decompress(b);assert len(b)==row['gzipBytes'] and hashlib.sha256(b).hexdigest()==row['gzipSha256'] and len(raw)==row['rawBytes'] and hashlib.sha256(raw).hexdigest()==row['rawSha256']
def check(name,actual,ilgz,dllgz,expected_final,expected_il):
 with tempfile.TemporaryDirectory(prefix='byte-helper-archive-') as td:
  t=Path(td);il=t/'il.json';dll=t/'module.dll';il.write_bytes(gzip.decompress(ilgz.read_bytes()));dll.write_bytes(gzip.decompress(dllgz.read_bytes()))
  for kind,cmd,expected in [('final',[sys.executable,'-B',str(review/'verify_actual.py'),str(actual)],expected_final),('il',[sys.executable,'-B',str(review/'verify_il.py'),str(il),'--assembly',str(dll)],expected_il)]:
   report=a.out/(name+'.'+kind+'.json');p=subprocess.run(cmd+['--output',str(report)],capture_output=True,text=True)
   assert p.returncode==expected,(name,kind,p.returncode,p.stdout,p.stderr)
   data=json.loads(report.read_text());assert data['result']==('PASS' if expected==0 else 'FAIL')
   if expected:assert not any(x in data.get('error','').lower() for x in ['assembly sha','mvid mismatch','file not found','no such file','dump coverage','immediate/branch mismatch','opcode mismatch']),data
   results.append({'name':name,'check':kind,'expectedExit':expected,'actualExit':p.returncode,'result':data['result']})
  print('PASS archive',name)
check('production',e/'actual.jsonl.gz',e/'production-il.json.gz',e/'production.dll.gz',0,0)
static_pass={'double_loose','three_loose','selector_low16'}
for row in json.loads((e/'mutants-result.json').read_text())['results']:
 n=row['mutant'];m=e/'mutants';check(n,m/(n+'.actual.jsonl.gz'),m/(n+'.il.json.gz'),m/(n+'.dll.gz'),0 if n=='cache_before_high_pair' else 1,0 if n in static_pass else 1)
(a.out/'SUMMARY.json').write_text(json.dumps({'result':'PASS','checks':results},indent=2)+'\n')
