#!/usr/bin/env python3
"""Bounded source-level interpreter with explicit allocator-result assumptions.
No original instruction/native function execution. Native allocator/free are boundaries.
"""
import argparse,collections,copy,hashlib,importlib.util,json,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-child-52d8/evidence'
RANGES={0x868254:0x86827d,0x870704:0x87075a,0x4a27ac:0x4a27d7,0xf60fc2:0xf6108d,0xf60f78:0xf60fc2,0x86827e:0x86829c,0x87075a:0x870774,0x4a27d8:0x4a27f2}
EXTENT=24;BACKING=320
def require(ok,msg):
 if not ok:raise ValueError(msg)
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
def decode(elf,path,start,end):
 output=subprocess.run(['objdump','-d','-M','intel','--insn-width=16',f'--start-address={start}',f'--stop-address={end}',str(path)],check=True,capture_output=True,text=True).stdout;rows={}
 for line in output.splitlines():
  m=re.match(r'^\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s+(.+)$',line)
  if not m:continue
  va=int(m[1],16);b=bytes.fromhex(m[2]);require(elf.read(va,len(b))==b,'disassembler bytes');rows[va]=(b.hex(),re.sub(r'\s*<.*>$','',m[3].split('#')[0]).strip())
 keys=sorted(rows);require(keys[0]==start and keys[-1]+len(bytes.fromhex(rows[keys[-1]][0]))==end,'instruction bounds');require(all(x+len(bytes.fromhex(rows[x][0]))==y for x,y in zip(keys,keys[1:])),'instruction gap');return rows

def analyze(functions,entry,allocation_succeeds,memory=None,backing=None):
 memory={} if memory is None else copy.deepcopy(memory);backing={} if backing is None else copy.deepcopy(backing)
 writes=[];reads=[];calls=[];boundaries=[];returns=[];visited={};branches=collections.Counter();steps=0;released=False
 aliases={'eax':'rax','edx':'rdx','esi':'rsi','edi':'rdi','ecx':'rcx','ebx':'rbx','al':'rax'};widths={'QWORD':8,'DWORD':4,'WORD':2,'BYTE':1}
 def put(kind,off,n,value,site):
  require(kind in ('self','backing'),'write memory domain');limit=EXTENT if kind=='self' else BACKING
  require(0<=off and off+n<=limit,'write bounds');require(kind!='backing' or allocation_succeeds and not released,'backing lifetime')
  require(isinstance(value,int) or isinstance(value,tuple) and value[0]=='backing' and n==8,'write value');m=memory if kind=='self' else backing
  for i in range(n):m[off+i]=((value>>(8*i))&255) if isinstance(value,int) else value
  writes.append(dict(site=site,domain=kind,offset=off,width=n,kind='scalar' if isinstance(value,int) else 'backingIdentity',value=value if isinstance(value,int) else value[1]))
 def run(entry,args,depth=0):
  nonlocal steps,released
  require(depth<12 and entry in functions,'unclosed callee');regs=dict(args);stack={};pc=entry;equal=None;greater=None
  def rr(r):
   val=regs.get(aliases.get(r,r));return val & (255 if r=='al' else 0xffffffff) if isinstance(val,int) and r in aliases else val
  def plus(v,d):
   require(isinstance(d,int),'pointer arithmetic displacement')
   if isinstance(v,tuple):return (v[0],v[1]+d)
   require(isinstance(v,int),'unknown arithmetic');return (v+d)&0xffffffffffffffff
  def addr(s):
   m=re.fullmatch(r'([a-z0-9]+)([+-]0x[0-9a-f]+)?',s)
   if m:
    delta=int(m[2],16) if m[2] else 0
    if m[1]=='rbp':return ('stack',delta)
    val=rr(m[1]);require(isinstance(val,tuple) and val[0] in ('self','backing'),'unknown pointer base');return (val[0],val[1]+delta)
   m=re.fullmatch(r'([a-z0-9]+)\+([a-z0-9]+)\*1',s);require(m is not None,'address syntax');return plus(rr(m[1]),rr(m[2]))
  def value(s,site):
   if re.fullmatch(r'0x[0-9a-f]+|[0-9]+',s):return int(s,0)
   if '[' not in s:return rr(s)
   kind,off=addr(s[s.index('[')+1:s.index(']')])
   if kind=='stack':return stack.get(off)
   n=widths[s.split()[0]];m=memory if kind=='self' else backing
   require(kind!='backing' or allocation_succeeds and not released,'backing read lifetime');require(all(off+i in m for i in range(n)),'read from unknown byte');vs=[m[off+i] for i in range(n)]
   if isinstance(vs[0],tuple):require(n==8 and all(x==vs[0] for x in vs),'partial symbolic ref');v=vs[0]
   else:require(all(isinstance(x,int) for x in vs),'mixed source bytes');v=sum(x<<(8*i) for i,x in enumerate(vs))
   reads.append(dict(site=site,domain=kind,offset=off,width=n,value=v));return v
  for _ in range(10000):
   steps+=1;require(steps<20000,'instruction budget');require(pc in functions[entry],'normal path left function')
   h,op=functions[entry][pc];b=bytes.fromhex(h);visited.setdefault(entry,{})[pc]=(h,op);mn=op.split()[0];parts=[x.strip() for x in op[len(mn):].strip().split(',')];nxt=pc+len(b)
   if mn in ('push','pop','leave','nop'):pass
   elif mn=='ret':returns.append(dict(entry=entry,value=rr('rax')));return rr('rax')
   elif mn=='mov':
    dst,src=parts
    if parts==['rbp','rsp']:pass
    elif '[' in dst:
     kind,off=addr(dst[dst.index('[')+1:dst.index(']')]);v=value(src,pc)
     if kind=='stack':stack[off]=v
     else:put(kind,off,widths[dst.split()[0]],v,pc)
    else:regs[aliases.get(dst,dst)]=value(src,pc)
   elif mn=='lea':regs[parts[0]]=addr(parts[1][parts[1].index('[')+1:parts[1].index(']')])
   elif mn in ('add','sub'):
    if parts[0]!='rsp':
     d=value(parts[1],pc);require(isinstance(d,int),'arithmetic operand');d=d if mn=='add' else -d
     result=plus(value(parts[0],pc),d)
     if '[' in parts[0]:kind,off=addr(parts[0][parts[0].index('[')+1:parts[0].index(']')]);require(kind=='stack','unexpected memory arithmetic');stack[off]=result
     else:regs[aliases.get(parts[0],parts[0])]=result
   elif mn=='shl':v=value(parts[0],pc);shift=value(parts[1],pc);require(isinstance(v,int) and isinstance(shift,int),'shift domain');regs[parts[0]]=(v<<shift)&0xffffffffffffffff
   elif mn in ('cdqe','movsxd'):
    dst,src=('rax','eax') if mn=='cdqe' else parts;v=value(src,pc);require(isinstance(v,int),'sign extension');regs[dst]=v if v<0x80000000 else v-0x100000000
   elif mn in ('cmp','test'):
    x,y=(value(p,pc) for p in parts);require(x is not None and y is not None,'unproved condition')
    if mn=='cmp':equal=x==y;greater=x>y if isinstance(x,int) and isinstance(y,int) else None
    elif isinstance(x,tuple):require(x==y,'pointer test');equal=False
    else:require(isinstance(x,int) and isinstance(y,int),'test domain');equal=(x&y)==0
   elif mn in ('setne','setg'):
    require(equal is not None if mn=='setne' else greater is not None,'missing flags');regs[aliases.get(parts[0],parts[0])]=int(not equal if mn=='setne' else greater)
   elif mn in ('jmp','je','jne'):
    taken=True if mn=='jmp' else equal if mn=='je' else not equal;require(mn=='jmp' or equal is not None,'branch flags');branches[(pc,mn,taken)]+=1
    if taken:nxt=int(parts[0],16)
   elif mn=='call':
    require(b[0]==0xe8 and len(b)==5,'indirect call');target=pc+5+struct.unpack('<i',b[1:])[0];arg={k:rr(k) for k in ['rdi','rsi','rdx']}
    if target==0x1354b00:
     require(pc==0xf61006 and arg['rdi']==320 and not backing,'exact allocation boundary');result=('backing',0) if allocation_succeeds else 0
     boundaries.append(dict(site=pc,target=target,action='allocate',argument=320,result='backingIdentity' if allocation_succeeds else 'null',nativeBodyExecuted=False))
    elif target==0x13543c0:
     require(pc==0xf60f9a and arg['rdi']==('backing',0) and not released,'exact release boundary');released=True;result=None
     boundaries.append(dict(site=pc,target=target,action='release',argument='backingIdentity',nativeBodyExecuted=False))
    else:
     this=arg['rdi'];require(isinstance(this,tuple) and this[0]=='self','callee this provenance');calls.append(dict(site=pc,target=target,thisOffset=this[1]));result=run(target,arg,depth+1)
    for r in ['rax','rdi','rsi','rdx','rcx','r8','r9','r10','r11']:regs[r]=None
    regs['rax']=result
   else:raise ValueError(f'unsupported reached instruction {pc:x}: {op}')
   pc=nxt
  raise ValueError('function instruction budget')
 run(entry,{'rdi':('self',0)})
 return dict(calls=calls,writes=writes,reads=reads,boundaries=boundaries,returns=returns,branches=[dict(site=k[0],operation=k[1],taken=k[2],count=v) for k,v in sorted(branches.items())],normalPaths=[dict(entry=e,instructions=[[a,*row] for a,row in sorted(rows.items())]) for e,rows in sorted(visited.items())],steps=steps,backingReleased=released),memory,backing

def prepare(path):
 elf=load('reader',ROOT/'tools/gs_network/verify_elf.py').Elf(path);return elf,{a:decode(elf,path,a,b) for a,b in RANGES.items()}
def prove(funcs,success):
 ctor,m,b=analyze(funcs,0x868254,success);cleanup,after,unused=analyze(funcs,0x86827e,success,m,b)
 expected={i:0 for i in range(24)}
 if success:expected.update({i:('backing',0) for i in range(8,16)});expected[16]=40
 require(m==expected,'exact normal object footprint and values');require(len(ctor['calls'])==4 and len(ctor['boundaries'])==1,'complete local and allocation boundary closure')
 require(len(ctor['normalPaths'])==5 and len(cleanup['normalPaths'])==4,'reached local functions')
 if success:
  expected_backing={i*8+j:(i>>(8*(j%4)))&255 for i in range(40) for j in range(8)}
  require(b==expected_backing,'all 40 pairs initialized');require(len(ctor['writes'])==86,'source write count')
  require([(x['site'],x['offset'],x['value']) for x in ctor['writes'] if x['domain']=='backing']==[(site,i*8+off,i) for i in range(40) for site,off in [(0xf6104c,0),(0xf61066,4)]],'source backing write order')
  require(len(cleanup['writes'])==3 and cleanup['backingReleased'] and len(cleanup['boundaries'])==1,'nonnull release then clear fields')
 else:require(not b and len(ctor['writes'])==5 and not cleanup['writes'] and not cleanup['boundaries'],'null result continues, no backing writes/release')
 require(after=={i:0 for i in range(24)},'cleanup object values');require(next(r['value'] for r in ctor['returns'] if r['entry']==0xf60fc2)==int(success),'allocator helper boolean result')
 return dict(allocationResult='success' if success else 'null',construction=ctor,cleanup=cleanup,objectByteFacts=[[i,x] for i,x in sorted(m.items())],backingByteFacts=[[i,x] for i,x in sorted(b.items())],cleanupObjectByteFacts=[[i,x] for i,x in sorted(after.items())])
def build(path):
 elf,funcs=prepare(path);profiles=[prove(funcs,s) for s in [True,False]]
 prior=json.loads((ROOT/'docs/gs-foundation/player-cohort-5148/evidence/construction-contract.json').read_text())['nextAllocationBoundary']
 for f in prior['instructions']:
  for a,h,op in f['rows']:require(elf.read(a,len(bytes.fromhex(h))).hex()==h,'prior boundary byte identity')
 require(elf.read(0x4d9109,18).hex()=='488b45e84805d85200004889c7e839f13800','real Player caller this+52d8')
 require(funcs[0x870704][0x870730][0]=='eb1f','helper bool ignored, skips unwind to epilogue')
 return dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=hashlib.sha256(elf.data).hexdigest(),entry=0x868254,playerCall=0x4d9116,playerOffset=0x52d8,representedObjectExtent=24,sourceSizeUnknown=True,sourceOriginalType=None,profiles=profiles,
 functions=[dict(entry=a,endExclusive=b,sha256=hashlib.sha256(elf.read(a,b-a)).hexdigest()) for a,b in RANGES.items()],allocatorAliases=[s for s in elf.symbols if s['address'] in (0x1354b00,0x13543c0)],
 nativeAllocatorBodyRecovered=False,nativeAllocatorHooksOrGlobalsRecovered=False,nativeExceptionRoutingRecovered=False,managedProfile='NEW_MANAGED_PLAYER_52D8_40_RECORDS_V1',managedFailurePolicy='throw and do not publish; clear/drop owned NEW backing; never reinterpret as original malloc-null result',unknownTail='All source object offsets >=24 remain unknown; no adjacent-member or sizeof inference',laterOwnerReset86829cImplemented=False,wholePlayerConstructed=False)
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();out=json.dumps(build(a.elf),indent=2)+'\n';dest=E/'construction-contract.json'
 if a.write:dest.write_text(out)
 else:require(dest.read_text()==out,'contract differs')
 print('PASS: 52d8 source normal success and malloc-null profiles; 40 ordered pairs and conditional release; native allocator bodies remain boundaries')
if __name__=='__main__':main()
