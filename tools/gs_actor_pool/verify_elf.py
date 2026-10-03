#!/usr/bin/env python3
"""Static GS segmented actor-pool evidence; never loads native executable code."""
import argparse,hashlib,importlib.util,json,os,struct,sys
sys.dont_write_bytecode=True
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
PIN="ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf"
CHECKS={4917052: ('ba2c010000be080700004889c7e862a40000', 'player setup total1800 block300'),
 4917396: ('8b4808ba6766666689c8f7eac1fa0289c8c1f81f29c2', 'NPC block size signed configured maximum divided10'),
 4930413: ('8b800cef12008d5001488b054ba99d0189900cef1200488b053ea99d018b800cef120083c00125ff07000085c0751d488b0525a99d018b800cef12008d5001488b0515a99d0189900cef1200',
           'identity increment then skip new low11 bits7ff, uint32 wrap'),
 4930496: ('8b800cef1200c9c3', 'returns raw identity bits'),
 4959182: ('488b45f88b55f4895008488b45f88b55f089500c8b45f489c2c1fa1ff77df089c2488b45f8895010',
           'player pool offsets8 total,c block,10 floor quotient'),
 4959944: ('488b45f88b55f4895008488b45f88b55f089500c8b45f489c2c1fa1ff77df089c2488b45f8895010', 'NPC pool same dimensions'),
 4961337: ('837df4007825488b45f88b40083b45f47e19488b45f8488b008b55f44863d248c1e2034801d0488b00eb05b800000000c9c3',
           'NPC raw pointer lookup signed bounds only'),
 4963266: ('488b45a88b400c0faf45a483c0018945b4', 'player block first index=block*stride+1'),
 4963315: ('488b45a88b400c83e8014863d84869c3d22501004883c00148c1e0034889c7', 'player block stride-1 object allocation'),
 4963549: ('488b45c0488b55b8488910488345c008488145b8902e09008345cc01488b45a88b400c3b45cc0f9fc084c075d3',
           'player pointer publication stride92e90'),
 4963919: ('488b45f88b40084898488d14c500000000488b45f8488b00be000000004889c7e8f4f3f8ff',
           'player whole pointer table zeroed at initialization'),
 4966368: ('488b45a88b400c0faf45a483c0018945b4', 'NPC block first index=block*stride+1'),
 4966417: ('488b45a88b400c83e8014863d84869c3460300004883c00148c1e0034889c7', 'NPC block stride-1 object allocation'),
 4966651: ('488b45c0488b55b8488910488345c008488145b8301a00008345cc01488b45a88b400c3b45cc0f9fc084c075d3',
           'NPC pointer publication stride1a30'),
 4966879: ('488b45c88b400c488b55c8488b52188b4ddc4863c948c1e1044801ca89c64889d7e8bd45aa00',
           'NPC each block dense permutation initialized with block stride'),
 4967021: ('488b45f88b40084898488d14c500000000488b45f8488b00be000000004889c7e8d6e7f8ff',
           'NPC whole pointer table zeroed at initialization'),
 5026820: ('488b45c84889c7e8baeafeff89c2488b45c089d64889c7e858940000', 'Player identity copied from associated NPC'),
 5026870: ('488b45c04889c7e8b21a010089c2488b45c889d64889c7e850940000', 'NPC13c receives Player index'),
 5026898: ('488b5dc0488b45c84889c7e85a940000898378010000488b45c0488b55c848899080010000', 'Player178 index and180 pointer association'),
 5064835: ('488b45f88b55f4895008c9c3', 'write core identity+8'),
 5066567: ('837df4007825488b45f88b40083b45f47e19488b45f8488b008b55f44863d248c1e2034801d0488b00eb05b800000000c9c3',
           'player raw pointer lookup signed bounds only'),
 5066767: ('837de4000f8ec9000000488b45e88b40083b45e40f8eb9000000', 'NPC local release index range'),
 5066803: ('8b45e489c2c1fa1ff77ddc8945f8488b45e88b480c8b45e489c2c1fa1ff7f98955fc', 'NPC quotient/remainder select block'),
 5066872: ('85c00f95c084c07461', 'NPC release requires active membership'),
 5066945: ('85c00f94c084c07411488b45e88b40148d5001488b45e8895014b801000000eb05b800000000c9c3', 'NPC count-zero bookkeeping and return'),
 5070791: ('488b45d88b400c83e8013b45ec746f488b45d8488b008b55e04863d24883c20148c1e2034801d0488b004885c07441',
           'NPC full block skip and first pointer presence'),
 5070903: ('837de4ff75098b45e88945e4eb01', 'first missing block remembered'),
 5070953: ('837de4ff744e8b55e4488b45d889d64889c7e84867feff85c00f95c084c07434', 'missing block construction only after full scan'),
 5071037: ('b8000000004883c4285bc9c3', 'NPC no candidate returns0'),
 5071121: ('488b45d88b400c83e8013b45ec746f488b45d8488b008b55e04863d24883c20148c1e2034801d0488b004885c07441',
           'player full block skip and presence'),
 5071283: ('837de4ff744e8b55e4488b45d889d64889c7e8e059feff85c00f95c084c07434', 'player deferred construction'),
 5093642: ('488b45e8c7807801000000000000488b45e848c7808001000000000000', 'player cleanup clears NPC index and pointer'),
 5093927: ('488b45e8c7400c00000000', 'player reset index0'),
 5094097: ('488b45e8be000000004889c7e8968dffff', 'player reset identity0'),
 5099281: ('488b45f88b55f489500c488b45f88b55f48990605f0000488b45f88b55f48990b85f0000c9c3', 'player index+c and embedded node copies'),
 5190530: ('488b45f8488b15a3729901488d5210488910488b45f84883c0104889c7e82a218900c9c3',
           'KCoreObject base ctor vtable+opaque subobject only, no direct8/c initialization'),
 5937887: ('488b45d8c7400800000000', 'NPC reset identity0 before pool release'),
 5956605: ('488b45f88b55f489500c488b45f88b55f4899008010000', 'NPC index+c and108'),
 5956654: ('488b45f88b55f48990d8140000c9c3', 'NPC node index14d8'),
 7196640: ('488b45d84889c7e8deceddff3b45e40f94c084c0741f8b45e0ba0100000089c6488b05c1147b01488d7828e814d3deffe9c2000000',
           'delayed deletion equality gate then opaque cleanup')}
FUNCTIONS={4930398: (4930504, '1daa74623503791a1a6f5a97f2d18e6fed8428511586128e907122c7bce543fe'),
 4959152: (4959317, '7e8c6ace745b75ca01f3778d8754a74d0a378f99178440351d43b65b735cc4ae'),
 4959914: (4960079, 'a9a0e990a581fe8c335802c1ca5b8532267fce9c4b1a967ae223f71acc35b5c2'),
 4961326: (4961387, '12926e35fced528c0574c33cc8b0effd90af68ad36b0db2a366bcf8fbd92c2a1'),
 4962966: (4963242, '32b837e910951af61a55577b96a4d1de30caff04be0a4a7ff15c0863a3f51896'),
 4963242: (4963638, '013f52fb788409467903a62bbd9d90dc3f8c73e8de2e8bbc8a126a0284b3819a'),
 4963638: (4963864, '1d6e33517b48b31136da64c4a836a26c1790ed8617d14f4beb10f3b17d29302b'),
 4966068: (4966344, '110fd8fa347bc509877c3110037c156147b7c2f9b6814d982ce3fdc005a5254a'),
 4966344: (4966740, '66bb6998edba93622a7598c6e7b72f6521ddb6db279e6039b2292ef8f1af8e31'),
 4966740: (4966966, '68ff80ba24b1a097073051abe1a987000ceca2a25a38582e7b62a6ea450f15ad'),
 4970800: (4971155, '90f0748088a87c8f62d357a5683df217ce26caa849db6c577b58be24dfdb3102'),
 4971868: (4972223, '84dd712df8fe5aa8e9cce2e8edb938b45bbda1ac19a348050a7e1ccff971c03b'),
 5064824: (5064847, '6cb595316107fe7105accd607ed5581e6ca98c4499974422abe52a12d4aa3bc3'),
 5064892: (5064909, '5f96364033028853ba0094e21e567125dfb68a91bdf7c4cca962a477657bb1f1'),
 5066556: (5066617, '12926e35fced528c0574c33cc8b0effd90af68ad36b0db2a366bcf8fbd92c2a1'),
 5066752: (5066985, '04a4d3ba10313f0fd7f039e0a81d9bdb8f3206dff6ace9818c6ee2571a944743'),
 5067062: (5067295, '9d1461ac55f94083bb9cd8ef5b2bb9d3b44ef64b01c6cdb128c7eec2f544a61e'),
 5070720: (5071049, 'f492e94c0d16c51bfd9f3a06fddc3c74906b0acd7d5a096ef70b11eb9f6f44d1'),
 5071050: (5071379, '79d2d9fcebebb67b3299be15018e9092c26a98dbad0282f1708f78a8f9d07243'),
 5099270: (5099319, 'd333ce326535037a5cf4fbf4fa2ab544fd48633a9a4972bf590511b50108f93e'),
 5190518: (5190566, 'c6e2c444ef9fd686205eb53bb2b4df43afd0e5d9d8a19a29ff447cd02402a72c'),
 5956590: (5956669, '567257d41ac2d621a197503d9862144f74f2c54e28e9cecfc8ccfedbd0114e9b'),
 16125890: (16126093, '1d78d0fec7e53198f8f723d4eb754f254019486a5415ec77a49305c3eb5b2ced'),
 16126094: (16126398, 'f14390455bd0938ff65e6efcf30012d11f8b69587309b244c100efa62c2ba47e'),
 16126766: (16126853, 'd083c14eb9c63f7a64280194024d631861773f70f7de22b4cd6ab9b5bf30d9d9'),
 16126854: (16126954, '5dc114f1de2436e64105c93006af716b52ccc8060ae07ffc6144a9a7f5320e3e')}
CALLS={4917065: 4959152,
 4917447: 4959914,
 4959266: 4963242,
 4960028: 4966344,
 4963128: 4970800,
 4963382: 5083152,
 4963810: 16125890,
 4966230: 4971868,
 4966484: 5935004,
 4966912: 16125890,
 4972109: 5935612,
 5022951: 5066714,
 5022963: 5937548,
 5022990: 5066752,
 5023664: 5092830,
 5023691: 5067062,
 5023711: 5022500,
 5024300: 5067296,
 5024422: 5956590,
 5024434: 5028658,
 5024450: 5064824,
 5024491: 5065816,
 5024538: 5952502,
 5026597: 5067474,
 5026691: 5099270,
 5026800: 5024246,
 5026843: 5064824,
 5026893: 5064866,
 5028680: 4930398,
 5066867: 16126766,
 5066911: 16126094,
 5067177: 16126766,
 5067221: 16126094,
 5067319: 5070720,
 5067497: 5071050,
 5070890: 16126854,
 5070971: 4966344,
 5071027: 16126854,
 5071220: 16126854,
 5071301: 4963242,
 5071357: 16126854,
 5083174: 5190518,
 5094109: 5064824,
 5935026: 6289912,
 6289934: 5190518,
 7196683: 5022500}

def build(elf_path,reader_path):
    spec=importlib.util.spec_from_file_location('gs_actor_pool_reader',reader_path)
    v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
    v.require(v.PIN==PIN,'reader pin mismatch');e=v.Elf(elf_path);require=v.require
    for a,(b,_) in CHECKS.items():require(e.read(a,len(bytes.fromhex(b))).hex()==b,f'instruction mismatch {a:x}')
    functions=[]
    for a,(end,expected) in FUNCTIONS.items():
        actual=hashlib.sha256(e.read(a,end-a)).hexdigest();require(actual==expected,f'function hash mismatch {a:x}')
        functions.append(dict(entry=a,endExclusive=end,sha256=actual,exactDynamicSymbols=[s['symbol'] for s in e.symbols if s['address']==a]))
    for a,t in CALLS.items():
        b=e.read(a,5);require(b[0]==0xe8 and a+5+struct.unpack('<i',b[1:])[0]==t,f'call mismatch {a:x}')
    for got,name in {0x1e8e4c8:'g_GlobalVariable',0x1e8a630:'_ZTV11KCoreObject',0x1e8d9e0:'_ZTV7KPlayer',0x1e8c0e0:'_ZTV4KNpc',0x1e8c438:'_ZTV10KCharacter'}.items():
        r=e.relocations[got];require(r['symbol']==name and r['type']==6 and r['addend']==0,'global or vtable relocation mismatch')
    report={
      'schemaVersion':1,'authority':'GS_STATIC_ELF_ONLY_WITH_EXPLICIT_NEW_MANAGED_SAFETY','elfSha256':PIN,
      'functions':functions,'instructionChecks':[dict(address=a,bytes=b,meaning=m) for a,(b,m) in CHECKS.items()],
      'directCalls':[dict(address=a,target=t) for a,t in CALLS.items()],
      'pool':{'playerGlobalOffset':0x12a9e0,'npcGlobalOffset':0x12a9e8,'pointerTableOffset':0,'totalIndexLimitOffset':8,
        'blockStrideOffset':12,'blockCountOffset':16,'blocksIndexHelpersOffset':24,'nativeBlockCount':'signed total / stride truncates',
        'reservedIndices':'every block base index b*stride; not just0','usableCount':'floor(total/stride)*(stride-1)',
        'playerSetup':[1800,300],'playerUsableIndices':1794,'npcSetup':'configured maximum and signed maximum/10; no current config values read',
        'lookupChecksActiveMembership':False,'lookupCanReturnInactiveConstructedObject':True,
        'allocation':'scan all blocks ascending; prefer first constructed nonfull block; remember first missing; only construct if none constructed has space',
        'nativeConstructionBeforeSlotConsumption':True,'allocationExpandsIndexLimit':False,
        'blockObjectStrides':{'Player':0x92e90,'NPC':0x1a30},'stridesDoNotImplySingleContiguousWholeRegistry':True,
        'release':'membership checked, dense swap-with-last, decrement; no pointer clearing or entity cleanup in index helper',
        'managedMissingBlockConsumesSlot':False,'managedMissingBlockConsumesIdentity':False,
        'managedAutomaticallyConstructsObjects':False,'managedSupportedDimensions':'total>=stride>=2; exact divisibility; total<=1,000,000 (NEW guards)'},
      'identity':{'rawOffset':8,'rawIndexOffset':12,'stepEntry':0x4b3b5e,'counterOffset':0x12ef0c,
        'step':'n=uint32(old+1); if uint32(n+1)&0x7ff==0 then n=uint32(n+1); return n',
        'skipsResultLow11Bits':0x7ff,'skipsZero':False,'initialCounterValueReadOrSupplied':False,
        'playerCopiesAssociatedNpcIdentity':True,'globallyUniqueClaim':False,'managedGenerationIsSeparateNewGuard':True},
      'creation':{'implemented':False,'npcOrder':['reserve local index','5ae3ee writes+c/+108 and opaque+118 helper then+14d8','4cbb32->4b3b5e identity','4d4878 writes+8','identity-to-index map update','unrestored template/world initialization'],
        'playerOrder':['reserve Player index','opaque4dacd6 reset','4dcf06 writes+c/+5f60/+5fb8','opaque caller data and NPC creation','copy NPC+8 to Player+8','NPC+13c=Player index','Player+178=NPC index and+180=pointer'],
        'baseConstructorDirectIdentityOrIndexInitialization':False},
      'cleanup':{'implemented':False,'npcOrder':['optional world/region effects','remove identity mapping','5a998c reset including identity0','4d5000 release index'],
        'playerOrder':['opaque world/events/maps effects','cache associated NPC index','4db5de reset including identity0/index0/association0','4d5136 release Player index','4ca324 associated NPC cleanup'],
        'delayedNpcDelete':'command1001 obtains raw index pointer; compares current+8 with queued arg2; equality reaches opaque4ca324',
        'nativeDelayedGateNullGuard':False,'managedNullGuard':'NEW MissingObject result','equalityDoesNotProveCleanupExecuted':True},
      'boundaries':{'nativeCodeExecuted':False,'worlddbUsed':False,'actualSessionOrCredentialValuesRead':False,
        'networkOrAuthenticationBinding':False,'entityConstructionOrCleanupImplemented':False,'heartbeatBinding':False,
        'pureIndexStorageImplemented':True,'identityArithmeticImplemented':True,'identityGateOnlyImplemented':True}
    }
    return json.dumps(report,ensure_ascii=False,indent=2)+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'))
    p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
    p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    text=build(a.elf,a.network_verifier);path=ROOT/'docs/gs-foundation/actor-pool/evidence/actor-pool-contract.json'
    if a.write:path.write_text(text)
    elif path.read_text()!=text:raise ValueError('actor-pool evidence artifact mismatch')
    print(f'PASS pinned ELF: {len(FUNCTIONS)} bounded function hashes, {len(CHECKS)} instruction spans, {len(CALLS)} calls, 5 global/type relocations; static only')
if __name__=='__main__':main()
