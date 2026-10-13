#!/usr/bin/env python3
"""Independent compare of immutable source-spec fixtures to candidate ACTUAL summaries.
Read-only; no SDK or GS execution. Full bytes were compared by reviewed C# runner;
this pass recomputes all expected state and raw-read-event hashes independently.
"""
import argparse,collections,gzip,hashlib,json,pathlib
p=argparse.ArgumentParser(description=__doc__);p.add_argument('--source',type=pathlib.Path,default=pathlib.Path('gs-slot0-readiness-20261013'));p.add_argument('--actual',type=pathlib.Path,default=pathlib.Path('gs-slot0-caller-core-candidate-20261013/logs/actual-slot0-results.json'));a=p.parse_args()
def sha(x):return hashlib.sha256(x).hexdigest()
def load(freeze):
 m=json.loads((a.source/freeze).read_text());b=(a.source/m['gzip_file']).read_bytes();assert sha(b)==m['gzip_sha256'] and len(b)==m['gzip_bytes'];raw=gzip.decompress(b);assert sha(raw)==m['uncompressed_sha256'] and len(raw)==m['uncompressed_bytes'];assert sha((a.source/'spec_oracle.py').read_bytes())==m['spec_sha256'];return json.loads(raw),m
main,mainmeta=load('ORACLE_FREEZE.json');chains,chainmeta=load('CHAIN_FREEZE.json');actual=json.loads(a.actual.read_text());assert actual['result']=='PASS'
source_reads=0;calls=0;states=0

def state(row,expected):
 global states
 b=bytes.fromhex(expected);assert len(b)==448
 assert row['checker_after_sha256']==sha(b);assert row['count']==b[0x1bc]
 assert row['physical_pending_hex']==b[0x1a8:0x1bc].hex()
 if 'broadcast_cache_hex' in row:assert row['broadcast_cache_hex']==b[0x17c:0x1a0].hex()
 states+=1

def run(row,c):
 global source_reads,calls
 assert row['name']==c['name'];state(row,c['expected_checker_hex_after'])
 events=c['expected_source_reads'];lines=''.join(f"{e['address']:016x}:{e['width_bytes']}:{e['value']:016x}:{sha(bytes.fromhex(e['checker_hex_before']))}\n" for e in events)
 assert row['source_reads']==len(events);assert row['source_trace_sha256']==sha(lines.encode()),c['name']
 if 'group' in c:assert row['group']==c['group']
 source_reads+=len(events);calls+=1
assert len(main['cases'])==len(actual['cases'])==1093
for row,c in zip(actual['cases'],main['cases']):run(row,c)
assert len(chains['chains'])==len(actual['chains'])==7
for row,c in zip(actual['chains'],chains['chains']):
 assert row['name']==c['name'];assert len(row['steps'])==len(c['steps'])
 for ar,s in zip(row['steps'],c['steps']):
  assert ar['name']==s['name']
  if s['op']=='run':run(ar,s)
  else:assert ar['operation']=='external_state_writes';state(ar,s['expected_checker_hex_after'])
 assert row['checker_after_sha256']==sha(bytes.fromhex(c['steps'][-1]['expected_checker_hex_after']))
assert actual['source_reads']==source_reads==57587 and actual['caller_invocations']==calls==1115
assert actual['groups']==dict(collections.Counter(c['group'] for c in main['cases']))
assert actual['main_fixture_gzip_sha256']==mainmeta['gzip_sha256'];assert actual['main_fixture_raw_sha256']==mainmeta['uncompressed_sha256']
print(json.dumps({'result':'PASS','single_run_cases':len(main['cases']),'chains':len(chains['chains']),'caller_invocations_verified':calls,'raw_source_read_events_verified':source_reads,'full_state_digests_verified':states,'new_guard_cases_reported':actual['new_guard_cases'],'runner_assertions_reported':actual['assertions'],'actual_json_sha256':sha(a.actual.read_bytes()),'production_assembly_sha256_reported':actual['production_assembly_sha256'],'test_assembly_sha256_reported':actual['test_assembly_sha256'],'gs_executed_or_emulated':False,'reviewer_sdk_used':False,'scope':'Independent immutable-fixture trace/state digest recomputation; reviewed C# runner compares complete448B bytes on every actual source read and final state before emitting these digests.'},indent=2))
