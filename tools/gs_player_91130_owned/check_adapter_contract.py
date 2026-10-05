#!/usr/bin/env python3
"""Check bounded source mappings and explicit Unknown/NEW adapter boundaries."""
import argparse
import json
from pathlib import Path
import re
import xml.etree.ElementTree as ET
import check_shared_delta as delta

ROOT = delta.ROOT
SOURCE = 'server/GS/PlayerChild91130/Recovered_PlayerChild91130.cs'
PROJECT = 'server/GS/PlayerChild91130/GsFoundation.PlayerChild91130.csproj'
CONTRACT = delta.EVIDENCE + '/adapter-contract.json'
FROZEN = 'docs/gs-foundation/player-91130-contract/evidence/contract.json'
FROZEN_SHA = '01fe4769194101dacf255607c97dff476dfc2e1ad3ff950676449c37bc9c71d2'


def verify(root=ROOT):
    root = Path(root).resolve()
    frozen_path = delta.safe_path(root, FROZEN)
    if delta.sha(frozen_path) != FROZEN_SHA:
        raise ValueError('frozen static contract SHA256')
    frozen = json.loads(frozen_path.read_text())
    contract = json.loads(delta.safe_path(root, CONTRACT).read_text())
    expected = dict(schemaVersion=1,
        authority='PROVED_FRESH_HEADER_CONSTRUCTION_AND_CLEANUP_WITH_EXPLICIT_NEW_LIFETIME',
        sourceContract=FROZEN, sourceContractSha256=FROZEN_SHA,
        sourceEntry=0x4f44a4, sourceHeaderEntry=0x4f6aee, sourceCleanupEntry=0x4f44be,
        sourcePlayerOffset=0x91130, representedExtent=24, nativeSize=None,
        provedClassName=None, provedElementType=None, unknownPlacementRanges=[[24, 40]],
        constructorWrites=frozen['constructorWrites'], cleanupReads=frozen['cleanupReads'],
        originalFreshBranch=frozen['freshBranches'][0],
        originalNonfreshFirstExcludedCall=frozen['nonfreshFirstExcludedCall'],
        actualHeldHeaderRequired=True, constructionReturnedHeaderBoundariesOnly=True,
        sourceWritePrefixes=[0, 3],
        sourceCapacityCount=dict(whenBothCapturedOperandsNull=0, otherwise='Unknown', nativeAddressesFabricated=False),
        newDomainGuard=dict(afterOriginalNullBranch=True, checksAllFiveCapturedValues=True,
            readsThreeCurrentHeaderFields=True, doesNotRewriteOriginalBranch=True,
            retainsSameOwnerOnRefusal=True, automaticallyRepairs=False),
        nonfreshHandling=dict(lastBeginNonNull='reject at original 4f6e77 -> 4fa3ec',
            lastBeginNullWithOtherNonfreshValues='retain taken null branch then NEW fresh-domain refusal'),
        newConstructionFaultPoints=[[x, 0] for x in ('BeforeHeaderConstruction', 'AfterHeaderConstruction', 'BeforePublication')],
        newCleanupFaultPoints=[['SourceCleanupRead', x] for x in range(5)] + [['SourceNullBranch', 0], ['BeforeManagedDrop', 0]],
        newRollbackBeforePublication=True,
        rollbackDoubleFailure='original exception then retained same owner cleanup exception',
        newReferenceDropSeparate=True,
        limits=dict(nonfreshNativeCleanupImplemented=False, nativeEhClosed=False,
            wholeParentTransitiveFootprintsClosed=False, fixed46Modified=False, next91158Implemented=False,
            prior910d0CleanupKnowledge='Unknown', independentUnresolvedBeforeAcceptance=15,
            independentUnresolvedRecordedHere=15, sharedFilesChanged=1, originalCodeExecuted=False,
            worlddbUsed=False, pausedColumn16Touched=False))
    if contract != expected:
        raise ValueError('exact bounded adapter contract required')
    for key in ('sourceEntry', 'sourceCleanupEntry', 'sourcePlayerOffset', 'representedExtent',
            'nativeSize', 'provedClassName', 'provedElementType', 'unknownPlacementRanges'):
        if contract[key] != frozen[key]:
            raise ValueError('source mapping ' + key)
    source = delta.safe_path(root, SOURCE).read_text()
    writes = re.search(r'SourceWrites\s*=\s*\[(.*?)\];', source, re.S)
    reads = re.search(r'SourceReadSites\s*=\s*\[(.*?)\];', source, re.S)
    if writes is None or reads is None:
        raise ValueError('source write/read table missing')
    actual_writes = [tuple(int(x, 0) for x in row) for row in re.findall(r'new\((0x[0-9a-f]+),\s*(\d+),\s*(\d+),\s*(\d+)\)', writes[1])]
    actual_reads = [tuple(int(x, 0) for x in row) for row in re.findall(r'\((0x[0-9a-f]+),\s*(\d+)\)', reads[1])]
    if actual_writes != [(x['site'], x['offset'], x['width'], x['value']) for x in frozen['constructorWrites']]:
        raise ValueError('exact ordered source write sites')
    if actual_reads != [(x['site'], x['offset']) for x in frozen['cleanupReads']]:
        raise ValueError('exact ordered source read sites')
    actual_loads = re.findall(r'object\?\s+(\w+)\s*=\s*RecordRead\((\d), actual\.(PointerAt\w+)\);', source)
    if actual_loads != [('rangeEnd', '0', 'PointerAt08'), ('rangeBegin', '1', 'PointerAt00'),
            ('capacity', '2', 'PointerAt10'), ('differenceBegin', '3', 'PointerAt00'), ('releaseBegin', '4', 'PointerAt00')]:
        raise ValueError('five actual held header loads, with repeated begin reads')
    snippets = [
        'owner.header = Recovered_FreshVectorHeader.Recovered_ConstructAt4f6aee();',
        'owner.writes.AddRange(SourceWrites);',
        'sourceCapacityCount = capacity is null && differenceBegin is null ? 0 : null;',
        'bool nullBranchTaken = releaseBegin is null;',
        'sourceNullBranch = new(0x4f6e63, nullBranchTaken);',
        'refusal = New_Player91130Refusal.UnrecoveredNonNullRelease;',
        'unrecoveredCallSite = 0x4f6e77; unrecoveredCallTarget = 0x4fa3ec;',
        'refusal = New_Player91130Refusal.NewFreshDomain;',
        'new New_Player91130CleanupException(owner, cleanup)',
        'public int? NativeSize => null;', 'public string? ProvedClassName => null;',
        'public string? ProvedElementType => null;', 'if (stage == New_Player91130Stage.Disposed) return;',
        'if (stage != New_Player91130Stage.Live)', 'public Recovered_Player91130Write[] CopyConstructionWrites() => writes.ToArray();',
        'public Recovered_Player91130Read[] CopyLatestSourceCleanupReads() => reads.ToArray();',
        'if (offset >= 24 || header is not { } actual || writes.Count != 3) return default;',
        'object? current00 = actual.PointerAt00; newGuardReadCount++;',
        'object? current08 = actual.PointerAt08; newGuardReadCount++;',
        'object? current10 = actual.PointerAt10; newGuardReadCount++;',
        'if (rangeEnd is not null || rangeBegin is not null || capacity is not null || differenceBegin is not null ||\n                current00 is not null || current08 is not null || current10 is not null)',
        'At(New_Player91130Point.BeforeManagedDrop, 0);\n            header = null;',
        'newDroppedReferences = 1;']
    for snippet in snippets:
        if source.count(snippet) != 1:
            raise ValueError('unique adapter boundary selector: ' + snippet)
    branch_pos = source.index('sourceNullBranch = new(0x4f6e63, nullBranchTaken);')
    original_refusal = source.index('refusal = New_Player91130Refusal.UnrecoveredNonNullRelease;')
    guard_pos = source.index('object? current00 = actual.PointerAt00;')
    new_refusal = source.index('refusal = New_Player91130Refusal.NewFreshDomain;')
    drop_pos = source.index('At(New_Player91130Point.BeforeManagedDrop, 0);')
    if not branch_pos < original_refusal < guard_pos < new_refusal < drop_pos:
        raise ValueError('original branch/refusal then distinct NEW guard before managed drop')
    project = ET.fromstring(delta.safe_path(root, PROJECT).read_text())
    references = [x.attrib['Include'] for x in project.iter('ProjectReference')]
    if references != ['../AttributeConstruction/GsFoundation.AttributeConstruction.csproj']:
        raise ValueError('only the existing held header dependency is admitted')
    return contract


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=Path, default=ROOT)
    args = parser.parse_args()
    verify(args.root)
    print('PASS: frozen three-write/five-read mappings; actual held loads; distinct original/NEW refusal; explicit Unknown and bounded lifetime')
