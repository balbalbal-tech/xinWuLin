"""Read immutable records; --repo additionally binds exact recorded sources. No processes."""
from pathlib import Path
import argparse,json,hashlib,runpy,copy
T=Path(__file__).resolve().parent
RECORD_SHA='25e1d23b46b8a36baf5e006294e983c785535481bbe488138a326e0ea1196599';BINDING_SHA='cba435970ae3c385a03c0b529939dc555fe10a26e4bcf9c202b7d062cd87a793';CONTENT_SHA='b6a85095e7a25ed6df7ea8b5db3b73c16a18d1b83bcffa98334977207ba490e0'
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def load(p):return json.loads(Path(p).read_text())
def checked(p,r):assert Path(p).stat().st_size==r['bytes']and sha(p)==r['sha256'],str(p)
def gate(r):
 assert r['status']=='CONTROLLED28_AND_KNOWN_CLIENT_API_OBSERVED'
 assert r['fixed_API_base']=='80cbb1f5f4d79bb29203e0c0b8a7c24015ae287d'and r['production_changes']==2
 for flag in ['portable_recipe_executed','native','full_View_runtime','current_publication_base_compiled']:assert r[flag]is False
 for group,names in [('managed',['baseline-csc','baseline-run','candidate-csc','candidate-run']),('api',['client_compile_only'])]:
  a=r[group];assert a['status']=='PASSED'and a['protected_inputs_unchanged']is True
  assert [s['name']for s in a['stages']]==names and 0<a['seconds']<=(120 if group=='managed'else 90)
  for s in a['stages']:
   assert type(s['exit_code'])is int and s['exit_code']==0 and s['termination_reason']is None and s['process_group_closed']is True
   assert 0<=s['seconds']<=(60 if group=='api'else 30 if s['name'].endswith('-csc')else 15)
   assert s['stderr']['bytes']==0
   if group=='managed'and s['name'].endswith('-csc'):assert s['stdout']['bytes']==0
  assert len(a['artifacts'])==(4 if group=='managed'else 2)
 assert r['managed']['rows_each']==28 and r['managed']['changed_texts']==13
 assert r['api']['known_files']==1843 and r['api']['Client_component_sources']==1537 and r['api']['wrapper_sources']==1 and r['api']['references']==167
 assert r['api']['diagnostics']==dict(info=12,warnings=0,errors=0)and r['api']['generated_count']==2480
 assert r['api']['output_DLL_executed']is False and r['api']['raw_PDB_source_binding_proof']is False
def models(r):
 bad=[]
 for k,v in [('native',True),('full_View_runtime',True),('portable_recipe_executed',True),('current_publication_base_compiled',True),('production_changes',3)]:
  x=copy.deepcopy(r);x[k]=v;bad.append(x)
 for k,v in [('rows_each',27),('changed_texts',12)]:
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
 for r in load(T/'RECORDED-CONTENT.json'):checked(T/r['path'],r)
 r=load(T/'RECORDED.json');gate(r)
 for group in ['managed','api']:
  for stage in r[group]['stages']:
   for stream in ['stdout','stderr']:checked(T/stage[stream]['path'],stage[stream])
 c=runpy.run_path(str(T/'compare.py'))
 comparison=c['compare'](c['read'](T/'logs/baseline-run.stdout.log'),c['read'](T/'logs/candidate-run.stdout.log'))
 assert comparison==r['managed']['comparison']
 a=r['api'];diag=(T/a['stages'][0]['stdout']['path']).read_text().splitlines()
 assert len(diag)==12 and all(x.startswith('client/')and ': info CS9258:'in x for x in diag)
 g=load(T/'GENERATED-BRIDGES.json');assert g['generated_count']==2480 and sum(g['roles'].values())==2480 and g['native_or_loaded_identity']is False
 methods=''.join(x['text']for x in g['method_excerpts'])
 for name in ['BuildWindow','BuildDetail','RefreshPortalIntentNotice']:
  assert methods.count('StringName @'+name+' = "'+name+'";')==1
  assert methods.count('if (method == MethodName.@'+name+' && args.Count == 0) {')==1 and methods.count('@'+name+'();')==1
 assert g['script_path_text'].count('[ScriptPathAttribute("res://UI/ConfiguredWorldMapView.cs")]')==1
 b=load(T/'SOURCE-BINDING.json')
 for row in b['sources']:
  if row['location']=='fixture':checked(T/row['path'],row)
  elif repo is not None:checked(Path(repo)/row['path'],row)
 if repo is not None:
  for row in b['preserved_repo_sources']:checked(Path(repo)/row['path'],row)
  text=(Path(repo)/'client/UI/ConfiguredWorldMapView.cs').read_text()
  assert text.count(b['new_expression'])==1
  before=text.replace(b['new_expression'],b['old_expression']).encode()
  assert len(before)==b['before_View']['bytes']and hashlib.sha256(before).hexdigest()==b['before_View']['sha256']
  for group,src in [('baseline',before.decode()),('candidate',text)]:
   host=(T/'fixture'/group/'ControlledView.cs').read_text()
   body=src[src.index('    private void FillMapList()'):src.index('    private void BuildWorld()')].rstrip()
   assert body in host
   for start in ['private bool Current(long generation)','private bool ExperimentalMapAllowed(uint id)']:
    line=next(x for x in src.splitlines()if x.strip().startswith(start));assert line in host
   availability=src[src.index('    private static string Availability('):src.index('    private static string Number(')]
   assert availability in host
 result=dict(status=r['status'],comparison=comparison,API_compile=dict(fixed_base=r['fixed_API_base'],known=1843,Client_sources=1537,generated=2480,diagnostics=a['diagnostics']),record_negative_models=models(r),compare_negative_models=c['models']()['synthetic_negative_models'],recipe_models=runpy.run_path(str(T/'prepare.py'))['models']()['recipe_models'],current_repo_checked=repo is not None,native=False,full_View_runtime=False,recipe_executed=False)
 return result
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--repo');a=p.parse_args();print(json.dumps(run(a.repo),ensure_ascii=False,indent=2))
