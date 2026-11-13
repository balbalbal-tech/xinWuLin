#!/usr/bin/env python3
"""Read-only recorded-evidence/source validator. Never runs SDK, fixture, or network."""
from pathlib import Path
import argparse,copy,hashlib,json,re
T=Path(__file__).resolve().parent
get=lambda p:json.loads(p.read_text())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def need(v,m):
 if not v:raise AssertionError(m)
def evidence(r,p,receipt,dep):
 need(r['status']=='CONTROLLED_ACTUAL_PASS' and r['production_changes']==0,'result scope')
 need((r['groups'],r['behavior_assertions'],r['dto_gate'],r['dto_checks'])==(3,15,1,18),'counts')
 need(r['historical_pins']==len(p['inputs'])==411,'historical pins')
 need(receipt['status']=='PASSED' and receipt['protected_inputs_unchanged'],'receipt status')
 need(receipt['plan_sha256']==r['raw_files']['PLAN.json'],'raw plan')
 need(receipt['runner_sha256']==r['runner_sha256'],'runner identity')
 need(receipt['seconds']==r['seconds'] and 0<receipt['seconds']<=90,'whole deadline')
 need(len(receipt['commands'])==len(p['commands'])==2,'stages')
 for c,rc in zip(p['commands'],receipt['commands']):
  need(c['name']==rc['name'] and c['argv']==rc['argv'],'command equality')
  need(rc['exit_code']==0 and rc['termination_reason'] is None and rc['process_group_closed'],'stage success/reap')
 need(receipt['outputs']==r['outputs'] and len(r['outputs'])==2,'artifacts')
 need(r['diagnostic_counts']=={'info':0,'warning':11,'error':0},'diagnostics retained')
 need(dep['whole_status']=='FAILED' and dep['stage_exit_codes']==[0,0,0,-6],'old failure preserved')
 need(dep['client_failure_kind']=='System.OutOfMemoryException','old OOM retained')
 need(dep['shared_dll']['sha256']=='59ecd602a96ff1972c0d760218eaf903f3dc8f5856bcd9c62736efaccf067e83','dependency identity')
def composition(recipe,raw,repo=None):
 prefix=recipe['prefix'].encode();suffix=recipe['suffix'].encode()
 need(raw.startswith(prefix) and raw.endswith(suffix),'wrapper '+recipe['target'])
 at=len(prefix)
 for part in recipe['pieces']:
  b=raw[at:at+part['bytes']]
  need(hashlib.sha256(b).hexdigest()==part['sha256'],'assembled slice '+part['path'])
  if repo is not None:
   original=(repo/part['path']).read_bytes()
   need(original[part['start']:part['end']]==b,'current source slice '+part['path'])
  at+=len(b)
 need(at+len(suffix)==len(raw),'exact complete assembly')
def check(repo=None,models=False):
 r=get(T/'RECORDED.json');b=get(T/'SOURCE-BINDINGS.json');p=get(T/'history/PLAN.json')
 receipt=get(T/'history/RECEIPT.json');calls=get(T/'history/CALLS.json')['calls']
 for name,row in r['documents'].items():
  f=T/name;need(f.stat().st_size==row['bytes'] and sha(f)==row['sha256'],'document '+name)
 need(set(r['documents'])=={f.relative_to(T).as_posix()for f in T.rglob('*')if f.is_file()}-{'RECORDED.json'},'file inventory')
 evidence(r,p,receipt,r['dependency_history'])
 need(sha(T/'minimal_managed_v3.py')==r['runner_sha256']=='25177f4a3c9f38583732d2acb28dd7eec0fb6772e6dfe6c4220624e9ce59dad8','runner')
 need(p['commands']==[
  {'name':'compile','argv':['@SDK@/dotnet','@SDK@/sdk/8.0.428/Roslyn/bincore/csc.dll','-noconfig','@@WINDOW@/stop-cast.rsp'],'timeout_seconds':30},
  {'name':'checks','argv':['@SDK@/dotnet','@WINDOW@/stop-cast.dll'],'timeout_seconds':15}],'two commands')
 need(p['whole_timeout_seconds']==90 and p['environment']['DOTNET_GCHeapHardLimit']=='10000000','budget')
 need(len(b['compile_files'])==15,'source count')
 pins={x['path']:x for x in p['inputs']}
 for f in b['compile_files']:
  row=pins[f['historical_path']]
  need((T/f['file']).stat().st_size==f['bytes']==row['bytes'] and sha(T/f['file'])==f['sha256']==row['sha256'],'actual compile source')
 for recipe in get(T/'COMPOSITION.json'):
  composition(recipe,(T/'fixture'/recipe['target']).read_bytes(),repo)
 if repo is not None:
  for row in b['sources']:
   f=repo/row['path'];raw=f.read_bytes()
   need(len(raw)==row['bytes'] and hashlib.sha256(raw).hexdigest()==row['sha256'],'fixed whole source '+row['path'])
   need(hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==row['git_blob'],'fixed blob')
 rel=get(T/'SOURCE-RELATION.json');head=rel['tested_ref'];paths={x['path']for x in b['sources']}
 for step in rel['publication_chain']:
  need(step['parent']==head and not paths.intersection(step['changed_paths']),'source relation')
  need(len(step['changed_paths'])==step['changed_files'],'change inventory')
  head=step['commit']
 need(head==rel['compared_ref']=='80cbb1f5f4d79bb29203e0c0b8a7c24015ae287d','comparison head')
 need(rel['all_bound_sources_unchanged'] and not rel['new_head_full_graph_tested'],'relation scope')
 expected=get(T/'EXPECTED.json')['stdout_lines']
 need((T/'logs/checks.stdout.log').read_text().splitlines()==expected,'exact actual output')
 need(len(expected)==17 and sum(x.startswith('PASS ')for x in expected)==16,'DTO gate distinct from15 behavior')
 need((T/'logs/checks.stderr.log').read_bytes()==b'','runtime stderr')
 logs=r['logs']
 for rc in receipt['commands']:
  for stream in ['stdout','stderr']:
   name=rc['name']+'.'+stream+'.log';meta=logs[name]
   f=T/'logs'/name
   need(sha(f)==meta['sha256'] and f.stat().st_size==meta['bytes'],'projected log')
   need(rc[stream+'_sha256']==meta['raw_sha256'] and rc[stream+'_bytes']==meta['raw_bytes'],'original log identity')
 joined=(T/'logs/compile.stdout.log').read_text()+(T/'logs/compile.stderr.log').read_text()
 counts={k:len(re.findall(r'\b'+k+r'\s+[A-Z]{2,}\d+\s*:',joined))for k in ['info','warning','error']}
 need(counts==r['diagnostic_counts'],'diagnostic body/count')
 need(calls['exec']['result']['session_id']==73027 and len(calls['polls'])==1,'original session')
 poll=calls['polls'][0]
 need(poll['arguments']['session_id']==73027 and poll['result']['exit_code']==0,'original terminal')
 terminal=json.loads(poll['result']['output'])
 need(terminal['status']=='PASSED' and terminal['sha256']==r['raw_files']['MANAGED-RECEIPT.json'] and terminal['seconds']==r['seconds'],'terminal/receipt')
 need(calls['exec']['arguments']['cmd'].endswith(r['raw_files']['PLAN.json']),'original requested plan')
 need(r['portable']['status']=='PREPARED_NOT_RUN' and r['portable']['pins']==374 and not r['portable']['original_window'],'portable distinction')
 negatives=0
 if models:
  for kind in ['status','reap','deadline','counts','warnings','old_failure']:
   a,q,c,d=copy.deepcopy((r,p,receipt,r['dependency_history']))
   if kind=='status':c['status']='FAILED'
   elif kind=='reap':c['commands'][0]['process_group_closed']=False
   elif kind=='deadline':c['seconds']=a['seconds']=91
   elif kind=='counts':a['dto_checks']=17
   elif kind=='warnings':a['diagnostic_counts']['warning']=0
   else:d['whole_status']='PASSED'
   try:evidence(a,q,c,d)
   except AssertionError:negatives+=1
   else:raise AssertionError('negative not rejected '+kind)
  recipe=get(T/'COMPOSITION.json')[0];raw=bytearray((T/'fixture'/recipe['target']).read_bytes());raw[len(recipe['prefix'])]^=1
  try:composition(recipe,bytes(raw))
  except AssertionError:negatives+=1
  else:raise AssertionError('source mutation not rejected')
 return dict(status='RECORDED_CONTROLLED_EVIDENCE_VERIFIED',production_changes=0,groups=3,behavior_assertions=15,dto_checks=18,
  warning_count=11,historical_pins=411,portable_pins=374,portable_status='PREPARED_NOT_RUN',
  repository_source_verified=repo is not None,source_bindings=len(b['sources']),negative_models=negatives)
if __name__=='__main__':
 a=argparse.ArgumentParser();a.add_argument('--repo',type=Path);a.add_argument('--models',action='store_true');x=a.parse_args()
 print(json.dumps(check(x.repo.resolve()if x.repo else None,x.models),sort_keys=True))
