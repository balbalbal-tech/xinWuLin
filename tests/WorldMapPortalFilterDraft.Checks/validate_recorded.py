
"""Read-only source/log verification. No compiler, runtime, native UI or network."""
from pathlib import Path
import argparse,hashlib,json,importlib.util,copy,ast
T=Path(__file__).resolve().parent;R=T.parents[1]
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def load(p):return json.loads(Path(p).read_text())
def check(p,row):assert Path(p).stat().st_size==row['bytes']and sha(p)==row['sha256'],str(p)
def record_gate(r):
 assert r['schema']=='portal-filter-draft-recorded-v1'
 assert r['status']=='CONTROLLED_MATRIX_MATCH_AND_KNOWN_CLIENT_COMPILE_ONLY'
 assert r['base']=='e61a8e3458979a2d922eaf6ff65ab0e0230b163c'
 for flag in ['native','Main_executed','loaded_MVID_observed','full_resource_completeness','portable_recipe_executed']:assert r[flag]is False
 a=r['controlled'];b=r['known_client']
 assert a['strict_empty_compiler_log_gate']=='FAILED'and a['each_compiler_info']==1 and a['warning_count']==a['error_count']==0
 assert a['matrix']==dict(status='EXACT_CONTROLLED_BEFORE_AFTER_MATCH',cases_each=30,changed_rows=8,changed_cells=32,only_filter_text_visibility_count_reset_changed=True,real_Godot_Main_transport=False)
 assert b['status']=='PASSED_COMPILE_ONLY'and b['output_DLL_executed']is False
 assert b['client_sources']==1534 and b['compiler_wrapper_sources']==1 and b['generated']==2480
 assert b['diagnostics']==dict(info=12,warnings=0,errors=0)
 assert [x['name']for x in a['stages']]==['baseline-csc','baseline-run','candidate-csc','candidate-run']
 assert [x['name']for x in b['stages']]==['client_compile_only']
 for stage in a['stages']+b['stages']:assert stage['exit_code']==0 and stage['termination_reason']is None and stage['process_group_closed']is True
 assert len(a['artifacts'])==4 and len(b['artifacts'])==2
def reverse(text,pairs):
 for old,new in reversed(pairs):
  assert text.count(new)==1;text=text.replace(new,old)
 return text
def run(repo=None):
 r=load(T/'RECORDED.json');record_gate(r)
 b=load(T/'SOURCE-BINDING.json')
 for item in b['production']:check(R/item['path'],item)
 before={x['path']:x for x in b['base_production']}
 for path,pairs in b['filter_patches'].items():
  raw=reverse((R/path).read_text(),pairs).encode();old=before[path]
  assert len(raw)==old['bytes']and hashlib.sha256(raw).hexdigest()==old['sha256']
 assert b['new_source']not in before and len(b['production'])==4
 for rows in b['controlled_sources'].values():
  for item in rows:check(R/item['path'],item)
 if repo:
  for item in b['production']+b['preserved_published']:check(Path(repo)/item['path'],item)
 logs={}
 for item in r['logs']:
  p=T/item['path'];assert p.resolve().is_relative_to(T.resolve());check(p,item)
  logs[(item['category'],item['original_name'])]=p
  if item['projection']is None:assert item['bytes']==item['original_bytes']and item['sha256']==item['original_sha256']
 assert len(logs)==10
 for (category,name),p in logs.items():
  text=p.read_text()
  if name.endswith('stderr.log'):assert text==''
  if name.endswith('csc.stdout.log'):
   assert text=="$FIXTURE_ROOT/FixtureUi.cs(27,140): info CS9258: 'value' is a contextual keyword in property accessors starting in language version preview. Use '@value' instead.\n"
  if category=='known-client'and name.endswith('stdout.log'):
   assert len(text.splitlines())==12 and all(x.startswith('$SOURCE_ROOT/')and ': info CS9258:'in x for x in text.splitlines())
 spec=importlib.util.spec_from_file_location('comparison',T/'fixture/compare_runs.py');m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
 comparison=m.compare(m.decode(logs[('controlled','baseline-run.stdout.log')].read_text()),m.decode(logs[('controlled','candidate-run.stdout.log')].read_text()))
 assert comparison==r['controlled']['matrix']
 bridges=load(T/'GENERATED-BRIDGES.json')['entries'];assert len(bridges)==2
 texts=[''.join(x['text']for x in entry['excerpts'])for entry in bridges]
 methods=texts[0];path=texts[1]
 for name in ['BuildWindow','BuildDetail','RefreshPortalIntentNotice']:
  assert 'StringName @'+name+' = "'+name+'";'in methods
  assert '@'+name+'();'in methods
  assert 'MethodName.@'+name+' && args.Count == 0'in methods
 assert 'res://UI/ConfiguredWorldMapView.cs'in path
 module=ast.parse((T/'prepare.py').read_text())
 imported={n.name.split('.')[0]for x in ast.walk(module)if isinstance(x,ast.Import)for n in x.names}|{x.module.split('.')[0]for x in ast.walk(module)if isinstance(x,ast.ImportFrom)and x.module}
 assert imported<={'pathlib','argparse','json','hashlib'}and '--run'not in(T/'prepare.py').read_text()
 negatives=[]
 for field in ['native','Main_executed','loaded_MVID_observed','portable_recipe_executed']:
  wrong=copy.deepcopy(r);wrong[field]=True;negatives.append(wrong)
 wrong=copy.deepcopy(r);wrong['controlled']['strict_empty_compiler_log_gate']='PASSED';negatives.append(wrong)
 wrong=copy.deepcopy(r);wrong['known_client']['generated']=0;negatives.append(wrong)
 for wrong in negatives:
  try:record_gate(wrong)
  except AssertionError:pass
  else:raise AssertionError('bad record accepted')
 return dict(status='RECORDED_LAYERED_EVIDENCE_MATCH',production=4,actual_controlled_rows_each=30,actual_changed_rows=8,actual_changed_cells=32,original_empty_compiler_log_gate='FAILED',known_Client_compile='PASSED_COMPILE_ONLY',logs=10,generated_bridge_files=2,record_negative_models=len(negatives),comparator_negative_models=m.models()['negative_models'],recipe='PREPARE_ONLY_NOT_EXECUTED',new_execution=False)
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--repo');a=p.parse_args();print(json.dumps(run(a.repo),ensure_ascii=False,indent=2))
