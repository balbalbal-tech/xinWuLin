"""Exact independent three-case event, identity, asset and deployment acceptance.
Never executes the component and never substitutes generated logs for a native run.
"""
from pathlib import Path
import json,hashlib,stat,math

def pin(path):
 p=Path(path);return {'Path':str(p),'Bytes':p.stat().st_size,'Sha256':hashlib.sha256(p.read_bytes()).hexdigest()}
def check(row):assert pin(row['Path'])==row

def deployed(plan,initial=False):
 project=Path(plan['run'])/'project';expected={x['Path']:x for x in plan['deployment_files']};seen=set()
 for q in project.rglob('*'):
  mode=q.lstat().st_mode;assert stat.S_ISREG(mode) or stat.S_ISDIR(mode),'nonregular deployment output'
  if q.is_dir():continue
  if str(q) in expected:check(expected[str(q)]);seen.add(str(q))
  else:assert not initial and q.is_relative_to(project/'.godot/imported'),'unexpected deployed file: '+str(q)
 assert seen==set(expected),'missing deployed inputs'
 binary=project/'.godot/mono/temp/bin/Debug'
 assert {str(q) for q in binary.iterdir()}=={p for p in expected if Path(p).parent==binary},'unexpected runtime module'

NAMES=['schema14_default_supplier_unchanged','schema22_independent_admission_both_view_call_sites','schema22_interruption_and_between_input_changes']
MARKS=[
 ['01_legacy14_default_display','02_legacy14_real_action_opens_no_refresh'],
 ['01_admitted22_same_root_display_and_action','02_unadmitted22_display_and_action_rejected','03_wrong_agreement_display_and_action_rejected','04_other_owner_proof_display_and_action_rejected','05_different_root_display_and_action_rejected','06_real_click_rechecks_withdrawn_agreement_without_frame','07_unknown_supplier_keeps_actual_action_disabled'],
 ['01_real_faulted_projection_withheld_and_disabled_input_silent','02_real_mutation_projection_withheld_and_disabled_input_silent','03_hover_owner_replacement_retires_no_callback_or_request','04_hover_root_change_rechecks_and_refreshes_not_open','05_hover_unknown_change_blocks_callback_without_frame','06_hover_fault_change_rechecks_supplier_and_blocks_refresh','07_hover_mutation_change_rechecks_supplier_and_blocks_refresh']]
ADMISSION='CONTROLLED_ADMISSION_BOUNDARY synthetic codec replies, real read reducers; independently supplied agreement; no authentication or Store success'
FAULT='CONTROLLED_STATE_SETUP real reducer Faulted from synthetic correlated wrong-owner read; no Store/authentication'
MUTATION='CONTROLLED_STATE_SETUP unsent real reducer Prepare; inventory mouse is tested, not equipment confirmation'
SUMMARY='PASS training readout agreement: 3 cases, 16 business assertions; actual View both Join call sites and mouse; controlled admission and replies; no Main/authentication/Host/Store/network proof.'
ROW='ReadonlyItemDetails0';ACTION='ReadonlyItemTrainingEquipment';TIP='Assets/Resources/ItemTips.prefab'

def expected_events():
 events=[]
 def text(t):events.append(('text',t))
 def point(case,target,disabled=False):events.append(('pointer',NAMES[case],target,disabled,None if target==ROW else TIP))
 def assertion(case,n):text('ASSERT '+NAMES[case]+' '+MARKS[case][n]+' PASS')
 def done(case):text('CASE '+NAMES[case]+' PASS')
 point(0,ROW);text(ADMISSION);assertion(0,0);point(0,ACTION);assertion(0,1);done(0)
 point(1,ROW);text(ADMISSION);point(1,ACTION);assertion(1,0)
 point(1,ACTION);assertion(1,1)
 for n in [2,3,4]:point(1,ROW);point(1,ACTION);assertion(1,n)
 point(1,ROW);point(1,ACTION);assertion(1,5);point(1,ROW);point(1,ACTION,True);assertion(1,6);done(1)
 for n,change in enumerate(['fault_render','mutation_render','owner_after_hover','root_after_hover','unknown_after_hover','fault_after_hover','mutation_after_hover']):
  point(2,ROW)
  if n<2:text(FAULT if n==0 else MUTATION);point(2,ACTION,True)
  else:
   point(2,ACTION);text('BETWEEN_INPUT_CHANGE '+change+' after actual hover; no Render/frame before press/release')
   if n==5:text(FAULT)
   if n==6:text(MUTATION)
  assertion(2,n)
 done(2);text(SUMMARY)
 return events

def verify_log(raw):
 assert len(raw)<=65536
 lines=raw.decode('utf-8').splitlines();events=[];pointers=[];pointer_bytes=0
 for word in ['ERROR:','WARNING:','TRAINING_READOUT_AGREEMENT_FAILURE','Unhandled exception','FATAL','InvalidDataException']:
  assert not any(word in line for line in lines),'failure/diagnostic in native log: '+word
 for line in lines:
  if line.startswith('{'):
   point=json.loads(line);assert set(point)=={'kind','testCase','target','disabled','source','bounds','viewport','point','hovered'}
   assert point['kind']=='readout_pointer' and type(point['disabled']) is bool
   assert point['viewport']==[960,540] and isinstance(point['hovered'],str) and point['hovered'].endswith('/'+point['target'])
   x,y,w,h=point['bounds'];px,py=point['point']
   assert all(isinstance(v,(int,float)) and math.isfinite(v) for v in [x,y,w,h,px,py])
   assert w>0 and h>0 and x>=-.5 and y>=-.5 and x+w<=960.5 and y+h<=540.5 and x<=px<x+w and y<=py<y+h,'actual full-button geometry'
   assert 0<=px<960 and 0<=py<540
   pointers.append(point);pointer_bytes+=len(line.encode('utf-8'))+1
   events.append(('pointer',point['testCase'],point['target'],point['disabled'],point['source']))
  elif line.startswith(('ASSERT ','CASE ','PASS ','CONTROLLED_','BETWEEN_INPUT_CHANGE ')):
   events.append(('text',line))
  else:
   assert not line.strip() or line.startswith('Godot Engine v4.6.3.stable.mono.official.'),'unexpected unaccounted native log line: '+line
 assert events==expected_events(),'strict full order:29 mouse stages,16 assertions,3 cases,2 admission,4 setup,5 between-input changes'
 assert len(pointers)==29 and sum(p['disabled'] for p in pointers)==3 and pointer_bytes<=32768
 assertions=['ASSERT '+case+' '+mark+' PASS' for case,marks in zip(NAMES,MARKS) for mark in marks]
 cases=['CASE '+case+' PASS' for case in NAMES]
 assert len(assertions)==16 and len(events)==60
 return {'case_lines':cases,'assertion_lines':assertions,'business_assertions':16,'real_pointer_stages':29,'disabled_real_mouse_stages':3,'between_hover_and_press_changes':5,'controlled_state_setups':4,'pointer_diagnostic_bytes':pointer_bytes,'summary':SUMMARY}

def accept(plan):
 root=Path(plan['run']);deployed(plan)
 check(plan['contract']);contract=json.loads(Path(plan['contract']['Path']).read_text())
 path=root/'runtime/loaded-identity.json';assert path.stat().st_size<=65536;loaded=json.loads(path.read_text())
 assert set(loaded)=={'status','contractSha256','compileReceiptSha256','modules','assets','actualBackingPathProvenForMappedModules','memoryPeHashProven','releaseDebugApiEquivalent','threeCasesRun'}
 assert loaded['status']=='PRECASE_CONTROLLED_LOADED_IDENTITY' and loaded['contractSha256']==plan['contract']['Sha256'] and loaded['compileReceiptSha256']==contract['CompileReceiptSha256']
 assert len(loaded['modules'])==5 and len(loaded['assets'])==16 and loaded['assets']==contract['Assets']
 for actual,expected in zip(loaded['modules'],contract['Modules']):
  assert set(actual)=={'Name','Mvid','rawLocation','disk','evidence','contextType'}
  assert actual['Name']==expected['Name'] and actual['Mvid']==expected['Mvid'] and actual['disk']==expected['Disk'] and actual['evidence']==expected['Mode']
  assert actual['rawLocation']==('' if expected['Mode']=='controlled-deployment-map' else expected['Disk']['Path'])
  if expected['Mode']=='controlled-deployment-map':assert actual['contextType']=='GodotPlugins.PluginLoadContext'
 for field in ['actualBackingPathProvenForMappedModules','memoryPeHashProven','releaseDebugApiEquivalent','threeCasesRun']:assert loaded[field] is False
 stdout=(root/'native.log').read_bytes();engine=(root/'runtime/godot.log').read_bytes();assert len(stdout)+len(engine)<=65536,'combined logs64KiB'
 a=verify_log(stdout);b=verify_log(engine);assert a==b,'stdout/engine structured evidence differs'
 return {'status':'NATIVE_TRAINING_READOUT_AGREEMENT3_16_VERIFIED_LIMITED_MAPPING','cases':3,'business_assertions':16,'loaded_identity':pin(path),'stdout':pin(root/'native.log'),'engine_log':pin(root/'runtime/godot.log'),'logs':a,'fullMain_authentication_Host_Store_network_OSinput_GPU_proven':False,'actualBackingPathForMappedModulesProven':False,'everyLoadedILByteProven':False,'unknown_in_this_fixture':'explicit supplier, not actual timeout','mutation_setup':'actual unsent reducer Prepare, not tested equipment button or server persistence'}
