#!/usr/bin/env python3
"""Pinned static bytes plus bounded fresh-path replay. Never executes original code.

This deliberately small decoder interprets only the observed returning fresh
paths. It rejects unknown instructions, calls outside the complete closure,
unknown object reads, repeated instructions, and transfers outside a function.
Native EH and nonfresh cleanup remain excluded.
"""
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
EVIDENCE = ROOT / 'docs/gs-foundation/player-cohort-91048/evidence'
PARENT_PATH = 'docs/gs-foundation/player-cohort-875a8/evidence/parent-cleanup-audit.json'
TREE_PATH = 'docs/gs-foundation/character-construction/evidence/character-construction-contract.json'
PIN = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
BASE = '708c16dc2664c2473b5027e377be2c67d1c1142b'
SOURCE = [(0x4d9344,0x982888,0x91048),(0x4d9356,0xab66de,0x91060),(0x4d9368,0x79d8e4,0x910b8)]
NORMAL = [(0x4da561,0x79d8fe,0x910b8),(0x4da594,0xab67d0,0x91060),(0x4da5c7,0x4f2c18,0x91048)]
STOP = (0x4d937a,0xbcd1fc,0x910d0)
TREE = [0x4f3ebe,0x4f620e,0x4f9984,0x4fcc5e,0x4fe85e,0x4fcc78]
CONSTRUCTION_ORDER = [
 [0x982888,0x988a88,0x988d0a,0x989300,0x9895ac,0x98971c],
 [0xab66de,0xabeb8a,0xabe99a,0xabecda,*TREE,0xabf088,0xabf784,0xabfd4a,0xac0140,0xac0314,0xabf8a8],
 [0x79d8e4,0x79d958]]
CLEANUP_ORDER = [
 [0x4f2c18,0x4f3996,0x4f5c4e,0x4f5c5c,0x4f95e2,0x4fca46,0x4f5bc0,0x4f95ae,0x4f5ba6,0x4f9594,0x4fca1a],
 [0xab67d0,0xabedca,0xabf0bc,0xabf7f0,0xabf0a2,0xabf7d6,0xabfd7c,0x4f33a6,0x4f3ef2,0x4f62ac,0x4f6242,0x4f3ed8,0x4f6228,0x4f9a10,0xabece4,0xabe9a4,0xabeb94],
 [0x79d8fe]]


def require(ok, message):
    if not ok: raise ValueError(message)


def sha(raw): return hashlib.sha256(raw).hexdigest()
def signed(raw): return int.from_bytes(raw,'little',signed=True)
def read_json(path): return json.loads(path.read_text())


def relative(site, raw):
    if len(raw)==5 and raw[0] in (0xe8,0xe9): return ('call' if raw[0]==0xe8 else 'jmp',site+5+signed(raw[1:]))
    if len(raw)==2 and raw[0]==0xeb: return ('jmp',site+2+signed(raw[1:]))
    if len(raw)==2 and 0x70<=raw[0]<=0x7f: return ('conditional',site+2+signed(raw[1:]))
    if len(raw)==6 and raw[0]==15 and 0x80<=raw[1]<=0x8f: return ('conditional',site+6+signed(raw[2:]))
    return None


def exact(elf, site, value, label):
    raw=bytes.fromhex(value)
    require(elf.read(site,len(raw))==raw,f'{label} at {site:x}')


def check_call(elf,site,target):
    require(relative(site,elf.read(site,5))==('call',target),f'exact call {site:x} to {target:x}')


def check_receiver(elf,site,target,offset):
    exact(elf,site-13,'488b45e84805'+offset.to_bytes(4,'little').hex()+'4889c7','same Player receiver')
    check_call(elf,site,target)


def load_reader():
    check_dependencies()
    spec=importlib.util.spec_from_file_location('cohort91048_elf',ROOT/'tools/gs_network/verify_elf.py')
    reader=importlib.util.module_from_spec(spec);spec.loader.exec_module(reader)
    return reader.Elf


def check_dependencies():
    for rel,digest in DEPENDENCIES.items():
        require(sha((ROOT/rel).read_bytes())==digest,'pinned input '+rel)


def read_fdes(path):
    output=subprocess.check_output(['readelf','-wf',str(path)],text=True)
    return {(int(a,16),int(z,16)) for a,z in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',output)}


def check_fdes(bounds):
    for pair in FUNCTIONS:
        require(pair in bounds,f'complete FDE {pair[0]:x}..{pair[1]:x}')


def check_spans(elf,c):
    require([(f['start'],f['endExclusive']) for f in c['functions']]==FUNCTIONS,'exact complete function set')
    for f in c['functions']:
        a,z=f['start'],f['endExclusive']
        require(sha(elf.read(a,z-a))==f['sha256']==FUNCTION_HASHES[a],f'complete source hash {a:x}')
        actual=sorted((s for s in elf.symbols if s['address']==a),key=lambda x:x['symbol'])
        require(actual==f['exactSymbols']==EXACT_SYMBOLS[a],f'exact original symbol metadata {a:x}')
    require(c['callerSpans']==read_json(EVIDENCE/'constructor-audit.json')['callerSpans'],'exact audited caller spans')
    for row in c['callerSpans']:
        raw=elf.read(row['start'],row['endExclusive']-row['start'])
        require(raw.hex()==row['hex'] and sha(raw)==row['sha256'],'caller bytes/hash')


def writes():
    def w(site,offset,width,kind='Scalar',value=0):return dict(site=site,offset=offset,width=width,kind=kind,value=value)
    return [
      [w(0x98931c,0,8),w(0x989327,8,8),w(0x989333,16,8)],
      [w(0xab6715,0,8),w(0x4f99a3,16,4),w(0x4f99ae,24,8),w(0x4f99ba,32,8),w(0x4f99c6,40,8),w(0x4f99d2,48,8),
       w(0x4fcc84,16,4),w(0x4fcc8f,24,8),w(0x4fcca3,32,8,'Self',16),w(0x4fccb3,40,8,'Self',16),
       w(0xab6730,56,4),w(0xab673b,60,4),w(0xabfd66,64,8),w(0xabfd71,72,8),
       w(0xabf8b8,64,8,'Self',64),w(0xabf8c3,72,8,'Self',64),w(0xab6756,80,4)],
      [w(0x79d964,0,8)]]


def reads():
    return [[dict(site=s,offset=o,width=8,kind='Scalar',value=0) for s,o in
             [(0x4f39b8,8),(0x4f39c0,0),(0x4f5bd3,16),(0x4f5bde,0),(0x4f5c06,0)]],
            [dict(site=0xabf803,offset=64,width=8,kind='Self',value=64),
             dict(site=0x4f62b8,offset=24,width=8,kind='Scalar',value=0)],[]]


def members():
    return [dict(entry=e,playerOffset=o,representedExtent=n,placementGap=g,unknownRanges=h,provedClassName=None,
                 writes=w,cleanupEntry=d,cleanupReads=r,cleanupWrites=[]) for e,o,n,g,h,w,d,r in zip(
       [0x982888,0xab66de,0x79d8e4],[0x91048,0x91060,0x910b8],[24,84,8],[0,4,16],
       [[],[[8,8],[20,4]],[]],writes(),[0x4f2c18,0xab67d0,0x79d8fe],reads())]


def check_contract(c):
    require(c['schemaVersion']==1 and c['elfSha256']==PIN and c['baseCommit']==BASE and
            c['authority']=='STATIC_ORIGINAL_ELF_AND_FRESH_PATHS_ONLY','contract identity/authority')
    require(c['members']==members(),'exact ordered writes/reads, unknown holes, extents and names')
    require(c['sameNormalParentProof']==PARENT_PATH and c['acceptedTreeProof']==TREE_PATH,'exact parent/tree proof references')
    require(c['exactMapDestructorNames']==['_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev'],'subobject-only exact map name')
    require(c['constructionFunctionOrder']==CONSTRUCTION_ORDER and c['cleanupFunctionOrder']==CLEANUP_ORDER,'complete called helper order')
    require(c['freshBranches']==[[[0x4fca79,False],[0x4f95c7,True]],[[0xabf899,False],[0x4f62a7,False]],[]], 'fresh branch outcomes')
    require(c['stopBefore']==dict(site=STOP[0],entry=STOP[1],playerOffset=STOP[2],implemented=False),'excluded next member')
    require(c['nativeEhClosed'] is False and c['nonfreshCleanupImplemented'] is False and
            c['prefixModified'] is False and c['nativeSizeofClaimed'] is False and
            c['managedFailureRollbackIsNewPolicy'] is True and c['nativeFreesOnFreshCleanup']==0 and
            c['sourceWritesOnFreshCleanup']==0 and c['independentUnresolvedBeforeAcceptance']==18 and
            c['independentUnresolvedAfterAcceptance']==15,'bounded implementation scope')
    require(c['nonfreshEdges']==[[0x4fca3f,0x13543c0],[0xabf835,0xabfd86],[0x4f625b,0x4f9a1a]],'explicit nonfresh boundary')


class Replay:
    """Bounded integer/symbolic-address model of the observed x86 subset only."""
    BASE=0x100000000
    def __init__(self,elf,allowed):
        self.elf=elf;self.allowed=set(allowed);self.ends=dict(FUNCTIONS)
        self.memory={};self.writes=[];self.reads=[];self.calls=[];self.branches=[];self.sites=[]

    def effect(self,site,address,width,value):
        require(self.BASE<=address and address+width<=self.BASE+84,'object address escaped represented extent')
        kind='Self' if self.BASE<=value<self.BASE+84 else 'Scalar'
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
                n=2 if b[0]==0xeb else 5;site+=n+signed(b[1:n]);continue
            elif b[0] in (0x74,0x75) or b[:2] in (b'\x0f\x84',b'\x0f\x85'):
                require(zero is not None,'undefined branch flags');n=2 if b[0] in (0x74,0x75) else 6
                equal=b[0]==0x74 or b[:2]==b'\x0f\x84';taken=zero if equal else not zero
                self.branches.append([site,taken]);site+=n+(signed(b[1:n]) if n==2 and taken else signed(b[2:n]) if taken else 0);continue
            elif b[:3]==b'\x0f\x95\xc0':require(zero is not None,'undefined comparison');reg['rax']=int(not zero);n=3
            elif b[:2]==b'\x84\xc0':require(reg['rax'] is not None,'undefined al');zero=(reg['rax']&255)==0;n=2
            elif b[:2]==b'\x48\xb8':reg['rax']=int.from_bytes(b[2:10],'little');n=10
            elif b[:3]==b'\x48\xc1\xfa':require(reg['rdx'] is not None,'undefined sar');reg['rdx']>>=b[3];n=4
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


def replay(elf,c):
    traces=[]
    for index,member in enumerate(members()):
        model=Replay(elf,CONSTRUCTION_ORDER[index]+CLEANUP_ORDER[index]);model.run(member['entry'])
        require(model.calls==CONSTRUCTION_ORDER[index] and model.writes==member['writes'] and model.reads==[],'constructor actual calls/effects '+str(index))
        require(model.branches==[],'constructor fresh conditional branch')
        expected_known={o for w in member['writes'] for o in range(w['offset'],w['offset']+w['width'])}
        require({a-model.BASE for a in model.memory}==expected_known,'constructor unknown holes preserved')
        model.calls=[];model.reads=[];model.writes=[];model.branches=[];model.run(member['cleanupEntry'])
        require(model.calls==CLEANUP_ORDER[index] and model.reads==member['cleanupReads'] and model.writes==[],'cleanup actual calls/effects '+str(index))
        require(model.branches==c['freshBranches'][index],'cleanup fresh branches '+str(index))
        traces.append(model)
    return traces


def check_parent_normal(elf, parent, contract):
    span = next(s for s in parent["functions"] if s["start"] == 0x4da29c)
    instructions, cursor = {}, span["start"]
    for ins in span["instructions"]:
        require(ins["site"] == cursor, "whole parent instruction coverage")
        raw = bytes.fromhex(ins["hex"])
        require(raw, "empty parent instruction")
        instructions[cursor] = len(raw)
        cursor += len(raw)
    require(cursor == 0x4dacd6, "complete parent instruction boundaries")
    expected = parent["normalParentCleanup"]
    require((expected["start"], expected["ret"]) == (0x4da29c, 0x4dacd5), "parent endpoints")
    site, rax, rdx, rdi = 0x4da29c, None, None, ("this", 0)
    calls, stores, jumps, seen = [], [], [], set()
    ignored = {bytes.fromhex(x) for x in ("55", "4889e5", "4154", "53", "4883ec10", "48897de8",
                                         "4883c410", "5b", "415c", "c9")}
    while True:
        require(site in instructions and site not in seen and len(seen) < 600, "parent CFG escape or cycle")
        seen.add(site)
        raw = elf.read(site, instructions[site])
        transfer = relative(site, raw)
        if raw == b"\xc3":
            require(site == 0x4dacd5, "parent early return")
            break
        if transfer:
            kind, target = transfer
            require(kind != "conditional", "unexpected conditional parent normal branch")
            if kind == "jmp":
                jumps.append({"site": site, "target": target})
                site = target
                continue
            require(rdi is not None and rdi[0] == "this", "unresolved parent receiver")
            calls.append((site, target, rdi[1]))
            rax = rdx = rdi = None
        elif raw == bytes.fromhex("488b45e8"):
            rax = ("this", 0)
        elif raw.startswith(bytes.fromhex("488b15")) and len(raw) == 7:
            got = site + 7 + signed(raw[3:])
            reloc = elf.relocations.get(got)
            require(reloc == parent["roleProof"]["playerVtableRelocation"] and reloc["symbol"] == "_ZTV7KPlayer",
                    "parent vtable identity")
            rdx = ("vtable", reloc["address"])
        elif raw == bytes.fromhex("488d5210"):
            require(rdx is not None and rdx[0] == "vtable", "parent vtable address point")
            rdx = ("vtable", rdx[1] + 16)
        elif raw == bytes.fromhex("488910"):
            require(rax is not None and rax[0] == "this" and rdx is not None, "parent store provenance")
            stores.append((site, rax[1], 8, rdx[0], rdx[1]))
        elif raw[:2] == bytes.fromhex("4805") and len(raw) == 6:
            require(rax is not None and rax[0] == "this", "parent add provenance")
            rax = ("this", rax[1] + signed(raw[2:]))
        elif raw[:3] == bytes.fromhex("4883c0") and len(raw) == 4:
            require(rax is not None and rax[0] == "this", "parent short add provenance")
            rax = ("this", rax[1] + signed(raw[3:]))
        elif raw == bytes.fromhex("4889c7"):
            rdi = rax
        else:
            require(raw in ignored, f"unhandled parent normal instruction {site:x}")
        site += len(raw)
    require(len(seen) == expected["instructionCount"] == 264 and len(jumps) == 42 and
            jumps == expected["unconditionalJumps"] and expected["conditionalBranchCount"] == 0,
            "whole 264-instruction/42-jump parent normal path")
    require(len(calls) == 52 and calls == [(c["site"], c["target"], c["thisOffset"]) for c in expected["calls"]],
            "whole accepted 52-call parent normal mapping")
    require(stores == [(s["site"], s["offset"], s["width"], s["valueKind"], s["value"]) for s in expected["directStores"]]
            == [(0x4da2ba, 0, 8, "vtable", 0x1c20cf0)], "whole direct parent writes")
    members = {0x91048, 0x91060, 0x910b8}
    require([c for c in calls if c[2] in members] == NORMAL, "all three same-parent normal receivers")
    require([tuple(c) for c in contract["normalParentCleanupCalls"]] == NORMAL,
            "contract must use normal calls, not neighboring EH calls")
    # This deliberately makes no all-EH or throwing-callee claim.
    accepted_eh = {(c["site"], c["target"], c["thisOffset"]) for c in parent["constructorEhDirectCalls"]}
    require(set(tuple(c) for c in contract["constructorEhCalls"]) <= accepted_eh and contract["nativeEhClosed"] is False, "bounded direct EH mapping only")



# Exact independent audit inputs and complete native spans (data only).
DEPENDENCIES = {'tools/gs_network/verify_elf.py': 'd742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4', 'docs/gs-foundation/player-cohort-875a8/evidence/parent-cleanup-audit.json': '9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb', 'docs/gs-foundation/character-construction/evidence/character-construction-contract.json': 'e2bc2d58f42611c9314ce996b91a7d492e3d6c8bcdb01778cdd38f94251dbd6b', 'docs/gs-foundation/player-cohort-91048/evidence/constructor-audit.json': 'b146c027f894b334da0a61125af35da1f004153c323ce135f1a4cea0852b02ab', 'docs/gs-foundation/player-cohort-91048/evidence/cleanup-audit.json': '9c5f75924fccfb0e19ef66f435a8e1ece206fb1dcabeaf94c48f9733fc9485ad', 'docs/gs-foundation/player-cohort-91048/evidence/normal-receivers.json': '53da3cbf701b8cc31edf6c391848f04e93b24381b865cb94d4ee80ffce696b02'}
FUNCTIONS = [(5083152, 5087900), (5087900, 5090518), (5188622, 5188632), (5188632, 5188658), (5190566, 5190592), (5192086, 5192196), (5193406, 5193432), (5193432, 5193458), (5193458, 5193557), (5194916, 5194942), (5194942, 5195052), (5200806, 5200832), (5200832, 5200974), (5200974, 5200988), (5200988, 5201029), (5202446, 5202472), (5202472, 5202498), (5202498, 5202603), (5202604, 5202622), (5215636, 5215662), (5215662, 5215714), (5215714, 5215751), (5216644, 5216784), (5216784, 5216794), (5229082, 5229092), (5229092, 5229126), (5229126, 5229181), (5229662, 5229688), (5229688, 5229753), (5236686, 5236712), (5236830, 5236840), (7985380, 7985406), (7985406, 7985416), (7985496, 7985517), (9971848, 9971874), (9996936, 9996962), (9997578, 9997604), (9999104, 9999165), (9999788, 9999814), (10000156, 10000166), (11232990, 11233232), (11233232, 11233434), (11266458, 11266468), (11266468, 11266478), (11266954, 11266964), (11266964, 11266974), (11267290, 11267300), (11267300, 11267310), (11267530, 11267556), (11268232, 11268258), (11268258, 11268284), (11268284, 11268365), (11270020, 11270101), (11270102, 11270128), (11270128, 11270312), (11270312, 11270345), (11271498, 11271547), (11271548, 11271558), (11272512, 11272538), (11272980, 11272990), (12105900, 12105944), (12105944, 12105954), (12155036, 12155077), (12155078, 12155104), (12155330, 12155340), (12374524, 12374609)]
FUNCTION_HASHES = {5083152: '45674c2ef751810efd6b120f822b7c082377d4d183e447fd5741fb8102f9fc5c', 5087900: 'b833f698955bd56b55ce09fe2f1a68532071dc6fc41d3d3bdb85d9d8668823e4', 5188622: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 5188632: '9f84e2117430d92613c0420a22e19638e07a3aab85d20d1a022b23f7029eb12d', 5190566: 'c1e3f05d6014892fb902e9a33e2bbe55c85a7b88b0e8e056f6bf035eaddb4720', 5192086: 'f4d073e8dcde2789b39ac2fbf3c41a842047f66ae0c26e6e90441f726e072d82', 5193406: '72218a23be5513fb0518fc070aa0b92f94dfd870302d10d4ed71ec2fbabf05b5', 5193432: '72218a23be5513fb0518fc070aa0b92f94dfd870302d10d4ed71ec2fbabf05b5', 5193458: '81863cbefa7ba7916bccdf719fc375c3a8195d2765bc010a96744ca666ab86d2', 5194916: 'c1a4866d190f635cfc7bb3379e97014278e42a1e4f1203aea1859615ab15dc0c', 5194942: '171d180d7385dab926a0a9de837d0a4b6cbe64750902db11e5248ea482bc0564', 5200806: '24e7ba05b26ee6ef09836ef3a0e5c0149871c5a6d21b2ef60c1c93698d2464c6', 5200832: 'f89d368e4b6d38180de27c88b0ccd2798fa871d07639f0f8d72615255e76f703', 5200974: 'fd4d82f0ac533aee9dec0b5a439a9a7bc5b56bef555b90813732cdf53a90cdb6', 5200988: 'f4600aa1f60a613e065a6abf01f3f0c7bbecb42aebfbc0f359d8e9f3df78a317', 5202446: 'bb55c438c9b60bf5544039c4f58659810400ae6f06403bd7c8699a5a0659ddd3', 5202472: '326197658ff83eb041c75ca64578977bfee392fcfe3c81adeb4f33ee60532823', 5202498: '40c8f6555c2ed3faa91158104599c63c45b3e211b0cb4e9a94edd5e888f5263b', 5202604: '6f86beafaab4489eb37830b52def39774c17008d85239e008d32d534b406f32e', 5215636: 'eab6c6f93d5ac1e863f71aa863d8b37281e4d9a7ae0a85dce823b411e4f69491', 5215662: '3f8eafa17f03cc3f05cdbddec42b1ff90123abee55967670d6e2646d02f00f63', 5215714: 'abe4f609f2379a9e55e5e72b3340847a3f9ced25ac0c5cdf7c7eb349c6105087', 5216644: '38ccf4ad1e1d6677ed4afff941df1538eadc549e8c69faae0b526a736566e35d', 5216784: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 5229082: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 5229092: 'efc57dd008408c5ec9504585b5b84a2d4ef69e03129dc4ba927778f3a5481289', 5229126: '0d0b46fb6c26200a68fb4305b77443846c16bb5748adcd93e0e3c5b75aa5bdf7', 5229662: '091aa629e4091fe6d3c8e8b64c52161d1106ef44027f563fa80b679a04df172e', 5229688: 'eb7abaa8d9f26c773655af73890e49166719ad72f54dbe73f9b5f3ca5c3bb964', 5236686: '0c2b6ee43fcddf68fe398d026794fbf0bc6a4d09ea313e7e9015df9e29b5ba06', 5236830: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 7985380: 'ee9439e42160e1bf45fa16c0ab500f0d7cf02e552d30f1621bb3326408a1f098', 7985406: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 7985496: '09ce3bc93c59f96ced04a21447b735918252b8bf7507badbf54fb589f5a25eb6', 9971848: 'b36b41941bee77ee03c1e851a125fa5b9f73f4238aca0ee19863cafe2b21ff2d', 9996936: '5e3af960967fb93f66714006448afc6be0949dac22b18f1259c7ada9500014b8', 9997578: '7acb5e602935eb45211ca517fd30a81851187f19a3f0b69130b92efd65090cf5', 9999104: 'f7cd64f897fcc95eafcd6a03a487bff216a7c78d16f37a4d39ab3f3b98893375', 9999788: 'e340017eca5d660b0b374b2b784979b8441e68c19615a3e396ba5e201f0d4952', 10000156: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 11232990: 'ee2d090efeaa7cb222596808367069914b0256d7849ca1fa5014f6dc56cf97a8', 11233232: '7da2f02d3f12bdd7dd5edd3f1234b0280da19a152f75750c200b1543974bd576', 11266458: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 11266468: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 11266954: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 11266964: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 11267290: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 11267300: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 11267530: 'bc3a514a287e860c2b59a5b33278233921bd03a5acc6c45cb9da1436c0be6195', 11268232: 'b09dc29b3f3e7cf1101f952255d8908a29f4b0c91078bbb66adedcda44bdc4e3', 11268258: 'aa3605ceeea03f602e2db1976d565189681ff6e783cbf08acf22271a1a145739', 11268284: 'e500a4687e0c3301d0c98428cd16b66e8c9590c00c9f0e10aabb50ab0c8813c8', 11270020: '159f73ab85e1bbae2cc66244c62fada3939e47f2b7bb7f3e638e1453708a7863', 11270102: 'c613f577f654275689735cfa24630cd627d284f66f7d4741378823f42da89dd7', 11270128: '7ff24e263fbf77f3a2eb75f48491190e2bef245eb4b6392a910cf2410f5700fc', 11270312: 'f7b31d7778dc4b0a54c6004506975bf4dcbdd3ce737ac78bf3fb9c9952c6bc41', 11271498: '7157377c64175f1d05edf0ada899c947456a4d3b67b33d1bad833ea0afbf3b6c', 11271548: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 11272512: 'c6b003a043f03a55b7921d18aa748b2fac1b18b6ccf880ff704bcaa8f170e752', 11272980: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 12105900: 'f0e96b20ffb3f4f65f8b09c33426f285d42ccc603099f2d12fd7e26e84918779', 12105944: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 12155036: 'fba80dd05c21c7b69c508de2ac4a30ffcb2ccd750961d867810859bb6280c4b1', 12155078: 'e7bf0a0b24a703bae24a3a3fcdfe38bb08705a9f78b0e812fb1a17e8ccd29416', 12155330: '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e', 12374524: '20b48a1d471f12dd61461500ab6eb3c888920177941038834dfeb26e93951b07'}
EXACT_SYMBOLS = {5083152: [], 5087900: [], 5188622: [], 5188632: [], 5190566: [{'symbol': '_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev', 'address': 5190566, 'size': 26, 'symbolType': 2}], 5192086: [], 5193406: [], 5193432: [], 5193458: [], 5194916: [], 5194942: [], 5200806: [], 5200832: [], 5200974: [], 5200988: [], 5202446: [], 5202472: [], 5202498: [], 5202604: [], 5215636: [], 5215662: [], 5215714: [], 5216644: [], 5216784: [], 5229082: [], 5229092: [], 5229126: [], 5229662: [], 5229688: [], 5236686: [], 5236830: [], 7985380: [], 7985406: [], 7985496: [], 9971848: [], 9996936: [], 9997578: [], 9999104: [], 9999788: [], 10000156: [], 11232990: [], 11233232: [], 11266458: [], 11266468: [], 11266954: [], 11266964: [], 11267290: [], 11267300: [], 11267530: [], 11268232: [], 11268258: [], 11268284: [], 11270020: [], 11270102: [], 11270128: [], 11270312: [], 11271498: [], 11271548: [], 11272512: [], 11272980: [], 12105900: [], 12105944: [], 12155036: [], 12155078: [], 12155330: [], 12374524: []}
EH = [(5086719, 7985406, 594104), (5086750, 11233232, 594016), (5086781, 5188632, 593992)]


def check_calls(elf,c):
    for key,expected in [('sourceCalls',SOURCE),('normalParentCleanupCalls',NORMAL),('constructorEhCalls',EH)]:
        require([tuple(x) for x in c[key]]==expected,'exact call contract '+key)
        for call in expected:check_receiver(elf,*call)
    check_receiver(elf,*STOP)
    for site,target in c['nonfreshEdges']:check_call(elf,site,target)
    symbol=next((s for s in elf.symbols if s['symbol']=='_ZdaPv'),None)
    require(symbol is not None and symbol['address']==0x13543c0,'nonfresh delete exact source symbol')
    names=sorted(s['symbol'] for s in elf.symbols if s['address']==0x4f33a6)
    require(names==sorted(c['exactMapDestructorNames']),'exact map subobject names only')


def verify(elf,c,parent,bounds):
    check_contract(c);check_fdes(bounds);check_spans(elf,c);check_calls(elf,c)
    require(parent['elfSha256']==PIN,'parent identity');check_parent_normal(elf,parent,c)
    return replay(elf,c)


class Overlay:
    def __init__(self,base,patches=None,symbols=None):
        self.base=base;self.patches=patches or {};self.relocations=base.relocations
        self.symbols=base.symbols if symbols is None else symbols
    def read(self,start,size):
        raw=bytearray(self.base.read(start,size))
        for site,changed in self.patches.items():
            for offset,byte in enumerate(changed):
                if start<=site+offset<start+size:raw[site+offset-start]=byte
        return bytes(raw)


def negatives(elf,c,parent,bounds,traces):
    labels=[]
    def reject(label,check):
        try:check()
        except ValueError:labels.append(label);return
        raise ValueError('negative escaped: '+label)
    def flip(site):return Overlay(elf,{site:bytes([elf.read(site,1)[0]^1])})
    for site,target,offset in SOURCE+NORMAL+EH+[STOP]:
        reject(f'call {site:x}',lambda s=site,t=target:check_call(flip(s+1),s,t))
        reject(f'receiver {site:x}',lambda s=site,t=target,o=offset:check_receiver(flip(s-7),s,t,o))
    # These invoke the byte decoder directly, without the umbrella source hash.
    semantic_sites={s+1 for t in traces for s in t.sites if elf.read(s,1)==b'\xe8'}
    semantic_sites|={w['site']+2 for ws in writes() for w in ws}
    semantic_sites|={r['site']+2 for rs in reads() for r in rs}
    semantic_sites|={0x4fca57,0x4fca79,0x4f95c7,0xabf80b,0xabf894,0xabf899,0x4f6253,0x4f62a7,
                     0x4f99e7,0xabf7ac,0xab67f0,0xab681f,0xabf0d8,0x4f3f20,0x4f5c19,0x4f39cf,
                     0x989724,0xac031c,0x4fe866,0x79d906,0xabeb9c,0xabe9ac,0xabecec,0xabfd84,0x4f9a18,0x4fca22}
    for site in sorted(semantic_sites):
        reject(f'fresh effect/call/branch/leaf {site:x}',lambda s=site:replay(flip(s),c))
    for pair in FUNCTIONS:reject(f'FDE {pair[0]:x}',lambda p=pair:check_fdes(bounds-{p}))
    for pair in FUNCTIONS:reject(f'whole hash {pair[0]:x}',lambda p=pair:check_spans(flip(p[0]),c))
    for jump in parent['normalParentCleanup']['unconditionalJumps']:
        reject(f'normal parent jump {jump["site"]:x}',lambda s=jump['site']:check_parent_normal(flip(s+1),parent,c))
    for site,_,_ in NORMAL:
        reject(f'whole parent receiver {site:x}',lambda s=site:check_parent_normal(flip(s-7),parent,c))
    for index in range(3):
        for key in ('entry','playerOffset','representedExtent','placementGap','cleanupEntry'):
            change=copy.deepcopy(c);change['members'][index][key]+=1
            reject(f'member {index} {key}',lambda x=change:check_contract(x))
        change=copy.deepcopy(c);change['members'][index]['provedClassName']='UnsupportedBusinessClass'
        reject('unproved class '+str(index),lambda x=change:check_contract(x))
        change=copy.deepcopy(c);change['members'][index]['writes'][0]['value']=1
        reject('source write '+str(index),lambda x=change:check_contract(x))
    for key in ('nativeEhClosed','nonfreshCleanupImplemented','prefixModified','nativeSizeofClaimed','managedFailureRollbackIsNewPolicy'):
        change=copy.deepcopy(c);change[key]=not change[key]
        reject('scope '+key,lambda x=change:check_contract(x))
    for key in ('sourceWritesOnFreshCleanup','nativeFreesOnFreshCleanup'):
        change=copy.deepcopy(c);change[key]=1
        reject('effect scope '+key,lambda x=change:check_contract(x))
    change=copy.deepcopy(c);change['stopBefore']['implemented']=True
    reject('excluded next initializer',lambda:check_contract(change))
    return len(labels)


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',required=True,type=Path)
    p.add_argument('--negative',action='store_true');args=p.parse_args()
    elf=load_reader()(args.elf);require(sha(elf.data)==PIN,'complete pinned ELF')
    c=read_json(EVIDENCE/'contract.json');parent=read_json(ROOT/PARENT_PATH);bounds=read_fdes(args.elf)
    traces=verify(elf,c,parent,bounds)
    print('PASS: 66 complete FDE/hash/symbol spans (60 audit functions plus six accepted tree constructor functions); exact three constructor/normal/EH receivers; complete 264-instruction/42-jump/52-call normal parent')
    print('PASS: byte-driven complete called-helper replay; 3/17/1 ordered construction writes; five/two/zero actual fresh cleanup reads; zero object writes or native frees; unknown holes preserved')
    if args.negative:print(f'PASS: {negatives(elf,c,parent,bounds,traces)} bounded in-memory corruption negatives')
    print('STATIC ONLY: native code never executed; complete native EH, nonfresh cleanup, business class identities, native sizeof and next initializer excluded')


if __name__=='__main__':main()
