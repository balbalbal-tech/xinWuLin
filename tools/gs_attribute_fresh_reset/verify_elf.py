#!/usr/bin/env python3
"""Static decoding + bounded abstract address/constant facts. Does not execute GS or emulate native code."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PATHS_SHA='bbefeb0ef756517adf812b1a73e3e4b5d3500e0b769f232aa1382c6a04104786'
_DECODE_CACHE={}

def analyze_fresh(constructor,functions,mutate=None,seed_unknown=None):
    mem={};provenance={};writes=[];reads=[];branches=[];calls=[];paths={};cache={}
    def put(off,n,val,site,record=True):
     assert 0<=off and off+n<=0xd38,(off,n)
     for i in range(n):mem[off+i]=((val>>(8*i))&255) if isinstance(val,int) else ('symbolbyte',val,i);provenance[off+i]=site
     if record:writes.append(dict(site=site,offset=off,width=n,value=val))
    for w in constructor['rootOrderedWrites']:
     v=w['value'];v=v[1] if v[0]=='constant' else ('attr',v[1]) if v[0]=='this' else tuple(v)
     put(w['offset'],w['width'],v,w['site'],False)
    initial=dict(mem)
    if seed_unknown is not None:
     for i in range(0xd38):
      if i not in mem:mem[i]=(seed_unknown+i)%256;provenance[i]=-1
    if mutate is not None:mutate(mem,provenance)

    def deref(ptr,n,site):
     assert isinstance(ptr,tuple) and ptr[0]=='attr',('nonlocal read',ptr,hex(site))
     off=ptr[1];v=[mem.get(off+i) for i in range(n)];assert None not in v,('unknown field read',hex(off),n,hex(site))
     if all(isinstance(x,int) for x in v):x=sum(b<<(8*i) for i,b in enumerate(v))
     else:
      assert all(isinstance(b,tuple) and b[0]=='symbolbyte' and b[1]==v[0][1] and b[2]==i for i,b in enumerate(v)),('partial pointer',v)
      x=v[0][1]
     reads.append(dict(site=site,offset=off,width=n,value=x,lastStores=sorted(set(provenance[off+i] for i in range(n)))))
     return x
    alias={'eax':'rax','ax':'rax','al':'rax','edi':'rdi','esi':'rsi','edx':'rdx','ecx':'rcx','ebx':'rbx','dl':'rdx','cl':'rcx'}
    def width(s):return 8 if s.startswith('QWORD') or s.startswith('r') else 4 if s.startswith('DWORD') or s.startswith('e') else 2 if s.startswith('WORD') or s=='ax' else 1

    def decode(entry):
     if entry not in functions:raise ValueError(f'Unclosed fresh-path callee {entry:x}')
     return {site:(h,op) for site,h,op in functions[entry]}
    serial=0

    def analyze(entry,args,depth=0):
     nonlocal serial
     assert depth<16,'call budget'
     serial+=1;cid=serial;regs=dict(args);stack={};flags=None;pc=entry;path=[];localreads=len(reads)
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
       regs[base]=v & 0xffffffff if width(r)==4 and isinstance(v,int) else v
     def addr(src):
      m=re.fullmatch(r'([a-z0-9]+)([+-]0x[0-9a-f]+)?',src);assert m,('address',src)
      if m[1]=='rbp':return ('stack',m[2] or '0')
      a=rr(m[1]);d=int(m[2],16) if m[2] else 0
      assert isinstance(a,tuple) and a[0]=='attr',('address base',a,src,hex(pc))
      return ('attr',a[1]+d)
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
       assert v is not None,('unknown write',hex(pc));put(p[1],width(dst),v,pc)
     for _ in range(1000):
      assert pc in decode(entry),('branch left proved fresh path',hex(entry),hex(pc))
      h,op=decode(entry)[pc];path.append([pc,h,op]);mn=op.split()[0];ops=[x.strip() for x in op[len(mn):].strip().split(',')];nxt=pc+len(bytes.fromhex(h))
      if mn in ('push','pop','leave','nop'):pass
      elif mn=='ret':break
      elif mn=='mov':
       if ops!=['rbp','rsp']:save(ops[0],val(ops[1]))
      elif mn=='movzx':save(ops[0],val(ops[1]))
      elif mn=='lea':save(ops[0],addr(ops[1][ops[1].index('[')+1:ops[1].index(']')]))
      elif mn in ('add','sub'):
       if ops[0]!='rsp':
        a=val(ops[0]);d=val(ops[1])*(1 if mn=='add' else -1);assert a is not None
        save(ops[0],a+d if isinstance(a,int) else (a[0],a[1]+d))
      elif mn in ('cmp','test'):
       a,b=map(val,ops);assert a is not None and b is not None,('unknown comparison',hex(pc),ops)
       if mn=='test':
        assert a==b or isinstance(a,int) and isinstance(b,int),('test',a,b)
        flags=(a==0 if a==b else (a&b)==0)
       else:flags=a==b
      elif mn in ('sete','setne'):
       assert flags is not None;save(ops[0],int(flags if mn=='sete' else not flags))
      elif mn in ('je','jne','jmp'):
       target=int(ops[0].split()[0],16)
       if mn=='jmp':nxt=target
       else:
        assert flags is not None;take=flags if mn=='je' else not flags
        branches.append(dict(entry=entry,site=pc,target=target,taken=take,zeroFlag=flags,contextThis=args.get('rdi'),next=target if take else nxt))
        if take:nxt=target
      elif mn=='call':
       assert h.startswith('e8') and len(h)==10,('indirect call reached',hex(pc))
       target=pc+5+int.from_bytes(bytes.fromhex(h)[1:],'little',signed=True)
       args2={k:rr(k) for k in ['rdi','rsi','rdx','rcx','r8','r9']}
       calls.append(dict(site=pc,target=target,entry=entry,thisValue=args2['rdi'],secondValue=args2['rsi']))
       if target==0x44b268:
        assert args2['rdi'][0]=='attr' and args2['rsi']==0 and isinstance(args2['rdx'],int)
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
     return rr('rax')

    analyze(0x606ee2,{'rdi':('attr',0)})
    return dict(functionEntries=sorted(paths),calls=calls,branches=branches,reads=reads,writes=writes,
     unknownOffsets=[i for i in range(0xd38) if i not in mem],initialUnknownOffsets=[i for i in range(0xd38) if i not in initial],
     finalByteFacts=[{'offset':i,'value':v} for i,v in sorted(mem.items())])

def load_module(name,path):
    spec=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m

def verify_paths(elf,elf_path,functions):
    allowed={'push','pop','leave','ret','nop','mov','movzx','lea','add','sub','cmp','test','sete','setne','je','jne','jmp','call'}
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
                assert target in functions or target==0x44b268,'unclosed reachable direct call'
            if k+1<len(path):
                nextpc=path[k+1][0];fall=site+len(b)
                if mn=='jmp':assert nextpc==int(op.split()[1],16),'jump PC'
                elif mn in ('je','jne'):assert nextpc in (fall,int(op.split()[1],16)),'conditional PC'
                else:assert nextpc==fall,'fallthrough PC'
        assert not saved,'callee-saved restore'

def build(elf_path,reader_path,constructor_verifier,mutate=None):
    reader=load_module('fresh_reset_reader',reader_path);assert reader.PIN==PIN;e=reader.Elf(elf_path)
    ctor=load_module('fresh_reset_constructor',constructor_verifier)
    constructor=json.loads(ctor.build(elf_path,reader_path)) # Re-proves all 80 ctor paths and their write sets.
    p=ROOT/'docs/gs-foundation/attribute-fresh-reset/evidence/fresh-paths.json';raw=p.read_bytes()
    assert hashlib.sha256(raw).hexdigest()==PATHS_SHA,'fresh path artifact pin'
    functions={x['entry']:x['path'] for x in json.loads(raw)['functions']};assert len(functions)==76
    verify_paths(e,elf_path,functions)
    proof=analyze_fresh(constructor,functions,mutate=mutate)
    assert proof['functionEntries']==sorted(functions),'all supplied paths used'
    assert len(proof['calls'])==203 and len(proof['branches'])==29 and len(proof['reads'])==37 and len(proof['writes'])==93,'closure counts'
    assert next(c for c in proof['calls'] if c['site']==0x606efb)['secondValue']==1,'source prerequisite flag'
    assert len(proof['initialUnknownOffsets'])==484 and len(proof['unknownOffsets'])==223,'bounded unknown counts'
    children=constructor['children'];occupied=set();child_preservation=[]
    for child in children:
        o,n=child['offset'],child['extent'];occupied.update(range(o,o+n));child_preservation.append({'offset':o,'extent':n,'sameInstanceRequired':True})
    # Native self/vtable references remain symbolic. No reset write creates a new object or pointer.
    ctor_final={}
    for x in constructor['rootOrderedWrites']:
        v=x['value'];v=v[1] if v[0]=='constant' else ('attr',v[1]) if v[0]=='this' else tuple(v)
        for i in range(x['width']):ctor_final[x['offset']+i]=(v>>(8*i))&255 if isinstance(v,int) else ('symbolbyte',v,i)
    final={x['offset']:x['value'] for x in proof.pop('finalByteFacts')}
    assert all(final.get(i)==ctor_final.get(i) for i in occupied),'typed child facts changed'
    scalar_unknown=[i for i in proof['unknownOffsets'] if i not in occupied]
    assert scalar_unknown==list(range(0x7cc,0x7d0))+list(range(0x9cc,0x9d0))+list(range(0xa6c,0xa70))+list(range(0xcd5,0xcd8)),'preserved scalar gaps'
    assert all(not set(range(w['offset'],w['offset']+w['width'])).intersection(set(range(0xa80,0xa88))|set(range(0xa90,0xa98))) for w in proof['writes']),'owners never rewritten'
    # Both actual no-op leaf bodies are decoded in the reachable closure, not replaced by assumed empty ranges.
    assert 0x4be634 in functions and 0x61b6ba in functions
    assert all(c['target'] not in [0x710bfe,0x4f2344,0xb185a0] for c in proof['calls']),'opaque body reached'
    root_writes=[x for x in proof['writes'] if 0x606ee2<=x['site']<0x60731c]
    assert len(root_writes)==15 and root_writes[0]=={'site':0x6070b3,'offset':0,'width':0x7cc,'value':0}
    assert root_writes[1]=={'site':0x6070bc,'offset':0x2f8,'width':4,'value':10},'fill before override'
    # Scalar writes in this fresh-only trace do not intersect any held typed-child region.
    assert all(not occupied.intersection(range(x['offset'],x['offset']+x['width'])) for x in root_writes)
    root_boundary_order=[]
    direct={x['site']:x for x in proof['calls'] if x['entry'] in [0x606ee2,0x60df58]}
    stores={x['site']:x for x in root_writes}
    def boundaries(entry):
        for site,_,_ in functions[entry]:
            if site in direct:
                c=direct[site];assert c['thisValue'][0]=='attr'
                root_boundary_order.append(dict(site=site,entry=c['target'],offset=c['thisValue'][1]))
                if c['target']==0x60df58:boundaries(0x60df58)
            elif site in stores:root_boundary_order.append(dict(site=site,entry=0,offset=stores[site]['offset']))
    boundaries(0x606ee2)
    # Caller evidence is intentionally compact: actual attribute call, NPC reset first call, then Character reset.
    caller_spans={0x5a9999:'488b45d84805c00100004889c7e837d50500',0x5a99ab:'488b45d84889c7e823610500',0x5a9081:'e806090000'}
    for site,h in caller_spans.items():assert e.read(site,len(bytes.fromhex(h)))==bytes.fromhex(h),f'caller span {site:x}'
    exact_symbols=[x for x in e.symbols if x['address'] in functions and x['symbol']]
    report={'schemaVersion':1,'elfSha256':PIN,'authority':'GS_STATIC_FRESH_ONLY_BRANCH_AND_LOCAL_WRITE_PROOF',
      'scope':{'constructorEntry':0x60633c,'resetEntry':0x606ee2,'prerequisiteEntry':0x60df58,'prerequisiteFlag':1,'representedExtent':0xd38,'nativeSizeofClaimed':False,
      'constructorProofFunctions':80,'freshResetFunctions':76,'expandedCalls':203,'conditionalDecisions':29,'objectReads':37,'expandedWrites':93,'onlyExternalImport':'memset'},
      'exactEntrySymbols':exact_symbols,'callerSpans':[dict(site=k,bytes=v) for k,v in caller_spans.items()],'proof':proof,'rootBoundaryOrder':root_boundary_order,'rootOrderedWrites':root_writes,'sameChildInstances':child_preservation,
      'preservation':{'allTypedChildFinalFactsUnchanged':True,'bothOwnersPreservedKnownNull':True,'constructorUnknownBytesInPrefix':484,'resetUnknownBytesInPrefix':223,'uncontainedUnknownOffsets':scalar_unknown},
      'sourceScalarFinalBytes':[{'offset':i,'value':final.get(i)} for i in range(0xd38) if i not in occupied],
      'excludedBranches':[
       {'condition':'three dual-sentinel First results are null','sites':[0x60e03d,0x606fcf,0x60709c],'excludes':'node effects 710bfe, unlink4f2344 and virtual destructor+8; flag1 does not itself bypass destruction'},
       {'condition':'seven distinct erase variants receive null tree roots','sites':[0x4bb559,0x4f62a7,0x6179f3,0x617aa3,0x617b41,0x617bdf,0x617d3f],'excludes':'all recursive/nonempty node destruction and deallocation'},
       {'condition':'ring first pointer equals its own header','sites':[0x4c023d],'excludes':'ring node allocator/destructor path'},
       {'condition':'event owner+10 is constructor-proved null and all preceding writes preserve it','sites':[0xb17292],'excludes':'event ring traversal, counter/owner writes, b185a0 factory release and b1ea7c clear'}],
      'managedPolicies':['private constructor creates and resets without input, callback or external mutation window','same 26 child instances retained; original idempotent fresh-field writes represented by equal held state','NEW internal fresh invariants fail closed on changed dependency behavior','owned scalar/order observations; no pointer serialization or readiness token'],
      'boundaries':{'arbitraryReusedResetSupported':False,'nonemptyCleanupSupported':False,'npcComplete':False,'poolMaterialized':False,'identityAllocated':False,'worldHeartbeatNetworkBound':False,'nativeOrLuaExecuted':False,'worlddbOrCredentialsRead':False,'exceptionUnwindClaimed':False}}
    return json.dumps(report,indent=2)+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));p.add_argument('--constructor-verifier',type=Path,default=os.environ.get('GS_ATTRIBUTE_CONSTRUCTOR_VERIFIER',ROOT/'tools/gs_attribute_construction/verify_elf.py'));p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    out=build(a.elf,a.network_verifier,a.constructor_verifier);dest=ROOT/'docs/gs-foundation/attribute-fresh-reset/evidence/attribute-fresh-reset-contract.json'
    if a.write:dest.write_text(out)
    else:assert dest.read_text()==out,'derived contract mismatch'
    print('PASS 76 fresh paths, 203 expanded calls, 29 proved branches, 37 field reads, 93 ordered writes; all 26 child instances retained')
if __name__=='__main__':main()
