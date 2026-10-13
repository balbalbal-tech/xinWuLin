#!/usr/bin/env python3
import gzip,hashlib,json
from pathlib import Path
from source_binding_model import run,get,cstr
R=Path(__file__).resolve().parent;W=R.parents[1]
cases=json.loads((R/'binding_cases.json').read_text());expected=json.loads((R/'binding_expected.json').read_text())
assert [run(c) for c in cases]==expected
raw=json.loads(gzip.decompress((W/'gs-slot7-readiness-20261013/oracle/expected.json.gz').read_bytes()))
legacy={x['id']:x['expected'] for x in raw['cases']}
for c,e in zip(cases[:219],expected[:219]):
 old=legacy[c['id'][7:]];begin=c['checkers'][0]['begin_token']
 for step,epoch in zip(e['steps'],old['epochs']):
  trace=[]
  for event in step['trace']:
   event=list(event)
   if event[0]=='read_vector_begin':event[1]=0
   elif event[0]=='read_vector_end':event[1]=(event[1]-begin)//132
   trace.append(event)
  assert trace==epoch['trace'],c['id']
  assert step['packets']==epoch['packets'],c['id']
 assert e['steps'][-1]['overrides']==old['overrides_after'],c['id']
 arena=bytes.fromhex(e['steps'][-1]['checkers']['A']['arena_hex'])
 for i,row in enumerate(old['entries_after']):
  assert get(arena,132*i+128,4)==row['cache'],c['id']
  assert arena[132*i:132*i+64].split(b'\0')[0]==cstr(row['left']),c['id']
  assert arena[132*i+64:132*i+128].split(b'\0')[0]==cstr(row['right']),c['id']
assert len(cases)==234 and len(expected)==234
for c,e in zip(cases,expected):
 assert len(c['operations'])==len(e['steps'])
 for chk in c['checkers']:
  b=bytes.fromhex(chk['checker_hex']);a=bytes.fromhex(chk['arena_hex']);assert len(b)==448 and len(a)%132==0
  assert get(b,0x150,8)==chk['begin_token'];assert get(b,0x160,8)-get(b,0x150,8)==len(a)
  for k in range(len(a)//132):assert 0 in a[k*132:k*132+64] and 0 in a[k*132+64:k*132+128]
 for st in e['steps']:
  for p,snapshot in zip(st['packets'],st['sender_snapshots']):assert p['packet_hex']==snapshot['packet_hex'] and bytes.fromhex(p['packet_hex'])[0]==136 and len(bytes.fromhex(p['packet_hex']))==13
print(json.dumps({'result':'PASS','cases':len(cases),'steps':sum(len(x['steps']) for x in expected),'source_only':True}))
