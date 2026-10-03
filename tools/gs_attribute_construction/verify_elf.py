#!/usr/bin/env python3
"""Static normal-path and symbolic local-write verification. No original code is executed."""
import argparse,hashlib,importlib.util,json,os,re,struct,sys,subprocess
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PATHS_SHA='b1ebfcfcdee9e1f4f53e97840f64eb5bd84fc0fd7b8c79c4ddc4847b5b5037ed'
CHILDREN=[(0x7d0,0x4f3ebe,48,'tree'),(0x800,0x4f3ebe,48,'tree'),(0x830,0x4f3ebe,48,'tree'),(0x860,0x4f3ebe,48,'tree'),
(0x890,0x4bfcc6,16,'ring'),(0x8a0,0x4f501a,24,'vector'),(0x8b8,0x4f501a,24,'vector'),(0x8d0,0x4f501a,24,'vector'),(0x8e8,0x616976,24,'vector'),
(0x900,0x6169fe,48,'tree'),(0x930,0x616a96,48,'tree'),(0x960,0x616a96,48,'tree'),(0x990,0x616a96,48,'tree'),(0x9d0,0x616b2e,48,'tree'),(0xa00,0x616b2e,48,'tree'),(0xa30,0x616bc6,48,'tree'),
(0xa70,0xb171b8,32,'event'),(0xa98,0x4b9cfa,48,'dual-list'),(0xac8,0x4b9cfa,48,'dual-list'),(0xaf8,0x616c5e,48,'tree'),(0xb58,0x4b9cfa,48,'dual-list'),
(0xb88,0x4f3ebe,48,'tree'),(0xbb8,0x4f3ebe,48,'tree'),(0xbe8,0x4f5000,48,'tree'),(0xcd8,0x616cf6,48,'tree'),(0xd08,0x616d8e,48,'tree')]

_DISASSEMBLY_CACHE={}

def build(elf_path,reader_path):
    spec=importlib.util.spec_from_file_location('attribute_reader',reader_path);v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
    v.require(v.PIN==PIN,'reader pin');e=v.Elf(elf_path);req=v.require
    p=ROOT/'docs/gs-foundation/attribute-construction/evidence/normal-paths.json';raw=p.read_bytes()
    req(hashlib.sha256(raw).hexdigest()==PATHS_SHA,'normal path artifact fingerprint');data=json.loads(raw);funcs={x['entry']:x for x in data['functions']};req(len(funcs)==80,'normal function count')
    # Verify each supplied instruction against pinned code, every direct normal edge, and path PC continuity.
    for entry,f in funcs.items():
        key=(str(elf_path),entry)
        if key not in _DISASSEMBLY_CACHE:
            end=max(site+len(bytes.fromhex(h)) for site,h,_ in f['normal'])
            output=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={entry}',f'--stop-address={end}',str(elf_path)],text=True)
            decoded={}
            for line in output.splitlines():
                match=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2} )+)\s*([^ ].*)?',line)
                if match and match[3]:decoded[int(match[1],16)]=(bytes.fromhex(match[2]).hex(),match[3].split('#')[0].strip())
            _DISASSEMBLY_CACHE[key]=decoded
        decoded=_DISASSEMBLY_CACHE[key]
        pc=entry;calls=[]
        for n,(site,h,op) in enumerate(f['normal']):
            b=bytes.fromhex(h);req(site==pc and e.read(site,len(b))==b,f'normal path bytes/PC {site:x}')
            req(decoded.get(site)==(h,op.split('#')[0].strip()),f'disassembly operand mismatch {site:x}')
            mnemonic=op.split()[0]
            req(mnemonic in ['push','pop','mov','lea','add','sub','call','jmp','leave','ret','nop'],'unsupported normal instruction')
            if mnemonic=='call':
                req(b[0]==0xe8 and len(b)==5,'non-direct normal call');t=site+5+struct.unpack('<i',b[1:])[0]
                req(t in funcs or t==0x44b268,'unclosed normal callee');calls.append([site,t])
            if mnemonic=='jmp':
                req(b[0] in [0xe9,0xeb],'jump opcode');pc=site+len(b)+int.from_bytes(b[1:],'little',signed=True)
            else:pc=site+len(b)
            if mnemonic=='ret':req(n==len(f['normal'])-1 and b==b'\xc3','normal return boundary')
        req(f['normal'][-1][2]=='ret' and calls==f['calls'],'normal call/return inventory')
    b=e.read(0x44b268,6);req(b[:2]==b'\xff\x25','memset PLT');got=0x44b268+6+struct.unpack('<i',b[2:])[0];req(e.relocations[got]['symbol']=='memset','memset import')
    req(e.relocations[0x1e8a8e8]['symbol']=='_ZTV5KNode','only allowed global vtable read')
    # Abstract pointer-flow analysis of the documented, branch-free constructor instructions.
    # Values are symbolic this+offset / vtable-symbol / integer constants; no native addresses are dereferenced.
    cache={};active=set();call_arguments={}
    def reg(n):return {'eax':'rax','edx':'rdx','edi':'rdi','esi':'rsi','ecx':'rcx'}.get(n,n)
    def analyze(entry):
        if entry in cache:return cache[entry]
        req(entry not in active,'recursive constructor path');active.add(entry)
        regs={'rdi':('this',0)};stack={};effects=[];arguments=[]
        def value(src,site,b):
            src=src.strip()
            if src.startswith('0x') or src=='0':return ('constant',int(src,0))
            if '[' not in src:
                req(reg(src) in regs,f'unknown register {entry:x} {src}');return regs[reg(src)]
            mem=src[src.index('[')+1:src.index(']')]
            if mem.startswith('rbp-'):
                req(mem in stack,f'unknown local {entry:x} {mem}');return stack[mem]
            if mem.startswith('rip+'):
                req(b[:3]==b'\x48\x8b\x15','global-read encoding');g=site+len(b)+struct.unpack('<i',b[-4:])[0]
                req(e.relocations[g]['symbol']=='_ZTV5KNode','unexpected global read');return ('symbol','_ZTV5KNode',0)
            raise ValueError('unproved object read: '+src)
        def pointer(mem):
            m=re.fullmatch(r'([a-z0-9]+)(\+0x[0-9a-f]+)?',mem);req(m is not None,'unproved address form')
            base=regs.get(reg(m[1]));req(base is not None and base[0] in ['this','symbol'],'unproved pointer base')
            d=int(m[2][1:],16) if m[2] else 0
            return (base[0],base[1]+d) if base[0]=='this' else ('symbol',base[1],base[2]+d)
        for site,h,full in funcs[entry]['normal']:
            b=bytes.fromhex(h);op=full.split('#')[0].strip();mn=op.split()[0]
            if mn in ['push','pop','leave','ret','jmp','nop']:continue
            operands=op[len(mn):].strip().split(',');operands=[x.strip() for x in operands]
            if mn in ['add','sub']:
                dst,src=operands
                if dst=='rsp':continue
                a=value(dst,site,b);d=int(src,0)*(1 if mn=='add' else -1)
                req(a[0] in ['this','constant','symbol'],'arithmetic domain')
                regs[reg(dst)]=(a[0],a[1]+d) if a[0]!='symbol' else ('symbol',a[1],a[2]+d);continue
            if mn=='lea':
                dst,src=operands;regs[reg(dst)]=pointer(src[src.index('[')+1:src.index(']')]);continue
            if mn=='mov':
                dst,src=operands
                if dst=='rbp' and src=='rsp':continue
                a=value(src,site,b)
                if '[' not in dst:regs[reg(dst)]=a;continue
                mem=dst[dst.index('[')+1:dst.index(']')]
                if mem.startswith('rbp-'):stack[mem]=a;continue
                target=pointer(mem);req(target[0]=='this','nonlocal object write')
                width=8 if dst.startswith('QWORD') else 4 if dst.startswith('DWORD') else 1 if dst.startswith('BYTE') else 0
                req(width!=0,'store width');effects.append({'site':site,'offset':target[1],'width':width,'value':list(a)});continue
            if mn=='call':
                target=site+5+struct.unpack('<i',b[1:])[0];a=regs.get('rdi');req(a and a[0]=='this','callee not local this')
                arguments.append({'site':site,'target':target,'thisOffset':a[1]})
                if target==0x44b268:
                    req(regs.get('rsi')==('constant',0) and regs.get('rdx')==('constant',0x7cc) and a==('this',0),'root memset parameters')
                    effects.append({'site':site,'offset':0,'width':0x7cc,'value':['constant',0]})
                else:
                    for x in analyze(target):
                        val=x['value'];val=[val[0],val[1]+a[1]] if val[0]=='this' else val
                        effects.append({'site':x['site'],'offset':x['offset']+a[1],'width':x['width'],'value':val})
                for r in ['rax','rcx','rdx','rdi','rsi']:regs.pop(r,None)
                continue
            raise ValueError('unsupported transfer '+mn)
        active.remove(entry);cache[entry]=effects;call_arguments[entry]=arguments;return effects
    root_effects=analyze(0x60633c);req(len(cache)==80,'normal closure coverage')
    req([(x['thisOffset'],x['target']) for x in call_arguments[0x60633c][:-1]]==[(o,t) for o,t,_,_ in CHILDREN],'root child order/argument offsets')
    req(call_arguments[0x60633c][-1]['target']==0x44b268,'memset after all constructors')
    def expected_shape(shape):
        m={}
        def put(off,width,value):
            for i in range(width):m[off+i]=tuple(value)
        if shape=='tree':
            for off,width in [(8,4),(16,8),(40,8)]:put(off,width,['constant',0])
            put(24,8,['this',8]);put(32,8,['this',8])
        elif shape=='vector':put(0,24,['constant',0])
        elif shape=='ring':put(0,16,['this',0])
        elif shape=='event':put(0,16,['this',0]);put(16,12,['constant',0])
        elif shape=='dual-list':
            put(0,8,['symbol','_ZTV5KNode',16]);put(24,8,['symbol','_ZTV5KNode',16])
            put(8,8,['this',24]);put(16,8,['constant',0]);put(32,8,['constant',0]);put(40,8,['this',0])
        else:raise ValueError('unproved child shape')
        return m
    occupied=set();child_rows=[]
    for off,target,size,shape in CHILDREN:
        region=set(range(off,off+size));req(not occupied & region,'overlap');occupied|=region
        effects=cache[target]
        req(all(0<=x['offset'] and x['offset']+x['width']<=size for x in effects),'child out-of-range write')
        req(all(x['value'][0]!='this' or 0<=x['value'][1]<size for x in effects),'cross-child reference')
        observed={}
        for x in effects:
            for i in range(x['width']):observed[x['offset']+i]=tuple(x['value'])
        req(observed==expected_shape(shape),'fresh shape or unwritten-byte mismatch')
        child_rows.append(dict(offset=off,entry=target,extent=size,shape=shape,orderedLocalWrites=effects))
    req(not occupied & set(range(0x7cc)) and not occupied & set(range(0xa90,0xa98)),'root scalar write overlaps child')
    final={}
    for x in root_effects:
        for i in range(x['width']):final[x['offset']+i]={'kind':x['value'][0],'sourceStore':x['site'],'value':x['value']}
    req(max(final)<0xd38,'root extent')
    unknown=[i for i in range(0xd38) if i not in final]
    req(len(unknown)==484,'bounded represented-prefix unknown count')
    report={'schemaVersion':1,'elfSha256':PIN,'authority':'GS_STATIC_NORMAL_CONSTRUCTION_WITH_SYMBOLIC_LOCAL_WRITE_PROOF',
      'normalPathArtifact':{'path':'normal-paths.json','sha256':PATHS_SHA,'functions':80,'callInstructions':sum(len(x['calls']) for x in funcs.values()),'wholeDestructorOrUnwindAuditClaimed':False},
      'constructor':{'entry':0x60633c,'childCount':26,'representedExtent':0xd38,'nativeSizeofClaimed':False,'allNormalCalleesClosed':True,'onlyExternalImport':'memset','dataTablesRead':False,'freshOnly':True},
      'children':child_rows,'rootOrderedWrites':root_effects,'normalFunctionEffects':[dict(entry=a,orderedLocalWrites=cache[a],calls=call_arguments[a]) for a in sorted(cache)],
      'preservationProof':{'childRegionsPairwiseDisjoint':True,'allChildWritesLocalAndWithinOwnRange':True,'selfReferencesStayInSameChild':True,'rootMemsetAfterChildren':True,'rootScalarWritesDisjointFromChildren':True,'unknownByteOffsets':unknown,'unknownByteCount':len(unknown)},
      'freshOnlyLimits':['no nonempty clear/destruction or element type inferred from container shape','no allocator node-allocation or event factory called on this normal path','exception/unwind paths not executed or claimed equivalent',
        '606ee2 cleanup is separate and remains unimplemented','other NPC children/reset and pool materialization remain incomplete'],
      'managedPolicies':['existing frozen Character tree representation reused for independently proved equal fresh writes','same frozen intrusive list implementation, no duplicate KNode','owned typed child state and symbolic managed references','uncontained scalar bytes preserve unknown','no native pointer numbers or callable vtables'],
      'boundaries':{'npcComplete':False,'playerComplete':False,'attributeReset606ee2Complete':False,'poolBlockMaterialized':False,'identityAllocated':False,'worldHeartbeatNetworkBound':False,'nativeOrLuaExecuted':False,'worlddbOrDerivedDataUsed':False,'credentialsRead':False}}
    return json.dumps(report,indent=2)+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    text=build(a.elf,a.network_verifier);path=ROOT/'docs/gs-foundation/attribute-construction/evidence/attribute-construction-contract.json'
    if a.write:path.write_text(text)
    elif path.read_text()!=text:raise ValueError('attribute evidence mismatch')
    print('PASS 80 normal paths, closed call graph and symbolic local-write proof; 26 disjoint children plus final scalar writes')
if __name__=='__main__':main()
