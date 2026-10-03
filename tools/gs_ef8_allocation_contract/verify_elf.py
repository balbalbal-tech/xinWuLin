#!/usr/bin/env python3
"""Conditional successful-empty local storage/lifetime contract; native allocation is never executed."""
import argparse,hashlib,importlib.util,json,os,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PATH_SHA='63e6cc8de3c1edfbf7c4ceb76ca0661a0527af506b46854870af068a67fae51d'; NATIVE_SHA='d69100950d8efa8e073473245d7cb90d1675f3f29a0a771f838782bce240d60f'; CACHE={}
BRANCHES={0x591c09:[False],0x4acc79:[True],0x593c6c:[True],0x593570:[True,False],0x593c0e:[True],0x5949ff:[False],0x591ff7:[False],0x592a9e:[True,False],0x593d9c:[True],0x593884:[True,False],0x59410a:[True],0x594a9a:[False],0x5922f1:[False],0x592f12:[True,False]}
NATIVE={0x1355000,0x13543c0}
PHASES={0x58af3f:'temporary12',0x58af5f:'held12',0x58af92:'destroy-temporary12',0x58af9e:'temporary20',0x58afbb:'held20',0x58afe2:'destroy-temporary20'}

def empty_layout(width,count=0):
    assert width in [12,20] and count==0,'contract only covers the two source empty fixtures'
    block=512//width;nodes=count//block+1;slots=max(8,nodes+2);first=(slots-nodes)//2;nodebytes=block*width
    assert (nodes,slots,first)==(1,8,3)
    # Source iterator differences use signed shifts and the low 64 bits of reciprocal multiplication.
    mask=(1<<64)-1;inverse=0xaaaaaaaaaaaaaaab if width==12 else 0xcccccccccccccccd
    span_elements=((nodebytes>>2)*inverse)&mask
    distance=((-block)+0+span_elements)&mask
    assert span_elements==block and distance==0,'source empty copy-count arithmetic'
    return dict(elementWidth=width,elementsPerNode=block,nodeSlots=nodes,mapEntries=slots,mapRequestedBytes=slots*8,nodeRequestedBytes=nodebytes,
      locallyWrittenMapSlots=[first],locallyUnwrittenMapSlots=[i for i in range(slots) if i!=first],nodeBytesLocallyInitialized=0,
      iteratorLocalOffsets={'current':0,'first':8,'last':16,'mapPosition':24},startAt=16,finishAt=48,
      iteratorFacts={'current':['node',0],'first':['node',0],'last':['node',nodebytes],'mapPosition':['map',first*8]},
      sourceEmptyCopyCount=distance,nativeAllocatorMayWriteUnspecifiedBytes=True)

def verify_catalog(e,elf,functions):
    decisions={}
    for entry,f in functions.items():
        path=f['path'];assert path and path[0][0]==entry and path[-1][2]=='ret','local path boundary'
        key=(str(elf),entry)
        if key not in CACHE:
            end=max(pc+len(bytes.fromhex(h)) for pc,h,_ in path);text=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel',f'--start-address={entry}',f'--stop-address={end}',str(elf)],text=True);decoded={}
            for line in text.splitlines():
                m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2} )+)\s*([^ ].*)?',line)
                if m and m[3]:decoded[int(m[1],16)]=(bytes.fromhex(m[2]).hex(),m[3].split('#')[0].strip())
            CACHE[key]=decoded
        pc=entry;visits={};calls=[]
        for site,h,op in path:
            b=bytes.fromhex(h);assert pc==site and e.read(site,len(b))==b,'local bytes/PC';assert CACHE[key].get(site)==(h,op),'decoded operands'
            assert '[rip' not in op and 'fs:' not in op,'local graph unexpectedly reads global/TLS state'
            mn=op.split()[0];nextpc=site+len(b)
            if mn=='call':
                assert b[0]==0xe8 and len(b)==5,'indirect local call';target=site+5+struct.unpack('<i',b[1:])[0];assert target in functions or target in NATIVE,'unclosed local callee';calls.append([site,target])
            if mn=='jmp':nextpc=int(op.split()[1],16)
            elif mn.startswith('j'):
                n=visits.get(site,0);visits[site]=n+1;assert site in BRANCHES and n<len(BRANCHES[site]),'unproved local conditional'
                if BRANCHES[site][n]:nextpc=int(op.split()[1],16)
                decisions[site]=BRANCHES[site]
            pc=nextpc
        assert calls==f['calls'],'local call inventory'
        assert all(visits.get(site)==len(values) for site,values in BRANCHES.items() if site in visits),'branch occurrence count'
    assert decisions==BRANCHES,'all 14 branch sites accounted'

def lifetime_events(functions):
    events=[];invocations=[]
    roles={0x593c3a:('allocate','map'),0x593bdc:('allocate','node'),0x593d6a:('allocate','map'),0x5940d8:('allocate','node'),0x593bba:('release','node'),0x593610:('release','map'),0x593db6:('release','node'),0x5939b4:('release','map')}
    def walk(entry,phase=None,ancestors=()):
        assert entry not in ancestors,'unexpected local recursive edge';invocations.append(entry)
        for site,target in functions[entry]['calls']:
            p=PHASES.get(site,phase)
            if target in NATIVE:
                action,kind=roles[entry];assert p is not None
                width=12 if p.endswith('12') else 20;layout=empty_layout(width)
                events.append(dict(phase=p,action=action,resourceKind=kind,sourceSite=site,sourceBoundary=target,requestedBytes=layout['mapRequestedBytes' if kind=='map' else 'nodeRequestedBytes']))
            else:walk(target,p,ancestors+(entry,))
    walk(0x58af20)
    assert len(invocations)==241 and set(invocations)==set(functions),'expanded local closure'
    assert [(x['action'],x['resourceKind']) for x in events]==[('allocate','map'),('allocate','node'),('allocate','map'),('allocate','node'),('release','node'),('release','map')]*2,'normal lifetime order'
    return events

def build(elf,reader_path):
    spec=importlib.util.spec_from_file_location('allocation_contract_reader',reader_path);v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v);assert v.PIN==PIN;e=v.Elf(elf)
    ev=ROOT/'docs/gs-foundation/ef8-allocation-contract/evidence';raw=(ev/'successful-empty-paths.json').read_bytes();assert hashlib.sha256(raw).hexdigest()==PATH_SHA,'local catalog pin';data=json.loads(raw)
    assert not data['blocked'];functions={x['entry']:x for x in data['functions']};assert len(functions)==123,'local entry count';assert {int(k):v for k,v in data['branchDecisions'].items()}==BRANCHES,'chosen decision manifest'
    verify_catalog(e,elf,functions);events=lifetime_events(functions)
    assert len({site for f in functions.values() for site,_ in f['calls']})==188,'unique local call sites'
    raw=(ev/'native-runtime-boundaries.json').read_bytes();assert hashlib.sha256(raw).hexdigest()==NATIVE_SHA,'native catalog pin';native=json.loads(raw)
    for x in native['spans']:
        code=e.read(x['start'],x['endExclusive']-x['start']);assert code.hex()==x['bytes'] and hashlib.sha256(code).hexdigest()==x['sha256'],'native boundary bytes'
    assert native['aliases']==[x for x in e.symbols if x['address'] in NATIVE and x['symbol']],'native alias metadata'
    for name,address,size in [('_Znam',0x1355000,217),('_Znwm',0x1355000,217),('_ZdaPv',0x13543c0,312),('_ZdlPv',0x13543c0,312),('free',0x13543c0,312)]:
        x=e.named(name);assert (x['address'],x['size'])==(address,size),'allocator alias'
    # Non-secret code operands. Global/TLS contents and callback identities are never read.
    checks={0x1355000:'488b0579f9bc00',0x1355017:'644c8b00',0x13543c0:'488b05b9946903',0x13543f0:'64488b4008',
      0x1354f9b:'4889442408',0x1354fa5:'488b442408',0x133a85a:'ba07000000',0x133a882:'41ff1424',0x133a2e6:'ff5500',
      0x591fa7:'be00000000',0x5922a1:'be00000000',0x58af4b:'488d90c0000000',0x58afaa:'488d9010010000',
      0x59355b:'488902',0x59355e:'488345e808',0x59386f:'488902',0x593872:'488345e808',
      0x592a8c:'488345f808',0x592f00:'488345f808',
      0x592716:'48b8abaaaaaaaaaaaaaa',0x593153:'48b8cdcccccccccccccc',0x594beb:'48b8abaaaaaaaaaaaaaa',0x594d71:'48b8cdcccccccccccccc',
      0x5928b3:'bf0c000000',0x592d25:'bf14000000',0x592923:'488902',0x592d95:'488902',
      0x5929cf:'488d5010',0x5929ee:'4883c030',0x592a09:'48895010',0x592a4b:'48895030',
      0x592e41:'488d5010',0x592e60:'4883c030',0x592e7b:'48895010',0x592ebe:'48895030',
      0x5933e1:'48895018',0x5933f0:'48895008',0x593419:'48895010',0x5938e7:'48895018',0x5938f6:'48895008',0x593920:'48895010',
      0x5949f5:'48837de800',0x594a90:'48837de800',0x58afee:'48c780a800000000000000',0x58b000:'48c780b000000000000000'}
    for a,h in checks.items():assert e.read(a,len(bytes.fromhex(h)))==bytes.fromhex(h),f'contract operand {a:x}'
    # Complete native-independent no-op range destructors reached by both normal temporary destructors.
    for entry in [0x592132,0x59242c]:
        assert not functions[entry]['calls'];assert all('[' not in op or '[rbp-' in op for _,_,op in functions[entry]['path']),'range destructor has unexpected object effect'
    return json.dumps({'schemaVersion':1,'elfSha256':PIN,'authority':'CONDITIONAL_SUCCESSFUL_EMPTY_LOCAL_CONTRACT_WITH_EXPLICIT_NATIVE_RUNTIME_BOUNDARY',
      'scope':{'localFunctions':123,'uniqueLocalCallSites':188,'expandedLocalInvocations':241,'distinctBranchSites':14,'nativeBoundaries':[0x1355000,0x13543c0],'emptyOnly':True,'genericAllInputEquivalence':False,'automaticGeneralDataflowEquivalenceClaimed':False},
      'requiredAssumptions':['each successful allocation returns an adequately sized, distinct live region','native allocation/release completes normally','native hooks do not interfere with caller-visible local regions or control flow during the chosen normal path','source count is exactly zero and element width is the source 12 or 20'],
      'nativeRuntime':{'definedInGivenElf':True,'newAliases':['_Znam','_Znwm'],'deleteAliases':[x['symbol'] for x in native['aliases'] if x['address']==0x13543c0],
       'observedBookkeeping':'TCMalloc-linked size-class/thread-cache/free-list and accounting state; not reimplemented','globalAllocatorHookAddresses':[0x1f24980,0x49ed880],'globalContentsRead':False,'hookIdentityResolved':False,'gsSpecificHookProven':False,
       'allocationHook':{'dispatch':0x133a830,'indirectCall':0x133a882,'arguments':['returned allocation pointer','requested byte count'],'normalReturnValue':'ignored; allocated pointer saved/restored around dispatch','canHaveSideEffects':True},
       'deletionHook':{'dispatch':0x133a270,'indirectCall':0x133a2e6,'arguments':['pointer before release'],'normalReturnValue':'ignored; release pointer retained','canHaveSideEffects':True},'lowerAllocatorInternalsReconstructed':False},
      'branchFacts':{'sizeHelper':'12 and 20 are unsigned <=511','maxMap':'8 >= (1+2)','allocationBounds':'8 map entries and 42/25 node elements are within their source max_size constants','nodeAllocationLoops':'range map+24 to map+32, increment8: one iteration','copyLoops':'the same-node start/finish relation gives signed distance0','temporaryDestructorMapCheck':'successful allocation postcondition supplies nonnull map','nodeReleaseLoops':'start.mapPosition=map+24 and finish.mapPosition+8=map+32: one iteration'},
      'layouts':[empty_layout(12),empty_layout(20)],'lifetimeEvents':events,
      'heldState':{'firstHeaderOffset':0xc0,'secondHeaderOffset':0x110,'headerExtent':0x50,'boundedChildPrefix':0x160,'nativeSizeofClaimed':False,'finalDirectRootStores':[{'offset':0xa8,'width':8,'value':0},{'offset':0xb0,'width':8,'value':0}],
       'unwrittenRootOffsetsWithinPrefix':list(range(0xa8))+list(range(0xb8,0xc0)),'remainingLiveAllocationKinds':['held12.map','held12.node','held20.map','held20.node'],'fullNpcPreservationProved':False},
      'copyProof':{'width12Chain':[0x591d5c,0x592148,0x592beb,0x5936da,0x593cd3,0x59416e,0x594446,0x5947a3,0x59498c],
       'width20Chain':[0x591e30,0x592442,0x59305f,0x593a7e,0x593e25,0x59428c,0x59457e,0x59488b,0x594a22],
       'distanceHelpers':[0x594b88,0x594d0e],'emptyDistance':0,'copyLoopConditions':[0x5949ff,0x594a9a],'elementBodyReached':False,'heldCopyAllocatesSeparateStorage':True},
      'managedAdapterRequirements':['explicitly NEW allocator/lifetime representation; never claim native hooks or cache bookkeeping ran','owned map and node regions, separate for temporary and held copy','slot3 known node identity; seven map slots and all node payload bytes remain logically unknown','source four-field iterator relations and exact requested byte sizes','normal temporary node release before its map; retain held regions','typed resource identity/liveness instead of fabricated native addresses','bounded fresh-only allocation and failure-before-publication behavior documented NEW; no arbitrary nonempty copy or source unwind claim'],
      'boundaries':{'nativeRuntimeExecuted':False,'nativeHookSuccessFabricated':False,'nativeAllocatorEquivalence':False,'managedStorageAdapterImplementedHere':False,'fullNpcComplete':False,'poolReady':False,'worlddbOrCredentialsRead':False}},indent=2)+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    out=build(a.elf,a.network_verifier);p=ROOT/'docs/gs-foundation/ef8-allocation-contract/evidence/allocation-contract.json'
    if a.write:p.write_text(out)
    else:assert p.read_text()==out,'contract mismatch'
    print('PASS 123 conditional local paths, 14 branch sites, 12 allocation/release boundaries; native callbacks remain unexecuted')
if __name__=='__main__':main()
