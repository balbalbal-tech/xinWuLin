#!/usr/bin/env python3
"""Read-only portable verifier of source identities and compact actual-port evidence."""
import hashlib,json
from pathlib import Path
D=Path(__file__).resolve().parent;O=D.parents[1];S=D/'source';F=S/'oracle'
def read(p):return json.loads(p.read_text())
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def compact(case):
 events=[]
 for r in case['observable_reads']:
  e={k:v for k,v in r.items() if k not in ('state_before','state_after_injected_mutation')}
  e['state_before_checker_sha256']=r['state_before']['checker_sha256']
  if 'state_after_injected_mutation' in r:e['state_after_injected_mutation_checker_sha256']=r['state_after_injected_mutation']['checker_sha256']
  events.append(e)
 return {'observable_reads':events,'final_state':{k:v for k,v in case['final_state'].items() if k!='checker_hex'},'consumed':case['consumed']}
def main():
 assert sha(F/'ORACLE_MANIFEST.json')=='44f3ef3f78908f03000be38e7933f967d89180f9d47091e15a95bff4058c7532','source-only freeze identity'
 freeze=read(F/'ORACLE_MANIFEST.json')
 for row in freeze['files']:
  p=S/row['path'];assert p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],str(p)
 for row in read(S/'MANIFEST.json')['files']:
  p=S/row['path'];assert p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],str(p)
 actual=read(D/'results/ACTUAL_RESULT_SUMMARY.json');expected=read(F/'source_scenarios.json');linked=read(F/'linked_scenarios.json')
 assert actual['result']=='PASS' and actual['source_scenarios']==1713 and actual['linked_two_call_scenarios']==74
 assert actual['new_guard_cases']==19 and actual['static_il_checks']==11 and actual['exhaustive_word_cases']==196608
 assert actual['fixture_sha256']==sha(F/'source_scenarios.json') and actual['linked_fixture_sha256']==sha(F/'linked_scenarios.json')
 def check(a,e):
  assert a['id']==e['id'] and a['result']=='PASS'
  assert {k:v for k,v in a.items() if k not in ('id','result')}==compact(e['expected']),a['id']
 assert len(actual['scenarios'])==len(expected['scenarios'])==1713
 events=0
 for a,e in zip(actual['scenarios'],expected['scenarios']):check(a,e);events+=len(a['observable_reads'])
 assert len(actual['linked_scenarios'])==len(linked['scenarios'])==74
 for a,e in zip(actual['linked_scenarios'],linked['scenarios']):
  assert a['id']==e['id'] and a['result']=='PASS'
  for step in ('first','second'):check(a[step],e[step]);events+=len(a[step]['observable_reads'])
 for row in read(D/'TESTED_INPUT_IDENTITY.json')['new_files']:
  p=O/row['path'];assert p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],str(p)
 neg=read(D/'results/negative-test-results.json')
 assert neg['result']=='PASS' and neg['compiled_mutations']==23 and neg['static_il_only_mutations']==1
 assert neg['missing_fixtures']==neg['empty_fixtures']==2 and neg['all_mutants_compiled'] is True
 assert neg['source_restored_sha256']==sha(O/'server/GS/Slot3AttributeCaller/Recovered_Slot3AttributeCaller.cs')
 review=read(D/'review/FINAL_ACTUAL_RESULT.json');assert review['result']=='PASS' and review['matched_actual_calls']==1861
 assert review['actual_results_sha256']==sha(D/'results/ACTUAL_RESULT_SUMMARY.json')
 for row in read(D/'review/MANIFEST.json')['files']:
  p=D/'review'/row['path'];assert p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],str(p)
 for row in review['identity_files']:assert sha(O/row['path'])==row['sha256'],row['path']
 assets=read(D/'results/offline-assets-audit.json');assert len(assets)==6
 assert all(a['package_count']==0 and a['sources']=={} for a in assets)
 print(json.dumps({'result':'PASS','frozen_source_files':len(freeze['files']),'source_cases':1713,'linked_pairs':74,'actual_port_events_compared':events,'actual_full_state_equivalence':'full448 compared inside tests; retained summary hashes/caches/pairs compared here','compiled_mutations':23,'static_il_only_mutations':1,'new_guard_cases':19,'actual_word_exhaustive_cases':196608,'scope':'Artifact hash and actual NEW port/final-state replay evidence. No original GS execution/emulation or native callback/internal-helper observation claim.'},indent=2))
if __name__=='__main__':main()
