#!/usr/bin/env python3
"""Static proof of two complete header prerequisites; the allocating NPC child remains unimplemented."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PATHS_SHA='9eebcd62792059e5df7e6ce4aa54ffb750b0a5ad5b0e3a6ecb29ab3f20229131'
BOUNDARY_SHA='cc73c7b75f33ca7d5ebeb579794bea30acaa052084a594fe91cd8f53ccbb2596'
DECODE={}
ROOTS=[0x59280a,0x592c7c]

def analyze(functions):
    cache={};call_effects={}
    def one(entry):
        if entry in cache:return cache[entry]
        registers={'rdi':('this',0)};stack={};effects=[];calls=[]
        def val(s):
            if s.startswith('0x'):return ('constant',int(s,16))
            if '[' not in s:
                assert s in registers,('unknown register',s);return registers[s]
            m=s[s.index('[')+1:s.index(']')];assert m.startswith('rbp-'),'object/global read on write-only helper'
            assert m in stack;return stack[m]
        def pointer(m):
            x=re.fullmatch(r'([a-z0-9]+)(\+0x[0-9a-f]+)?',m);assert x,'unproved address form'
            a=registers.get(x[1]);assert a and a[0]=='this','nonlocal pointer'
            return ('this',a[1]+(int(x[2][1:],16) if x[2] else 0))
        for site,h,op in functions[entry]['normal']:
            mn=op.split()[0];args=[x.strip() for x in op[len(mn):].strip().split(',')]
            if mn in ['push','pop','jmp','leave','ret','nop']:continue
            if mn in ['add','sub']:
                if args[0]=='rsp':continue
                a=val(args[0]);assert a[0]=='this' and mn=='add';registers[args[0]]=('this',a[1]+int(args[1],0));continue
            if mn=='mov':
                dst,src=args
                if dst=='rbp' and src=='rsp':continue
                a=val(src)
                if '[' not in dst:registers[dst]=a;continue
                mem=dst[dst.index('[')+1:dst.index(']')]
                if mem.startswith('rbp-'):stack[mem]=a;continue
                assert dst.startswith('QWORD PTR'),'non-QWORD store';target=pointer(mem)
                assert a==('constant',0),'nonzero/nonconstant store'
                effects.append(dict(site=site,offset=target[1],width=8,value=0));continue
            if mn=='call':
                b=bytes.fromhex(h);assert b[0]==0xe8;target=site+5+struct.unpack('<i',b[1:])[0]
                a=registers.get('rdi');assert a and a[0]=='this' and target in functions,'unclosed or nonlocal callee'
                calls.append(dict(site=site,entry=target,thisOffset=a[1]))
                for x in one(target):effects.append(dict(x,offset=x['offset']+a[1]))
                for x in call_effects[target]:calls.append(dict(x,thisOffset=x['thisOffset']+a[1]))
                for k in ['rax','rcx','rdx','rdi','rsi']:registers.pop(k,None)
                continue
            raise ValueError('unproved normal instruction '+op)
        cache[entry]=effects;call_effects[entry]=calls;return effects
    for entry in ROOTS:one(entry)
    assert len(cache)==8,'all eight function bodies closed'
    return cache,call_effects

def verify_paths(e,elf_path,functions):
    for entry,f in functions.items():
        path=f['normal'];assert path and path[0][0]==entry and path[-1][2]=='ret','normal boundary'
        key=(str(elf_path),entry)
        if key not in DECODE:
            end=max(site+len(bytes.fromhex(h)) for site,h,_ in path)
            raw=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={entry}',f'--stop-address={end}',str(elf_path)],text=True);d={}
            for l in raw.splitlines():
                m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2} )+)\s*([^ ].*)?',l)
                if m and m[3]:d[int(m[1],16)]=(bytes.fromhex(m[2]).hex(),m[3].split('#')[0].strip())
            DECODE[key]=d
        pc=entry;calls=[];saved=[]
        for site,h,op in path:
            b=bytes.fromhex(h);assert site==pc and e.read(site,len(b))==b,'source bytes/PC';assert DECODE[key].get(site)==(h,op),'operand annotation'
            mn=op.split()[0];assert mn in ['push','pop','mov','add','sub','call','jmp','leave','ret','nop'],'conditional/external transfer'
            if mn=='push' and op.split()[1]!='rbp':saved.append(op.split()[1])
            if mn=='pop':assert saved.pop()==op.split()[1],'saved-register restore'
            if mn=='call':
                assert b[0]==0xe8 and len(b)==5;target=site+5+struct.unpack('<i',b[1:])[0];assert target in functions,'unclosed normal callee';calls.append([site,target])
            pc=int(op.split()[1],16) if mn=='jmp' else site+len(b)
        assert not saved and calls==f['calls'],'call/restore inventory'

def build(elf_path,reader_path):
    spec=importlib.util.spec_from_file_location('ef8_reader',reader_path);v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v);assert v.PIN==PIN;e=v.Elf(elf_path)
    ev=ROOT/'docs/gs-foundation/npc-child-ef8/evidence';p=ev/'header-normal-paths.json';raw=p.read_bytes();assert hashlib.sha256(raw).hexdigest()==PATHS_SHA,'path artifact pin'
    functions={x['entry']:x for x in json.loads(raw)['functions']};assert len(functions)==8,'function count';verify_paths(e,elf_path,functions)
    effects,calls=analyze(functions);rows=[]
    for entry in ROOTS:
        assert [x['offset'] for x in effects[entry]]==list(range(0,0x50,8)),'exact ten store order/range'
        assert all(x['width']==8 and x['value']==0 for x in effects[entry]);assert len(calls[entry])==4,'base wrapper/leaf then two record calls'
        rows.append(dict(entry=entry,extent=0x50,nativeSizeofClaimed=False,normalCalls=calls[entry],orderedWrites=effects[entry],unknownByteOffsetsInPrefix=[]))
    assert effects[0x593c30]==[] and effects[0x593d60]==[],'base leaves actual no-op'
    p=ev/'blocked-constructor-boundaries.json';raw=p.read_bytes();assert hashlib.sha256(raw).hexdigest()==BOUNDARY_SHA,'boundary artifact pin';bounds=json.loads(raw)
    for x in bounds['codeSpans']:
        b=bytes.fromhex(x['bytes']);assert e.read(x['start'],x['endExclusive']-x['start'])==b and hashlib.sha256(b).hexdigest()==x['sha256'],'boundary code bytes'
    direct={0x58af3f:0x591cae,0x58af5f:0x591d5c,0x58af92:0x591cc8,0x58af9e:0x591d82,0x58afbb:0x591e30,0x58afe2:0x591d9c,
       0x591cc1:0x591f88,0x591f9e:0x59280a,0x591faf:0x5928a0,0x59291a:0x5934b2,0x5934eb:0x593c3a,0x593c7e:0x1355000,
       0x592298:0x592c7c,0x5922a9:0x592d12,0x5a8fe8:0x58af20}
    for site,target in direct.items():
        b=e.read(site,5);assert b[0]==0xe8 and site+5+struct.unpack('<i',b[1:])[0]==target,'call boundary'
    symbol=e.named('_Znam');assert (symbol['address'],symbol['size'],symbol['symbolType'])==(0x1355000,217,2),'operator new[] exact symbol'
    # The following fixed operands independently establish the empty first temporary's map request.
    checks={0x591fa7:'be00000000',0x5928b3:'bf0c000000',0x591c0b:'b800020000',0x5928ce:'4883c001',0x5928da:'4883c002',
      0x5928e2:'48c745d008000000',0x4acc79:'7306',0x593c77:'48c1e003',0x59414a:'48b8ffffffffffffff1f'}
    for site,h in checks.items():assert e.read(site,len(bytes.fromhex(h)))==bytes.fromhex(h),'allocation-size operand'
    return json.dumps({'schemaVersion':1,'elfSha256':PIN,'authority':'GS_STATIC_COMPLETE_HEADER_PREREQUISITES_ONLY','closedFunctions':sorted(functions),
      'exactEntrySymbols':[x for x in e.symbols if x['address'] in functions and x['symbol']], 'headers':rows,
      'normalFunctionEffects':[dict(entry=a,orderedWrites=effects[a]) for a in sorted(effects)],
      'preservation':{'closedHelperReadsObjectOrGlobalState':False,'closedHelperHasExternalCalls':False,'allHelperWritesWithinOwnPrefix':[0,0x50],
       'unwrittenBytesInsidePrefix':0,'outsidePrefixUntouchedByTheseHelpers':True,'fullChildPreservesAttributeAndBase':'UNPROVED_UNTIL_ALLOCATION_COPY_AND_TEMP_DESTRUCTION_CLOSE'},
      'callerPhases':[dict(site=k,entry=direct[k]) for k in [0x58af3f,0x58af5f,0x58af92,0x58af9e,0x58afbb,0x58afe2]],
      'firstAllocationBoundary':{'chain':[0x58af20,0x591cae,0x591f88,0x5928a0,0x5934b2,0x593c3a,0x1355000],
       'exactSymbol':symbol,'emptyElementCount':0,'elementWidth':12,'elementsPerNode':512//12,'nodeSlots':1,'pointerMapEntries':max(8,1+2),'requestedBytes':64,
       'allocatorGlobalBranchCodeAddress':0x1355000,'allocatorGlobalContentsRead':False,'allocatorNormalBehaviorClosed':False,'standardLibraryNameDoesNotProveSemantics':True},
      'blockedNormalPhases':['first temporary allocation must complete before any held copy','copy 591d5c/592148 including its allocations','normal destructor 591cc8 including actual release','second variant construction/copy/destruction','final child a8/b0 stores occur only after both temporary destructors return'],
      'managedPolicies':['owned finite header and two distinct embedded-record representations','raw offset-based QWORD names; no inferred source container/domain name','only fresh no-argument factories; no clear/copy/destructor or allocator success API','native unwind remains outside scope'],
      'boundaries':{'completeChild58af20':False,'completeTemporary591cae':False,'completeTemporary591d82':False,'copyOrDestructorImplemented':False,'nativeAllocatorImplemented':False,'npcComplete':False,'poolReady':False,'nativeOrLuaExecuted':False,'worlddbOrCredentialsRead':False}},indent=2)+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    out=build(a.elf,a.network_verifier);path=ROOT/'docs/gs-foundation/npc-child-ef8/evidence/npc-child-ef8-contract.json'
    if a.write:path.write_text(out)
    else:assert path.read_text()==out,'contract mismatch'
    print('PASS 8 normal functions; two 80-byte header prerequisites, 10 ordered stores each; real new[] boundary retained')
if __name__=='__main__':main()
