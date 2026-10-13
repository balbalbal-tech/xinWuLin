#!/usr/bin/env python3
"""Freeze separate stable raw-memory inputs and adversarial read tapes.
Expected bytes are handwritten source-spec output, never candidate output.
"""
import copy, gzip, hashlib, json
from pathlib import Path
from spec_oracle import run, hx, GOT_VARIABLE, GOT_FUNCTION
HERE=Path(__file__).resolve().parent
B1=0x200000; B2=0x210000; G=0x300000; G2=0x310000; F=0x400000
NP=0x500000; NT=0x510000; N=0x600000; N2=0x610000
PP=0x700000; PT=0x710000; P1=0x800000; P2=0x810000; S1=0x900001; S2=0x900002

class Case:
 def __init__(self,id,op='builder34',category='normal-stable',count=3,route='Self'):
  self.d={'id':id,'class':category,'operation':op,'checker_hex':'','npc':hx(N),'command':hx(F+0x2950),'count':count,'route':route,'memory':[]}
  self.c=bytearray((i*73+0x2d)&255 for i in range(448)); self.m={}
  self.cp(0xa0,4,8 if op=='tick_empty8' else 9 if op=='tick_slot9' else 4)
  self.cp(0x1a0,8,B1); self.cp(0x1bc,1,count)
  for i,(t,v) in enumerate([(0x72,0xabcd),(0x72,0xffff),(0,0x8000),(0xffff,0),(0x72,0x1234)]):
   self.cp(0x1a8+4*i,2,t);self.cp(0x1aa+4*i,2,v)
  for i in range(10):self.cp(0x168+2*i,2,0)
  for a,w,v in [(B1+0x2fc,4,7),(B1+0x178,4,1),(B2+0x2fc,4,-2),(B2+0x178,4,2),
   (GOT_VARIABLE,8,G),(GOT_FUNCTION,8,F),(G+0x12a9e8,8,NP),(G+0x12a9e0,8,PP),(G+0x130b20,8,S1),
   (G2+0x12a9e8,8,NP),(G2+0x12a9e0,8,PP),(G2+0x130b20,8,S2),
   (NP,8,NT),(NP+8,4,3),(NT,8,0),(NT+8,8,N),(NT+16,8,N2),
   (N+8,4,0xfedcba98),(N+0x138,4,0x200),(N+0x13c,4,0),
   (N2+8,4,0x12345678),(N2+0x138,4,0x200),(N2+0x13c,4,1),
   (PP,8,PT),(PP+8,4,3),(PT,8,P1),(PT+8,8,P2),(PT+16,8,0),
   (P1+0x178,4,1),(P1+0x2fc,4,101),(P2+0x178,4,2),(P2+0x2fc,4,-17)]:self.mem(a,w,v)
  for i in range(10):self.mem(N+0x1c0+4*(0x191+i),4,0)
 def cp(self,o,w,v):self.c[o:o+w]=(v%(1<<(8*w))).to_bytes(w,'little');return self
 def mem(self,a,w,v):
  for i,b in enumerate((v%(1<<(8*w))).to_bytes(w,'little')):self.m[a+i]=b
  return self
 def drop(self,a,w):
  for i in range(w):self.m.pop(a+i,None)
  return self
 def tape(self,k,a,w,v=None,patch=None,fault=None):
  x={'read_index':k,'address':hx(a),'width':w}
  if v is not None:x['value_hex']=f'{v%(1<<(8*w)):0{2*w}x}'
  if patch:x['after_checker_patches']=patch
  if fault:x['fault']=fault
  self.d.setdefault('read_tape',[]).append(x);return self
 def finish(self):
  self.d['checker_hex']=self.c.hex()
  items=sorted(self.m.items());seg=[]
  for a,v in items:
   if not seg or a != seg[-1][0]+len(seg[-1][1]):seg.append([a,bytearray()])
   seg[-1][1].append(v)
  self.d['memory']=[{'address':hx(a),'hex':b.hex()} for a,b in seg]
  self.d['expected']=run(self.d)
  return self.d
cases=[]
def add(c):cases.append(c.finish());return cases[-1]
def patch(o,w,v):return {'offset':o,'hex':(v%(1<<(8*w))).to_bytes(w,'little').hex()}
def reads(c):return [x for x in c['expected']['events'] if x['event']=='read']
def find(c,a,occ=1):return [x['read_index'] for x in reads(c) if int(x['address'],16)==a][occ-1]

# Outer checker-to-NPC source chain. Pending bytes untouched on both early gates.
for v in [-2147483648,-1,0,1,2147483647]:add(Case(f'outer_link_{v}','outer_gate').mem(B1+0x2fc,4,v))
for idx in [-2147483648,-1,0,1,2,3,2147483647]:add(Case(f'outer_npc_index_{idx}','outer_gate').mem(B1+0x178,4,idx))
for cnt in [-2147483648,-1,0,1,2,2147483647]:add(Case(f'outer_pool_signed_count_{cnt}','outer_gate').mem(NP+8,4,cnt))
add(Case('outer_zero_entry','outer_gate').mem(NT+8,8,0))
add(Case('outer_npc_zero_index_is_valid','outer_gate').mem(B1+0x178,4,0).mem(NT,8,N))
add(Case('outer_negative_index_does_not_deref_zero_pool','outer_gate').mem(B1+0x178,4,-1).mem(G+0x12a9e8,8,0))
add(Case('outer_bound_same_as_resolved_owner','outer_gate').cp(0x1a0,8,P1))
add(Case('outer_rereads_bound_owner','outer_gate','read-tape-probe').tape(1,B1+0x2fc,4,patch=[patch(0x1a0,8,B2)]))
add(Case('outer_negative_link_keeps_invalid_slot_count','tick_empty8','new-boundary-probe',count=127).mem(B1+0x2fc,4,-1).cp(0xa0,4,-200))
add(Case('outer_missing_npc_keeps_invalid_slot_count','tick_empty8','new-boundary-probe',count=255).mem(NT+8,8,0).cp(0xa0,4,999))

# Whole owner leaf: own fresh flag, signed index, GOT/global before leaf negative gate.
for f in [0,1,0x100,0x200,0x201,0xffffffff]:add(Case(f'whole_flag_{f:08x}','whole_owner').mem(N+0x138,4,f))
for idx in [-2147483648,-1,0,1,2,3,2147483647]:add(Case(f'whole_index_{idx}','whole_owner').mem(N+0x13c,4,idx))
for cnt in [-1,0,1,2,2147483647]:add(Case(f'whole_count_{cnt}','whole_owner').mem(PP+8,4,cnt))

add(Case('whole_negative_index_does_not_deref_zero_pool','whole_owner').mem(N+0x13c,4,-1).mem(G+0x12a9e0,8,0))
c=Case('whole_null_npc_has_no_invented_gate','whole_owner','new-boundary-probe');c.d['npc']=hx(0);add(c)

# Full byte-order duplicate preservation, raw ID is neither an index nor translated.
for route in ['Self','Aoi']:
 for count in range(1,6):add(Case(f'builder_{route.lower()}_count{count}',count=count,route=route))
for raw in [0,1,0x7fffffff,0x80000000,0xffffffff]:add(Case(f'builder_rawid_{raw:08x}',route='Aoi').mem(N+8,4,raw))
for first in [0,-1,-2147483648,1,2147483647]:add(Case(f'self_first_owner178_{first}').mem(P1+0x178,4,first))
for link in [-2147483648,-1,0,2147483647]:add(Case(f'self_second_link_{link}').mem(P1+0x2fc,4,link))
for f in [0,1,0x400]:add(Case(f'self_outer_flag_{f:08x}').mem(N+0x138,4,f))
for idx in [-1,2,3]:add(Case(f'self_first_owner_null_index{idx}').mem(N+0x13c,4,idx))
for ret in [0,-1,1,2147483647]:
 c=Case(f'self_sender_return_{ret}');c.d['boundaries']={'direct_return':ret};add(c)
c=Case('aoi_whole_boundary_mutable_packet',route='Aoi');c.d['boundaries']={'aoi_packet_patches':[{'offset':0,'hex':'ee'},{'offset':9,'hex':'aabb'}]};add(c)
add(Case('aoi_ignores_zero_player_flag_and_owner',route='Aoi').mem(N+0x138,4,0).mem(PT,8,0))
add(Case('aoi_ignores_self_bound_owner_link',route='Aoi').mem(B1+0x2fc,4,-1))

# Read tape probes deliberately excluded from stable original-equivalence claim.
base=Case('_temporary').finish()
flag1=find(base,N+0x138,1);flag2=find(base,N+0x138,2);flag3=find(base,N+0x138,3)
add(Case('self_flag_disappears_at_first_whole',category='read-tape-probe').tape(flag2,N+0x138,4,0))
add(Case('self_flag_disappears_at_second_whole_no_null_gate',category='read-tape-probe').tape(flag3,N+0x138,4,0))
add(Case('self_second_resolver_different_owner_and_negative_link',category='read-tape-probe').tape(find(base,N+0x13c,2),N+0x13c,4,1))
add(Case('self_second_pool_null_has_no_second_gate',category='read-tape-probe').tape(find(base,PT,2),PT,8,0))
add(Case('self_first_and_second_pool_entries_differ',category='read-tape-probe').tape(find(base,PT,2),PT,8,P2))
add(Case('self_sender_captured_before_second_global_changes',category='read-tape-probe').tape(find(base,GOT_VARIABLE,3),GOT_VARIABLE,8,G2))
add(Case('raw_id_read_before_active_pair_copy',category='read-tape-probe').tape(1,N+8,4,patch=[patch(0x1a8,2,0xbeef),patch(0x1aa,2,0x7654)]))
add(Case('same_npc_kept_when_checker_owner_changes_during_builder',category='read-tape-probe').tape(1,N+8,4,patch=[patch(0x1a0,8,B2)]))
add(Case('active_pairs_copied_before_self_gate',category='read-tape-probe').tape(flag1,N+0x138,4,patch=[patch(0x1a8,2,0xbeef),patch(0x1aa,2,0x7654)]))
add(Case('builder_uses_count_argument_not_live_byte',category='read-tape-probe').tape(1,N+8,4,patch=[patch(0x1bc,1,5)]))
for op in ['dispatch34','tick_empty8']:
 c=Case(f'{op}_fresh_globalfunction',op);add(c)
 c=Case(f'{op}_globalfunction_fault_keeps_count',op,'new-boundary-probe'); d=c.finish();k=find(d,GOT_FUNCTION); c.tape(k,GOT_FUNCTION,8,fault='NEW_INJECTED_READ_FAULT');add(c)
 c=Case(f'{op}_direct_throw_keeps_count',op,'new-boundary-probe');c.d['boundaries']={'direct_throw':True};add(c)
for count in [0,1,2,3,4,5,6,127,128,255]:add(Case(f'tick8_signed_count_raw{count}','tick_empty8','normal-stable' if count<=5 else 'new-boundary-probe',count=count))
add(Case('tick8_filtered_builder_normal_return_clears_count','tick_empty8').mem(N+0x138,4,0))
c=Case('tick8_sender_minus1_still_clears_count','tick_empty8');c.d['boundaries']={'direct_return':-1};add(c)
c=Case('tick8_diagnostic_throw_keeps_count','tick_empty8','new-boundary-probe',count=6);c.d['boundaries']={'diagnostic_throw':True};add(c)

# Slot9 raw-memory adapter, actual default-global algorithm and prefix state, never fake append.
for count in range(6):add(Case(f'slot9_all_equal_count{count}','slot9',count=count))
add(Case('slot9_null_npc_no_reads','slot9').mem(N+0x138,4,0)) # explicit identity below
cases[-1]['npc']=hx(0);cases[-1]['expected']=run(cases[-1])
for idx in [-1,2,3]:add(Case(f'slot9_whole_null_result_ignored_index{idx}','slot9').mem(N+0x13c,4,idx))
for count in [0,1,4,5]:
 c=Case(f'slot9_all_dirty_count{count}','slot9',count=count)
 for i in range(10):c.mem(N+0x1c0+4*(0x191+i),4,i+1)
 add(c)
for value in [0x0000ffff,0xffffffff,0x00010000,0x80000000]:
 c=Case(f'slot9_signed_cache_compare_{value:08x}','slot9',count=0).cp(0x168,2,0xffff).mem(N+0x1c0+4*0x191,4,value);add(c)
c=Case('slot9_dirty_second_read_reverts_still_appends','slot9','read-tape-probe',count=0).mem(N+0x1c0+4*0x191,4,7);tmp=c.finish();a=N+0x1c0+4*0x191;c.tape(find(tmp,a,2),a,4,0);add(c)
c=Case('slot9_whole_rechecks_flag_then_loop_continues','slot9','read-tape-probe',count=0);tmp=c.finish();c.tape(find(tmp,N+0x138,2),N+0x138,4,0);add(c)
c=Case('tick9_real_dirty_prefix_wrap0_self','tick_slot9',count=0)
for i in range(10):c.mem(N+0x1c0+4*(0x191+i),4,i+1)
add(c)
c=Case('slot9_source_fault_after_two_commits','slot9','new-boundary-probe',count=0)
for i in range(3):c.mem(N+0x1c0+4*(0x191+i),4,i+1)
tmp=c.finish();a=N+0x1c0+4*(0x191+2);c.tape(find(tmp,a),a,4,fault='NEW_INJECTED_READ_FAULT');add(c)

assert len({c['id'] for c in cases})==len(cases)
payload={'schema':'gs-checker-routing-oracle-v1','provenance':'Independent handwritten source spec from frozen original ELF assembly, no candidate production import or execution','classes':{'normal-stable':'Raw memory stable; supported ordinary bytes/state and synchronous normal boundaries','read-tape-probe':'Adversarial call-order/alias probe, expressly outside stable normal equivalence','new-boundary-probe':'Managed instrumentation/fault/abnormal-count probes; not native C++ exception/corruption safety'},'cases':cases}
raw=(json.dumps(payload,ensure_ascii=False,separators=(',',':'))+'\n').encode()
with (HERE/'oracle-fixtures.json.gz').open('wb') as f:
 with gzip.GzipFile(filename='',mode='wb',fileobj=f,mtime=0) as z:z.write(raw)
freeze={'schema':payload['schema'],'cases':len(cases),'class_counts':{k:sum(c['class']==k for c in cases) for k in payload['classes']},'uncompressed_bytes':len(raw),'uncompressed_sha256':hashlib.sha256(raw).hexdigest(),'gzip_sha256':hashlib.sha256((HERE/'oracle-fixtures.json.gz').read_bytes()).hexdigest(),'independent_spec_sha256':hashlib.sha256((HERE/'spec_oracle.py').read_bytes()).hexdigest(),'generator_sha256':hashlib.sha256(Path(__file__).read_bytes()).hexdigest(),'production_changed':False,'sdk_used':False,'native_executed_or_emulated':False,'network_recipients_implemented':False}
(HERE/'ORACLE_FREEZE.json').write_text(json.dumps(freeze,indent=2)+'\n')
(HERE/'CASE_INDEX.json').write_text(json.dumps([{'id':c['id'],'class':c['class'],'operation':c['operation'],'raw_reads':len(reads(c)),'boundaries':[e['event'] for e in c['expected']['events'] if e['event']!='read'],'error':c['expected']['error']} for c in cases],indent=2)+'\n')
print(json.dumps(freeze,indent=2))
