#!/usr/bin/env python3
"""Bounded static constructor/fresh cleanup proof; no original GS code is executed."""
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
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
EVIDENCE=ROOT/'docs/gs-foundation/player-91130-contract/evidence'
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PARENT='docs/gs-foundation/player-cohort-875a8/evidence/parent-cleanup-audit.json'
DEPENDENCIES={'tools/gs_network/verify_elf.py':'d742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4',PARENT:'9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb'}
HEADER_PATH='server/GS/AttributeConstruction/Recovered_FreshAttributeParts.cs'
HEADER_SHA='453f3f1c7d8e0e2ec3e0e5932ba13298e906f8965628263a8101ec5bd6e09503'
VTABLE=dict(type=6,addend=0,symbol='_ZTV7KPlayer',address=0x1c20ce0,size=48,symbolType=1)
CTOR=[0x4f44a4,0x4f6aee,0x4fa204,0x4fd24a,0x4be820]
CLEANUP=[0x4f44be,0x4f6b86,0x4f6b94,0x4fa241,0x4fd264,0x4f6b08,0x4f6e4a,0x4f6ad4,0x4bd864,0x4be5aa]
WRITES=[(0x4fa220,0,8),(0x4fa22b,8,8),(0x4fa237,16,8)]
READS=[(0x4f44e0,8,8),(0x4f44e8,0,8),(0x4f6b1b,16,8),(0x4f6b26,0,8),(0x4f6b3d,0,8)]
FUNCTIONS={4970596: (4970622, '654f11b93563cfafe0159b53dfed06ef9f4792db01a19d88ed50da28652dfc21'), 4973994: (4974004, '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e'), 4974624: (4974634, '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e'), 5194916: (5194942, 'c1a4866d190f635cfc7bb3379e97014278e42a1e4f1203aea1859615ab15dc0c'), 5194942: (5195052, '171d180d7385dab926a0a9de837d0a4b6cbe64750902db11e5248ea482bc0564'), 5204692: (5204718, '14e6d1b09d1f2a25eaa42f07f6a1f71b8a07afbe2dccc4676f766acd43d1da52'), 5204718: (5204744, '0c1196a022e9691c4cd3736306fd2def7a5e2601a51833bc4e4575bda8542bdc'), 5204744: (5204869, '86108223754c4b329fe7dde3a5acd408f62d02eb574259576980bb72cc7a5327'), 5204870: (5204884, 'fd4d82f0ac533aee9dec0b5a439a9a7bc5b56bef555b90813732cdf53a90cdb6'), 5204884: (5204925, '157501459498a0adca0570e27b9fcafe6fba354f118cc5042dabd2e29f2131d4'), 5205578: (5205630, '56166b03f24a18e59bb8fb51b1e2623e659ba4131a82bf36841aa61afc40141e'), 5218820: (5218881, 'a1fadff5f37091c08711b8006050ed675cd8c6bd49d289a200e3c4a5b5de958b'), 5218881: (5218918, '9967434f0b110e88c56964a7f2194e53f9cd51da06bf92629e8ceee016cea4f7'), 5231178: (5231204, '7dac87ebb9e40f936108cee03fdf317de3a36b75eecc0461befa71730c4d7317'), 5231204: (5231218, '5141bc6b0b06c7332f019cb68642f2b47bded5d3540b9bb0170ce569e3579682')}
PARENT_FUNCTIONS={4962966: (4963242, '32b837e910951af61a55577b96a4d1de30caff04be0a4a7ff15c0863a3f51896'), 4970800: (4971155, '90f0748088a87c8f62d357a5683df217ce26caa849db6c577b58be24dfdb3102'), 4963242: (4963638, '013f52fb788409467903a62bbd9d90dc3f8c73e8de2e8bbc8a126a0284b3819a'), 5083152: (5087900, '45674c2ef751810efd6b120f822b7c082377d4d183e447fd5741fb8102f9fc5c'), 5087900: (5090518, 'b833f698955bd56b55ce09fe2f1a68532071dc6fc41d3d3bdb85d9d8668823e4')}

def require(ok, message):
    if not ok: raise ValueError(message)

def sha(data): return hashlib.sha256(data).hexdigest()

def signed(data): return int.from_bytes(data,'little',signed=True)

def read_json(path): return json.loads(path.read_text())

def relative(site,raw):
    if len(raw)==5 and raw[0] in (0xe8,0xe9):return ('call' if raw[0]==0xe8 else 'jmp',site+5+signed(raw[1:]))
    if len(raw)==2 and raw[0]==0xeb:return ('jmp',site+2+signed(raw[1:]))
    if len(raw)==2 and 0x70<=raw[0]<=0x7f:return ('conditional',site+2+signed(raw[1:]))
    if len(raw)==6 and raw[0]==15 and 0x80<=raw[1]<=0x8f:return ('conditional',site+6+signed(raw[2:]))
    return None

def exact(elf,site,hex_value,label):
    raw=bytes.fromhex(hex_value)
    require(elf.read(site,len(raw))==raw,f'{label} at {site:x}')

def load_reader():
    for path,pin in DEPENDENCIES.items():
        require(sha((ROOT/path).read_bytes())==pin,'exact accepted dependency '+path)
    spec=importlib.util.spec_from_file_location('player910d0_elf',ROOT/'tools/gs_network/verify_elf.py')
    module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
    return module.Elf

def read_fdes(path):
    output=subprocess.check_output(['readelf','-wf',str(path)],text=True)
    return {(int(a,16),int(z,16)) for a,z in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',output)}

def check_receiver(elf,site,target,offset):
    raw=elf.read(site-13,13)
    require(raw[:6]==bytes.fromhex('488b45e84805') and raw[10:]==bytes.fromhex('4889c7'), 'Player receiver encoding')
    require(int.from_bytes(raw[6:10],'little')==offset,'actual Player member receiver')
    require(relative(site,elf.read(site,5))==('call',target),'actual direct constructor call')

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
    require([c for c in calls if c[2]==0x91130]==[(0x4da52e,0x4f44be,0x91130)],'actual +91130 normal parent receiver')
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

class Replay:
    """Bounded integer/symbolic-address model of the observed x86 subset only."""
    BASE=0x100000000
    def __init__(self,elf,allowed):
        self.elf=elf;self.allowed=set(allowed);self.ends={a:z for a,(z,h) in FUNCTIONS.items()}
        self.memory={};self.writes=[];self.reads=[];self.calls=[];self.branches=[];self.sites=[];self.callArguments=[];self.jumps=[];self.shifts=[]

    def effect(self,site,address,width,value):
        require(self.BASE<=address and address+width<=self.BASE+24,'object address escaped represented extent')
        kind='Self' if self.BASE<=value<self.BASE+24 else 'Scalar'
        return dict(site=site,offset=address-self.BASE,width=width,kind=kind,value=value-self.BASE if kind=='Self' else value)

    def load(self,site,address,width):
        require(all(address+i in self.memory for i in range(width)),f'unknown object read {site:x}')
        value=sum(self.memory[address+i]<<(8*i) for i in range(width))
        self.reads.append(self.effect(site,address,width,value));return value

    def store(self,site,address,width,value):
        self.writes.append(self.effect(site,address,width,value))
        for i in range(width):self.memory[address+i]=(value>>(8*i))&255

    def run(self,entry,rdi=None,rsi=None,rdx=None,depth=0):
        require(entry in self.allowed and depth<20,f'call outside admitted fresh closure {entry:x}')
        require(depth==0 or rdi is not None,'undefined callee receiver')
        self.calls.append(entry)
        self.callArguments.append((entry,self.BASE if rdi is None else rdi,rsi,rdx))
        reg={'rax':None,'rcx':None,'rdx':rdx,'rsi':rsi,'rdi':self.BASE if rdi is None else rdi}
        stack={};site=entry;seen=set();zero=None
        names=['rax','rcx','rdx','rbx','rsp','rbp','rsi','rdi']
        while True:
            require(entry<=site<self.ends[entry] and site not in seen and len(seen)<150,'CFG escape/cycle')
            seen.add(site);self.sites.append(site);b=self.elf.read(site,min(15,self.ends[entry]-site));n=0
            if b[0]==0xc3:return reg['rax']
            if b[:3]==b'\x48\x89\xe5':n=3
            elif b[0] in (0x55,0x53,0x5b,0xc9):n=1
            elif b[:2] in (b'\x41\x54',b'\x41\x5c'):n=2
            elif b[:3] in (b'\x48\x83\xec',b'\x48\x83\xc4'):n=4
            elif b[0]==0xe8:
                target=site+5+signed(b[1:5]);result=self.run(target,reg['rdi'],reg['rsi'],reg['rdx'],depth+1)
                for name in ('rax','rcx','rdx','rsi','rdi'):reg[name]=None
                reg['rax']=result;n=5
            elif b[0] in (0xeb,0xe9):
                n=2 if b[0]==0xeb else 5;target=site+n+signed(b[1:n]);self.jumps.append([site,target]);site=target;continue
            elif b[0] in (0x74,0x75) or b[:2] in (b'\x0f\x84',b'\x0f\x85'):
                require(zero is not None,'undefined branch flags');n=2 if b[0] in (0x74,0x75) else 6
                equal=b[0]==0x74 or b[:2]==b'\x0f\x84';taken=zero if equal else not zero
                self.branches.append([site,taken]);site+=n+(signed(b[1:n]) if n==2 and taken else signed(b[2:n]) if taken else 0);continue
            elif b[:3]==b'\x0f\x95\xc0':require(zero is not None,'undefined comparison');reg['rax']=int(not zero);n=3
            elif b[:2]==b'\x84\xc0':require(reg['rax'] is not None,'undefined al');zero=(reg['rax']&255)==0;n=2
            elif b[:2]==b'\x48\xb8':reg['rax']=int.from_bytes(b[2:10],'little');n=10
            elif b[:3]==b'\x48\xc1\xf8':require(reg['rax'] is not None,'undefined sar');reg['rax']>>=b[3];self.shifts.append([site,b[3]]);n=4
            elif b[:4]==b'\x48\x0f\xaf\xc2':require(reg['rax'] is not None and reg['rdx'] is not None,'undefined imul');reg['rax']=(reg['rax']*reg['rdx'])&((1<<64)-1);n=4
            elif b[:3]==b'\x48\x83\xc0':require(reg['rax'] is not None,'undefined address add');reg['rax']+=signed(b[3:4]);n=4
            elif b[:3]==b'\x48\x83\x7d':
                require(b[3] in stack,'uninitialized stack compare');zero=stack[b[3]]==signed(b[4:5]);n=5
            elif b[:3]==b'\x48\x3b\x45':
                require(b[3] in stack and reg['rax'] is not None,'undefined compare');zero=reg['rax']==stack[b[3]];n=4
            elif b[:3]==b'\x48\x39\xc2':
                require(reg['rdx'] is not None and reg['rax'] is not None,'undefined compare');zero=reg['rdx']==reg['rax'];n=3
            elif b[:3]==b'\x48\x29\xc1':
                require(reg['rcx'] is not None and reg['rax'] is not None,'undefined subtract');reg['rcx']-=reg['rax'];n=3
            elif b[:3]==b'\x48\x8d\x50':
                require(reg['rax'] is not None,'undefined lea');reg['rdx']=reg['rax']+signed(b[3:4]);n=4
            elif b[:2] in (b'\x48\x89',b'\x48\x8b'):
                modrm=b[2];mode=modrm>>6;r=(modrm>>3)&7;rm=modrm&7;isload=b[1]==0x8b
                if mode==3:
                    dst,src=(names[r],names[rm]) if isload else (names[rm],names[r]);reg[dst]=reg[src];n=3
                elif mode==1 and rm==5:
                    if isload:require(b[3] in stack,'uninitialized stack load');reg[names[r]]=stack[b[3]]
                    else:require(reg[names[r]] is not None,'undefined stack store');stack[b[3]]=reg[names[r]]
                    n=4
                elif rm==0 and mode in (0,1):
                    address=reg['rax'];require(address is not None,'undefined object address')
                    address+=signed(b[3:4]) if mode==1 else 0;n=4 if mode==1 else 3
                    if isload:reg[names[r]]=self.load(site,address,8)
                    else:require(reg[names[r]] is not None,'undefined object store');self.store(site,address,8,reg[names[r]])
                else:raise ValueError(f'unsupported memory mode {site:x}')
            elif b[:2]==b'\x48\xc7' or b[0]==0xc7:
                width=8 if b[0]==0x48 else 4;i=2 if width==8 else 1;modrm=b[i];mode=modrm>>6
                require(modrm&7==0 and ((modrm>>3)&7)==0 and mode in (0,1),'unsupported immediate store')
                offset=signed(b[i+1:i+2]) if mode==1 else 0;value_at=i+1+(mode==1);n=value_at+4
                require(reg['rax'] is not None,'undefined immediate object store')
                self.store(site,reg['rax']+offset,width,int.from_bytes(b[value_at:n],'little'))
            else:raise ValueError(f'unsupported fresh instruction {site:x}: {b.hex()}')
            site+=n


def effect_rows(rows):
    return [dict(site=s,offset=o,width=n,kind='Scalar',value=0) for s,o,n in rows]


def expected_contract():
    return dict(schemaVersion=1,authority='STATIC_CONSTRUCTION_AND_RETURNING_FRESH_CLEANUP_ONLY',elfSha256=PIN,
      dependencies=DEPENDENCIES,sourceEntry=0x4f44a4,sourceCleanupEntry=0x4f44be,sourcePlayerOffset=0x91130,
      provedClassName=None,provedElementType=None,nativeSize=None,representedExtent=24,
      knownRanges=[[0,24]],unknownPlacementRanges=[[24,40]],placementDistance=40,
      constructorFunctionOrder=CTOR,constructorInstructionCount=47,constructorWrites=effect_rows(WRITES),constructorReads=[],
      cleanupFunctionOrder=CLEANUP,cleanupInstructionCount=127,cleanupReads=effect_rows(READS),cleanupWrites=[],
      freshWords=[[0,8,0],[8,8,0],[16,8,0]],freshBranches=[[0x4f6e63,True]],
      freshUnconditionalJumps=[[0x4f44f6,0x4f4517],[0x4f6b4f,0x4f6b70]],
      cleanupEntryRegisterValues=[['member',None,None],['member',None,None],[0,0,'member'],[0,0,0],[0,0,0],
        ['member',None,None],['member',0,0],['member',None,None],['member',None,None],['member',None,None]],
      entryRegisterOrder=['rdi','rsi','rdx'],functionPrototypesInferred=False,
      capacityDifferenceArithmeticRightShift=2,nonfreshFirstExcludedCall=[0x4f6e77,0x4fa3ec],
      freshObjectWrites=0,freshAllocationReleaseCalls=0,freshExternalHostCalls=0,
      constructorParentCall=[0x4d938c,0x4f44a4,0x91130],normalParentCleanupCall=[0x4da52e,0x4f44be,0x91130],
      completeParentProof=PARENT,parentNormalInstructions=264,parentNormalCalls=52,parentNormalJumps=42,
      constructorCaller=dict(start=0x4d937f,endExclusive=0x4d9391,hex='488b45e84805301109004889c7e813b10100',sha256='851d40a265ff3195031cb1cfcccc5c498d0137a97c4cb1e958325402797e5f99'),
      cleanupCaller=dict(start=0x4da521,endExclusive=0x4da533,hex='488b45e84805301109004889c7e88b9f0100',sha256='85caccd640b20f7dcc6fd8abb37ad29a627461248cbe94cbcb73b7be58ec56e5'),
      nextBoundary=dict(site=0x4d93a6,entry=0xb8b8ac,playerOffset=0x91158,secondArgument='same Player',
        callerStart=0x4d9391,callerEndExclusive=0x4d93ab,hex='488b45e8488d9058110900488b45e84889c64889d7e801256b00',
        sha256='33b5966b8b6df3482dd8556ab6c9ca2f0f1291eb4fc00d017ba0f20cecccb8ac',followed=False),
      implementationProposal=dict(existingManagedRepresentation='Recovered_FreshVectorHeader',sharedPath=HEADER_PATH,
        sharedBeforeSha256=HEADER_SHA,suggestedFixedFactory='Recovered_ConstructAt4f6aee',sourceHeaderEntry=0x4f6aee,
        originalCallsExistingFactory=False,existingFactoriesUnchanged=True,sourceAndRepresentationIdentitiesSeparate=True,
        sharedDeltaIfImplemented='one fixed factory only',actualHeaderReadsRequired=True,nonfreshManagedRefusalWouldBeNewPolicy=True,
        newReferenceDropWouldBeSeparate=True),
      limits=dict(nativeEhClosed=False,nonfreshCleanupClosed=False,wholeParentTransitiveFootprintsClosed=False,
        nativeSizeofClaimed=False,managedImplementationWritten=False,sharedProductionFilesChanged=0,
        prior910d0CleanupKnowledge='Unknown',independentUnresolvedBefore=15,independentUnresolvedAfter=15,
        fixed46Modified=False,originalCodeExecuted=False,worlddbUsed=False,pausedColumn16Touched=False))


def check_contract(c):
    require(c==expected_contract(),'exact one-member fresh contract; unknown name/size/nonfresh/EH and inventory preserved')


def check_spans(elf,parent,bounds,rows):
    require([(r['start'],r['endExclusive'],r['sha256']) for r in rows]==[(a,z,h) for a,(z,h) in sorted(FUNCTIONS.items())],'exact fifteen complete member spans')
    for row in rows:
        a,z=row['start'],row['endExclusive'];require(set(row)=={'start','endExclusive','sha256','hex','exactSymbols'},'member span schema')
        require((a,z) in bounds,f'complete member FDE {a:x}')
        raw=elf.read(a,z-a);require(raw.hex()==row['hex'] and sha(raw)==row['sha256'],'complete member bytes/hash')
        require(row['exactSymbols']==[] and not [s for s in elf.symbols if s['address']==a],'member exact symbol absence')
        require(not [s for s in elf.symbols if s['size'] and s['address']<=a<s['address']+s['size']],'no containing symbol supports a member name')
    instructions={}
    for start,(end,pin) in PARENT_FUNCTIONS.items():
        require((start,end) in bounds and sha(elf.read(start,end-start))==pin,'complete accepted parent FDE/hash')
        span=next(x for x in parent['functions'] if x['start']==start);require(span['endExclusive']==end and span['sha256']==pin,'accepted parent span identity')
        cursor=start
        for ins in span['instructions']:
            raw=bytes.fromhex(ins['hex']);require(ins['site']==cursor and raw and elf.read(cursor,len(raw))==raw,'whole accepted parent instruction coverage')
            instructions[cursor]=len(raw);cursor+=len(raw)
        require(cursor==end,'whole accepted parent span end')
    require(len([a for a in instructions if 0x4da29c<=a<0x4dacd6])==714,'full cleanup contains714 instructions')
    return instructions


def check_calls(elf,c):
    check_receiver(elf,*c['constructorParentCall']);check_receiver(elf,*c['normalParentCleanupCall'])
    for name in ('constructorCaller','cleanupCaller'):
        r=c[name];raw=elf.read(r['start'],r['endExclusive']-r['start']);require(raw.hex()==r['hex'] and sha(raw)==r['sha256'],'complete same-parent caller span')
    n=c['nextBoundary'];raw=elf.read(n['callerStart'],n['callerEndExclusive']-n['callerStart'])
    require(raw.hex()==n['hex'] and sha(raw)==n['sha256'],'exact excluded next receiver and Player argument')
    require(relative(n['site'],elf.read(n['site'],5))==('call',n['entry']),'next actual source call')
    require(relative(0x4f6e77,elf.read(0x4f6e77,5))==('call',0x4fa3ec),'explicit nonfresh first excluded call')


def replay(elf,c):
    model=Replay(elf,CTOR+CLEANUP);model.run(CTOR[0])
    require(model.calls==CTOR and model.writes==c['constructorWrites'] and model.reads==[] and model.branches==[],'actual construction closure and three writes')
    require(len(model.sites)==47 and set(model.memory)==set(range(model.BASE,model.BASE+24)) and set(model.memory.values())=={0},'47 constructor instructions;24 known bytes only')
    model.calls=[];model.callArguments=[];model.writes=[];model.reads=[];model.branches=[];model.jumps=[];model.sites=[]
    model.run(CLEANUP[0]);args=[]
    for entry,rdi,rsi,rdx in model.callArguments:
        args.append(['member' if x==model.BASE else x for x in (rdi,rsi,rdx)])
    require(model.calls==CLEANUP and model.reads==c['cleanupReads'] and model.writes==[],'actual10-function cleanup and five reads')
    require(len(model.sites)==127 and model.branches==c['freshBranches'] and model.jumps==c['freshUnconditionalJumps'],'127 returning fresh instructions, null branch and EH bypass jumps')
    require(args==c['cleanupEntryRegisterValues'],'actual incoming rdi/rsi/rdx values, without an inferred function prototype')
    require(model.shifts==[[0x4f6b32,2]],'actual capacity arithmetic shift immediate')
    require(set(model.memory)==set(range(model.BASE,model.BASE+24)) and set(model.memory.values())=={0},'cleanup does not modify source object bytes')
    return model


def verify(elf,c,parent,bounds,rows):
    check_contract(c);instructions=check_spans(elf,parent,bounds,rows);check_calls(elf,c)
    check_parent(elf,parent,instructions);check_role(elf);replay(elf,c);return instructions


class Changed:
    def __init__(self,elf,site=None,value=None):
        self.original=elf;self.patch={} if site is None else {site+i:b for i,b in enumerate(value)}
        self.symbols=copy.deepcopy(elf.symbols);self.relocations=copy.deepcopy(elf.relocations)
    def read(self,site,length):
        raw=self.original.read(site,length);return bytes(self.patch.get(site+i,b) for i,b in enumerate(raw))


def negative_tests(elf,c,parent,bounds,rows,instructions):
    counts={}
    def reject(group,label,fn):
        try:fn()
        except ValueError:counts[group]=counts.get(group,0)+1;return
        raise AssertionError('negative accepted '+label)
    for a in FUNCTIONS:
        bad=Changed(elf,a,b'\x90');reject('memberBytePins',hex(a),lambda b=bad:check_spans(b,parent,bounds,rows))
    for a,(z,h) in {**FUNCTIONS,**PARENT_FUNCTIONS}.items():
        reject('completeFdes',hex(a),lambda a=a,z=z:check_spans(elf,parent,bounds-{(a,z)},rows))
    # These mutations bypass whole-span hashes, so actual replay must reject them.
    for a in (0x4fa223,0x4fa22f,0x4fa23b,0x4fa22e,0x4fa23a,0x4f44b8,0x4f6b02,0x4fa218,0x4fd25e):
        bad=Changed(elf,a,bytes([elf.read(a,1)[0]^1]));reject('constructorSemantics',hex(a),lambda b=bad:replay(b,c))
    for a in (0x4f44e3,0x4f44ea,0x4f6b1e,0x4f6b28,0x4f6b3f,0x4f6b35):
        bad=Changed(elf,a,bytes([elf.read(a,1)[0]^1]));reject('cleanupReadSemantics',hex(a),lambda b=bad:replay(b,c))
    for a,b in [(0x4f6e63,b'\x75\x17'),(0x4f44f6,b'\xeb\x00'),(0x4f6b4f,b'\xeb\x00'),(0x4f6e64,b'\x00')]:
        bad=Changed(elf,a,b);reject('freshControlFlow',hex(a),lambda b=bad:replay(b,c))
    for row in parent['normalParentCleanup']['calls']:
        a=row['site']+1;bad=Changed(elf,a,bytes([elf.read(a,1)[0]^1]));reject('parentActualReceivers',hex(a),lambda b=bad:check_parent(b,parent,instructions))
    for a in (0x4d9385,0x4d938d,0x4da527,0x4da52f,0x4d9398,0x4d93a1,0x4d93a7,0x4f6e78):
        bad=Changed(elf,a,bytes([elf.read(a,1)[0]^1]));reject('callerAndBoundary',hex(a),lambda b=bad:check_calls(b,c))
    edits=[(('sourceCleanupEntry',),None),(('representedExtent',),40),(('nativeSize',),24),(('provedClassName',),'std::vector<int>'),
      (('provedElementType',),'int'),(('unknownPlacementRanges',),[]),(('cleanupReads',),[]),(('cleanupFunctionOrder',),[]),
      (('freshBranches',),[[0x4f6e63,False]]),(('capacityDifferenceArithmeticRightShift',),3),
      (('nextBoundary','followed'),True),(('nextBoundary','secondArgument'),None),
      (('implementationProposal','originalCallsExistingFactory'),True),(('implementationProposal','actualHeaderReadsRequired'),False),
      (('limits','nativeEhClosed'),True),(('limits','nonfreshCleanupClosed'),True),
      (('limits','managedImplementationWritten'),True),(('limits','prior910d0CleanupKnowledge'),'Succeeded'),
      (('limits','independentUnresolvedAfter'),14),(('limits','sharedProductionFilesChanged'),1)]
    for path,value in edits:
        bad=copy.deepcopy(c);node=bad
        for key in path[:-1]:node=node[key]
        node[path[-1]]=value;reject('contract',str(path),lambda b=bad:check_contract(b))
    for offset in (0,8,16):
        bad=copy.deepcopy(c);bad['freshWords'][offset//8][2]=1;reject('contract',str(offset),lambda b=bad:check_contract(b))
    # Independently reach the declared first excluded edge with a non-null begin word.
    poisoned=Replay(elf,CTOR+CLEANUP);poisoned.run(CTOR[0]);poisoned.memory[poisoned.BASE]=1
    reject('nonfreshBoundary','nonnull begin',lambda:poisoned.run(CLEANUP[0]))
    require(poisoned.sites[-1]==0x4f6e77 and poisoned.branches[-1]==[0x4f6e63,False],'nonfresh rejection occurs at actual first excluded call')
    return counts


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',required=True,type=Path);p.add_argument('--published-root',type=Path);a=p.parse_args()
    elf=load_reader()(a.elf);c=read_json(EVIDENCE/'contract.json');parent=read_json(ROOT/PARENT);rows=read_json(EVIDENCE/'function-spans.json');bounds=read_fdes(a.elf)
    instructions=verify(elf,c,parent,bounds,rows);negatives=negative_tests(elf,c,parent,bounds,rows,instructions)
    header_checked=False
    if a.published_root:
        require(sha((a.published_root/HEADER_PATH).read_bytes())==HEADER_SHA,'proposed shared header before hash');header_checked=True
    print(json.dumps(dict(status='PASS',elfSha256=PIN,memberFdes=15,memberBytes=604,parentSupportFdes=5,
      constructorInstructions=47,constructorWrites=3,representedBytes=24,unknownPlacementBytes=16,
      freshCleanupFunctions=10,freshCleanupInstructions=127,freshCleanupReads=5,freshCleanupWrites=0,
      freshAllocationReleaseCalls=0,normalParentInstructions=264,normalParentCalls=52,
      negativeTests=sum(negatives.values()),negativeGroups=negatives,managedHeaderBeforeVerified=header_checked,
      managedImplementationWritten=False,sharedFilesChanged=0,independentUnresolved=15),sort_keys=True,indent=2))


if __name__=='__main__':main()
