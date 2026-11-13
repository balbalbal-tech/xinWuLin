"""Read immutable route-first owner evidence. No process execution; --repo is an exact source identity check."""
from pathlib import Path
import json,hashlib,runpy,copy,argparse
T=Path(__file__).resolve().parent
RECORD_SHA='64dae450648c78545796e47905a72a6d044b53e810bfcd21d9166549c8807d0b';BINDING_SHA='e5382005109441402913079c0f28bb70b191f2ce4056bb6c12f216303cbeb55c';CONTENT_SHA='77ea56243409404e535d2e26bbcd1e721f241a9d2d508dd116a17990070202e9'
get=lambda p:json.loads(Path(p).read_text())
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
def check(p,r):assert Path(p).stat().st_size==r['bytes']and sha(p)==r['sha256'],str(p)
def gate(r):
 assert r['status']=='CONTROLLED_ROUTE_FIRST_OWNER_AND_KNOWN_CLIENT_API_OBSERVED'
 assert r['fixed_API_base']=='5246461b7d861ad968caa92a8900a1adea98e744'and r['production_changes']==3
 for k in ['native','full_View_runtime','portable_recipe_executed','current_publication_base_compiled','actual_tooltip_wiring_tested']:assert r[k]is False
 for group,names in [('managed',['baseline-csc','baseline-run','candidate-csc','candidate-run']),('api',['client_compile_only'])]:
  a=r[group];assert a['status']=='PASSED'and a['protected_inputs_unchanged']is True
  assert [s['name']for s in a['stages']]==names and 0<a['seconds']<=(120 if group=='managed'else 90)
  for s in a['stages']:
   assert type(s['exit_code'])is int and s['exit_code']==0 and s['termination_reason']is None and s['process_group_closed']is True
   assert 0<=s['seconds']<=(60 if group=='api'else 30 if s['name'].endswith('-csc')else 15)
   assert s['stderr']['bytes']==0
   if group=='managed'and s['name'].endswith('-csc'):assert s['stdout']['bytes']==0
  assert len(a['artifacts'])==(4 if group=='managed'else 2)
 c=r['managed']['comparison'];assert c['flows_each']==16 and c['snapshots_each']==32 and len(c['changed_cases'])==7 and c['full_oracle_equal']is True
 assert c['full_View']is False and c['native']is False and c['duplicate_callback_is_artificial']is True
 a=r['api'];assert a['known_files']==1843 and a['Client_component_sources']==1537 and a['wrapper_sources']==1 and a['references']==167
 assert a['diagnostics']==dict(info=12,warnings=0,errors=0)and a['generated_count']==2480
 assert a['output_DLL_executed']is False and a['raw_PDB_source_binding_proof']is False
def models(r):
 bad=[]
 for key in ['native','full_View_runtime','portable_recipe_executed','current_publication_base_compiled','actual_tooltip_wiring_tested']:
  x=copy.deepcopy(r);x[key]=True;bad.append(x)
 x=copy.deepcopy(r);x['api']['stages'][0]['process_group_closed']=False;bad.append(x)
 x=copy.deepcopy(r);x['managed']['stages'][0]['exit_code']=False;bad.append(x)
 x=copy.deepcopy(r);x['managed']['comparison']['snapshots_each']=31;bad.append(x)
 for x in bad:
  try:gate(x)
  except AssertionError:pass
  else:raise AssertionError('invalid recorded boundary accepted')
 return len(bad)
def extracted(view):
 return [next(x for x in view.splitlines()if x.strip().startswith(prefix))for prefix in ['private bool Current(long generation)','private bool ExperimentalMapAllowed(uint id)']]+[
 view[view.index('    private void Select(uint id)'):view.index('    private void BuildWorld()')].rstrip(),
 view[view.index('    private bool LocateEntityPoint('):view.index('    // NEW: explicit zoom')].rstrip(),
 view[view.index('            if (!Current(generation)) return;',view.index('        void FillNpcResults(')):view.index('            var filtered = WorldMapEntitySearch.Find',view.index('        void FillNpcResults('))].rstrip(),
 view[view.index('            bool CanLocatePortal()=>'):view.index('            AddPortalPreview(row,portal,generation,portalNotice);')].rstrip()]
def run(repo=None):
 assert sha(T/'RECORDED.json')==RECORD_SHA and sha(T/'SOURCE-BINDING.json')==BINDING_SHA and sha(T/'RECORDED-CONTENT.json')==CONTENT_SHA
 for row in get(T/'RECORDED-CONTENT.json'):check(T/row['path'],row)
 r=get(T/'RECORDED.json');gate(r);b=get(T/'SOURCE-BINDING.json')
 for group in ['managed','api']:
  for s in r[group]['stages']:
   for kind in ['stdout','stderr']:check(T/s[kind]['path'],s[kind])
 c=runpy.run_path(str(T/'compare.py'))
 comparison=c['compare'](c['read'](T/'logs/baseline-run.stdout.log'),c['read'](T/'logs/candidate-run.stdout.log'))
 assert comparison==r['managed']['comparison']
 a=r['api'];lines=(T/a['stages'][0]['stdout']['path']).read_text().splitlines()
 assert len(lines)==12 and all(x.startswith('client/')and ': info CS9258:'in x for x in lines)
 g=get(T/'GENERATED-BRIDGES.json');assert g['generated_count']==2480 and sum(g['roles'].values())==2480 and g['native_or_loaded_identity']is False
 methods=''.join(x['text']for x in g['method_excerpts'])
 for name in ['BuildWindow','BuildDetail','RefreshPortalIntentNotice','RetireRouteFirstLocation']:
  assert methods.count('StringName @'+name+' = "'+name+'";')==1
  assert methods.count('if (method == MethodName.@'+name+' && args.Count == 0) {')==1 and methods.count('@'+name+'();')==1
 assert g['script_path_text'].count('[ScriptPathAttribute("res://UI/ConfiguredWorldMapView.cs")]')==1
 for row in b['sources']:
  if row['location']=='fixture':check(T/row['path'],row)
  elif repo is not None:check(Path(repo)/row['path'],row)
 assert len(b['patch']['changes'])==3
 views={}
 for change in b['patch']['changes']:
  name=Path(change['path']).name
  before_file=T/'reference/ConfiguredWorldMapView.before.cs'if name=='ConfiguredWorldMapView.cs'else T/'fixture/baseline'/name
  text=before_file.read_text();assert hashlib.sha256(text.encode()).hexdigest()==change['before_sha256']
  after=text
  for h in change['hunks']:assert after.count(h['before'])==1;after=after.replace(h['before'],h['after'])
  assert hashlib.sha256(after.encode()).hexdigest()==change['after_sha256']
  reverse=after
  for h in reversed(change['hunks']):assert reverse.count(h['after'])==1;reverse=reverse.replace(h['after'],h['before'])
  assert reverse==text
  if name=='ConfiguredWorldMapView.cs':views=dict(baseline=text,candidate=after)
  else:assert(T/'fixture/candidate'/name).read_text()==after
  if repo is not None:assert(Path(repo)/change['path']).read_text()==after
 for group,view in views.items():
  host=(T/'fixture'/group/'ControlledView.cs').read_text()
  for value in extracted(view):assert value in host
  enum=next(x for x in(T/'reference/WorldMapEntitySearch.cs').read_text().splitlines()if x.startswith('public enum WorldMapEntityKind '));assert enum in host
 return dict(status=r['status'],comparison=comparison,API_compile=dict(fixed_base=r['fixed_API_base'],generated=2480,diagnostics=a['diagnostics']),record_negative_models=models(r),compare_negative_models=c['models']()['synthetic_negative_models'],recipe_models=runpy.run_path(str(T/'prepare.py'))['models']()['recipe_models'],current_repo_checked=repo is not None,native=False,full_View_runtime=False,recipe_executed=False)
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--repo');a=p.parse_args();print(json.dumps(run(a.repo),ensure_ascii=False,indent=2))
