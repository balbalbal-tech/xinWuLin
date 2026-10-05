#!/usr/bin/env python3
"""Finite static Player+91168 proof. Original instructions are read, never executed."""
import argparse,copy,hashlib,importlib.util,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
DOC='docs/gs-foundation/player-91168-contract/evidence'
def require(ok,message):
    if not ok:raise ValueError(message)
def sha(raw):return hashlib.sha256(raw).hexdigest()
def load():
    require(json.loads((ROOT/DOC/'dependency-pins.json').read_text())==DEPENDENCIES,'fixed dependency names and hashes')
    for p,h in DEPENDENCIES.items():require(sha((ROOT/p).read_bytes())==h,'accepted dependency '+p)
    s=importlib.util.spec_from_file_location('accepted_parent',ROOT/'tools/gs_player_91130_contract/verify_elf.py');m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m

def check_contract(c):require(c==EXPECTED,'exact finite contract including shared current value and Unknown limits')

def check_spans(e,bounds,rows,old,parent):
    require(len(rows)==5,'four member FDEs plus reused raw path hash FDE')
    for row,(a,(z,h)) in zip(rows,FUNCTIONS.items()):
        require((row['start'],row['endExclusive'],row['bytes'],row['sha256'])==(a,z,z-a,h),'complete member identity')
        require((a,z) in bounds,'complete member FDE')
        raw=e.read(a,z-a);require(sha(raw)==h and raw.hex()==row['hex'],'full member source bytes')
        require(row['exactSymbols']==[] and not [s for s in e.symbols if s['address']==a],'no exact method symbol')
        require(row['containingSymbols']==[] and not [s for s in e.symbols if s['size'] and s['address']<=a<s['address']+s['size']],'no containing method symbol')
        cursor=a
        for i in row['instructions']:
            raw=bytes.fromhex(i['hex']);require(i['site']==cursor and raw and e.read(cursor,len(raw))==raw,'whole member instruction coverage');cursor+=len(raw)
        require(cursor==z,'member instructions reach complete FDE end')
    instructions={}
    for a,(z,h) in old.PARENT_FUNCTIONS.items():
        require((a,z) in bounds and sha(e.read(a,z-a))==h,'exact complete accepted parent FDE')
        row=next(r for r in parent['functions'] if r['start']==a);require(row['endExclusive']==z and row['sha256']==h,'parent evidence identity');cursor=a
        for i in row['instructions']:
            raw=bytes.fromhex(i['hex']);require(i['site']==cursor and raw and e.read(cursor,len(raw))==raw,'complete parent instruction coverage');instructions[cursor]=len(raw);cursor+=len(raw)
        require(cursor==z,'parent complete end')
    require(sum(0x4da29c<=x<0x4dacd6 for x in instructions)==714,'complete cleanup FDE instructions')
    return instructions

def check_inputs(e,old,c):
    for key,site,target,off,owner in [('constructorCaller',0x4d93c0,0xb9789c,0x91168,True),('cleanupCaller',0x4da4c8,0xb978c6,0x91168,False),('next',0x4d93d2,0xc71398,0x92980,False)]:
        s=c['nextBoundary']['caller'] if key=='next' else c[key];raw=e.read(s['start'],s['bytes'])
        require(sha(raw)==s['sha256'] and raw.hex()==s['hex'] and s['endExclusive']==s['start']+s['bytes'],'whole caller bytes')
        if owner:require(e.read(site-21,21)==bytes.fromhex('488b45e8488d90')+off.to_bytes(4,'little')+bytes.fromhex('488b45e84889c64889d7'),'same actual Player and member receiver')
        else:old.check_receiver(e,site,target,off)
        require(old.relative(site,e.read(site,5))==('call',target),'exact actual caller target')
    require(e.relocations.get(0x1e8ce90)==c['globalState']['binding'],'actual KMeridian static field binding')
    require([s for s in e.symbols if s['symbol']=='_ZN9KMeridian18ms_nExpChgScriptIdE']==[{k:v for k,v in c['globalState']['binding'].items() if k not in ('type','addend')}],'exact static field symbol')
    source=c['globalState']['loadImageZeroEvidence'];sections=[s for s in e.sections if s[3]<=0x3ab1d60 and 0x3ab1d64<=s[3]+s[5]]
    require(len(sections)==1 and (sections[0][1],sections[0][2],sections[0][3],sections[0][5])==(source['sectionType'],source['sectionFlags'],source['sectionAddress'],source['sectionSize']),'SHT_NOBITS load-image zero; startup chain not claimed')
    raw=e.read(c['path']['address'],c['path']['bytesIncludingTerminator'])
    require(raw.hex()==c['path']['hex'] and sha(raw)==c['path']['sha256'] and raw[-1:]==b'\0' and b'\0' not in raw[:-1],'exact raw path with one final terminator')

def hash_path(e,path):
    # Existing f5680b raw-byte arithmetic. This is a Python model, never native execution.
    a=0xf5680b;z,h=FUNCTIONS[a];require(sha(e.read(a,z-a))==h,'full accepted 54-instruction hash body')
    require(path and len(path)<=259 and 0 not in path,'existing managed helper domain')
    value=0
    for i,current in enumerate(path):
        if 65<=current<=90:current+=32
        elif current==47:current=92
        signed=current if current<128 else current-256
        value=(value+(i+1)*signed)&0xffffffff
        if value>=0x8000000b:value-=0x8000000b
        value=(-17*value)&0xffffffff
    return value^0x12345678

class Model:
    def __init__(self,e,current):
        self.e=e;self.current=current;self.memory={};self.events=[];self.calls=[];self.sites=[]
    def run(self,entry,receiver=('Member',0),owner=('ActualPlayer',0),depth=0):
        require(entry in (0xb9789c,0xb97988,0xb978c6,0xb979c2) and depth<3,'finite four-function member closure')
        r={'rax':None,'rdx':None,'rdi':receiver,'rsi':owner};stack={};zero=None;site=entry;end=FUNCTIONS[entry][0];visited=set()
        while site<end:
            require(site not in visited,'acyclic member body');visited.add(site);self.sites.append(site);raw=self.e.read(site,min(15,end-site));n=0
            if raw[0] in (0x55,0xc9):n=1
            elif raw[:3]==bytes.fromhex('4889e5'):n=3
            elif raw[:3]==bytes.fromhex('4883ec'):require(raw[3]==16,'local frame size');n=4
            elif raw[:3] in (bytes.fromhex('48897d'),bytes.fromhex('488975')):
                stack[int.from_bytes(raw[3:4],'little',signed=True)]=r['rdi' if raw[2]==0x7d else 'rsi'];n=4
            elif raw[:3] in (bytes.fromhex('488b45'),bytes.fromhex('488b55')):
                key=int.from_bytes(raw[3:4],'little',signed=True);require(key in stack,'actual initialized argument spill');r['rax' if raw[2]==0x45 else 'rdx']=stack[key];n=4
            elif raw[:3]==bytes.fromhex('488910'):
                require(r['rax']==('Member',0) and r['rdx']==('ActualPlayer',0),'actual typed borrowed owner store');self.memory[0]=r['rdx'];self.events.append(dict(kind='ownerWrite',site=site,offset=0,width=8));n=3
            elif raw[:2]==bytes.fromhex('c640'):
                require(r['rax']==('Member',0) and raw[2:4]==bytes.fromhex('0800'),'actual source BYTE0 at+8');self.memory[8]=0;self.events.append(dict(kind='byteWrite',site=site,offset=8,width=1,value=0));n=4
            elif raw[:3]==bytes.fromhex('4889c7'):r['rdi']=r['rax'];n=3
            elif raw[:3]==bytes.fromhex('488b05'):
                got=site+7+int.from_bytes(raw[3:7],'little',signed=True);require(got==0x1e8ce90 and self.e.relocations.get(got)==EXPECTED['globalState']['binding'],'same actual global GOT');r['rax']=('Global',0x3ab1d60);n=7
            elif raw[:2]==bytes.fromhex('8b00'):
                require(r['rax']==('Global',0x3ab1d60),'actual shared field read');r['rax']=self.current;self.events.append(dict(kind='globalRead',site=site,width=4,value=self.current));n=2
            elif raw[:2]==bytes.fromhex('85c0'):require(isinstance(r['rax'],int),'actual DWORD branch input');zero=r['rax']==0;n=2
            elif raw[0] in (0x74,0x75):
                require(zero is not None,'branch uses actual current DWORD');take=zero if raw[0]==0x74 else not zero;target=site+2+int.from_bytes(raw[1:2],'little',signed=True);require(entry<=target<end,'branch within current FDE');self.events.append(dict(kind='zeroBranch',site=site,taken=take,target=target));site=target if take else site+2;continue
            elif raw[:3]==bytes.fromhex('488d3d'):
                address=site+7+int.from_bytes(raw[3:7],'little',signed=True);require(address==0x14bdaa0,'fixed original path pointer');r['rdi']=('Path',address);n=7
            elif raw[0]==0xe8:
                target=site+5+int.from_bytes(raw[1:5],'little',signed=True);self.calls.append(dict(site=site,target=target))
                if target==0xf5680b:
                    require(entry==0xb97988 and r['rdi']==('Path',0x14bdaa0),'exact raw hash argument');value=hash_path(self.e,self.e.read(0x14bdaa0,47)[:-1]);self.events.append(dict(kind='hash',site=site,result=value))
                else:
                    require((entry,target) in ((0xb9789c,0xb97988),(0xb978c6,0xb979c2)) and r['rdi']==('Member',0),'same actual receiver helper');value=self.run(target,r['rdi'],r['rsi'],depth+1)
                r.update(rax=value,rdx=None,rdi=None,rsi=None);n=5
            elif raw[:2]==bytes.fromhex('89c2'):require(isinstance(r['rax'],int),'real returned hash DWORD');r['rdx']=r['rax']&0xffffffff;n=2
            elif raw[:2]==bytes.fromhex('8910'):
                require(r['rax']==('Global',0x3ab1d60) and isinstance(r['rdx'],int),'write actual hash result to same shared global');self.current=r['rdx'];self.events.append(dict(kind='globalWrite',site=site,width=4,value=self.current));n=2
            elif raw[0]==0xc3:require(site+1==end,'complete final return');return r['rax']
            else:raise ValueError('unsupported source instruction '+hex(site))
            require(n>0 and site+n<=end,'instruction stays within full FDE');site+=n
        raise ValueError('missing complete return')

def check_model(e):
    cases=[]
    for current in (0,1,0x80000000,0x80e65837,0xffffffff):
        m=Model(e,current);m.run(0xb9789c)
        require(m.memory=={0:('ActualPlayer',0),8:0},'exact two fields only')
        events=[dict(kind='ownerWrite',site=0xb978b4,offset=0,width=8),dict(kind='byteWrite',site=0xb97998,offset=8,width=1,value=0),dict(kind='globalRead',site=0xb979a3,width=4,value=current),dict(kind='zeroBranch',site=0xb979a7,taken=current!=0,target=0xb979c0)]
        calls=[dict(site=0xb978be,target=0xb97988)]
        if current==0:
            events += [dict(kind='hash',site=0xb979b0,result=0x80e65837),dict(kind='globalWrite',site=0xb979be,width=4,value=0x80e65837)];calls.append(dict(site=0xb979b0,target=0xf5680b))
        require(m.events==events and m.calls==calls and m.current==(0x80e65837 if current==0 else current),'current-zero conditional effects and exact source order')
        before=copy.deepcopy((m.memory,m.current));m.events=[];m.calls=[];m.run(0xb978c6)
        require(m.events==[] and (m.memory,m.current)==before and m.calls==[dict(site=0xb978d9,target=0xb979c2)],'complete source cleanup preserves instance and shared global')
        cases.append(dict(initialGlobal=current,constructorEvents=events,constructorCalls=calls,finalGlobal=m.current,cleanupObjectOrGlobalEffects=[],cleanupCalls=m.calls))
    # Two actual instances share a mutable value. Resetting it to zero returns to
    # the cold branch: no independent initialized/once flag can fit these reads.
    values=[];current=0
    for i in range(3):
        if i==2:current=0
        m=Model(e,current);m.run(0xb9789c);values.append(dict(instance=i,initial=current,final=m.current,hashCalls=sum(c['target']==0xf5680b for c in m.calls)));current=m.current
    require([r['hashCalls'] for r in values]==[1,0,1],'actual current value controls every invocation')
    require(hash_path(e,b'/SCRIPT/MERIDIAN/MERIDIAN_EXP_EXCHG_ZHENQI.LUA')==hash_path(e,b'\\SCRIPT\\MERIDIAN\\MERIDIAN_EXP_EXCHG_ZHENQI.LUA'),'reused raw slash/case semantics')
    require(hash_path(e,b'\x80')==0x92345f43 and hash_path(e,b'\xff')==0x923456b4,'signed-high-byte and uint32 arithmetic')
    return cases,values

class Changed:
    def __init__(self,e,site=None,value=None):
        self.original=e;self.patch={} if site is None else {site+i:b for i,b in enumerate(value)}
        self.symbols=copy.deepcopy(e.symbols);self.relocations=copy.deepcopy(e.relocations);self.sections=copy.deepcopy(e.sections)
    def read(self,site,length):
        return bytes(self.patch.get(site+i,b) for i,b in enumerate(self.original.read(site,length)))

def negatives(e,old,parent,bounds,rows,c,instructions):
    counts={}
    def reject(group,fn):
        try:fn()
        except ValueError:counts[group]=counts.get(group,0)+1;return
        raise AssertionError('bad evidence accepted: '+group)
    for a,(z,h) in FUNCTIONS.items():
        for site in range(a,z):
            bad=Changed(e,site,bytes([e.read(site,1)[0]^1]));reject('completeFunctionBytePins',lambda bad=bad:check_spans(bad,bounds,rows,old,parent))
        for at,size in ((a,1),(a-1,z-a+1)):
            bad=Changed(e);bad.symbols.append(dict(address=at,size=size,symbol='UnprovedName',symbolType=2));reject('falseNames',lambda bad=bad:check_spans(bad,bounds,rows,old,parent))
    for a,(z,h) in {**FUNCTIONS,**old.PARENT_FUNCTIONS}.items():reject('missingCompleteFdes',lambda a=a,z=z:check_spans(e,bounds-{(a,z)},rows,old,parent))
    for row in parent['normalParentCleanup']['calls']:
        site=row['site']+1;bad=Changed(e,site,bytes([e.read(site,1)[0]^1]));reject('completeNormalParentCalls',lambda bad=bad:old.check_parent(bad,parent,instructions))
    for site in (0x4d93b2,0x4d93ba,0x4d93c1,0x4da4c1,0x4da4c9,0x4d93cb,0x4d93d3):
        bad=Changed(e,site,bytes([e.read(site,1)[0]^1]));reject('actualReceiversAndNextBoundary',lambda bad=bad:check_inputs(bad,old,c))
    for i in range(47):
        site=0x14bdaa0+i;bad=Changed(e,site,bytes([e.read(site,1)[0]^1]));reject('rawFixedPath',lambda bad=bad:check_inputs(bad,old,c))
    for site in (0xb978b3,0xb978b6,0xb978bf,0xb9799a,0xb9799b,0xb9799f,0xb979a4,0xb979a7,0xb979a8,0xb979ac,0xb979b1,0xb979b6,0xb979ba,0xb979bf,0xb978da,0xb979ca):
        bad=Changed(e,site,bytes([e.read(site,1)[0]^1]));reject('semanticColdWarmAndCleanup',lambda bad=bad:check_model(bad))
    for field in ('symbol','address','size','type','addend'):
        bad=Changed(e);bad.relocations[0x1e8ce90][field]='wrong';reject('globalSymbolBinding',lambda bad=bad:check_inputs(bad,old,c))
    for key,value in c.items():
        bad=copy.deepcopy(c);bad[key]=None if value is not None else 'unproved';reject('contractLimitsAndOrder',lambda bad=bad:check_contract(bad))
    return counts

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',required=True,type=Path);p.add_argument('--write-summary',action='store_true');a=p.parse_args()
    old=load();e=old.load_reader()(a.elf);bounds=old.read_fdes(a.elf);parent=json.loads((ROOT/old.PARENT).read_text());rows=json.loads((ROOT/DOC/'function-spans.json').read_text());c=json.loads((ROOT/DOC/'contract.json').read_text())
    check_contract(c);instructions=check_spans(e,bounds,rows,old,parent);check_inputs(e,old,c);calls=old.check_parent(e,parent,instructions);old.check_role(e)
    require([x for x in calls if x[2]==0x91168]==[(0x4da4c8,0xb978c6,0x91168)],'unique exact normal parent receiver')
    cases,sequence=check_model(e);bad=negatives(e,old,parent,bounds,rows,c,instructions)
    summary=dict(status='PASS',elfSha256=old.PIN,memberFdes=4,memberBytes=135,reusedHashFdes=1,reusedHashBytes=172,parentSupportFdes=5,completeParentCleanupInstructions=714,normalParentInstructions=264,normalParentCalls=52,normalParentJumps=42,functionInstructionCounts=[len(r['instructions']) for r in rows],constructorObjectWrites=2,representedBytes=9,unknownPlacementBytes=6159,coldWarmCases=cases,sharedValueSequence=sequence,negativeGroups=bad,negativeTests=sum(bad.values()),managedImplementation=False,managedBuilds=0,sharedProductionChanges=0,inventoryReduction=0,prior910d0CleanupKnowledge='Unknown')
    rendered=json.dumps(summary,indent=2)+'\n';path=ROOT/DOC/'verification-summary.json'
    if a.write_summary:path.write_text(rendered)
    else:require(path.read_text()==rendered,'reproduced finite static summary')
    print(rendered,end='')

DEPENDENCIES = {'tools/gs_network/verify_elf.py': 'd742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4',
 'tools/gs_player_91130_contract/verify_elf.py': 'c53072ca72a9d6c63d576d3cbaa20004da44d971458da0adceb9f4d8aa8b5820',
 'docs/gs-foundation/player-cohort-875a8/evidence/parent-cleanup-audit.json': '9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb',
 'server/GS/Pak/Recovered_KapkArchive.cs': '30dcb26ceda531dab4d1dccefe6becfbdc24255ef0b4e56403b81c402c6d7170',
 'server/GS/Pak/Recovered.GsPak.csproj': '399d48fe23c85b9e4f6062d23ee8f41c6c0e322a8485fa9fc626da866a44d09c'}
FUNCTIONS = {12155036: (12155077,
            'fba80dd05c21c7b69c508de2ac4a30ffcb2ccd750961d867810859bb6280c4b1'),
 12155078: (12155104,
            'e7bf0a0b24a703bae24a3a3fcdfe38bb08705a9f78b0e812fb1a17e8ccd29416'),
 12155272: (12155330,
            '1631f4d49c730b53d8c75eec50437df3de88f272ece13bc390c3cd96c8ca6e3a'),
 12155330: (12155340,
            '101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e'),
 16082955: (16083127,
            '83133aebd124986af9543a6f5900bd562ccb7e6072056c2ea3bf1f5036b3d8bf')}
EXPECTED = {'schemaVersion': 1,
 'authority': 'FINITE_STATIC_CONSTRUCTOR_AND_NORMAL_CLEANUP_CONTRACT',
 'elfSha256': 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf',
 'sourceEntry': 12155036,
 'sourceInitializeEntry': 12155272,
 'sourceCleanupEntry': 12155078,
 'sourceCleanupHelper': 12155330,
 'sourcePlayerOffset': 594280,
 'provedClassName': None,
 'provedMethodNames': None,
 'nativeSize': None,
 'representedExtent': 9,
 'placementDistance': 6168,
 'unknownPlacementRanges': [[9, 6168]],
 'constructorCaller': {'start': 5084075,
                       'endExclusive': 5084101,
                       'bytes': 26,
                       'sha256': 'a77e1794a35f1b5fd779f9c68b06e9920855982fa4ed84ad05447e2bc8371aab',
                       'hex': '488b45e8488d9068110900488b45e84889c64889d7e8d7e46b00'},
 'constructorParentCall': {'site': 5084096,
                           'target': 12155036,
                           'thisOffset': 594280,
                           'secondArgument': 'same actual Player root'},
 'cleanupCaller': {'start': 5088443,
                   'endExclusive': 5088461,
                   'bytes': 18,
                   'sha256': '15c9f18d19e36062a52575c1a12f81090279028344cbbe76a235540fb11fb038',
                   'hex': '488b45e84805681109004889c7e8f9d36b00'},
 'normalParentCleanupCall': {'site': 5088456,
                             'target': 12155078,
                             'thisOffset': 594280},
 'constructorObjectWrites': [{'site': 12155060,
                              'offset': 0,
                              'width': 8,
                              'kind': 'PlayerReference',
                              'value': 'actual second argument'},
                             {'site': 12155288,
                              'offset': 8,
                              'width': 1,
                              'kind': 'Scalar',
                              'value': 0}],
 'constructorObjectReads': [],
 'sourceCleanupObjectReads': [],
 'sourceCleanupObjectWrites': [],
 'sourceCleanupCalls': [{'site': 12155097, 'target': 12155330}],
 'globalState': {'got': 32034448,
                 'binding': {'type': 6,
                             'addend': 0,
                             'symbol': '_ZN9KMeridian18ms_nExpChgScriptIdE',
                             'address': 61545824,
                             'size': 4,
                             'symbolType': 1},
                 'demangledName': 'KMeridian::ms_nExpChgScriptId',
                 'readSite': 12155299,
                 'readWidth': 4,
                 'condition': 'current DWORD equals zero',
                 'branchSite': 12155303,
                 'warmBranchTarget': 12155328,
                 'coldStoreSite': 12155326,
                 'storeWidth': 4,
                 'loadImageZeroEvidence': {'sectionType': 8,
                                           'sectionAddress': 32878400,
                                           'sectionSize': 46397032,
                                           'sectionFlags': 3},
                 'startupWritesClosed': False,
                 'currentValueMustBeHeld': True,
                 'independentInitializedFlag': False,
                 'cleanupResetsGlobal': False,
                 'managedValueRepresentation': 'preserve exact uint32 bit '
                                               'pattern; any int projection '
                                               'uses unchecked bit '
                                               'reinterpretation'},
 'path': {'address': 21748384,
          'bytesIncludingTerminator': 47,
          'hex': '5c7363726970745c6d6572696469616e5c6d6572696469616e5f6578705f65786368675f7a68656e71692e6c756100',
          'sha256': '196d4113eeab51c27ec3bf2d582b1ea5b9360ce3241b784e4f41bc289fc0d636',
          'rawBytesExcludeTerminator': 46,
          'codepage': 'no decoding or transcoding; exact raw ASCII bytes',
          'sourceHashEntry': 16082955,
          'callSite': 12155312,
          'resultUnsigned': 2162579511,
          'resultSigned': -2132387785},
 'sourceOrder': ['store same Player reference at member+0',
                 'store BYTE0 at member+8',
                 'read current shared DWORD',
                 'if nonzero return without hash or global write',
                 'if zero hash exact fixed path bytes',
                 'store actual returned DWORD to same shared global'],
 'nextBoundary': {'site': 5084114,
                  'target': 13046680,
                  'thisOffset': 600448,
                  'followed': False,
                  'caller': {'start': 5084101,
                             'endExclusive': 5084119,
                             'bytes': 18,
                             'sha256': '324f9e54ef00d51a53461f5d6def6d0b0836880505a91d50b40673e739a01452',
                             'hex': '488b45e84805802909004889c7e8c17f7900'}},
 'ownership': {'playerReference': 'borrowed; no numeric native pointer value '
                                  'fabricated',
               'sharedGlobal': 'one real shared holder across member instances',
               'memberRepresentation': 'typed Player reference plus actual '
                                       'byte and per-write knownness',
               'emptySourceCleanup': 'complete two-function closure; no '
                                     'object/global accesses',
               'managedReferenceDrop': 'NEW policy, not an original cleanup '
                                       'operation',
               'nativeEhClosed': False,
               'constructorFailureEffects': 'prior instance stores remain; '
                                            'original rollback unknown; global '
                                            'write is not rolled back by '
                                            'proved cleanup'},
 'implementationProposal': {'alias': 'Recovered_PlayerChild91168<TOwner>',
                            'globalHolderAlias': 'New_KMeridianScriptIdGlobals',
                            'reusePath': 'server/GS/Pak/Recovered_KapkArchive.cs',
                            'reuseMethod': 'Recovered_KapkArchive.FilenameHash(ReadOnlySpan<byte>)',
                            'reuseSourceEntry': 16082955,
                            'sharedProductionChanges': 0,
                            'constructorColdWarmDependsOnCurrentValue': True,
                            'hashZeroWouldRemainCold': True,
                            'noLuaRuntimeOrRegistryRequired': True},
 'limits': {'managedImplementation': False,
            'managedBuilds': 0,
            'originalCodeExecuted': False,
            'worlddbUsed': False,
            'pausedColumn16Touched': False,
            'stoppedLuaBranchTouched': False,
            'nextMemberFollowed': False,
            'defaultPrefixChanged': False,
            'prior910d0CleanupKnowledge': 'Unknown',
            'independentUnresolvedCount': 13,
            'inventoryReduction': 0}}
if __name__=="__main__":main()
