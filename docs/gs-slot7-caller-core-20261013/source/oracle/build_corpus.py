#!/usr/bin/env python3
import gzip,hashlib,json,random
from copy import deepcopy
from pathlib import Path
from source_model import run,pair_key,name_hash,u32
R=Path(__file__).resolve().parent
base={'owner':{'link':9},'sender_present':True,'clock':100,'name_index':[{'name':'41','index':0},{'name':'42','index':1}],'pool_limit':2,'pool':['left','right'],'records':{'left':{'key_field':1,'default_relation':2},'right':{'key_field':2,'default_relation':3}},'overrides':[],'entries':[{'left':'41','right':'42','cache':0}],'pending':{'count':5,'physical_hex':'0700110022003300440055006600770088009900'},'slot':7}
cases=[]
def add(name,edit=None,**extra):
 s=deepcopy(base)
 if edit:edit(s)
 c={'id':name,'state':s,**extra};cases.append(c);return s
add('default_fallback')
add('owner_null',lambda s:s.update(owner=None))
add('link_negative',lambda s:s['owner'].update(link=0xffffffff))
add('link_zero',lambda s:s['owner'].update(link=0))
add('sender_null',lambda s:s.update(sender_present=False))
add('empty_vector',lambda s:s.update(entries=[]))
for cached in [0,1,2,4,0x7fffffff,0x80000000,0xffffffff]:add(f'cache_{cached:08x}',lambda s,c=cached:s['entries'][0].update(cache=c),epochs=2)
for side in ['left','right']:
 add('missing_'+side,lambda s,a=side:s['entries'][0].update({a:'43'}))
add('both_missing',lambda s:s['entries'][0].update(left='44',right='43'))
for idx in [-1,2,0x7fffffff,0x80000000]:add('bad_pool_index_'+str(idx),lambda s,i=idx:s['name_index'][0].update(index=i))
add('pool_null',lambda s:s['pool'].__setitem__(0,None))
add('pool_limit_negative',lambda s:s.update(pool_limit=-1))
add('same_record_alias_names',lambda s:s['pool'].__setitem__(1,'left'))
add('distinct_records_same_key_field',lambda s:s['records']['right'].update(key_field=1))
add('reverse_direction_fallback',lambda s:s['entries'][0].update(left='42',right='41'))
add('case_sensitive_name_miss',lambda s:s['entries'][0].update(left='61'))
add('nul_suffix_ignored',lambda s:s['entries'][0].update(left='41007aff'))
add('no_send_if_equal',lambda s:s['entries'][0].update(cache=2))
for value in [0,1,2,4,0x10000,0x7fffffff,0x80000000,0xffffffff]:
 add(f'default_{value:08x}',lambda s,v=value:s['records']['left'].update(default_relation=v),epochs=2)
for expiry in [0,99,100,101,0x7fffffffffffffff,0x8000000000000000,0xffffffffffffffff]:
 for value in [0,2,4,0x80000000,0xffffffff]:
  add(f'override_{expiry:016x}_{value:08x}',lambda s,e=expiry,v=value:s.update(overrides=[{'key':pair_key(1,2),'value':v,'expiry':e}]),epochs=2)
add('expired_without_packet_still_erases',lambda s:(s['entries'][0].update(cache=2),s.update(overrides=[{'key':pair_key(1,2),'value':4,'expiry':100}])))
for now in [0,0x8000000000000000,0xffffffffffffffff]:
 add(f'signed_clock_{now:016x}',lambda s,n=now:s.update(clock=n,overrides=[{'key':pair_key(1,2),'value':4,'expiry':0xffffffffffffffff}]))
for ret in [0,1,-1,33]:add(f'send_returns_{ret}',None,send_return=ret,epochs=2)
add('entry_order_multiple',lambda s:s.update(entries=[{'left':'42','right':'41','cache':0},{'left':'41','right':'42','cache':0},{'left':'41','right':'42','cache':0xffffffff},{'left':'41','right':'42','cache':2}]))
add('same_pair_after_expiry_sees_erasure',lambda s:s.update(overrides=[{'key':pair_key(1,2),'value':4,'expiry':100}],entries=[{'left':'41','right':'42','cache':2},{'left':'42','right':'41','cache':0}]))
add('no_low16_mask_pair_collision',lambda s:(s['records']['left'].update(key_field=0),s['records']['right'].update(key_field=65536),s.update(overrides=[{'key':0,'value':7,'expiry':0}])))
add('signed_order_of_pair_ids',lambda s:(s['records']['left'].update(key_field=0xffffffff),s['records']['right'].update(key_field=2),s.update(overrides=[{'key':0x1ffff,'value':7,'expiry':0}])))
for n in [b'',bytes([0x80]),bytes([0xff]),bytes(range(1,64)),bytes([0xfe])*63]:
 h=n.hex()
 add('name_bytes_'+hashlib.sha256(n).hexdigest()[:12],lambda s,h=h:(s['entries'][0].update(left=h),s['name_index'][0].update(name=h)))
add('same_identity_preserves_expired_override',lambda s:(s['pool'].__setitem__(1,'left'),s.update(overrides=[{'key':pair_key(1,1),'value':9,'expiry':99}])))
add('seven_sends_continue_after_return_zero',lambda s:s.update(entries=[{'left':'41','right':'42','cache':0} for _ in range(7)]),send_return=0)
add('hash_collision_names_remain_distinct',lambda s:(s['entries'][0].update(left='01f0',right='0301'),s['name_index'][0].update(name='01f0'),s['name_index'][1].update(name='0301')))
r=random.Random(71013)
for i in range(128):
 a,b=r.getrandbits(32),r.getrandbits(32);val=r.getrandbits(32);exp=r.choice([0,99,100,101]);cache=r.choice([0,1,2,4,0xffffffff])
 add(f'random_{i:03}',lambda s,a=a,b=b,v=val,e=exp,c=cache:(s['records']['left'].update(key_field=a),s['records']['right'].update(key_field=b),s['entries'][0].update(cache=c),s.update(overrides=[{'key':pair_key(a,b),'value':v,'expiry':e}])),epochs=2)
hashes=[]
for b in range(256):
 for prefix in [b'',b'A',bytes([0xff])*15,bytes([0x80])*62]:
  raw=prefix+bytes([b]);hashes.append({'name_hex':raw.hex(),'hash32':name_hash(raw.hex())})
for i in range(256):
 raw=bytes(r.randrange(1,256) for _ in range(r.randrange(64)));hashes.append({'name_hex':raw.hex(),'hash32':name_hash(raw.hex())})
pairs=[]
ids=[0,1,2,0x7fff,0x8000,0xffff,0x10000,0x10001,0x7fffffff,0x80000000,0xffffffff]
for a in ids:
 for b in ids:pairs.append({'a':a,'b':b,'key':pair_key(a,b)})
(R/'scenarios.json').write_text(json.dumps(cases,indent=2)+'\n')
outputs={'scope':'Static-derived research oracle; not original GS execution/differential.','cases':[{'id':c['id'],'expected':run(c)} for c in cases],'hash_vectors':hashes,'pair_key_vectors':pairs}
raw=(json.dumps(outputs,sort_keys=True,separators=(',',':'))+'\n').encode();z=gzip.compress(raw,compresslevel=9,mtime=0);(R/'expected.json.gz').write_bytes(z)
sha=lambda b:hashlib.sha256(b).hexdigest()
manifest={'format':'gzip JSON, deterministic mtime=0','cases':len(cases),'hash_vectors':len(hashes),'pair_key_vectors':len(pairs),'compressed_bytes':len(z),'uncompressed_bytes':len(raw),'compressed_sha256':sha(z),'uncompressed_sha256':sha(raw),'source_model_sha256':sha((R/'source_model.py').read_bytes()),'scenarios_sha256':sha((R/'scenarios.json').read_bytes())}
(R/'ORACLE_MANIFEST.json').write_text(json.dumps(manifest,indent=2)+'\n');print(json.dumps(manifest,indent=2))
