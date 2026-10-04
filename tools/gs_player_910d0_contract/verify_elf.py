#!/usr/bin/env python3
"""One static constructor contract; never loads or executes original GS code."""
from __future__ import annotations
import argparse
import copy
import hashlib
import importlib.util
import json
import re
import subprocess
import sys
from pathlib import Path
sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[2]
EVIDENCE = ROOT / 'docs/gs-foundation/player-910d0-contract/evidence'
PIN = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PARENT = 'docs/gs-foundation/player-cohort-875a8/evidence/parent-cleanup-audit.json'
DEPENDENCIES = {
 'tools/gs_network/verify_elf.py': 'd742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4',
 PARENT: '9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb'}
FUNCTIONS = {
 0x4bba96: (0x4bbbaa, '32b837e910951af61a55577b96a4d1de30caff04be0a4a7ff15c0863a3f51896'),
 0x4bd930: (0x4bda93, '90f0748088a87c8f62d357a5683df217ce26caa849db6c577b58be24dfdb3102'),
 0x4bbbaa: (0x4bbd36, '013f52fb788409467903a62bbd9d90dc3f8c73e8de2e8bbc8a126a0284b3819a'),
 0x4d9010: (0x4da29c, '45674c2ef751810efd6b120f822b7c082377d4d183e447fd5741fb8102f9fc5c'),
 0x4da29c: (0x4dacd6, 'b833f698955bd56b55ce09fe2f1a68532071dc6fc41d3d3bdb85d9d8668823e4'),
 0xbcd1fc: (0xbcd251, '20b48a1d471f12dd61461500ab6eb3c888920177941038834dfeb26e93951b07')}
CTOR_HEX = '554889e54883ec1048897df8488b45f848c70000000000488b45f8c7400c00000000488b45f848c7401000000000488b45f8c7400800000000488b45f84883c018ba44000000be000000004889c7e819e087ffc9c3'
CTOR_LENGTHS = [1,3,4,4,4,7,4,7,4,8,4,7,4,4,5,5,3,5,1,1]
WRITES = [(0xbcd20c,0,8,0),(0xbcd217,12,4,0),(0xbcd222,16,8,0),(0xbcd22e,8,4,0),(0xbcd24a,24,68,0)]
MEMSET = dict(type=7,addend=0,symbol='memset',address=0,size=0,symbolType=2)
VTABLE = dict(type=6,addend=0,symbol='_ZTV7KPlayer',address=0x1c20ce0,size=48,symbolType=1)
NEXT = (0x4d938c,0x4f44a4,0x91130)
CALL = (0x4d937a,0xbcd1fc,0x910d0)
NEIGHBORS = [(0x4da52e,0x4f44be,0x91130),(0x4da561,0x79d8fe,0x910b8)]

def require(ok, message):
    if not ok: raise ValueError(message)

def sha(data): return hashlib.sha256(data).hexdigest()
def signed(data): return int.from_bytes(data,'little',signed=True)
def read_json(path): return json.loads(path.read_text())

def expected_contract():
    return dict(schemaVersion=1, authority='STATIC_ORIGINAL_ELF_AND_NORMAL_FRESH_PARENT_ONLY',
      elfSha256=PIN, implementationStatus='StaticContractOnly',
      dependencies=DEPENDENCIES,
      functions=[dict(start=a,endExclusive=z,sha256=h,exactSymbols=[]) for a,(z,h) in sorted(FUNCTIONS.items())],
      constructor=dict(entry=0xbcd1fc,endExclusive=0xbcd251,byteCount=85,hex=CTOR_HEX,
        instructionCount=20,sourceCall=list(CALL),provedClassName=None,nativeSize=None,
        representedExtent=92,orderedWrites=[dict(site=a,offset=o,width=n,value=v) for a,o,n,v in WRITES],
        objectReads=[],conditionalBranches=[],sourceAllocations=0,
        knownRanges=[[0,92]],unknownPlacementRanges=[[92,96]],
        onlyCall=dict(site=0xbcd24a,entry=0x44b268,symbol='memset',receiverOffset=24,value=0,length=68,
          pltHex='ff256a35a401684c000000e920fbffff',got=0x1e8e7d8,relocation=MEMSET)),
      parentCleanup=dict(proof=PARENT,entry=0x4da29c,endExclusive=0x4dacd6,ret=0x4dacd5,
        completeFunctionInstructionCount=714,normalInstructionCount=264,normalDirectCallCount=52,
        normalUnconditionalJumpCount=42,normalConditionalBranchCount=0,
        sourceCleanupEntry=None,cleanupBasis='CompleteNormalFreshParentEmitsNoMemberCall',
        thisMemberDirectCalls=[],thisMemberDirectReads=[],thisMemberDirectWrites=[],
        neighboringNormalCalls=[list(c) for c in NEIGHBORS],bypassJump=[0x4da533,0x4da554],
        vtableGot=0x1e8d9e0,vtableRelocation=VTABLE,
        normalPoolCallChain=[[0x4bbb38,0x4bd930],[0x4bda21,0x4da29c]],
        sourceArrayStride=0x92e90),
      nextBoundary=dict(site=NEXT[0],entry=NEXT[1],playerOffset=NEXT[2],followed=False,
        callerStart=0x4d937f,callerEndExclusive=0x4d9391,
        sha256='851d40a265ff3195031cb1cfcccc5c498d0137a97c4cb1e958325402797e5f99'),
      limits=dict(allStateTrivialDestructibilityProved=False,allCalleeTransitiveFootprintsClosed=False,
        nativeEhClosed=False,nonfreshCleanupClosed=False,managedImplementationWritten=False,
        originalCodeExecuted=False,worlddbUsed=False,pausedColumn16Touched=False,
        sharedProductionDeltaFiles=0,independentUnresolvedBefore=15,independentUnresolvedAfter=15,
        newManagedClearAndReferenceDropWouldBeSeparate=True))

def check_contract(contract):
    require(contract==expected_contract(),'exact one-member contract, names, source effects, boundaries and limits')

def load_reader():
    for path,pin in DEPENDENCIES.items():
        require(sha((ROOT/path).read_bytes())==pin,'exact accepted dependency '+path)
    spec=importlib.util.spec_from_file_location('player910d0_elf',ROOT/'tools/gs_network/verify_elf.py')
    module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
    return module.Elf

def read_fdes(path):
    output=subprocess.check_output(['readelf','-wf',str(path)],text=True)
    return {(int(a,16),int(z,16)) for a,z in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',output)}

def relative(site,raw):
    if len(raw)==5 and raw[0] in (0xe8,0xe9):return ('call' if raw[0]==0xe8 else 'jmp',site+5+signed(raw[1:]))
    if len(raw)==2 and raw[0]==0xeb:return ('jmp',site+2+signed(raw[1:]))
    if len(raw)==2 and 0x70<=raw[0]<=0x7f:return ('conditional',site+2+signed(raw[1:]))
    if len(raw)==6 and raw[0]==15 and 0x80<=raw[1]<=0x8f:return ('conditional',site+6+signed(raw[2:]))
    return None

def exact(elf,site,hex_value,label):
    raw=bytes.fromhex(hex_value)
    require(elf.read(site,len(raw))==raw,f'{label} at {site:x}')

def check_receiver(elf,site,target,offset):
    raw=elf.read(site-13,13)
    require(raw[:6]==bytes.fromhex('488b45e84805') and raw[10:]==bytes.fromhex('4889c7'), 'Player receiver encoding')
    require(int.from_bytes(raw[6:10],'little')==offset,'actual Player member receiver')
    require(relative(site,elf.read(site,5))==('call',target),'actual direct constructor call')

def check_ctor(elf):
    site=0xbcd1fc;rax=None;rdi=None;rsi=None;rdx=None;writes=[];calls=[]
    for index,length in enumerate(CTOR_LENGTHS):
        raw=elf.read(site,length)
        # A bounded semantic decoder; object loads, branches and unknown opcodes are rejected.
        if raw in [bytes.fromhex(x) for x in ('55','4889e5','4883ec10','48897df8','c9')]:pass
        elif raw==bytes.fromhex('488b45f8'):rax=0
        elif raw==bytes.fromhex('4889c7'):rdi=rax
        elif len(raw)==4 and raw[:3]==bytes.fromhex('4883c0'):
            require(rax is not None,'known this before add');rax+=signed(raw[3:])
        elif len(raw)==5 and raw[0] in (0xba,0xbe):
            if raw[0]==0xba:rdx=int.from_bytes(raw[1:],'little')
            else:rsi=int.from_bytes(raw[1:],'little')
        elif raw[:2]==bytes.fromhex('48c7') or raw[:1]==bytes.fromhex('c7'):
            wide=raw[0]==0x48;op=raw[1:] if wide else raw
            require(rax is not None and op[0]==0xc7,'known scalar destination')
            if len(op)==6 and op[1]==0:offset=0;value=signed(op[2:])
            elif len(op)==7 and op[1]==0x40:offset=signed(op[2:3]);value=signed(op[3:])
            else:raise ValueError('unknown scalar store encoding')
            writes.append((site,rax+offset,8 if wide else 4,value))
        elif raw[:1]==b'\xe8':
            require(relative(site,raw)==('call',0x44b268),'only admitted memset target')
            require((site,rdi,rsi,rdx)==(0xbcd24a,24,0,68),'actual memset arguments')
            calls.append((site,0x44b268));writes.append((site,rdi,rdx,rsi))
        elif raw==b'\xc3':require(index==19 and site==0xbcd250,'exact final return')
        else:raise ValueError(f'unadmitted constructor instruction {site:x}/{raw.hex()}')
        site+=length
    require(site==0xbcd251 and len(CTOR_LENGTHS)==20,'complete 85-byte/20-instruction constructor')
    require(writes==WRITES and calls==[(0xbcd24a,0x44b268)],'actual five ordered zero writes')
    known={n for _,offset,width,value in writes for n in range(offset,offset+width)}
    require(known==set(range(92)) and not known.intersection(range(92,96)),'92 known bytes and four unknown placement bytes')
    exact(elf,0x44b268,'ff256a35a401684c000000e920fbffff','complete memset PLT stub')
    require(0x44b268+6+signed(elf.read(0x44b26a,4))==0x1e8e7d8,'actual memset GOT target')
    require(elf.relocations.get(0x1e8e7d8)==MEMSET,'exact memset JUMP_SLOT identity')
    return writes

def check_spans(elf,parent,bounds):
    instructions={}
    for start,(end,pin) in FUNCTIONS.items():
        require((start,end) in bounds,f'complete FDE {start:x}..{end:x}')
        require(sha(elf.read(start,end-start))==pin,f'whole function hash {start:x}')
        require(not [s for s in elf.symbols if s['address']==start],'exact function name remains unproved')
        if start==0xbcd1fc:
            require(elf.read(start,end-start).hex()==CTOR_HEX,'complete constructor bytes');continue
        span=next(x for x in parent['functions'] if x['start']==start)
        require(span['endExclusive']==end and span['sha256']==pin,'accepted function identity')
        cursor=start
        for ins in span['instructions']:
            raw=bytes.fromhex(ins['hex'])
            require(ins['site']==cursor and raw and elf.read(cursor,len(raw))==raw,'complete accepted instruction bytes/coverage')
            instructions[cursor]=len(raw);cursor+=len(raw)
        require(cursor==end,'complete accepted instruction end')
    require(len([a for a in instructions if 0x4da29c<=a<0x4dacd6])==714,'entire parent has 714 instructions')
    return instructions

def check_parent(elf,parent,instructions):
    expected=parent['normalParentCleanup'];site=0x4da29c;rax=rdx=None;rdi=('this',0)
    calls=[];stores=[];jumps=[];seen=set()
    ignored={bytes.fromhex(x) for x in ('55','4889e5','4154','53','4883ec10','48897de8','4883c410','5b','415c','c9')}
    while True:
        require(site in instructions and 0x4da29c<=site<0x4dacd6 and site not in seen and len(seen)<600,'normal CFG escape/cycle')
        seen.add(site);raw=elf.read(site,instructions[site]);transfer=relative(site,raw)
        if raw==b'\xc3':require(site==0x4dacd5,'normal final return');break
        if transfer:
            kind,target=transfer;require(kind!='conditional','no normal conditional branch')
            if kind=='jmp':jumps.append(dict(site=site,target=target));site=target;continue
            require(rdi is not None and rdi[0]=='this','actual cleanup receiver')
            calls.append((site,target,rdi[1]));rax=rdx=rdi=None
        elif raw==bytes.fromhex('488b45e8'):rax=('this',0)
        elif raw[:3]==bytes.fromhex('488b15') and len(raw)==7:
            got=site+7+signed(raw[3:]);require(got==0x1e8d9e0 and elf.relocations.get(got)==VTABLE,'actual KPlayer vtable binding');rdx=('vtable',VTABLE['address'])
        elif raw==bytes.fromhex('488d5210'):
            require(rdx is not None and rdx[0]=='vtable','known vtable');rdx=('vtable',rdx[1]+16)
        elif raw==bytes.fromhex('488910'):
            require(rax is not None and rax[0]=='this' and rdx is not None,'root store provenance');stores.append((site,rax[1],8,rdx[0],rdx[1]))
        elif raw[:2]==bytes.fromhex('4805') and len(raw)==6:
            require(rax is not None and rax[0]=='this','receiver provenance');rax=('this',rax[1]+signed(raw[2:]))
        elif raw[:3]==bytes.fromhex('4883c0') and len(raw)==4:
            require(rax is not None and rax[0]=='this','receiver provenance');rax=('this',rax[1]+signed(raw[3:]))
        elif raw==bytes.fromhex('4889c7'):rdi=rax
        else:require(raw in ignored,f'unhandled normal parent instruction {site:x}')
        site+=len(raw)
    require(len(seen)==expected['instructionCount']==264 and len(jumps)==42 and jumps==expected['unconditionalJumps'],'whole 264-instruction/42-jump normal path')
    require(len(calls)==52 and calls==[(c['site'],c['target'],c['thisOffset']) for c in expected['calls']],'all 52 actual parent receivers')
    require(stores==[(0x4da2ba,0,8,'vtable',0x1c20cf0)],'sole direct parent object write')
    require(not any(0x910d0<=offset<0x91130 for _,_,offset in calls),'no receiver in this member placement')
    index=calls.index(NEIGHBORS[0]);require(calls[index:index+2]==NEIGHBORS,'adjacent actual normal calls skip this member')
    require(dict(site=0x4da533,target=0x4da554) in jumps,'actual jump over EH-only block')
    return calls

def check_role(elf):
    # Complete FDE hashes above preserve the accepted pool-role context. These operand
    # witnesses additionally verify actual receiver/stride behavior, not adjacent labels.
    exact(elf,0x4bbb2c,'8b55ec488b45d889d64889c7e8f31d0000','pool block receiver and index')
    exact(elf,0x4bd9f0,'4869c0902e0900488d1c02','element-count stride')
    exact(elf,0x4bda17,'4881eb902e09004889dfe876c80100ebd3','reverse element receiver, cleanup and loop')
    exact(elf,0x4da2af,'488b152a379b01488d5210488910','KPlayer cleanup vptr')
    require(elf.relocations.get(0x1e8d9e0)==VTABLE,'exact root class binding')
    require(relative(0x4bbb38,elf.read(0x4bbb38,5))==('call',0x4bd930) and relative(0x4bda21,elf.read(0x4bda21,5))==('call',0x4da29c),'normal pool call chain')

def verify(elf,contract,parent,bounds):
    check_contract(contract);instructions=check_spans(elf,parent,bounds)
    check_receiver(elf,*CALL);check_receiver(elf,*NEXT);check_ctor(elf);check_parent(elf,parent,instructions);check_role(elf)
    require(sha(elf.read(0x4d937f,18))==contract['nextBoundary']['sha256'],'next caller full bytes')
    return instructions

class Changed:
    """Test-only byte/metadata overlay, never a native execution wrapper."""
    def __init__(self,elf,site=None,value=None):
        self.original=elf;self.patch={} if site is None else {site+i:b for i,b in enumerate(value)}
        self.symbols=copy.deepcopy(elf.symbols);self.relocations=copy.deepcopy(elf.relocations)
    def read(self,site,length):
        raw=self.original.read(site,length);return bytes(self.patch.get(site+i,b) for i,b in enumerate(raw))

def negative_tests(elf,contract,parent,bounds,instructions):
    counts={}
    def reject(group,label,action):
        try:action()
        except ValueError:counts[group]=counts.get(group,0)+1;return
        raise AssertionError('negative accepted: '+label)
    # Every constructor byte is independently pinned; these checks are distinct from
    # semantic tests below, which bypass the span hash and exercise actual decoders.
    for i in range(85):
        a=0xbcd1fc+i;bad=Changed(elf,a,bytes([elf.read(a,1)[0]^1]))
        reject('constructorBytePins',hex(a),lambda b=bad:check_spans(b,parent,bounds))
    for a in (0xbcd20f,0xbcd21a,0xbcd226,0xbcd231,0xbcd219,0xbcd225,0xbcd230,0xbcd23c,0xbcd23e,0xbcd243,0xbcd24b,0xbcd250,0xbcd1fc,0xbcd208):
        bad=Changed(elf,a,bytes([elf.read(a,1)[0]^1]))
        reject('constructorSemantic',hex(a),lambda b=bad:check_ctor(b))
    for a in (0x44b268,0x44b26a,0x44b26e):
        bad=Changed(elf,a,bytes([elf.read(a,1)[0]^1]));reject('memsetBinding',hex(a),lambda b=bad:check_ctor(b))
    for key,value in [('symbol','memcpy'),('type',6),('addend',1),('address',1)]:
        bad=Changed(elf);bad.relocations[0x1e8e7d8][key]=value
        reject('memsetBinding',key,lambda b=bad:check_ctor(b))
    for c in parent['normalParentCleanup']['calls']:
        a=c['site']+1;bad=Changed(elf,a,bytes([elf.read(a,1)[0]^1]))
        reject('parentSemanticCall',hex(a),lambda b=bad:check_parent(b,parent,instructions))
    for a,value in [(0x4da525,bytes.fromhex('4805d0100900')),(0x4da533,bytes.fromhex('ebfe')),(0x4da533,bytes.fromhex('7500')),(0x4da2ba,b'\x90\x90\x90')]:
        bad=Changed(elf,a,value);reject('parentSemanticFlow',hex(a),lambda b=bad:check_parent(b,parent,instructions))
    bad=Changed(elf);bad.relocations[0x1e8d9e0]['symbol']='unproved class'
    reject('parentSemanticFlow','vtable identity',lambda:check_parent(bad,parent,instructions))
    for c in (CALL,NEXT):
        for a in (c[0]-7,c[0]+1):
            bad=Changed(elf,a,bytes([elf.read(a,1)[0]^1]));reject('callBoundary',hex(a),lambda b=bad,c=c:check_receiver(b,*c))
    for a in (0x4bbb33,0x4bd9f3,0x4bda1a,0x4bda1e):
        bad=Changed(elf,a,bytes([elf.read(a,1)[0]^1]));reject('poolRole',hex(a),lambda b=bad:check_role(b))
    for a,(z,_) in FUNCTIONS.items():
        reject('completeFde',hex(a),lambda a=a,z=z:check_spans(elf,parent,bounds-{(a,z)}))
    mutations=[(('constructor','provedClassName'),'KPlayerRegularClear'),(('constructor','nativeSize'),96),
      (('constructor','representedExtent'),96),(('constructor','unknownPlacementRanges'),[]),
      (('constructor','knownRanges'),[[0,96]]),(('constructor','sourceAllocations'),1),
      (('constructor','objectReads'),[0]),(('constructor','instructionCount'),19),
      (('constructor','onlyCall','length'),64),(('constructor','onlyCall','receiverOffset'),0),
      (('parentCleanup','sourceCleanupEntry'),0x4f44be),(('parentCleanup','thisMemberDirectCalls'),[[0x4da52e,0x4f44be,0x910d0]]),
      (('parentCleanup','normalDirectCallCount'),51),(('parentCleanup','normalInstructionCount'),263),
      (('parentCleanup','cleanupBasis'),'AllStateTrivial'),(('nextBoundary','playerOffset'),0x910d0),
      (('nextBoundary','entry'),0x4f44be),(('nextBoundary','followed'),True),
      (('limits','allStateTrivialDestructibilityProved'),True),(('limits','allCalleeTransitiveFootprintsClosed'),True),
      (('limits','nativeEhClosed'),True),(('limits','managedImplementationWritten'),True),
      (('limits','independentUnresolvedAfter'),14),(('limits','sharedProductionDeltaFiles'),1),
      (('limits','newManagedClearAndReferenceDropWouldBeSeparate'),False)]
    for path,value in mutations:
        bad=copy.deepcopy(contract);node=bad
        for key in path[:-1]:node=node[key]
        node[path[-1]]=value;reject('contract',str(path),lambda b=bad:check_contract(b))
    bad=copy.deepcopy(contract);bad['constructor']['orderedWrites'][0],bad['constructor']['orderedWrites'][1]=bad['constructor']['orderedWrites'][1],bad['constructor']['orderedWrites'][0]
    reject('contract','source write order',lambda:check_contract(bad))
    return counts

def main():
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('--elf',required=True,type=Path)
    args=parser.parse_args();elf=load_reader()(args.elf);contract=read_json(EVIDENCE/'contract.json');parent=read_json(ROOT/PARENT);bounds=read_fdes(args.elf)
    instructions=verify(elf,contract,parent,bounds);negative=negative_tests(elf,contract,parent,bounds,instructions)
    print(json.dumps(dict(status='PASS',elfSha256=PIN,fullFdes=6,constructorBytes=85,constructorInstructions=20,
      orderedSourceWrites=5,knownBytes=92,unknownPlacementBytes=4,normalParentInstructions=264,
      normalParentJumps=42,normalParentDirectCalls=52,thisMemberCleanupCalls=0,
      negativeTests=sum(negative.values()),negativeGroups=negative,managedBuilds=0,managedTestRuns=0,
      independentUnresolved=15,productionFilesChanged=0),sort_keys=True,indent=2))

if __name__=='__main__':main()
