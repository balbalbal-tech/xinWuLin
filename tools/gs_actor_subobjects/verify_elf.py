#!/usr/bin/env python3
"""Read-only bounded GS actor-subobject witnesses; never loads native code."""
import argparse,hashlib,importlib.util,json,os,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN="ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf"
FUNCTIONS={6200872: (6200903,
           'eaa357e70661314913de8f4fc65608e77c929ae10654ff3d593fd0b3385599d8'),
 6200904: (6200995,
           '518c8901a64d65f0cb6312960bc9e7bc959f3650ef73a54f6acc59e868a836ac'),
 5956590: (5956669,
           '567257d41ac2d621a197503d9862144f74f2c54e28e9cecfc8ccfedbd0114e9b'),
 6319476: (6319842,
           'f764c4485d5e6310f2588cf3878ac9e947f1b7484aad1633705dd087040e4d42'),
 6319842: (6320924,
           '0ddde5e17b99db68301001aa7cb7629ad00046958b59114b18ebc8e7c5dc0d71'),
 6348632: (6348964,
           '27cf7a96ed060def642757274b2fd8d789095f74526dca32f85b42cdabbc00d3'),
 5186316: (5186371,
           '92669cb43cfa4e098a90922c0d44abe6ad78df07dc189e86e0359002b89dacaa'),
 5186372: (5186472,
           'f15b98d23bcd1fd52557140fca89a419c46a42f4d51e72e3bc427807f2b74771'),
 5186472: (5186498,
           '87b7a142968746b6e172d0738c2b26b39952f66c6384c5c63d89a4e5520a523d'),
 11629116: (11629178,
            'a0a5c8f22b81cc0564794a737c86694e381fe99912317ab6014c797e8b6c6390'),
 11629178: (11629405,
            'ee8a8078c673eaaca9ffdc4462406a25b7f134709177f0662c35da660583ed1b'),
 6385190: (6385216,
           '9880332022c8ffa9da8bdfe748f5bacddf7df0b9175845dcae3395882acfa596'),
 6389254: (6389395,
           'af75c57ca28f32ad1fd9987f785dc864992fdc729c6500ca963853f26002ed08'),
 6388444: (6388549,
           '053fd9a3ac537912dbc458e85b259bc7d7130d1665b24dc6a284dbd717d55ccf'),
 6386344: (6386409,
           '9a645c7cc32d08db7ff26fc822b2b5a733f1e268952662ea7ca4703bf0d247ec'),
 6386410: (6386448,
           '9f9cc8b95eba4b862d594368dca35140a9196fc123617b254742e137d9c98a78')}
CHECKS={6200884: ('488b45f8be000000004889c7e803000000c9c3',
           'null-owner constructor wrapper passes zero'),
 6200916: ('488b45f8488b55f0488910488b45f8c7400800000000488b45f8c7400c00000000488b45f8c7401000000000488b45f8c7401400000000488b45f8c7401800000000488b45f8c7401c00000000c9c3',
           'owner store and six DWORD zero stores; no other writes/calls'),
 5956605: ('488b45f88b55f489500c488b45f88b55f4899008010000',
           'two indices before owner helper'),
 5956628: ('488b45f8488b55f84881c2180100004889c64889d7e81aba0300488b45f88b55f48990d8140000c9c3',
           'self owner and third index after helper'),
 5937548: ('554889e5534883ec2848897dd8488b45d84805c00100004889c7e837d50500488b45d84889c7e823610500',
           'NPC reset invokes attribute cleanup before Character reset'),
 5937257: ('488b45f8488d90c0010000488b45f84889c64889d7e8f1d40500',
           'template preparation invokes attribute owner initialization'),
 6319492: ('488b45f8488b55f0488990900a0000488b45f8bacc070000be000000004889c7e8bf44e4ff',
           'attribute owner first, then zero-fill 0..7cb'),
 6319697: ('488b45f8c780500b000000000000488b45f8c780540b0000f6ffffff488b45f84805d00900004889c7e8a7ff0000488b45f84805000a00004889c7e895ff0000',
           'attribute b50=0, b54=-10 then two nontrivial tree clears'),
 6319761: ('488b45f8c680d40c000001488b45f8c780600a0000ffffffff488b45f8c780640a000000000000488b45f8c780680a000000000000488b45f8488d90700a0000488b45f04889c64889d7e85c035100c9c3',
           'attribute flags and event owner registration'),
 6319855: ('488b45d8be010000004889c7e858700000',
           'cleanup first calls 60df58 with flag1'),
 6319885: ('488b45e80fb6403684c0746c488b45e8c6403600488b45e88b7038488b45e88b401889c1488b45e80fb640340fbed0488b45e8488d583c',
           'conditional node flag36 cleared before effect callback; signed '
           'byte34'),
 6319940: ('488b45d8488b80900a0000c74424100000000048c744240800000000c70424010000004189f14189c889d14889da4889c6488b056c5a8801488d7838e8799c1000488b45e84889c7e8b3b3eeff48837de8007417488b45e8488b004883c008488b00488b55e84889d7ffd0488b45d84805c80a00004889c7e8e7b3eeff',
           'owner/callback args then unlink then virtual slot8 then list head '
           'query'),
 6320252: ('488b45d84805580b00004889c7e81ab3eeff488945e848837de8000f95c084c00f8538ffffff488b45d8bacc070000be000000004889c7e8b041e4ff488b45d8c780f80200000a000000',
           'second list and later zero-fill then attribute2f8=10'),
 6320792: ('488b45d84805300a00004889c7e8eefb0000488b45d84805d00900004889c7e86afb0000488b45d84805000a00004889c7e858fb0000488b45d8c680d40c000001488b45d8c780600a0000ffffffff488b45d8c780640a000000000000488b45d8c780680a000000000000488b45d84805700a00004889c7e865ff50004883c4485bc9c3',
           'more container clearing and event cleanup; not plain zero-fill'),
 6348661: ('837dd4007578488b45e80fb6403684c0746c488b45e8c6403600',
           'flag1 skips only conditional callback branch in first list'),
 6348829: ('488b45d84805980a00004889c7e87943eeff488945e848837de8000f95c084c00f8532ffffff488b45d84805e80b00004889c7e81d910000488b45d84805880b00004889c7e8bf59eeff488b45d84805b80b00004889c7e8ad59eeff488b45d84805000900004889c7e8d98d0000488b45d84805d80c00004889c7e8ef9000004883c4485bc9c3',
           'first list then other container cleanup always follows'),
 11629128: ('488b45f8488b40104885c07407b800000000eb1c488b45f8488b55f048895010488b45f8c7401800000000b801000000c9c3',
            'event owner already present returns0; otherwise assign owner '
            'clear counter return1'),
 11629191: ('488b45c8488b40104885c00f84be000000488b45c8c7401800000000488b45c848c7401000000000',
            'event cleanup skips if owner null; clears owner before factory '
            'iteration'),
 11629301: ('488b000fb740220fb7c04889da89c6488b05f54137014889c7e88d120000',
            'event node type16 and factory callback'),
 6386356: ('488b45f8488b15c15a8701488d5210488910488b45f84889c7e89829eaff',
           'custom node vtable assignment then base cleanup'),
 6386422: ('488b45f84889c7e8a6ffffff488b45f84889c7e8b2d0d300c9c3',
           'custom node deleting destructor then deallocation')}
CALL_INVENTORY=[(6200872, 6200896, 'e803000000', 6200904),
 (5956590, 5956649, 'e81aba0300', 6200904),
 (6319476, 6319524, 'e8bf44e4ff', 4502120),
 (6319476, 6319580, 'e88744e4ff', 4502120),
 (6319476, 6319608, 'e86b44e4ff', 4502120),
 (6319476, 6319636, 'e84f44e4ff', 4502120),
 (6319476, 6319664, 'e83344e4ff', 4502120),
 (6319476, 6319692, 'e81744e4ff', 4502120),
 (6319476, 6319738, 'e8a7ff0000', 6385190),
 (6319476, 6319756, 'e895ff0000', 6385190),
 (6319476, 6319835, 'e85c035100', 11629116),
 (6319842, 6319867, 'e858700000', 6348632),
 (6319842, 6320000, 'e8799c1000', 7408638),
 (6319842, 6320012, 'e8b3b3eeff', 5186372),
 (6319842, 6320045, 'ffd0', None),
 (6319842, 6320060, 'e8e7b3eeff', 5186472),
 (6319842, 6320205, 'e8ac9b1000', 7408638),
 (6319842, 6320217, 'e8e6b2eeff', 5186372),
 (6319842, 6320250, 'ffd0', None),
 (6319842, 6320265, 'e81ab3eeff', 5186472),
 (6319842, 6320307, 'e8b041e4ff', 4502120),
 (6319842, 6320339, 'e84ec9eeff', 5192230),
 (6319842, 6320357, 'e83cc9eeff', 5192230),
 (6319842, 6320375, 'e82ac9eeff', 5192230),
 (6319842, 6320393, 'e818c9eeff', 5192230),
 (6319842, 6320411, 'e806c9eeff', 5192230),
 (6319842, 6320429, 'e8f4c8eeff', 5192230),
 (6319842, 6320447, 'e88ad9eeff', 5196494),
 (6319842, 6320465, 'e8dedeeeff', 5197876),
 (6319842, 6320483, 'e8ccdeeeff', 5197876),
 (6319842, 6320501, 'e8badeeeff', 5197876),
 (6319842, 6320519, 'e8b4fc0000', 6385216),
 (6319842, 6320537, 'e8c6fc0000', 6385252),
 (6319842, 6320555, 'e8cefc0000', 6385278),
 (6319842, 6320573, 'e8bcfc0000', 6385278),
 (6319842, 6320591, 'e8aafc0000', 6385278),
 (6319842, 6320647, 'e85c40e4ff', 4502120),
 (6319842, 6320675, 'e84040e4ff', 4502120),
 (6319842, 6320703, 'e82440e4ff', 4502120),
 (6319842, 6320731, 'e80840e4ff', 4502120),
 (6319842, 6320759, 'e8ec3fe4ff', 4502120),
 (6319842, 6320805, 'e8eefb0000', 6385304),
 (6319842, 6320823, 'e86afb0000', 6385190),
 (6319842, 6320841, 'e858fb0000', 6385190),
 (6319842, 6320912, 'e865ff5000', 11629178),
 (6348632, 6348782, 'e80b2c1000', 7408638),
 (6348632, 6348794, 'e84543eeff', 5186372),
 (6348632, 6348827, 'ffd0', None),
 (6348632, 6348842, 'e87943eeff', 5186472),
 (6348632, 6348880, 'e81d910000', 6386034),
 (6348632, 6348898, 'e8bf59eeff', 5192230),
 (6348632, 6348916, 'e8ad59eeff', 5192230),
 (6348632, 6348934, 'e8d98d0000', 6385252),
 (6348632, 6348952, 'e8ef900000', 6386060),
 (5186472, 5186491, 'e84cffffff', 5186316),
 (11629178, 11629238, 'e81b770000', 11659734),
 (11629178, 11629256, 'e899770000', 11659878),
 (11629178, 11629281, 'e880770000', 11659878),
 (11629178, 11629296, 'e871770000', 11659878),
 (11629178, 11629326, 'e88d120000', 11634080),
 (11629178, 11629338, 'e827770000', 11659846),
 (11629178, 11629350, 'e8d3760000', 11659774),
 (11629178, 11629373, 'e8e2760000', 11659812),
 (11629178, 11629393, 'e826770000', 11659900),
 (6385190, 6385209, 'e8c80f0000', 6389254),
 (6389254, 6389274, 'e86f16fcff', 6132878),
 (6389254, 6389292, 'e8abfcffff', 6388444),
 (6389254, 6389304, 'e8631e0000', 6397088),
 (6389254, 6389319, 'e85416fcff', 6132896),
 (6389254, 6389334, 'e8571e0000', 6397106),
 (6389254, 6389353, 'e8561e0000', 6397124),
 (6389254, 6389368, 'e82316fcff', 6132896),
 (6388444, 6388469, 'e84826fcff', 6136130),
 (6388444, 6388487, 'e8d0ffffff', 6388444),
 (6388444, 6388499, 'e81826fcff', 6136112),
 (6388444, 6388522, 'e8eb1b0000', 6395674),
 (6386344, 6386381, 'e89829eaff', 4955242),
 (6386344, 6386402, 'e8d9d0d300', 20267968),
 (6386410, 6386429, 'e8a6ffffff', 6386344),
 (6386410, 6386441, 'e8b2d0d300', 20267968)]

INVENTORY_SHA256="72a0b0cdd1d0c43113fe8448bddcb84f338d5776b90da2a3ffa4e1b7af16b364"

def build(elf_path,reader_path):
    spec=importlib.util.spec_from_file_location('gs_actor_subobject_reader',reader_path)
    v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
    v.require(v.PIN==PIN,'reader pin mismatch');e=v.Elf(elf_path);require=v.require
    functions=[]
    for a,(end,digest) in FUNCTIONS.items():
        require(hashlib.sha256(e.read(a,end-a)).hexdigest()==digest,f'function hash mismatch {a:x}')
        functions.append(dict(entry=a,endExclusive=end,sha256=digest,exactDynamicSymbols=[s['symbol'] for s in e.symbols if s['address']==a]))
    for a,(expected,_) in CHECKS.items():require(e.read(a,len(bytes.fromhex(expected))).hex()==expected,f'instruction mismatch {a:x}')
    require(hashlib.sha256(json.dumps(CALL_INVENTORY,separators=(',',':')).encode()).hexdigest()==INVENTORY_SHA256,'call inventory fingerprint')
    for entry,site,expected,target in CALL_INVENTORY:
        b=bytes.fromhex(expected);require(e.read(site,len(b))==b,f'call bytes mismatch {site:x}')
        require(entry<=site and site+len(b)<=FUNCTIONS[entry][0],'call outside function')
        if target is not None:require(b[0]==0xe8 and site+5+struct.unpack('<i',b[1:])[0]==target,f'call target mismatch {site:x}')
    pure_calls={a:[c for c in CALL_INVENTORY if c[0]==a] for a in [0x5e9e28,0x5e9e48,0x5ae3ee]}
    require(len(pure_calls[0x5e9e48])==0,'owner helper must have no calls')
    for a in [0x5e9e28,0x5ae3ee]:require(len(pure_calls[a])==1 and pure_calls[a][0][3]==0x5e9e48,'pure wrapper only dependency')
    b=e.read(0x44b268,6);require(b[:2]==b'\xff\x25','memset PLT encoding')
    got=0x44b268+6+struct.unpack('<i',b[2:])[0];require(e.relocations[got]['symbol']=='memset','memset import')
    symbols={0x1e8c9e8:'g_GlobalFunction',0x1e8b500:'_ZN15KNpcEvent2Magic24ms_sMagicValueSetFactoryE',0x1e8cd80:'_ZTVN13KNpcAttribute16KCustomStateNodeE'}
    for a,name in symbols.items():require(e.relocations[a]['symbol']==name,f'relocation mismatch {a:x}')
    table=e.named('_ZTVN13KNpcAttribute16KCustomStateNodeE')
    require(table['address']==0x1c227e0,'custom-node vtable address')
    require(struct.unpack('<QQ',e.read(0x1c227f0,16))==(0x6172a8,0x6172ea),'custom-node destructor slots')
    require(any(s['address']==0x13543c0 and s['symbol'] in ['_ZdlPv','_ZdaPv'] for s in e.symbols),'deallocation symbol')
    data={
      'schemaVersion':1,'elfSha256':PIN,'authority':'GS_STATIC_ELF_ONLY_WITH_EXPLICIT_NEW_MANAGED_REFERENCES',
      'functions':functions,'instructionChecks':[dict(address=a,bytes=b,meaning=m) for a,(b,m) in CHECKS.items()],
      'boundedCallInventory':[dict(functionEntry=a,site=s,bytes=b,target=t) for a,s,b,t in CALL_INVENTORY],
      'inventoryIsLexicalNotUnconditionalExecutionOrder':True,
      'ownerHelper':{'entry':0x5e9e48,'endExclusive':0x5e9ea3,'implementedCompletely':True,'ownerParameter':'rsi','thisParameter':'rdi',
        'parentOffset':0x118,'orderedWrites':[{'offset':0,'width':8,'value':'owner argument'}]+[{'offset':a,'width':4,'value':0} for a in [8,12,16,20,24,28]],
        'readsOldState':False,'dereferencesOwner':False,'calls':[],'lastByteWrittenInclusive':0x1f,
        'typeNameEstablished':False,'actualMethodNameEstablished':False},
      'nullOwnerWrapper':{'entry':0x5e9e28,'implementedCompletely':True,'onlyCallSite':0x5e9e40,'callee':0x5e9e48,'ownerValue':0},
      'indexSetup':{'entry':0x5ae3ee,'implementedCompletely':True,'indexWidthBits':32,'indexAdmissionChecks':False,
        'orderedOperations':[{'offset':0xc,'value':'index'},{'offset':0x108,'value':'index'},
          {'call':0x5e9e48,'thisOffset':0x118,'owner':'same NPC this'},{'offset':0x14d8,'value':'index'}],
        'sourceIdentityOrGenerationWritten':False,'poolMembershipEstablished':False},
      'attributePrepare':{'entry':0x606d74,'implemented':False,'parentOffset':0x1c0,
        'orderedOperations':[
          {'offset':0xa90,'width':8,'value':'owner argument'},{'offset':0,'width':0x7cc,'value':'zero-fill'},
          {'offset':0x9c0,'width':4,'value':0},{'offset':0x9c4,'width':4,'value':0},
          {'offset':0x9c8,'width':4,'value':'zero-fill'},{'offset':0xc18,'width':0x40,'value':'zero-fill'},
          {'offset':0xc58,'width':0x50,'value':'zero-fill'},{'offset':0xca8,'width':0x2c,'value':'zero-fill'},
          {'offset':0xb28,'width':0x28,'value':'zero-fill'},{'offset':0xb50,'width':4,'value':0},{'offset':0xb54,'width':4,'value':-10},
          {'call':0x616e26,'offset':0x9d0},{'call':0x616e26,'offset':0xa00},
          {'offset':0xcd4,'width':1,'value':1},{'offset':0xa60,'width':4,'value':-1},
          {'offset':0xa64,'width':4,'value':0},{'offset':0xa68,'width':4,'value':0},
          {'call':0xb1723c,'offset':0xa70,'owner':'same owner argument','returnValueIgnored':True}],
        'treeClearChain':[0x616e26,0x617e06,0x617adc,0x61971a],
        'treeNodeDestructionAndAllocatorNotRestored':True,
        'eventOwnerAttach':{'entry':0xb1723c,'oldOwnerOffset':0x10,'ifNonNull':'return0 with no writes','ifNull':'write argument at+10, clear DWORD+18, return1','nullArgumentAccepted':True},
        'attributeAndEventOwnersCanDifferBecauseAttachReturnIgnored':True,
        'cannotInferAllContainersEmptyOrConstructed':True},
      'attributeReset':{'entry':0x606ee2,'implemented':False,'firstCall':{'site':0x606efb,'target':0x60df58,'flag':1},
        'firstCallListOffset':0xa98,'firstCallFlag1SkipsFlagClearAndEffectBranchOnly':True,
        'otherListOffsets':[0xac8,0xb58],
        'listIteration':{'getFirst':0x4f23a8,'getFirstCallee':0x4f230c,'sentinelTest':'this+8 nonnull AND (this+8)+8 nonnull',
          'nodeNonzeroFlagOffset':0x36,'flagClearBeforeCallback':True,
          'effectCall':0x710bfe,'effectCallArguments':['g_GlobalFunction+0x38','owner at attribute+a90','node+0x3c','sign-extended int8 node+0x34','int32 node+0x18','int32 node+0x38',1,0,0],
          'unlink':0x4f2344,'unlinkNeighborOffsets':[8,16],'unlinkClearsBothNodeLinks':True,'afterUnlink':'node virtual slot+8 call',
          'deletionCanHaveExternalEffects':True},
        'afterListsZeroFill':{'offset':0,'width':0x7cc,'thenDwordOffset':0x2f8,'thenValue':10},
        'containerOperationsAfterLists':[
          [0xb88,0x4f3a26],[0xbb8,0x4f3a26],[0x7d0,0x4f3a26],[0x800,0x4f3a26],[0x830,0x4f3a26],[0x860,0x4f3a26],
          [0x890,0x4f4ace],[0x8a0,0x4f5034],[0x8b8,0x4f5034],[0x8d0,0x4f5034],[0x8e8,0x616e40],[0x900,0x616e64],
          [0x930,0x616e7e],[0x960,0x616e7e],[0x990,0x616e7e],[0xa30,0x616e98],[0x9d0,0x616e26],[0xa00,0x616e26]],
        'finalEventCleanup':{'entry':0xb1727a,'offset':0xa70,'nullOwnerEarlyReturn':True,
          'beforeIteration':'clear DWORD+18 then owner QWORD+10','perNonNullValue':'read uint16 at value+22; call b185a0 with KNpcEvent2Magic::ms_sMagicValueSetFactory',
          'finalContainerClear':0xb1ea7c,'factoryReleaseOrCleanupNotRestored':True},
        'attributeOwnerAtA90DirectlyCleared':False,'noFullReadWriteClosureClaimAcrossOpaqueCalls':True},
      'nameEvidence':{'customNodeVtable':'_ZTVN13KNpcAttribute16KCustomStateNodeE','vtableAddress':0x1c227e0,
        'destructorEntries':[0x6172a8,0x6172ea],'doesNotProveEveryRuntimeNodeHasThisType':True,
        'noExactDynamicMethodNamesForThreeImplementedEntries':True},
      'managedNewPolicies':['unknown observations distinct from explicit null/zero','managed reference identity, never native pointer emulation',
        'immutable snapshots, reference target intentionally not cloned or mutated','single-owner usage; no thread-safety claim',
        'fragment self-reference identifies finite local state only','all int32 index bit patterns accepted here, no pool admission claim'],
      'boundaries':{'npcConstructorComplete':False,'npcResetComplete':False,'attributeCleanupComplete':False,'templatePreparationComplete':False,
        'authenticationOrWorldRegistration':False,'heartbeatBinding':False,'nativeOrLuaExecuted':False,'worlddbUsed':False,'credentialsOrPlayerSaveRead':False}
    }
    return json.dumps(data,indent=2)+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'))
    p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    text=build(a.elf,a.network_verifier);path=ROOT/'docs/gs-foundation/actor-subobjects/evidence/actor-subobjects-contract.json'
    if a.write:path.write_text(text)
    elif path.read_text()!=text:raise ValueError('actor subobject evidence mismatch')
    print(f'PASS {len(FUNCTIONS)} whole functions, {len(CHECKS)} spans, {len(CALL_INVENTORY)} exact call instructions, imports and node vtable; static only')
if __name__=='__main__':main()
