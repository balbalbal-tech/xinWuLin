#!/usr/bin/env python3
"""Finite source/adapter boundary verification; no managed or original execution."""
import argparse,copy,hashlib,json,re,xml.etree.ElementTree as ET
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
DOC='docs/gs-foundation/player-91158-owned/evidence'
SOURCE='server/GS/PlayerChild91158/Recovered_PlayerChild91158.cs'
FROZEN='docs/gs-foundation/player-91158-contract/evidence/contract.json'
FROZEN_SHA='8decdbc8e7bbfdc85155a9b059a146d374280486c7ad6d74110bc021d0987ca5'
def require(ok,message):
    if not ok:raise ValueError(message)
def check_contract(c):require(c==EXPECTED,'exact source/NEW/Unknown/lifetime contract')
def check_source(source):
    table=re.search(r'SourceWrites\s*=\s*\[(.*?)\];',source,re.S);require(table is not None,'three source records')
    rows=re.findall(r'new\((0x[0-9a-f]+),\s*(\d+),\s*(\d+),\s*Recovered_Player91158ByteKind\.(\w+),\s*(null|\d+)\)',table[1])
    require(rows==[('0xb8b8c0','0','8','OwnerReference','null'),('0xb8b8c7','12','1','Scalar','0'),('0xb8b8cf','8','4','Scalar','0')],'typed owner has no numeric pointer; source order/widths')
    snippets=[
      'Recovered_OwnerObservation<TOwner> ownerAt00;', 'uint dwordAt08;', 'byte byteAt0c;',
      'readonly List<Recovered_Player91158Write> writes = new(3);',
      'member.ownerAt00 = Recovered_OwnerObservation<TOwner>.Known(player);',
      'member.byteAt0c = 0;', 'member.dwordAt08 = 0;',
      'writes.Add(SourceWrites[index]);',
      'writes.Count >= 1 ? ownerAt00 : default,',
      'writes.Count >= 3 ? dwordAt08 : null,', 'writes.Count >= 2 ? byteAt0c : null);',
      'new(Recovered_Player91158ByteKind.OwnerReference, null, ownerAt00, offset)',
      'if (offset >= 13) return default;',
      'unchecked((byte)(dwordAt08 >> (8 * (offset - 8))))',
      'new(Recovered_Player91158ByteKind.Scalar, byteAt0c, default, null)',
      'if (stage != New_Player91158Stage.Live)',
      'if (stage == New_Player91158Stage.Disposed) return;',
      'new New_Player91158CleanupException<TOwner>(member, cleanup)',
      'ExceptionDispatchInfo.Capture(operation).Throw();',
      'public int? NativeSize => null;', 'public string? ProvedClassName => null;',
      'Recovered_EmptyCleanupAtB8b8d8();',
      'static void Recovered_EmptyCleanupAtB8b8d8() { }',
      'bool heldReference = ownerAt00.Value is not null;',
      'newReferencePresenceReads = 1;', 'ownerAt00 = default;',
      'newReferenceAssignments = 1;', 'newDroppedOwnerReferences = heldReference ? 1 : 0;',
      'public Recovered_Player91158Write[] CopyConstructionWrites() => writes.ToArray();']
    for text in snippets:require(source.count(text)==1,'unique actual operation '+text)
    construction=[source.index('member.'+text) for text in ['At(New_Player91158Point.BeforeSourceWrite, 0);','ownerAt00 = Recovered_OwnerObservation<TOwner>.Known(player);','Wrote(0);','At(New_Player91158Point.BeforeSourceWrite, 1);','byteAt0c = 0;','Wrote(1);','At(New_Player91158Point.BeforeSourceWrite, 2);','dwordAt08 = 0;','Wrote(2);','At(New_Player91158Point.BeforePublication, 0);','published = true;']]
    require(construction==sorted(construction),'actual ordered assignments before write records/publication')
    cleanup=[source.index(text) for text in ['stage = New_Player91158Stage.CleanupIncomplete;','At(New_Player91158Point.BeforeSourceCleanup, 0);','Recovered_EmptyCleanupAtB8b8d8();','sourceEmptyPathCompleted = true;','At(New_Player91158Point.AfterSourceCleanup, 0);','At(New_Player91158Point.BeforeManagedDrop, 0);','bool heldReference = ownerAt00.Value is not null;','ownerAt00 = default;','newDroppedOwnerReferences = heldReference ? 1 : 0;','stage = New_Player91158Stage.Disposed;','Fault = null;']]
    require(cleanup==sorted(cleanup),'empty source body precedes separately counted NEW drop')
    code=re.sub(r'//[^\n]*','',source)
    require(not re.search(r'\.Dispose\s*\(',code),'borrowed root is never disposed')
    require('Recovered_InitializeAt5e9e48' not in code and 'new byte[' not in code,'no larger owner initializer or allocated unknown-gap byte backing')
    require(len(re.findall(r'public static Recovered_PlayerChild91158<TOwner> ',code))==1,'one fixed public factory')
    return snippets

def verify(root=ROOT):
    root=Path(root);raw=(root/FROZEN).read_bytes();require(hashlib.sha256(raw).hexdigest()==FROZEN_SHA,'published original proof contract')
    frozen=json.loads(raw);c=json.loads((root/DOC/'adapter-contract.json').read_text());check_contract(c)
    for name in ['sourceEntry','sourceCleanupEntry','sourcePlayerOffset','representedExtent','nativeSize','provedClassName','constructorWrites','unknownPlacementRanges']:require(c[name]==frozen[name],'direct source mapping '+name)
    source=(root/SOURCE).read_text();snippets=check_source(source)
    project=ET.fromstring((root/'server/GS/PlayerChild91158/GsFoundation.PlayerChild91158.csproj').read_text())
    require([x.attrib['Include'] for x in project.iter('ProjectReference')]==['../ActorSubobjects/GsFoundation.ActorSubobjects.csproj'],'only existing typed owner observation dependency')
    return c,source,snippets

def negatives(c,source,snippets):
    count=0
    def reject(action):
        nonlocal count
        try:action()
        except ValueError:count+=1;return
        raise AssertionError('bad contract/source accepted')
    for key,value in c.items():
        bad=copy.deepcopy(c);bad[key]=None if value is not None else 'invented';reject(lambda bad=bad:check_contract(bad))
    for snippet in snippets:
        bad=source.replace(snippet,'/* missing actual boundary */',1);reject(lambda bad=bad:check_source(bad))
    for before,after in [('member.byteAt0c = 0;','member.byteAt0c = 1;'),('member.dwordAt08 = 0;','member.dwordAt08 = 1;'),('OwnerReference, null)','OwnerReference, 0)')]:
        require(before in source,'negative selector');reject(lambda before=before,after=after:check_source(source.replace(before,after,1)))
    return count

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--root',type=Path,default=ROOT);args=p.parse_args();c,source,snippets=verify(args.root);count=negatives(c,source,snippets)
    print(f'PASS: actual borrowed root then BYTE/DWORD;13 typed/scalar bytes;3-byte Unknown gap; complete empty source cleanup versus NEW reference release; {count} source/contract negatives')
EXPECTED = {'schemaVersion': 1,
 'authority': 'PROVED_THREE_WRITES_EMPTY_CLEANUP_WITH_NEW_BORROWED_REFERENCE_LIFETIME',
 'sourceContract': 'docs/gs-foundation/player-91158-contract/evidence/contract.json',
 'sourceContractSha256': '8decdbc8e7bbfdc85155a9b059a146d374280486c7ad6d74110bc021d0987ca5',
 'sourceEntry': 12105900,
 'sourceCleanupEntry': 12105944,
 'sourcePlayerOffset': 594264,
 'representedExtent': 13,
 'nativeSize': None,
 'provedClassName': None,
 'constructorWrites': [{'site': 12105920,
                        'offset': 0,
                        'width': 8,
                        'kind': 'PlayerReference',
                        'value': 'actual second argument'},
                       {'site': 12105927, 'offset': 12, 'width': 1, 'kind': 'Scalar', 'value': 0},
                       {'site': 12105935, 'offset': 8, 'width': 4, 'kind': 'Scalar', 'value': 0}],
 'unknownPlacementRanges': [[13, 16]],
 'sourceOwner': {'actualTypedPlayerRequired': True,
                 'numericNativeAddress': None,
                 'borrowed': True,
                 'dereferenced': False,
                 'disposed': False},
 'sourceCleanup': {'completeEmptyBody': True,
                   'objectReads': 0,
                   'objectWrites': 0,
                   'calls': 0,
                   'branches': 0,
                   'allocationReleases': 0},
 'newConstructionPoints': [['BeforeSourceWrite', 0],
                           ['BeforeSourceWrite', 1],
                           ['BeforeSourceWrite', 2],
                           ['AfterSourceWrite', 0],
                           ['AfterSourceWrite', 1],
                           ['AfterSourceWrite', 2],
                           ['BeforePublication', 0]],
 'newCleanupPoints': [['BeforeSourceCleanup', 0], ['AfterSourceCleanup', 0], ['BeforeManagedDrop', 0]],
 'sourceKnownPrefixes': [0, 8, 9, 13],
 'constructorWriteOrder': [0, 12, 8],
 'managedOwnerObservationDependency': 'Recovered_OwnerObservation<TOwner>',
 'newCleanup': {'invalidatesViewsAtStart': True,
                'dropsOnlyMemberRootReference': True,
                'doesNotDisposeBorrowedRoot': True,
                'readsActualReferencePresence': 1,
                'referenceAssignments': 1,
                'droppedReferenceCount': '1 iff actual reference present, otherwise0',
                'scalarFieldsCleared': False,
                'noSourceNonfreshGuardInvented': True,
                'retainsActualMemberOnFailure': True,
                'repeatSuccessfulReleaseInert': True},
 'newConstructorRollback': {'reusesProvedEmptyBody': True,
                            'notNativeEh': True,
                            'operationExceptionFirst': True,
                            'retainedSameMemberSecond': True,
                            'originalExceptionIdentityPreservedOnSuccessfulRollback': True},
 'limits': {'fixed46Modified': False,
            'next91168Implemented': False,
            'prefix48Implemented': False,
            'nativeEhClosed': False,
            'prior910d0CleanupKnowledge': 'Unknown',
            'independentUnresolvedBeforeAcceptance': 14,
            'independentUnresolvedRecordedHere': 14,
            'sharedSourceChanges': 0,
            'originalCodeExecuted': False,
            'worlddbUsed': False,
            'pausedColumn16Touched': False}}
if __name__=='__main__':main()
