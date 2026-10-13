#!/usr/bin/env python3
"""Additional independent multi-round mathematical fixtures; never touches production."""
import copy,gzip,hashlib,json,struct
from pathlib import Path
from spec_oracle import baseline,Spec,evaluate,port,ORDER,TYPES
R=Path(__file__).resolve().parent
BASES=json.loads((R/'ORACLE_FREEZE.json').read_text())['opaque_object_bases']
def addr(p):o,k,x=p.split(':');return BASES[o]+int(x,16)
def width(p):return 8 if ':ptr:' in p else int(p.split(':')[1][1:])//8
def value(v):return 0 if v is None else BASES[v] if isinstance(v,str) else v
def setv(c,o,k,x,v):c['memory'][port(o,k,x)]=[v]
def attr(c,i,v):setv(c,'N','u32',0x1c0+4*i,v)
def dirty(c,i,v=1):
 if i==0:setv(c,'N','u32',0x1448,4)
 elif i==4:setv(c,'N','u8',0xd3,v&255)
 elif i==12:setv(c,'P','u32',0x5fd8,v)
 elif i in (16,17):setv(c,'VN1','u32',0x19dc+(i-16)*4,v)
 else:attr(c,{1:0x2d,2:0x99,3:0x67,5:0xa8,6:0xc1,7:0xbd,8:0xa0,9:0x105,10:0x106,11:0xe3,13:0x17c,14:0x17d,15:0x17e}[i],v)
class Chain:
 def __init__(self,name,c):self.name=name;self.c=c;self.initial=Spec(c).fullstate().hex();self.steps=[]
 def run(self,name):
  c=self.c;pre=Spec(c).fullstate().hex();out=evaluate(c)
  obs=[x for x in out['observations'] if not(x['port'].startswith('T:') or x['port']==port('GOT','ptr',0x1e8d988))]
  self.steps.append({'op':'run','name':name,'npc_address':value(c.get('npc','N')),'checker_hex_before':pre,'read_tapes':[{'address':addr(p),'width_bytes':width(p),'values':[value(v) for v in vals]} for p,vals in sorted(c['memory'].items()) if not(p.startswith('T:') or p==port('GOT','ptr',0x1e8d988))],'mutations':[],'expected_checker_hex_after':out['checker_hex_after'],'expected_source_reads':[{'address':addr(o['port']),'width_bytes':width(o['port']),'value':value(o['value']),'checker_hex_before':o['checker_hex_before']} for o in obs],'expected_checked_indices':out['stages_checked'],'expected_rejected_index':out['rejected_index']})
  c['state']=out['state'];c['checker_hex']=out['checker_hex_after']
 def writes(self,name,writes):
  pre=Spec(self.c).fullstate();b=bytearray(pre)
  for w in writes:
   x=w['value'];b[w['offset']:w['offset']+w['width_bytes']]=x.to_bytes(w['width_bytes'],'little')
  self.steps.append({'op':'external_state_writes','name':name,'writes':writes,'checker_hex_before':pre.hex(),'expected_checker_hex_after':b.hex()})
  self.c['checker_hex']=b.hex();self.c['state']={'cache':list(struct.unpack_from('<18H',b,0x17c)),'count':b[0x1bc],'pairs':[list(struct.unpack_from('<HH',b,0x1a8+4*i)) for i in range(5)]}
 def drain(self):self.writes('drain_count_only',[{'offset':0x1bc,'width_bytes':1,'value':0}])
 def partial(self):
  con=json.loads((R/'../gs-attribute-helper-closure-20261013/init/INIT_CONTRACT.json').read_text());self.writes('partial_reset_recovered_state_writes',[{'offset':int(x['offset'],16),'width_bytes':x['width'],'value':x['value']} for x in con['explicit_stores']['0x52fab2']])
 def full(self):
  # Complete recovered scalar/bulk writes and relation finish=begin. Method table unchanged.
  con=json.loads((R/'../gs-attribute-helper-closure-20261013/init/INIT_CONTRACT.json').read_text());w=[{'offset':int(x['offset'],16),'width_bytes':x['width'],'value':x['value']} for x in con['explicit_stores']['0x52f3a2']]
  w.insert(0,{'offset':0x1a0,'width_bytes':8,'value':BASES['P']})
  begin=int.from_bytes(Spec(self.c).fullstate()[0x150:0x158],'little');w.append({'offset':0x158,'width_bytes':8,'value':begin})
  for x in con['bulk_zero']:w.append({'offset':int(x['offset'],16),'width_bytes':x['size'],'value':0})
  self.writes('full_reset_recovered_state_writes',w)
 def result(self):return {'name':self.name,'checker_hex_initial':self.initial,'steps':self.steps}
chains=[]
c=baseline()
for i in ORDER:dirty(c,i)
z=Chain('all18_four_batches_then_clean',c)
for i in range(5):z.run(f'round{i}');z.drain()
chains.append(z.result())
c=baseline()
for i in [1,3,2,5,6,8]:dirty(c,i,0x8000)
z=Chain('signed_word_repeat_starves_later_dirty_stage',c)
for i in range(4):z.run(f'round{i}');z.drain()
chains.append(z.result())
c=baseline()
for i in ORDER:dirty(c,i)
c['state']['cache']=[2 if i==0 else 1 for i in range(18)];c['state']['count']=2
z=Chain('partial_reset_only_three_broadcast_caches_retains_count_pairs',c);z.run('initial_clean_count2');z.partial();z.run('three_appends_reach5_continue_equal_tail');z.drain();z.run('clean_again');chains.append(z.result())
c=baseline();c['state']['cache']=[i+1 for i in range(18)];c['state']['count']=3
# Wellformed empty relation container to keep the complete reset setup within ordinary memory domain.
b=bytearray(Spec(c).fullstate());b[0x150:0x168]=bytes(24);c['checker_hex']=b.hex()
z=Chain('full_reset_zero_sources_no_forced_fullsend',c);z.full();z.run('all_zero_after_full_reset');chains.append(z.result())
c=baseline();dirty(c,1,0x8000);z=Chain('raw32_transition_resolves_signed_word_repeat',c);z.run('positive8000_dirty');z.drain();z.run('same_positive8000_dirty_again');z.drain();attr(c,0x2d,0xffff8000);z.run('negative8000_matches_cache_no_append');z.drain();chains.append(z.result())
c=baseline();c['state']['count']=4;dirty(c,16,0x12348000);dirty(c,17,0xabcdef01);z=Chain('vip_lowword_prefix_reject_then_recover',c);z.run('vip16_accept_count4_vip17_reject');z.drain();z.run('vip16_unchanged_lowword_vip17_accept');z.drain();setv(c,'VN1','u32',0x19dc,0xffff8000);setv(c,'VN1','u32',0x19e0,0x1234ef01);z.run('only_high_bits_change_no_append');chains.append(z.result())
c=baseline();c['state']['count']=3;c['npc']=None;z=Chain('null_npc_preserves_pending_then_valid_npc',c);z.run('null');c['npc']='N';dirty(c,1);z.run('valid_one_append_count4');z.drain();z.run('valid_clean');chains.append(z.result())
out={'schema':'gs-slot0-raw-read-chains-v1','notes':'external_state_writes are test setup operations; no claim caller implements reset/drain. Each run must use carried 448B state, not reset from fixture. All source tapes restart per run.','chains':chains}
raw=(json.dumps(out,ensure_ascii=False,sort_keys=True,separators=(',',':'))+'\n').encode();p=R/'oracle-chains.json.gz'
with p.open('wb') as f,gzip.GzipFile(filename='',mode='wb',fileobj=f,mtime=0,compresslevel=9) as g:g.write(raw)
meta={'schema':out['schema'],'chains':len(chains),'steps':sum(len(c['steps']) for c in chains),'run_steps':sum(sum(s['op']=='run' for s in c['steps']) for c in chains),'gzip_file':p.name,'gzip_bytes':p.stat().st_size,'gzip_sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'uncompressed_bytes':len(raw),'uncompressed_sha256':hashlib.sha256(raw).hexdigest(),'spec_sha256':hashlib.sha256((R/'spec_oracle.py').read_bytes()).hexdigest(),'generator_sha256':hashlib.sha256(Path(__file__).read_bytes()).hexdigest(),'production_read_before_freeze':False}
(R/'CHAIN_FREEZE.json').write_text(json.dumps(meta,indent=2)+'\n');print(json.dumps(meta,indent=2))
