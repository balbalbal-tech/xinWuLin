#!/usr/bin/env python3
"""Normal Core/Character constructor closure: static approved ELF reads only."""
import argparse,hashlib,importlib.util,json,os,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN="ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf"
FUNCTIONS={5190518: (5190566,
           'c6e2c444ef9fd686205eb53bb2b4df43afd0e5d9d8a19a29ff447cd02402a72c'),
 6289912: (6290076,
           '574df4353224351430ad3bf9d93f9631c23f52b52e72bf58bf56c53b51903974'),
 14177486: (14177571,
            '8d824bf2745cf94779e3d8ccf5267068c0a61530b6234c44fedfdb4bfdce2539'),
 14208372: (14208398,
            '38bdd2afcf4e3e6ec075451dffe6d586fa5851b16bb5cdcf4590925db4ed8748'),
 14209056: (14209082,
            'bec0cb26a9b710c781e7c98a40de77a8b9f25817a227ebc57bcaf0129197cf3d'),
 14210060: (14210200,
            'f89fae16f5b17312a0ee066c4b3f31168c183511590534034d830f19c973da3d'),
 14210864: (14210890,
            '508748fd29bfb3fefa6d4a410c1673cac984713dd2b02cec5af4c14e18820830'),
 14211018: (14211028,
            '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e'),
 14210890: (14210955,
            'eb7abaa8d9f26c773655af73890e49166719ad72f54dbe73f9b5f3ca5c3bb964'),
 5193406: (5193432,
           '72218a23be5513fb0518fc070aa0b92f94dfd870302d10d4ed71ec2fbabf05b5'),
 5202446: (5202472,
           'bb55c438c9b60bf5544039c4f58659810400ae6f06403bd7c8699a5a0659ddd3'),
 5216644: (5216784,
           '38ccf4ad1e1d6677ed4afff941df1538eadc549e8c69faae0b526a736566e35d'),
 5229662: (5229688,
           '091aa629e4091fe6d3c8e8b64c52161d1106ef44027f563fa80b679a04df172e'),
 5236830: (5236840,
           '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e'),
 5229688: (5229753,
           'eb7abaa8d9f26c773655af73890e49166719ad72f54dbe73f9b5f3ca5c3bb964'),
 5186724: (5186790,
           'cfbfbce186df022c18467c17d03ef83af506cd9d403dbeb15f18a8674e73250d'),
 4955334: (4955386,
           '399b2b376dd4e268f33d75634aff96fb13b57f9de285b578a73753a88c159594'),
 6200872: (6200903,
           'eaa357e70661314913de8f4fc65608e77c929ae10654ff3d593fd0b3385599d8'),
 6200904: (6200995,
           '518c8901a64d65f0cb6312960bc9e7bc959f3650ef73a54f6acc59e868a836ac'),
 6290138: (6290324,
           '538ed73359689c0601737852c3b17dacb5bbee084c871f6226cc989fbb4574c7')}
CHECKS={5190530: ('488b45f8488b15a3729901488d5210488910488b45f84883c0104889c7e82a218900c9c3',
           'Core vtable then child at10; identity/index not written'),
 6289927: ('488b45e84889c7e86339efff488b45e8488b151aca8801488d5210488910488b45e84805f00000004889c7e86d2aefff488b45e84805180100004889c7e8dfa3feff488b45e84889c7e885000000eb3c',
           'normal Character order and jump past unwind'),
 14177501: ('488b45e84889c7e88b780000488b45e84883c0304889c7e8c5e976ffeb1f',
            'two child headers in order then skip unwind'),
 14210087: ('488b45e8c7400800000000488b45e848c7401000000000488b45e848c7401800000000488b45e848c7402000000000488b45e848c7402800000000488b45e84889c7e8dc020000eb1f',
            'first tree fields zero then header finalizer, skip unwind'),
 14210890: ('554889e548897df8488b45f8c7400800000000488b45f848c7401000000000488b45f8488d5008488b45f848895018488b45f8488d5008488b45f848895020c9c3',
            'first header self sentinel writes'),
 5216671: ('488b45e8c7400800000000488b45e848c7401000000000488b45e848c7401800000000488b45e848c7402000000000488b45e848c7402800000000488b45e84889c7e892320000eb1f',
           'second tree fields zero then header finalizer, skip unwind'),
 5229688: ('554889e548897df8488b45f8c7400800000000488b45f848c7401000000000488b45f8488d5008488b45f848895018488b45f8488d5008488b45f848895020c9c3',
           'second header self sentinel writes'),
 14211018: ('554889e548897df8c9c3', 'first empty allocator constructor NOOP'),
 5236830: ('554889e548897df8c9c3', 'second empty allocator constructor NOOP'),
 4955342: ('488b45f8488b150f0c9d01488d5210488910488b45f848c7400800000000488b45f848c7401000000000c9c3',
           'KNode vtype and links null'),
 5186736: ('488b45f84889c7e80a78fcff488b45f8488b1599979901488d5210488910488b45f8c7401800000000488b45f8c7401c00000000c9c3',
           'KNode base then KIndexNode type and two scalar zeroes'),
 6200884: ('488b45f8be000000004889c7e803000000c9c3',
           'existing null-owner wrapper'),
 6290213: ('488b45f84883c070ba3c000000be000000004889c7e829b7e4ff488b45f8c6809400000020488b45f8',
           'existing exact location fill60 then byte94=20')}
CALLS=[(5190518, 5190559, 'e82a218900', 14177486, 'normal'),
 (6289912, 6289934, 'e86339efff', 5190518, 'normal'),
 (6289912, 6289970, 'e86d2aefff', 5186724, 'normal'),
 (6289912, 6289988, 'e8dfa3feff', 6200872, 'normal'),
 (6289912, 6290000, 'e885000000', 6290138, 'normal'),
 (6289912, 6290025, 'e8c23aefff', 5190960, 'exception-unwind'),
 (6289912, 6290048, 'e811c5ebff', 4964246, 'exception-unwind'),
 (6289912, 6290062, 'e895bde4ff', 4503592, 'exception-unwind'),
 (14177486, 14177508, 'e88b780000', 14208372, 'normal'),
 (14177486, 14177524, 'e8c5e976ff', 5193406, 'normal'),
 (14177486, 14177543, 'e84e780000', 14208346, 'exception-unwind'),
 (14177486, 14177557, 'e80e636cff', 4503592, 'exception-unwind'),
 (14208372, 14208391, 'e894020000', 14209056, 'normal'),
 (14209056, 14209075, 'e8d4030000', 14210060, 'normal'),
 (14210060, 14210082, 'e809030000', 14210864, 'normal'),
 (14210060, 14210153, 'e8dc020000', 14210890, 'normal'),
 (14210060, 14210172, 'e8b9fbffff', 14209082, 'exception-unwind'),
 (14210060, 14210186, 'e899e36bff', 4503592, 'exception-unwind'),
 (14210864, 14210883, 'e882000000', 14211018, 'normal'),
 (5193406, 5193425, 'e838230000', 5202446, 'normal'),
 (5202446, 5202465, 'e85e370000', 5216644, 'normal'),
 (5216644, 5216666, 'e8bf320000', 5229662, 'normal'),
 (5216644, 5216737, 'e892320000', 5229688, 'normal'),
 (5216644, 5216756, 'e82fc8ffff', 5202472, 'exception-unwind'),
 (5216644, 5216770, 'e8211ef5ff', 4503592, 'exception-unwind'),
 (5229662, 5229681, 'e8e81b0000', 5236830, 'normal'),
 (5186724, 5186743, 'e80a78fcff', 4955334, 'normal'),
 (6200872, 6200896, 'e803000000', 6200904, 'normal'),
 (6290138, 6290234, 'e829b7e4ff', 4502120, 'normal')]
INVENTORY_SHA256="91cf94e8c9eaf1e4a5a5bb678f1490092dad11912ce0c72eb40504f1c84cc02a"

CHECKS[0xd855d4] = ('488b45c84883c0304889c7e8c2dd76ff', 'paired second container +30 and exact map destructor')

def build(elf_path,reader_path):
    spec=importlib.util.spec_from_file_location('gs_character_ctor_reader',reader_path);v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
    v.require(v.PIN==PIN,'reader pin mismatch');e=v.Elf(elf_path);require=v.require
    rows=[]
    for a,(end,digest) in FUNCTIONS.items():
        require(hashlib.sha256(e.read(a,end-a)).hexdigest()==digest,f'function fingerprint {a:x}')
        rows.append(dict(entry=a,endExclusive=end,sha256=digest,exactSymbols=[s['symbol'] for s in e.symbols if s['address']==a]))
    for a,(b,_) in CHECKS.items():require(e.read(a,len(bytes.fromhex(b))).hex()==b,f'instruction mismatch {a:x}')
    require(hashlib.sha256(json.dumps(CALLS,separators=(',',':')).encode()).hexdigest()==INVENTORY_SHA256,'call inventory fingerprint')
    for a,site,h,t,path in CALLS:
        b=bytes.fromhex(h);require(a<=site and site+5<=FUNCTIONS[a][0],'call bounds')
        require(e.read(site,len(b))==b and b[0]==0xe8 and site+5+struct.unpack('<i',b[1:])[0]==t,'call target')
        if path=='normal':require(t in FUNCTIONS or t==0x44b268,'unclosed normal callee')
    b=e.read(0x44b268,6);require(b[:2]==b'\xff\x25','memset PLT encoding');got=0x44b268+6+struct.unpack('<i',b[2:])[0]
    require(e.relocations[got]['symbol']=='memset','memset import')
    require(e.named('_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev')['address']==0x4f33a6,'paired map destructor symbol')
    require(e.read(0xd855df,5).hex()=='e8c2dd76ff','paired second-container destructor call')
    types={0x1e8a630:('_ZTV11KCoreObject',0x1c20b80),0x1e8c438:('_ZTV10KCharacter',0x1c227a0),0x1e8a8e8:('_ZTV5KNode',0x1c20bc0),0x1e8bc60:('_ZTV10KIndexNode',0x1c20de0)}
    for got,(name,address) in types.items():
        require(e.relocations[got]['symbol']==name,'vtable GOT symbol');require(e.named(name)['address']==address,'vtable symbol address')
    # The two allocator constructor leaves are verified complete NOOPs, not omitted unknown calls.
    for a in [0xd8d7ca,0x4fe85e]:require(e.read(a,10).hex()=='554889e548897df8c9c3','allocator constructor not NOOP')
    report={
      'schemaVersion':1,'elfSha256':PIN,'authority':'GS_STATIC_ELF_NORMAL_CONSTRUCTOR_CLOSURE',
      'functions':rows,'instructionChecks':[dict(address=a,bytes=b,meaning=m) for a,(b,m) in CHECKS.items()],
      'calls':[dict(functionEntry=a,site=s,bytes=b,target=t,path=p) for a,s,b,t,p in CALLS],
      'normalCalleeClosure':{'allTargetsAccountedFor':True,'onlyExternalImport':'memset','nativeAllocationInNormalPath':False,'nativeOrLuaExecution':False},
      'freshTreeConstruction':{
        'firstChain':[0xd8cd74,0xd8d020,0xd8d40c,0xd8d730,0xd8d7ca],
        'firstFinalizer':0xd8d74a,'secondChain':[0x4f3ebe,0x4f620e,0x4f9984,0x4fcc5e,0x4fe85e],'secondFinalizer':0x4fcc78,
        'orderedWritesBeforeFinalizer':[{'offset':8,'width':4,'value':0},{'offset':16,'width':8,'value':0},{'offset':24,'width':8,'value':0},{'offset':32,'width':8,'value':0},{'offset':40,'width':8,'value':0}],
        'orderedFinalizerWrites':[{'offset':8,'width':4,'value':0},{'offset':16,'width':8,'value':0},{'offset':24,'width':8,'value':'same container+8'},{'offset':32,'width':8,'value':'same container+8'}],
        'unwrittenRanges':[[0,8],[12,4]],'extent':48,'freshEmptyDerivedFromActualWrites':True,'nonemptyResetOrDestructionSupported':False,
        'nativeMapTypeOfFirstContainerEstablished':False,'secondContainerTypeEvidence':'wrapper constructor at4f3ebe and paired exact std::map<int,int> destructor4f33a6'},
      'coreChild':{'entry':0xd854ce,'orderedChildren':[{'offset':0,'entry':0xd8cd74},{'offset':48,'entry':0x4f3ebe}]},
      'indexNode':{'entry':0x4f24a4,'baseEntry':0x4b9cc6,'orderedWrites':[
        {'offset':0,'value':'KNode vtable+16'},{'offset':8,'width':8,'value':0},{'offset':16,'width':8,'value':0},
        {'offset':0,'value':'KIndexNode vtable+16'},{'offset':24,'width':4,'value':0},{'offset':28,'width':4,'value':0}],
        'intrusiveListAdmissionOrUnlinkPerformed':False},
      'normalCore':{'entry':0x4f3376,'orderedOperations':['KCoreObject vtable+16','d854ce(this+10)'],'identityAt08Written':False,'indexAt0cWritten':False},
      'normalCharacter':{'entry':0x5ff9f8,'orderedOperations':['4f3376(this)','KCharacter vtable+16','4f24a4(this+f0)','5e9e28(this+118)','5ffada(this)'],
        'identityAt08Written':False,'indexAt0cFinal':0,'relatedPlayerIndexAt13cFinal':0,'ownerAt118Final':'known null',
        'locationFillRange':[0x70,60],'locationByte94Final':32,'allUnwrittenFieldsRemainUnknownUnlessExplicitPriorObservation':True,
        'managedCodeReusesPriorHelpers':['Recovered_CharacterResetFragment.Recovered_ApplyResetAt5ffada','Recovered_OwnerSubobject.Recovered_InitializeNullOwnerAt5e9e28']},
      'symbolBackedTypes':[dict(got=g,symbol=n,tableAddress=a,addressPointOffset=16) for g,(n,a) in types.items()],
      'excludedExceptionBehavior':{'nativeUnwindResumedAt':0x44b828,'sites':[s for _,s,_,_,p in CALLS if p=='exception-unwind'],
        'notAReachableAlternativeOnProvedNormalDirectStorePathWithValidStorage':True,'managedAllocationFailureDoesNotPublishPartialState':True,'cppAbiExceptionCleanupEquivalent':False},
      'managedNewPolicies':['fresh-only owned instances; cannot import arbitrary live native container','managed sentinel identity instead of fabricated pointer numbers',
        'unknown prefix/padding/identity observations','public state only after normal construction completes','owned type-transition/location snapshots','no native vtable dispatch','GC allocation and failure semantics'],
      'boundaries':{'npcConstructed':False,'playerConstructed':False,'attributeResetClosed':False,'sourceIdentityAllocated':False,'poolBlockMaterialized':False,
        'worldOrHeartbeatBound':False,'networkOrAuthentication':False,'worlddbOrDerivedClientData':False,'credentialsOrPlayerSave':False}
    }
    return json.dumps(report,indent=2)+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'))
    p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    text=build(a.elf,a.network_verifier);path=ROOT/'docs/gs-foundation/character-construction/evidence/character-construction-contract.json'
    if a.write:path.write_text(text)
    elif path.read_text()!=text:raise ValueError('evidence mismatch')
    print(f'PASS {len(FUNCTIONS)} function hashes, {len(CHECKS)} spans, {len(CALLS)} calls; all normal callees closed, allocator NOOPs and vtable symbols verified')
if __name__=='__main__':main()
