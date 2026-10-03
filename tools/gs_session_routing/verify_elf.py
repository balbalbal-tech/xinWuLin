#!/usr/bin/env python3
"""Read-only GS session/entity routing contract verifier; never executes native code or reads live state."""
import argparse, hashlib, importlib.util, json, os, struct
from pathlib import Path
ROOT = Path(__file__).resolve().parents[2]
PIN = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
# Only instruction witnesses and fixed metadata; no ticket/key/password data.
CHECKS = {4745523: ('488b85a0feffff89c2', '64-bit received length narrows to low32 for application validator'),
 4745858: ('8b45b883f8040f87360a000089c0488b04c598b03501ffe0', 'unsigned state bound and absolute64 branch table'),
 4745882: ('837dbc000f84070a0000', 'state3 checks associated raw player index only for zero'),
 4746023: ('3c267530488b85a8feffff488945c0488b45c00fb6400184c07430', 'notify opcode/subtype determines raw counter skip'),
 4746098: ('488b85a0feffff89c1', 'length narrowed for core route'),
 4746124: ('41b80000000089de4889c7', 'ordinary registry selection argument is zero'),
 4746244: ('ba0200000089ce4889c7e819500100', 'state1 writes state2 only after opaque success branches'),
 4746359: ('ba0300000089ce4889c7e8a64f0100', 'state2 writes state3 after ack helper'),
 4747634: ('ba0200000089ce4889c7e8ab4a0100', 'state0 opaque branch writes state2'),
 4747745: ('ba0300000089ce4889c7e83c4a0100', 'state0 special unaudited header predicate can write state3'),
 4747950: ('ba0100000089ce4889c7e86f490100', 'state0 opaque dynamic-password branch writes state1'),
 4748073: ('ba0200000089ce4889c7e8f4480100', 'state0 other opaque branch writes state2'),
 4748129: ('ba0000000089ce4889c7e8bc480100', 'state0 loading-failure branch writes state0'),
 4748456: ('90eb1990eb1690eb1390eb1090eb0d', 'state4 and skipped branches converge to normal return'),
 4748484: ('b8010000004881c4600100005b415cc9c3', 'router common return is1, not proof of dispatch'),
 4748530: ('488b45900fb6008845bf807dbf6f770ab800000000e951010000837d9c00740748837d8805770ab801000000e93a010000',
           'extension reads first byte before size guard; high opcode interception'),
 4748594: ('0fb645bf83f871740783f8727434eb47', 'extension only selects71/72; others skip'),
 4751567: ('488b45f80fb6003c220f94c00fb6c0c9c3', 'ack helper only compares packet byte0 with22'),
 4751053: ('48837da0050f85bb000000', 'opcode20 special helper requires exact length5'),
 4751081: ('85c07e1f488b45b88b55b489d64889c7e88a38fdff3d070700007f07', 'opcode20 helper player bounds strictlypositive..0x707'),
 4751241: ('b801000000e9d3000000', 'opcode20 helper also returns1 for skipped invalid player reference'),
 6770650: ('837de000744a488b05e1948101488b80a80713008b55f489d64889c7', 'alternate registry selection at global+0x1307a8'),
 6770730: ('488b0597948101488b80e0a912008b55f489d64889c7', 'ordinary player registry at global+0x12a9e0'),
 6587993: ('48837db8000f8441010000', 'null entity exits gate'),
 6588004: ('488b45b8488b004883c008488b00488b55b84889d7ffd085c00f95c084c00f8491000000',
           'virtual+8 classification predicate; exact method name unknown'),
 6588052: ('8b80fc02000085c07841', 'ordinary entity link field+0x2fc only checked nonnegative'),
 6588074: ('85c07431488b45d8be100000004889c7e8f9c2e8ff85c0751c488b45d8be008000004889c7e8e4c2e8ff85c07507b801000000eb05',
           'ordinary field+8 and flags predicates'),
 6588185: ('488b45b8488b004883c018488b00488b55b84889d7ffd085c00f95c084c07472', 'alternate requires virtual+0x18 nonzero'),
 6588229: ('8b805001000085c07822', 'alternate link field+0x150 must be nonnegative'),
 6588251: ('85c07412488b45b00fb6003c267507b801000000eb05', 'alternate marker nonzero and opcode26 only'),
 6588294: ('f7d88945ec', 'alternate dispatcher index is negated32bits'),
 4955862: ('8b4008c9c3', 'raw nonzero marker is entity+8, unnamed semantics'),
 5065159: ('8b900c7208008b45f421d085c00f95c00fb6c0c9c3', 'flags getter masks player+0x8720c'),
 5099264: ('8b400cc9c3', 'ordinary dispatcher index read from entity+0xc'),
 5065260: ('8b809c010000c9c3', 'alternate index read from entity+0x19c'),
 5066567: ('837df4007825488b45f88b40083b45f47e19488b45f8488b008b55f44863d248c1e2034801d0488b00eb05b800000000c9c3',
           'ordinary pointer registry signedbounds and nullable pointer return'),
 5067755: ('837df4007825488b45f88b40083b45f47e19488b45f8488b008b55f44863d248c1e2034801d0488b00eb05b800000000c9c3',
           'alternate pointer registry signedbounds and nullable pointer return'),
 5189350: ('b801000000c9c3', 'KPlayer vtable+8 implementation returns1'),
 4955842: ('b800000000c9c3', 'KPlayer vtable+0x18 implementation returns0'),
 4955810: ('b800000000c9c3', 'KObserver vtable+8 implementation returns0'),
 4956184: ('b801000000c9c3', 'KObserver vtable+0x18 implementation returns1'),
 6699665: ('48837dc8007416488b45c80fb6003c1f760b488b45c80fb6003c737648',
           'dispatcher null/range guard has no preceding positive length check'),
 6699776: ('0fb655ef488b45d84863d248c1e204488b04024885c00f84b1000000e82f47a60084c00f94c084c00f859e000000',
           'slot existence then external arbiter branch before indirect handler call'),
 6699963: ('8b4dc4488b55c88b75d44889dfffd0', 'handler receives selected index, pointer and length'),
 4832573: ('8b505483c201895054c9c3', 'record+0x54 increments32bits; no time call'),
 4832523: ('8b45f0894258c9c3', 'failure marker setter writes record+0x58'),
 4682498: ('8b4010c9c3', 'clock helper reads outer+0x10'),
 4536525: ('488b9528ffffff8942108b45b4', 'outer+0x10 receives core Breathe return'),
 6796479: ('488b05023081018b401c8d5001488b05f52f810189501c', 'core logical frame+0x1c increments once'),
 6797343: ('488b05a22c81018b401c4881c4980000005bc9c3', 'core returns current logical frame+0x1c'),
 4832680: ('bf00000000e826fcfaff48894340', 'time(NULL) stored as qword at record+0x40'),
 4832724: ('bf00b9f501e818b5fdff894338', 'cached frame stored as dword at record+0x38'),
 4832013: ('8b4048c9c3', 'deadline getter reads record+0x48'),
 4537057: ('837dc8000f8e90010000', 'deadline must be signedpositive'),
 4537082: ('488b9528ffffff8b521039d00f9cc084c00f846a010000', 'deadline expiration uses signed deadline<cached frame'),
 4537555: ('be040000004889c7e876182200', 'maintenance ownership query uses selector4'),
 4537571: ('837dd8ff740c8b45d83b45c40f84ea000000', 'maintenance compares query result to minus1 and current linkID'),
 6772093: ('c785dcfeffff00000000', 'query result initialized0'),
 6773862: ('4883bda8feffff000f84910c00004881bda8feffff07070000760fc785dcfeffffffffffffe9750d0000',
           'selector4 reference0 skips; unsigned above0x707 returnsminus1'),
 6773944: ('4883bd50ffffff000f84450c0000488b8550ffffff8b80fc0200008985dcfeffffe9270d0000',
           'selector4 null player skips, otherwise reads+0x2fc'),
 6777093: ('90e9fa00000090e9f4000000', 'selector4 zero and missing player converge without replacing default0'),
 6777349: ('8b85dcfeffff4881c4580100005bc9c3', 'query returns selected/default result')}
FUNCTIONS = {4745364: (4748501, 'f98cbfd4c1f65d50e8e83aec9722cd43db8b374ca9ce57480b94cb569832da0b'),
 6770624: (6770804, 'd8df0d04d2d8e719775e81a02e6823915ee73831ea86f11c0f11ab118fe99838'),
 6587962: (6588344, 'a4eb4b2e4b006ef2289cac3216d94c3b7b47a7462e20f60ff3d3ae8cd4680782'),
 6699642: (6699988, 'cca29c07206d925d54ddc7de8d12ea1168eb493883eecc30448b821f399e2b23'),
 4751540: (4751584, '0766228af4f89e6de328efae11e4482b689e787db3e83ac7a5e4837970dac67c'),
 5066556: (5066617, '12926e35fced528c0574c33cc8b0effd90af68ad36b0db2a366bcf8fbd92c2a1'),
 5067744: (5067805, '12926e35fced528c0574c33cc8b0effd90af68ad36b0db2a366bcf8fbd92c2a1'),
 4955850: (4955867, 'f57175ac51b9b93d04c5ccf1358c4dc29a4175615516c607610105d2a25de39f'),
 5065144: (5065180, 'fb6a7325f97c0785f3396bc1f2f7a5999913f75dc1f917d206df2179b1c86611'),
 5099252: (5099269, '5f96364033028853ba0094e21e567125dfb68a91bdf7c4cca962a477657bb1f1'),
 5065248: (5065268, 'b69ba22f9b71ec4b1bc249a052ff344ee4fd54444ae1716ee805164a61cf25f0'),
 4682486: (4682503, 'be0aca5d41f829c82f7fa67f3b5006a14a97b14d4780ef1d7147509d134c2abe'),
 4832634: (4832744, '021c1a3ece65ea3117b5d05aed2a9e0e1fe6a93d7098836a50dd849d86d2b6c6'),
 4832532: (4832584, '7a26ce37e063300b1f2377fb1d70f2e787554e68517fa59f1adaff9b09de2468'),
 4744164: (4744252, '07c3bd794e45d517eb61f019eb87525c8d2cbfa7c2ad036440ebc07e94f3e188')}
CHECKS.update({4506705: ('bf00b9f501e82f6d0000', 'main passes singleton address to outer Breathe'),
 4534678: ('4889bdb8feffff', 'Breathe saves same receiver'),
 4534835: ('488b85b8feffff4889c7e826060000', 'Breathe forwards same receiver to MainLoop'),
 4834283: ('bf00b9f501e801affdff83c05a894348', 'OnConnected deadline is cached logical frame plus90')})
CALLS = {
  0x4868cf:0x49bb9c,0x4868e9:0x45b788,0x48691b:0x4874d6,0x486950:0x67b834,
  0x4869bc:0x49bce0,0x486a73:0x4863e4,0x486ad2:0x487eb6,0x486b54:0x49bd14,
  0x486b6d:0x49bd14,0x486b97:0x674fc0,0x486bc1:0x488522,0x486be5:0x488bee,
  0x486c38:0x4880b4,0x486c81:0x49bc2c,0x486c98:0x49bd7a,0x486feb:0x4880e0,
  0x4870a7:0x4863e4,0x487224:0x4889ec,0x4873bd:0x4863e4,
  0x674ff6:0x4d53e0,0x675023:0x64863a,0x675040:0x4d4f3c,0x67506d:0x64863a,
  0x6486a5:0x4b9eca,0x6486ba:0x4d49b8,0x6486cf:0x4d49b8,0x6486f7:0x4dcef4,
  0x64870f:0x663a7a,0x648756:0x4b9eca,0x648781:0x4d4a20,0x64879e:0x663a7a,
  0x663b1c:0x10c8250,0x4863ff:0x49c00e,
  0x44c456:0x45318a,0x45323d:0x453868,0x4538c8:0x67b442,0x49c3f0:0x4772f6,
  0x49bdad:0x44b9d8,0x49bdd9:0x4772f6,0x453ad9:0x49bae4,0x453af5:0x49bae4,
  0x453cdb:0x675556,0x675cac:0x4d4f3c
}
STATE_TARGETS = [0x486fb2,0x486ba1,0x486c18,0x486a9a,0x4874a8]
LABELS = ['PlayerBegin','PlayerInputPassword','PlayerSyncEnd','PlayerPlaying','PlayerExchangingServer']
VTABLES = {'_ZTV7KPlayer':(0x1c20ce0,48,{8:0x4f2ede,24:0x4b9eba}),
           '_ZTV9KObserver':(0x1c20b00,48,{8:0x4b9e9a,24:0x4ba010})}
RELOCATIONS = {0x1e8e4c8:'g_GlobalVariable',0x1e8bb78:'g_ProtocolProcess',0x1e8c9e8:'g_GlobalFunction'}


def build(elf_path, reader_path):
    spec=importlib.util.spec_from_file_location('gs_session_elf_reader',reader_path)
    v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
    v.require(v.PIN==PIN,'reader pin changed');e=v.Elf(elf_path);require=v.require
    for address,(code,_) in CHECKS.items():
        require(e.read(address,len(bytes.fromhex(code))).hex()==code,f'instruction mismatch {address:x}')
    funcs=[]
    for start,(end,expected) in FUNCTIONS.items():
        actual=hashlib.sha256(e.read(start,end-start)).hexdigest()
        require(actual==expected,f'function hash mismatch {start:x}')
        funcs.append({'entry':start,'endExclusive':end,'sha256':actual,
                      'exactDynamicSymbols':[s['symbol'] for s in e.symbols if s['address']==start]})
    for address,target in CALLS.items():
        b=e.read(address,5)
        require(b[0]==0xe8 and address+5+struct.unpack('<i',b[1:])[0]==target,f'call mismatch {address:x}')
    targets=list(struct.unpack('<5Q',e.read(0x135b098,40)))
    require(targets==STATE_TARGETS,'router branch table mismatch')
    pointers=struct.unpack('<5Q',e.read(0x1e8f140,40))
    for pointer,label in zip(pointers,LABELS):require(e.read(pointer,len(label)+1)==label.encode()+b'\0','diagnostic label mismatch')
    vtables=[]
    for name,(address,size,slots) in VTABLES.items():
        symbol=e.named(name);require((symbol['address'],symbol['size'])==(address,size),'original type vtable mismatch')
        for offset,target in slots.items():require(struct.unpack('<Q',e.read(address+16+offset,8))[0]==target,'type predicate vtable slot mismatch')
        vtables.append({'symbol':name,'address':address,'size':size,'addressPoint':address+16,
                        'slots':[{'offset':a,'target':b} for a,b in slots.items()], 'methodNamesRecovered':False})
    globals=[]
    for address,name in RELOCATIONS.items():
        r=e.relocations[address]
        require(r['symbol']==name and r['type']==6 and r['addend']==0,'global relocation mismatch')
        globals.append({'got':address,'symbol':name,'address':r['address']})
    b=e.read(0x44b9d8,6);require(b[:2]==b'\xff\x25','time PLT shape changed')
    got=0x44b9d8+6+struct.unpack('<i',b[2:])[0];r=e.relocations[got]
    require(r['symbol']=='time' and r['type']==7,'time import mismatch')
    case4=0x13ad164+struct.unpack('<i',e.read(0x13ad164+4*4,4))[0]
    require(case4==0x675c66,'ownership query selector4 mismatch')
    lengths={}
    for op,expected in {0x20:5,0x21:97,0x22:1,0x26:6,0x5d:1,0x5e:33}.items():
        actual=struct.unpack('<i',e.read(0x1e98620+(op-0x1f)*4,4))[0]
        require(actual==expected,'selected application length mismatch');lengths[hex(op)]=actual
    result={
      'schemaVersion':1,'authority':'GS_STATIC_ELF_ONLY','elfSha256':PIN,
      'functions':funcs,'instructionChecks':[{'address':a,'bytes':b,'meaning':m} for a,(b,m) in CHECKS.items()],
      'directCalls':[{'address':a,'target':b} for a,b in CALLS.items()],
      'originalTypeVtables':vtables,'globalRelocations':globals,
      'stateTable':{'address':0x135b098,'encoding':'five absolute uint64 VAs',
                    'entries':[{'rawState':i,'target':target,'diagnosticLabel':LABELS[i],'diagnosticStringAddress':pointers[i]} for i,target in enumerate(targets)],
                    'labelsAreNotEnumSymbols':True},
      'selectedApplicationLengths':lengths,
      'inputContract':{'transportDecodeOrIdentifyEstablished':False,'rawEnvelopeInputAllowed':False,
        'nativePacketPointerReadBeforePositiveLengthGuard':True,'rawLinkBoundsAssumedByAccessors':True,
        'routerLengthWidth':64,'ordinaryValidatorAndRouteLengthWidth':32,
        'extensionInterceptBeforeOrdinaryValidatorAndStateSwitch':True,
        'extensionThresholdExclusive':0x6f,'extensionForwardCandidates':[0x71,0x72]},
      'routingOutcomes':[
        {'case':'extension intercepted, including unsupported high opcodes','functionReturn':1,'dispatchDisposition':'no ordinary dispatcher; external forwarding may be attempted','authenticationVerdict':'NOT_ESTABLISHED'},
        {'case':'ordinary application frame invalid','functionReturn':0,'dispatchDisposition':'not attempted; native failure marker and disconnect path','authenticationVerdict':'NOT_ESTABLISHED'},
        {'case':'raw state outside unsigned0..4','functionReturn':1,'dispatchDisposition':'not attempted','authenticationVerdict':'NOT_ESTABLISHED'},
        {'case':'state4','functionReturn':1,'dispatchDisposition':'not attempted','authenticationVerdict':'NOT_ESTABLISHED'},
        {'case':'state3 player reference equals0','functionReturn':1,'dispatchDisposition':'not attempted','authenticationVerdict':'NOT_ESTABLISHED'},
        {'case':'state1 opaque helper not ready/fails or final-sync helper fails','functionReturn':1,'dispatchDisposition':'no ordinary dispatcher','authenticationVerdict':'NOT_ESTABLISHED'},
        {'case':'state2 opcode not22','functionReturn':1,'dispatchDisposition':'not attempted; state unchanged in this branch','authenticationVerdict':'NOT_ESTABLISHED'},
        {'case':'state3 ordinary core call, even if entity/slot/arbiter later declines','functionReturn':1,'dispatchDisposition':'conditional downstream attempt; execution not reported by router','authenticationVerdict':'NOT_ESTABLISHED'}],
      'entityPredicates':{
        'ordinary':{'entityMustExist':True,'virtualPredicateOffset':8,'virtualPredicateNonzero':True,
          'rawMarkerOffset':8,'rawMarkerMustBeNonzero':True,'associationOffset':0x2fc,'associationSignedMinimum':0,
          'rawFlagsOffset':0x8720c,'forbiddenMasks':[0x10,0x8000],'dispatchIndexOffset':12,
          'comparesAssociationWithCurrentLinkId':False,'flagBusinessNamesRecovered':False},
        'alternate':{'entityMustExist':True,'virtual8MustBeZero':True,'virtual24MustBeNonzero':True,
          'rawMarkerOffset':8,'rawMarkerMustBeNonzero':True,'associationOffset':0x150,'associationSignedMinimum':0,
          'onlyOpcode':0x26,'dispatchIndexOffset':0x19c,'indexTransform':'32-bit NEG; overflow not specially guarded',
          'KObserverVtableMatchesPredicates':True,'allRegistryMemberTypesEstablished':False},
        'nullAndOutOfRangeRegistryReference':'null entity, then gate skips; no default player created',
        'fullOwnershipOrIdentityEstablished':False},
      'maintenanceOwnershipBoundary':{'call':0x453cdb,'selector':4,'selectorTable':0x13ad164,'caseTarget':case4,
         'existingPlayerField':0x2fc,'comparisonToCurrentLinkAt':0x453cec,'samePacketAdmissionCheck':False,
         'reference0OrMissingPlayerResult':0,'unsignedReferenceAbove0x707Result':-1,
         'fullCleanupAndOwnershipLifecycleImplemented':False},
      'timeEvidenceUpgrade':{'priorUnitsStatus':'unknown in connections slice',
        'clockHelper':0x4772f6,'cachedOuterOffset':16,'cachedOuterSingleton':0x1f5b900,
        'unit':'logical frame count returned by core Breathe from g_GlobalVariable+0x1c',
        'deadlineRecordOffset':0x48,'initialDeadlineAdd':90,'deadlineArithmetic':'32-bit ADD',
        'expirationPredicate':'signed deadline>0 and signed deadline<cachedCurrentFrame',
        'activityFrameRecordOffset':0x38,'wallClockRecordOffset':0x40,
        'wallClockImport':{'symbol':'time','plt':0x44b9d8,'got':got},
        'wallClockUnit':'native time_t seconds, separate from frame counter',
        'default18FpsDoesNotGuaranteeWallClockDuration':True},
      'candidatePureSubset':{'implemented':False,'proposal':'Read-only predicate explainer over explicit entity facts; outcomes only Skip or WouldReachUnimplementedDispatcher; never auth/admission',
        'unresolvedDependencies':['authoritative entity/type facts','current-link ownership lifetime','transport validation','external session/authentication','arbiter','business handlers']},
      'boundaries':{'nativeCodeExecuted':False,'realTicketsInitialStatesPasswordsKeysRead':False,
        'worlddbUsed':False,'runtimeOrProtocolModified':False,'routerOrLoginImplemented':False,
        'allPayloadsRemainUnverifiedAndUndispatchable':True,'handlerDirectoryDuplicated':False}
    }
    return json.dumps(result,ensure_ascii=False,indent=2)+'\n'


def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'))
    p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
    p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    report=build(a.elf,a.network_verifier);path=ROOT/'docs/gs-foundation/session-routing/evidence/session-routing.json'
    if a.write:path.write_text(report)
    elif path.read_text()!=report:raise ValueError('session routing evidence artifact mismatch')
    print(f'PASS pinned ELF: {len(FUNCTIONS)} code fingerprints, {len(CHECKS)} instruction spans, {len(CALLS)} call targets; state/type tables, ownership selector and time import; static only')
if __name__=='__main__':main()
