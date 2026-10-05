#!/usr/bin/env python3
"""Finite adapter shape/ownership audit; no builds or original execution."""
import copy,hashlib,json,re
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
E='docs/gs-foundation/player-91168-owned/evidence'
P='server/GS/PlayerChild91168/Recovered_PlayerChild91168.cs'
G='server/GS/PlayerChild91168/New_KMeridianScriptIdGlobals.cs'
J='server/GS/PlayerChild91168/GsFoundation.PlayerChild91168.csproj'
def require(ok,message):
    if not ok:raise ValueError(message)
def sha(b):return hashlib.sha256(b).hexdigest()
def metadata(c):require(c==EXPECTED,'exact source metadata, NEW policy, Unknown and limited plan')
def code(source,glob,project):
    require('public sealed class Recovered_PlayerChild91168<TOwner> : IDisposable where TOwner : class' in source,'actual generic owner')
    require('Recovered_OwnerObservation<TOwner> ownerAt00;' in source and 'New_KMeridianScriptIdGlobals? globals;' in source and 'byte byteAt08;' in source,'real typed instance and globals fields')
    require('readonly List<Recovered_Player91168Action> trace = new(6);' in source,'bounded true source prefix trace')
    ordered=['member.ownerAt00 = Recovered_OwnerObservation<TOwner>.Known(player);','member.ownerWritten = true;','member.Did(0, new(0xb978b4,','member.byteAt08 = 0;','member.byteWritten = true;','member.Did(1, new(0xb97998,','uint current = globals.ReadAtB979a3();','member.Did(2, new(0xb979a3,','bool nonzero = current != 0;','member.Did(3, new(0xb979a7,','if (!nonzero)','uint hash = Recovered_KapkArchive.FilenameHash(SourcePath);','member.Did(4, new(0xb979b0,','globals.StoreAtB979be(hash);','member.Did(5, new(0xb979be,','member.At(New_Player91168Point.BeforePublication, 0);','member.published = true;']
    cursor=-1
    for text in ordered:
        require(source.count(text)==1,'one real source operation '+text);at=source.index(text);require(at>cursor,'actual constructor step order');cursor=at
    path='static ReadOnlySpan<byte> SourcePath => "'+r'\\script\\meridian\\meridian_exp_exchg_zhenqi.lua'+'"u8;'
    require(path in source,'literal raw path; no decoding')
    require('if (offset >= 9) return default;' in source and 'public int? NativeSize => null;' in source and 'public string? ProvedClassName => null;' in source,'unproved gaps and names remain unknown')
    require('new(Recovered_Player91168ByteKind.OwnerReference, null, ownerAt00, offset)' in source,'symbolic native owner bytes with real reference')
    cleanup=source[source.index('    public void New_ReleaseManagedReferences()'):source.index('    void Recovered_CleanupAtB978c6()')]
    required=['if (stage == New_Player91168Stage.Disposed) return;','stage = New_Player91168Stage.CleanupIncomplete;','Recovered_CleanupAtB978c6();','if (ownerAt00.Value is not null) { ownerAt00 = default; newOwnerReferenceDrops++; }','if (globals is not null) { globals = null; newGlobalsReferenceDrops++; }','stage = New_Player91168Stage.Disposed;','Fault = null;']
    cursor=-1
    for text in required:
        require(cleanup.count(text)==1,'exact actual release '+text);at=cleanup.index(text);require(at>cursor,'inverse borrowed-reference release order');cursor=at
    require('globals.' not in cleanup and '.Dispose(' not in cleanup,'no shared value reset or borrowed object destruction')
    require('sourceHelperCalls++;\n        Recovered_EmptyCleanupAtB979c2();\n        sourceEmptyPathCompleted = true;' in source and 'static void Recovered_EmptyCleanupAtB979c2() { }' in source,'exact source call and proven complete empty helper')
    require('new New_Player91168CleanupException<TOwner>(member, cleanup)' in source and 'operation,\n                    new New_Player91168CleanupException' in source,'operation first and actual retained member')
    require('public void New_RetryCleanup() => RetainedOwner.New_ReleaseManagedReferences();' in source,'retry the same owner')
    require('ExceptionDispatchInfo.Capture(operation).Throw();' in source,'operation identity on successful rollback')
    require('public sealed class New_KMeridianScriptIdGlobals' in glob and 'uint currentValue;' in glob,'real mutable shared uint32 cell')
    require('New_FromLoadImageZero() => new(0, New_KMeridianScriptIdOrigin.LoadImageZero);' in glob and 'New_FromObservedCurrentValue(uint value) => new(value, New_KMeridianScriptIdOrigin.ObservedCurrentValue);' in glob,'separate explicit NEW origins')
    require('public bool OriginalStartupWritesClosed => false;' in glob,'BSS not startup claim')
    require(glob.count('unchecked((int)currentValue)')==2,'signed projections preserve high bit')
    require('internal uint ReadAtB979a3() => currentValue;' in glob and 'internal void StoreAtB979be(uint actualHashResult) => currentValue = actualHashResult;' in glob,'actual source shared read/store')
    require(re.findall(r'^    (?:private )?(?:readonly )?(uint|bool|int|Lazy<[^>]+>) (\w+);',glob,re.M)==[('uint','currentValue')],'only actual shared DWORD field, no once flag')
    refs=re.findall(r'<ProjectReference Include="([^"]+)"',project)
    require(refs==['../ActorSubobjects/GsFoundation.ActorSubobjects.csproj','../Pak/Recovered.GsPak.csproj'],'only exact accepted typed owner and pure hash dependencies')
    require('<CheckForOverflowUnderflow>true</CheckForOverflowUnderflow>' in project,'checked project tests explicit unchecked high bit')

def main():
    c=json.loads((ROOT/E/'adapter-contract.json').read_text());metadata(c)
    require(sha((ROOT/'docs/gs-foundation/player-91168-contract/evidence/contract.json').read_bytes())==c['sourceContractSha256'],'exact published source contract')
    for p,h in c['productionFiles'].items():require(sha((ROOT/p).read_bytes())==h,'fixed reviewed source '+p)
    s=(ROOT/P).read_text();g=(ROOT/G).read_text();j=(ROOT/J).read_text();code(s,g,j)
    count=0
    def reject(fn):
        nonlocal count
        try:fn()
        except ValueError:count+=1;return
        raise AssertionError('bad adapter accepted')
    for k,v in c.items():
        bad=copy.deepcopy(c);bad[k]=None if v is not None else 'invented';reject(lambda bad=bad:metadata(bad))
    changes=[(P,'Known(player)','Known(default)'),(P,'member.byteAt08 = 0;','member.byteAt08 = 1;'),(P,'uint current = globals.ReadAtB979a3();','uint current = 0;'),(P,'bool nonzero = current != 0;','bool nonzero = current == 0;'),(P,'Recovered_KapkArchive.FilenameHash(SourcePath)','0x80e65837U'),(P,'globals.StoreAtB979be(hash);','globals.StoreAtB979be(0);'),(P,'if (offset >= 9) return default;','if (offset >= 6168) return default;'),(P,'OwnerReference, null, ownerAt00, offset','OwnerReference, 0, ownerAt00, offset'),(P,'RetainedOwner.New_ReleaseManagedReferences()','default(Recovered_PlayerChild91168<TOwner>)!.New_ReleaseManagedReferences()'),(P,'ownerAt00 = default; newOwnerReferenceDrops++;','newOwnerReferenceDrops++;'),(P,'globals = null; newGlobalsReferenceDrops++;','globals.StoreAtB979be(0); globals = null; newGlobalsReferenceDrops++;'),(P,'static void Recovered_EmptyCleanupAtB979c2() { }','static void Recovered_EmptyCleanupAtB979c2() { throw new Exception(); }'),(G,'unchecked((int)currentValue)','checked((int)currentValue)'),(G,'new(value, New_KMeridianScriptIdOrigin.ObservedCurrentValue)','new(0, New_KMeridianScriptIdOrigin.ObservedCurrentValue)'),(G,'ReadAtB979a3() => currentValue','ReadAtB979a3() => 0'),(G,'    uint currentValue;','    uint currentValue;\n    bool initialized;'),(G,'currentValue = actualHashResult;','currentValue = 0;'),(J,'../Pak/Recovered.GsPak.csproj','../Unknown/Unproved.csproj')]
    for path,a,b in changes:
        original={P:s,G:g,J:j}[path];require(a in original,'negative source target exists');changed=original.replace(a,b)
        reject(lambda path=path,changed=changed:code(changed if path==P else s,changed if path==G else g,changed if path==J else j))
    print(f'PASS: exact 3 new source/project files, source order and shared value identity, NEW release/Unknown limits; {count} adapter negative cases')

EXPECTED = {'schemaVersion': 1,
 'authority': 'NEW_MANAGED_OWNER_WITH_SOURCE_ORDERED_CONSTRUCTION',
 'baselineCommit': 'f6a4eeb6a0b36eae320794182704d1473d5ae810',
 'sourceContractSha256': '370d2afddf7d6296c8c7a6d2930518f791c58637cc594ed50f47ce44eab8fb72',
 'productionFiles': {'server/GS/PlayerChild91168/Recovered_PlayerChild91168.cs': '8309f39547d0ecb92b453f5742435ee2498a85e6f37ddf9f5c9d0b36e8b8ade5',
                     'server/GS/PlayerChild91168/New_KMeridianScriptIdGlobals.cs': '6058668fe267597e396c5e35125a77fa83e26dd486e8655517a7e998ba8efd9b',
                     'server/GS/PlayerChild91168/GsFoundation.PlayerChild91168.csproj': '5ea663b58dccbf94b30cd0f726f93ad109601b384691548cb75c5fdfec819ff5'},
 'sourceEntry': 12155036,
 'sourceCleanupEntry': 12155078,
 'sourceCleanupHelper': 12155330,
 'sourcePlayerOffset': 594280,
 'representedExtent': 9,
 'unknownPlacementRange': [9, 6168],
 'nativeSize': None,
 'provedClassName': None,
 'sourceInstanceWrites': [{'site': 12155060,
                           'offset': 0,
                           'width': 8,
                           'kind': 'actual typed borrowed Player reference'},
                          {'site': 12155288,
                           'offset': 8,
                           'width': 1,
                           'value': 0}],
 'sharedGlobal': {'symbol': '_ZN9KMeridian18ms_nExpChgScriptIdE',
                  'address': 61545824,
                  'got': 32034448,
                  'representation': 'actual shared uint32 cell',
                  'factories': ['New_FromLoadImageZero',
                                'New_FromObservedCurrentValue'],
                  'loadImageZeroIsStartupCompletion': False,
                  'currentInputType': 'uint',
                  'highBitProjection': 'unchecked int bit reinterpretation',
                  'condition': 'captured actual current DWORD != 0',
                  'coldHashResult': 2162579511,
                  'independentOnceFlag': False,
                  'borrowed': True,
                  'disposedByMember': False,
                  'resetByCleanup': False,
                  'currentInputOrigin': 'caller-supplied current uint32 for '
                                        'this implementation; no original GS '
                                        'observation',
                  'concurrencyDomain': 'externally serialized calls and holder '
                                       'writes; original multi-thread '
                                       'coordination not recovered'},
 'sourceSteps': [{'index': 0, 'kind': 'OwnerWrite', 'site': 12155060},
                 {'index': 1, 'kind': 'ByteWrite', 'site': 12155288},
                 {'index': 2, 'kind': 'GlobalRead', 'site': 12155299},
                 {'index': 3, 'kind': 'NonzeroBranch', 'site': 12155303},
                 {'index': 4,
                  'kind': 'PathHash',
                  'site': 12155312,
                  'coldOnly': True},
                 {'index': 5,
                  'kind': 'GlobalWrite',
                  'site': 12155326,
                  'coldOnly': True}],
 'reuse': {'project': 'server/GS/Pak/Recovered.GsPak.csproj',
           'method': 'Recovered_KapkArchive.FilenameHash',
           'sourceEntry': 16082955,
           'pathSourceAddress': 21748384,
           'rawPathBytes': 46,
           'pathHex': '5c7363726970745c6d6572696469616e5c6d6572696469616e5f6578705f65786368675f7a68656e71692e6c7561',
           'nativeTerminatorExcludedFromManagedSpan': True,
           'opensArchive': False},
 'cleanup': {'originalHelperCallsPerCompletedAttempt': 1,
             'originalObjectReads': 0,
             'originalObjectWrites': 0,
             'originalGlobalReads': 0,
             'originalGlobalWrites': 0,
             'newDropOrder': ['borrowed Player reference',
                              'borrowed shared globals reference'],
             'failedCleanupRetainsSameMember': True,
             'successfulDropNotRepeated': True,
             'viewsInvalidatedAtCleanupStart': True,
             'copiedObservationsRemainStable': True,
             'constructionRollbackIsNew': True,
             'nativeEhClosed': False,
             'globalStoreNeverRolledBack': True},
 'faultPlan': {'coldConstructorHooks': 13,
               'warmConstructorHooks': 9,
               'cleanupHooks': 5,
               'singleConstructorFailures': 22,
               'directCleanupFailures': 10,
               'retainedOperationCleanupPairs': 110,
               'plannedFailureCases': 142,
               'isRuntimeResult': False},
 'limits': {'sharedProductionChanges': 0,
            'oldMatricesRequired': 0,
            'originalExecution': False,
            'worlddbUsed': False,
            'pausedColumn16Touched': False,
            'stoppedLuaBranchTouched': False,
            'nextMemberImplemented': False,
            'new50FactoryAdded': False,
            'defaultPrefixChanged': False,
            'independentUnresolvedCountBeforeAcceptance': 13,
            'prior910d0CleanupKnowledge': 'Unknown'}}
if __name__=="__main__":main()
