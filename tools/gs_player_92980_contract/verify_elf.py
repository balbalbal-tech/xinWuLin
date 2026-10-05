#!/usr/bin/env python3
"""Read-only finite proof for the two scalar-member FDEs. Never executes original code."""
import argparse,copy,hashlib,importlib.util,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
DOC='docs/gs-foundation/player-92980-contract/evidence'
def require(ok,message):
    if not ok:raise ValueError(message)
def sha(b):return hashlib.sha256(b).hexdigest()
def load():
    require(json.loads((ROOT/DOC/'dependency-pins.json').read_text())==DEPENDENCIES,'fixed accepted dependencies')
    for p,h in DEPENDENCIES.items():require(sha((ROOT/p).read_bytes())==h,'exact accepted dependency '+p)
    s=importlib.util.spec_from_file_location('accepted_parent',ROOT/'tools/gs_player_91130_contract/verify_elf.py');m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m

def contract(c):require(c==EXPECTED,'exact raw scalar contract and Unknown/NEW boundaries')

def spans(e,bounds,rows,old,parent):
    require(len(rows)==2,'only two member FDEs')
    for row,(a,(z,h)) in zip(rows,FUNCTIONS.items()):
        require((row['start'],row['endExclusive'],row['bytes'],row['sha256'])==(a,z,z-a,h),'full member identity')
        require((a,z) in bounds,'complete source FDE')
        raw=e.read(a,z-a);require(sha(raw)==h and raw.hex()==row['hex'],'complete source byte span')
        require(row['exactSymbols']==[] and not [s for s in e.symbols if s['address']==a],'no exact method/class name')
        require(row['containingSymbols']==[] and not [s for s in e.symbols if s['size'] and s['address']<=a<s['address']+s['size']],'no containing source symbol')
        cursor=a
        for i in row['instructions']:
            b=bytes.fromhex(i['hex']);require(i['site']==cursor and b and e.read(cursor,len(b))==b,'complete member instruction coverage');cursor+=len(b)
        require(cursor==z,'member instructions end at FDE boundary')
    instructions={}
    for a,(z,h) in old.PARENT_FUNCTIONS.items():
        require((a,z) in bounds and sha(e.read(a,z-a))==h,'unchanged complete accepted parent FDE')
        row=next(r for r in parent['functions'] if r['start']==a);require(row['endExclusive']==z and row['sha256']==h,'accepted parent identity');cursor=a
        for i in row['instructions']:
            b=bytes.fromhex(i['hex']);require(i['site']==cursor and b and e.read(cursor,len(b))==b,'all accepted parent instruction bytes');instructions[cursor]=len(b);cursor+=len(b)
        require(cursor==z,'complete parent FDE end')
    require(sum(0x4da29c<=s<0x4dacd6 for s in instructions)==714,'full parent cleanup FDE')
    return instructions

def callers(e,old,c):
    for row,site,target,offset in [(c['constructorCaller'],0x4d93d2,0xc71398,0x92980),(c['cleanupCaller'],0x4da495,0xc713c2,0x92980),(c['nextBoundary']['caller'],0x4d93e4,0xc8784e,0x92998)]:
        raw=e.read(row['start'],row['bytes']);require(sha(raw)==row['sha256'] and raw.hex()==row['hex'] and row['endExclusive']==row['start']+row['bytes'],'complete original caller bytes');old.check_receiver(e,site,target,offset)

def model(e,entry):
    # Only original receiver-spill/load and DWORD-store instructions are admitted.
    # Locals are not object accesses. Source field types are not inferred from store width.
    site=entry;end=FUNCTIONS[entry][0];stack={};rax=None;writes=[];memory={};sites=[]
    while site<end:
        sites.append(site);b=e.read(site,min(15,end-site));n=0
        if b[0] in (0x55,0xc9):n=1
        elif b[:3]==bytes.fromhex('4889e5'):n=3
        elif b[:3]==bytes.fromhex('48897d'):stack[int.from_bytes(b[3:4],'little',signed=True)]='Member';n=4
        elif b[:3]==bytes.fromhex('488b45'):
            key=int.from_bytes(b[3:4],'little',signed=True);require(key in stack,'actual receiver spill loaded');rax=stack[key];n=4
        elif b[:2] in (bytes.fromhex('c700'),bytes.fromhex('c740')):
            require(rax=='Member','actual scalar store receiver')
            if b[1]==0:offset=0;n=6;raw=b[2:6]
            else:offset=int.from_bytes(b[2:3],'little',signed=True);n=7;raw=b[3:7]
            require(len(raw)==4 and offset>=0 and offset+4<=12,'DWORD inside represented extent')
            value=int.from_bytes(raw,'little');writes.append(dict(site=site,offset=offset,width=4,bits=value))
            for i,v in enumerate(raw):memory[offset+i]=v
        elif b[0]==0xc3:require(site+1==end,'complete source return');site+=1;break
        else:raise ValueError('instruction outside bounded scalar/empty closure at '+hex(site))
        require(n>0 and site+n<=end,'complete source instruction');site+=n
    require(site==end,'entire source FDE modeled')
    if entry==0xc71398:
        require(writes==EXPECTED['constructorWrites'] and len(sites)==11,'three exact ordered DWORD effects')
        require(memory=={i:0 if i<8 else 255 for i in range(12)},'12 known bytes and exact all-one sentinel')
    else:require(writes==[] and memory=={} and len(sites)==5,'complete empty cleanup without object access')
    return dict(instructions=len(sites),reads=[],writes=writes,calls=[],branches=[],knownBytes=[memory[i] for i in sorted(memory)])

def negatives(e,old,parent,bounds,rows,c,instructions):
    counts={}
    def reject(group,fn):
        try:fn()
        except ValueError:counts[group]=counts.get(group,0)+1;return
        raise AssertionError('bad evidence accepted: '+group)
    for a,(z,h) in FUNCTIONS.items():
        for site in range(a,z):
            bad=old.Changed(e,site,bytes([e.read(site,1)[0]^1]));reject('memberBytePins',lambda bad=bad:spans(bad,bounds,rows,old,parent))
        reject('memberFdeBoundaries',lambda a=a,z=z:spans(e,bounds-{(a,z)},rows,old,parent))
        for at,size in ((a,1),(a-1,z-a+1)):
            bad=old.Changed(e);bad.symbols.append(dict(address=at,size=size,symbol='InventedClass',symbolType=2));reject('falseMemberNames',lambda bad=bad:spans(bad,bounds,rows,old,parent))
    for site in (0xc713a3,0xc713a6,0xc713b0,0xc713b1,0xc713bb,0xc713bc):
        bad=old.Changed(e,site,bytes([e.read(site,1)[0]^1]));reject('scalarSemanticsWithoutSpanPin',lambda bad=bad:model(bad,0xc71398))
    bad=old.Changed(e,0xc713ae,e.read(0xc713b9,7));bad.patch.update({0xc713b9+i:b for i,b in enumerate(e.read(0xc713ae,7))});reject('writeOrderSameFinalBytes',lambda:model(bad,0xc71398))
    bad=old.Changed(e,0xc713c6,bytes.fromhex('48890790'));reject('nonemptyCleanupRejected',lambda:model(bad,0xc713c2))
    for site in (0x4d93cb,0x4d93d3,0x4da48e,0x4da496,0x4d93dd,0x4d93e5):
        bad=old.Changed(e,site,bytes([e.read(site,1)[0]^1]));reject('actualMemberCallersAndNextBoundary',lambda bad=bad:callers(bad,old,c))
    # The unchanged full parent proof is reused; only this receiver's target and offset
    # are newly challenged rather than rerunning every historical call mutation.
    for site in (0x4da48e,0x4da496):
        bad=old.Changed(e,site,bytes([e.read(site,1)[0]^1]));reject('completeParentActualReceiver',lambda bad=bad:old.check_parent(bad,parent,instructions))
    for key in ('sourceEntry','sourceCleanupEntry','originalFieldTypes','nativeSize','representedExtent','unknownPlacementRanges','constructorWrites','globalsReadOrWritten','implementationProposal','limits'):
        bad=copy.deepcopy(c);bad[key]='unproved' if c[key] is None else None;reject('newContractRisks',lambda bad=bad:contract(bad))
    return counts

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',required=True,type=Path);p.add_argument('--write-summary',action='store_true');a=p.parse_args()
    old=load();e=old.load_reader()(a.elf);bounds=old.read_fdes(a.elf);parent=json.loads((ROOT/old.PARENT).read_text());rows=json.loads((ROOT/DOC/'function-spans.json').read_text());c=json.loads((ROOT/DOC/'contract.json').read_text())
    contract(c);instructions=spans(e,bounds,rows,old,parent);callers(e,old,c);calls=old.check_parent(e,parent,instructions);old.check_role(e)
    require([row for row in calls if row[2]==0x92980]==[(0x4da495,0xc713c2,0x92980)],'unique normal actual +92980 receiver')
    ctor=model(e,0xc71398);cleanup=model(e,0xc713c2);bad=negatives(e,old,parent,bounds,rows,c,instructions)
    report=dict(status='PASS',elfSha256=old.PIN,memberFdes=2,memberBytes=52,parentSupportFdes=5,completeParentCleanupInstructions=714,normalParentInstructions=264,normalParentCalls=52,normalParentJumps=42,constructor=ctor,cleanup=cleanup,representedExtent=12,unknownPlacementBytes=12,negativeGroups=bad,negativeTests=sum(bad.values()),sharedProductionChanges=0,managedImplementation=False,managedBuilds=0,newStartupContext=False,inventoryReduction=0,prior910d0CleanupKnowledge='Unknown')
    rendered=json.dumps(report,indent=2)+'\n';path=ROOT/DOC/'verification-summary.json'
    if a.write_summary:path.write_text(rendered)
    else:require(path.read_text()==rendered,'reproduced finite static summary')
    print(rendered,end='')

DEPENDENCIES = {'tools/gs_network/verify_elf.py': 'd742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4',
 'tools/gs_player_91130_contract/verify_elf.py': 'c53072ca72a9d6c63d576d3cbaa20004da44d971458da0adceb9f4d8aa8b5820',
 'docs/gs-foundation/player-cohort-875a8/evidence/parent-cleanup-audit.json': '9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb'}
FUNCTIONS = {13046680: (13046722,
            '9dc6ce24397e3527e2a3c9f7da5d738f800f81502742543536cc9a3594d5024a'),
 13046722: (13046732,
            '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e')}
EXPECTED = {'schemaVersion': 1,
 'authority': 'FINITE_STATIC_SCALAR_MEMBER_CONTRACT',
 'elfSha256': 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf',
 'sourceEntry': 13046680,
 'sourceCleanupEntry': 13046722,
 'sourcePlayerOffset': 600448,
 'provedClassName': None,
 'provedMethodNames': None,
 'originalFieldTypes': None,
 'nativeSize': None,
 'representedExtent': 12,
 'placementDistance': 24,
 'unknownPlacementRanges': [[12, 24]],
 'constructorCaller': {'start': 5084101,
                       'endExclusive': 5084119,
                       'bytes': 18,
                       'sha256': '324f9e54ef00d51a53461f5d6def6d0b0836880505a91d50b40673e739a01452',
                       'hex': '488b45e84805802909004889c7e8c17f7900'},
 'constructorParentCall': {'site': 5084114,
                           'target': 13046680,
                           'thisOffset': 600448,
                           'otherArguments': 'not established and not read by '
                                             'this constructor'},
 'cleanupCaller': {'start': 5088392,
                   'endExclusive': 5088410,
                   'bytes': 18,
                   'sha256': '9891d3cea407cef1f07b5dd7172a516dee769ab04d1d1a2af7328e6eef8b20cb',
                   'hex': '488b45e84805802909004889c7e8286f7900'},
 'normalParentCleanupCall': {'site': 5088405,
                             'target': 13046722,
                             'thisOffset': 600448},
 'constructorWrites': [{'site': 13046692, 'offset': 0, 'width': 4, 'bits': 0},
                       {'site': 13046702, 'offset': 4, 'width': 4, 'bits': 0},
                       {'site': 13046713,
                        'offset': 8,
                        'width': 4,
                        'bits': 4294967295}],
 'constructorReads': [],
 'constructorCalls': [],
 'constructorBranches': [],
 'cleanupReads': [],
 'cleanupWrites': [],
 'cleanupCalls': [],
 'cleanupBranches': [],
 'globalsReadOrWritten': [],
 'resourcesAllocatedOrFreed': [],
 'nextBoundary': {'site': 5084132,
                  'target': 13137998,
                  'thisOffset': 600472,
                  'followed': False,
                  'caller': {'start': 5084119,
                             'endExclusive': 5084137,
                             'bytes': 18,
                             'sha256': 'eb5eb0221bc226467f8f39419e976ef73c30e95d9bf26e523947f61526a46533',
                             'hex': '488b45e84805982909004889c7e865e47a00'}},
 'implementationProposal': {'alias': 'Recovered_PlayerChild92980',
                            'actualFields': 'three uint32 bit-pattern fields '
                                            'with separate write knownness',
                            'initialBits': [0, 0, 4294967295],
                            'signedProjection': 'optional unchecked projection '
                                                'of final DWORD yields -1, not '
                                                'proof of native int type',
                            'rootReferenceStored': False,
                            'newSharedGlobalsOrStartupContext': False,
                            'sourceCleanup': 'complete empty source function',
                            'newManagedRelease': 'lifetime/view invalidation '
                                                 'only; no original scalar '
                                                 'clearing or native free '
                                                 'inferred',
                            'constructorFailureRollback': 'explicit NEW policy '
                                                          'with same owner and '
                                                          'actual written '
                                                          'prefix retained '
                                                          'when cleanup fails',
                            'sharedProductionChanges': 0},
 'minimalVerificationProposal': {'actualPoisonedThreeWritePrefixes': True,
                                 'sourceOrderAndAllOnesSentinel': True,
                                 'unknownGapAndNativeNameSize': True,
                                 'cleanupPreservesMutatedActualFields': True,
                                 'sameOwnerFailureRetryAndCopiedViews': True,
                                 'managedMatrix': 'choose bounded actual '
                                                  'ownership/fault boundaries; '
                                                  'no copied historical matrix '
                                                  'or fixed mutant quota',
                                 'managedResultsClaimed': False},
 'limits': {'managedImplementation': False,
            'managedBuilds': 0,
            'originalExecution': False,
            'worlddbUsed': False,
            'pausedColumn16Touched': False,
            'stoppedLuaBranchTouched': False,
            'nextMemberFollowed': False,
            'newPrefixFactoryAdded': False,
            'defaultPrefixChanged': False,
            'nativeEhClosed': False,
            'prior910d0CleanupKnowledge': 'Unknown',
            'independentUnresolvedBeforeAcceptance': 12,
            'inventoryReduction': 0},
 'confirmedPublishedBaseline': '7f50106408000d6324d92df6ff7268ff60dbed25'}
if __name__=="__main__":main()
