#!/usr/bin/env python3
"""Review actual production outputs against immutable static-derived slot7 oracle.
No SDK, production import, original-GS execution or emulation.
"""
import argparse,gzip,hashlib,json
from pathlib import Path
BASE=Path(__file__).resolve().parent.parent
SOURCE=BASE/'gs-slot7-readiness-20261013'
EXPECTED_MANIFEST='8558b92edbcfa19c5b41acff81f1bbb57fea8a33d4b3d930c14d161f15c0881b'
EXPECTED_GZ='b77aa0b50d1414913be1223d2b13b31d2718d2238d432cf9eb3244e8ee6df834'
EXPECTED_RAW='9c5d6f93e0a7d248a1e05899d87c1e695e17901b5b9635a871ced6c4ebb9f93b'
sha=lambda b:hashlib.sha256(b).hexdigest()
def exact(a,b,path='$'):
 if type(a)!=type(b):raise AssertionError(f'{path}: type {type(a).__name__} != {type(b).__name__}')
 if isinstance(a,dict):
  if a.keys()!=b.keys():raise AssertionError(f'{path}: keys differ {set(a)^set(b)}')
  for k in a:exact(a[k],b[k],path+'.'+k)
 elif isinstance(a,list):
  if len(a)!=len(b):raise AssertionError(f'{path}: length {len(a)} != {len(b)}')
  for i,(x,y) in enumerate(zip(a,b)):exact(x,y,f'{path}[{i}]')
 elif a!=b:raise AssertionError(f'{path}: actual {a!r} != expected {b!r}')
def signed(n,bits):
 n%=1<<bits
 return n-(1<<bits) if n>=(1<<(bits-1)) else n
def name_hash(h):
 s=0
 for i,c in enumerate(bytes.fromhex(h).split(b'\0')[0],1):
  s=(s+signed(c,8)*i)%(1<<32)
  if s>=2147483659:s-=2147483659
  s=(-17*s)%(1<<32)
 return s^305419896
def pair_key(a,b):
 a,b=sorted([signed(a,32),signed(b,32)])
 return ((b<<16)+a)%(1<<32)
def frozen(source=SOURCE):
 manifest=(source/'MANIFEST.json').read_bytes();assert sha(manifest)==EXPECTED_MANIFEST
 for x in json.loads(manifest)['files']:
  data=(source/x['path']).read_bytes();assert len(data)==x['bytes'] and sha(data)==x['sha256'],x['path']
 z=(source/'oracle/expected.json.gz').read_bytes();raw=gzip.decompress(z)
 assert sha(z)==EXPECTED_GZ and sha(raw)==EXPECTED_RAW
 return json.loads(raw)
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--actual',required=True,type=Path);p.add_argument('--source-directory',type=Path,default=SOURCE);a=p.parse_args()
 expected=frozen(a.source_directory);b=a.actual.read_bytes();actual=json.loads(gzip.decompress(b) if a.actual.suffix=='.gz' else b)
 assert set(actual)>={'cases','hash_vectors','pair_key_vectors'}
 assert len(actual['cases'])==len(expected['cases'])==219
 assert len(actual['hash_vectors'])==len(expected['hash_vectors'])==1280
 assert len(actual['pair_key_vectors'])==len(expected['pair_key_vectors'])==121
 ids=[x['id'] for x in actual['cases']];assert len(set(ids))==len(ids)
 case_map={x['id']:x['actual'] for x in actual['cases']};assert set(case_map)=={x['id'] for x in expected['cases']}
 for case in expected['cases']:exact(case_map[case['id']],case['expected'],'case.'+case['id'])
 scenarios=json.loads((a.source_directory/'oracle/scenarios.json').read_text())
 input_map={x['id']:x for x in scenarios};expected_map={x['id']:x['expected'] for x in expected['cases']}
 snapshot_count=0
 for case in actual['cases']:
  ident=case['id'];initial=input_map[ident]['state'];caches=[x['cache']%(1<<32) for x in initial['entries']]
  remaining={x['key']%(1<<32) for x in initial['overrides']};snapshots=[];routes=[]
  for epoch in expected_map[ident]['epochs']:
   for event in epoch['trace']:
    op=event[0]
    if op=='write_cache':caches[event[1]]=event[2]
    elif op=='erase_override':remaining.remove(event[1])
    elif op in ['read_owner_gate','read_owner_send']:routes.append('owner')
    elif op in ['read_sender_gate','read_sender_send']:routes.append('sender')
    elif op=='send13':snapshots.append({'cache':list(caches),'overrides':sorted(remaining),'slot':initial['slot'],'pending_count':initial['pending']['count'],'pending_hex':initial['pending']['physical_hex']})
  expected_names=[]
  for entry in initial['entries']:
   fields=[]
   for side in ['left','right']:
    value=bytes.fromhex(entry[side])
    if b'\0' not in value:value+=b'\0'
    fields.append(value.ljust(64,b'\0').hex())
   expected_names.append(fields)
  exact(case['actual_name_storage'],expected_names,'actual 64-byte names '+ident)
  full_overrides=sorted(expected_map[ident]['overrides_after'],key=lambda x:x['key'])
  exact(case['all_actual_overrides'],full_overrides,'all actual override rows '+ident)
  exact(case['route_reads'],routes,'actual route calls '+ident)
  exact(case['sender_snapshots'],snapshots,'actual sender observations '+ident)
  snapshot_count+=len(snapshots)

 for i,(got,want) in enumerate(zip(actual['hash_vectors'],expected['hash_vectors'])):
  exact(got,want,'hash.'+str(i));assert got['hash32']==name_hash(got['name_hex'])
 for i,(got,want) in enumerate(zip(actual['pair_key_vectors'],expected['pair_key_vectors'])):
  exact(got,want,'pair.'+str(i));assert got['key']==pair_key(got['a'],got['b'])
 print(json.dumps({'result':'PASS','scope':'Production actual output independently compared against frozen source-derived oracle; original GS not run.','actual_file':str(a.actual),'actual_sha256':sha(b),'frozen_manifest_sha256':EXPECTED_MANIFEST,'cases':219,'epochs':sum(len(x['expected']['epochs']) for x in expected['cases']),'hash_vectors':1280,'pair_key_vectors':121,'actual_sender_snapshots':snapshot_count,'oracle_compressed_sha256':EXPECTED_GZ,'oracle_uncompressed_sha256':EXPECTED_RAW},indent=2))
if __name__=='__main__':main()
