#!/usr/bin/env python3
"""Independent, exact actual-output review. Does not execute any SDK or production."""
import argparse,hashlib,json
from pathlib import Path
R=Path(__file__).resolve().parent

def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def mismatch(a,b,path='$'):
 if type(a)!=type(b):return f'{path}: type {type(a).__name__} != {type(b).__name__}'
 if isinstance(a,dict):
  if set(a)!=set(b):return f'{path}: keys differ {set(a)^set(b)}'
  for k in a:
   r=mismatch(a[k],b[k],path+'.'+k)
   if r:return r
 elif isinstance(a,list):
  if len(a)!=len(b):return f'{path}: length {len(a)} != {len(b)}'
  for i,(x,y) in enumerate(zip(a,b)):
   r=mismatch(x,y,f'{path}[{i}]')
   if r:return r
 elif a!=b:
  if isinstance(a,str) and isinstance(b,str) and len(a)>160 and len(a)==len(b) and all(x in '0123456789abcdef' for x in a+b):
   i=next(i for i,(x,y) in enumerate(zip(a,b)) if x!=y)//2
   return f'{path}: byte[{i}] {a[2*i:2*i+2]} != {b[2*i:2*i+2]}'
  return f'{path}: {str(a)[:160]!r} != {str(b)[:160]!r}'
 return None

def main():
 p=argparse.ArgumentParser();p.add_argument('actual',type=Path);p.add_argument('--key',default='cases');p.add_argument('--output',type=Path);a=p.parse_args()
 frozen=json.loads((R/'ORACLE_FREEZE.json').read_text())
 for row in frozen['files']:
  src=R/row['path'];assert digest(src)==row['sha256'],f'Frozen source changed: {src}'
 expected=json.loads((R/'oracle/binding_expected.json').read_text());actual=json.loads(a.actual.read_text())
 if isinstance(actual,dict):actual=actual[a.key]
 failure=mismatch(expected,actual)
 result={'result':'FAIL' if failure else 'PASS','actual_path':str(a.actual.resolve()),'actual_sha256':digest(a.actual),'expected_sha256':digest(R/'oracle/binding_expected.json'),'freeze_sha256':digest(R/'ORACLE_FREEZE.json'),'cases':len(expected),'steps':sum(len(x['steps']) for x in expected),'packets':sum(len(s['packets']) for c in expected for s in c['steps']),'comparison':'Every logical trace, route read, packet, immediate sender snapshot, all 448B checker and full-capacity arena bytes, and shared remaining override rows.','first_mismatch':failure}
 if a.output:a.output.write_text(json.dumps(result,indent=2)+'\n')
 print(json.dumps(result,indent=2))
 if failure:raise SystemExit(1)
if __name__=='__main__':main()
