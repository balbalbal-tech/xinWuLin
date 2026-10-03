#!/usr/bin/env python3
"""NPC child+1058 full helper closure and bounded constructor prerequisites; static only."""
import argparse,hashlib,importlib.util,json,os,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN="ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf"
FUNCTIONS={6228016: (6228075,
           'e078dd034d7d48ef4968e0d5da74f76d8661be3c8c30cca2fc21c9a10dca7ef3'),
 6228076: (6228185,
           '2d561d0852a5989b62c0ad0858806203b715e4b852589a90965b0fee77ea2325'),
 6228634: (6228669,
           'bf878cf5da21eb880f69fdf52cb279589a17b49d1e297c90a1e70a00be8af490'),
 5935004: (5935611,
           '493f45e21023377264ea01364f64ed3577dfdf14890abf6eb5b9d8cda66e6b9d'),
 4955386: (4955456,
           '8fd8feb45ea09457a3911fe66daa1cead827b000437e75a9deb0aef3bc4f353e'),
 4955334: (4955386,
           '399b2b376dd4e268f33d75634aff96fb13b57f9de285b578a73753a88c159594'),
 5186316: (5186371,
           '92669cb43cfa4e098a90922c0d44abe6ad78df07dc189e86e0359002b89dacaa'),
 5186472: (5186498,
           '87b7a142968746b6e172d0738c2b26b39952f66c6384c5c63d89a4e5520a523d'),
 11628984: (11629033,
            'c0e3ec0c4814ae94fa5e31598555009f2bdf0822f1d6d672cc6485e8ac6fa284')}
PREFIXES={6316860: (6317389,
           'd03fd22b556671fd03646949448aba008956ff0498777633f0d0424ba91ca6ef',
           'attribute constructor normal prefix; exception path outside this '
           'range is not claimed audited')}
CHECKS={6228028: ('488b45f8c60000488b45f8c780a000000000000000488b45f84889c7e83d020000488b45f84889c7e803000000c9c3',
           'constructor first byte/a0 then two pure helpers'),
 6228084: ('488b45f8c60000488b45f8c6405000488b45f8c780a000000000000000488b45f8c780a400000000000000488b45f8c780b400000000000000488b45f8c780a800000000000000488b45f8c780ac00000000000000488b45f8c780b000000000000000c9c3',
           'reset exact two bytes/six dwords; b4 before a8'),
 6228642: ('488b45f8c780b800000000000000488b45f8c680bc00000000c9c3',
           'separate state helper b8 dword then bc byte'),
 5935067: ('488b45e84805f80e00004889c7e8331ffeff488b45e84805581000004889c7e831780400488b45e84805281200004889c7e809c0f4ff',
           'NPC child1058 construction after previous opaque child and before '
           'vector'),
 5938955: ('488b45d84805581000004889c7e84f690400',
           'later NPC reset invokes same child1058 helper'),
 4955398: ('488b45f84889c7e8b4ffffff488b45f84883c0184889c7e8a4ffffff488b45f8488d5018488b45f848895008488b55f8488b45f848895028c9c3',
           'two KNode sentinels then front-next/back-previous links'),
 4955342: ('488b45f8488b150f0c9d01488d5210488910488b45f848c7400800000000488b45f848c7401000000000c9c3',
           'KNode type and two null links'),
 5186324: ('488b45f8488b40084885c0741b488b45f8488b4008488b40084885c0740a488b45f8488b4008eb05b800000000c9c3',
           'source first-node sentinel predicate'),
 6317109: ('488b45e84805d00900004889c7e8e7060100488b45e84805000a00004889c7e8d5060100488b45e84805300a00004889c7e85b070100488b45e84805700a00004889c7e83b0d5100',
           'attribute trees then event child'),
 6317181: ('488b45e84805980a00004889c7e86b38ebff488b45e84805c80a00004889c7e85938ebff488b45e84805f80a00004889c7e8ab070100488b45e84805580b00004889c7e83538ebff',
           'three intrusive list constructions with opaque af8 between'),
 6317343: ('488b45e8bacc070000be000000004889c7e8334de4ff488b45e848c780900a0000000000004883c4105b415cc9c3',
           'attribute numeric memset then separate owner null'),
 11628996: ('488b45f84889c7e880770000488b45f8c7401800000000488b45f848c7401000000000c9c3',
            'event internal ctor call then counter/owner zero')}
CHILDREN=[(448, 5935062, 6316860),
 (3832, 5935080, 5812000),
 (4184, 5935098, 6228016),
 (4648, 5935116, 5197850),
 (4672, 5935134, 6162692),
 (5000, 5935152, 6126526),
 (5196, 5935170, 6138344),
 (5336, 5935188, 7023192),
 (6440, 5935206, 13377016)]
CALLS=[(6228016, 6228056, 'e83d020000', 6228634),
 (6228016, 6228068, 'e803000000', 6228076),
 (6316860, 6316888, 'e861dbeeff', 5193406),
 (6316860, 6316906, 'e84fdbeeff', 5193406),
 (6316860, 6316924, 'e83ddbeeff', 5193406),
 (6316860, 6316942, 'e82bdbeeff', 5193406),
 (6316860, 6316960, 'e82199ebff', 4979910),
 (6316860, 6316978, 'e863eceeff', 5197850),
 (6316860, 6316996, 'e851eceeff', 5197850),
 (6316860, 6317014, 'e83feceeff', 5197850),
 (6316860, 6317032, 'e889050100', 6383990),
 (6316860, 6317050, 'e8ff050100', 6384126),
 (6316860, 6317068, 'e885060100', 6384278),
 (6316860, 6317086, 'e873060100', 6384278),
 (6316860, 6317104, 'e861060100', 6384278),
 (6316860, 6317122, 'e8e7060100', 6384430),
 (6316860, 6317140, 'e8d5060100', 6384430),
 (6316860, 6317158, 'e85b070100', 6384582),
 (6316860, 6317176, 'e83b0d5100', 11628984),
 (6316860, 6317194, 'e86b38ebff', 4955386),
 (6316860, 6317212, 'e85938ebff', 4955386),
 (6316860, 6317230, 'e8ab070100', 6384734),
 (6316860, 6317248, 'e83538ebff', 4955386),
 (6316860, 6317266, 'e8e7d9eeff', 5193406),
 (6316860, 6317284, 'e8d5d9eeff', 5193406),
 (6316860, 6317302, 'e805ebeeff', 5197824),
 (6316860, 6317320, 'e8e9070100', 6384886),
 (6316860, 6317338, 'e86f080100', 6385038),
 (6316860, 6317360, 'e8334de4ff', 4502120),
 (4955386, 4955405, 'e8b4ffffff', 4955334),
 (4955386, 4955421, 'e8a4ffffff', 4955334),
 (5186472, 5186491, 'e84cffffff', 5186316),
 (11628984, 11629003, 'e880770000', 11659600)]
INVENTORY_SHA256="4c0570d82cedfd4db41a9d72641d276268884399bd561dda2602f12a5c676379"

def build(elf_path,reader_path):
    s=importlib.util.spec_from_file_location('npc_child_reader',reader_path);v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
    v.require(v.PIN==PIN,'reader pin mismatch');e=v.Elf(elf_path);require=v.require
    funcs=[]
    for a,(end,digest) in FUNCTIONS.items():
        require(hashlib.sha256(e.read(a,end-a)).hexdigest()==digest,f'function fingerprint {a:x}')
        funcs.append(dict(entry=a,endExclusive=end,sha256=digest,exactSymbols=[s['symbol'] for s in e.symbols if s['address']==a]))
    for a,(end,digest,_) in PREFIXES.items():require(hashlib.sha256(e.read(a,end-a)).hexdigest()==digest,f'bounded prefix fingerprint {a:x}')
    for a,(b,_) in CHECKS.items():require(e.read(a,len(bytes.fromhex(b))).hex()==b,f'instruction mismatch {a:x}')
    require(hashlib.sha256(json.dumps(CALLS,separators=(',',':')).encode()).hexdigest()==INVENTORY_SHA256,'call inventory fingerprint')
    for _,site,h,target in CALLS:
        b=bytes.fromhex(h);require(e.read(site,5)==b and b[0]==0xe8 and site+5+struct.unpack('<i',b[1:])[0]==target,'call target')
    for offset,site,target in CHILDREN:
        b=e.read(site,5);require(b[0]==0xe8 and site+5+struct.unpack('<i',b[1:])[0]==target,'child call')
        # All nine callsites have add rax, imm32; mov rdi,rax immediately before the call.
        require(e.read(site-9,9)==b'\x48\x05'+struct.pack('<I',offset)+b'\x48\x89\xc7','child this offset')
    pure=[c for c in CALLS if c[0] in [0x5f0830,0x5f086c,0x5f0a9a]]
    require([(c[1],c[3]) for c in pure]==[(0x5f0858,0x5f0a9a),(0x5f0864,0x5f086c)],'full child closure')
    require(e.relocations[0x1e8a8e8]['symbol']=='_ZTV5KNode','KNode symbol')
    require(e.named('_ZTV5KNode')['address']==0x1c20bc0,'KNode vtable address')
    b=e.read(0x44b268,6);require(b[:2]==b'\xff\x25','memset PLT')
    got=0x44b268+6+struct.unpack('<i',b[2:])[0];require(e.relocations[got]['symbol']=='memset','memset import')
    reset=[{'offset':0,'width':1,'value':0},{'offset':0x50,'width':1,'value':0}]+[{'offset':o,'width':4,'value':0} for o in [0xa0,0xa4,0xb4,0xa8,0xac,0xb0]]
    state=[{'offset':0xb8,'width':4,'value':0},{'offset':0xbc,'width':1,'value':0}]
    report={
      'schemaVersion':1,'elfSha256':PIN,'authority':'GS_STATIC_ELF_FINITE_CHILD_CONSTRUCTION',
      'functions':funcs,'boundedPrefixes':[dict(entry=a,endExclusive=b,sha256=h,scope=m) for a,(b,h,m) in PREFIXES.items()],
      'instructionChecks':[dict(address=a,bytes=b,meaning=m) for a,(b,m) in CHECKS.items()],
      'directCallInventory':[dict(functionOrPrefix=a,site=s,bytes=b,target=t) for a,s,b,t in CALLS],
      'child1058':{'parentOffset':0x1058,'constructor':0x5f0830,'originalTypeNameEstablished':False,'originalMethodNamesEstablished':False,
        'completePureClosureImplemented':True,'externalCalls':[],'representedPrefixLength':0xbd,'nativeChildSizeNotInferred':True,
        'constructorOperations':[{'offset':0,'width':1,'value':0},{'offset':0xa0,'width':4,'value':0},{'call':0x5f0a9a},{'call':0x5f086c}],
        'resetAt5f086c':reset,'resetAt5f0a9a':state,'uniqueConstructorWrittenBytes':31,
        'constructorUntouchedByteRangesInclusive':[[1,0x4f],[0x51,0x9f]],
        'laterNpcResetCall':{'site':0x5a9f18,'target':0x5f086c,'relativeChild':0x1058},
        'reuse5f086cPreservesB8AndBc':True,'outerNpcResetPreservationNotClaimed':True},
      'npcChildConstructionOrder':[dict(parentOffset=o,site=s,target=t,closedInThisSlice=t==0x5f0830) for o,s,t in CHILDREN],
      'parentBeforeChildren':{'entry':0x5a8f9c,'characterCall':0x5ff9f8,'characterModuleReusedByArchitectureNotDuplicated':True},
      'parentAfterChildren':{'firstReset':0x5a998c,'firstResetCall':0x5a9081,'entireNpcStillUnsupported':True},
      'attributeFacts':{'normalPrefix':[0x60633c,0x60654d],'completeConstructorImplemented':False,
        'provedTreeConstructor4f3ebeOffsets':[0x7d0,0x800,0x830,0x860,0xb88,0xbb8],
        'treeHelperAlreadyClosedIn':'character-construction',
        'intrusiveListsAt':[0xa98,0xac8,0xb58],'intrusiveListCtor':0x4b9cfa,
        'listWrites':['KNode at+0 with null links','KNode at+18 with null links','front+8=back','back+10=front'],
        'firstQuery':{'wrapper':0x4f23a8,'entry':0x4f230c,'predicate':'return front+8 only if front+8 and (front+8)+8 nonnull','freshImmediateResult':'null because back+8 is null'},
        'laterOpaqueCallsMayInvalidateUnprovedWholeObjectPostconditions':True,
        'eventCtor':{'entry':0xb171b8,'innerUnresolvedCall':0xb1e950,'counterAt18AfterCall':0,'ownerAt10AfterCall':'null','attributeChildOffset':0xa70},
        'finalDirectWrites':[{'offset':0,'width':0x7cc,'value':'zero-fill'},{'offset':0xa90,'width':8,'value':'null'}],
        'noResetLoopSkippedInRuntime':True,'noEmptyContainerCompletionToken':True},
      'managedNewPolicies':['nullable per-byte knownness with exact 0xbd extent','owned input/output observations','read bounds and source scalar-offset guards',
        'read DWORD only when all four observed bytes are known','fresh factory plus exact pure reset operations; no owner/type/authentication admission','single-owner state with no native atomicity promise'],
      'boundaries':{'npcConstructorComplete':False,'attributeConstructorComplete':False,'attributeCleanupComplete':False,'poolBlockMaterialized':False,
        'identityAllocated':False,'heartbeatOrNetworkBound':False,'worlddbOrDerivedData':False,'nativeOrLuaExecuted':False,'credentialsOrPlayerSaveRead':False}
    }
    return json.dumps(report,indent=2)+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'))
    p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    text=build(a.elf,a.network_verifier);path=ROOT/'docs/gs-foundation/npc-construction-prerequisites/evidence/npc-construction-prerequisites-contract.json'
    if a.write:path.write_text(text)
    elif path.read_text()!=text:raise ValueError('evidence mismatch')
    print(f'PASS {len(FUNCTIONS)} functions, {len(PREFIXES)} bounded prefix, {len(CHECKS)} spans, {len(CALLS)} call instructions, nine child offsets/calls and full child1058 closure')
if __name__=='__main__':main()
