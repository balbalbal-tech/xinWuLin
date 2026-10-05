#!/usr/bin/env python3
"""Small source-order/lifetime audit for the scalar-only member; never builds or executes GS."""
import copy,hashlib,json,re
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
E='docs/gs-foundation/player-92980-owned/evidence'
P='server/GS/PlayerChild92980/Recovered_PlayerChild92980.cs'
J='server/GS/PlayerChild92980/GsFoundation.PlayerChild92980.csproj'
def require(ok,message):
    if not ok:raise ValueError(message)
def sha(raw):return hashlib.sha256(raw).hexdigest()
def metadata(c):require(c==EXPECTED,'exact scalar owner metadata and limited policy')
def code(s,p):
    require('public static Recovered_PlayerChild92980 Recovered_ConstructAtC71398() => Construct(null);' in s,'one fixed zero-argument source factory')
    require('uint dwordAt00, dwordAt04, dwordAt08;' in s,'three actual raw-bit fields')
    require('readonly List<Recovered_Player92980Write> writes = new(3);' in s,'finite actual completed-write trace')
    ordered=['member.At(New_Player92980Point.BeforeSourceWrite, 0);','member.dwordAt00 = 0;','member.Wrote(0);','member.At(New_Player92980Point.BeforeSourceWrite, 1);','member.dwordAt04 = 0;','member.Wrote(1);','member.At(New_Player92980Point.BeforeSourceWrite, 2);','member.dwordAt08 = uint.MaxValue;','member.Wrote(2);','member.At(New_Player92980Point.BeforePublication, 0);','member.published = true;']
    cursor=-1
    for text in ordered:
        require(s.count(text)==1,'exact actual scalar step '+text);at=s.index(text);require(at>cursor,'source write order');cursor=at
    require('writes.Count >= 1 ? dwordAt00 : null' in s and 'writes.Count >= 2 ? dwordAt04 : null' in s and 'writes.Count >= 3 ? dwordAt08 : null' in s,'actual fields and per-write knownness')
    require('if (offset >= 12) return null;' in s and 'if (writes.Count <= index) return null;' in s,'unwritten bytes and placement gap remain Unknown')
    require('BitsAt08 is uint value ? unchecked((int)value) : null' in s,'all-one bit projection without checked conversion')
    require('public int? NativeSize => null;' in s and 'public string? ProvedClassName => null;' in s and 'public string? ProvedFieldTypes => null;' in s,'unknown original type and size')
    release=s[s.index('    public void New_ReleaseManagedLifetime()'):s.index('    // Full c713c2')]
    ordered=['if (stage == New_Player92980Stage.Disposed) return;','stage = New_Player92980Stage.CleanupIncomplete;','Recovered_EmptyCleanupAtC713c2();','sourceEmptyPathCompleted = true;','At(New_Player92980Point.BeforeManagedRelease, 0);','newLifetimeReleases++;','stage = New_Player92980Stage.Disposed;','Fault = null;']
    cursor=-1
    for text in ordered:
        require(release.count(text)==1,'actual lifecycle operation '+text);at=release.index(text);require(at>cursor,'source-empty cleanup then NEW lifecycle');cursor=at
    require(not any(x in release for x in ('dwordAt','writes.Clear','Array.Clear','Dispose(')),'no source scalar clearing or new ownership invented')
    require('static void Recovered_EmptyCleanupAtC713c2() { }' in s,'only the proved complete empty source function')
    require('if (stage != New_Player92980Stage.Live)' in s,'live views invalidated at release start')
    require('operation,\n                    new New_Player92980CleanupException(member, cleanup)' in s and 'RetainedOwner.New_ReleaseManagedLifetime()' in s and 'ExceptionDispatchInfo.Capture(operation).Throw();' in s,'original error and same actual failed owner retained')
    require('<ProjectReference' not in p and '<PackageReference' not in p,'no production dependency/context')
    require('<CheckForOverflowUnderflow>true</CheckForOverflowUnderflow>' in p,'otherwise checked arithmetic')
def main():
    c=json.loads((ROOT/E/'adapter-contract.json').read_text());metadata(c)
    require(sha((ROOT/'docs/gs-foundation/player-92980-contract/evidence/contract.json').read_bytes())==c['acceptedStaticContractSha256'],'exact accepted static contract')
    for p,h in c['productionFiles'].items():require(sha((ROOT/p).read_bytes())==h,'exact reviewed source/project '+p)
    s=(ROOT/P).read_text();p=(ROOT/J).read_text();code(s,p);count=0
    def reject(fn):
        nonlocal count
        try:fn()
        except ValueError:count+=1;return
        raise AssertionError('bad adapter accepted')
    for k in ('sourceWrites','originalFieldTypes','unknownPlacementRange','ownership','cleanup','publicFactory','limits'):
        bad=copy.deepcopy(c);bad[k]='invented' if c[k] is None else None;reject(lambda bad=bad:metadata(bad))
    changes=[('member.dwordAt00 = 0;','member.dwordAt00 = 1;'),('member.dwordAt08 = uint.MaxValue;','member.dwordAt08 = 0;'),('writes.Count >= 2 ? dwordAt04 : null','writes.Count >= 1 ? dwordAt04 : null'),('if (offset >= 12) return null;','if (offset >= 24) return null;'),('unchecked((int)value)','checked((int)value)'),('sourceEmptyPathCompleted = true;','sourceEmptyPathCompleted = true; dwordAt00 = 0;'),('if (stage != New_Player92980Stage.Live)','if (stage == New_Player92980Stage.Constructing)'),('new New_Player92980CleanupException(member, cleanup)','new New_Player92980CleanupException(new Recovered_PlayerChild92980(), cleanup)')]
    for before,after in changes:
        require(before in s,'exact negative selector');reject(lambda changed=s.replace(before,after):code(changed,p))
    first='member.At(New_Player92980Point.BeforeSourceWrite, 1);\n            member.dwordAt04 = 0;\n            member.Wrote(1);'
    second='member.At(New_Player92980Point.BeforeSourceWrite, 2);\n            member.dwordAt08 = uint.MaxValue;\n            member.Wrote(2);'
    require(first in s and second in s,'order negative selectors');bad=s.replace(first,'TEMP_ORDER').replace(second,first).replace('TEMP_ORDER',second);reject(lambda:code(bad,p))
    print(f'PASS: two exact new source/project files; three real ordered uint32 fields, no context/shared delta, NEW lifetime; {count} risk-selected adapter negatives')

EXPECTED = {'schemaVersion': 1,
 'authority': 'NEW_MANAGED_SCALAR_OWNER_WITH_SOURCE_ORDERED_WRITES',
 'acceptedStaticContractSha256': 'e6b872745a5edbcb5f09cf85210669fb833a3a42eed02fa3d5bb4105df4c42ec',
 'productionFiles': {'server/GS/PlayerChild92980/Recovered_PlayerChild92980.cs': '7586574c8d1e13e7f110b3467c4284cec61fc073be5426b73a9e2ca58582f630',
                     'server/GS/PlayerChild92980/GsFoundation.PlayerChild92980.csproj': '957c763cf21cac9b0bbcfc730c22bc6dbc7db0f49c04633ad623b1b47d9318ba'},
 'sourceEntry': 13046680,
 'sourceCleanupEntry': 13046722,
 'sourcePlayerOffset': 600448,
 'representedExtent': 12,
 'placementDistance': 24,
 'unknownPlacementRange': [12, 24],
 'nativeSize': None,
 'provedClassName': None,
 'originalFieldTypes': None,
 'sourceWrites': [{'site': 13046692, 'offset': 0, 'width': 4, 'bits': 0},
                  {'site': 13046702, 'offset': 4, 'width': 4, 'bits': 0},
                  {'site': 13046713,
                   'offset': 8,
                   'width': 4,
                   'bits': 4294967295}],
 'actualFields': ['uint dwordAt00', 'uint dwordAt04', 'uint dwordAt08'],
 'thirdSignedProjection': 'unchecked uint32 bit reinterpretation only, not '
                          'native field type evidence',
 'ownership': {'owner': 'same actual scalar-member instance',
               'borrowedRoot': False,
               'sharedGlobal': False,
               'newStartupContext': False,
               'sourceAllocations': 0,
               'sourceFrees': 0,
               'managedObjectAllocation': 'NEW representation',
               'constructorRollback': 'NEW, not native EH',
               'failedCleanupKeeper': 'same actual member and already-written '
                                      'fields',
               'repeatSuccessfulRelease': 'inert'},
 'cleanup': {'sourceBody': 'complete empty FDE',
             'sourceObjectReads': 0,
             'sourceObjectWrites': 0,
             'sourceCalls': 0,
             'actualFieldValuesPreserved': True,
             'managedEffect': 'NEW lifecycle/view invalidation only',
             'viewsInvalidatedAtCleanupStart': True,
             'copiedObservationsRemainStable': True,
             'diagnosticPrefixPreserved': True},
 'publicFactory': {'name': 'Recovered_ConstructAtC71398',
                   'parameters': [],
                   'arbitraryCompletionCount': False},
 'faultPlan': {'constructorHooks': 7,
               'cleanupHooks': 2,
               'singleConstructionFaults': 7,
               'directCleanupFaults': 2,
               'pairedRollbackFaults': 14,
               'totalFaultCases': 23,
               'isRuntimeResult': False},
 'compiledNegativePlan': {'count': 6,
                          'selectedRisks': ['first DWORD zero value',
                                            'third DWORD all-one sentinel',
                                            'ordered last two writes with same '
                                            'final bytes',
                                            'source cleanup improperly clears '
                                            'actual scalar',
                                            'released view remains usable',
                                            'failed cleanup keeper replaces '
                                            'actual member'],
                          'historicalMatrices': 0},
 'limits': {'sharedProductionChanges': 0,
            'productionProjectReferences': 0,
            'originalExecution': False,
            'worlddbUsed': False,
            'pausedColumn16Touched': False,
            'stoppedLuaBranchTouched': False,
            'nextMemberImplemented': False,
            'newPrefixFactoryAdded': False,
            'defaultPrefixChanged': False,
            'independentUnresolvedBeforeAcceptance': 12,
            'prior910d0CleanupKnowledge': 'Unknown',
            'requiresExternalSerialization': True}}
if __name__=="__main__":main()
