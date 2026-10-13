#!/usr/bin/env python3
"""Portable compressed package verifier; decoded originals and actual evidence remain exact."""
import gzip,hashlib,json
from pathlib import Path
D=Path(__file__).resolve().parent;O=D.parents[1];S=D/'source';F=S/'oracle';H=D/'history/original-overlay';R=D/'compressed-repack'
def read(p):return json.loads(gzip.decompress(p.read_bytes()) if p.suffix=='.gz' else p.read_bytes())
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def verify_gzip(base,row):
 p=base/row['stored_path'];raw=p.read_bytes();assert len(raw)==row['compressed_bytes'] and hashlib.sha256(raw).hexdigest()==row['compressed_sha256'],str(p)
 assert raw[:4]==b'\x1f\x8b\x08\x00' and raw[4:8]==b'\x00'*4,'deterministic gzip header'
 h=hashlib.sha256();n=0
 with gzip.open(p,'rb') as f:
  while chunk:=f.read(1048576):h.update(chunk);n+=len(chunk)
 assert n==row['decoded_bytes'] and h.hexdigest()==row['decoded_sha256'],str(p)
 return {'bytes':n,'sha256':h.hexdigest()}
def compact(case):
 events=[]
 for r in case['observable_reads']:
  e={k:v for k,v in r.items() if k not in ('state_before','state_after_injected_mutation')};e['state_before_checker_sha256']=r['state_before']['checker_sha256']
  if 'state_after_injected_mutation' in r:e['state_after_injected_mutation_checker_sha256']=r['state_after_injected_mutation']['checker_sha256']
  events.append(e)
 return {'observable_reads':events,'final_state':{k:v for k,v in case['final_state'].items() if k!='checker_hex'},'consumed':case['consumed']}
def main():
 storage=read(S/'STORAGE_IDENTITY.json');fxid=verify_gzip(S,storage['source_scenario_storage'])
 assert sha(F/'ORACLE_MANIFEST.json')=='44f3ef3f78908f03000be38e7933f967d89180f9d47091e15a95bff4058c7532'
 frozen=read(F/'ORACLE_MANIFEST.json')
 for manifest in (frozen,read(S/'MANIFEST.json')):
  for row in manifest['files']:
   if row['path']=='oracle/source_scenarios.json':assert fxid=={'bytes':row['bytes'],'sha256':row['sha256']}
   else:
    p=D/storage['frozen_script_history'][row['path']] if row['path'] in storage['frozen_script_history'] else S/row['path']
    assert p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],str(p)
 legacyid=verify_gzip(D,read(D/'LEGACY_ACTUAL_STORAGE_IDENTITY.json'));legacy=read(D/'results/ACTUAL_RESULT_SUMMARY.json.gz')
 verify_gzip(R/'primary',read(R/'primary/actual-storage-identity.json'));verify_gzip(R/'relocated',read(R/'relocated/actual-storage-identity.json'))
 actual=read(R/'primary/actual-slot3-results.json.gz');relocated=read(R/'relocated/actual-slot3-results.json.gz');assert actual==relocated
 assert {k:v for k,v in actual.items() if k not in ('fixture_storage_encoding','fixture_storage_sha256')}==legacy,'decoded actual retained semantics differ from historical actual'
 assert actual['fixture_storage_encoding']=='gzip' and actual['fixture_storage_sha256']==storage['source_scenario_storage']['compressed_sha256']
 expected=read(F/'source_scenarios.json.gz');linked=read(F/'linked_scenarios.json')
 assert actual['result']=='PASS' and actual['source_scenarios']==1713 and actual['linked_two_call_scenarios']==74
 assert actual['new_guard_cases']==19 and actual['static_il_checks']==11 and actual['exhaustive_word_cases']==196608 and actual['assertions']==3959251
 assert actual['fixture_sha256']==fxid['sha256'] and actual['linked_fixture_sha256']==sha(F/'linked_scenarios.json')
 def check(a,e):
  assert a['id']==e['id'] and a['result']=='PASS'
  assert {k:v for k,v in a.items() if k not in ('id','result')}==compact(e['expected']),a['id']
 assert len(actual['scenarios'])==len(expected['scenarios'])==1713;events=0
 for a,e in zip(actual['scenarios'],expected['scenarios']):check(a,e);events+=len(a['observable_reads'])
 assert len(actual['linked_scenarios'])==len(linked['scenarios'])==74
 for a,e in zip(actual['linked_scenarios'],linked['scenarios']):
  assert a['id']==e['id'] and a['result']=='PASS'
  for step in ('first','second'):check(a[step],e[step]);events+=len(a[step]['observable_reads'])
 for row in read(D/'TESTED_INPUT_IDENTITY.json')['new_files']:
  p=O/row['path'];assert p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],str(p)
 oldreview=read(D/'review/FINAL_ACTUAL_RESULT.json');assert oldreview['result']=='PASS' and oldreview['matched_actual_calls']==1861 and oldreview['actual_results_sha256']==legacyid['sha256']
 for row in read(D/'review/MANIFEST.json')['files']:
  p=D/'review'/row['path'];assert p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],str(p)
 for row in oldreview['identity_files']:
  p=H/row['path'] if (H/row['path']).is_file() else O/row['path'];assert sha(p)==row['sha256'],row['path']
 primary=read(R/'primary/reproduction-result.json');portable=read(R/'relocated/reproduction-result.json')
 assert primary['result']==portable['result']=='PASS' and primary['compiled_mutations']==23 and primary['static_il_only_mutations']==1
 negatives=primary['negative_results'];assert len(negatives)==30 and all(x['test_exit']!=0 for x in negatives)
 assert sum('build_exit' in x and x['build_exit']==0 for x in negatives)==23
 assert {x['name'] for x in negatives if x['kind']=='fixture-fail-closed'}=={'missing-source-gzip','empty-source-gzip','truncated-source-gzip','corrupted-source-gzip','empty-decoded-source-gzip','missing-linked','empty-linked'}
 for run in (primary,portable):
  assert run['source_sha256']==sha(O/'server/GS/Slot3AttributeCaller/Recovered_Slot3AttributeCaller.cs')=='c7eeb54ac800582bf73860ee12d014774403faa318473fd84430249bcb7c45ab'
  assert run['test_sha256']==sha(O/'tests/GsSlot3AttributeCaller/Program.cs')
  assert len(run['positive_suites'])==3 and all(x['exit']==0 for x in run['positive_suites'])
  assert run['standard_csproj_build']=='NOT_RUN_FOR_COMPRESSED_REPACK'
 for run in ('primary','relocated'):
  compile=read(R/run/'compile-evidence.json');assert compile['result']=='PASS' and compile['nuget_or_restore'] is False and compile['reference_assemblies']>100
 for run in ('primary','relocated'):
  il=read(R/run/'production-il-identity.json');assert il['result']=='PASS' and len(il['methods'])==3
  assert il['old_source_baseline_assembly_sha256']==il['new_assembly_sha256']==sha(R/run/'assemblies/GsFoundation.Slot3AttributeCaller.dll')
  assert il['normalized_old_il_sha256']==il['normalized_new_il_sha256']==sha(R/run/'new-production-method-il.log')==sha(R/run/'old-source-production-method-il.log')
  assert read(R/run/'new-production-method-il.log')==read(R/run/'old-source-production-method-il.log')
  toolchain=read(R/run/'toolchain-identity.json');assert len(toolchain['references'])>100 and all(len(x['sha256'])==64 for x in toolchain['references'])
  assert all('warning CS2023' not in p.read_text() for p in (R/run).glob('*build*.log'))
 assert read(R/'relocated-tested-inputs.json')['result']=='PASS'
 for row in read(R/'relocated-tested-inputs.json')['files']:
  p=O/row['path'];assert p.stat().st_size==row['bytes'] and sha(p)==row['sha256']
 reuse=read(R/'dependency-identity.json');assert reuse['result']=='PASS' and reuse['files_checked']==11
 regen=read(R/'regeneration-result.json');assert regen['result']=='PASS' and regen['decoded_identity_unchanged'] is True and regen['compressed_identity_reproduced'] is True
 print(json.dumps({'result':'PASS','frozen_source_files':len(frozen['files']),'source_cases':1713,'linked_pairs':74,'actual_calls':1861,'actual_port_events_compared':events,'legacy_actual_semantics_unchanged':True,'decoded_fixture_sha256':fxid['sha256'],'compiled_mutations':23,'static_il_only_mutations':1,'fixture_fail_closed_negatives':7,'new_guard_cases':19,'actual_word_exhaustive_cases':196608,'same_repository_relocation':'All three positive suites actually rerun with published script and same repository fixture discovery','standard_csproj_build':'NOT_RUN_FOR_COMPRESSED_REPACK','scope':'Packaging-only evidence and real managed NEW port/state comparisons. Historical independent review remains historical; no original GS execution/emulation or new independent-review claim.'},indent=2))
if __name__=='__main__':main()
