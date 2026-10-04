#!/usr/bin/env python3
"""Verify the adapter's finite contract against the unchanged published source proof."""
import copy
import hashlib
import json
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
SOURCE='docs/gs-foundation/player-910d0-contract/evidence/contract.json'
SOURCE_SHA='bcd7bbc373980ecd17bf9ca81a7f8e4518d7c0b0393e143be5d8207e00729a3b'
CONTRACT='docs/gs-foundation/player-910d0-owned/evidence/adapter-contract.json'

def require(ok,message):
    if not ok:raise ValueError(message)

def expected():
    return dict(schemaVersion=1,authority='PROVED_CONSTRUCTION_AND_EXPLICIT_NEW_MANAGED_LIFETIME',
      sourceContract=SOURCE,sourceContractSha256=SOURCE_SHA,
      sourceEntry=0xbcd1fc,sourcePlayerOffset=0x910d0,representedExtent=92,nativeSize=None,provedClassName=None,
      sourceWrites=[dict(site=s,offset=o,width=n,value=0) for s,o,n in
        [(0xbcd20c,0,8),(0xbcd217,12,4),(0xbcd222,16,8),(0xbcd22e,8,4),(0xbcd24a,24,68)]],
      sourceKnownnessPrefixes=[[],[[0,8]],[[0,8],[12,16]],[[0,8],[12,24]],[[0,24]],[[0,92]]],
      unknownPlacementRanges=[[92,96]],sourceCleanupEntry=None,sourceCleanupBehavior='Unknown',
      sourceCleanupExecuted=False,sourceCleanupOperationCounts=None,
      normalParentFact='CompleteNormalFreshParentEmitsNoMemberCall',
      newStorage=dict(arrayBytes=92,ownsActualArray=True,publicMutableStorage=False),
      newLifetime=dict(guardOnlyCompletedSourceWrites=True,dirtyKnownBytes='refuse and retain same owner',
        guardReadsAreNew=True,clearAndReferenceDropAreNew=True,automaticRepair=False,
        invalidatesViewsBeforeCleanup=True,idempotentSuccessfulRelease=True,retainsSourceWriteHistory=True,
        successfulRollback='rethrow original exception',failedRollback='original exception then retained same owner cleanup exception'),
      newFaultPoints=[['BeforeAllocation',0],['AfterAllocation',0],['AfterSourceWrite',0],['AfterSourceWrite',1],
        ['AfterSourceWrite',2],['AfterSourceWrite',3],['AfterSourceWrite',4],['BeforePublication',0]],
      newCleanupFaultPoint=['BeforeManagedDrop',0],
      nextBoundary=dict(site=0x4d938c,entry=0x4f44a4,playerOffset=0x91130,implemented=False),
      limits=dict(nativeCleanupRecovered=False,nonfreshNativeCleanupClosed=False,nativeEhClosed=False,
        transitiveNativeFootprintsClosed=False,sharedFilesChanged=0,fixed46Modified=False,
        independentUnresolvedBefore=15,independentUnresolvedAfter=15,wholePlayerConstructed=False,
        originalCodeExecuted=False,worlddbUsed=False,pausedColumn16Touched=False))

def verify(contract,source):
    require(contract==expected(),'exact constructor/NEW lifetime contract and preserved unknowns')
    c=source['constructor']
    require((c['entry'],c['representedExtent'],c['provedClassName'],c['nativeSize'])==(0xbcd1fc,92,None,None),'published source identity')
    require(contract['sourceWrites']==c['orderedWrites'],'five exact source operations')
    require(contract['unknownPlacementRanges']==c['unknownPlacementRanges'],'unknown placement gap')
    require(source['parentCleanup']['sourceCleanupEntry'] is None and
            source['parentCleanup']['cleanupBasis']==contract['normalParentFact'],'bounded normal-parent evidence')
    require(not source['limits']['allCalleeTransitiveFootprintsClosed'] and not source['limits']['nativeEhClosed'] and
            not source['limits']['nonfreshCleanupClosed'],'published unknown cleanup limits')

def negatives(contract,source):
    count=0
    def reject(c,s):
        nonlocal count
        try:verify(c,s)
        except ValueError:count+=1;return
        raise AssertionError('invalid adapter/source contract accepted')
    for i in range(5):
        for key in ('site','offset','width','value'):
            bad=copy.deepcopy(contract);bad['sourceWrites'][i][key]+=1;reject(bad,source)
    edits=[(('representedExtent',),96),(('nativeSize',),96),(('provedClassName',),'KPlayerRegularClear'),
      (('unknownPlacementRanges',),[]),(('sourceCleanupEntry',),0x4f44be),(('sourceCleanupBehavior',),'Succeeded'),
      (('sourceCleanupExecuted',),True),(('sourceCleanupOperationCounts',),0),
      (('newStorage','arrayBytes'),96),(('newStorage','publicMutableStorage'),True),
      (('newLifetime','guardReadsAreNew'),False),(('newLifetime','clearAndReferenceDropAreNew'),False),
      (('newLifetime','automaticRepair'),True),(('newLifetime','retainsSourceWriteHistory'),False),
      (('limits','nativeCleanupRecovered'),True),(('limits','independentUnresolvedAfter'),14),
      (('limits','fixed46Modified'),True),(('nextBoundary','implemented'),True)]
    for path,value in edits:
        bad=copy.deepcopy(contract);node=bad
        for key in path[:-1]:node=node[key]
        node[path[-1]]=value;reject(bad,source)
    bad=copy.deepcopy(contract);bad['sourceWrites'].reverse();reject(bad,source)
    bad=copy.deepcopy(contract);bad['newFaultPoints'].pop();reject(bad,source)
    for key in ('nonfreshCleanupClosed','nativeEhClosed','allCalleeTransitiveFootprintsClosed'):
        bad=copy.deepcopy(source);bad['limits'][key]=True;reject(contract,bad)
    return count

def main():
    raw=(ROOT/SOURCE).read_bytes();require(hashlib.sha256(raw).hexdigest()==SOURCE_SHA,'exact published source contract')
    source=json.loads(raw);contract=json.loads((ROOT/CONTRACT).read_text());verify(contract,source)
    count=negatives(contract,source)
    print(f'PASS: exact five source writes/92 bytes; NEW lifetime only; native cleanup Unknown; gap4 and inventory15 preserved; {count} contract negatives')

if __name__=='__main__':main()
