#!/usr/bin/env python3
"""Read-only package identity and compact actual-evidence verifier. No GS execution."""
import hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parent
ORACLE=ROOT/'source/oracle'
def sha(raw):return hashlib.sha256(raw).hexdigest()
def read(path):return json.loads(path.read_text())
def summary_case(case):
 events=[]
 for event in case['observable_reads']:
  e={k:v for k,v in event.items() if k not in ('state_before','state_after_injected_mutation')}
  e['state_before_checker_sha256']=event['state_before']['checker_sha256']
  if 'state_after_injected_mutation' in event:e['state_after_injected_mutation_checker_sha256']=event['state_after_injected_mutation']['checker_sha256']
  events.append(e)
 state=case['final_state']
 return {'observable_reads':events,'final_state':{k:v for k,v in state.items() if k!='checker_hex'},'consumed':case['consumed']}
def main():
 manifest_raw=(ORACLE/'ORACLE_MANIFEST.json').read_bytes()
 assert sha(manifest_raw)=='76151fc9b4a2c9dc9710fc4e06e03e0e5914ce3aa9a870a2fd222e0d6aae606f','original freeze manifest identity'
 manifest=json.loads(manifest_raw)
 assert manifest['production_source_read_before_freeze'] is False
 for item in manifest['files']:
  raw=(ORACLE/item['path']).read_bytes();assert len(raw)==item['bytes'] and sha(raw)==item['sha256'],item['path']
 for base in [ROOT/'source',ROOT/'review']:
  for item in read(base/'MANIFEST.json')['files']:
   raw=(base/item['path']).read_bytes();assert len(raw)==item['bytes'] and sha(raw)==item['sha256'],str(base/item['path'])
 expected=read(ORACLE/'source_scenarios.json'); linked=read(ORACLE/'linked_scenarios.json')
 actual=read(ROOT/'results/ACTUAL_RESULT_SUMMARY.json')
 assert actual['result']=='PASS' and actual['source_scenarios']==223 and actual['linked_two_call_scenarios']==16 and actual['new_guard_cases']==19
 assert actual['fixture_sha256']==sha((ORACLE/'source_scenarios.json').read_bytes())
 assert actual['linked_fixture_sha256']==sha((ORACLE/'linked_scenarios.json').read_bytes())
 assert len(expected['scenarios'])==len(actual['scenarios'])==223
 for a,e in zip(actual['scenarios'],expected['scenarios']):
  assert a['id']==e['id'] and a['result']=='PASS'
  assert {k:v for k,v in a.items() if k not in ('id','result')}==summary_case(e['expected']),a['id']
 assert len(linked['scenarios'])==len(actual['linked_scenarios'])==16
 for a,e in zip(actual['linked_scenarios'],linked['scenarios']):
  assert a['id']==e['id'] and a['result']=='PASS'
  for step in ['first','second']:
   assert a[step]['id']==e[step]['id'] and a[step]['result']=='PASS'
   assert {k:v for k,v in a[step].items() if k not in ('id','result')}==summary_case(e[step]['expected']),(a['id'],step)
 identity=read(ROOT/'TESTED_INPUT_IDENTITY.json')
 overlay=ROOT.parents[1]
 for row in identity['new_files']:
  raw=(overlay/row['path']).read_bytes();assert len(raw)==row['bytes'] and sha(raw)==row['sha256'],row['path']
 review=read(ROOT/'review/VERIFICATION_RESULT.json');assert review['result']=='PASS' and review['actual_port_events_compared']==2381
 assert review['actual_results_sha256']==actual['full_actual_trace_sha256']
 for row in review['reviewed_sources']:
  assert sha((overlay/row['path']).read_bytes())==row['sha256'],row['path']
 neg=read(ROOT/'results/negative-test-results.json');assert neg['result']=='PASS' and neg['semantic_mutations']==14 and neg['missing_fixtures']==2 and neg['empty_fixtures']==2 and neg['all_mutants_compiled'] is True
 print(json.dumps({'result':'PASS','oracle_freeze_files':len(manifest['files']),'source_scenarios':223,'linked_two_call_scenarios':16,'new_boundaries':19,'compiled_semantic_mutations':14,'missing_fixtures':2,'empty_fixtures':2,'scope':'Artifact identities and comparison of recorded actual summaries to independent expected fixtures. No execution/emulation of GS.'},indent=2))
if __name__=='__main__':main()
