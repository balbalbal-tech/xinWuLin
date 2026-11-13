"""Read-only recorded evidence and source closure checks. Never invokes a compiler."""
from pathlib import Path
import argparse,json,hashlib,runpy,difflib,xml.etree.ElementTree as ET
HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
sha=lambda b:hashlib.sha256(b).hexdigest()
def method(s,needle):
 st=s.index(needle);i=s.index('{',st);depth=0
 for k in range(i,len(s)):
  if s[k]=='{':depth+=1
  elif s[k]=='}':
   depth-=1
   if depth==0:return s[st:k+1]+'\n'
 raise AssertionError(needle)
def verify(overrides=None):
 overrides={}if overrides is None else overrides
 def read(p):
  p=Path(p);key=p.relative_to(ROOT).as_posix()
  return overrides[key]if key in overrides else p.read_bytes()
 def j(p):return json.loads(read(p))
 s=j(HERE/'status.json');e=j(HERE/'evidence.json');c=j(HERE/'source-contract.json')
 assert s['status']=='ACCEPTED_RECORDED_COMPONENTS_AND_FINAL_KNOWN_SOURCE_COMPILE'
 assert s['fixed_base']==c['fixed_base']=='f247e84af4bbc7a625d116c2e4226058fbf7a888'
 assert s['historical_22_rerun_on_final']is False and s['historical_passive_candidate_checks']==22
 assert s['explicit_before_expected_gap_checks']==2 and s['explicit_candidate_checks']==15 and s['final_known_source_compile']=='PASSED'
 assert all(s[k]is False for k in ['native_input_dispatch','native_execution','full_Main_runtime','resource_complete_build'])
 h=e['historical_passive'];x=e['explicit_component'];f=e['final_known_source_compile']
 assert h['rerun_on_final_source']is False and h['candidate_checks']==22 and h['before_expected_gap_checks']==1
 assert x['candidate_checks']==15 and x['before_expected_gap_checks']==2 and x['native_input_dispatch']is False and x['full_Main_runtime']is False
 assert[f[k]for k in ['client_sources','global_usings_sources','known_graph_cs','projects','generated_files','info_count','warning_count','error_count']]==[1530,1,1832,4,2480,12,0,0]
 assert all(f[k]is False for k in ['native','resource_complete_build','output_DLL_executed','textures_Csharp_exhaustiveness'])
 assert f['new_wrapper_generator_bridge']is True and f['fixed_dependency_artifacts']==len(f['fixed_libraries'])==6
 assert e['history']['prior_four_project_window_stage_exits']==[0,0,0,-6]
 paths=[r['path']for r in c['production_identities']];assert len(paths)==3
 main=read(ROOT/paths[0]);click=read(ROOT/paths[1]);header=read(ROOT/paths[2])
 guard=runpy.run_path(str(HERE/'narrow_main.py'),run_name='pure_narrow_library')
 assert main.count(guard['HEADER'])==1 and main.count(guard['AFTER'])==1
 before=main.replace(guard['HEADER'],guard['LABEL']).replace(guard['AFTER'],guard['BEFORE'])
 assert sha(before)==c['official_main_sha256']=='ead4a742dbccc34bc4eabb8b2cf2d99a7ca834cf08e78d90362a908e9439188a'
 assert hashlib.sha1(b'blob '+str(len(before)).encode()+b'\0'+before).hexdigest()==c['official_main_git_blob']
 assert guard['from_published_main'](before)==main
 assert main.count(b'if(commandRevision is not null||!PortalContactReady(p))Move(p.X,p.Z,preservePortal:true);')==1
 assert b'if(rejected.NpcRequestId is null&&taskNavigation.Active)'not in main
 assert sha(click)==x['compiled_candidate_sha256']==c['original_explicit_candidate_sha256']==f['known_source_click_sha256']
 assert sha(main)==f['known_source_main_sha256']and sha(header)==f['known_source_header_sha256']
 historical=read(HERE/'fixtures/PassiveCandidate.ClickAttack.cs')
 assert sha(historical)==h['compiled_candidate_sha256']==c['historical_passive_sha256']
 for row in c['silent_and_passive_methods_unchanged']:
  a=method(historical.decode(),row['signature_prefix']);b=method(click.decode(),row['signature_prefix'])
  assert a==b and len(a.encode())==row['bytes']and sha(a.encode())==row['sha256']
 assert len(c['silent_and_passive_methods_unchanged'])==6
 expected=''
 oldclick=read(HERE/'fixtures/BeforePassive.ClickAttack.cs')
 for path,a,b in [(paths[0],before,main),(paths[1],oldclick,click),(paths[2],b'',header)]:
  expected+=''.join(difflib.unified_diff(a.decode().splitlines(True),b.decode().splitlines(True),fromfile='a/'+path if a else'/dev/null',tofile='b/'+path))
 assert read(HERE/'production.diff').decode()==expected
 bound=j(HERE/'evidence/method-bindings.json')
 for version in ['before','candidate']:
  dispatch=read(HERE/'explicit'/version/'DispatchMethods.cs').decode()
  assert dispatch.count(bound['input'])==1
  for name,needle in [('Move','    private void Move('),('FlushMove','    private void FlushMove('),('_UnhandledInput','    public override void _UnhandledInput(')]:
   a=bound[version][name];assert dispatch.count(a)==1
   if version=='candidate':assert method(main.decode(),needle)==a
 assert bound['before']['_UnhandledInput']==bound['candidate']['_UnhandledInput']
 assert bound['before']['FlushMove']==bound['candidate']['FlushMove']
 for name,incs in c['project_sources'].items():
  actual=[x.attrib['Include']for x in ET.fromstring(read(HERE/name)).iter('Compile')]
  assert actual==incs and len(incs)=={'HistoricalBefore.csproj':5,'HistoricalPassive.csproj':6,'ExplicitBefore.csproj':9,'ExplicitCandidate.csproj':9}[name]
  for inc in incs:assert(HERE/inc).is_file()
 assert 'fixtures/PassiveCandidate.ClickAttack.cs'in c['project_sources']['HistoricalPassive.csproj']
 assert '../../client/Business/New_ConfiguredWorldMain.ClickAttack.cs'in c['project_sources']['ExplicitCandidate.csproj']
 for record,count in [(h,4),(x,4),(f,1)]:
  assert record['status']=='PASSED'and record['protected_inputs_unchanged']is True and len(record['commands'])==count
  for stage in record['commands']:
   assert stage['exit_code']==0 and stage['termination_reason']is None and stage['process_group_closed']is True
   for stream in ['stdout','stderr']:
    log=stage[stream];raw=read(HERE/log['path']);assert len(raw)==log['projected_bytes']and sha(raw)==log['projected_sha256']
    if log['projection']=='byte-identical':assert len(raw)==log['raw_bytes']and sha(raw)==log['raw_sha256']
 for record,n,counts in [(h,'historical-passive',{'candidate_checks':22,'before_expected_gap':1}),(x,'explicit',{'candidate_checks':15,'before_checks':2})]:
  for stage,count in counts.items():
   lines=read(HERE/'logs'/n/(stage+'.stdout.log')).decode().splitlines()
   assert sum(l.startswith('PASS ')for l in lines)==count and json.loads(lines[-1])['checks']==count
 compiler=read(HERE/'logs/final-compile/client_compile_only.stdout.log').decode()
 assert compiler.count('info CS9258:')==12 and 'warning 'not in compiler and 'error 'not in compiler
 assert read(HERE/'logs/final-compile/client_compile_only.stderr.log')==b''
 bridges=j(HERE/'evidence/generated-bridges.json');assert len(bridges)==4
 text='\n'.join(l['text']for r in bridges for l in r['selected_lines'])
 assert 'ConvertTo<global::Jianxia2.Client.Business.NewConfiguredWorldMain.HeaderStatusLabel>'in text
 assert 'StringName @CancelClickAttackForUserAction = "CancelClickAttackForUserAction";'in text and '@CancelClickAttackForUserAction();'in text
 assert 'StringName @Text = "Text";'in text and 'this.@Text ='in text
 for row in c['required_unchanged_repo_sources']:
  assert sha(read(HERE/row['fixture']))==row['sha256']
  p=ROOT/row['path']
  if p.exists():assert sha(read(p))==row['sha256']
 p=ROOT/c['source_motion_repo_path']
 if p.exists():
  raw=read(p);assert sha(raw)==c['source_motion_sha256']and bound['input']in raw.decode()
 for row in c['payload_pins']:
  raw=read(ROOT/row['path']);assert len(raw)==row['bytes']and sha(raw)==row['sha256'],'identity '+row['path']
 return dict(status='RECORDED_EVIDENCE_AND_SOURCE_RELATIONS_VERIFIED',production_files=3,historical_component=22,historical_before_gap=1,explicit_component=15,explicit_before_gap=2,final_compile_exit=0,historical_22_rerun_on_final=False,native=False,resource_complete=False)
def models():
 root=HERE.relative_to(ROOT).as_posix()+'/'
 mutations=[
 ('status.json',b'"historical_22_rerun_on_final": false',b'"historical_22_rerun_on_final": true'),
 ('evidence.json',b'"candidate_checks": 15',b'"candidate_checks": 22'),
 ('evidence.json',b'"native": false',b'"native": true'),
 ('logs/explicit/candidate_checks.stdout.log',b'PASS ',b'FAIL ')]
 for name,a,b in mutations:
  data=(HERE/name).read_bytes();assert a in data
  try:verify({root+name:data.replace(a,b,1)})
  except AssertionError:pass
  else:raise AssertionError('mutation accepted: '+name)
 path='client/Business/New_ConfiguredWorldMain.cs';data=(ROOT/path).read_bytes()
 for a,b in [(b'commandRevision is not null||!PortalContactReady(p)',b'!PortalContactReady(p)'),(b'CancelClickAttackForUserAction();',b'CancelClickAttack();')]:
  assert a in data
  try:verify({path:data.replace(a,b,1)})
  except AssertionError:pass
  else:raise AssertionError('narrow source mutation accepted')
 return dict(python_positive=1,python_negative=6,Csharp_reexecution=False)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--self-test',action='store_true');a=p.parse_args();r=verify()
 if a.self_test:r.update(models())
 print(json.dumps(r,indent=2))
