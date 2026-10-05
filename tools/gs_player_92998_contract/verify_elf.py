#!/usr/bin/env python3
"""Finite shared-helper constructor/resetting-cleanup proof. Never executes original code."""
import argparse,copy,hashlib,importlib.util,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
DOC='docs/gs-foundation/player-92998-contract/evidence'
def require(ok,message):
    if not ok:raise ValueError(message)
def sha(b):return hashlib.sha256(b).hexdigest()
def load():
    require(json.loads((ROOT/DOC/'dependency-pins.json').read_text())==DEPENDENCIES,'fixed accepted dependencies')
    for p,h in DEPENDENCIES.items():require(sha((ROOT/p).read_bytes())==h,'exact accepted dependency '+p)
    s=importlib.util.spec_from_file_location('accepted_parent',ROOT/'tools/gs_player_91130_contract/verify_elf.py');m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m

def contract(c):require(c==EXPECTED,'exact raw scalar contract and Unknown/NEW boundaries')

def spans(e,bounds,rows,old,parent):
    require(len(rows)==3,'two wrappers plus their shared helper FDE')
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
    for row,site,target,offset in [(c['constructorCaller'],0x4d93e4,0xc8784e,0x92998),(c['cleanupCaller'],0x4da462,0xc87868,0x92998),(c['nextBoundary']['caller'],0x4d93f6,0xcb4d98,0x929b0)]:
        raw=e.read(row['start'],row['bytes']);require(sha(raw)==row['sha256'] and raw.hex()==row['hex'] and row['endExclusive']==row['start']+row['bytes'],'complete original caller bytes');old.check_receiver(e,site,target,offset)

def check_memset(e,c):
    m=c['memsetImport'];raw=e.read(m['plt'],6)
    require(raw.hex()==m['pltHex'] and raw[:2]==bytes.fromhex('ff25'),'complete import PLT operand')
    got=m['plt']+6+int.from_bytes(raw[2:6],'little',signed=True)
    require(got==m['got'] and e.relocations.get(got)==m['binding'],'exact named memset JUMP_SLOT binding')

class Model:
    """Finite register/receiver model. A memset event models only its whole-call effect.
    The Python byte assignment computes the result, not libc write order or atomicity.
    """
    def __init__(self,e,initial,known=None):
        require(len(initial)==16,'represented input buffer only');self.e=e;self.memory=list(initial);self.known=set() if known is None else set(known);self.written=set();self.events=[];self.calls=[];self.sites=[];self.snapshots=[]
    def wrote(self,event,data):
        off,width=event['offset'],event['width'];require(0<=off and off+width<=16 and len(data)==width,'effect stays within real represented extent')
        self.memory[off:off+width]=data;self.known.update(range(off,off+width));self.written.update(range(off,off+width));self.events.append(event)
        self.snapshots.append(dict(afterEffect=len(self.events),currentBytes=list(self.memory),currentKnownOffsets=sorted(self.known),writtenOffsetsThisInvocation=sorted(self.written)))
    def run(self,entry,receiver=('Member',0),depth=0):
        require(entry in FUNCTIONS and depth<2 and receiver==('Member',0),'finite exact same-member helper closure')
        reg={'rax':None,'rdi':receiver,'rsi':None,'rdx':None};stack={};site=entry;end=FUNCTIONS[entry][0]
        while site<end:
            self.sites.append(site);b=self.e.read(site,min(15,end-site));n=0
            if b[0] in (0x55,0xc9,0x90):n=1
            elif b[:3]==bytes.fromhex('4889e5'):n=3
            elif b[:3]==bytes.fromhex('4883ec'):require(b[3]==16,'local frame');n=4
            elif b[:3]==bytes.fromhex('48897d'):stack[int.from_bytes(b[3:4],'little',signed=True)]=reg['rdi'];n=4
            elif b[:3]==bytes.fromhex('488b45'):
                key=int.from_bytes(b[3:4],'little',signed=True);require(key in stack,'actual saved receiver load');reg['rax']=stack[key];n=4
            elif b[:2]==bytes.fromhex('c700'):
                require(reg['rax']==('Member',0) and len(b)>=6,'actual DWORD receiver');value=int.from_bytes(b[2:6],'little');self.wrote(dict(site=site,offset=0,width=4,kind='DwordStore',bits=value),list(b[2:6]));n=6
            elif b[:3]==bytes.fromhex('4883c0'):
                require(isinstance(reg['rax'],tuple) and reg['rax'][0]=='Member','actual member-relative address');reg['rax']=('Member',reg['rax'][1]+int.from_bytes(b[3:4],'little',signed=True));n=4
            elif b[0] in (0xba,0xbe):reg['rdx' if b[0]==0xba else 'rsi']=int.from_bytes(b[1:5],'little');n=5
            elif b[:3]==bytes.fromhex('4889c7'):reg['rdi']=reg['rax'];n=3
            elif b[0]==0xe8:
                target=site+5+int.from_bytes(b[1:5],'little',signed=True)
                if target==0xc8781c:
                    require(entry in (0xc8784e,0xc87868) and reg['rdi']==('Member',0),'wrapper passes same actual member')
                    self.calls.append(dict(site=site,target=target,thisOffset=0));self.run(target,reg['rdi'],depth+1)
                elif target==0x44b268:
                    require(entry==0xc8781c and reg['rdi']==('Member',4) and reg['rsi']==0 and reg['rdx']==12,'exact memset member+4/0/12 arguments')
                    check_memset(self.e,EXPECTED);self.calls.append(dict(site=site,target=target,destinationOffset=4,value=0,length=12))
                    self.wrote(dict(site=site,offset=4,width=12,kind='Memset',byteValue=0),[0]*12)
                else:raise ValueError('call outside finite helper/memset closure '+hex(target))
                reg.update(rax=None,rdi=None,rsi=None,rdx=None);n=5
            elif b[0]==0xc3:require(site+1==end,'complete final return');return
            else:raise ValueError('unsupported finite instruction '+hex(site))
            require(n>0 and site+n<=end,'complete instruction in FDE');site+=n
        raise ValueError('missing function return')

def check_model(e):
    results=[]
    for entry,wrapperSite in ((0xc8784e,0xc87861),(0xc87868,0xc8787b)):
        initial=[0xa5]*16 if entry==0xc8784e else [0x31+7*i for i in range(16)]
        initialKnown=[] if entry==0xc8784e else list(range(16));m=Model(e,initial,initialKnown);identity=id(m.memory);m.run(entry)
        require(m.events==EXPECTED['constructorWrites']==EXPECTED['cleanupWrites'],'both real ordered write effects')
        require(m.calls==[dict(site=wrapperSite,target=0xc8781c,thisOffset=0),dict(site=0xc87847,target=0x44b268,destinationOffset=4,value=0,length=12)],'exact wrapper/helper import sequence')
        require(m.memory==[1]+[0]*15 and m.known==set(range(16)) and id(m.memory)==identity,'same real buffer, full16 known bytes')
        require(m.snapshots[0]['currentBytes']==[1,0,0,0]+initial[4:] and m.snapshots[0]['writtenOffsetsThisInvocation']==list(range(4)) and m.snapshots[0]['currentKnownOffsets']==(list(range(4)) if entry==0xc8784e else list(range(16))),'first actual DWORD then remaining bytes still unchanged')
        require(len(m.sites)==23,'nine wrapper plus14 helper instructions')
        results.append(dict(entry=entry,initialBytes=initial,initialKnownOffsets=initialKnown,sourceReads=[],writes=m.events,calls=m.calls,wholeCallSnapshots=m.snapshots,finalBytes=m.memory))
    # Preserve construction history separately when the same storage is reset later.
    m=Model(e,[0xa5]*16);identity=id(m.memory);m.run(0xc8784e);constructorHistory=copy.deepcopy(m.events)
    m.memory[:]=[0x7e]*16;m.events=[];m.calls=[];m.snapshots=[];m.sites=[];m.written=set();m.run(0xc87868)
    require(id(m.memory)==identity and m.memory==[1]+[0]*15 and constructorHistory==EXPECTED['constructorWrites'],'same buffer cleanup resets dirty values without rewriting constructor history')
    # Prospective NEW rollback composition, not a claim about original EH: start
    # from the actually modeled constructor's first-store snapshot, then run the
    # complete proved normal cleanup on that same partial-state buffer.
    partial=results[0]['wholeCallSnapshots'][0];history=copy.deepcopy(EXPECTED['constructorWrites'][:1])
    m=Model(e,partial['currentBytes'],partial['currentKnownOffsets']);identity=id(m.memory);m.run(0xc87868)
    require(id(m.memory)==identity and history==EXPECTED['constructorWrites'][:1] and m.memory==[1]+[0]*15 and m.known==set(range(16)),'partial construction history differs from cleanup-established current bytes/knowledge')
    results.append(dict(scenario='prospective NEW rollback, not original EH',constructorHistory=history,cleanupWrites=m.events,wholeCallSnapshots=m.snapshots,currentBytes=m.memory,currentKnownOffsets=sorted(m.known)))
    return results

def negatives(e,old,parent,bounds,rows,c,instructions):
    counts={}
    def reject(group,fn):
        try:fn()
        except ValueError:counts[group]=counts.get(group,0)+1;return
        raise AssertionError('bad evidence accepted: '+group)
    for a,(z,h) in FUNCTIONS.items():
        for site in range(a,z):
            bad=old.Changed(e,site,bytes([e.read(site,1)[0]^1]));reject('memberBytePins',lambda bad=bad:spans(bad,bounds,rows,old,parent))
        reject('completeMemberFdes',lambda a=a,z=z:spans(e,bounds-{(a,z)},rows,old,parent))
        for at,size in ((a,1),(a-1,z-a+1)):
            bad=old.Changed(e);bad.symbols.append(dict(address=at,size=size,symbol='InventedClass',symbolType=2));reject('falseMemberNames',lambda bad=bad:spans(bad,bounds,rows,old,parent))
    for site in (0xc8785d,0xc87862,0xc87877,0xc8787c,0xc8782e,0xc87839,0xc8783b,0xc87840,0xc87848):
        bad=old.Changed(e,site,bytes([e.read(site,1)[0]^1]));reject('actualHelperAndMemsetSemantics',lambda bad=bad:check_model(bad))
    for site in (0xc87861,0xc8787b):
        bad=old.Changed(e,site,b'\x90'*5);reject('missingConstructionOrCleanupEffects',lambda bad=bad:check_model(bad))
    for i in range(6):
        site=0x44b268+i;bad=old.Changed(e,site,bytes([e.read(site,1)[0]^1]));reject('memsetPltOperand',lambda bad=bad:check_memset(bad,c))
    for field in ('type','addend','symbol','address','size','symbolType'):
        bad=old.Changed(e);bad.relocations[0x1e8e7d8][field]='unproved';reject('memsetBinding',lambda bad=bad:check_memset(bad,c))
    for site in (0x4d93dd,0x4d93e5,0x4da45b,0x4da463,0x4d93ef,0x4d93f7):
        bad=old.Changed(e,site,bytes([e.read(site,1)[0]^1]));reject('actualMemberCallersAndBoundary',lambda bad=bad:callers(bad,old,c))
    for site in (0x4da45b,0x4da463):
        bad=old.Changed(e,site,bytes([e.read(site,1)[0]^1]));reject('fullParentActualReceiver',lambda bad=bad:old.check_parent(bad,parent,instructions))
    for key in ('sourceEntry','sourceCleanupEntry','sharedHelperEntry','originalFieldTypes','nativeSize','representedExtent','unknownPlacementRanges','constructorWrites','cleanupWrites','memsetImport','reuseAssessment','implementationProposal','limits'):
        bad=copy.deepcopy(c);bad[key]='unproved' if c[key] is None else None;reject('materialContractBoundaries',lambda bad=bad:contract(bad))
    return counts

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',required=True,type=Path);p.add_argument('--write-summary',action='store_true');a=p.parse_args()
    old=load();e=old.load_reader()(a.elf);bounds=old.read_fdes(a.elf);parent=json.loads((ROOT/old.PARENT).read_text());rows=json.loads((ROOT/DOC/'function-spans.json').read_text());c=json.loads((ROOT/DOC/'contract.json').read_text())
    contract(c);instructions=spans(e,bounds,rows,old,parent);callers(e,old,c);check_memset(e,c);calls=old.check_parent(e,parent,instructions);old.check_role(e)
    require([row for row in calls if row[2]==0x92998]==[(0x4da462,0xc87868,0x92998)],'unique normal +92998 actual receiver')
    cases=check_model(e);bad=negatives(e,old,parent,bounds,rows,c,instructions)
    result=dict(status='PASS',elfSha256=old.PIN,memberFdes=3,memberBytes=102,memberInstructionCounts=[len(r['instructions']) for r in rows],parentSupportFdes=5,completeParentCleanupInstructions=714,normalParentInstructions=264,normalParentCalls=52,normalParentJumps=42,constructorAndDirtyCleanup=cases,representedExtent=16,unknownPlacementBytes=8,memsetMicroOrderClosed=False,memsetAtomicityClaimed=False,negativeGroups=bad,negativeTests=sum(bad.values()),sharedProductionChanges=0,managedImplementation=False,managedBuilds=0,inventoryReduction=0,prior910d0CleanupKnowledge='Unknown')
    rendered=json.dumps(result,indent=2)+'\n';path=ROOT/DOC/'verification-summary.json'
    if a.write_summary:path.write_text(rendered)
    else:require(path.read_text()==rendered,'reproduced finite static summary')
    print(rendered,end='')

DEPENDENCIES = {'tools/gs_network/verify_elf.py': 'd742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4',
 'tools/gs_player_91130_contract/verify_elf.py': 'c53072ca72a9d6c63d576d3cbaa20004da44d971458da0adceb9f4d8aa8b5820',
 'docs/gs-foundation/player-cohort-875a8/evidence/parent-cleanup-audit.json': '9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb'}
FUNCTIONS = {13137948: (13137998,
            'abe5d6562a2e211ce20c05508c91d7a31a5352e50f23f1f52519e0457e7d7ed6'),
 13137998: (13138024,
            'baf808daee93fc62507286adf7e4010944dab5ec3837504170decd9a37467349'),
 13138024: (13138050,
            '10ec7288fef79dd129844e1e8c9da56afd035d10495c3e13eab2ec9764a8b3b0')}
EXPECTED = {'schemaVersion': 1,
 'authority': 'FINITE_STATIC_MEMBER_CONSTRUCTOR_AND_RESETTING_CLEANUP',
 'elfSha256': 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf',
 'sourceEntry': 13137998,
 'sourceCleanupEntry': 13138024,
 'sharedHelperEntry': 13137948,
 'sourcePlayerOffset': 600472,
 'provedClassName': None,
 'provedMethodNames': None,
 'originalFieldTypes': None,
 'nativeSize': None,
 'representedExtent': 16,
 'placementDistance': 24,
 'unknownPlacementRanges': [[16, 24]],
 'constructorCaller': {'start': 5084119,
                       'endExclusive': 5084137,
                       'bytes': 18,
                       'sha256': 'eb5eb0221bc226467f8f39419e976ef73c30e95d9bf26e523947f61526a46533',
                       'hex': '488b45e84805982909004889c7e865e47a00'},
 'constructorParentCall': {'site': 5084132,
                           'target': 13137998,
                           'thisOffset': 600472},
 'cleanupCaller': {'start': 5088341,
                   'endExclusive': 5088359,
                   'bytes': 18,
                   'sha256': '8624f8ed00a74704fe1b1184d61b508429531d8de3ff89098f630a5f2820e9e0',
                   'hex': '488b45e84805982909004889c7e801d47a00'},
 'normalParentCleanupCall': {'site': 5088354,
                             'target': 13138024,
                             'thisOffset': 600472},
 'constructorHelperCall': {'site': 13138017,
                           'target': 13137948,
                           'receiver': 'same actual member'},
 'cleanupHelperCall': {'site': 13138043,
                       'target': 13137948,
                       'receiver': 'same actual member'},
 'constructorWrites': [{'site': 13137964,
                        'offset': 0,
                        'width': 4,
                        'kind': 'DwordStore',
                        'bits': 1},
                       {'site': 13137991,
                        'offset': 4,
                        'width': 12,
                        'kind': 'Memset',
                        'byteValue': 0}],
 'cleanupWrites': [{'site': 13137964,
                    'offset': 0,
                    'width': 4,
                    'kind': 'DwordStore',
                    'bits': 1},
                   {'site': 13137991,
                    'offset': 4,
                    'width': 12,
                    'kind': 'Memset',
                    'byteValue': 0}],
 'objectReads': [],
 'globalsReadOrWritten': [],
 'allocationOrFreeCalls': [],
 'memsetImport': {'callSite': 13137991,
                  'plt': 4502120,
                  'pltHex': 'ff256a35a401',
                  'got': 32040920,
                  'binding': {'type': 7,
                              'addend': 0,
                              'symbol': 'memset',
                              'address': 0,
                              'size': 0,
                              'symbolType': 2},
                  'destinationOffset': 4,
                  'value': 0,
                  'length': 12,
                  'adapterBoundary': 'one whole named memset call with proved '
                                     'destination/value/length',
                  'nativeMicroWriteOrderClosed': False,
                  'atomicityClaimed': False},
 'nextBoundary': {'site': 5084150,
                  'target': 13323672,
                  'thisOffset': 600496,
                  'followed': False,
                  'caller': {'start': 5084137,
                             'endExclusive': 5084155,
                             'bytes': 18,
                             'sha256': '466bce5b69f2e3f2a1a834469d533cc2f6134ed86a311b237b05cd4ab68bf117',
                             'hex': '488b45e84805b02909004889c7e89db97d00'}},
 'cleanupEffect': 'same first DWORD=1 then actual zero clear of bytes4..15; it '
                  'does not preserve dirty field contents',
 'reuseAssessment': {'equivalentAcceptedScalarMember': False,
                     'previous92980Differs': 'constructor0/0/ffffffff and '
                                             'empty cleanup cannot substitute '
                                             'for1+12-byte clear on both paths',
                     'supportedReuse': 'same helper c8781c is actually shared '
                                       'by this constructor and cleanup',
                     'sourceCleanupEntryMustRemainDistinct': True,
                     'actualSameReceiverRequired': True,
                     'managedClearPrimitive': 'reuse the accepted bounded '
                                              'Array.Clear/memset '
                                              'representation idiom without '
                                              'modifying old leaf code'},
 'implementationProposal': {'alias': 'Recovered_PlayerChild92998',
                            'representation': 'one actual owned16-byte buffer '
                                              'or equivalent contiguous held '
                                              'storage; no gap allocation',
                            'rootOrGlobalContext': False,
                            'sharedProductionChanges': 0,
                            'sourceWriteKnownness': 'track actual DWORD write '
                                                    'then actual12-byte clear '
                                                    'on each path',
                            'rollback': 'explicit NEW policy; original cleanup '
                                        'may overwrite partial construction '
                                        'bytes',
                            'failureRetention': 'same actual member and '
                                                'buffer; retain immutable '
                                                'constructor trace separately '
                                                'from current cleanup-written '
                                                'bytes',
                            'newManagedRelease': 'drop only after completed '
                                                 'resetting source cleanup; '
                                                 'never label drop as native '
                                                 'free',
                            'nativeEhClosed': False,
                            'historyAndKnownness': 'constructor history is '
                                                   'immutable; current '
                                                   'knownness accumulates '
                                                   'actual writes by '
                                                   'construction and cleanup '
                                                   'without erasing prior '
                                                   'knowledge'},
 'minimalVerificationProposal': {'constructorPoisonedTwoWritePrefix': True,
                                 'cleanupDirtyBufferTwoWritePrefix': True,
                                 'exactMemsetReceiverValueLength': True,
                                 'constructorAndCleanupSameActualBuffer': True,
                                 'partialCleanupRetryDoesNotPretendEarlierBytesPersist': True,
                                 'copiedConstructionHistoryVsCurrentBytes': True,
                                 'unknownGapAndType': True,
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
            'prior910d0CleanupKnowledge': 'Unknown',
            'independentUnresolvedBeforeAcceptance': 11,
            'inventoryReduction': 0},
 'confirmedPublishedBaseline': '4984c4ad8f20ce305e5ec2670f8be441b0f3289a'}
if __name__=="__main__":main()
