#!/usr/bin/env python3
"""Bounded symbolic normal/fresh-cleanup proof, not original code execution."""
import argparse,collections,copy,hashlib,importlib.util,json,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-child-3a8/evidence'
RANGES={0x761718:0x76185c,0x743c20:0x743c61,0x776d26:0x776d3b,0x4a27ac:0x4a27d7,
0x4f3ebe:0x4f3ed8,0x4f620e:0x4f6228,0x4f9984:0x4f9a10,0x4fcc5e:0x4fcc78,0x4fcc78:0x4fccb9,0x4fe85e:0x4fe868,
0x76185c:0x76193b,0x4a27d8:0x4a27f2,0xf60f78:0xf60fc2,0x743c62:0x743c7c,0x743d86:0x743df2,
0x4f33a6:0x4f33c0,0x4f3ef2:0x4f3f55,0x4f62ac:0x4f62be,0x4f6242:0x4f62ab,0x4f3ed8:0x4f3ef2,0x4f6228:0x4f6242,0x4f9a10:0x4f9a1a}
EXTENT=0x4d4c
TREE=[0x4f3ebe,0x4f620e,0x4f9984,0x4fcc5e,0x4fcc78,0x4fe85e]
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
 keys=sorted(rows);require(keys[0]==start and keys[-1]+len(bytes.fromhex(rows[keys[-1]][0]))==end,'instruction bounds')
 require(all(x+len(bytes.fromhex(rows[x][0]))==y for x,y in zip(keys,keys[1:])),'instruction gap');return rows

def analyze(functions,entry,memory=None):
 memory={} if memory is None else copy.deepcopy(memory);writes=[];reads=[];calls=[];visited={};branches=collections.Counter();steps=0
 aliases={'eax':'rax','edx':'rdx','esi':'rsi','edi':'rdi','ecx':'rcx','ebx':'rbx','r12d':'r12','r13d':'r13','al':'rax'}
 widths={'QWORD':8,'DWORD':4,'WORD':2,'BYTE':1}
 def put(off,n,value,site):
  require(0<=off and off+n<=EXTENT,'write bounds');require(isinstance(value,int) or (isinstance(value,tuple) and value[0]=='self' and n==8),'write value')
  for i in range(n):memory[off+i]=((value>>(8*i))&255) if isinstance(value,int) else value
  writes.append(dict(site=site,offset=off,width=n,kind='scalar' if isinstance(value,int) else 'selfReference',value=value if isinstance(value,int) else value[1]))
 def run(entry,args,depth=0):
  nonlocal steps
  require(depth<16 and entry in functions,'unclosed callee or non-fresh resource path');regs=dict(args);stack={};pc=entry;equal=None
  def rr(r):
   val=regs.get(aliases.get(r,r))
   return (val & (255 if r=='al' else 0xffffffff)) if isinstance(val,int) and r in aliases else val
  def addr(s):
   m=re.fullmatch(r'([a-z0-9]+)([+-]0x[0-9a-f]+)?',s);require(m is not None,'address syntax');delta=int(m[2],16) if m[2] else 0
   if m[1]=='rbp':return ('stack',delta)
   val=rr(m[1]);require(isinstance(val,tuple) and val[0]=='self','unknown pointer base');return ('self',val[1]+delta)
  def value(s,site):
   if re.fullmatch(r'0x[0-9a-f]+|[0-9]+',s):return int(s,0)
   if '[' not in s:return rr(s)
   kind,off=addr(s[s.index('[')+1:s.index(']')])
   if kind=='stack':return stack.get(off)
   n=widths[s.split()[0]];require(all(off+i in memory for i in range(n)),'read from unknown native byte');values=[memory[off+i] for i in range(n)]
   if isinstance(values[0],tuple):require(n==8 and all(x==values[0] for x in values),'partial symbolic reference');v=values[0]
   else:require(all(isinstance(x,int) for x in values),'mixed source bytes');v=sum(x<<(8*i) for i,x in enumerate(values))
   reads.append(dict(site=site,offset=off,width=n,value=v));return v
  for _ in range(50000):
   steps+=1;require(steps<100000,'bounded instruction budget');require(pc in functions[entry],'normal path left function')
   h,op=functions[entry][pc];b=bytes.fromhex(h);visited.setdefault(entry,{})[pc]=(h,op);mn=op.split()[0];parts=[x.strip() for x in op[len(mn):].strip().split(',')];nxt=pc+len(b)
   if mn in ('push','pop','leave','nop'):pass
   elif mn=='ret':return rr('rax')
   elif mn=='mov':
    dst,src=parts
    if parts==['rbp','rsp']:pass
    elif '[' in dst:
     kind,off=addr(dst[dst.index('[')+1:dst.index(']')]);v=value(src,pc)
     if kind=='stack':stack[off]=v
     else:put(off,widths[dst.split()[0]],v,pc)
    else:regs[aliases.get(dst,dst)]=value(src,pc)
   elif mn=='lea':regs[parts[0]]=addr(parts[1][parts[1].index('[')+1:parts[1].index(']')])
   elif mn in ('add','sub'):
    if parts[0]!='rsp':
     v=rr(parts[0]);d=value(parts[1],pc);require(isinstance(d,int),'arithmetic operand');d=d if mn=='add' else -d
     if isinstance(v,tuple):require(v[0]=='self','pointer kind');result=('self',v[1]+d)
     else:require(isinstance(v,int),'unproved integer');result=(v+d)&0xffffffffffffffff
     regs[aliases.get(parts[0],parts[0])]=result
   elif mn in ('cmp','test'):
    x,y=(value(p,pc) for p in parts);require(x is not None and y is not None,'unproved condition')
    if mn=='cmp':equal=x==y
    elif isinstance(x,tuple):require(x==y,'pointer test');equal=False
    else:require(isinstance(x,int) and isinstance(y,int),'test domain');equal=(x&y)==0
   elif mn=='setne':require(equal is not None,'missing flags');regs[aliases.get(parts[0],parts[0])]=int(not equal)
   elif mn in ('jmp','je','jne'):
    taken=True if mn=='jmp' else (equal if mn=='je' else not equal);require(mn=='jmp' or equal is not None,'branch flags')
    branches[(pc,mn,taken)]+=1
    if taken:nxt=int(parts[0],16)
   elif mn=='call':
    require(b[0]==0xe8 and len(b)==5,'indirect call');target=pc+5+struct.unpack('<i',b[1:])[0];arg={k:rr(k) for k in ['rdi','rsi','rdx']};this=arg['rdi'];require(isinstance(this,tuple) and this[0]=='self','call this provenance')
    calls.append(dict(site=pc,target=target,thisOffset=this[1]));result=run(target,arg,depth+1)
    for r in ['rax','rdi','rsi','rdx','rcx','r8','r9','r10','r11']:regs[r]=None
    regs['rax']=result
   else:raise ValueError(f'unsupported reached instruction {pc:x}: {op}')
   pc=nxt
  raise ValueError('function instruction budget')
 run(entry,{'rdi':('self',0)})
 return dict(calls=calls,writes=writes,reads=reads,branches=[dict(site=k[0],operation=k[1],taken=k[2],count=v) for k,v in sorted(branches.items())],normalPaths=[dict(entry=e,instructions=[[a,*row] for a,row in sorted(rows.items())]) for e,rows in sorted(visited.items())],steps=steps),memory

def build(elf,path,baseline):
 funcs={a:decode(elf,path,a,b) for a,b in RANGES.items()};ctor,memory=analyze(funcs,0x761718);cleanup,after=analyze(funcs,0x76185c,memory)
 require(len(ctor['calls'])==982 and len(ctor['writes'])==1092 and not ctor['reads'],'constructor counts')
 require(len(ctor['normalPaths'])==10 and len(cleanup['normalPaths'])==12,'complete reached local closure')
 require([(c['thisOffset']) for c in ctor['calls'] if c['target']==0x743c20]==[0x50+24*i for i in range(25)],'25 child loop')
 require([(c['thisOffset']) for c in ctor['calls'] if c['target']==0x776d26]==[0x2a8+20*i for i in range(950)],'950 record loop')
 require([(w['site'],w['offset'],w['width'],w['value']) for w in ctor['writes'] if w['site']==0x776d32]==[(0x776d32,0x2a8+20*i+16,4,0xffffffff) for i in range(950)],'record write set')
 require(len(memory)==4472 and max(memory)+1==EXTENT,'proved write extent/knownness')
 require(sum(isinstance(v,tuple) for v in memory.values())==16,'exact symbolic references')
 require(len(cleanup['calls'])==59 and len(cleanup['writes'])==125 and len(cleanup['reads'])==27,'fresh cleanup counts')
 require([c['thisOffset'] for c in cleanup['calls'] if c['target']==0x743c62]==[0x50+24*i for i in reversed(range(25))],'reverse cleanup order')
 require(after==memory,'fresh cleanup source values unchanged')
 ref=json.loads(baseline.read_text());fmap={f['entry']:f['normal'] for f in ref['functions']}
 for f in ctor['normalPaths']:
  if f['entry'] in TREE:
   expected=[[a,h,re.sub(r'\s*<.*>$','',op.split('#')[0]).strip()] for a,h,op in fmap[f['entry']]]
   require(f['instructions']==expected,'existing exact tree closure changed')
 require(elf.read(0x4d90c1,18)==bytes.fromhex('488b45e84805a80300004889c7e845862800'),'Player constructor callsite')
 boundary=decode(elf,path,0x4d956f,0x4d9589)
 require(elf.read(0x4d956f,26)==bytes.fromhex('488b45e8488d90a8030000488b45e84889c64889d7e8b3832800'),'later owner argument provenance')
 require(any(a==0x4d9584 and h=='e8b3832800' for a,(h,op) in boundary.items()),'later owner initializer call')
 exact=[s for s in elf.symbols if s['address'] in (0x761718,0x743c20,0x776d26,0x4a27ac) and s['symbol']]
 require(not exact,'unexpected exact original constructor symbol')
 return dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=hashlib.sha256(elf.data).hexdigest(),entry=0x761718,playerOffset=0x3a8,sourceSizeUnknown=True,sourceOriginalType=None,representedExtent=EXTENT,
  construction=ctor,freshCleanup=cleanup,knownByteCount=4472,scalarByteCount=4456,selfReferenceByteCount=16,unknownByteCount=EXTENT-4472,
  scalarByteFacts=[[i,v] for i,v in sorted(memory.items()) if isinstance(v,int)],referenceByteFacts=[[i,v[1]] for i,v in sorted(memory.items()) if isinstance(v,tuple)],
  functions=[dict(entry=a,endExclusive=b,sha256=hashlib.sha256(elf.read(a,b-a)).hexdigest()) for a,b in RANGES.items()],
  sourceNativeAllocationCountOnConstructionAndFreshCleanup=0,nonfreshCleanupUnimplemented=True,
  laterInitializerBoundary=dict(entry=0x76193c,call=0x4d9584,secondArgument='Player identity',implemented=False,caller=[[a,*row] for a,row in boundary.items()],note='Separate owner/container initialization; allocation and nonempty behavior not included'),
  managedPolicy='NEW managed object/array allocation and lifetime; source unknown bytes are not initialized into known state')
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();reader=load('reader',ROOT/'tools/gs_network/verify_elf.py');elf=reader.Elf(a.elf)
 out=json.dumps(build(elf,a.elf,ROOT/'docs/gs-foundation/attribute-construction/evidence/normal-paths.json'),indent=2)+'\n';dest=E/'construction-contract.json'
 if a.write:dest.write_text(out)
 else:require(dest.read_text()==out,'contract differs')
 print('PASS: 10-function constructor, 982 calls/1092 writes; fresh-only 12-function cleanup, 59 calls/125 writes/27 proved reads; 15316 bytes remain unknown')
if __name__=='__main__':main()
