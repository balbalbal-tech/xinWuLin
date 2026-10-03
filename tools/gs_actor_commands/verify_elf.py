#!/usr/bin/env python3
"""Verify compact GS actor-command/queue evidence as bytes; no native execution."""
import argparse,hashlib,importlib.util,json,os,struct
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
CHECKS={6138356: ('488b45f84889c7e82a010000c9c3', 'constructor-like helper calls cursor-only reset'),
 6138392: ('0fb640783c047f67', 'signed byte count greater than4 returns null'),
 6138404: ('0fb640790fbed0488b45e80fb640780fbec08d0c02ba6766666689c8f7ead1fa89c8c1f81f29c289d0c1e00201d089ca29c28855ff',
           'signed head+count modulo5 tail calculation'),
 6138461: ('0fb640788d5001488b45e8885078', 'count increments before returning writable slot'),
 6138479: ('480fbe55ff4889d04801c04801d048c1e003488d0401eb05b800000000c9c3', 'slot index times24 and full null return'),
 6138522: ('0fb6407884c07e23488b4df8488b45f80fb64079480fbed04889d04801c04801d048c1e003488d0401eb05b800000000c9c3',
           'peek: signed count positive, head times24, otherwise null'),
 6138588: ('0fb6407884c07e44488b45f80fb640790fbec0488b4df84863d04889d04801c04801d048c1e003c7040800000000',
           'pop: positive count, only clear first DWORD of old head'),
 6138646: ('488b45f80fb640788d50ff488b45f8885078c9c3', 'pop count decrement'),
 6138674: ('488b45f8c6407800488b45f8c6407900c9c3', 'clear count and head only'),
 6138704: ('0fb640798d5001488b45f8885079488b45f80fb64879ba6700000089c8f6ea66c1e80889c2d0fa89c8c0f80728c289d0c1e00201d089ca28c2488b45f8885079c9c3',
           'head byte increments and modulo5 wraps'),
 6123238: ('0fb640780fbec0c9c3', 'signed byte count accessor'),
 6700114: ('0fb640053c1a0f84a1000000', 'queued packet handler rejects kind0x1a'),
 6700130: ('8b400e8945e4c745e800000000c745ec00000000488b45c80fb640053c037516488b45c88b40128945e8488b45c88b40168945eceb1b488b45c80fb640053c02750f488b45c88b400e25ffff00008945e4',
           'queued operands: extra fields for3, mask low16 for2'),
 6700211: ('488b45c88b480a488b45c88b5006488b45c80fb640050fb6d8448b45e88b7de4488b45d8c744241000000000c7442408000000008b75ec8934244589c14189f889de4889c7e8558df4ff',
           'queued handler six word argument mapping and false optional flags'),
 6700410: ('488b45d88b400e48984889c6488b45d88b400a48984889c1488b45d88b400648984889c2488b45d80fb640050fb6d8488b45e8c704240000000041b9000000004989f089de4889c7e8e973f4ff',
           'immediate three packet DWORDs signextended and direct call'),
 5950080: ('8b8048140000250000100085c00f8541020000', 'queued admission raw flag0x100000 suppresses'),
 5950134: ('85c00f94c084c00f8514020000', 'failed validation suppresses before slot reserve'),
 5950217: ('837dc408740d837dc4097407b801000000eb05b80000000084c00f85b1010000', 'owner flag40000 skips all except kinds8/9'),
 5950396: ('488b45c88b80001300008945b4837dc4087406837dc4097512488b45c848054c1400004889c7e843df0200',
           'conditional operand rewrite then kinds8/9 clear queue'),
 5950498: ('48054c1400004889c7e8dcdd0200488945e048837de0000f849c000000', 'reserve at NPC+144c and full early exit'),
 5950527: ('488b45e08b55c48910488b45e08b55c0895004488b45e08b55bc895008488b45e08b55b889500c488b45e08b55b4895010488b45e08b5510895014',
           'six complete DWORD stores in slot offsets0..14'),
 5950611: ('8b804814000089c281e2fffff7ff488b45c8899048140000', 'successful enqueue conditional clear of raw bit0x80000'),
 5950664: ('488b45c88990e4180000', 'successful enqueue stores frame to NPC+18e4'),
 5950727: ('8b804001000083f8057506837d9409750f488b45988b804001000083f806750ab800000000e9bb060000837d94087406837d9409750ab801000000e9a5060000',
           'validation initial state5/6 rules and kind8/9 short circuit'),
 5950812: ('8b459483f81c77764898ba010000004889d389c148d3e34889d82500c002144885c0745a',
           'conditional unsignedkind<=28 and command mask1402c000'),
 5951041: ('c1f80683f8020f94c084c07422837d9412741c837d94057416837d940b7410837d940a740ab800000000e97c050000',
           'shifted attr a8 equals2 exception command IDs'),
 5951111: ('83e00885c00f95c084c0742e837d94127428837d94187422837d9419741c837d94057416837d940b7410837d940a740ab800000000e92b050000',
           'attr c1 bit8 exception command IDs'),
 5951223: ('c1f80683f8037507b801000000eb05b80000000084c0740ab800000000e9d3040000',
           'shifted attr a8 classification rejection branch'),
 5951336: ('837d94027406837d9417750ab801000000e96e040000b800000000e964040000',
           'query17 permits only kind2 or17 after preceding checks'),
 5951371: ('83f803746183f8037f0e83f8020f842d030000e94404000083e80683f8010f8738040000488b4598',
           'command branch selection for2/3/6/7'),
 5951439: ('85c07e07b801000000eb05b80000000084c00f84fc030000b800000000e9fb030000', 'commands6/7 require empty queue and state0'),
 5952207: ('8b805c01000083f803750ab800000000e908010000', 'kind2 raw actorKind3 rejection'),
 5952487: ('b8010000004881c4880000005bc9c3', 'validator final numeric1 is a local validation result only'),
 5943792: ('8b8048140000250000000485c0740ab800000000e93b180000', 'immediate raw flag4000000 rejection differs from queued flag'),
 5943863: ('8b804001000083f8057412488b8578feffff8b804001000083f806751c83bd74feffff0d750983bd54feffff00750ab800000000e9d4170000',
           'immediate state5/6 conditional kind13 path with extra flag'),
 5943937: ('488b8578feffff8990e4180000488b8578feffff4889c7e8c52c0200',
           'immediate timestamp and sideeffect precede command switch'),
 5960687: ('48837db800741e488b55b8488b45a84889d64889c7e8e5f5ffff85c07407b801000000eb05b80000000084c00f84e7060000',
           'consumer first opaque predicate may retain head without pop'),
 5960741: ('488b55b8488b0a488988f0120000488b4a08488988f8120000488b521048899000130000488b45a848054c1400004889c7e871b60200',
           'consumer copies24bytes into active fields then pops before later checks'),
 5960857: ('85c00f95c084c00f8465060000', 'later consumer predicate can fail after pop'),
 4955898: ('8b80380100002500020000c9c3', 'NPC classification raw flags at138 mask200'),
 4955924: ('8b803c010000c9c3', 'associated player numeric reference at13c'),
 5065362: ('488b052f9a9b018b401cc9c3', 'stamp helper reads global logical frame+1c')}
FUNCTIONS={6138344: (6138370, '2b40fcc83b5fcc71fb5502b74d3502f520e665041e98c364a921ef72beeeab2e'),
 6138380: (6138510, '8a0922ce805da48fd0e31e6a8804d88b78ee172f2cf5eb7bf506275ed1daa6af'),
 6138510: (6138572, 'eb474d33615540af85f9862c3e433057ef4b5224bc32c51bec6dbf64f78eef87'),
 6138572: (6138666, 'e2738f7d192e5990c976635eaa80e2e05941798b314250ae40e3a3769d371574'),
 6138666: (6138692, 'ca3ce7063a33796698057a5a3c6a6df7c2b26d5c3f35c90fdfafd1121ef3a9c8'),
 6138692: (6138770, 'e5d9c74731c22cb1a28248fda536fb1c55831f5da187f9db56c3b6d61d644dd5'),
 6123226: (6123247, '7d65a1a53beea05ea164897f142c7733a0ff9d6fa250a171a2e2fd5231514f50'),
 5950034: (5950690, '721a7fa1430049e125f537f71ff8f7c25deeec5f7974210da06d29e6de0d4858'),
 5950690: (5952502, '75b30480248760e5354485427a6b24c4e6ee8f55225339adb2db61f2f5028208'),
 6699988: (6700295, '709343ac20e834977bfdfd335ca9967a5e226e6ab44810b569eb8c456f6defb9'),
 6700296: (6700494, 'a3e6f5e00873ad9118a93a3d537f87d21f820a4d6f0987cd7cd06774505b26af')}
SYMBOLS={'_ZN16KProtocolProcess18C2S_NpcCommandSyncEiPhi':(0x663bd4,307),
         '_ZN16KProtocolProcess23C2S_NpcImmedCommandSyncEiPhi':(0x663d08,198)}
CALLS={0x5da9fb:0x5dab2a,0x5dab11:0x5dab44,0x663cf8:0x5aca52,0x663dc2:0x5ab1b0,
       0x5acab1:0x5acce2,0x5acae4:0x4d4f3c,0x5acb00:0x4d49b8,0x5acbe2:0x5dab2a,
       0x5acc19:0x5bb940,0x5acc2b:0x5daa0c,0x5accb2:0x5cdf62,0x5accc1:0x4d4a8a,
       0x5acfca:0x5d6eda,0x5ab218:0x4d4906,0x5ab27a:0x4d4a8a,0x5ab298:0x5cdf62,
       0x5af3e6:0x5daa8e,0x5af404:0x5ae9ee,0x5af456:0x5daacc,0x5af494:0x5ae43e,
       0x5afa98:0x64935a,0x5afb01:0x64935a}

def build(elf_path,reader_path):
    spec=importlib.util.spec_from_file_location('gs_actor_command_reader',reader_path)
    v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v);v.require(v.PIN==PIN,'reader pin mismatch')
    e=v.Elf(elf_path);require=v.require
    for a,(code,_) in CHECKS.items():require(e.read(a,len(bytes.fromhex(code))).hex()==code,f'instruction mismatch {a:x}')
    functions=[]
    for a,(end,expected) in FUNCTIONS.items():
        actual=hashlib.sha256(e.read(a,end-a)).hexdigest();require(actual==expected,f'function hash mismatch {a:x}')
        functions.append({'entry':a,'endExclusive':end,'sha256':actual,'exactDynamicSymbols':[s['symbol'] for s in e.symbols if s['address']==a]})
    for a,t in CALLS.items():
        b=e.read(a,5);require(b[0]==0xe8 and a+5+struct.unpack('<i',b[1:])[0]==t,f'call mismatch {a:x}')
    for name,shape in SYMBOLS.items():
        s=e.named(name);require((s['address'],s['size'])==shape,'original handler symbol mismatch')
    for op,size in [(0x23,-1),(0x24,18)]:require(struct.unpack('<i',e.read(0x1e98620+(op-0x1f)*4,4))[0]==size,'selected frame table mismatch')
    mask=0x1402c000
    report={
      'schemaVersion':1,'authority':'GS_STATIC_ELF_ONLY_WITH_EXPLICIT_NEW_MANAGED_SAFETY','elfSha256':PIN,
      'functions':functions,'instructionChecks':[{'address':a,'bytes':b,'meaning':m} for a,(b,m) in CHECKS.items()],
      'directCalls':[{'address':a,'target':t} for a,t in CALLS.items()],
      'queue':{'npcOffset':0x144c,'capacity':5,'slotStride':24,'wordOffsets':[0,4,8,12,16,20],
        'countByteOffset':0x78,'headByteOffset':0x79,'nativeCountAndHeadReadAsSignedByte':True,
        'reserveEntry':0x5daa0c,'peekEntry':0x5daa8e,'popEntry':0x5daacc,'clearEntry':0x5dab2a,'advanceEntry':0x5dab44,
        'fullRule':'signed count >4 returns null; valid initialized domain0..5',
        'tailRule':'(signed head + signed count) %5, then count++ before pointer return',
        'slotAddressRule':'queue +24*tail','expandOrOverwriteWhenFull':False,
        'popRule':'if signed count>0: clear only old head word0; head=(head+1)%5; count--',
        'clearRule':'count=0,head=0; no slot write','unknownOriginalTypeOrMethodNames':True},
      'packetMapping':{
        'queued':{'originalSymbol':next(iter(SYMBOLS)),'opcode':0x23,'applicationLengthRule':'variable; handler does not recheck length',
          'kindByteOffset':5,'rejectedKind':0x1a,'word0':'zero-extended kind byte',
          'word1':'int32 packet+6','word2':'int32 packet+10','word3':'int32 packet+14, except kind2 masks low16',
          'word4':'kind3 int32 packet+18; otherwise0; upper admission may overwrite under opaque condition',
          'word5':'kind3 int32 packet+22; otherwise0','minimumReadBytesNonRejectedKind':18,'minimumReadBytesKind3':26},
        'immediate':{'originalSymbol':list(SYMBOLS)[1],'opcode':0x24,'fixedApplicationBytes':18,
          'entry':0x5ab1b0,'packetOperandsSignExtendedTo64':True,'usesThisQueueAdmissionPath':False}},
      'upperAdmission':{'entry':0x5aca52,'implemented':False,'initialNpcFlagsOffset':0x1448,'initialForbiddenMask':0x100000,
        'validationEntry':0x5acce2,'notPureBecauseOpaqueSideEffects':True,'associatedPlayerReferenceOffset':0x13c,
        'associatedPlayerMask':0x40000,'maskExceptionKinds':[8,9],'queueClearKindsAfterAdmission':[8,9],
        'postEnqueueFrameStampOffset':0x18e4,'stampSource':'g_GlobalVariable+0x1c via0x4d4a8a',
        'preFullCheckMayHaveOpaqueEffects':True,'validationCommandMaskKinds':[i for i in range(29) if mask&(1<<i)]},
      'consumer':{'entry':0x5af3cc,'firstOpaquePredicate':0x5ae9ee,'firstFalseRetainsHead':True,
        'activeCommandCopyOffset':0x12f0,'bytesCopied':24,'popBeforeSecondOpaquePredicate':True,
        'secondOpaquePredicate':0x5ae43e,'laterFalseCanOccurAfterPop':True,
        'popDoesNotProveExecution':True,'schedulingAndBusinessExecutionImplemented':False},
      'managedNewPolicies':['CLR initializes slots to zero; native reset only cursors',
        'whole immutable value copied before count commit; no writable reservation escapes',
        'single-owner serialized use; no cross-thread atomicity promised',
        'private cursor domain0..5/0..4 checked on methods; corrupt raw state cannot be imported',
        'peek/pop return value copies and inspection returns owned arrays',
        'physical stale slots remain explicitly inspectable but absent from pending snapshots',
        'all command kinds and operands are opaque int32 storage; no admission or execution authority'],
      'boundaries':{'nativeCodeOrLuaExecuted':False,'networkPortOrRawPacketAdapter':False,
        'authenticationOrArbiterBypassed':False,'liveActorOrRuntimeBinding':False,'worlddbUsed':False,
        'queueBehaviorImplemented':True,'unknownBusinessCommandsExecuted':False}
    }
    return json.dumps(report,ensure_ascii=False,indent=2)+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'))
    p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
    p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    text=build(a.elf,a.network_verifier);path=ROOT/'docs/gs-foundation/actor-commands/evidence/actor-command-contract.json'
    if a.write:path.write_text(text)
    elif path.read_text()!=text:raise ValueError('actor command evidence artifact mismatch')
    print(f'PASS pinned ELF: {len(FUNCTIONS)} bounded functions, {len(CHECKS)} instruction spans, {len(CALLS)} direct calls, 2 original handler symbols and selected sizes; static only')
if __name__=='__main__':main()
