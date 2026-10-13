#!/usr/bin/env python3
"""Deterministic independent specification fixtures; no GS/production execution.
One gzip artifact only; uncompressed canonical bytes are hashed while streamed.
"""
from pathlib import Path
import copy,gzip,hashlib,json,random,struct
from spec_oracle import baseline,Spec,evaluate,port,ORDER,TYPES,MASKS
R=Path(__file__).resolve().parent
BASES={'GOT':0,'G':0x1f67ea0,'F':0x210aec0,'T':0x1e95560,'N':0x100000,'P':0x200000,'Q':0x300000,'Q2':0x310000,'PM':0x400000,'PA':0x401000,'NM':0x500000,'NA':0x501000,'VN0':0x700000,'VN1':0x710000,'VN2':0x720000,'P2':0x900000}
def address(p):
 obj,kind,off=p.split(':');return BASES[obj]+int(off,16)
def width(p):return 8 if ':ptr:' in p else int(p.split(':')[1][1:])//8
def val(v):return 0 if v is None else BASES[v] if isinstance(v,str) else v
def setv(c,obj,kind,off,*values):c['memory'][port(obj,kind,off)]=list(values)
def attr(c,k,*v):setv(c,'N','u32',0x1c0+4*k,*v)
def stagevalue(c,i,v):
 if i==0:setv(c,'N','u32',0x1448,4 if v else 0)
 elif i in (1,3,5,6,9,10,13,14,15):attr(c,{1:0x2d,3:0x67,5:0xa8,6:0xc1,9:0x105,10:0x106,13:0x17c,14:0x17d,15:0x17e}[i],v)
 elif i in (2,8,7,11):attr(c,{2:0x99,8:0xa0,7:0xbd,11:0xe3}[i],v)
 elif i==4:setv(c,'N','u8',0xd3,v&0xff)
 elif i==12:setv(c,'P','u32',0x5fd8,v)
 else:setv(c,'VN1','u32',{16:0x19dc,17:0x19e0}[i],v)
def rec(c,name,group):
 pre=Spec(c).fullstate().hex();out=evaluate(c)
 # The already recovered Indexed append primitive owns its default type table.
 # Preserve original helper table reads in independent spec, omit them from caller port API.
 obs=[o for o in out['observations'] if not (o['port'].startswith('T:') or o['port']==port('GOT','ptr',0x1e8d988))]
 tapes=[{'address':address(p),'width_bytes':width(p),'values':[val(x) for x in t]} for p,t in sorted(c['memory'].items()) if not (p.startswith('T:') or p==port('GOT','ptr',0x1e8d988))]
 mutations=[{'address':address(m['port']),'width_bytes':width(m['port']),'occurrence':m['occurrence'],'cache_writes':m['cache_writes']} for m in c.get('mutations',[])]
 return {'name':name,'group':group,'npc_address':val(c.get('npc','N')),'checker_hex_before':pre,'read_tapes':tapes,'mutations':mutations,'expected_checker_hex_after':out['checker_hex_after'],'expected_source_reads':[{'address':address(o['port']),'width_bytes':width(o['port']),'value':val(o['value']),'checker_hex_before':o['checker_hex_before']} for o in obs],'expected_checked_indices':out['stages_checked'],'expected_rejected_index':out['rejected_index']}
def cases():
 c=baseline();c['npc']=None;c['memory']={};yield rec(c,'null_npc_no_read','entry')
 for count in range(6):
  c=baseline();c['state']['count']=count;yield rec(c,f'clean_count_{count}','capacity')
  for i in ORDER:
   c=baseline();c['state']['count']=count;stagevalue(c,i,1);yield rec(c,f'only_dirty_{i}_count_{count}','capacity')
  c=baseline();c['state']['count']=count
  for i in ORDER:stagevalue(c,i,1)
  yield rec(c,f'all_dirty_count_{count}','capacity')
 # All35 source inputs influencing values tested with independent full-width boundary tapes.
 values=[0,1,0x7fff,0x8000,0xffff,0x10000,0x7fffffff,0x80000000,0xffff7fff,0xffff8000,0xffffffff]
 attrs=[0x2d,0x67,0x9a,0x99,0xa8,0xc1,0x9f,0xa0,0xbd,0x105,0x106,0xe3,0xe5,0x17c,0x17d,0x17e]
 for a in attrs:
  for v in values:
   c=baseline();attr(c,a,v);yield rec(c,f'attr_{a:x}_{v:08x}','width_arithmetic')
 for off in [0x6008,0x5fd8,0x5fdc]:
  for v in values:
   c=baseline();setv(c,'P','u32',off,v);yield rec(c,f'owner_{off:x}_{v:08x}','width_arithmetic')
 for hi in [0,1,0x7f,0x80,0xff]:
  for lo in [0,1,0x7f,0x80,0xff]:
   c=baseline();setv(c,'N','u8',0xd2,hi);setv(c,'N','u8',0xd3,lo);yield rec(c,f'signed_bytes_{hi:02x}_{lo:02x}','width_arithmetic')
 for i in (1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17):
  for cache in [0x7fff,0x8000,0xffff]:
   c=baseline();c['state']['cache'][i]=cache;stagevalue(c,i,cache);yield rec(c,f'word_compare_{i}_{cache:04x}','word_compare')
 for i in [14,15]:
  for x in [0xf0000,0xf0fff,0xfff0ffff,0x80000,0x807ff,0xf000,0x100000,0xffffffff]:
   c=baseline();stagevalue(c,i,x);yield rec(c,f'compression_{i}_{x:08x}','width_arithmetic')
 # Every flag bit, ignored bits, true-byte equality and per-mask dynamic observations.
 for j,(mask,out) in enumerate(MASKS):
  c=baseline();setv(c,'N','u32',0x1448,mask);yield rec(c,f'flag_mask_{mask:x}','flags')
 for raw in [0xffffffff,0x10000,0x40000000,0x10000000]:
  c=baseline();setv(c,'N','u32',0x1448,raw);yield rec(c,f'flag_other_{raw:x}','flags')
 for d1 in [0,1,2,0xff]:
  for d in [0,1,0xffffffff]:
   c=baseline();setv(c,'N','u8',0xd1,d1);setv(c,'N','u32',0x19d8,d);yield rec(c,f'flag_special_{d1}_{d:x}','flags')
 c=baseline();setv(c,'N','u32',0x1448,*[m for m,o in MASKS]);setv(c,'N','u8',0xd1,1);setv(c,'N','u32',0x19d8,1);yield rec(c,'flags_every_read_distinct_all_bits','flags')
 c=baseline();setv(c,'N','u32',0x1448,*[m if j%2 else 0 for j,(m,o) in enumerate(MASKS)]);yield rec(c,'flags_alternating_reads','flags')
 # Conditional rereads, including second value reverting to old cache; no second compare.
 for i,a in [(8,0xa0),(9,0x105),(10,0x106),(13,0x17c)]:
  for count in [0,4,5]:
   for first,second in [(0,99),(1,0),(1,2),(0x8000,0xffff),(0xffffffff,0x10000)]:
    c=baseline();c['state']['count']=count;attr(c,a,first,second);yield rec(c,f'reread_{i}_c{count}_{first:x}_{second:x}','conditional_reread')
 c=baseline();attr(c,0x9f,1,2);attr(c,0xa0,3,4);yield rec(c,'reread_both_inputs_index8','conditional_reread')
 # Safe original prefixes with a null owner result; rejection before first owner field.
 owner_modes=[('outer_nonplayer',('flag',[0])),('inner_nonplayer',('flag',[0x200,0])),('negative_index',('index',[0xffffffff])),('index_eq_length',('index',[4])),('null_entry',('index',[2])),('negative_length',('length',[0xffffffff]))]
 for name,(which,tape) in owner_modes:
  c=baseline();c['state']['count']=5;c['state']['cache'][0]=1
  if which=='flag':setv(c,'N','u32',0x138,*tape)
  elif which=='index':setv(c,'N','u32',0x13c,*tape)
  else:setv(c,'PM','u32',8,*tape)
  yield rec(c,'safe_prefix_'+name,'owner_branch')
 # Player mapping identity must drive fields, independent of checker owner bytes.
 c=baseline();setv(c,'PA','ptr',8,'P2')
 for p,t in list(c['memory'].items()):
  if p.startswith('P:'):c['memory']['P2:'+p.split(':',1)[1]]=copy.deepcopy(t)
 setv(c,'P2','u32',0x6008,3);setv(c,'P2','u32',0x5fd8,4);setv(c,'P2','u32',0x5fdc,5)
 yield rec(c,'owner_from_reverse_map_not_checker','owner_branch')
 # VIP fully distinct object/NPC identities and all safe early branches.
 for i,off in [(16,0x19dc),(17,0x19e0)]:
  for v in values:
   c=baseline();setv(c,'VN1','u32',off,v);yield rec(c,f'vip_value_{i}_{v:08x}','vip')
  for idx in [0,0xffffffff,4,3,0x7fffffff]:
   c=baseline();setv(c,'Q','u32',0x178,idx);c['state']['cache'][i]=7;yield rec(c,f'vip_index_{i}_{idx:x}','vip')
 c=baseline();setv(c,'P','ptr',0x92aa0,None);c['state']['cache'][16:18]=[7,8];yield rec(c,'vip_internal_null','vip')
 c=baseline();setv(c,'Q','u32',0x178,1,0,1,0);setv(c,'VN0','u32',0x19dc,0x1234);setv(c,'VN0','u32',0x19e0,0x5678);yield rec(c,'vip_positive_then_zero_index_is_lookup_zero','vip')
 c=baseline();setv(c,'Q','u32',0x178,1,0xffffffff,1,0xffffffff);yield rec(c,'vip_positive_then_negative_lookup','vip')
 c=baseline();setv(c,'P','ptr',0x92aa0,'Q','Q','Q2','Q2');setv(c,'Q2','u32',0x178,2);setv(c,'VN1','u32',0x19dc,0x12348000);setv(c,'VN2','u32',0x19e0,0xabcdffff);yield rec(c,'vip_each_stage_different_q_and_npc','vip')
 c=baseline();setv(c,'P','ptr',0x92aa0,'Q','Q2','Q','Q2');setv(c,'Q2','u32',0x178,2);setv(c,'VN2','u32',0x19dc,7);setv(c,'VN2','u32',0x19e0,8);yield rec(c,'vip_internal_pointer_second_read_used','vip')
 # Randomized raw32 values, separate per-read tapes and capacities; supported pointers only.
 rnd=random.Random(0x5318ce)
 for k in range(320):
  c=baseline();c['state']['count']=rnd.randrange(6);c['state']['cache']=[rnd.randrange(0x10000) for _ in range(18)]
  for a in attrs:attr(c,a,rnd.getrandbits(32),rnd.getrandbits(32))
  for off in [0x6008,0x5fd8,0x5fdc]:setv(c,'P','u32',off,rnd.getrandbits(32))
  setv(c,'N','u32',0x1448,*[rnd.getrandbits(32) for _ in range(13)])
  for off in [0xd1,0xd2,0xd3]:setv(c,'N','u8',off,rnd.randrange(256))
  setv(c,'N','u32',0x19d8,rnd.getrandbits(32))
  for who in ['VN0','VN1','VN2']:
   for off in [0x19dc,0x19e0]:setv(c,who,'u32',off,rnd.getrandbits(32))
  # Most random all-dirty cases stop early; later-stage targeted randomized cases below.
  yield rec(c,f'random_raw_tapes_{k}','random')
 for k in range(180):
  c=baseline();i=ORDER[k%18];v=rnd.getrandbits(32);stagevalue(c,i,v);c['state']['count']=rnd.randrange(6);c['state']['cache'][i]=rnd.randrange(65536);yield rec(c,f'random_isolated_{k}','random')
 # Instrumentation-only mutations distinguish source-first from cache-first.
 for i,a in [(1,0x2d),(3,0x67),(2,0x9a),(5,0xa8),(6,0xc1),(8,0x9f),(7,0xbd),(9,0x105),(10,0x106),(11,0xe3),(13,0x17c),(14,0x17d),(15,0x17e)]:
  for count in [0,5]:
   c=baseline();c['state']['count']=count;stagevalue(c,i,1)
   c['mutations']=[{'port':port('N','u32',0x1c0+4*a),'occurrence':0,'cache_writes':[[i,1]]}]
   yield rec(c,f'probe_cache_order_{i}_count_{count}','instrumentation_only')
 for i,obj,kind,off in [(0,'N','u32',0x1448),(4,'N','u8',0xd3),(12,'P','u32',0x5fd8),(16,'VN1','u32',0x19dc),(17,'VN1','u32',0x19e0)]:
  c=baseline();stagevalue(c,i,1);newcache=2 if i==0 else 1;c['mutations']=[{'port':port(obj,kind,off),'occurrence':0,'cache_writes':[[i,newcache]]}];yield rec(c,f'probe_cache_order_{i}','instrumentation_only')
 # First differing value then second source-read mutation cannot cancel selected append.
 for i,a in [(8,0xa0),(9,0x105),(10,0x106),(13,0x17c)]:
  c=baseline();attr(c,a,1,2);c['mutations']=[{'port':port('N','u32',0x1c0+4*a),'occurrence':1,'cache_writes':[[i,2]]}];yield rec(c,f'probe_second_read_no_recompare_{i}','instrumentation_only')

# Hand-computed anchors are checked before publishing any specification outputs.
a=baseline();a['npc']=None;a['memory']={};assert evaluate(a)['events']==[]
a=baseline();setv(a,'N','u8',0xd2,1);setv(a,'N','u8',0xd3,255);assert evaluate(a)['state']['cache'][4]==255
for raw,cache,expected_count in [(0x8000,0x8000,1),(0xffff8000,0x8000,0),(0xffff,0xffff,1),(0xffffffff,0xffff,0)]:
 a=baseline();attr(a,0x2d,raw);a['state']['cache'][1]=cache;assert evaluate(a)['state']['count']==expected_count
for i,aidx in [(8,0xa0),(9,0x105),(10,0x106),(13,0x17c)]:
 a=baseline();attr(a,aidx,1,0);o=evaluate(a);assert o['state']['count']==1 and o['state']['pairs'][0]==[TYPES[i],0]
a=baseline();setv(a,'N','u32',0x1448,*[m for m,o in MASKS]);setv(a,'N','u8',0xd1,1);setv(a,'N','u32',0x19d8,1);assert evaluate(a)['state']['cache'][0]==32767
# Stream compact canonical bytes directly into deterministic gzip; no raw large file.
path=R/'oracle-fixtures.json.gz';h=hashlib.sha256();size=0;counts={};total=0
with path.open('wb') as f,gzip.GzipFile(filename='',mode='wb',fileobj=f,mtime=0,compresslevel=9) as g:
 def emit(x):
  global size
  data=x.encode();h.update(data);size+=len(data);g.write(data)
 emit('{"schema":"gs-slot0-raw-read-v1","indexed_table_boundary":"Existing Indexed helper owns default table; original table reads excluded from caller external source port.","cases":[')
 for case in cases():
  if total:emit(',')
  emit(json.dumps(case,ensure_ascii=False,sort_keys=True,separators=(',',':')));total+=1;counts[case['group']]=counts.get(case['group'],0)+1
 emit(']}\n')
meta={'schema':'gs-slot0-raw-read-v1','case_count':total,'groups':counts,'gzip_file':path.name,'gzip_bytes':path.stat().st_size,'gzip_sha256':hashlib.sha256(path.read_bytes()).hexdigest(),'uncompressed_bytes':size,'uncompressed_sha256':h.hexdigest(),'spec_sha256':hashlib.sha256((R/'spec_oracle.py').read_bytes()).hexdigest(),'generator_sha256':hashlib.sha256(Path(__file__).read_bytes()).hexdigest(),'contract_sha256':hashlib.sha256((R/'CONTRACT.json').read_bytes()).hexdigest(),'source_evidence_sha256':hashlib.sha256((R/'SOURCE_EVIDENCE.json').read_bytes()).hexdigest(),'production_read_before_freeze':False,'gs_execution_or_isa_emulation':False,'normal_equal_claim':'Mathematical reference derived solely from pinned static source; not native GS runtime oracle','instrumentation_only':'Cache mutation callback probes test read ordering; outside ordinary serial unaliased GS normal domain','opaque_object_bases':BASES}
(R/'ORACLE_FREEZE.json').write_text(json.dumps(meta,ensure_ascii=False,indent=2)+'\n');print(json.dumps(meta,ensure_ascii=False,indent=2))
