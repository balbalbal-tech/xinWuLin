"""Read-only evidence/archive consumer. Optional --repo verifies exact published sources."""
from pathlib import Path
import json,hashlib,argparse,re,copy
T=Path(__file__).resolve().parent
get=lambda n:json.loads((T/n).read_text())
h=lambda b:hashlib.sha256(b).hexdigest()
blob=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def extract(text,start):
 a=text.index(start);i=text.index('{',a);depth=0
 for j in range(i,len(text)):
  depth+=(text[j]=='{')-(text[j]=='}')
  if depth==0:return text[a:j+1]
 raise AssertionError('unclosed method')
def record_gate(r,receipt,plan):
 assert r['status']=='CONTROLLED_3_GROUPS_15_PASS'and r['production_changes']==0
 assert (r['groups'],r['assertions'],r['original_pins'])==(3,15,383)
 assert r['diagnostics']==dict(warning=1,error=0,info=0)
 assert r['snapshot_pending_owner_serialized']is False
 assert not any(r[k]for k in ['native','real_reconnect','real_authentication','network','full_current_Client_compiled'])
 assert r['portable']['execution']=='NOT_RUN'
 assert r['dependency_history']['whole_status']=='FAILED'and r['dependency_history']['stages']==[0,0,0,-6]
 assert receipt['status']=='PASSED'and receipt['protected_inputs_unchanged']is True
 assert receipt['plan_sha256']==r['raw_files']['PLAN.json']and receipt['runner_sha256']==r['runner_sha256']
 assert receipt['seconds']==r['seconds']and 0<receipt['seconds']<=90
 assert len(receipt['commands'])==len(plan['commands'])==2
 assert receipt['outputs']==r['outputs']
 for c,p in zip(receipt['commands'],plan['commands']):
  assert c['name']==p['name']and c['argv']==p['argv']and c['exit_code']==0
  assert c['termination_reason']is None and c['process_group_closed']is True and 0<=c['seconds']<=p['timeout_seconds']
def check(repo=None,models=False):
 r=get('RECORDED.json');b=get('SOURCE-BINDINGS.json');e=get('EXPECTED.json')
 for n,m in r['documents'].items():
  raw=(T/n).read_bytes();assert(len(raw),h(raw))==(m['bytes'],m['sha256']),n
 assert set(r['documents'])=={p.relative_to(T).as_posix()for p in T.rglob('*')if p.is_file()}-{'RECORDED.json'}
 assert h((T/'minimal_managed_v3.py').read_bytes())==r['runner_sha256']=='25177f4a3c9f38583732d2acb28dd7eec0fb6772e6dfe6c4220624e9ce59dad8'
 pins={x['path']:x for x in get('INPUTS.json')};assert len(pins)==383
 assert len(b['compile_files'])==9
 for x in b['compile_files']:
  assert(x['bytes'],x['sha256'])==(pins[x['historical_path']]['bytes'],pins[x['historical_path']]['sha256'])
  if 'file'in x:
   raw=(T/x['file']).read_bytes();assert(len(raw),h(raw))==(x['bytes'],x['sha256'])
  if repo is not None and 'repo_path'in x:
   raw=(repo/x['repo_path']).read_bytes();assert(len(raw),h(raw),blob(raw))==(x['bytes'],x['sha256'],x['git_blob'])
 assembled=(T/'fixture/SourceMembers.cs').read_text();dispatcher=(T/'fixture/ActionDispatcher.cs').read_text()
 for piece in b['assembled_members']:assert assembled.count(piece['text'])==1
 action=extract(dispatcher,'    private void HandleAction(')
 assert(len(action.encode()),h(action.encode()))==(b['handle_action']['bytes'],b['handle_action']['sha256'])
 assert dispatcher=='using Jianxia2.Shared;\nnamespace Jianxia2.Client.Business;\npublic partial class BusinessMain\n{\n'+action+'\n}\n'
 if repo is not None:
  for x in b['assembly_origins']:
   raw=(repo/x['path']).read_bytes();assert(len(raw),h(raw),blob(raw))==(x['bytes'],x['sha256'],x['git_blob'])
  main=(repo/'client/Business/BusinessMain.cs').read_text()
  assert extract(main,'    private void HandleAction(')==action
  for x in b['assembled_members']:assert(repo/x['path']).read_text().count(x['text'])==1
 rel=get('CURRENT-SOURCE-RELATION.json');prior=b['fixed_method_base']
 for link in rel['links']:
  assert link['parent']==prior;prior=link['commit']
 assert prior==rel['current_ref']=='3690137f3046217743f41dee036fbed4881bd692'
 watched={x['repo_path']for x in b['compile_files']if'repo_path'in x}|{x['path']for x in b['assembly_origins']}
 relevant=[x for link in rel['links']for x in link['production_changes']if x['path']in watched]
 assert len(relevant)==1 and relevant[0]['path']=='client/Business/BusinessMain.CombatTestSkillSync.cs'
 assert relevant[0]['after']=='2c3cdf950fbb7196be8a06791dd36c4334484cee'
 assert rel['full_current_Client_compiled']is False
 plan=get('PLAN.json');receipt=get('RECEIPT.json');record_gate(r,receipt,plan)
 assert [x['timeout_seconds']for x in plan['commands']]==[30,15]and plan['whole_timeout_seconds']==90
 assert plan['environment']['DOTNET_GCHeapHardLimit']=='10000000'
 assert plan['historical_input_pins']==383
 refs=sorted(x for x in pins if x.startswith('@SDK@/packs/')and x.endswith('.dll'));assert len(refs)==163
 ss=['@SOURCE@/'+x for x in e['sources']]
 lines=['-nologo','-nostdlib+','-langversion:12.0','-nullable:enable','-deterministic+','-debug:portable','-optimize-','-target:exe','-out:"@WINDOW@/checks.dll"','-pdb:"@WINDOW@/checks.pdb"']
 lines+=['-r:"'+x+'"'for x in refs]+['-r:"@WINDOW@/Jianxia2.Shared.dll"']+['-embed:"'+x+'"'for x in ss]+['"'+x+'"'for x in ss]
 assert(T/'checks.rsp').read_text()=='\n'.join(lines)+'\n'
 assert h((T/'fixture.runtimeconfig.json').read_bytes())=='ef12e78685ddf1834ed7949bbaae1aa908165e247ae02464afab667fcf02ce60'
 assert plan['commands'][0]['argv']==['@SDK@/dotnet','@SDK@/sdk/8.0.428/Roslyn/bincore/csc.dll','-noconfig','@@WINDOW@/checks.rsp']
 assert plan['commands'][1]['argv']==['@SDK@/dotnet','@WINDOW@/checks.dll']
 assert receipt['commands'][0]['executed_input_sha256']==pins[plan['commands'][0]['argv'][1]]['sha256']
 calls=get('CALLS.json');assert calls['raw_sha256']==r['raw_files']['ACTUAL-TOOL-CALLS.json']
 assert calls['projection']=='path-token projection; execution-policy fields omitted; NOT byte-identical raw calls'
 cs=calls['calls'];assert cs['exec']['result']['session_id']==47364
 assert cs['polls'][-1]['arguments']['session_id']==47364 and cs['polls'][-1]['result']['exit_code']==0
 term=json.loads(cs['polls'][-1]['result']['output'])
 assert term['status']=='PASSED'and term['sha256']==r['raw_files']['MANAGED-RECEIPT.json']and term['seconds']==receipt['seconds']
 assert cs['exec']['arguments']['cmd'].endswith(r['raw_files']['PLAN.json'])
 for c in receipt['commands']:
  for stream in ['stdout','stderr']:
   name=c['name']+'.'+stream+'.log';m=r['logs'][name];raw=(T/'logs'/name).read_bytes()
   assert(len(raw),h(raw))==(m['bytes'],m['sha256'])
   assert(c[stream+'_bytes'],c[stream+'_sha256'])==(m['raw_bytes'],m['raw_sha256'])
 text=(T/'logs/compile.stdout.log').read_text()+'\n'+(T/'logs/compile.stderr.log').read_text()
 diagnostics={k:len(re.findall(r'\b'+k+r'\s+[A-Z]+\d+\b',text,re.I))for k in ['warning','error','info']}
 assert diagnostics==r['diagnostics']and 'warning CS0649:'in text and '_skillSyncNonzeroPages'in text
 assert(T/'logs/checks.stderr.log').read_bytes()==b''
 footer='RESULT '+json.dumps(dict(status='PASS',groups=3,checks=15),separators=(',',':'))
 assert(T/'logs/checks.stdout.log').read_text().splitlines()==['PASS '+x for x in e['labels']]+[footer]
 assert receipt['commands'][1]['executed_input_sha256']==receipt['outputs'][0]['sha256']
 assert len(e['sources'])==9 and len(e['labels'])==15
 program=(T/'fixture/Program.cs').read_text()
 assert 'if(groups!=3||checks!=15)'in program
 assert all(program.count('"'+x+'"')==1 for x in e['labels'])
 if r['portable']['status']=='PREPARED_NOT_RUN':
  p=r['portable']['result'];assert p['status']=='PREPARED_NOT_RUN'and p['original_window']is False
  assert p['inputs']==368 and p['original_pins']==383 and p['execution']=='NOT_RUN'
 else:assert r['portable']['status']=='NOT_YET_PREPARED'
 neg=0
 if models:
  for name in ['status','closed','count','warning','native','owner','portable','oom']:
   rr,rc,pp=copy.deepcopy((r,receipt,plan))
   if name=='status':rc['status']='FAILED'
   elif name=='closed':rc['commands'][0]['process_group_closed']=False
   elif name=='count':rr['assertions']=14
   elif name=='warning':rr['diagnostics']['warning']=0
   elif name=='native':rr['native']=True
   elif name=='owner':rr['snapshot_pending_owner_serialized']=True
   elif name=='portable':rr['portable']['execution']='PASSED'
   else:rr['dependency_history']['whole_status']='PASSED'
   try:record_gate(rr,rc,pp)
   except AssertionError:neg+=1
   else:raise AssertionError('mutant accepted')
 return dict(status='RECORDED_FIXTURE_VERIFIED',groups=3,assertions=15,warning=1,errors=0,negative_models=neg,live_repo_checked=repo is not None,portable_execution='NOT_RUN',native=False,snapshot_pending_owner_serialized=False)
if __name__=='__main__':
 a=argparse.ArgumentParser();a.add_argument('--repo',type=Path);a.add_argument('--models',action='store_true');x=a.parse_args()
 print(json.dumps(check(x.repo,x.models),sort_keys=True))
