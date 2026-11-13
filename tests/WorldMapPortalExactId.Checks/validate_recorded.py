"""Read recorded outputs and exact source bindings. Never starts a process."""
from pathlib import Path
import argparse,copy,hashlib,json,runpy
T=Path(__file__).resolve().parent
RECORD_SHA='0d258c749f9adbcb515c6f808cc46afe1f44c4e345b5443f33001c5943950ad3'
BINDING_SHA='ca9382184f9299539bc811f801f973602406d2421cd2342bca24f651a2ed8d54'
CONTENT_SHA='dc6bff96692454490eb7b262edea68c84968ce437b8adf15754c5bf918e58a6a'
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def load(p):return json.loads(Path(p).read_text())
def checked(p,r):
 assert Path(p).stat().st_size==r['bytes'] and sha(p)==r['sha256'],str(p)
def record_gate(r):
 assert r['status']=='CONTROLLED_EXECUTION_AND_API_COMPILATION_OBSERVED'
 assert r['portable_recipe_executed']is False and r['old30_strict_empty_gate'].startswith('FAILED')
 for group in ['pure','rebuild','api']:
  a=r['records'][group]
  assert a['status']=='PASSED' and a['protected_inputs_unchanged']is True
  assert 0<a['seconds']<=(90 if group=='api'else 120)
  expected=['client_compile_only']if group=='api'else['baseline-csc','baseline-run','candidate-csc','candidate-run']
  assert [s['name']for s in a['stages']]==expected
  for s in a['stages']:
   assert type(s['exit_code'])is int and s['exit_code']==0
   assert s['termination_reason']is None and s['process_group_closed']is True
   assert 0<=s['seconds']<=(60 if group=='api'else 15 if s['name'].endswith('-run')else 30)
   assert s['stderr']['bytes']==0
   if group!='api'and s['name'].endswith('-csc'):assert s['stdout']['bytes']==0
  assert len(a['artifacts'])==(2 if group=='api'else 4)
 api=r['records']['api']
 assert api['diagnostics']==dict(info=12,warnings=0,errors=0)and api['generated_count']==2480
 assert api['known_files']==1840 and api['Client_sources']==1534 and api['compiler_wrapper_sources']==1 and api['references']==167
 assert api['compiled_fixed_base']=='db8584b2fc6b8f5dca9004b35c61d86536125c71'
 assert api['candidate_production_changes']==2
 assert api['output_DLL_executed']is False and api['native']is False and api['raw_PDB_source_binding']is False
 assert r['records']['pure']['comparison']['cases_each']==25
 assert len(r['records']['pure']['comparison']['changed_cases'])==12
 assert r['records']['rebuild']['comparison']['flows_each']==17
 assert r['records']['rebuild']['comparison']['snapshots_each']==50
 assert r['records']['rebuild']['comparison']['changed_snapshots']==33
 assert r['records']['rebuild']['comparison']['changed_state_fields']==66
 assert r['records']['rebuild']['comparison']['changed_fields']==['VisibleKeys','Count']
def record_models(r):
 mutations=[('status','NOT_RUN'),('portable_recipe_executed',True),('old30_strict_empty_gate','PASSED')]
 n=0
 def rejects(x):
  nonlocal n
  try:record_gate(x)
  except AssertionError:n+=1;return
  raise AssertionError('bad record accepted')
 for k,v in mutations:
  x=copy.deepcopy(r);x[k]=v;rejects(x)
 for k,v in [('output_DLL_executed',True),('native',True),('compiled_fixed_base','other'),('candidate_production_changes',4),('generated_count',1)]:
  x=copy.deepcopy(r);x['records']['api'][k]=v;rejects(x)
 x=copy.deepcopy(r);x['records']['pure']['stages'][0]['exit_code']=False;rejects(x)
 x=copy.deepcopy(r);x['records']['rebuild']['stages'][0]['stdout']['bytes']=1;rejects(x)
 x=copy.deepcopy(r);x['records']['api']['stages'][0]['process_group_closed']=False;rejects(x)
 return n
def run(repo=None):
 assert sha(T/'RECORDED.json')==RECORD_SHA
 assert sha(T/'SOURCE-BINDING.json')==BINDING_SHA
 assert sha(T/'RECORDED-CONTENT.json')==CONTENT_SHA
 for row in load(T/'RECORDED-CONTENT.json'):checked(T/row['path'],row)
 r=load(T/'RECORDED.json');record_gate(r)
 for group,a in r['records'].items():
  for stage in a['stages']:
   for stream in ['stdout','stderr']:checked(T/stage[stream]['path'],stage[stream])
  if group in ['pure','rebuild']:
   m=runpy.run_path(str(T/'fixture'/group/'compare_runs.py'))
   result=m['compare'](m['read'](T/'logs'/f'{group}-baseline-run.stdout.log'),m['read'](T/'logs'/f'{group}-candidate-run.stdout.log'))
   assert result==a['comparison']
 raw=(T/'logs/api-client_compile_only.stdout.projected.log').read_text().splitlines()
 assert len(raw)==12 and all(': info CS9258:'in x for x in raw)
 assert all(x.startswith(('client/UI/GameUi.SourceConfiguration.cs(','client/Business/New_ConfiguredWorldMain.Character.cs('))for x in raw)
 bridges=load(T/'GENERATED-BRIDGES.json')
 methods=''.join(x['text']for x in bridges['methods']['snippets'])
 for name in ['BuildWindow','BuildDetail','RefreshPortalIntentNotice']:
  assert methods.count('StringName @'+name+' = "'+name+'";')==1
  assert methods.count('if (method == MethodName.@'+name+' && args.Count == 0) {')==1
  assert methods.count('@'+name+'();')==1
 assert 'WorldMapPortalFilterDraft'not in methods
 path=''.join(x['text']for x in bridges['script_path']['snippets'])
 assert '[ScriptPathAttribute("res://UI/ConfiguredWorldMapView.cs")]'in path
 b=load(T/'SOURCE-BINDING.json')
 assert b['Filter36_dependency_published']is True and b['original_resource_fed_suite_run']is False
 source_status='NOT_REQUESTED'
 if repo is not None:
  root=Path(repo).resolve();local=T.parents[1]
  def read(p):
   f=root/p if p.startswith('client/')else local/p
   return f
  for row in b['sources']:checked(read(row['path']),row)
  wire=runpy.run_path(str(T/'check_wiring.py'))['wire']
  wire(read('client/UI/ConfiguredWorldMapView.cs').read_text(),read('client/UI/ConfiguredWorldMapView.ExplicitDrafts.cs').read_text(),read('client/UI/ConfiguredWorldMapView.PortalFilter.cs').read_text(),(T/'fixture/rebuild/ControlledHost.cs').read_text())
  old=(T/'baseline/OriginalProgram.cs').read_bytes();new=read('tests/WorldMapPortalFilter/Program.cs').read_bytes()
  before=b'Check(!WorldMapPortalFilter.Matches(catalog,p,"#"+p.TargetMapId),"no exact-id syntax introduced");'
  after=b'Check(WorldMapPortalFilter.Matches(catalog,p,"#"+p.TargetMapId),"explicit exact destination map id");'
  assert old.count(before)==1 and old.replace(before,after)==new
  source_status='FULL_BYTES_AND_REAL_WIRING_BOUND'
 return dict(status='RECORDED_EVIDENCE_VALID',pure_cases_each=25,pure_changed_cases=12,rebuild_flows_each=17,rebuild_snapshots_each=50,rebuild_changed_snapshots=33,API_compile_only=True,native=False,record_negative_models=record_models(r),comparison_negative_models={g:runpy.run_path(str(T/'fixture'/g/'compare_runs.py'))['models']()['synthetic_negative_models']for g in ['pure','rebuild']},repo_source=source_status,portable_recipe_executed=False)
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--repo');a=p.parse_args();print(json.dumps(run(a.repo),ensure_ascii=False,indent=2))
