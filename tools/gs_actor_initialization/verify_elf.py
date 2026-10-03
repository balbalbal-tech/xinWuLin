#!/usr/bin/env python3
"""Bounded static actor-initialization witnesses. No native code or scripts are loaded."""
import argparse,hashlib,importlib.util,json,os,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN="ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf"
CHECKS={5024652: ('837d2010740d488b45d88b552089905c010000', 'outer kind override unless sentinel10'),
 5024773: ('488b45d88b55c0895074837dc0007e25488b45d8488b1548339c01488b0a8b55c04863d24869d2700c0000488d14118b520c895070488b45d88b55bc89507c488b45d88b55b8899080000000488b45d88b55b4899084000000488b45d88b551089908c000000488b45d88b5518899090000000',
           'outer explicit world/region/coordinate writes after template calls'),
 5090531: ('488b45d8480580680000ba48000000be000000004889c7e86905f7ff488b45d8488d90285f0000488b45d84889c64889d7e82ff50500',
           'Player init starts separate block memset then opaque child setup'),
 5091582: ('488b45d8c680bc00000001', 'Player init heartbeat latchbc=1'),
 5093200: ('488b45e8c680bc00000001', 'Player cleanup heartbeat latchbc=1'),
 5093642: ('488b45e8c7807801000000000000488b45e848c7808001000000000000', 'Player cleanup clears associated NPC index and pointer'),
 5093927: ('488b45e8c7400c00000000', 'Player cleanup indexc=0'),
 5094097: ('488b45e8be000000004889c7e8968dffff', 'Player cleanup identity0 through store helper'),
 5094676: ('488b45e8c780fc020000ffffffff', 'Player cleanup link2fc=-1'),
 5937232: ('488b45f8c7806001000000000000488b45f8c6802519000000488b45f8488d90c0010000488b45f84889c64889d7e8f1d40500',
           'template preparation stores before opaque attribute setup'),
 5937308: ('488b45f8c78040180000ffffffff488b05174c8e018b501c488b45f88990d8180000488b05034c8e018b401c89c2488b45f88990e4180000',
           'template prep1840=-1,18d8/18e4=current global frame'),
 5937548: ('554889e5534883ec2848897dd8488b45d84805c00100004889c7e837d50500488b45d84889c7e823610500',
           'NPC reset begins opaque attribute cleanup then Character reset'),
 5937591: ('488b45d8c7804001000000000000488b45d848c7804801000000000000488b45d848c7805001000000000000488b45d848054c1400004889c7e835110300488b45d8c7805c01000000000000488b45d8c7806001000000000000488b45d8c7804814000000000000',
           'action0, two qwords0, queue cursors clear, kind0, flags0'),
 5937887: ('488b45d8c7400800000000', 'NPC identity8=0 after earlier reset steps'),
 5938521: ('488b45d8c780ac18000000000000488b45d8c780b018000000000000', 'NPC frame counter18b0=0'),
 5938641: ('488b45d8c780e418000000000000488b45d8c780d818000000000000488b45d8c780d018000000000000488b45d8c780d418000002000000488b45d8c780e018000000000000488b45d8c780e818000000000000',
           'NPC18e4 and18e8 zero among other raw stores'),
 5939364: ('488b45a88b90e8180000488b0513448e018b401c39c20f84df0d0000488b0501448e018b501c488b45a88990e8180000488b45a88b805c01000083f80b0f84bb0d0000',
           'existing heartbeat stamp equality then write before kind11'),
 5952532: ('837da80075498b45b489c6488b058afb8d014889c7e838a6020085c00f94c084c0742c8b45b489c1488d155965de00488d352ea2dd00bf04000000b800000000e8432e9b00b800000000e97f0f0000',
           'ordinary template existence check and early failure'),
 5952611: ('488b45b88b55b48990801300008b45b489c6488b0534fb8d014889c7e8e6ac0400488945c0', 'template key stored before record lookup'),
 5952875: ('488b45b88b804018000085c07915488b45c00fb640440fb6d0488b45b889905c010000', 'conditional kind byte44 copied to NPC15c'),
 5956605: ('488b45f88b55f489500c488b45f88b55f4899008010000', 'NPC index setup writes c and108 before opaque callback'),
 5956654: ('488b45f88b55f48990d8140000c9c3', 'NPC index14d8 only after callback'),
 6254832: ('488b104883c250488b1a488d95d8fcffff8b75e04989d0b900000000ba020000004889c7ffd38b85d8fcffff888584faffff',
           'table virtual50 reads numeric column2 default0 then low8 store'),
 6290150: ('488b45f8c680ac00000000488b45f8c780cc00000000000000488b45f866c780d60000000000488b45f8c7400c00000000488b45f8c7803801000000000000',
           'character scalar clears before region memset'),
 6290213: ('488b45f84883c070ba3c000000be000000004889c7e829b7e4ff', 'memset60bytes at70'),
 6290239: ('488b45f8c6809400000020488b45f8c7803c01000000000000488b45f8c780e800000000000000488b45f8c780ec00000000000000488b45f848c780d800000000000000488b45f848c780e000000000000000c9c3',
           'byte94=20 then remaining clears')}
FUNCTIONS={5090518: (5092829, '1c220a8a2d57e9a6743e446e8fe4af2dfe8395b0b90636f3a341416911c5f593'),
 5092830: (5095260, '2f8dcf85a2af59f416734236318e6ad72914de1ea9a591ecda308e2259bb8323'),
 5190518: (5190566, 'c6e2c444ef9fd686205eb53bb2b4df43afd0e5d9d8a19a29ff447cd02402a72c'),
 5935004: (5935611, '493f45e21023377264ea01364f64ed3577dfdf14890abf6eb5b9d8cda66e6b9d'),
 5937220: (5937548, '235c27707688805383d7bb32a47207ea8b3c9a795e52541da99ea56f337c7ff3'),
 5937548: (5939347, 'd3944011a0708e609b4d17dae548906e91e9b21902136faeec6f7432e8840e80'),
 5952502: (5956589, '71eb395a150cd678a7a3f65fbb1aef6506eb96c49368830cab7e91020e730767'),
 5956590: (5956669, '567257d41ac2d621a197503d9862144f74f2c54e28e9cecfc8ccfedbd0114e9b'),
 6289912: (6290076, '574df4353224351430ad3bf9d93f9631c23f52b52e72bf58bf56c53b51903974'),
 6290138: (6290324, '538ed73359689c0601737852c3b17dacb5bbee084c871f6226cc989fbb4574c7')}
CALLS={5090580: 5481032,
 5094109: 5064824,
 5935026: 6289912,
 5935170: 6138344,
 5935233: 5937548,
 5937278: 6319476,
 5937574: 6319842,
 5937586: 6290138,
 5937648: 6138666,
 5937957: 5812668,
 5937974: 6123016,
 5938062: 7023990,
 5938287: 6124968,
 5938894: 5197876,
 5952553: 6126182,
 5952639: 6259050,
 5952870: 5937220,
 5956649: 6200904,
 6289934: 5190518,
 6290000: 6290138,
 6290234: 4502120}

INVENTORY_SHA256="15aafe24fb315663c0f80d74e7952a5204dddb58799ff04efdb486b8fad56a78"

def build(elf_path,reader_path):
    spec=importlib.util.spec_from_file_location('gs_actor_init_reader',reader_path)
    v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v);v.require(v.PIN==PIN,'reader pin mismatch')
    e=v.Elf(elf_path);require=v.require
    for a,(b,_) in CHECKS.items(): require(e.read(a,len(bytes.fromhex(b))).hex()==b,f'instruction mismatch {a:x}')
    functions=[]
    for a,(end,expected) in FUNCTIONS.items():
        digest=hashlib.sha256(e.read(a,end-a)).hexdigest();require(digest==expected,f'function hash mismatch {a:x}')
        functions.append(dict(entry=a,endExclusive=end,sha256=digest,exactDynamicSymbols=[s['symbol'] for s in e.symbols if s['address']==a]))
    for a,t in CALLS.items():
        b=e.read(a,5);require(b[0]==0xe8 and a+5+struct.unpack('<i',b[1:])[0]==t,f'call mismatch {a:x}')
    # Resolve the memset PLT slot itself, rather than assuming the call's nearest symbol is its identity.
    b=e.read(0x44b268,6);require(b[:2]==b'\xff\x25','memset PLT encoding')
    got=0x44b268+6+struct.unpack('<i',b[2:])[0]
    require(e.relocations[got]['symbol']=='memset','memset import mismatch')
    inventory_path=ROOT/'docs/gs-foundation/actor-initialization/evidence/first-layer-calls.json'
    require(hashlib.sha256(inventory_path.read_bytes()).hexdigest()==INVENTORY_SHA256,'inventory artifact fingerprint mismatch')
    inventory=json.loads(inventory_path.read_text());count=0
    for row in inventory:
        require(row['entry'] in FUNCTIONS and row['endExclusive']==FUNCTIONS[row['entry']][0],'inventory function mismatch')
        for c in row['calls']:
            a=c['site'];expected=bytes.fromhex(c['bytes']);require(e.read(a,len(expected))==expected,f'inventory instruction mismatch {a:x}')
            require(row['entry']<=a and a+len(expected)<=row['endExclusive'],'inventory outside function')
            if c['target'] is not None: require(expected[0]==0xe8 and a+5+struct.unpack('<i',expected[1:])[0]==c['target'],'inventory call target mismatch')
            count+=1
    require(len(inventory)==10,'inventory count')
    # Full pure function fingerprint plus decoded write-set witnesses prevent silent span/overlap changes.
    report={
      'schemaVersion':1,'elfSha256':PIN,'authority':'GS_STATIC_ELF_ONLY_WITH_EXPLICIT_NEW_MANAGED_KNOWNNESS',
      'functions':functions,'instructionChecks':[dict(address=a,bytes=b,meaning=m) for a,(b,m) in CHECKS.items()],
      'directCalls':[dict(site=a,target=t) for a,t in CALLS.items()],
      'firstLayerInventory':{'path':'first-layer-calls.json','sha256':hashlib.sha256(inventory_path.read_bytes()).hexdigest(),'entries':10,'calls':count,'notExecutionOrder':True},
      'characterReset':{'entry':0x5ffada,'endExclusive':0x5ffb94,'completePureDirectHelperImplemented':True,
        'orderedWrites':[
          {'offset':0xac,'width':1,'value':0},{'offset':0xcc,'width':4,'value':0},{'offset':0xd6,'width':2,'value':0},
          {'offset':0xc,'width':4,'value':0},{'offset':0x138,'width':4,'value':0},
          {'offset':0x70,'width':0x3c,'value':'zero-fill'}, {'offset':0x94,'width':1,'value':0x20},
          {'offset':0x13c,'width':4,'value':0},{'offset':0xe8,'width':4,'value':0},{'offset':0xec,'width':4,'value':0},
          {'offset':0xd8,'width':8,'value':0},{'offset':0xe0,'width':8,'value':0}],
        'locationLastByteInclusive':0xab,'locationDword74AfterThisHelper':0,'locationDword7cAfterThisHelper':0,
        'doesNotWrite':['identity+8','NPC kind+15c','NPC heartbeat stamp+18e8','NPC queue+144c'],
        'finalWorldStateEstablished':False},
      'npcReset':{'entry':0x5a998c,'implemented':False,'firstBlockingCall':{'site':0x5a99a6,'target':0x606ee2},
        'directWritesAtProgramPoints':{'queueClearCall':0x5a99f0,'kindZero':0x5a99f9,'identityZero':0x5a9ae3,'frameCounterZero':0x5a9d6b,'commandFrameZero':0x5a9dd5,'heartbeatStampZero':0x5a9e1b},
        'opaqueCallsCanChangeLaterState':True},
      'templateInit':{'entry':0x5ad3f6,'implemented':False,'templateCheck':0x5d7a66,'recordLookup':0x5f816a,
        'preparation':0x5a9844,'preparationFirstBlockingCall':0x606d74,'preparationFrameStores':[0x18d8,0x18e4],
        'preparationDirectHeartbeat18e8Write':False,
        'kindCopy':{'templateOffset':0x44,'npcOffset':0x15c,'widthRead':1,'zeroExtended':True,'condition':'NPC+1840 signed negative after preparation call'},
        'kindLoader':{'column':2,'numericDefault':0,'storedBits':8,'callSite':0x5f7114,'priorEvidence':'docs/gs-foundation/npc-definition'},
        'outerKindOverrideSentinel':0x10,'outerWorldRegionAssignmentSites':[0x4cac0c,0x4cac41],
        'worldRegionMinusOneIsCallerInputNotResetDefault':True},
      'indexSetup':{'entry':0x5ae3ee,'implemented':False,'writesBeforeBlocker':[0xc,0x108],'blockingCall':0x5e9e48,'writesAfterReturn':[0x14d8]},
      'player':{'initEntry':0x4dacd6,'cleanupEntry':0x4db5de,'implemented':False,
        'initFirstBlockingCall':0x53a248,'cleanupFirstBlockingCall':0x4ba3d4,
        'directLatchSetOneSites':[0x4db102,0x4db754],
        'cleanupAssociationClearSites':[0x4db90e,0x4db91c],'cleanupIndexClearSite':0x4dba2b,
        'cleanupIdentityZeroStoreCall':0x4dbadd,'cleanupLinkMinusOneSite':0x4dbd18,
        'noDefaultPlayerOrSourceSaveImported':True},
      'managedNewPolicies':['nullable observations represent unknown, not native defaults','owned location/queue snapshots',
        'allocate replacement location bytes before commit','single-owner operation, no intermediate native-write visibility promised',
        'exact input extent and read bounds','no caller-supplied completed-callback token and no ready/authentication result'],
      'boundaries':{'npcConstructorComplete':False,'npcResetComplete':False,'playerInitializationComplete':False,'templateBusinessExecuted':False,
        'heartbeatOrNetworkBinding':False,'worlddbUsed':False,'nativeOrLuaExecuted':False,'realCredentialsOrPlayerSaveRead':False}
    }
    return json.dumps(report,indent=2)+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'))
    p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
    p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    text=build(a.elf,a.network_verifier);path=ROOT/'docs/gs-foundation/actor-initialization/evidence/actor-initialization-contract.json'
    if a.write:path.write_text(text)
    elif path.read_text()!=text:raise ValueError('actor initialization evidence mismatch')
    print(f'PASS {len(FUNCTIONS)} bounded functions, {len(CHECKS)} instruction spans, {len(CALLS)} direct calls, memset import and complete bounded first-layer inventory; static only')
if __name__=='__main__':main()
