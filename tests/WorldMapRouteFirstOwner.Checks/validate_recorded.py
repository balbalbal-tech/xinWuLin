"""Read integrated Map ownership evidence. No process execution or native claim."""
from pathlib import Path
import json,hashlib,runpy,copy,argparse
T=Path(__file__).resolve().parent
RECORD_SHA='bcd4c6653fb5a8b26fa17cd3df8f5d05bd7b821f42b7f78c46e907f4f2b0336e';BINDING_SHA='aa78b59e45945a5857f18a96c527cdb8a4d21028639239fbf338d05bcd163b8d';CONTENT_SHA='a71ae4336aa5a2b9ab2e2e6dd44bb464d7907b550e3add5ca3d96f9edecf0612'
get=lambda p:json.loads(Path(p).read_text())
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
def check(p,r):assert Path(p).stat().st_size==r['bytes']and sha(p)==r['sha256'],str(p)
def gate(r):
 assert r['status']=='SEPARATE_CONTROLLED_OWNER16_SELF9_AND_INTEGRATED_API_COMPILE'
 for key in ['integrated25flow_runtime','full_View_runtime','native','output_DLL_executed','portable_recipe_executed','tooltip_wiring_tested','current_publication_base_compiled']:assert r[key]is False
 assert r['fixed_API_base']=='11a7272396c3af9a31af766ad5b3c8ca80c68a12'
 assert r['owner16']['comparison']['flows_each']==16 and r['owner16']['comparison']['snapshots_each']==32
 assert r['self9']['comparison']['flows_each']==9 and r['self9']['comparison']['snapshots_each']==27
 assert r['self9']['comparison']['changed_cases']==['self-new-position','self-same-position']
 for group,names,limit in [('self9',['baseline-csc','baseline-run','candidate-csc','candidate-run'],120),('api',['client_compile_only'],90)]:
  a=r[group];assert a['status']=='PASSED'and a['protected_inputs_unchanged']is True and 0<a['seconds']<=limit
  assert[s['name']for s in a['stages']]==names
  for s in a['stages']:
   assert type(s['exit_code'])is int and s['exit_code']==0 and s['termination_reason']is None and s['process_group_closed']is True
   assert 0<=s['seconds']<=(60 if group=='api'else 30 if s['name'].endswith('-csc')else 15)
   assert s['stderr']['bytes']==0
   if group=='self9'and s['name'].endswith('-csc'):assert s['stdout']['bytes']==0
  assert len(a['artifacts'])==(4 if group=='self9'else 2)
 a=r['api'];assert a['known_files']==1843 and a['Client_component_sources']==1537 and a['wrapper_sources']==1 and a['references']==167
 assert a['diagnostics']==dict(info=12,warnings=0,errors=0)and a['generated_count']==2480 and a['GC_budget_bytes']==3221225472
 f=r['earlier_integrated_API_failure'];assert f['status']=='FAILED'and f['stage_exit']==-6 and f['process_group_closed']is True
 assert f['new_PE_PDB']is False and f['GC_budget_bytes']==2147483648 and f['generated_count']==2480
 assert f['success_reader_exit']==1 and f['cause_attribution']=='Out of memory diagnostic; exact system versus managed allocation cause not established'
 assert r['owner16_not_rerun_on_integrated_sources']is True
def models(r):
 bad=[]
 for key in ['integrated25flow_runtime','native','full_View_runtime','output_DLL_executed','current_publication_base_compiled','portable_recipe_executed']:
  x=copy.deepcopy(r);x[key]=True;bad.append(x)
 x=copy.deepcopy(r);x['self9']['comparison']['snapshots_each']=26;bad.append(x)
 x=copy.deepcopy(r);x['api']['stages'][0]['process_group_closed']=False;bad.append(x)
 x=copy.deepcopy(r);x['api']['stages'][0]['exit_code']=False;bad.append(x)
 x=copy.deepcopy(r);x['earlier_integrated_API_failure']['status']='PASSED';bad.append(x)
 x=copy.deepcopy(r);x['owner16_not_rerun_on_integrated_sources']=False;bad.append(x)
 for x in bad:
  try:gate(x)
  except AssertionError:pass
  else:raise AssertionError('invalid integrated record accepted')
 return len(bad)
def expected_sources():
 old=get(T/'SOURCE-BINDING.json');b=get(T/'INTEGRATED-SOURCE-BINDING.json');result={}
 for change in old['patch']['changes']:
  name=Path(change['path']).name
  text=(T/('reference/ConfiguredWorldMapView.before.cs'if name=='ConfiguredWorldMapView.cs'else 'fixture/baseline/'+name)).read_text()
  assert hashlib.sha256(text.encode()).hexdigest()==change['before_sha256']
  for h in change['hunks']:assert text.count(h['before'])==1;text=text.replace(h['before'],h['after'])
  assert hashlib.sha256(text.encode()).hexdigest()==change['after_sha256'];result[change['path']]=text
 owner=result['client/UI/ConfiguredWorldMapView.cs'];h=b['self_center_hunk']
 assert owner.count(h['before'])==1
 result['client/UI/ConfiguredWorldMapView.cs']=owner.replace(h['before'],h['after'])
 return owner,result
def run(repo=None):
 assert sha(T/'INTEGRATED-RECORDED.json')==RECORD_SHA and sha(T/'INTEGRATED-SOURCE-BINDING.json')==BINDING_SHA and sha(T/'INTEGRATED-CONTENT.json')==CONTENT_SHA
 for row in get(T/'INTEGRATED-CONTENT.json'):check(T/row['path'],row)
 r=get(T/'INTEGRATED-RECORDED.json');gate(r)
 old=runpy.run_path(str(T/'validate_owner16.py'));o=old['run']();assert o['comparison']==r['owner16']['comparison']
 assert sha(T/'RECORDED.json')==r['owner16']['record_sha256']
 c=runpy.run_path(str(T/'self9/compare.py'));comparison=c['compare'](c['read'](T/'self9/logs/baseline-run.stdout.log'),c['read'](T/'self9/logs/candidate-run.stdout.log'))
 assert comparison==r['self9']['comparison']
 for group in ['self9','api']:
  for stage in r[group]['stages']:
   for stream in ['stdout','stderr']:check(T/stage[stream]['path'],stage[stream])
 f=r['earlier_integrated_API_failure']
 for row in f['logs']:check(T/row['path'],row)
 assert(T/f['logs'][0]['path']).read_bytes()==b''and(T/f['logs'][1]['path']).read_bytes()==b'Out of memory.\n'
 api=r['api'];lines=(T/api['stages'][0]['stdout']['path']).read_text().splitlines()
 assert len(lines)==12 and all(x.startswith('client/')and ': info CS9258:'in x for x in lines)
 g=get(T/'INTEGRATED-GENERATED-BRIDGES.json');assert g['generated_count']==2480 and sum(g['roles'].values())==2480
 methods=''.join(x['text']for x in g['method_excerpts'])
 for name in ['BuildWindow','BuildDetail','RefreshPortalIntentNotice','RetireRouteFirstLocation']:
  assert methods.count('StringName @'+name+' = "'+name+'";')==1
  assert methods.count('if (method == MethodName.@'+name+' && args.Count == 0) {')==1 and methods.count('@'+name+'();')==1
 assert g['script_path_text'].count('[ScriptPathAttribute("res://UI/ConfiguredWorldMapView.cs")]')==1
 assert g['native_or_loaded_identity']is False and g['raw_PDB_source_binding_proof']is False
 owner,expected=expected_sources();b=get(T/'INTEGRATED-SOURCE-BINDING.json');current=expected['client/UI/ConfiguredWorldMapView.cs']
 assert old['extracted'](owner)==old['extracted'](current)
 spans=get(T/'STATIC-SPAN-RELATION.json')
 assert [hashlib.sha256(x.encode()).hexdigest()for x in old['extracted'](current)]==[x['sha256']for x in spans['owner16_extracted_spans_unchanged']]
 assert spans['integrated25flow_runtime']is False
 oldhost=(T/'fixture/candidate/ControlledView.cs').read_text()
 for group,text in [('baseline',owner),('candidate',current)]:
  host=(T/'self9'/group/'ControlledView.cs').read_text();assert host.startswith(oldhost[:-2])
  block=text[text.index('            var center = Ui.Button("定位自己"'):text.index('            zoomBar.AddChild(center);')].rstrip()
  assert block in host
 for row in b['production']:
  text=expected[row['path']];assert len(text.encode())==row['bytes']and hashlib.sha256(text.encode()).hexdigest()==row['sha256']
  if repo is not None:check(Path(repo)/row['path'],row)
 for row in b['self_sources']:check(T/row['path'],row)
 assert b['self_managed_inputs']['baseline'][-2:]==['fixture/candidate/ConfiguredWorldMapView.RouteFirstPreview.cs','fixture/candidate/ConfiguredWorldMapView.PortalPreview.cs']
 assert b['self_managed_inputs']['candidate'][-2:]==b['self_managed_inputs']['baseline'][-2:]
 return dict(status=r['status'],owner16=o['comparison'],self9=comparison,static_owner_spans_unchanged=6,full_partials_unchanged=2,API_compile=dict(fixed_base=r['fixed_API_base'],generated=2480,diagnostics=api['diagnostics'],seconds=api['seconds']),earlier_API_failure_retained=True,owner_record_negative_models=o['record_negative_models'],owner_compare_negative_models=o['compare_negative_models'],self_compare_negative_models=c['models']()['synthetic_negative_models'],record_negative_models=models(r),recipe_models=runpy.run_path(str(T/'prepare_integrated.py'))['models']()['recipe_models'],current_repo_checked=repo is not None,integrated25flow_runtime=False,native=False)
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--repo');a=p.parse_args();print(json.dumps(run(a.repo),ensure_ascii=False,indent=2))
