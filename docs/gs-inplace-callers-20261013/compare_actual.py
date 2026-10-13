#!/usr/bin/env python3
"""Stream-only exact independent expected/actual comparison; empty/missing fail closed."""
from pathlib import Path
import argparse,gzip,json,hashlib,itertools
p=argparse.ArgumentParser();p.add_argument('expected',type=Path);p.add_argument('actual',type=Path);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
rows=steps=reads=mismatch=0;fail=[]
with gzip.open(a.expected,'rt') as ex,gzip.open(a.actual,'rt') as ac:
 for line,(el,al) in enumerate(itertools.zip_longest(ex,ac),1):
  if el is None or al is None:
   mismatch+=1
   if len(fail)<10:fail.append({'line':line,'issue':'row cardinality'})
   continue
  e=json.loads(el);v=json.loads(al);rows+=1;steps+=len(v['steps']);reads+=sum(len(s['events']) for s in v['steps'])
  if e!=v:
   mismatch+=1
   if len(fail)<10:
    why='row differs'
    if e.get('id')!=v.get('id'):why='id differs'
    elif len(e['steps'])!=len(v['steps']):why='step count differs'
    else:
     for i,(es,vs) in enumerate(zip(e['steps'],v['steps'])):
      if es!=vs:
       fields=[k for k in es if es[k]!=vs.get(k)];why=f'step {i}: '+','.join(fields)
       if 'events' in fields:
        why+=f' events expected {len(es["events"])} actual {len(vs["events"])}'
        for j,(ee,ve) in enumerate(zip(es['events'],vs['events'])):
         if ee!=ve:why+=f' firstEvent {j} fields '+','.join(k for k in ee if ee[k]!=ve.get(k));break
       break
    fail.append({'line':line,'id':e.get('id'),'issue':why})
result={'result':'PASS' if rows>0 and mismatch==0 else 'FAIL','rows':rows,'steps':steps,'sourceReads':reads,'mismatchedRows':mismatch,'firstFailures':fail,'expected':{'path':str(a.expected),'sha256':sha(a.expected)},'actual':{'path':str(a.actual),'sha256':sha(a.actual)}}
a.output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result));raise SystemExit(result['result']!='PASS')
