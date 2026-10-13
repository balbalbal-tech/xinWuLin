#!/usr/bin/env python3
"""Check corpus hashes, independently recompute scalar/outcome semantics, check order."""
import gzip,hashlib,json
from copy import deepcopy
from pathlib import Path
from source_model import run, evaluate
R=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
def signed(n,width):
 n=n%(2**width)
 return n if n<2**(width-1) else n-2**width
def refhash(h):
 values=list(bytes.fromhex(h));end=values.index(0) if 0 in values else len(values);acc=0
 for pos in range(end):
  term=(acc+signed(values[pos],8)*(pos+1))%(2**32)
  acc=(-17*(term if term<2147483659 else term-2147483659))%(2**32)
 return acc^305419896
def refkey(a,b):
 q=sorted([signed(a,32),signed(b,32)])
 return (q[1]*65536+q[0])%(2**32)
def prefix(h):return bytes.fromhex(h).partition(b'\0')[0]
def reference(c):
 s=deepcopy(c['state']);out=[]
 names={prefix(x['name']):signed(x['index'],32) for x in s['name_index']}
 def resolve(h):
  i=names.get(prefix(h))
  return s['pool'][i] if i is not None and 0<=i<signed(s['pool_limit'],32) else None
 for _ in range(c.get('epochs',1)):
  packets=[]
  if s['owner'] is not None and signed(s['owner']['link'],32)>=0 and s['sender_present']:
   for item in s['entries']:
    if signed(item['cache'],32)<0:continue
    a,b=resolve(item['left']),resolve(item['right'])
    if a is None or b is None:value=1
    elif a==b:value=4
    else:
     key=refkey(s['records'][a]['key_field'],s['records'][b]['key_field'])
     matches=[x for x in s['overrides'] if x['key']%(2**32)==key]
     row=matches[0] if matches else None
     if row and (signed(row['expiry'],64)==0 or signed(row['expiry'],64)>signed(s['clock'],64)):
      value=row['value']%(2**32)
     else:
      if row:s['overrides'].remove(row)
      value=s['records'][a]['default_relation']%(2**32)
     if value==0:value=1
    if item['cache']%(2**32)==value:continue
    item['cache']=value
    packet=bytes([136])+b''.join(x.to_bytes(4,'little') for x in [refhash(item['left']),refhash(item['right']),value])
    packets.append({'link':signed(s['owner']['link'],32),'length':13,'packet_hex':packet.hex()})
  out.append(packets)
 return out,s
m=json.loads((R/'ORACLE_MANIFEST.json').read_text());z=(R/'expected.json.gz').read_bytes();raw=gzip.decompress(z)
assert sha(z)==m['compressed_sha256'] and sha(raw)==m['uncompressed_sha256'];assert z[4:8]==bytes(4)
assert sha((R/'source_model.py').read_bytes())==m['source_model_sha256']
assert sha((R/'scenarios.json').read_bytes())==m['scenarios_sha256']
e=json.loads(raw);cases=json.loads((R/'scenarios.json').read_text());checks=0
assert len(cases)==len(e['cases'])==m['cases']
assert len(e['hash_vectors'])==m['hash_vectors'] and len(e['pair_key_vectors'])==m['pair_key_vectors']
assert len({x['id'] for x in cases})==len(cases)
assert len({x['id'] for x in e['cases']})==len(e['cases'])
for vector in e['hash_vectors']:assert refhash(vector['name_hex'])==vector['hash32'];checks+=1
for vector in e['pair_key_vectors']:assert refkey(vector['a'],vector['b'])==vector['key'];checks+=1
for c,x in zip(cases,e['cases']):
 assert c['id']==x['id'];expected=x['expected'];assert run(c)==expected
 packets,s=reference(c);assert [epoch['packets'] for epoch in expected['epochs']]==packets
 assert expected['entries_after']==s['entries'] and expected['overrides_after']==s['overrides']
 assert expected['pending_after']==c['state']['pending'] and expected['slot_after']==c['state']['slot'];checks+=1
 for epoch in expected['epochs']:
  tr=epoch['trace']
  # Every dispatch must have committed cache and constructed both hash fields first.
  for i,row in enumerate(tr):
   if row[0]=='send13':
    k=row[1]
    assert [t[0] for t in tr[i-6:i]]==['hash_left','hash_right','read_cache_packet','read_sender_send','read_owner_send','read_link_send']
    assert tr[i-8][0]=='write_cache' and tr[i-8][1]==k
    assert tr[i+1][0]=='sender_normal_return' and tr[i+2][0]=='advance_entry'
  # Active entry always does both name lookups even if the first resolves null.
  lookups=[t for t in tr if t[0]=='lookup_name'];assert len(lookups)%2==0
# Explicit regression anchors whose expectations are independent of corpus generation.
d={x['id']:x['expected'] for x in e['cases']}
assert d['same_record_alias_names']['entries_after'][0]['cache']==4
assert d['expired_without_packet_still_erases']['overrides_after']==[]
assert d['expired_without_packet_still_erases']['epochs'][0]['packets']==[]
assert d['no_low16_mask_pair_collision']['entries_after'][0]['cache']==7
assert d['signed_order_of_pair_ids']['entries_after'][0]['cache']==7
assert d['default_80000000']['epochs'][0]['packets'] and not d['default_80000000']['epochs'][1]['packets']
for ret in [0,1,-1,33]:
 q=d[f'send_returns_{ret}'];assert len(q['epochs'][0]['packets'])==1 and q['epochs'][1]['packets']==[]
assert len(d['seven_sends_continue_after_return_zero']['epochs'][0]['packets'])==7
assert len(d['same_identity_preserves_expired_override']['overrides_after'])==1
assert d['same_identity_preserves_expired_override']['entries_after'][0]['cache']==4
assert refhash('01f0')==refhash('0301')==0x92345584
assert d['hash_collision_names_remain_distinct']['entries_after'][0]['cache']==2
for left,right in [(None,None),(None,'left'),('left',None)]:
 trace=[];assert evaluate({},left,right,trace)==0
 assert trace==[['evaluate',left,right],['evaluator_null',0]]
assert refhash('')==0x12345678
assert refhash('80')!=refhash('7f')
# Same state after sender returns zero and one, proving the caller did not undo cache.
assert d['send_returns_0']['entries_after']==d['send_returns_1']['entries_after']
print(json.dumps({'result':'PASS','scope':'Static-derived source model, independent arithmetic/outcome reference and sequence assertions; not original-GS differential.','cases':len(cases),'epochs':sum(len(x['expected']['epochs']) for x in e['cases']),'hash_vectors':len(e['hash_vectors']),'pair_key_vectors':len(e['pair_key_vectors']),'reference_checks':checks,'compressed_sha256':m['compressed_sha256'],'uncompressed_sha256':m['uncompressed_sha256']},indent=2))
