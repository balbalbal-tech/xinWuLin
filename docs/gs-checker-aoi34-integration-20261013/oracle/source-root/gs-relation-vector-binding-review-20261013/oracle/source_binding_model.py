#!/usr/bin/env python3
"""Independent static-derived relation binding model, not GS execution/emulation.
Written from CONTRACT.json, original asm and reset SOURCE_MAP before new production.
"""
import copy,json,struct
from pathlib import Path
ROOT=Path(__file__).resolve().parent
MASK=(1<<32)-1

def signed(n,bits):
 n &= (1<<bits)-1
 return n-(1<<bits) if n>>(bits-1) else n

def cstr(h): return bytes.fromhex(h).split(b'\0')[0]
def h32(raw):
 x=0
 for p,v in enumerate(raw.split(b'\0')[0],1):
  x=(x+signed(v,8)*p)&MASK
  if x>=0x8000000b: x-=0x8000000b
  x=(-17*x)&MASK
 return x^0x12345678

def key32(a,b):
 hi=max(signed(a,32),signed(b,32));lo=min(signed(a,32),signed(b,32))
 return ((hi<<16)+lo)&MASK

def get(b,o,n):return int.from_bytes(b[o:o+n],'little')
def put(b,o,n,v):b[o:o+n]=(v% (1<<(8*n))).to_bytes(n,'little')

def resolve(s,name,t):
 t.append(['lookup_name',name.hex()])
 row=next((r for r in s['name_index'] if cstr(r['name'])==name),None)
 if row is None:t.append(['name_not_found',name.hex()]);return None
 i=signed(row['index'],32);t.append(['read_pool_index',i])
 if i<0:t.append(['pool_negative_index']);return None
 limit=signed(s['pool_limit'],32);t.append(['read_pool_limit',limit])
 if i>=limit:t.append(['pool_index_outside']);return None
 handle=s['pool'][i];t.append(['read_pool_item',i,handle]);return handle

def evaluate(s,a,b,t):
 t.append(['evaluate',a,b])
 if a==b:t.append(['same_record',4]);return 4
 x=s['records'][a]['key_field']&MASK;y=s['records'][b]['key_field']&MASK
 t.extend([['read_record_key',a,x],['read_record_key',b,y]])
 k=key32(x,y);t.append(['lookup_override',k]);row=next((r for r in s['overrides'] if r['key']&MASK==k),None)
 if row is not None:
  e=signed(row['expiry'],64);t.append(['read_expiry',e])
  active=e==0
  if e:
   now=signed(s['clock'],64);t.extend([['reread_expiry',e],['read_clock',now]]);active=e>now
  if active:
   v=row['value']&MASK;t.append(['read_override_value',v]);return v
  s['overrides'].remove(row);t.append(['erase_override',k])
 v=s['records'][a]['default_relation']&MASK;t.append(['read_record_default',a,v]);return v

def run(case):
 s=copy.deepcopy(case['source_state']);owners={r['token']:r['link'] for r in case['owners']}
 cs={c['id']:{'bytes':bytearray.fromhex(c['checker_hex']),'arena':bytearray.fromhex(c['arena_hex'])} for c in case['checkers']}
 reset=json.loads((ROOT/'reset-source-contract.json').read_text());steps=[]
 for op in case['operations']:
  t=[];packets=[];route_reads=[];sender_snapshots=[];c=cs[op.get('checker','A')];b=c['bytes'];arena=c['arena'];kind=op['kind']
  if kind=='slot7':
   owner=get(b,0x1a0,8);t.append(['read_owner_gate',owner!=0])
   if not owner:t.append(['return_owner_null'])
   else:
    link=signed(owners[owner],32);route_reads.append(['link',owner,link]);t.append(['read_link_gate',link])
    if link<0:t.append(['return_negative_link'])
    else:
     route_reads.append(['sender',case['sender_present']]);t.append(['read_sender_gate',case['sender_present']])
     if not case['sender_present']:t.append(['return_sender_null'])
     else:
      begin=get(b,0x150,8);cursor=begin;i=0;t.append(['read_vector_begin',begin])
      while True:
       finish=get(b,0x158,8);t.append(['read_vector_end',finish])
       if cursor==finish:break
       cache=get(arena,i*132+128,4);t.append(['read_cache_gate',i,cache])
       if signed(cache,32)>=0:
        left=bytes(arena[i*132:i*132+64]).split(b'\0')[0];right=bytes(arena[i*132+64:i*132+128]).split(b'\0')[0]
        a=resolve(s,left,t);d=resolve(s,right,t);v=evaluate(s,a,d,t) if a is not None and d is not None else 0
        if v==0:v=1;t.append(['normalize_to_one'])
        t.append(['read_cache_compare',i,get(arena,i*132+128,4)])
        if get(arena,i*132+128,4)!=v:
         put(arena,i*132+128,4,v);t.append(['write_cache',i,v]);t.append(['write_opcode',136])
         h1=h32(left);t.append(['hash_left',i,h1]);h2=h32(right);t.append(['hash_right',i,h2])
         current=get(arena,i*132+128,4);t.append(['read_cache_packet',i,current]);route_reads.append(['sender',case['sender_present']]);t.append(['read_sender_send',case['sender_present']])
         send_owner=get(b,0x1a0,8);t.append(['read_owner_send',send_owner!=0]);send_link=signed(owners[send_owner],32);route_reads.append(['link',send_owner,send_link]);t.append(['read_link_send',send_link])
         p=struct.pack('<BIII',136,h1,h2,current).hex();packets.append({'link':send_link,'length':13,'packet_hex':p});sender_snapshots.append({'checker_hex':b.hex(),'arena_hex':arena.hex(),'overrides':copy.deepcopy(s['overrides']),'packet_hex':p,'link':send_link});t.append(['send13',i,send_link,p]);t.append(['sender_normal_return',case.get('send_return',1)])
       i+=1;cursor+=132;t.append(['advance_entry',i])
      t.append(['return_slot'])
  elif kind in ('full_reset','partial_reset'):
   full=kind=='full_reset';fn='0x52f3a2' if full else '0x52fab2'
   if full:put(b,0x1a0,8,op['owner_token'])
   for row in reset['immediate_stores'][fn]:put(b,int(row['offset'],16),row['width'],row['value'])
   if full:
    put(b,0x158,8,get(b,0x150,8));b[0x17c:0x1a0]=bytes(36);b[0x168:0x17c]=bytes(20)
  elif kind=='set_active':put(b,0x158,8,get(b,0x150,8)+132*op['count'])
  elif kind=='set_owner':put(b,0x1a0,8,op['owner_token'])
  elif kind=='set_link':owners[op['token']]=op['link']
  elif kind=='set_default':s['records'][op['record']]['default_relation']=op['value']
  else:raise ValueError(kind)
  steps.append({'kind':kind,'checker':op.get('checker','A'),'trace':t,'packets':packets,'route_reads':route_reads,'sender_snapshots':sender_snapshots,'checkers':{cid:{'checker_hex':x['bytes'].hex(),'arena_hex':x['arena'].hex()} for cid,x in cs.items()},'overrides':copy.deepcopy(s['overrides'])})
 return {'id':case['id'],'steps':steps}
