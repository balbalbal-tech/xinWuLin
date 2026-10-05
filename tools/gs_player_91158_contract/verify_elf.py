#!/usr/bin/env python3
"""Finite static bytes/owner-store/empty-cleanup proof. Never executes original code."""
import argparse,copy,hashlib,importlib.util,json
from pathlib import Path
import sys
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
DOC='docs/gs-foundation/player-91158-contract/evidence'
DEPS={'tools/gs_network/verify_elf.py':'d742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4','docs/gs-foundation/player-cohort-875a8/evidence/parent-cleanup-audit.json':'9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb','tools/gs_player_91130_contract/verify_elf.py':'c53072ca72a9d6c63d576d3cbaa20004da44d971458da0adceb9f4d8aa8b5820'}
MEMBER={0xb8b8ac:(0xb8b8d8,'f0e96b20ffb3f4f65f8b09c33426f285d42ccc603099f2d12fd7e26e84918779'),0xb8b8d8:(0xb8b8e2,'101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e')}
def require(ok,message):
    if not ok:raise ValueError(message)
def sha(b):return hashlib.sha256(b).hexdigest()
def load():
    for p,h in DEPS.items():require(sha((ROOT/p).read_bytes())==h,'exact accepted proof input '+p)
    spec=importlib.util.spec_from_file_location('accepted_parent_proof',ROOT/'tools/gs_player_91130_contract/verify_elf.py')
    old=importlib.util.module_from_spec(spec);spec.loader.exec_module(old);return old

def check_contract(contract):
    require(contract==EXPECTED,'exact finite contract including Unknown and NEW boundaries')

def check_spans(elf,bounds,rows,old,parent):
    require(len(rows)==2,'two complete member functions only')
    for row,(a,(z,h)) in zip(rows,MEMBER.items()):
        require(set(row)=={'start','endExclusive','bytes','sha256','hex','exactSymbols','containingSymbols'},'span schema')
        require((row['start'],row['endExclusive'],row['bytes'],row['sha256'])==(a,z,z-a,h),'exact full member identity')
        require((a,z) in bounds,'complete member FDE')
        raw=elf.read(a,z-a);require(sha(raw)==h and raw.hex()==row['hex'],'complete original member bytes')
        require(row['exactSymbols']==[] and not [x for x in elf.symbols if x['address']==a],'no exact source method name')
        require(row['containingSymbols']==[] and not [x for x in elf.symbols if x['size'] and x['address']<=a<x['address']+x['size']],'no containing symbol proves a name')
    instructions={}
    for a,(z,h) in old.PARENT_FUNCTIONS.items():
        require((a,z) in bounds and sha(elf.read(a,z-a))==h,'complete accepted parent FDE')
        row=next(x for x in parent['functions'] if x['start']==a)
        require(row['endExclusive']==z and row['sha256']==h,'parent proof span identity')
        cursor=a
        for ins in row['instructions']:
            raw=bytes.fromhex(ins['hex']);require(ins['site']==cursor and raw and elf.read(cursor,len(raw))==raw,'full parent instruction coverage')
            instructions[cursor]=len(raw);cursor+=len(raw)
        require(cursor==z,'full parent function end')
    require(sum(0x4da29c<=s<0x4dacd6 for s in instructions)==714,'complete 714-instruction cleanup function')
    return instructions

def model(elf,entry):
    # Local stack spills are not object reads/writes. Owner identity is symbolic,
    # distinct from child address; no native numeric pointer bits are fabricated.
    regs={'rax':None,'rdx':None,'rdi':'Member','rsi':'ActualPlayer'};stack={};writes=[];memory={};sites=[]
    site=entry;end=MEMBER[entry][0]
    while site<end:
        sites.append(site);b=elf.read(site,min(15,end-site));n=0
        if b[0]==0x55:n=1
        elif b[:3]==bytes.fromhex('4889e5'):n=3
        elif b[:3] in (bytes.fromhex('48897d'),bytes.fromhex('488975')):
            stack[int.from_bytes(b[3:4],'little',signed=True)]=regs['rdi' if b[2]==0x7d else 'rsi'];n=4
        elif b[:3] in (bytes.fromhex('488b45'),bytes.fromhex('488b55')):
            key=int.from_bytes(b[3:4],'little',signed=True);require(key in stack,'known incoming argument spill');regs['rax' if b[2]==0x45 else 'rdx']=stack[key];n=4
        elif b[:3]==bytes.fromhex('488910'):
            require(regs['rax']=='Member' and regs['rdx']=='ActualPlayer','store actual Player argument into actual child')
            writes.append(dict(site=site,offset=0,width=8,kind='PlayerReference',value='actual second argument'))
            for offset in range(8):memory[offset]=('ActualPlayerByte',offset)
            n=3
        elif b[:2] in (bytes.fromhex('c640'),bytes.fromhex('c740')):
            require(regs['rax']=='Member','source scalar store receiver')
            offset=int.from_bytes(b[2:3],'little',signed=True);width=1 if b[0]==0xc6 else 4;n=3+width
            value=int.from_bytes(b[3:n],'little');require(0<=offset and offset+width<=13,'source store stays within13 bytes')
            writes.append(dict(site=site,offset=offset,width=width,kind='Scalar',value=value))
            for i in range(width):memory[offset+i]=(value>>(8*i))&255
        elif b[0]==0xc9:n=1
        elif b[0]==0xc3:
            require(site+1==end,'return closes entire function');site+=1;break
        else:raise ValueError('unsupported instruction in finite source model at '+hex(site))
        require(n>0 and site+n<=end,'instruction within full FDE');site+=n
    require(site==end,'whole function replay')
    if entry==0xb8b8ac:
        require(writes==EXPECTED['constructorWrites'] and len(sites)==13,'three exact ordered stores and13 instructions')
        require(set(memory)==set(range(13)) and all(memory[i]==('ActualPlayerByte',i) for i in range(8)) and all(memory[i]==0 for i in range(8,13)),'actual owner knowledge plus five scalar zero bytes; gap absent')
    else:require(writes==[] and memory=={} and len(sites)==5,'complete cleanup has five instructions and no object effects')
    return dict(instructions=len(sites),objectReads=[],objectWrites=writes,calls=[],branches=[],knownOffsets=sorted(memory))

def caller(elf,span,site,target,offset,with_owner,old):
    raw=elf.read(span['start'],span['endExclusive']-span['start'])
    require(sha(raw)==span['sha256'] and raw.hex()==span['hex'],'whole original caller bytes')
    if with_owner:
        # this=M=Player+offset in rdi; rsi is the SAME original Player loaded from rbp-18.
        expected=bytes.fromhex('488b45e8488d90')+offset.to_bytes(4,'little')+bytes.fromhex('488b45e84889c64889d7')
        require(elf.read(site-len(expected),len(expected))==expected,'exact child receiver and same Player second argument')
    else:old.check_receiver(elf,site,target,offset)
    require(old.relative(site,elf.read(site,5))==('call',target),'actual direct call target')

def check_callers(elf,old,c):
    caller(elf,c['constructorCaller'],0x4d93a6,0xb8b8ac,0x91158,True,old)
    caller(elf,c['cleanupCaller'],0x4da4fb,0xb8b8d8,0x91158,False,old)
    caller(elf,c['nextBoundary']['caller'],0x4d93c0,0xb9789c,0x91168,True,old)

def verify(elf,old,parent,bounds,rows,c):
    check_contract(c);instructions=check_spans(elf,bounds,rows,old,parent);check_callers(elf,old,c)
    calls=old.check_parent(elf,parent,instructions);old.check_role(elf)
    require([x for x in calls if x[2]==0x91158]==[(0x4da4fb,0xb8b8d8,0x91158)],'unique actual +91158 receiver on full normal path')
    return instructions,model(elf,0xb8b8ac),model(elf,0xb8b8d8)

def negatives(elf,old,parent,bounds,rows,c,instructions):
    counts={}
    def reject(group,fn):
        try:fn()
        except ValueError:counts[group]=counts.get(group,0)+1;return
        raise AssertionError('bad evidence accepted: '+group)
    for a,(z,h) in MEMBER.items():
        for site in range(a,z):
            bad=old.Changed(elf,site,bytes([elf.read(site,1)[0]^1]));reject('memberBytePins',lambda bad=bad:check_spans(bad,bounds,rows,old,parent))
        # Semantic negatives below bypass whole-span hashing. An unused local-stack
        # displacement is not claimed to change observable object behavior.
        bad=old.Changed(elf);bad.symbols.append(dict(address=a,size=1,symbol='FalseName',symbolType=2));reject('falseExactSymbols',lambda bad=bad:check_spans(bad,bounds,rows,old,parent))
        bad=old.Changed(elf);bad.symbols.append(dict(address=a-1,size=z-a+1,symbol='FalseContainingName',symbolType=2));reject('falseContainingSymbols',lambda bad=bad:check_spans(bad,bounds,rows,old,parent))
    for site in (0xb8b8b7,0xb8b8bf,0xb8b8c2,0xb8b8c9,0xb8b8ca,0xb8b8d1,0xb8b8d2,0xb8b8d3,0xb8b8d4,0xb8b8d5):
        bad=old.Changed(elf,site,bytes([elf.read(site,1)[0]^1]));reject('constructorOwnerAndStores',lambda bad=bad:model(bad,0xb8b8ac))
    for replacement in (bytes.fromhex('488907'),bytes.fromhex('e800000000')):
        bad=old.Changed(elf,0xb8b8dc,replacement);reject('cleanupEffectOrCallAdded',lambda bad=bad:model(bad,0xb8b8d8))
    for a,(z,h) in {**MEMBER,**old.PARENT_FUNCTIONS}.items():reject('completeFdes',lambda a=a,z=z:check_spans(elf,bounds-{(a,z)},rows,old,parent))
    for row in parent['normalParentCleanup']['calls']:
        site=row['site']+1;bad=old.Changed(elf,site,bytes([elf.read(site,1)[0]^1]));reject('fullParentReceiverCalls',lambda bad=bad:old.check_parent(bad,parent,instructions))
    for site in (0x4d9398,0x4d93a0,0x4d93a7,0x4da4f4,0x4da4fc,0x4d93b2,0x4d93ba,0x4d93c1):
        bad=old.Changed(elf,site,bytes([elf.read(site,1)[0]^1]));reject('callerOwnerAndBoundary',lambda bad=bad:check_callers(bad,old,c))
    for key,value in c.items():
        bad=copy.deepcopy(c);bad[key]=None if value is not None else 'unproved';reject('contractFields',lambda bad=bad:check_contract(bad))
    return counts

def main():
    parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('--elf',required=True,type=Path);parser.add_argument('--write-summary',action='store_true');args=parser.parse_args()
    old=load();elf=old.load_reader()(args.elf);parent=json.loads((ROOT/old.PARENT).read_text());bounds=old.read_fdes(args.elf)
    c=json.loads((ROOT/DOC/'contract.json').read_text());rows=json.loads((ROOT/DOC/'function-spans.json').read_text())
    instructions,ctor,cleanup=verify(elf,old,parent,bounds,rows,c);bad=negatives(elf,old,parent,bounds,rows,c,instructions)
    summary=dict(status='PASS',elfSha256=old.PIN,memberFdes=2,memberBytes=54,parentSupportFdes=5,normalParentInstructions=264,normalParentCalls=52,normalParentJumps=42,constructor=ctor,cleanup=cleanup,representedBytes=13,unknownPlacementBytes=3,negativeGroups=bad,negativeTests=sum(bad.values()),sharedProductionFilesChanged=0,managedImplementation=False,managedBuilds=0,inventoryReduction=0,next91168Followed=False)
    rendered=json.dumps(summary,indent=2)+'\n';path=ROOT/DOC/'verification-summary.json'
    if args.write_summary:path.write_text(rendered)
    else:require(path.read_text()==rendered,'reproduced source-only summary')
    print(rendered,end='')

EXPECTED = {'schemaVersion': 1,
 'authority': 'BOUNDED_STATIC_MEMBER_CONTRACT_ONLY',
 'elfSha256': 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf',
 'sourceEntry': 12105900,
 'sourceCleanupEntry': 12105944,
 'sourcePlayerOffset': 594264,
 'provedClassName': None,
 'provedMethodNames': None,
 'nativeSize': None,
 'representedExtent': 13,
 'placementDistance': 16,
 'unknownPlacementRanges': [[13, 16]],
 'constructorParentCall': {'site': 5084070,
                           'target': 12105900,
                           'thisOffset': 594264,
                           'secondArgument': 'same Player root'},
 'normalParentCleanupCall': {'site': 5088507, 'target': 12105944, 'thisOffset': 594264},
 'constructorCaller': {'start': 5084049,
                       'endExclusive': 5084075,
                       'bytes': 26,
                       'sha256': '33b5966b8b6df3482dd8556ab6c9ca2f0f1291eb4fc00d017ba0f20cecccb8ac',
                       'hex': '488b45e8488d9058110900488b45e84889c64889d7e801256b00'},
 'cleanupCaller': {'start': 5088494,
                   'endExclusive': 5088512,
                   'bytes': 18,
                   'sha256': '0630fb3f842a816231e2ecae0ff63926c0d7d904028669be72d8d894f475b233',
                   'hex': '488b45e84805581109004889c7e8d8136b00'},
 'constructorWrites': [{'site': 12105920,
                        'offset': 0,
                        'width': 8,
                        'kind': 'PlayerReference',
                        'value': 'actual second argument'},
                       {'site': 12105927, 'offset': 12, 'width': 1, 'kind': 'Scalar', 'value': 0},
                       {'site': 12105935, 'offset': 8, 'width': 4, 'kind': 'Scalar', 'value': 0}],
 'constructorReads': [],
 'constructorCalls': [],
 'constructorInstructions': 13,
 'cleanupReads': [],
 'cleanupWrites': [],
 'cleanupCalls': [],
 'cleanupInstructions': 5,
 'cleanupBranches': [],
 'nativeObjectBytesFabricated': False,
 'originalAllocationCalls': 0,
 'originalAllocationReleaseCalls': 0,
 'nextBoundary': {'site': 5084096,
                  'target': 12155036,
                  'thisOffset': 594280,
                  'secondArgument': 'same Player root',
                  'followed': False,
                  'caller': {'start': 5084075,
                             'endExclusive': 5084101,
                             'bytes': 26,
                             'sha256': 'a77e1794a35f1b5fd779f9c68b06e9920855982fa4ed84ad05447e2bc8371aab',
                             'hex': '488b45e8488d9068110900488b45e84889c64889d7e8d7e46b00'}},
 'ownership': {'referencedOwner': 'same actual enclosing Player object',
               'ownerPointerNumericBytes': 'Unknown',
               'referencedOwnerDereferenced': False,
               'referencedOwnerDisposedBySource': False,
               'sourceCleanup': 'complete empty callee, directly called by normal parent',
               'managedReferenceDrop': 'NEW future policy, not an original operation'},
 'implementationProposal': {'name': 'Recovered_PlayerChild91158<TOwner>',
                            'classNameIsRecoveredAlias': True,
                            'typedSameOwnerReferenceRequired': True,
                            'actualDwordAt08': 0,
                            'actualByteAt0c': 0,
                            'sourceWriteOrder': [0, 12, 8],
                            'perWriteKnownnessRequired': True,
                            'constructEntireOwnerSubobject5e9e48': False,
                            'reason': 'existing larger owner subobject would write six DWORDs, '
                                      'exceeding these proved three stores',
                            'sourceCleanupEntry': 12105944,
                            'sourceCleanupCallbackNeeded': False,
                            'managedFailureRollback': 'NEW and not native EH',
                            'sharedProductionChangesProposed': 0},
 'limits': {'managedImplementation': False,
            'managedBuilds': 0,
            'originalCodeExecuted': False,
            'worlddbUsed': False,
            'pausedColumn16Touched': False,
            'nativeEhClosed': False,
            'wholeParentTransitiveEffectsClosed': False,
            'next91168Followed': False,
            'fixed46Modified': False,
            'prior910d0CleanupKnowledge': 'Unknown',
            'inventoryAtFixed46And910d0Acceptance': 15,
            'inventoryAfter91130OwnedAcceptance': 14,
            'inventoryReductionFromThisStaticContract': 0}}
if __name__=="__main__":main()
