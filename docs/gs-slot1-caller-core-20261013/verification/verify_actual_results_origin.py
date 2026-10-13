#!/usr/bin/env python3
"""Independent artifact review only: reads recorded managed results; never runs GS/SDK."""
import base64, hashlib, json
from pathlib import Path
ROOT = Path(__file__).resolve().parents[2]
RESEARCH = ROOT / 'gs-slot1-readiness-20261013'
CANDIDATE = ROOT / 'gs-slot1-caller-core-candidate-20261013'
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def snap(raw, expected):
    assert len(raw) == 448
    assert raw.hex() == expected['checker_hex']
    assert hashlib.sha256(raw).hexdigest() == expected['checker_sha256']
    assert raw[0x1bc] == expected['count']
    assert raw[0xa8:0x14c].hex() == expected['cache_a8_14c_hex']
    assert raw[0x1a8:0x1bc].hex() == expected['pending_pairs_hex']
man = json.loads((RESEARCH/'oracle/ORACLE_MANIFEST.json').read_text())
for row in man['files'] + man['source_inputs']:
    p = RESEARCH/'oracle'/row['path']
    assert len(p.read_bytes()) == row['bytes'] and sha(p) == row['sha256'], row['path']
assert sha(RESEARCH/'oracle/ORACLE_MANIFEST.json') == '4f99ae631d0d5e3802297a2e9b24f8307af1bab761be7e2679e55e29db631098'
fixtures = json.loads((RESEARCH/'oracle/source_scenarios.json').read_text())['scenarios']
actual = json.loads((CANDIDATE/'logs/actual-slot1-results.json').read_text())
assert (actual['status'],actual['cases'],actual['assertions']) == ('PASS',261,229698)
actual_rows = [r for r in actual['results'] if 'actual_observable_reads' in r]
assert len(actual_rows) == len(fixtures) == 185
actual_by_id = {r['name']:r for r in actual_rows}; assert len(actual_by_id) == 185
nreads=0
for scenario in fixtures:
    a=actual_by_id[scenario['id']]; e=scenario['expected']
    assert len(a['actual_observable_reads']) == len(e['observable_reads'])
    for ar,er in zip(a['actual_observable_reads'],e['observable_reads']):
        for ak,ek in [('Port','port'),('Index','index'),('Ordinal','ordinal'),('Raw32','raw32_hex'),('Raw64','raw64_hex'),('Value','value'),('Present','present')]:
            assert ar[ak] == er.get(ek), (scenario['id'],ak)
        snap(base64.b64decode(ar['Before'],validate=True), er['state_before'])
        if 'state_after_injected_mutation' in er:
            snap(base64.b64decode(ar['AfterMutation'],validate=True), er['state_after_injected_mutation'])
        else: assert ar['AfterMutation'] is None
        nreads+=1
    snap(bytes.fromhex(a['actual_final_checker_hex']),e['final_state'])
    assert a['actual_final_sha256'] == e['final_state']['checker_sha256']
    assert a['actual_consumed'] == e['consumed']
assert nreads == 1596
files=[]
for base in ['server/GS/Slot1AttributeCaller','tests/GsSlot1AttributeCaller']:
    for p in sorted((CANDIDATE/'overlay'/base).glob('*')):
        if not p.is_file(): continue
        rel=p.relative_to(CANDIDATE/'overlay'); v=CANDIDATE/'verification-tree'/rel
        assert p.read_bytes() == v.read_bytes(),str(rel)
        files.append({'path':str(rel),'bytes':len(p.read_bytes()),'sha256':sha(p),'overlay_matches_tested_tree':True})
for rel,original in [('source_scenarios.json',RESEARCH/'oracle/source_scenarios.json'),('ARITHMETIC_GOLDENS.json',RESEARCH/'ARITHMETIC_GOLDENS.json')]:
    for copy in [CANDIDATE/'overlay/tests/GsSlot1AttributeCaller'/rel,CANDIDATE/'verification-tree/tests/GsSlot1AttributeCaller'/rel,CANDIDATE/'verification-tree/runtime/gs-foundation/slot1-caller/bin/tests/Release/net8.0'/rel]:
        assert copy.read_bytes()==original.read_bytes(),str(copy)
deps=json.loads((CANDIDATE/'logs/dependency-copies.json').read_text())
for d in deps:
    original=ROOT/d['source']; copied=CANDIDATE/d['copied']
    assert original.read_bytes()==copied.read_bytes()
    assert len(original.read_bytes())==d['bytes'] and sha(original)==d['sha256']
    oldroot=ROOT/d['source'].split('/')[0]
    oldmanifest=json.loads((oldroot/'MANIFEST.json').read_text())
    rel=str(original.relative_to(oldroot/'overlay'))
    oldrow=next(x for x in oldmanifest['files'] if x['path']==rel)
    assert d['sha256']==oldrow['sha256'] and d['bytes']==oldrow['bytes']
assets=json.loads((CANDIDATE/'logs/offline-assets-audit.json').read_text())
for row in assets:
    p=CANDIDATE/row['path']; assert sha(p)==row['sha256']
    value=json.loads(p.read_text())
    assert value['project']['restore'].get('sources',{})=={}
    assert all(x['type']=='project' for x in value['libraries'].values())
negative=json.loads((CANDIDATE/'logs/negative-test-results.json').read_text())
assert negative['status']=='PASS' and negative['semantic_mutations']==9
assert len(negative['results'])==13
for row in negative['results']:
    assert row['test_exit'] != 0
    if row['kind']=='compiled-semantic-mutation': assert row['build_exit']==0
assert negative['source_restored_sha256']==sha(CANDIDATE/'overlay/server/GS/Slot1AttributeCaller/Recovered_Slot1AttributeCaller.cs')
docs = CANDIDATE/'overlay/docs/gs-slot1-caller-core-20261013'
for name in [x['path'] for x in man['files']] + ['ORACLE_MANIFEST.json']:
    assert (RESEARCH/'oracle'/name).read_bytes() == (docs/'evidence/oracle'/name).read_bytes(),name
static_negative=json.loads((docs/'verification/static-negative-results.json').read_text())
assert static_negative['status']=='PASS' and len(static_negative['negative_cases'])==4
assert all(r['exit']!=0 and r['kind']=='static-only-semantic-witness-mutation' for r in static_negative['negative_cases'])
assert static_negative['restored_result']['result']=='PASS'
result={'result':'PASS','scope':'independent static source/test review plus recorded actual event/state cross-check; no SDK or original GS run by reviewer','source_fixture_cases':185,'normal_domain_cases':177,'explicit_test_alias_probes':8,'real_port_events_compared':nreads,'full_final448B_states_compared':185,'candidate_cases':261,'candidate_assertions':229698,'frozen_oracle_files_unchanged':len(man['files']),'packaged_frozen_oracle_files_unchanged':8,'static_witness_mutations_rejected':4,'frozen_source_input_files_unchanged':len(man['source_inputs']),'published_dependency_files_unchanged':len(deps),'offline_asset_files':len(assets),'compiled_semantic_mutants_rejected':9,'missing_or_empty_fixture_checks_rejected':4,'reviewed_files':files,'observed_log_hashes':[{'path':str(p.relative_to(CANDIDATE)),'sha256':sha(p)} for p in [CANDIDATE/'logs/actual-slot1-results.json',CANDIDATE/'logs/build-and-test-01.log',CANDIDATE/'logs/negative-test-results.json',CANDIDATE/'logs/negative-tests/restored-final-test.log']]}
print(json.dumps(result,indent=2))
