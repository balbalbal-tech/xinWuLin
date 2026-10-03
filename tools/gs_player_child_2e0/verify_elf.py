#!/usr/bin/env python3
"""Static normal-path/local-address proof. Never executes original GS/native/Lua code."""
import argparse,hashlib,importlib.util,json,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-child-2e0/evidence'
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
RANGES={0x4f4032:0x4f404c,0x4f6478:0x4f6492,0x4f9bac:0x4f9be9,0x4fcdd6:0x4fcdf0,0x4fe8c0:0x4fe8ca}
def require(ok,msg):
 if not ok:raise ValueError(msg)
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
def decode(elf,path,start,end):
 out=subprocess.run(['objdump','-d','-M','intel','--insn-width=16',f'--start-address={start}',f'--stop-address={end}',str(path)],check=True,text=True,capture_output=True).stdout;rows={}
 for line in out.splitlines():
  m=re.match(r'^\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s+(.+)$',line)
  if not m:continue
  va=int(m[1],16);b=bytes.fromhex(m[2]);op=re.sub(r'\s*<.*>$','',m[3].split('#')[0]).strip()
  require(elf.read(va,len(b))==b,f'decode byte mismatch {va:x}');rows[va]=(b.hex(),op)
 ordered=sorted(rows);require(ordered[0]==start and ordered[-1]+len(bytes.fromhex(rows[ordered[-1]][0]))==end,'instruction extent')
 require(all(x+len(bytes.fromhex(rows[x][0]))==y for x,y in zip(ordered,ordered[1:])),'instruction gap')
 return rows

def analyze(functions,entry=0x4f4032,base=0,prior_seed=None):
 memory={} if prior_seed is None else {i:(prior_seed+i)%256 for i in range(24)}
 provenance={};calls=[];writes=[];reads=[];paths={};jumps=[];trace=[]
 aliases={'eax':'rax','edx':'rdx','esi':'rsi','edi':'rdi','ecx':'rcx'}
 def put(off,n,value,site):
  require(0<=off and off+n<=24,'write outside proved component window')
  require(isinstance(value,int),'unknown object write')
  for i in range(n):memory[off+i]=(value>>(8*i))&255;provenance[off+i]=site
  writes.append(dict(site=site,offset=off,width=n,value=value));trace.append(dict(kind='write',site=site,offset=off,width=n,value=value))
 def run(entry,args,depth=0):
  require(depth<12 and entry in functions,'unclosed normal callee');regs=dict(args);stack={};pc=entry;path=[]
  def rr(r):return regs.get(aliases.get(r,r))
  def address(s):
   m=re.fullmatch(r'([a-z0-9]+)([+-]0x[0-9a-f]+)?',s);require(m is not None,'address syntax');off=int(m[2],16) if m[2] else 0
   if m[1]=='rbp':return ('stack',off)
   val=rr(m[1]);require(isinstance(val,tuple) and val[0]=='local','unproved pointer base');return ('local',val[1]+off)
  def value(s,site):
   if re.fullmatch(r'0x[0-9a-f]+|[0-9]+',s):return int(s,0)
   if '[' not in s:return rr(s)
   a=address(s[s.index('[')+1:s.index(']')])
   if a[0]=='stack':return stack.get(a[1])
   n={'QWORD':8,'DWORD':4,'WORD':2,'BYTE':1}[s.split()[0]];off=a[1]
   require(all(off+i in provenance for i in range(n)),'read not preceded by proved writes')
   v=sum(memory[off+i]<<(i*8) for i in range(n));reads.append(dict(site=site,offset=off,width=n,value=v,priorStores=sorted({provenance[off+i] for i in range(n)})));return v
  for _ in range(300):
   require(pc in functions[entry],'normal control flow left bounded function');h,op=functions[entry][pc];b=bytes.fromhex(h);path.append([pc,h,op]);mn=op.split()[0];argsop=[x.strip() for x in op[len(mn):].strip().split(',')];nxt=pc+len(b)
   if mn in ['push','pop','leave','nop']:pass
   elif mn=='ret':break
   elif mn=='mov':
    dst,src=argsop
    if argsop==['rbp','rsp']:pass
    elif '[' in dst:
     a=address(dst[dst.index('[')+1:dst.index(']')]);v=value(src,pc)
     if a[0]=='stack':stack[a[1]]=v
     else:put(a[1],{'QWORD':8,'DWORD':4,'WORD':2,'BYTE':1}[dst.split()[0]],v,pc)
    else:regs[aliases.get(dst,dst)]=value(src,pc)
   elif mn=='lea':regs[argsop[0]]=address(argsop[1][argsop[1].index('[')+1:argsop[1].index(']')])
   elif mn in ('add','sub'):
    if argsop[0]!='rsp':
     a=rr(argsop[0]);d=int(argsop[1],0)*(1 if mn=='add' else -1);require(isinstance(a,tuple) and a[0]=='local','arithmetic domain');regs[argsop[0]]=('local',a[1]+d)
   elif mn=='jmp':
    require(b[0] in (0xeb,0xe9),'jump encoding');nxt=pc+len(b)+int.from_bytes(b[1:],'little',signed=True);jumps.append(dict(site=pc,target=nxt))
   elif mn=='call':
    require(b[0]==0xe8 and len(b)==5,'indirect call');target=pc+5+struct.unpack('<i',b[1:])[0];a={k:rr(k) for k in ['rdi','rsi','rdx']};calls.append(dict(site=pc,target=target,arguments=a));trace.append(dict(kind='call',site=pc,target=target))
    if target==0x44b268:
     require(a['rdi'][0]=='local' and a['rsi']==0 and isinstance(a['rdx'],int),'memset arguments');put(a['rdi'][1],a['rdx'],0,pc);result=a['rdi']
    else:result=run(target,a,depth+1)
    for r in ['rax','rdi','rsi','rdx','rcx','r8','r9','r10','r11']:regs[r]=None
    regs['rax']=result
   else:raise ValueError(f'unsupported normal instruction {pc:x}: {op}')
   pc=nxt
  else:raise ValueError('instruction budget')
  require(entry not in paths or paths[entry]==path,'inconsistent normal path');paths[entry]=path
  return rr('rax')
 run(entry,{'rdi':('local',base)})
 return dict(calls=calls,writes=writes,reads=reads,normalPaths=paths,jumps=jumps,trace=trace,knownByteOffsets=sorted(provenance),unknownByteOffsets=[i for i in range(24) if i not in provenance],finalByteFacts=[dict(offset=i,value=memory[i],knownByThisOperation=i in provenance) for i in sorted(memory)])

def build(elf,path,prior_path):
 require(not [s for s in elf.symbols if s['address']==0x4f4032 and s['symbol']],'unexpected exact constructor symbol')
 funcs={a:decode(elf,path,a,b) for a,b in RANGES.items()};facts=analyze(funcs)
 require(set(facts['normalPaths'])==set(RANGES),'complete closure')
 require(facts['unknownByteOffsets']==[] and facts['reads']==[] and facts['jumps']==[] and len(facts['calls'])==4,'field/control/call closure')
 expected=[(0x4f9bc8,0,8,0),(0x4f9bd3,8,8,0),(0x4f9bdf,16,8,0)]
 require([(w['site'],w['offset'],w['width'],w['value']) for w in facts['writes']]==expected,'exact ordered null words')
 for seed in [0x13,0xa5]:require(analyze(funcs,prior_seed=seed)['writes']==facts['writes'],'incoming-byte dependence')
 for a,h in {0x4d908f:'4805e0020000',0x4d9098:'e895af0100',0x4d90a1:'480550030000',0x4d90aa:'e8b91ef7ff'}.items():require(elf.read(a,len(bytes.fromhex(h)))==bytes.fromhex(h),'real ordered Player calls')
 prior=json.loads(prior_path.read_text());pfuncs={f['entry']:{a:(h,re.sub(r'\s*<.*>$','',op.split('#')[0]).strip()) for a,h,op in f['normal']} for f in prior['functions']};ref_entries=[0x4f501a,0x4f7dbc,0x4fb7b2,0x4fddea,0x4be802];compare={}
 for a in ref_entries:
  f=pfuncs[a];end=max(va+len(bytes.fromhex(row[0])) for va,row in f.items());d=decode(elf,path,a,end);require(d==f,'baseline decoder disagreement');compare[a]=f
 ref=analyze(compare,0x4f501a);norm=lambda j:[(w['offset'],w['width'],w['value']) for w in j['writes']]
 require(norm(facts)==norm(ref)==[(0,8,0),(8,8,0),(16,8,0)] and ref['reads']==[] and ref['jumps']==[],'exact header shape/effects')
 b=elf.read(0x44af68,6);require(b[:2]==b'\xff\x25','next string PLT');got=0x44af6e+struct.unpack('<i',b[2:])[0];require(got==0x1e8e658,'next string GOT');r=elf.relocations[got];require(got==0x1e8e658 and r['type']==7 and r['addend']==0 and r['symbol']=='_ZNSsC1Ev' and r['address']==0 and r['size']==0,'next external string boundary')
 boundary=decode(elf,path,0x4d909d,0x4d90af)
 return dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=PIN,entry=0x4f4032,playerOffset=0x2e0,representedExtent=24,sourceSizeUnknown=True,sourceOriginalType=None,sourceOriginalMethod=None,normal=facts,
  exactVectorEquivalence=dict(entry=0x4f4032,baseline=0x4f501a,effects=norm(facts),objectReadCount=0,allocationCount=0),
  functionRanges=[dict(start=a,endExclusive=b,sha256=hashlib.sha256(elf.read(a,b-a)).hexdigest()) for a,b in RANGES.items()],
  baselineRanges=[dict(start=a,endExclusive=max(v+len(bytes.fromhex(h)) for v,(h,_) in compare[a].items()),sha256=hashlib.sha256(elf.read(a,max(v+len(bytes.fromhex(h)) for v,(h,_) in compare[a].items())-a)).hexdigest()) for a in ref_entries],
  nextSourceOrderBoundary=dict(playerOffset=0x350,callSite=0x4d90aa,plt=0x44af68,got=got,symbol='_ZNSsC1Ev',symbolAddress=0,symbolSize=0,provedThisArgument='Player+0x350',otherFormalArguments='default constructor has no explicit user arguments; only this is established here',witness=boundary,implementationProvided=False,providerImplementationNotPresentAtImport=True,next35cDoesNotBypassThis=True),
  boundaries=dict(sourceAllocationCalls=0,managedBackingIsNew=True,playerConstructed=False,poolMaterialized=False,originalExecuted=False,worlddbRead=False,unknownSuccessfulNoop=False))

def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);p.add_argument('--reader',type=Path,default=ROOT/'tools/gs_network/verify_elf.py');p.add_argument('--baseline',type=Path,default=ROOT/'docs/gs-foundation/attribute-construction/evidence/normal-paths.json');p.add_argument('--write',action='store_true');a=p.parse_args()
 manifest=json.loads((E/'source-manifest.json').read_text())
 for path,arg in [('tools/gs_network/verify_elf.py',a.reader),('docs/gs-foundation/attribute-construction/evidence/normal-paths.json',a.baseline)]:require(hashlib.sha256(arg.read_bytes()).hexdigest()==next(x['sha256'] for x in manifest['publishedDependencies'] if x['path']==path),'pinned input mismatch')
 m=load('elf_reader',a.reader);j=build(m.Elf(a.elf),a.elf,a.baseline);content=json.dumps(j,indent=2)+'\n';dest=E/'player-child-2e0-contract.json'
 if a.write:dest.write_text(content)
 else:require(dest.read_text()==content,'generated contract changed')
 print('PASS: 5 closed functions, 4 calls, 3 exact null QWORDs, no object reads/branches/allocations; matched existing vector; next +350 import remains explicit/unimplemented')
if __name__=='__main__':main()
