#!/usr/bin/env python3
import copy,json,hashlib
from pathlib import Path
from source_binding_model import run,put,key32
R=Path(__file__).resolve().parent;W=R.parents[1]
old=json.loads((W/'gs-slot7-readiness-20261013/oracle/scenarios.json').read_text())
def checker(entries,cid='A',active=None,begin=0x17000300,token=0x1de1234000,generation=19):
 b=bytearray(((i*37+53)%256) for i in range(448));put(b,0xa0,4,7);b[0x1bc]=5
 put(b,0x150,8,begin);put(b,0x158,8,begin+132*(len(entries) if active is None else active));put(b,0x160,8,begin+132*len(entries));put(b,0x1a0,8,token)
 a=bytearray()
 for e in entries:
  for name in (e['left'],e['right']):
   p=bytes.fromhex(name);p=p[:64];a+=p+bytes([0] if b'\0' not in p else [])+bytes([0xa7])*(64-len(p)-(0 if b'\0' in p else 1))
  a+=(e['cache']&0xffffffff).to_bytes(4,'little')
 return {'id':cid,'checker_hex':b.hex(),'begin_token':begin,'generation':generation,'arena_hex':a.hex()}
def bind_old(case):
 s=copy.deepcopy(case['state']);owner=s.get('owner');c=checker(s['entries'],token=0 if owner is None else 0x1de1234000)
 b=bytearray.fromhex(c['checker_hex']);put(b,0xa0,4,s['slot']);b[0x1bc]=s['pending']['count'];b[0x1a8:0x1bc]=bytes.fromhex(s['pending']['physical_hex']);c['checker_hex']=b.hex()
 return {'id':'legacy_'+case['id'],'source_state':{k:s[k] for k in ['name_index','pool_limit','pool','records','overrides','clock']},'owners':[] if owner is None else [{'token':0x1de1234000,'link':owner['link']}],'sender_present':s['sender_present'],'send_return':case.get('send_return',1),'checkers':[c],'operations':[{'kind':'slot7','checker':'A'} for _ in range(case.get('epochs',1))]}
cases=[bind_old(x) for x in old]
base=bind_old(old[0]);base['operations']=[]
def new(name,entries=None,active=None):
 c=copy.deepcopy(base);c['id']=name
 if entries is not None:c['checkers']=[checker(entries,active=active)]
 return c
def acts(c,*ops):
 c['operations']=[({'kind':x,'checker':'A'} if isinstance(x,str) else x) for x in ops];cases.append(c)
def setactive(n):return {'kind':'set_active','checker':'A','count':n}
def full(token=0x1de1234000):return {'kind':'full_reset','checker':'A','owner_token':token}
ent=[{'left':'41','right':'42','cache':0},{'left':'42','right':'41','cache':0},{'left':'41','right':'41','cache':0}]
acts(new('partial_preserves_active_and_cache',ent),'slot7','partial_reset','slot7')
acts(new('full_reset_empty_retains_arena_then_reactivate',ent),'slot7',full(),'slot7',setactive(3),'slot7')
acts(new('full_reset_before_first_call_keeps_dirty_inactive',ent),full(),'slot7',setactive(3),'slot7')
acts(new('capacity_tail_stays_inactive',ent,1),'slot7','slot7',setactive(3),'slot7')
acts(new('partial_after_full_keeps_empty',ent),'slot7',full(),'partial_reset','slot7')
acts(new('full_reset_nonzero_owner_rebound',ent),'slot7',full(0xabcdee),setactive(3),{'kind':'set_default','checker':'A','record':'left','value':8},'slot7')
cases[-1]['owners'].append({'token':0xabcdee,'link':987})
acts(new('full_reset_null_owner_keeps_arena',ent),'slot7',full(0),'slot7',setactive(3),'slot7')
acts(new('shared_record_mutation_visible_next_epoch',ent),'slot7',{'kind':'set_default','checker':'A','record':'left','value':77},'slot7')
c=new('shared_expired_override_two_checkers',ent);c['source_state']['overrides']=[{'key':key32(1,2),'value':9,'expiry':100}];c['checkers'].append(checker([{'left':'42','right':'41','cache':0}],cid='B',begin=0x21000700));acts(c,{'kind':'slot7','checker':'A'},{'kind':'slot7','checker':'B'})
c=new('expired_override_even_cache_equal',ent[:1]);a=bytearray.fromhex(c['checkers'][0]['arena_hex']);put(a,128,4,2);c['checkers'][0]['arena_hex']=a.hex();c['source_state']['overrides']=[{'key':key32(1,2),'value':9,'expiry':100}];acts(c,'slot7','partial_reset','slot7')
c=new('negative_relation_survives_reset_reactivation',ent[:1]);c['source_state']['records']['left']['default_relation']=0x80000005;acts(c,'slot7','slot7',full(),setactive(1),'slot7')
c=new('no_five_pair_capacity_limit',ent*4);c['send_return']=-1;acts(c,'slot7','slot7')
c=new('zero_capacity_zero_tokens',[]);b=bytearray.fromhex(c['checkers'][0]['checker_hex']);b[0x150:0x168]=bytes(24);c['checkers'][0]['checker_hex']=b.hex();c['checkers'][0]['begin_token']=0;acts(c,'slot7',full(),'slot7')
c=new('high_opaque_tokens_are_not_addresses',ent);c['checkers']=[checker(ent,begin=0xe010000000000001)];acts(c,'slot7','partial_reset','slot7',full())
c=new('epoch_owner_and_link_reads_use_live_shared_bytes',ent);c['owners'].append({'token':0x999ab,'link':111});acts(c,'slot7',{'kind':'set_owner','checker':'A','owner_token':0x999ab},{'kind':'set_default','checker':'A','record':'left','value':93},{'kind':'set_link','checker':'A','token':0x999ab,'link':333},'slot7')
(R/'binding_cases.json').write_text(json.dumps(cases,indent=2)+'\n')
expected=[run(c) for c in cases];(R/'binding_expected.json').write_text(json.dumps(expected,indent=2)+'\n')
print(json.dumps({'cases':len(cases),'legacy_cases':len(old),'steps':sum(len(c['operations']) for c in cases),'new_cases':len(cases)-len(old),'packets':sum(len(s['packets']) for c in expected for s in c['steps'])},indent=2))
