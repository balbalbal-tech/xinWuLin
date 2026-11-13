"""Read immutable controlled records; optional --repo requires exact historical sources."""
from pathlib import Path
import argparse,json,hashlib,runpy,copy,ast
T=Path(__file__).resolve().parent
RECORD_SHA='6b60f7d06ea08a3648ba8377021401049e0c64a82ff690e50bd71b9866199b53';BINDING_SHA='54e8e7e769a7812a227900f121e27a1d779ec5bcbabfebfb081f2f33f5e2c42d';CONTENT_SHA='e161913acc0d109a5740c26b2b21da3b7009db74164159bb099ce3a197f6b6c9'
load=lambda p:json.loads(Path(p).read_text())
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
def checked(p,r):assert Path(p).stat().st_size==r['bytes']and sha(p)==r['sha256'],str(p)
def gate(r):
 assert r['status']=='LAZY_TOOLTIP_CONTROLLED_OBSERVED'and r['production_changes']==0
 assert r['fixed_source']=='f28e203f0664256620ee78a577d3f13ee49a5d49'
 assert r['portable_recipe_executed']is False and r['native']is False and r['full_View_runtime']is False and r['new_API_compile']is False
 assert r['managed']['status']=='PASSED'and r['managed']['protected_inputs_unchanged']is True
 assert r['managed']['flows']==8 and r['managed']['observations']==23
 assert 0<r['managed']['seconds']<=90
 assert [s['name']for s in r['managed']['stages']]==['fixture-csc','fixture-run']
 for s in r['managed']['stages']:
  assert type(s['exit_code'])is int and s['exit_code']==0 and s['termination_reason']is None and s['process_group_closed']is True
  assert 0<=s['seconds']<=(30 if s['name']=='fixture-csc'else 15)
  assert s['stderr']['bytes']==0
  if s['name']=='fixture-csc':assert s['stdout']['bytes']==0
 assert len(r['managed']['artifacts'])==2
def models(r):
 bad=[]
 for k,v in [('production_changes',1),('native',True),('full_View_runtime',True),('new_API_compile',True),('portable_recipe_executed',True)]:
  x=copy.deepcopy(r);x[k]=v;bad.append(x)
 x=copy.deepcopy(r);x['managed']['observations']=22;bad.append(x)
 x=copy.deepcopy(r);x['managed']['stages'][0]['exit_code']=False;bad.append(x)
 x=copy.deepcopy(r);x['managed']['stages'][1]['process_group_closed']=False;bad.append(x)
 for x in bad:
  try:gate(x)
  except AssertionError:pass
  else:raise AssertionError('bad record accepted')
 return len(bad)
def run(repo=None):
 assert sha(T/'RECORDED.json')==RECORD_SHA and sha(T/'SOURCE-BINDING.json')==BINDING_SHA and sha(T/'RECORDED-CONTENT.json')==CONTENT_SHA
 for r in load(T/'RECORDED-CONTENT.json'):checked(T/r['path'],r)
 r=load(T/'RECORDED.json');gate(r)
 for stage in r['managed']['stages']:
  for stream in ['stdout','stderr']:checked(T/stage[stream]['path'],stage[stream])
 b=load(T/'SOURCE-BINDING.json')
 for row in b['compiled_sources']:checked(T/row['path'],row)
 for row in b['reference_sources']:
  checked(T/row['local'],row)
  data=(T/row['local']).read_bytes()
  assert hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()==row['git_blob']
  if repo is not None:checked(Path(repo)/row['repo_path'],row)
 view=(T/'reference/ConfiguredWorldMapView.cs').read_text();host=(T/'fixture/ControlledView.cs').read_text()
 assert view[view.index('    private void FillMapList()'):view.index('    private void BuildWorld()')].rstrip()in host
 for name in ['private bool Current(long generation)','private bool ExperimentalMapAllowed(uint id)']:
  assert next(x for x in view.splitlines()if x.strip().startswith(name))in host
 assert view[view.index('    private static string Availability('):view.index('    private static string Number(')]in host
 enum=next(x for x in(T/'reference/WorldMapEntitySearch.cs').read_text().splitlines()if x.startswith('public enum WorldMapEntityKind '))
 assert enum in host and 'AddIncomingPortalPages('in view
 c=runpy.run_path(str(T/'compare.py'));comparison=c['compare'](c['read'](T/'logs/fixture-run.stdout.log'))
 assert comparison==r['managed']['comparison']
 # Public recipe contains no process/signal runner, even as an unused code path.
 tree=ast.parse((T/'prepare.py').read_text())
 assert not any(isinstance(n,ast.Name)and n.id in {'subprocess','Popen','signal','fork','exec','eval','system'}for n in ast.walk(tree))
 return dict(status=r['status'],comparison=comparison,record_negative_models=models(r),oracle_negative_models=c['models']()['synthetic_negative_models'],recipe_models=runpy.run_path(str(T/'prepare.py'))['models']()['recipe_models'],current_repo_checked=repo is not None,production_changes=0,native=False,full_View_runtime=False,new_API_compile=False,recipe_executed=False)
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--repo');a=p.parse_args();print(json.dumps(run(a.repo),ensure_ascii=False,indent=2))
