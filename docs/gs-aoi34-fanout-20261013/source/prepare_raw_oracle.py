#!/usr/bin/env python3
"""Expand source-first declarative golden plans into raw fixture events.
This is test expectation preparation, not a target CPU/ELF/GS executor. No production is read.
The ordered recipient-body plans are specified independently, not discovered by a traversal loop.
"""
from pathlib import Path
import json,copy,hashlib
H=Path(__file__).resolve().parent
GG=0x1e8e4c8;GF=0x1e8c9e8;GS=0x1e8df68
G=0x10000000;F=0x20000000;SET=0x30000000;WA=0x31000000;RA=0x32000000
SOURCE=0x40000000;VP=0x50000000;PP=0x11000000;NP=0x12000000;SP=0x13000000
PPT=0x11100000;NPT=0x12100000;SPT=0x13100000;SENDER=0xb0000001
PACKET='340c000000785634121e00feff'
class Prep:
 def __init__(self,id,budget=100,counts=None,neighbors=None):
  self.id=id;self.counts=counts or {(r,l):1 for r in range(9) for l in 'ps'};self.neighbors=neighbors if neighbors is not None else list(range(1,9));self.mem={8:{},32:{},64:{}};self.rec={};self.lists={};self.seqs=[];self.sender_return=0
  self.entry={'ignoredThis':'0x0','sourceNpc':hex(SOURCE),'packetHex':PACKET,'length':13,'budget':budget,'declaredGlobalFunctionIdentity':hex(F)}
  def w(k,a,v):self.mem[k][a]=v
  for a,v in [(GG,G),(GF,F),(GS,SET),(SET,WA),(WA+0x18,RA),(SOURCE,VP),(VP+0x10,0x5d74e8),(G+0x12a9e0,PP),(G+0x12a9e8,NP),(G+0x1307a8,SP),(G+0x130b20,SENDER),(PP,PPT),(NP,NPT),(SP,SPT),(NPT,SOURCE),(F+0x2950+0x340,0)]:w(64,a,v)
  w(32,SOURCE+0x74,0);w(32,SOURCE+0x7c,0)
  for k,n in enumerate(self.neighbors):w(32,RA+0x128+4*k,n&0xffffffff)
  idx=0
  for r in range(9):
   for li,l in enumerate('ps'):
    ids=[]
    for i in range(self.counts.get((r,l),0)):
     idx+=1;name=f'r{r}.{l}{i}';node=0x9000000000+idx*0x40;obj=(0x6000000000 if l=='p' else 0x8000000000)+idx*0x100000;receiver=0x7000000000+idx*0x2000
     self.rec[name]={'node':node,'obj':obj,'npc':receiver,'index':idx,'kind':l};ids.append(name);w(32,node+0x18,idx)
     if l=='p':
      w(64,PPT+idx*8,obj);w(64,NPT+idx*8,receiver);w(32,obj+0x178,idx);w(32,obj+0x2fc,1000+idx);w(32,obj+0x8720c,0)
     else:w(64,SPT+idx*8,obj);w(32,obj+0x150,1000+idx);w(32,obj+0x198,1)
    head=RA+r*0x1f88+(0xc8 if l=='p' else 0xf8);tail=0xa000000000+(r*2+li)*0x40;w(64,tail+8,0)
    nodes=[self.rec[x]['node'] for x in ids];w(64,head+8,nodes[0] if nodes else tail)
    for k,node in enumerate(nodes):w(64,node+8,nodes[k+1] if k+1<len(nodes) else tail)
    self.lists[(r,l)]=ids
  for pool in [PP,NP,SP]:w(32,pool+8,idx+1)
 def mod(self,id,link=None,flag=None,selfNpc=False):
  r=self.rec[id];o=r['obj'];l=r['kind']
  if link is not None:self.mem[32][o+(0x2fc if l=='p' else 0x150)]=link&0xffffffff
  if flag is not None:self.mem[32][o+(0x8720c if l=='p' else 0x198)]=flag
  if selfNpc:self.mem[32][o+0x178]=0
 def seq(self,k,a,values):self.seqs.append({'width':k,'address':hex(a),'values':[hex(v&((1<<k)-1)) for v in values]})
 def inp(self):return {'id':self.id,'entry':self.entry,'memory':{f'read{k}':{hex(a):hex(v) for a,v in sorted(m.items())} for k,m in self.mem.items()},'readSequences':self.seqs,'senderReturn':self.sender_return}

def signed(x):return x if x<0x80000000 else x-0x100000000

def expand(c,planned_calls,sends,reject=None):
 """Expand only the independently declared body order, using source-address read macros."""
 events=[];m=c.mem;seq={(x['width'],int(x['address'],16)):[int(v,16) for v in x['values']] for x in c.seqs};completed=[];remaining=c.entry['budget'];termination='Return'
 def read(k,a):
  q=seq.get((k,a));v=q.pop(0) if q else m[k][a];events.append({'kind':f'Read{k}','address':hex(a),'value':hex(v)});return v
 def next_node(x):
  p=read(64,x+8)
  if not p:return 0
  p=read(64,x+8);q=read(64,p+8)
  if not q:return 0
  return read(64,x+8)
 def pool(p,i):
  assert i>=0
  count=read(32,p+8);assert i<signed(count);base=read(64,p);return read(64,base+i*8)
 if int(c.entry['sourceNpc'],16)==0 or c.entry['packetHex'] is None:return {'termination':'Return','events':[],'logical_completed_bodies':[],'logical_remaining':remaining,'packetHexAfter':c.entry['packetHex']}
 v=read(64,SOURCE);method=read(64,v+0x10)
 if method!=0x5d74e8:return {'termination':'InvalidObjectKind','events':events,'logical_completed_bodies':[],'logical_remaining':remaining,'packetHexAfter':PACKET}
 world=signed(read(32,SOURCE+0x74));region=signed(read(32,SOURCE+0x7c));assert world==region==0
 st=read(64,GS);arr=read(64,st);sw=arr;regions=read(64,sw+0x18);assert regions==RA
 # Outer neighbor reads are inserted before each planned region call. Null neighbors still read once.
 plan_iter=iter(planned_calls);first=next(plan_iter);assert first['region']==0
 queue=[first]
 for k,n in enumerate(c.neighbors):
  queue.append({'neighbor_step':k,'negative':n<0})
  if n>=0:
   call=next(plan_iter);assert call['region']==n;queue.append(call)
 try:next(plan_iter);raise AssertionError('extra plan')
 except StopIteration:pass
 abort=False
 for item in queue:
  if 'neighbor_step' in item:
   k=item['neighbor_step'];a=read(64,sw+0x18);n=signed(read(32,a+region*0x1f88+0x128+4*k))
   if n>=0:
    read(64,sw+0x18);b=read(64,sw+0x18);read(32,b+region*0x1f88+0x128+4*k)
   continue
  r=item['region']
  for l in 'ps':
   head=RA+r*0x1f88+(0xc8 if l=='p' else 0xf8);node=next_node(head)
   for id in item[l]:
    assert node==c.rec[id]['node'] and remaining>0
    idx=signed(read(32,node+0x18));g=read(64,GG);p=read(64,g+(0x12a9e0 if l=='p' else 0x1307a8));o=pool(p,idx)
    if l=='p':
     ni=signed(read(32,o+0x178));g=read(64,GG);np=read(64,g+0x12a9e8);npc=pool(np,ni)
     link=signed(read(32,o+0x2fc));flags=read(32,o+0x8720c) if link>=0 else None
     allowed=(link>=0 and flags&4==0) or npc==SOURCE
     assert allowed==(id in sends or id==reject),id
     if allowed:
      f=read(64,GF)
      if f!=F:termination='InvalidGlobalFunctionIdentity';abort=True;break
      fn=read(64,f+0x2950+0x340)
      if fn!=0:termination='UnsupportedModifier';abort=True;break
      g=read(64,GG);sender=read(64,g+0x130b20);sendlink=signed(read(32,o+0x2fc))
    else:
     link=signed(read(32,o+0x150));flag=read(32,o+0x198) if link>=0 else None
     allowed=link>=0 and flag!=0;assert allowed==(id in sends),id
     if allowed:g=read(64,GG);sender=read(64,g+0x130b20);sendlink=signed(read(32,o+0x150))
    if allowed:events.append({'kind':'Send','sender':hex(sender),'link':sendlink,'packetIdentity':'packet0','length':c.entry['length'],'packetHex':PACKET})
    remaining-=1;completed.append(id);node=next_node(node)
   if abort:break
  if abort:break
 return {'termination':termination,'events':events,'logical_completed_bodies':completed,'logical_remaining':remaining,'packetHexAfter':c.entry['packetHex']}

def plans(c,call_regions,visited):
 out=[];it=iter(visited);todo=next(it,None)
 for r in call_regions:
  x={'region':r,'p':[],'s':[]}
  for l in 'ps':
   for id in c.lists[(r,l)]:
    if todo==id:x[l].append(id);todo=next(it,None)
    else:break
  out.append(x)
 assert todo is None,(todo,visited)
 return out
prepared=[]
def add(c,calls,visited,sends,reject=None):prepared.append((c,plans(c,calls,visited),set(sends),reject))
R=list(range(9));all18=[f'r{r}.{l}0' for r in R for l in 'ps']
c=Prep('budget0_heads_still_read',0);add(c,R,[],[])
c=Prep('budget1_filtered_consumes',1);c.mod('r0.p0',link=-1);add(c,R,['r0.p0'],[])
c=Prep('budget1_self_negative_link',1);c.mod('r0.p0',link=-1,selfNpc=True);add(c,R,['r0.p0'],['r0.p0'])
c=Prep('budget100_crosses_lists_regions',100,{(r,l):(7 if l=='p' else 6) for r in R for l in 'ps'});c.mod('r0.p0',link=-1);c.mod('r0.s0',link=-1);c.mod('r3.p4',flag=4);c.mod('r7.s1',flag=0)
vis=[f'r{r}.{l}{i}' for r in range(7) for l,n in [('p',7),('s',6)] for i in range(n)]+[f'r7.p{i}' for i in range(7)]+['r7.s0','r7.s1'];assert len(vis)==100;add(c,R,vis,[x for x in vis if x not in ['r0.p0','r0.s0','r3.p4','r7.s1']])
c=Prep('two_lists_nine_regions_same_buffer');c.sender_return=-1;add(c,R,all18,all18)
c=Prep('neighbors_no_dedup_zero_valid',neighbors=[1,-1,0,2,-1,1,0,-1]);cr=[0,1,0,2,1,0];vis=[f'r{r}.{l}0' for r in cr for l in 'ps'];add(c,cr,vis,vis)
counts={(0,'p'):3};c=Prep('nonnull_slot34_new_rejection_prefix',counts=counts);c.seq(64,F+0x2950+0x340,[0,0x64a6a0]);add(c,R,['r0.p0','r0.p1'],['r0.p0'],'r0.p1')
c=Prep('capture_then_link_reread',counts={(0,'p'):2});c.mod('r0.p0',link=10);c.mod('r0.p1',link=20);c.seq(32,c.rec['r0.p0']['obj']+0x2fc,[10,11]);c.seq(32,c.rec['r0.p1']['obj']+0x2fc,[20,21]);c.seq(64,G+0x130b20,[SENDER,SENDER+1]);add(c,R,['r0.p0','r0.p1'],['r0.p0','r0.p1'])
c=Prep('new_object_kind_rejection');c.mem[64][VP+0x10]=0x4b9eaa;add(c,R,[],[])
c=Prep('new_global_identity_change_prefix',counts={(0,'p'):2});c.seq(64,GF,[F,F+0x10000]);add(c,R,['r0.p0','r0.p1'],['r0.p0'],'r0.p1')
c=Prep('null_source_early_return');c.entry['sourceNpc']='0x0';add(c,R,[],[])
c=Prep('null_packet_early_return');c.entry['packetHex']=None;add(c,R,[],[])
inputs=[];expected=[]
for c,pl,send,reject in prepared:
 inputs.append(c.inp());e=expand(c,pl,send,reject);expected.append({'id':c.id,**e})
(H/'INPUTS.json').write_text(json.dumps({'format':'ORACLE_FORMAT.md','cases':inputs},indent=2)+'\n')
(H/'EXPECTED_RAW_TRACES.json').write_text(json.dumps({'scope':'source-first declarative golden expansion; no production read/execution','cases':expected},indent=2)+'\n')
summary={e['id']:{'events':len(e['events']),'reads':sum(x['kind'].startswith('Read') for x in e['events']),'sends':sum(x['kind']=='Send' for x in e['events']),'termination':e['termination'],'logical_remaining':e['logical_remaining']} for e in expected}
(H/'ORACLE_RAW_SUMMARY.json').write_text(json.dumps(summary,indent=2)+'\n')
print(json.dumps(summary,indent=2))
