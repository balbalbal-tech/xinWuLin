#!/usr/bin/env python3
"""Independent mathematical slot0 specification, for future pure-core comparison only.
Never reads, loads, executes, decodes or emulates GS/ELF instructions. No production imports.
Symbolic typed read ports preserve source identity and every non-stack read. A read tape
repeats its final value. Invalid/unsafe dereferences are outside the declared domain.
"""
import copy,struct
ORDER=(0,1,3,2,4,5,6,8,7,9,10,11,12,13,14,15,16,17)
TYPES=(0x1e,0x1f,0x2c,0x20,0x21,0x22,0x23,0x50,0x3c,0x54,0x55,0x45,0x52,0x64,0x66,0x67,0x80,0x81)
MASKS=((4,2),(0x800,0x20),(0x2000,0x10),(2,8),(0x100,4),(0x4000,0x40),(8,0x100),(0x20,0x80),(0x40,0x200),(0x200000,0x400),(0x800000,0x800),(0x20000000,0x4000),(0x8000,0x2000))
def port(obj,kind,offset):return f'{obj}:{kind}:{offset:#x}'
def sx(x,bits):return (x&((1<<(bits-1))-1))-(x&(1<<(bits-1)))
def raw32(x):return x&0xffffffff
class OutsideDomain(ValueError):pass
class Spec:
 def __init__(self,case):
  self.case=case;self.mem=case['memory'];self.pos={};self.events=[];self.observations=[];self.state=copy.deepcopy(case['state']);self.npc=case.get('npc','N');self.stages=[];self.rejected=None
  if not 0<=self.state['count']<=5:raise OutsideDomain('count must be0..5')
  if len(self.state['cache'])!=18 or len(self.state['pairs'])!=5:raise OutsideDomain('state sizes')
 def read(self,obj,kind,off):
  if obj is None:raise OutsideDomain('null pointer dereference')
  key=port(obj,kind,off)
  if key not in self.mem:raise OutsideDomain('missing typed port '+key)
  tape=self.mem[key];n=self.pos.get(key,0);v=tape[min(n,len(tape)-1)];self.pos[key]=n+1
  if kind!='ptr' and not 0<=v<1<<int(kind[1:]):raise OutsideDomain('source bit width '+key)
  self.observations.append({'port':key,'value':v,'occurrence':n,'checker_hex_before':self.fullstate().hex()})
  self.events.append(['read',key,v])
  for m in self.case.get('mutations',[]):
   if m['port']==key and m['occurrence']==n:
    for i,value in m['cache_writes']:
     self.state['cache'][i]=value;self.events.append(['probe_write',port('C','u16',0x17c+2*i),value])
  return v
 def fullstate(self):
  b=bytearray.fromhex(self.case['checker_hex']) if 'checker_hex' in self.case else bytearray((i*37+11)&255 for i in range(448))
  for i,v in enumerate(self.state['cache']):struct.pack_into('<H',b,0x17c+2*i,v)
  for i,(t,v) in enumerate(self.state['pairs']):struct.pack_into('<HH',b,0x1a8+4*i,t,v)
  b[0x1bc]=self.state['count'];return bytes(b)
 def cr(self,off,bits,value):self.events.append(['read',port('C','u'+str(bits),off),value]);return value
 def cw(self,off,bits,value):self.events.append(['write',port('C','u'+str(bits),off),value])
 def cache(self,i):return self.cr(0x17c+2*i,16,self.state['cache'][i])
 def count(self):return self.cr(0x1bc,8,self.state['count'])
 def attr(self,k):return self.read(self.npc,'u32',0x1c0+4*k)
 def lookup(self,manager,idx):
  i=sx(idx,32)
  if i<0:return None
  if sx(self.read(manager,'u32',8),32)<=i:return None
  arr=self.read(manager,'ptr',0)
  return self.read(arr,'ptr',8*i)
 def gvmanager(self,off):
  g=self.read('GOT','ptr',0x1e8e4c8)
  return self.read(g,'ptr',off)
 def owner(self):
  if not self.read(self.npc,'u32',0x138)&0x200:return None
  if not self.read(self.npc,'u32',0x138)&0x200:return None
  idx=self.read(self.npc,'u32',0x13c)
  manager=self.gvmanager(0x12a9e0)
  return self.lookup(manager,idx)
 def flags(self):
  # caller loads global object before invoking the getter; getter itself ignores it.
  self.read('GOT','ptr',0x1e8c9e8)
  v=0
  for p,(mask,out) in enumerate(MASKS):
   if self.read(self.npc,'u32',0x1448)&mask:v+=out
   if p==6 and self.read(self.npc,'u8',0xd1)==1:v+=1
  if self.read(self.npc,'u32',0x19d8)!=0:v+=0x1000
  return v
 def vip(self,P,off):
  if self.read(P,'ptr',0x92aa0) is None:return 0
  Q=self.read(P,'ptr',0x92aa0)
  if sx(self.read(Q,'u32',0x178),32)<=0:return 0
  idx=self.read(Q,'u32',0x178)
  manager=self.gvmanager(0x12a9e8)
  V=self.lookup(manager,idx)
  return 0 if V is None else self.read(V,'u32',off)
 def append(self,i,v):
  if sx(self.count(),8)>4:self.rejected=i;return False
  self.state['cache'][i]=v&0xffff;self.cw(0x17c+2*i,16,v&0xffff)
  n=sx(self.count(),8)
  table=self.read('GOT','ptr',0x1e8d988);typ=self.read(table,'u32',4*i)&0xffff
  self.state['pairs'][n][0]=typ;self.cw(0x1a8+4*n,16,typ)
  n=sx(self.count(),8);self.state['pairs'][n][1]=v&0xffff;self.cw(0x1aa+4*n,16,v&0xffff)
  n=(self.count()+1)&0xff;self.state['count']=n;self.cw(0x1bc,8,n)
  return True
 def value(self,i,P):
  if i==0:return self.flags()
  simple={1:0x2d,3:0x67,5:0xa8,6:0xc1,9:0x105,10:0x106,13:0x17c}
  if i in simple:return self.attr(simple[i])
  if i==2:
   a=self.attr(0x9a);b=self.attr(0x99);return raw32((a<<8)+b)
  if i==4:
   a=sx(self.read(self.npc,'u8',0xd3),8);b=sx(self.read(self.npc,'u8',0xd2),8);return raw32(a+(b<<8))
  if i==8:
   a=self.attr(0x9f);b=self.attr(0xa0);return raw32((a<<8)+b)
  if i==7:
   a=self.read(P,'u32',0x6008);b=self.attr(0xbd);return raw32((a<<8)+b)
  if i==11:
   a=self.attr(0xe3);b=self.attr(0xe5);return raw32(a+(b<<8))
  if i==12:
   a=self.read(P,'u32',0x5fd8);b=self.read(P,'u32',0x5fdc);return raw32(a+(b<<4))
  if i in (14,15):
   a=self.attr({14:0x17d,15:0x17e}[i]);return (a&0xfff)+((a&0xf0000)>>4)
  if i in (16,17):return self.vip(P,{16:0x19dc,17:0x19e0}[i])
  raise AssertionError(i)
 def run(self):
  if self.npc is None:return self.result()
  P=self.owner()
  for i in ORDER:
   self.stages.append(i)
   if i in (8,9,10,13):c=self.cache(i);v=self.value(i,P)
   else:v=self.value(i,P);c=self.cache(i)
   equal=(c==(v&0xffff)) if i in (0,16,17) else (raw32(sx(c,16))==v)
   if equal:continue
   if i in (8,9,10,13):v=self.value(i,P)
   if i in (0,17):v=raw32(sx(v&0xffff,16))
   if not self.append(i,v):break
  return self.result()
 def result(self):return {'state':self.state,'stages_checked':self.stages,'rejected_index':self.rejected,'events':self.events,'observations':self.observations,'checker_hex_after':self.fullstate().hex()}
def evaluate(case):return Spec(case).run()
def baseline():
 mem={}
 def put(obj,kind,off,v):mem[port(obj,kind,off)]=[v]
 put('GOT','ptr',0x1e8e4c8,'G');put('GOT','ptr',0x1e8c9e8,'F');put('GOT','ptr',0x1e8d988,'T')
 put('G','ptr',0x12a9e0,'PM');put('G','ptr',0x12a9e8,'NM')
 for m,arr in [('PM','PA'),('NM','NA')]:put(m,'u32',8,4);put(m,'ptr',0,arr)
 for i,v in enumerate([None,'P',None,None]):put('PA','ptr',8*i,v)
 for i,v in enumerate(['VN0','VN1','VN2',None]):put('NA','ptr',8*i,v)
 put('N','u32',0x138,0x200);put('N','u32',0x13c,1);put('N','u32',0x1448,0);put('N','u8',0xd1,0);put('N','u32',0x19d8,0);put('N','u8',0xd2,0);put('N','u8',0xd3,0)
 for a in [0x2d,0x67,0x9a,0x99,0xa8,0xc1,0x9f,0xa0,0xbd,0x105,0x106,0xe3,0xe5,0x17c,0x17d,0x17e]:put('N','u32',0x1c0+4*a,0)
 for a in [0x6008,0x5fd8,0x5fdc]:put('P','u32',a,0)
 put('P','ptr',0x92aa0,'Q');put('Q','u32',0x178,1)
 for who in ['VN0','VN1','VN2']:
  for off in [0x19dc,0x19e0]:put(who,'u32',off,0)
 for i,v in enumerate(TYPES):put('T','u32',4*i,v)
 return {'npc':'N','memory':mem,'state':{'cache':[0]*18,'count':0,'pairs':[[0xa100+i,0xb200+i] for i in range(5)]}}
