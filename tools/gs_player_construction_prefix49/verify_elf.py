#!/usr/bin/env python3
"""Finite existing-byte evidence for NEW49 managed cleanup composition; never executes ELF."""
import argparse,copy,hashlib,importlib.util,json,re
from pathlib import Path
import sys
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
DOC='docs/gs-foundation/player-construction-prefix49/evidence'
SOURCE='server/GS/PlayerConstructionPrefix/New_PlayerConstructionPrefix.cs'
FACTS='server/GS/PlayerConstructionPrefix/PlayerPrefixSourceFacts.cs'
READER='tools/gs_network/verify_elf.py'
READER_SHA='d742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4'
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PRIOR='docs/gs-foundation/player-construction-prefix46/evidence/contract.json'
SHARED_BEFORE=DOC+'/before/'+SOURCE

def require(ok,message):
    if not ok:raise ValueError(message)
def sha(b):return hashlib.sha256(b).hexdigest()
def json_file(path):return json.loads((ROOT/path).read_text())
def reader():
    require(sha((ROOT/READER).read_bytes())==READER_SHA,'accepted exact static ELF reader')
    spec=importlib.util.spec_from_file_location('new49_static_elf',ROOT/READER);mod=importlib.util.module_from_spec(spec);spec.loader.exec_module(mod);return mod.Elf

def exact_span(elf,row):
    raw=elf.read(row['start'],row['endExclusive']-row['start']);require(sha(raw)==row['sha256'] and ('hex' not in row or raw.hex()==row['hex']),'exact accepted source span '+hex(row['start']))
def relative(elf,site,target):
    raw=elf.read(site,5);require(raw[0]==0xe8 and site+5+int.from_bytes(raw[1:],'little',signed=True)==target,'actual direct source call '+hex(site))
def check_calls(elf,c):
    for call in c['calls']+[c['nextCall']]:relative(elf,call['site'],call['target'])
    for call in c['calls'][46:48]:
        expected=bytes.fromhex('488b45e84805')+call['thisOffset'].to_bytes(4,'little')+bytes.fromhex('4889c7')
        require(elf.read(call['site']-13,13)==expected,'actual source member receiver')
    for site,target,offset in [(0x4d93a6,0xb8b8ac,0x91158),(0x4d93c0,0xb9789c,0x91168)]:
        expected=bytes.fromhex('488b45e8488d90')+offset.to_bytes(4,'little')+bytes.fromhex('488b45e84889c64889d7')
        require(elf.read(site-len(expected),len(expected))==expected,'member receiver plus same actual Player second argument')
    require(elf.read(0x4d903a,3)==bytes.fromhex('488910'),'actual Player vptr source store')
    require(elf.read(0x4d9071,21)==bytes.fromhex('488b45e8488d9068020000488b45e84889c64889d7'),'existing+268 same-root argument')

def check_contract(c):require(c==EXPECTED,'exact49/NEWcleanup/Unknown-original/old-boundary contract')
def check_source(source,facts,before):
    rows=[tuple(int(x,0) for x in match) for match in re.findall(r'new\((\d+),(0x[0-9a-f]+),(0x[0-9a-f]+),(0x[0-9a-f]+),(\d+)\)',facts)]
    expected=[(i,c['site'],c['target'],c['thisOffset'],extent) for i,(c,extent) in enumerate(zip(EXPECTED['calls'],EXPECTED['representedExtents']))]
    require(rows==expected,'all49 literal source calls and represented extents')
    legacy=re.search(r'public readonly record struct New_PlayerPrefixObservation\([^;]+;',before).group()
    require(source.count(legacy)==1,'existing six-field Observe record preserved byte exact')
    stages=re.search(r'public enum New_PlayerPrefixStage \{([^}]+)\}',source).group(1).strip().split(',')
    old_stages=re.search(r'public enum New_PlayerPrefixStage \{([^}]+)\}',before).group(1).strip().split(',')
    require(stages==old_stages+['PendingMemberAt4d93c0'],'old0..8 enum values retained; append9')
    snippets=[
      '  46=>Recovered_PlayerChild910d0.Recovered_ConstructAtBcd1fc(),',
      '  47=>Recovered_PlayerChild91130.Recovered_ConstructAt4f44a4(),',
      '  48=>Recovered_PlayerChild91158<New_PlayerConstructionPrefix>.Recovered_ConstructAtB8b8ac(this),',
      '  4=>Recovered_PlayerChild268<New_PlayerConstructionPrefix>.Recovered_ConstructAtAdd244(this),',
      'FixedPrefix.Calls49=>49,',
      'FixedPrefix.Calls49=>New_PlayerPrefixStage.PendingMemberAt4d93c0,',
      'PlayerPrefixSourceFacts.Calls[completed].Site:0x4d93c0',
      'public New_PlayerManagedCleanupObservation ObserveManagedCleanup()=>new(Observe(),"NEW managed component cleanup",true,held.Length==49,null,Recovered_Player910d0CleanupKnowledge.Unknown,false);',
      'public static New_PlayerConstructionPrefix New_Construct49CallManagedCleanupPrefixAt4d9010(New_PlayerMomentumGlobals globals)',
      ' public bool Child91158ReferencesThisOwner=>owner.CheckSelfOwner91158();',
      'b15.Owner.IsKnown&&ReferenceEquals(b15.Owner.Value,this)?Symbol(New_PlayerPrefixByteKind.OwnerReference,target:0):default:Scalar(b15.Value)',
      'case Recovered_PlayerChild910d0 c:return Scalar(c.ObserveRelativeByte(r).Value);',
      'case Recovered_PlayerChild91130 c:return Scalar(c.ObserveRelativeByte(r).Value);']
    for snippet in snippets:require(source.count(snippet)==1,'unique real source wiring/NEW diagnostic '+snippet)
    require(source.count('new New_PlayerConstructionPrefix(globals,prefix)')==1,'one real root construction; no enclosing wrapper')
    def block(text,start,end):return text[text.index(start):text.index(end,text.index(start))]
    require(block(source,' public void Dispose()',' internal static New_PlayerConstructionPrefix')==block(before,' public void Dispose()',' internal static New_PlayerConstructionPrefix'),'entire existing reverse actual cleanup/retry logic unchanged')
    require(block(source,' readonly object?[] held;',' private New_PlayerConstructionPrefix(')==block(before,' readonly object?[] held;',' private New_PlayerConstructionPrefix('),'no root instance fields added')
    for name in ['New_ConstructPrefixAt4d9010','New_Construct34CallPrefixAt4d9010','New_Construct37CallPrefixAt4d9010','New_Construct40CallPrefixAt4d9010','New_Construct43CallPrefixAt4d9010','New_Construct46CallPrefixAt4d9010']:
        method=re.search(r'public static New_PlayerConstructionPrefix '+name+r'\([^\n]+\n \{[^\n]+',before).group();require(method in source,'original fixed entry bytes '+name)
    methods=re.findall(r'public static New_PlayerConstructionPrefix (\w+)\(',source);require(set(methods)==set(['New_ConstructPrefixAt4d9010']+[f'New_Construct{n}CallPrefixAt4d9010' for n in [34,37,40,43,46]]+['New_Construct49CallManagedCleanupPrefixAt4d9010']) and len(methods)==7,'exact seven fixed factories')
    return snippets

def check_proofs(elf,c):
    for item in c['acceptedInputs']:require(sha((ROOT/item['path']).read_bytes())==item['sha256'],'exact accepted construction/cleanup contract')
    prior=json_file(PRIOR);require(c['calls'][:46]==prior['calls'] and c['representedExtents'][:46]==prior['representedExtents'],'unchanged first46 source facts')
    for span in c['spans']:exact_span(elf,span)
    # Recheck only the already accepted suffix byte closures, not old runtime matrices.
    native910=json_file('docs/gs-foundation/player-910d0-contract/evidence/contract.json')
    ctor=next(x for x in native910['functions'] if x['start']==0xbcd1fc);exact_span(elf,ctor)
    for name in ['player-91130-contract','player-91158-contract']:
        for span in json_file('docs/gs-foundation/'+name+'/evidence/function-spans.json'):exact_span(elf,span)
    leaf=json_file('docs/gs-foundation/player-910d0-owned/evidence/adapter-contract.json')
    require(leaf['sourceCleanupEntry'] is None and leaf['sourceCleanupBehavior']=='Unknown' and leaf['sourceCleanupExecuted'] is False,'910d0 original cleanup stays Unknown/null/unexecuted')

def verify(elf,c,source,facts,before):
    check_contract(c);check_proofs(elf,c);check_calls(elf,c);return check_source(source,facts,before)
class Changed:
    def __init__(self,elf,site):self.elf,self.site=elf,site
    def read(self,site,length):
        raw=bytearray(self.elf.read(site,length))
        if site<=self.site<site+length:raw[self.site-site]^=1
        return bytes(raw)

def negatives(elf,c,source,facts,before,snippets):
    groups={}
    def reject(group,action):
        try:action()
        except ValueError:groups[group]=groups.get(group,0)+1;return
        raise AssertionError('bad input accepted '+group)
    for row in c['calls']+[c['nextCall']]:reject('directSourceCalls',lambda row=row:check_calls(Changed(elf,row['site']+1),c))
    for site in [0x4d903a,0x4d9078,0x4d9385,0x4d9398,0x4d93a1,0x4d93b2,0x4d93ba]:reject('sameOwnerAndBoundary',lambda site=site:check_calls(Changed(elf,site),c))
    for snippet in snippets:reject('managedWiring',lambda snippet=snippet:check_source(source.replace(snippet,'/* missing behavior */',1),facts,before))
    for key,value in c.items():
        bad=copy.deepcopy(c);bad[key]=None if value is not None else 'invented';reject('contractFields',lambda bad=bad:check_contract(bad))
    for n in [46,47,48]:
        row=c['calls'][n];needle=f"new({n},0x{row['site']:x},0x{row['target']:x},0x{row['thisOffset']:x},{c['representedExtents'][n]})"
        reject('sourceRows',lambda needle=needle:check_source(source,facts.replace(needle,needle.replace('new(', 'new(999,',1),1),before))
    return groups

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',required=True,type=Path);p.add_argument('--negative',action='store_true');p.add_argument('--write-summary',action='store_true');args=p.parse_args()
    elf=reader()(args.elf);c=json_file(DOC+'/contract.json');source=(ROOT/SOURCE).read_text();facts=(ROOT/FACTS).read_text();before=(ROOT/SHARED_BEFORE).read_text()
    snippets=verify(elf,c,source,facts,before);groups=negatives(elf,c,source,facts,before,snippets)
    report=dict(status='PASS',prefixCalls=49,prefixBytes=923,addedBytes=62,oldFixedEntries=[33,34,37,40,43,46],nextCall='4d93c0',nextOffset='91168',sameRootAt268And91158=True,managedCleanupExplicit=True,source910d0CleanupEntry=None,source910d0CleanupBehavior='Unknown',source910d0CleanupExecuted=False,independentUnresolved=13,inventoryReductionFromComposition=0,negativeGroups=groups,negativeTests=sum(groups.values()),originalCodeExecuted=False)
    rendered=json.dumps(report,indent=2)+'\n';path=ROOT/DOC/'source-verification.json'
    if args.write_summary:path.write_text(rendered)
    else:require(path.read_text()==rendered,'source summary reproduced from actual bytes')
    print(rendered,end='')
EXPECTED = {'schemaVersion': 1,
 'authority': 'EXPLICIT_NEW_MANAGED_CLEANUP_COMPOSITION',
 'elfSha256': 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf',
 'newFactory': 'New_Construct49CallManagedCleanupPrefixAt4d9010',
 'fixedEntries': [33, 34, 37, 40, 43, 46, 49],
 'defaultEntry': 33,
 'calls': [{'site': 5083174, 'target': 5190518, 'thisOffset': 0, 'hex': 'e84ba30100'},
           {'site': 5083208, 'target': 5193406, 'thisOffset': 112, 'hex': 'e871ae0100'},
           {'site': 5083226, 'target': 6488428, 'thisOffset': 192, 'hex': 'e80d711500'},
           {'site': 5083244, 'target': 8554336, 'thisOffset': 416, 'hex': 'e8eff63400'},
           {'site': 5083270, 'target': 11391556, 'thisOffset': 616, 'hex': 'e8b9416000'},
           {'site': 5083288, 'target': 5193778, 'thisOffset': 736, 'hex': 'e895af0100'},
           {'site': 5083306, 'target': 4501352, 'thisOffset': 848, 'hex': 'e8b91ef7ff'},
           {'site': 5083324, 'target': 5188834, 'thisOffset': 860, 'hex': 'e8219c0100'},
           {'site': 5083342, 'target': 7739160, 'thisOffset': 936, 'hex': 'e845862800'},
           {'site': 5083360, 'target': 5190712, 'thisOffset': 20728, 'hex': 'e853a30100'},
           {'site': 5083378, 'target': 5511180, 'thisOffset': 20808, 'hex': 'e815870600'},
           {'site': 5083396, 'target': 8393532, 'thisOffset': 20936, 'hex': 'e833823200'},
           {'site': 5083414, 'target': 8815188, 'thisOffset': 21208, 'hex': 'e839f13800'},
           {'site': 5083432, 'target': 5308588, 'thisOffset': 23328, 'hex': 'e87f6f0300'},
           {'site': 5083450, 'target': 10893676, 'thisOffset': 23768, 'hex': 'e82da85800'},
           {'site': 5083468, 'target': 5435876, 'thisOffset': 23792, 'hex': 'e893600500'},
           {'site': 5083486, 'target': 14388700, 'thisOffset': 24240, 'hex': 'e879fc8d00'},
           {'site': 5083504, 'target': 5242232, 'thisOffset': 24320, 'hex': 'e8036c0200'},
           {'site': 5083522, 'target': 5186686, 'thisOffset': 24360, 'hex': 'e8f7920100'},
           {'site': 5083540, 'target': 5186724, 'thisOffset': 24392, 'hex': 'e80b930100'},
           {'site': 5083558, 'target': 4955386, 'thisOffset': 24432, 'hex': 'e84f0bfeff'},
           {'site': 5083576, 'target': 5191064, 'thisOffset': 24480, 'hex': 'e8dba30100'},
           {'site': 5083594, 'target': 5337184, 'thisOffset': 24528, 'hex': 'e891de0300'},
           {'site': 5083612, 'target': 4955386, 'thisOffset': 24616, 'hex': 'e8190bfeff'},
           {'site': 5083630, 'target': 5187644, 'thisOffset': 24664, 'hex': 'e849960100'},
           {'site': 5083648, 'target': 11182148, 'thisOffset': 26680, 'hex': 'e83f0e5d00'},
           {'site': 5083666, 'target': 5194176, 'thisOffset': 26824, 'hex': 'e8a9af0100'},
           {'site': 5083684, 'target': 8282372, 'thisOffset': 26872, 'hex': 'e8dbce3000'},
           {'site': 5083702, 'target': 5368744, 'thisOffset': 291104, 'hex': 'e86d590400'},
           {'site': 5083720, 'target': 11064144, 'thisOffset': 553384, 'hex': 'e803415b00'},
           {'site': 5083738, 'target': 5146992, 'thisOffset': 553504, 'hex': 'e811f70000'},
           {'site': 5083756, 'target': 5194312, 'thisOffset': 553568, 'hex': 'e8d7af0100'},
           {'site': 5083774, 'target': 5189046, 'thisOffset': 553648, 'hex': 'e8339b0100'},
           {'site': 5083792, 'target': 5194464, 'thisOffset': 553704, 'hex': 'e84bb00100'},
           {'site': 5083810, 'target': 5188248, 'thisOffset': 553768, 'hex': 'e8f1970100'},
           {'site': 5083828, 'target': 10635548, 'thisOffset': 554232, 'hex': 'e863b65400'},
           {'site': 5083846, 'target': 10735524, 'thisOffset': 554328, 'hex': 'e8d93c5600'},
           {'site': 5083864, 'target': 5191290, 'thisOffset': 554408, 'hex': 'e89da30100'},
           {'site': 5083882, 'target': 11023144, 'thisOffset': 592872, 'hex': 'e839a05a00'},
           {'site': 5083900, 'target': 5189150, 'thisOffset': 593544, 'hex': 'e81d9b0100'},
           {'site': 5083918, 'target': 9624488, 'hex': 'e895484500', 'thisOffset': 593608},
           {'site': 5083936, 'target': 5188490, 'hex': 'e865980100', 'thisOffset': 593864},
           {'site': 5083954, 'target': 9683724, 'hex': 'e8d52f4600', 'thisOffset': 593928},
           {'site': 5083972, 'target': 9971848, 'thisOffset': 593992, 'hex': 'e83f954a00'},
           {'site': 5083990, 'target': 11232990, 'thisOffset': 594016, 'hex': 'e883d35d00'},
           {'site': 5084008, 'target': 7985380, 'thisOffset': 594104, 'hex': 'e877452c00'},
           {'site': 5084026, 'target': 12374524, 'thisOffset': 594128, 'hex': 'e87d3e6f00'},
           {'site': 5084044, 'target': 5194916, 'thisOffset': 594224, 'hex': 'e813b10100'},
           {'site': 5084070, 'target': 12105900, 'thisOffset': 594264, 'hex': 'e801256b00'}],
 'representedExtents': [112,
                        48,
                        108,
                        188,
                        16,
                        24,
                        0,
                        32,
                        19788,
                        72,
                        120,
                        256,
                        24,
                        32,
                        20,
                        445,
                        76,
                        32,
                        28,
                        32,
                        48,
                        32,
                        76,
                        48,
                        1960,
                        0,
                        24,
                        264208,
                        262168,
                        52,
                        56,
                        48,
                        52,
                        48,
                        16,
                        92,
                        72,
                        38436,
                        668,
                        64,
                        244,
                        16,
                        56,
                        24,
                        84,
                        8,
                        92,
                        24,
                        13],
 'spans': [{'start': 5083152,
            'endExclusive': 5084075,
            'bytes': 923,
            'sha256': 'a8f689ab54ac462c3cd3c373cf35e9a4657ccfc7434fc6b759e45cfda1e25b8d',
            'hex': '554889e54154534883ec1048897de8488b45e84889c7e84ba30100488b45e8488b15aa499b01488d5210488910488b45e84883c0704889c7e871ae0100488b45e84805c00000004889c7e80d711500488b45e84805a00100004889c7e8eff63400488b45e8488d9068020000488b45e84889c64889d7e8b9416000488b45e84805e00200004889c7e895af0100488b45e84805500300004889c7e8b91ef7ff488b45e848055c0300004889c7e8219c0100488b45e84805a80300004889c7e845862800488b45e84805f85000004889c7e853a30100488b45e84805485100004889c7e815870600488b45e84805c85100004889c7e833823200488b45e84805d85200004889c7e839f13800488b45e84805205b00004889c7e87f6f0300488b45e84805d85c00004889c7e82da85800488b45e84805f05c00004889c7e893600500488b45e84805b05e00004889c7e879fc8d00488b45e84805005f00004889c7e8036c0200488b45e84805285f00004889c7e8f7920100488b45e84805485f00004889c7e80b930100488b45e84805705f00004889c7e84f0bfeff488b45e84805a05f00004889c7e8dba30100488b45e84805d05f00004889c7e891de0300488b45e84805286000004889c7e8190bfeff488b45e84805586000004889c7e849960100488b45e84805386800004889c7e83f0e5d00488b45e84805c86800004889c7e8a9af0100488b45e84805f86800004889c7e8dbce3000488b45e84805207104004889c7e86d590400488b45e84805a87108004889c7e803415b00488b45e84805207208004889c7e811f70000488b45e84805607208004889c7e8d7af0100488b45e84805b07208004889c7e8339b0100488b45e84805e87208004889c7e84bb00100488b45e84805287308004889c7e8f1970100488b45e84805f87408004889c7e863b65400488b45e84805587508004889c7e8d93c5600488b45e84805a87508004889c7e89da30100488b45e84805e80b09004889c7e839a05a00488b45e84805880e09004889c7e81d9b0100488b45e84805c80e09004889c7e895484500488b45e84805c80f09004889c7e865980100488b45e84805081009004889c7e8d52f4600488b45e84805481009004889c7e83f954a00488b45e84805601009004889c7e883d35d00488b45e84805b81009004889c7e877452c00488b45e84805d01009004889c7e87d3e6f00488b45e84805301109004889c7e813b10100488b45e8488d9058110900488b45e84889c64889d7e801256b00'},
           {'start': 5084013,
            'endExclusive': 5084075,
            'bytes': 62,
            'sha256': 'ffe8bee6e6dd3d270dcc9446b140c2c89bf761ab8d05684bd3a3b5627a3c86d9',
            'hex': '488b45e84805d01009004889c7e87d3e6f00488b45e84805301109004889c7e813b10100488b45e8488d9058110900488b45e84889c64889d7e801256b00'},
           {'start': 5084075,
            'endExclusive': 5084101,
            'bytes': 26,
            'sha256': 'a77e1794a35f1b5fd779f9c68b06e9920855982fa4ed84ad05447e2bc8371aab',
            'hex': '488b45e8488d9068110900488b45e84889c64889d7e8d7e46b00'}],
 'nextCall': {'site': 5084096,
              'target': 12155036,
              'thisOffset': 594280,
              'hex': 'e8d7e46b00',
              'secondArgument': 'same actual Player',
              'followed': False},
 'originalSixFieldObserveUnchanged': True,
 'managedCleanupDiagnostic': {'entry': 'ObserveManagedCleanup',
                              'cleanupPolicy': 'NEW managed component cleanup',
                              'usesNewManagedCleanup': True,
                              'child910d0SourceCleanupEntry': None,
                              'child910d0SourceCleanupBehavior': 'Unknown',
                              'child910d0SourceCleanupExecuted': False,
                              'availableDuringPartialFailureAndAfterDisposal': True,
                              'child910d0SelectedMeaning': 'selected fixed path includes member, '
                                                           'not a claim that the child returned'},
 'sameOwnerAt268': True,
 'sameOwnerAt91158': True,
 'oldStageValues': [0, 1, 2, 3, 4, 5, 6, 7, 8],
 'newStage': {'name': 'PendingMemberAt4d93c0', 'value': 9},
 'unknownSuffixRanges': [[594220, 594224], [594248, 594264], [594277, 594280]],
 'independentlyUnresolvedMembers': 13,
 'inventoryReductionFromComposition': 0,
 'original910d0CleanupRecovered': False,
 'wholePlayerOriginalCleanupRecovered': False,
 'next91168Implemented': False,
 'newPrefixWrapperRoot': False,
 'perInstanceFieldsAdded': 0,
 'acceptedInputs': [{'path': 'docs/gs-foundation/player-construction-prefix46/evidence/contract.json',
                     'sha256': '91780a22507bd3a8c66b24bc769dfa9902ea5700d08d1747d55fa4d21edae430'},
                    {'path': 'docs/gs-foundation/player-910d0-owned/evidence/adapter-contract.json',
                     'sha256': '1a391f5dd28a82a9205401065f3dc3aa3725b0c4575e82fd8993872989f2152d'},
                    {'path': 'docs/gs-foundation/player-91130-owned/evidence/adapter-contract.json',
                     'sha256': '6ee96cc1a8f75afcf2bf149213d0e422805b3ff819a4062cff50dde23e053aa0'},
                    {'path': 'docs/gs-foundation/player-91158-owned/evidence/adapter-contract.json',
                     'sha256': '73453fffc28db883ecf5a12c47c0ab9d321ad73cd31b0124b9a8006ad9344612'},
                    {'path': 'docs/gs-foundation/player-91130-contract/evidence/contract.json',
                     'sha256': '01fe4769194101dacf255607c97dff476dfc2e1ad3ff950676449c37bc9c71d2'},
                    {'path': 'docs/gs-foundation/player-91158-contract/evidence/contract.json',
                     'sha256': '8decdbc8e7bbfdc85155a9b059a146d374280486c7ad6d74110bc021d0987ca5'}]}
if __name__=='__main__':main()
