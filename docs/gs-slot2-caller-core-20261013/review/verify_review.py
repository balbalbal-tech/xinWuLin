#!/usr/bin/env python3
"""Independent read-only fixture/actual/provenance audit. Does not use any SDK."""
from pathlib import Path
import hashlib
import json
import sys

ROOT=Path(__file__).resolve().parent.parent
C=ROOT/'gs-slot2-caller-core-candidate-20261013'
S=ROOT/'gs-slot2-readiness-20261013'

def sha(path): return hashlib.sha256(path.read_bytes()).hexdigest()
def read(path): return json.loads(path.read_text())

def main():
    final='--final' in sys.argv
    manifest=read(S/'MANIFEST.json')
    assert (S/'MANIFEST.json').read_bytes()==(C/'overlay/docs/gs-slot2-caller-core-20261013/source/MANIFEST.json').read_bytes()
    frozen=[]
    for row in manifest['files']:
        source=S/row['path']
        assert source.stat().st_size==row['bytes'] and sha(source)==row['sha256']
        copy=C/'overlay/docs/gs-slot2-caller-core-20261013/source'/row['path']
        assert copy.read_bytes()==source.read_bytes()
        frozen.append(row['path'])
    deps=[]
    for row in read(C/'logs/dependency-copies.json'):
        source=ROOT/row['source']; copied=C/row['copied']
        assert sha(source)==sha(copied)==row['sha256']
        assert source.stat().st_size==copied.stat().st_size==row['bytes']
        deps.append({'path':row['copied'],'sha256':row['sha256']})
    scalar_manifest=read(ROOT/'gs-scalar-pair-core-candidate-20261013/MANIFEST.json')
    scalar_record=next(r for r in scalar_manifest['files'] if r['path']=='server/GS/ScalarPairAttributeHelpers/Recovered_ScalarPairAttributeHelpers.cs')
    assert scalar_record['sha256']=='ce7c0340bd2ea66307c73fc12a5f2dce14f8843578eb1e33b82ada38b88e7574'
    sources=['server/GS/Slot2AttributeCaller/Recovered_Slot2AttributeCaller.cs','tests/GsSlot2AttributeCaller/Program.cs']
    source_rows=[]
    for name in sources:
        a=C/'overlay'/name
        source_rows.append({'path':name,'sha256':sha(a)})
        if final: assert a.read_bytes()==(C/'verification-tree'/name).read_bytes()
    frozen_cases=read(S/'oracle/source_scenarios.json')
    frozen_linked=read(S/'oracle/linked_scenarios.json')
    actual_path=C/'logs/actual-slot2-results.json'
    actual=read(actual_path)
    assert actual['fixture_sha256']==sha(S/'oracle/source_scenarios.json')
    assert actual['linked_fixture_sha256']==sha(S/'oracle/linked_scenarios.json')
    assert actual['source_scenarios']==len(frozen_cases['scenarios'])==len(actual['scenarios'])==223
    assert actual['linked_two_call_scenarios']==len(frozen_linked['scenarios'])==len(actual['linked_scenarios'])==16
    assert actual['new_guard_cases']==19 and actual['assertions']==3709
    count=0
    def compare(expected_case,actual_case):
        nonlocal count
        assert expected_case['id']==actual_case['id']
        assert actual_case['result']=='PASS'
        for field in ['observable_reads','final_state','consumed']:
            assert actual_case[field]==expected_case['expected'][field],(expected_case['id'],field)
        assert set(actual_case)=={'id','result','observable_reads','final_state','consumed'}
        count+=len(actual_case['observable_reads'])
    for expected_case,actual_case in zip(frozen_cases['scenarios'],actual['scenarios']): compare(expected_case,actual_case)
    for expected_seq,actual_seq in zip(frozen_linked['scenarios'],actual['linked_scenarios']):
        assert expected_seq['id']==actual_seq['id']
        for part in ['first','second']: compare(expected_seq[part],actual_seq[part])
        state=bytearray.fromhex(actual_seq['first']['final_state']['checker_hex']); state[0x1bc]=0
        assert state.hex()==expected_seq['second']['input']['initial_checker_hex']
    assets=read(C/'logs/offline-assets-audit.json')
    assert len(assets)==6
    for entry in assets:
        assert entry['sources']=={} and entry['package_count']==0
        assert all(value=='project' for value in entry['libraries'].values())
        assert sha(C/entry['path'])==entry['sha256']
    negative=None
    if final:
        negative=read(C/'logs/negative-test-results.json')
        assert negative['result']=='PASS' and negative['semantic_mutations']==14
        assert negative['all_mutants_compiled'] and negative['missing_fixtures']==negative['empty_fixtures']==2
        assert negative['source_restored_sha256']==source_rows[0]['sha256']
        assert len(negative['results'])==18
        for entry in negative['results']:
            assert entry['test_exit']!=0
            logdir=C/'logs/negative-tests'
            if entry['kind']=='compiled-semantic-mutation':
                assert entry['build_exit']==0
                log=(logdir/(entry['name']+'-build.log')).read_text()
                assert 'Build succeeded.' in log and '0 Warning(s)' in log and '0 Error(s)' in log
                assert (logdir/(entry['name']+'-test.log')).read_text().splitlines()[0]==entry['first_failure']
            else:
                assert (logdir/(entry['name']+'.log')).read_text().splitlines()[0]==entry['first_failure']
        log=(C/'logs/build-and-test-01.log').read_text()
        assert log.count('Build succeeded.')==3 and log.count('0 Warning(s)')==3 and log.count('0 Error(s)')==3
        assert '14079507 helper calls; 50094729 assertions' in log and '1179894 assertions' in log
        assert (C/'logs/negative-tests/restored-final-test.log').read_text().strip()==negative['final_test']
    print(json.dumps({'result':'PASS' if final else 'INTERIM_PASS_NEGATIVES_PENDING',
          'scope':'Read-only final source/consumer review and independent comparison of actual port traces/final state to pre-production frozen oracle. No SDK/original ELF execution by reviewer; no Host/network equivalence claim.',
          'reviewed_sources':source_rows,'frozen_files_byte_identical':len(frozen),'unchanged_dependency_files':len(deps),
          'scalar_helper_sha256':scalar_record['sha256'],'source_scenarios':223,'linked_two_call_sequences':16,
          'actual_port_events_compared':count,'new_guards':19,'candidate_assertions':3709,
          'actual_results_sha256':sha(actual_path),'verified_offline_assets':6,
          'compiled_semantic_mutants_rejected':14 if negative else None,
          'missing_empty_fixture_fail_closed':bool(negative),
          'missing_fixture_cases':2 if negative else None,'empty_fixture_cases':2 if negative else None},indent=2))

if __name__=='__main__': main()
