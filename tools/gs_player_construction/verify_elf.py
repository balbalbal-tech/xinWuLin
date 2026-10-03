#!/usr/bin/env python3
"""Static pinned ELF proof. Only disassembles bytes and propagates local address/constant facts.
Never loads or executes the original executable, libraries, scripts, or its external state.
"""
import argparse,hashlib,importlib.util,json,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
EVIDENCE=ROOT/'docs/gs-foundation/player-construction/evidence'
RANGES=[(0x4bbbaa,0x4bbd36,'pool block including rollback'),(0x4d9010,0x4d9c5a,'normal constructor'),(0x4d9c5a,0x4da29c,'constructor unwind cleanup'),(0x4f2ce2,0x4f2d43,'finite child leaf')]
def require(ok,msg):
 if not ok:raise ValueError(msg)
def decode(elf,path,start,end):
 out=subprocess.run(['objdump','-d','-M','intel','--insn-width=16',f'--start-address={start}',f'--stop-address={end}',str(path)],check=True,text=True,capture_output=True).stdout
 rows=[]
 for line in out.splitlines():
  m=re.match(r'^\s*([0-9a-f]+):\s+((?:[0-9a-f]{2} )+)\s+(.+)$',line)
  if not m:continue
  va=int(m[1],16);b=bytes.fromhex(m[2]);op=m[3].split('#')[0].strip()
  # Do not record nearest-symbol annotations as function names.
  op=re.sub(r'\s*<.*>$','',op).strip()
  require(elf.read(va,len(b))==b,f'disassembler byte mismatch {va:x}')
  rows.append(dict(site=va,hex=b.hex(),operation=op))
 require(rows and rows[0]['site']==start and rows[-1]['site']+len(bytes.fromhex(rows[-1]['hex']))==end,'range not fully instruction decoded')
 require(all(a['site']+len(bytes.fromhex(a['hex']))==b['site'] for a,b in zip(rows,rows[1:])),'decode gap')
 return rows

def imported_symbol(elf,target):
 b=elf.read(target,6)
 if b[:2]!=b'\xff\x25':return None
 got=target+6+struct.unpack('<i',b[2:])[0];r=elf.relocations.get(got)
 if r is None:return None
 require(r['type']==7 and r['addend']==0,'PLT relocation')
 return dict(symbol=r['symbol'],plt=target,got=got,hex=b.hex())

def inventory(elf,rows):
 # Direct straight-line constructor has no branch or loop. Callees remain opaque.
 # Registers are clobbered after each call; no callee return state is fabricated.
 regs={'rdi':('player',0)};stack={};calls=[];stores=[];reads=[]
 alias={'eax':'rax','edx':'rdx','esi':'rsi','edi':'rdi','ecx':'rcx'}
 def rr(r):return regs.get(alias.get(r,r),('unknown',r))
 def addr(src,site,size):
  m=re.fullmatch(r'([a-z0-9]+)([+-]0x[0-9a-f]+)?',src);require(m is not None,'unexpected address '+src)
  base=m[1];off=int(m[2],16) if m[2] else 0
  if base=='rbp':return ('stack',off)
  if base=='rip':return ('absolute',site+size+off)
  v=rr(base);require(v[0] in ('player','absolute','vtable'),'unresolved memory base '+repr(v));return (v[0],v[1]+off)
 def value(src,site,size):
  if re.fullmatch(r'0x[0-9a-f]+|[0-9]+',src):return ('constant',int(src,0))
  if '[' not in src:return rr(src)
  a=addr(src[src.index('[')+1:src.index(']')],site,size)
  if a[0]=='stack':return stack[a[1]]
  if a[0]=='absolute' and a[1] in elf.relocations:
   r=elf.relocations[a[1]];require(r['symbol']=='_ZTV7KPlayer','unexpected global read');return ('vtable',r['address'])
  reads.append(dict(site=site,address=a));return ('unknown','memory')
 for row in rows:
  site=row['site'];b=bytes.fromhex(row['hex']);op=row['operation'];mn=op.split()[0]
  args=[x.strip() for x in op[len(mn):].strip().split(',')]
  if mn in ('push','pop','leave','ret','nop'):continue
  if mn=='mov':
   if args==['rbp','rsp']:continue
   dst,src=args;v=value(src,site,len(b))
   if '[' in dst:
    a=addr(dst[dst.index('[')+1:dst.index(']')],site,len(b))
    if a[0]=='stack':stack[a[1]]=v
    else:
     require(a[0]=='player' and v[0]!='unknown','unknown non-stack write')
     width={'QWORD':8,'DWORD':4,'WORD':2,'BYTE':1}[dst.split()[0]]
     stores.append(dict(site=site,offset=a[1],width=width,valueKind=v[0],value=v[1],hex=row['hex']))
   else:regs[alias.get(dst,dst)]=v
  elif mn=='lea':regs[args[0]]=addr(args[1][args[1].index('[')+1:args[1].index(']')],site,len(b))
  elif mn in ('add','sub'):
   if args[0]=='rsp':continue
   v=rr(args[0]);require(v[0] in ('player','absolute','vtable'),'unknown arithmetic')
   regs[args[0]]=(v[0],v[1]+int(args[1],0)*(1 if mn=='add' else -1))
  elif mn=='call':
   require(b[0]==0xe8 and len(b)==5,'indirect call');target=site+5+struct.unpack('<i',b[1:])[0]
   this=rr('rdi');require(this[0]=='player','call not Player-relative')
   syms=[s['symbol'] for s in elf.symbols if s['address']==target and s['symbol']]
   call=dict(site=site,target=target,thisOffset=this[1],secondArgument=rr('rsi'),thirdArgument=rr('rdx'),hex=row['hex'],exactTargetSymbols=syms,importBinding=imported_symbol(elf,target),footprintStatus='callee transitive footprint unclosed')
   if target==0x44b268:
    require(call['importBinding']['symbol']=='memset','memset PLT binding')
    require(rr('rsi')==('constant',0) and rr('rdx')[0]=='constant','memset args')
    call['footprintStatus']='exact direct memset footprint';call['knownWriteExtent']=rr('rdx')[1]
   if target==0x4f2ce2:
    call['footprintStatus']='closed leaf; eight constant DWORD stores';call['knownWriteExtent']=0x20
   if target==0x4f3376:call['footprintStatus']='Core closure previously proved; child/header knownness preserved; not Player completion'
   if target==0x4f3ebe:call['footprintStatus']='fresh tree header previously proved; writes within 0x30; unknown prefix/padding'
   if target==0x4f24a4:call['footprintStatus']='KIndexNode previously proved; 0x20-byte write extent'
   calls.append(call)
   for r in ('rax','rdi','rsi','rdx','rcx','r8','r9','r10','r11'):regs[r]=('unknown','call clobber')
  else:raise ValueError(f'unexpected direct constructor instruction {site:x}: {op}')
 require(not reads,'normal constructor unexpectedly reads Player data')
 return calls,stores

def build(elf,elf_path):
 decoded={a:decode(elf,elf_path,a,b) for a,b,_ in RANGES}
 normal=decoded[0x4d9010];calls,stores=inventory(elf,normal)
 require(len(calls)==90,'normal direct call count');require(normal[-1]['operation']=='ret','normal endpoint')
 require(calls[0]['target']==0x4f3376,'normal base call')
 require(any(x['site']==0x4d90bc and x['target']==0x4f2ce2 and x['thisOffset']==0x35c for x in calls),'leaf association')
 def exact(va,hexbytes):require(elf.read(va,len(bytes.fromhex(hexbytes)))==bytes.fromhex(hexbytes),f'instruction mismatch {va:x}')
 checks={0x4bbc36:'e8d5d30100',0x4bbc3b:'4981c7902e0900',0x4bbc00:'4869c3d2250100',0x4bbc07:'4883c001',0x4bbc0b:'48c1e003',0x4bbbfa:'83e801',0x4d902f:'488b15aa499b01',0x4d9036:'488d5210',0x4d903a:'488910',0x4d9887:'c7400c00000000'}
 for a,h in checks.items():exact(a,h)
 r=elf.relocations[0x1e8d9e0];require(r['type']==6 and r['addend']==0 and r['symbol']=='_ZTV7KPlayer' and r['address']==0x1c20ce0 and r['size']==48,'KPlayer GOT/vtable')
 require(not [s for s in elf.symbols if s['address'] in (0x4d9010,0x4f2ce2) and s['symbol']],'unexpected exact constructor symbol')
 require(elf.named('_ZTVN10__cxxabiv120__si_class_type_infoE')['address']+16==struct.unpack('<Q',elf.read(0x1c20e00,8))[0],'single-base RTTI type')
 require(elf.named('_ZTVN10__cxxabiv117__class_type_infoE')['address']+16==struct.unpack('<Q',elf.read(0x1c20c70,8))[0],'Core RTTI kind')
 require(elf.read(0x1c20ce8,8)==struct.pack('<Q',0x1c20e00),'vtable RTTI')
 require(elf.read(0x1c20e08,16)==struct.pack('<QQ',0x1365b50,0x1c20c70),'Player RTTI name/base')
 require(elf.read(0x1365b50,9)==b'7KPlayer\0','Player type name')
 require(elf.read(0x135fcc3,14)==b'11KCoreObject\0','Core type name')
 leaf=decoded[0x4f2ce2];leafCalls,leafStores=inventory(elf,leaf)
 require(leafCalls==[],'leaf call closure')
 expectedSites=[0x4f2cee,0x4f2cf8,0x4f2d03,0x4f2d0e,0x4f2d19,0x4f2d24,0x4f2d2f,0x4f2d3a]
 expectedValues=[0xffffffff,0xffffffff,0,0,100,0,0,0]
 require([(w['site'],w['offset'],w['width'],w['valueKind'],w['value']) for w in leafStores]==[(a,i*4,4,'constant',v) for i,(a,v) in enumerate(zip(expectedSites,expectedValues))],'leaf exact stores')
 unwind=[]
 for row in decoded[0x4d9c5a]:
  if row['operation'].startswith('call '):
   b=bytes.fromhex(row['hex']);require(len(b)==5 and b[0]==0xe8,'unwind indirect call')
   unwind.append(dict(site=row['site'],target=row['site']+5+struct.unpack('<i',b[1:])[0],hex=row['hex']))
 init=[c for c in calls if c['site']<=0x4d9486]
 # Placement distances are intentionally not sizeof or write bounds.
 offsets=sorted({c['thisOffset'] for c in init if c['thisOffset']>0})
 placements=[dict(offset=x,nextObservedInitializerOffset=(offsets[i+1] if i+1<len(offsets) else None),notASizeOrFootprint=True) for i,x in enumerate(offsets)]
 return dict(schemaVersion=1,authority='GS_STATIC_ELF_ONLY',elfSha256=PIN,
  pool=dict(blockEntry=0x4bbbaa,constructorCallSite=0x4bbc36,constructorEntry=0x4d9010,arrayStride=0x92e90,countExpression='block stride minus one',allocationExpression='count * 0x92e90 + 8-byte array cookie',firstPublishedIndex='block * stride + 1',reservedBlockZero=True,managedPlayerMaterialization=False),
  typeProof=dict(constructorExactOriginalSymbol=None,vtableSymbol='_ZTV7KPlayer',got=0x1e8d9e0,vtable=0x1c20ce0,storedAddressPoint=0x1c20cf0,rtti=0x1c20e00,typeName='7KPlayer',baseRtti=0x1c20c70,baseName='11KCoreObject',notNpcSubclass=True),
  normal=dict(start=0x4d9010,endExclusive=0x4d9c5a,branchCount=0,directCallCount=len(calls),initialPhaseCallCount=len(init),laterPhaseCallCount=len(calls)-len(init),directStoreCount=len(stores),calls=calls,directStores=stores,placementBoundaries=placements,footprintWarning='Full direct inventory, not complete transitive Player write-set. Opaque callee footprints remain unknown, never bounded by adjacent placements.'),
  unwind=dict(start=0x4d9c5a,endExclusive=0x4da29c,calls=unwind,implemented=False),
  leaf=dict(entry=0x4f2ce2,endExclusive=0x4f2d43,callSite=0x4d90bc,playerOffset=0x35c,writeExtent=0x20,exactOriginalSymbol=None,branchCount=0,callCount=0,stores=leafStores,unknownInsideWriteExtent=[],outsideWriteExtent='unknown to this isolated operation; no enclosing child sizeof inferred',notFinalPlayerState=True),
  functions=[dict(start=a,endExclusive=b,meaning=label,sha256=hashlib.sha256(elf.read(a,b-a)).hexdigest()) for a,b,label in RANGES],
  checks=[dict(address=a,hex=h) for a,h in checks.items()],instructionWitnesses=decoded,
  boundaries=dict(originalCodeRun=False,worlddbRead=False,credentialsRead=False,socketsOpened=False,playerConstructed=False,poolMaterialized=False,unknownCallsTreatedAsNoop=False))

def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,required=True);p.add_argument('--reader',type=Path,default=ROOT/'tools/gs_network/verify_elf.py');p.add_argument('--write',action='store_true');a=p.parse_args()
 manifest=json.loads((EVIDENCE/'source-manifest.json').read_text());expected=next(r['sha256'] for r in manifest['readOnlySourceDependencies'] if r['path']=='tools/gs_network/verify_elf.py')
 require(hashlib.sha256(a.reader.read_bytes()).hexdigest()==expected,'read-only ELF reader hash mismatch')
 spec=importlib.util.spec_from_file_location('pinned_elf_reader',a.reader);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
 report=build(m.Elf(a.elf),a.elf);content=json.dumps(report,indent=2)+'\n';dest=EVIDENCE/'player-construction-contract.json'
 if a.write:dest.write_text(content)
 else:require(dest.read_text()==content,'generated evidence differs')
 print(f"PASS: 90 normal direct calls, {report['normal']['directStoreCount']} direct stores, {len(report['unwind']['calls'])} separated unwind calls; exact pool/vtable/RTTI; 8-store +35c leaf; no original GS execution")
if __name__=='__main__':main()
