#!/usr/bin/env python3
"""Static decoding + bounded abstract address/constant facts. Does not execute GS or emulate native code."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PATHS_SHA='0a09e3928ae3ef254cfd3f7abaca157afdfd0f6ad4aacfaab5f85cad43b7c7ec'

_DECODE_CACHE={}

def analyze_fresh(functions,seed_unknown=None,allocation_succeeds=True):
    mem={};provenance={};writes=[];reads=[];branches=[];calls=[];paths={};allocations=[];returns=[]
    def put(off,n,val,site,record=True,region="child"):
     assert 0<=off and off+n<=(0x328 if region=='child' else 512),(region,off,n)
     flat=off+(0 if region=='child' else 0x10000)
     for i in range(n):mem[flat+i]=((val>>(8*i))&255) if isinstance(val,int) else ('symbolbyte',val,i);provenance[flat+i]=site
     if record:writes.append(dict(site=site,region=region,offset=off,width=n,value=val))
    initial=dict(mem)
    if seed_unknown is not None:
     for i in range(0x328):
      if i not in mem:mem[i]=(seed_unknown+i)%256;provenance[i]=-1

    def deref(ptr,n,site):
     assert isinstance(ptr,tuple) and ptr[0] in ('child','backing'),('nonlocal read',ptr,hex(site))
     off=ptr[1];flat=off+(0 if ptr[0]=='child' else 0x10000);v=[mem.get(flat+i) for i in range(n)];assert None not in v,('unknown field read',hex(off),n,hex(site))
     if all(isinstance(x,int) for x in v):x=sum(b<<(8*i) for i,b in enumerate(v))
     else:
      assert all(isinstance(b,tuple) and b[0]=='symbolbyte' and b[1]==v[0][1] and b[2]==i for i,b in enumerate(v)),('partial pointer',v)
      x=v[0][1]
     reads.append(dict(site=site,region=ptr[0],offset=off,width=n,value=x,lastStores=sorted(set(provenance[flat+i] for i in range(n)))))
     return x
    alias={'eax':'rax','ax':'rax','al':'rax','edi':'rdi','esi':'rsi','edx':'rdx','ecx':'rcx','ebx':'rbx','dl':'rdx','cl':'rcx','r12d':'r12','r13d':'r13'}
    def width(s):return 8 if s.startswith('QWORD') or (s.startswith('r') and not s.endswith('d')) else 4 if s.startswith('DWORD') or s.startswith('e') or s.endswith('d') else 2 if s.startswith('WORD') or s=='ax' else 1

    def decode(entry):
     if entry not in functions:raise ValueError(f'Unclosed fresh-path callee {entry:x}')
     return {site:(h,op) for site,h,op in functions[entry]}

    def analyze(entry,args,depth=0):
     assert depth<16,'call budget'
     regs=dict(args);stack={};flags=None;pc=entry;path=[]
     def rr(r):
      if r in regs:return regs[r]
      v=regs.get(alias.get(r,r));return v & ((1<<(8*width(r)))-1) if isinstance(v,int) else v
     def wr(r,v):
      base=alias.get(r,r)
      if r in ('al','ax','dl','cl'):
       old=regs.get(base);regs[base]=((old & ~((1<<(8*width(r)))-1))|v) if isinstance(old,int) and isinstance(v,int) else None;regs[r]=v
      else:
       for a,b in alias.items():
        if b==base:regs.pop(a,None)
       regs[base]=v & ((1<<(8*width(r)))-1) if isinstance(v,int) else v
     def addr(src):
      if src=='rax+rdx*1':
       a,d=rr('rax'),rr('rdx');assert isinstance(a,tuple) and a[0]=='backing' and isinstance(d,int);return ('backing',a[1]+d)
      m=re.fullmatch(r'([a-z0-9]+)([+-]0x[0-9a-f]+)?',src);assert m,('address',src)
      if m[1]=='rbp':return ('stack',m[2] or '0')
      a=rr(m[1]);d=int(m[2],16) if m[2] else 0
      assert isinstance(a,tuple) and a[0] in ('child','backing'),('address base',a,src,hex(pc))
      return (a[0],a[1]+d)
     def val(s):
      if re.fullmatch(r'(0x[0-9a-f]+|[0-9]+)',s):return int(s,0)
      if '[' not in s:return rr(s)
      p=addr(s[s.index('[')+1:s.index(']')])
      if p[0]=='stack':return stack.get(p[1])
      return deref(p,width(s),pc)
     def save(dst,v):
      if '[' not in dst:wr(dst,v);return
      p=addr(dst[dst.index('[')+1:dst.index(']')])
      if p[0]=='stack':stack[p[1]]=v
      else:
       assert v is not None,('unknown write',hex(pc));put(p[1],width(dst),v,pc,region=p[0])
     for _ in range(4000):
      assert pc in decode(entry),('branch left proved fresh path',hex(entry),hex(pc))
      h,op=decode(entry)[pc];path.append([pc,h,op]);mn=op.split()[0];ops=[x.strip() for x in op[len(mn):].strip().split(',')];nxt=pc+len(bytes.fromhex(h))
      if mn in ('push','pop','leave','nop'):pass
      elif mn=='ret':break
      elif mn=='mov':
       if ops!=['rbp','rsp']:save(ops[0],val(ops[1]))
      elif mn=='movzx':save(ops[0],val(ops[1]))
      elif mn=='cdqe':
       x=rr('eax');assert isinstance(x,int);wr('rax',x if x<0x80000000 else x-0x100000000)
      elif mn=='movsxd':
       v=val(ops[1]);assert isinstance(v,int);save(ops[0],v if v<0x80000000 else v-0x100000000)
      elif mn=='shl':
       v=val(ops[0]);assert isinstance(v,int);save(ops[0],v<<int(ops[1],0))
      elif mn=='lea':save(ops[0],addr(ops[1][ops[1].index('[')+1:ops[1].index(']')]))
      elif mn in ('add','sub'):
       if ops[0]!='rsp':
        a,d=val(ops[0]),val(ops[1]);assert a is not None and d is not None
        if isinstance(a,int) and isinstance(d,int):result=a+d if mn=='add' else a-d
        elif isinstance(a,tuple) and isinstance(d,int):result=(a[0],a[1]+d*(1 if mn=='add' else -1))
        elif isinstance(a,int) and isinstance(d,tuple) and mn=='add':result=(d[0],d[1]+a)
        else:raise ValueError('unsupported pointer arithmetic')
        save(ops[0],result)
      elif mn in ('cmp','test'):
       a,b=map(val,ops);assert a is not None and b is not None,('unknown comparison',hex(pc),ops)
       if mn=='test':
        assert a==b or isinstance(a,int) and isinstance(b,int)
        flags=(a==0 if a==b else (a&b)==0,False)
       else:
        bits=8*width(ops[0]);signed=lambda x:x-(1<<bits) if isinstance(x,int) and x>=(1<<(bits-1)) else x
        flags=(a==b,signed(a)<signed(b) if isinstance(a,int) and isinstance(b,int) else False)
      elif mn in ('sete','setne','setle','setg'):
       assert flags is not None;save(ops[0],int(flags[0] if mn=='sete' else not flags[0] if mn=='setne' else flags[0] or flags[1] if mn=='setle' else not flags[0] and not flags[1]))
      elif mn in ('je','jne','jmp'):
       target=int(ops[0].split()[0],16)
       if mn=='jmp':nxt=target
       else:
        assert flags is not None;take=flags[0] if mn=='je' else not flags[0]
        branches.append(dict(entry=entry,site=pc,target=target,taken=take,zeroFlag=flags[0],contextThis=args.get('rdi'),next=target if take else nxt))
        if take:nxt=target
      elif mn=='call':
       assert h.startswith('e8') and len(h)==10,('indirect call reached',hex(pc))
       target=pc+5+int.from_bytes(bytes.fromhex(h)[1:],'little',signed=True)
       args2={k:rr(k) for k in ['rdi','rsi','rdx','rcx','r8','r9']}
       calls.append(dict(site=pc,target=target,entry=entry,thisValue=args2['rdi'],secondValue=args2['rsi']))
       if target==0x1354b00:
        assert args2['rdi']==512,'exact bounded allocation request'
        allocations.append(dict(site=pc,bytes=512,conditionalResult='nonnull' if allocation_succeeds else 'null',nativeExecuted=False,globalEffectsModeled=False))
        result=('backing',0) if allocation_succeeds else 0
       elif target==0x44b268:
        assert args2['rdi'][0]=='child' and args2['rsi']==0 and isinstance(args2['rdx'],int)
        put(args2['rdi'][1],args2['rdx'],0,pc);result=args2['rdi']
       else:result=analyze(target,args2,depth+1)
       for r in ['rax','rcx','rdx','rdi','rsi','r8','r9']:
        wr(r,None)
       wr('rax',result);flags=None
      else:raise ValueError(('unsupported transfer',hex(entry),hex(pc),op))
      pc=nxt
     else:raise ValueError('instruction proof budget')
     old=paths.get(entry)
     assert old is None or old==path,('path differs',hex(entry))
     paths[entry]=path
     returns.append(dict(entry=entry,lowByte=rr('al')))
     return rr('rax')

    analyze(0x6b2a58,{'rdi':('child',0)})
    return dict(functionEntries=sorted(paths),allocations=allocations,returns=returns,calls=calls,branches=branches,reads=reads,writes=writes,
     unknownOffsets=[i for i in range(0x328) if provenance.get(i,-1)==-1],initialUnknownOffsets=[i for i in range(0x328) if i not in initial],
     finalByteFacts=[{'offset':i,'value':v} for i,v in sorted(mem.items())])

def load_module(name,path):
    spec=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m

def verify_paths(elf,elf_path,functions):
    allowed={'push','pop','leave','ret','nop','mov','movzx','movsxd','cdqe','shl','lea','add','sub','cmp','test','sete','setne','setle','setg','je','jne','jmp','call'}
    for entry,path in functions.items():
        assert path and path[0][0]==entry and path[-1][2]=='ret','fresh path boundary'
        end=max(site+len(bytes.fromhex(h)) for site,h,_ in path);key=(str(elf_path),entry,end)
        if key not in _DECODE_CACHE:
            raw=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={entry}',f'--stop-address={end}',str(elf_path)],text=True);decoded={}
            for line in raw.splitlines():
                m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2} )+)\s*([^ ].*)?',line)
                if m and m[3]:decoded[int(m[1],16)]=(bytes.fromhex(m[2]).hex(),m[3].split('#')[0].strip())
            _DECODE_CACHE[key]=decoded
        saved=[]
        for k,(site,h,op) in enumerate(path):
            b=bytes.fromhex(h);assert elf.read(site,len(b))==b,f'source bytes {site:x}'
            assert _DECODE_CACHE[key].get(site)==(h,op),f'operand annotation {site:x}'
            mn=op.split()[0];assert mn in allowed,('unproved transfer',mn)
            if mn=='push' and op.split()[1]!='rbp':saved.append(op.split()[1])
            if mn=='pop':assert saved.pop()==op.split()[1],'callee-saved balance'
            if mn=='call':
                assert b[0]==0xe8 and len(b)==5,'indirect call on fresh path'
                target=site+5+struct.unpack('<i',b[1:])[0]
                assert target in functions or target in (0x44b268,0x1354b00),'unclosed reachable direct call'
            addresses={x[0] for x in path};fall=site+len(b)
            if mn=='jmp':assert int(op.split()[1],16) in addresses,'jump PC'
            elif mn in ('je','jne'):assert fall in addresses or int(op.split()[1],16) in addresses,'conditional successor'
            elif mn!='ret':assert fall in addresses,'fallthrough PC'
        assert not saved,'callee-saved restore'

def verify_dependencies(root):
    manifest=json.loads((ROOT/'docs/gs-foundation/npc-child-14d8/evidence/source-manifest.json').read_text())
    for x in manifest['dependencies']:
        assert hashlib.sha256((root/x['path']).read_bytes()).hexdigest()==x['sha256'],'dependency hash: '+x['path']
    return manifest

def derive(functions,baseline):
    success=analyze_fresh(functions);failure=analyze_fresh(functions,allocation_succeeds=False)
    assert success['functionEntries']==sorted(functions)==failure['functionEntries'],'complete selected local closure'
    assert len(functions)==57 and len(success['calls'])==len(failure['calls'])==63
    assert (len(success['writes']),len(success['reads']),len(success['branches']))==(188,200,71)
    assert (len(failure['writes']),len(failure['reads']),len(failure['branches']))==(59,7,6)
    assert success['unknownOffsets']==failure['unknownOffsets'] and len(success['unknownOffsets'])==60
    assert [(x['site'],x['bytes']) for x in success['allocations']]==[(0xf61006,512)]
    assert next(x['lowByte'] for x in success['returns'] if x['entry']==0xf60fc2)==1
    assert next(x['lowByte'] for x in failure['returns'] if x['entry']==0xf60fc2)==0
    root=[c for c in success['calls'] if c['entry']==0x6b2a58]
    assert [(c['target'],c['thisValue'][1]) for c in root]==[
      (0x4a27ac,0x238),(0x4f3ebe,0x248),(0x69ba7c,0x278),(0x6bb7b2,0x2a8),(0x4f5000,0x2e0),(0x6bb84a,0x310),
      (0x44b268,0x34),(0x44b268,0x14),(0x44b268,4),(0xf60fc2,0x238),(0x4f3a26,0x248),(0x69bb14,0x278),(0x6bb8d2,0x2a8)]
    assert [x['taken'] for x in success['branches'] if x['site']==0xf6107c]==[True]*64+[False],'64 signed comparison iterations'
    assert [x['taken'] for x in failure['branches'] if x['site']==0xf6101f]==[True]
    assert [x for x in success['writes'] if x['region']=='backing']==[
      dict(site=site,region='backing',offset=i*8+o,width=4,value=i) for i in range(64) for site,o in [(0xf6104c,0),(0xf61066,4)]]
    assert all(x['region']=='child' for x in failure['writes']),'no node writes after null'
    assert success['writes'][-13:]==failure['writes'][-13:],'native false return still runs clears and final scalar'
    assert success['calls']==failure['calls'],'root has no bool gate'
    expected_null={0xf60f88:0x4a27b8,0x4f62b8:0x4fcc8f,0x659bec:0x69bfbd,0x6bbe4e:0x6bd851}
    for site,last in expected_null.items():
        reads=[x for x in success['reads'] if x['site']==site];assert len(reads)==1 and reads[0]['value']==0 and reads[0]['lastStores']==[last],('fresh-null preservation',hex(site))
    assert [x['taken'] for x in success['branches'] if x['site'] in [0x4f62a7,0x69bcc1,0x6bbe3d]]==[False]*3,'no recursive erase/destruction reached'
    shape=next(c['orderedLocalWrites'] for c in baseline['children'] if c['entry']==0x4f3ebe)
    canonical=[[w['offset'],w['width'],w['value']] for w in shape]
    def normalize(rows,base):
        return [[w['offset']-base,w['width'],['constant',w['value']] if isinstance(w['value'],int) else ['this',w['value'][1]-base]] for w in rows]
    for i,base in enumerate([0x248,0x278,0x2a8,0x2e0]):
        assert normalize(success['writes'][3+9*i:12+9*i],base)==canonical,'all nine source stores independently match representation'
    assert normalize(success['writes'][39:42],0x310)==[[0,8,['constant',0]],[8,8,['constant',0]],[16,8,['constant',0]]]
    assert [(w['offset'],w['width']) for w in success['writes'][42:45]]==[(0x34,512),(0x14,32),(4,16)]
    assert all(0<=w['offset'] and w['offset']+w['width']<=(0x328 if w['region']=='child' else 512) for w in success['writes'])
    assert all(not('rip' in op or 'fs:' in op or 'gs:' in op) for f in functions.values() for _,_,op in f),'local closure globals/TLS absent; external malloc boundary excluded explicitly'
    return success,failure

def build(elf_path,reader_path,dependency_root):
    verify_dependencies(dependency_root)
    reader=load_module('npc14d8_reader',reader_path);assert reader.PIN==PIN;elf=reader.Elf(elf_path)
    raw=(ROOT/'docs/gs-foundation/npc-child-14d8/evidence/normal-paths.json').read_bytes();assert hashlib.sha256(raw).hexdigest()==PATHS_SHA,'path catalog pin'
    fs={x['entry']:x['path'] for x in json.loads(raw)};verify_paths(elf,elf_path,fs)
    baseline=json.loads((dependency_root/'docs/gs-foundation/attribute-construction/evidence/attribute-construction-contract.json').read_text())
    success,failure=derive(fs,baseline)
    # Native source boundary is code-only. Runtime globals, caches and hook values are not read.
    boundary=dict(entry=0x1354b00,bytes=elf.read(0x1354b00,217).hex(),exactSymbols=[x for x in elf.symbols if x['address']==0x1354b00 and x['symbolType']==2],
      allocationCallSite=0xf61006,requestBytes=512,hookOrSlowPathTarget=0x1354950,threadCacheTailTarget=0x1340ca0,
      nativeExecuted=False,nativeGlobalOrHookStateRead=False,nativeGlobalEffectsEquivalent=False)
    assert set(x['symbol'] for x in boundary['exactSymbols'])=={'malloc','__libc_malloc'}
    assert all(x['size']==217 for x in boundary['exactSymbols'])
    assert elf.read(0x1354bb6,5)==bytes.fromhex('e995fdffff'),'malloc slow boundary'
    assert elf.read(0x1354ba0,5)==bytes.fromhex('e9fbc0feff'),'malloc thread cache tail boundary'
    assert elf.read(0x6b2b38,4)==bytes.fromhex('488b45e8'),'root reloads this, does not test initializer return'
    names={f'{a:x}':[x['symbol'] for x in elf.symbols if x['address']==a and x['symbolType']==2] for a in fs}
    # Compact facts keep all ordered writes/branches/reads without duplicating derived final bytes.
    for p in [success,failure]:p.pop('finalByteFacts');p.pop('initialUnknownOffsets')
    return json.dumps(dict(schemaVersion=1,elfSha256=PIN,entry=0x6b2a58,npcOffset=0x14d8,representedExtent=0x328,nativeSizeofClaimed=False,
      authority='GS_STATIC_LOCAL_CONDITIONAL_CONTRACT_WITH_NEW_MANAGED_STORAGE',exactEntrySymbols=names,success=success,nativeNullReturn=failure,nativeBoundary=boundary,
      conclusions=dict(sixMembersConstructedBeforeFills=True,fourDistinctTrees=True,firstThreeSameHeadersCleared=True,fourthTreeNotCleared=True,
       nullReturnIgnoredAtRoot=True,nativeNullPathStillCompletesLocalStores=True,sourceUnwrittenBytesInBoundedPrefix=60,
       localWriteSetPreservesPriorSiblings=True,originalNativeGlobalPreservationProven=False,newManagedStorageIsolation=True),
      boundaries=dict(arbitraryReuse=False,nonemptyTreeClear=False,nativeOuterDestructor=False,wholeNpcComplete=False,root1a28Applied=False,npcResetApplied=False,poolReady=False,worlddbUsed=False),
      managedAdaptation=dict(backingLogicalBytes=512,logicalAllocationRequests=1,partialChildPublishedOnFailure=False,failureBeforePublicationIsNew=True,
        nativeHooksImplemented=False,clrHeapOverheadClaimed=False,ownerDisposalIsNew=True)),indent=2)+'\n'
def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--dependency-root',type=Path,default=os.environ.get('GS_DEPENDENCY_ROOT',ROOT));p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    out=build(a.elf,a.dependency_root/'tools/gs_network/verify_elf.py',a.dependency_root);dest=ROOT/'docs/gs-foundation/npc-child-14d8/evidence/construction-contract.json'
    if a.write:dest.write_text(out)
    else:assert dest.read_text()==out,'contract mismatch'
    print('PASS +14d8: 57 local functions; 188 success writes / 59 native-null writes; 60 bounded unknown bytes; native allocator remains external')
if __name__=='__main__':main()
