"""Validate recorded evidence; optional --repo checks exact historical source binding. No processes."""
from pathlib import Path
import argparse,json,hashlib,copy,runpy
T=Path(__file__).resolve().parent
RECORD_SHA='58e33bd902ddd5fed9ee25a73b3d2cc461fa7157d3efaac7ea2bf154770fd631';BINDING_SHA='43926351a264ea31a744e58e64d9dd9b9b33dc38a0a052aea4f71fadc04b27b3';CONTENT_SHA='8bff267123f9f7089b9a5f4fc1950782ef823a12244f623d337d76284b83ae7c'
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def load(p):return json.loads(Path(p).read_text())
def checked(p,r):assert Path(p).stat().st_size==r['bytes']and sha(p)==r['sha256'],str(p)
def gate(r):
 assert r['status']=='MANAGED_COMPONENT_AND_API_COMPILATION_OBSERVED'
 assert r['portable_recipe_executed']is False and r['native']is False and r['full_View_runtime']is False
 assert r['fixed_API_base']=='4a58e6a3d03f4e07eba09ee023925611363aeff3'and r['production_changes']==3
 for group,names in [('managed',['pure-csc','pure-run','controlled-csc','controlled-run']),('api',['client_compile_only'])]:
  a=r[group];assert a['status']=='PASSED'and a['protected_inputs_unchanged']is True
  assert [s['name']for s in a['stages']]==names and 0<a['seconds']<=(120 if group=='managed'else 90)
  for s in a['stages']:
   assert type(s['exit_code'])is int and s['exit_code']==0 and s['termination_reason']is None and s['process_group_closed']is True
   assert 0<=s['seconds']<=(60 if group=='api'else 30 if s['name'].endswith('-csc')else 15)
   assert s['stderr']['bytes']==0
   if group=='managed'and s['name'].endswith('-csc'):assert s['stdout']['bytes']==0
  assert len(a['artifacts'])==(4 if group=='managed'else 2)
 assert r['managed']['legacy_assertions']==29 and r['managed']['pure_rows']==16 and r['managed']['controlled_rows']==33
 assert r['managed']['valid_in_tree_queued_rejections']==6
 assert r['api']['diagnostics']==dict(info=12,warnings=0,errors=0)and r['api']['generated_count']==2480
 assert r['api']['known_files']==1842 and r['api']['Client_component_sources']==1536 and r['api']['wrapper_sources']==1 and r['api']['references']==167
 assert r['api']['output_DLL_executed']is False and r['api']['raw_PDB_source_binding_proof']is False
def models(r):
 bad=[]
 for k,v in [('portable_recipe_executed',True),('native',True),('full_View_runtime',True),('production_changes',4)]:
  x=copy.deepcopy(r);x[k]=v;bad.append(x)
 for k,v in [('valid_in_tree_queued_rejections',0),('pure_rows',15)]:
  x=copy.deepcopy(r);x['managed'][k]=v;bad.append(x)
 x=copy.deepcopy(r);x['api']['stages'][0]['process_group_closed']=False;bad.append(x)
 x=copy.deepcopy(r);x['managed']['stages'][0]['exit_code']=False;bad.append(x)
 for x in bad:
  try:gate(x)
  except AssertionError:pass
  else:raise AssertionError('bad record accepted')
 return len(bad)
def run(repo=None):
 assert sha(T/'RECORDED.json')==RECORD_SHA and sha(T/'SOURCE-BINDING.json')==BINDING_SHA and sha(T/'RECORDED-CONTENT.json')==CONTENT_SHA
 content=load(T/'RECORDED-CONTENT.json')
 for r in content:checked(T/r['path'],r)
 record=load(T/'RECORDED.json');gate(record)
 for group in ['managed','api']:
  for s in record[group]['stages']:
   for stream in ['stdout','stderr']:checked(T/s[stream]['path'],s[stream])
 c=runpy.run_path(str(T/'compare.py'));matrices={}
 for group in ['pure','controlled']:
  rows=c['read'](group,T/'logs'/(group+'-run.stdout.log'));matrices[group]=c['compare'](group,rows)
  if group=='controlled':
   queued=[x for x in rows if x['Case'].endswith('-queued')]
   assert len(queued)==6 and all(x['QueuedValid']is True and x['QueuedInsideTree']is True and x['QueuedFlag']is True and x['OldTextUnchanged']is True and x['StateUnchanged']is True for x in queued)
 a=record['api'];text=(T/a['stages'][0]['stdout']['path']).read_text()
 assert len(text.splitlines())==12 and all(': info CS9258:'in x and x.startswith('client/')for x in text.splitlines())
 g=load(T/'GENERATED-BRIDGES.json')
 assert g['native_or_loaded_identity']is False and g['generated_count']==2480 and sum(g['roles'].values())==2480
 methods=''.join(x['text']for x in g['method_excerpts'])
 for name in ['BuildWindow','BuildDetail','RefreshPortalIntentNotice']:
  assert methods.count('StringName @'+name+' = "'+name+'";')==1
  assert methods.count('if (method == MethodName.@'+name+' && args.Count == 0) {')==1 and methods.count('@'+name+'();')==1
 assert g['script_path_text'].count('[ScriptPathAttribute("res://UI/ConfiguredWorldMapView.cs")]')==1
 b=load(T/'SOURCE-BINDING.json');checked_sources=0
 for row in b['sources']:
  if row['location']=='fixture':checked(T/row['path'],row);checked_sources+=1
  elif repo is not None:checked(Path(repo)/row['path'],row);checked_sources+=1
 if repo is not None:
  for row in b['additional_repo_bindings']:checked(Path(repo)/row['path'],row)
 cm=c['models']();pm=runpy.run_path(str(T/'prepare.py'))['models']()
 return dict(status=record['status'],matrices=matrices,valid_in_tree_queued_rejections=6,API_compilation=dict(fixed_base=record['fixed_API_base'],sources=1536,generated=2480,diagnostics=a['diagnostics']),record_models=models(record),compare_models=cm['synthetic_negative_models'],recipe_models=pm['recipe_models'],checked_sources=checked_sources,current_repo_checked=repo is not None,recipe_executed=False,native=False,full_View_runtime=False)
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--repo');a=p.parse_args();print(json.dumps(run(a.repo),ensure_ascii=False,indent=2))
