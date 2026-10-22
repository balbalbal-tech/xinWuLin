#!/usr/bin/env python3
"""Batch263 actual Program and production Godot Business scene entrypoint evidence.
Production is never built here. --stage requires root-provided exact current binary hashes.
"""
import argparse,contextlib,datetime,hashlib,json,os,pathlib,resource,shutil,signal,socket,struct,subprocess,threading,time
P=pathlib.Path(__file__).resolve().parents[1]; W=P.parents[1]; SRC=W/'config263-cloud/integration'
SDK=W/'config257-cloud/tools/dotnet8'; DOTNET=SDK/'dotnet'
GODOT=W/'config257-cloud/tools/godot/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64'
E=P/'evidence'; H=P/'home'; E.mkdir(exist_ok=True)
for x in ['cache','data','config']:(H/x).mkdir(parents=True,exist_ok=True)
ENV=dict(os.environ,HOME=str(H),XDG_CACHE_HOME=str(H/'cache'),XDG_DATA_HOME=str(H/'data'),XDG_CONFIG_HOME=str(H/'config'),DOTNET_ROOT=str(SDK),DOTNET_PROCESSOR_COUNT='2',DOTNET_CLI_HOME=str(H),NUGET_PACKAGES=str(W/'config257-cloud/tools/nuget'),DOTNET_CLI_TELEMETRY_OPTOUT='1',LD_LIBRARY_PATH=str(W/'config257-cloud/tools/native-lua55'))
HOST=P/'host';CLIENT=P/'client';BIN=CLIENT/'.godot/mono/temp/bin/Debug'
RESULTS=[]
def now():return datetime.datetime.now(datetime.timezone.utc).isoformat()
def sha(f):return hashlib.sha256(pathlib.Path(f).read_bytes()).hexdigest()
def no_core():resource.setrlimit(resource.RLIMIT_CORE,(0,0))
def archive(label):
 for f in E.glob(label+'.*'):
  if f.is_file():
   d=E/'attempts';d.mkdir(exist_ok=True);shutil.move(f,d/(str(time.time_ns())+'-'+f.name))
def run(cmd,label,env=None,timeout=60):
 archive(label);start=now();cmd=list(map(str,cmd))
 try:
  p=subprocess.run(cmd,cwd=P,env=env or ENV,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,timeout=timeout,preexec_fn=no_core);code=p.returncode;out=p.stdout
 except subprocess.TimeoutExpired as ex:code=-999;out=ex.stdout or b'';out=out.decode(errors='replace') if isinstance(out,bytes) else out
 (E/(label+'.log')).write_text(out);(E/(label+'.command.json')).write_text(json.dumps(dict(command=cmd,exitCode=code,start=start,end=now()),indent=2)+'\n')
 return code,out
def record(label,ok,**data):
 row=dict(case=label,passed=bool(ok),at=now(),**data);RESULTS.append(row);(E/'RESULTS.json').write_text(json.dumps(RESULTS,ensure_ascii=False,indent=2)+'\n');print(('PASS ' if ok else 'FAIL ')+label,flush=True)
 return bool(ok)
def port():
 with socket.socket() as s:s.bind(('127.0.0.1',0));return s.getsockname()[1]
def snapshot(d):return {str(f.relative_to(d)):sha(f) for f in sorted(d.rglob('*')) if f.is_file()} if d.exists() else None
def listeners(p):
 return [{'family':table,'localHex':x[1]} for table in ['tcp','tcp6'] for line in pathlib.Path('/proc/net',table).read_text().splitlines()[1:] if (x:=line.split())[3]=='0A' and int(x[1].rsplit(':',1)[1],16)==p]
def host_args(save,p,mode='plain'):
 args=['--mobile-bootstrap-profile','new-mobile-two-player-equipment-crossmap-v1','--mobile-bootstrap-projection',str(SRC/'docs/mobile-bootstrap-godot/godot-static-projection.json'),'--business-data',str(SRC/'server-business/ModernLua/data/npc-learning'),'--maps',str(W/'config258-cloud/runtime-assets/maps_s.pak'),'--data-dir',str(save),'--adventure-navigation',str(SRC/'server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz'),'--mobile-navigation',str(SRC/'client/assets/maps/10008_quanzhoufuxi/navigation.json.gz'),'--mobile-bounded-portal-lifetime','true','--mobile-multicorner-path','true','--port',str(p)]
 if mode=='root':args+=['--mobile-blade-root-endurance','true']
 if mode=='task':args+=['--mobile-manual-level-up','true','--ordinary-growth-data',str(SRC/'server-business/ModernLua/data/mobile-growth/growth'),'--ordinary-growth-experience-data',str(SRC/'server-business/ModernLua/data/mobile-growth/experience'),'--mobile-starter-261','true','--starter-story-data',str(SRC/'server-business/Online/StarterStory/Resources')]
 return args
BASE=['--business-world-profile','mobile-decompressed-bootstrap-v1','--mobile-repeated-v1','--mobile-ordinary-creature-v1','--mobile-equipment-crossmap-v1','--mobile-multicorner-path','true']
def client_args(mode='plain'):
 return BASE+(['--mobile-blade-root-endurance','true'] if mode=='root' else ['--mobile-manual-level-up','true','--mobile-starter-261','true'] if mode=='task' else [])
SAFE_KEYS=['success','taskFlowVersion','taskFlowVersionAccepted','taskFlowCatalogIdentity','taskFlowExperienceDomain','taskFlowNpcRoles','taskItemPolicyIdentity','taskItemCapabilities','taskItemBindings','skillCostConfigurationSha256','configuredEquipmentSha256','configuredCombatSha256','playerRootCatalogVersion','bladeRootEndurance','bladeRootEnduranceAccepted','bladeRootEnduranceCamp','bladeRootEnduranceCampAccepted','rootMedicineMaxVersion','rootMedicineSelectedVersion','registeredSkillTargetsSha256','registeredTargetHealthDomain']
class Wire:
 def __init__(self,upstream=None):
  self.upstream=upstream;self.server=socket.socket();self.server.setsockopt(socket.SOL_SOCKET,socket.SO_REUSEADDR,1);self.server.bind(('127.0.0.1',0));self.server.listen();self.port=self.server.getsockname()[1];self.rows=[];self.clients=[];self.stop=False;self.accepted=0
  threading.Thread(target=self.accept,daemon=True).start()
 def accept(self):
  while not self.stop:
   try:
    a,_=self.server.accept();self.accepted+=1;session=self.accepted;self.clients.append(a)
    b=None
    if self.upstream:b=socket.create_connection(('127.0.0.1',self.upstream),timeout=5);b.settimeout(None);self.clients.append(b);threading.Thread(target=self.pipe,args=(b,a,'S',session),daemon=True).start()
    threading.Thread(target=self.pipe,args=(a,b,'C',session),daemon=True).start()
   except OSError:return
 def readn(self,s,n):
  out=b''
  while len(out)<n:
   x=s.recv(n-len(out))
   if not x:raise EOFError()
   out+=x
  return out
 def pipe(self,a,b,direction,session):
  try:
   while not self.stop:
    h=self.readn(a,4);size,op=struct.unpack('<HH',h);body=self.readn(a,size-4)
    if op in [1000,1001,1002,1003]:
     obj=json.loads(body);safe={k:obj[k] for k in SAFE_KEYS if k in obj};offer=obj.get('configuredSourceOffer')
     if offer is not None:safe['configuredSourceOffer']={'version':offer['version'],'sha256':offer['sha256'],'bindingCount':len(offer['bindings']),'sourceSha256s':sorted(set(x['binding']['sourceSha256'] for x in offer['bindings']))}
     self.rows.append(dict(session=session,direction=direction,opcode=op,safe=safe))
    if b is not None:b.sendall(h+body)
  except (OSError,EOFError,ValueError):pass
 def interrupt_active(self):
  for c in list(self.clients):
   with contextlib.suppress(OSError):c.shutdown(socket.SHUT_RDWR)
   with contextlib.suppress(OSError):c.close()
 def close(self):self.stop=True;self.server.close();self.interrupt_active()

def stage(expected):
 if HOST.exists() or CLIENT.exists():raise RuntimeError('fresh_deployment_required')
 hs=SRC/'server-business/Online/bin/Debug/net8.0';cs=SRC/'client/.godot/mono/temp/bin/Debug'
 for name,want in expected.items():
  origin=(cs if name.startswith('Jianxia2.Client') else hs)/name
  if sha(origin)!=want:raise RuntimeError('final_binary_gate_mismatch_'+name)
 shutil.copytree(hs,HOST);shutil.copytree(SRC/'client',CLIENT,ignore=shutil.ignore_patterns('obj'))
 for f in cs.iterdir():
  if f.suffix in ['.dll','.pdb'] and not (HOST/f.name).exists():shutil.copy2(f,HOST/f.name)
 restored=[];existing=W/'config262-cloud/launch-current/client/assets'
 for name in ['fonts','ui','characters']:
  for f in (existing/name).rglob('*'):
   if f.is_file() and not (CLIENT/'assets'/f.relative_to(existing)).exists():
    target=CLIENT/'assets'/f.relative_to(existing);target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(f,target);restored.append(dict(source=str(f),target=str(target.relative_to(CLIENT)),sha256=sha(f)))
 (E/'RESTORED_EXISTING_ASSETS.json').write_text(json.dumps(restored,indent=2)+'\n')
 identity={side:{str(f.relative_to(d)):sha(f) for f in d.rglob('*') if f.is_file() and f.suffix in ['.dll','.pdb']} for side,d in [('host',HOST),('client',BIN)]};(E/'PRODUCTION_BINARIES.json').write_text(json.dumps(identity,indent=2)+'\n')
 (E/'EXPECTED_FINAL.json').write_text(json.dumps(expected,indent=2)+'\n')
 # Build only the independent metadata inspector, with no production ProjectReference.
 code,out=run([DOTNET,'build',P/'identity-probe/IdentityProbe.csproj','--configfile',P/'client-probe/NuGet.Config','-p:BuildProjectReferences=false','-p:UseSharedCompilation=false','-p:NuGetAudit=false','--disable-build-servers','-m:1','--nologo'],'identity-build',timeout=90)
 if not record('identity-build',code==0,exitCode=code):return False
 code,out=run([DOTNET,P/'identity-probe/bin/Debug/net8.0/IdentityProbe.dll',HOST,BIN],'portable-pdb-identities')
 if not record('portable-pdb-identities',code==0,exitCode=code):return False
 code,out=run([GODOT,'--headless','--path',CLIENT,'--quit-after','20','res://Business/Business.tscn','--',*client_args()],'godot-original-scene',timeout=60)
 record('godot-original-scene',code==0 and 'ERROR:' not in out,exitCode=code)
 code,out=run([DOTNET,'build',P/'client-probe/NormalLaunchProbe.csproj','--configfile',P/'client-probe/NuGet.Config','-p:BuildProjectReferences=false','-p:UseSharedCompilation=false','-p:NuGetAudit=false','--disable-build-servers','-m:1','--nologo'],'observer-build',timeout=120)
 if not record('observer-build',code==0,exitCode=code):return False
 for f in (P/'client-probe/.godot/mono/temp/bin/Debug').iterdir():
  if f.name.startswith('NormalLaunchProbe.'):shutil.copy2(f,BIN/f.name)
 for name in ['NormalLaunchProbe.cs','NormalLaunchProbe.tscn','NormalLaunchProbe.csproj','BusinessExport.tscn']:shutil.copy2(P/'client-probe'/name,CLIENT/name)
 project=CLIENT/'project.godot';project.write_text(project.read_text().replace('project/assembly_name="Jianxia2.Client"','project/assembly_name="NormalLaunchProbe"'))
 return True

def host_refusal(label,extra,mode='plain',expected='',host=HOST,exists=False,unchanged=True):
 save=P/'saves'/('reject-'+label+('-sentinel' if exists else '-absent'));save.parent.mkdir(exist_ok=True)
 if save.exists():
  prior=P/'attempts';prior.mkdir(exist_ok=True);shutil.move(save,prior/(save.name+'-'+str(time.time_ns())))
 if exists:save.mkdir();(save/'untouched.txt').write_text('existing directory must not change')
 before=snapshot(save);hp=port();cmd=list(map(str,[DOTNET,host/'Jianxia2.BusinessHost.dll',*host_args(save,hp,mode),*extra]));archive(label);start=now();seen=[]
 with (E/(label+'.log')).open('w') as log:
  p=subprocess.Popen(cmd,cwd=P,env=ENV,stdout=log,stderr=subprocess.STDOUT,preexec_fn=no_core);deadline=time.monotonic()+30
  while p.poll() is None and time.monotonic()<deadline:seen+=listeners(hp);time.sleep(.003)
  if p.poll() is None:p.kill()
  code=p.wait()
 out=(E/(label+'.log')).read_text();after=snapshot(save);(E/(label+'.command.json')).write_text(json.dumps(dict(command=cmd,exitCode=code,start=start,end=now()),indent=2)+'\n')
 return record(label,code!=0 and not seen and (not unchanged or before==after) and 'listening' not in out and (not expected or expected in out),exitCode=code,directoryUnchanged=before==after,listenersObserved=seen,expectedError=expected)

def host_matrix():
 save=P/'saves/help-never-created';hp=port();code,out=run([DOTNET,HOST/'Jianxia2.BusinessHost.dll','--help','--data-dir',save,'--port',hp],'program-help')
 record('program-help',code==0 and 'schema3' in out and '--configured-equipment-combat-admission' in out and not save.exists() and not listeners(hp),exitCode=code)
 cases=[('version2',['--mobile-task-flow-version','2'],'mobile_task_flow_version'),('alias2',['--mobile-task-flow-v2'],'mobile_task_flow_option_unsupported'),('unknown-version',['--mobile-task-flow-version','4'],'mobile_task_flow_version'),('invalid-version',['--mobile-task-flow-version','true'],'mobile_task_flow_version'),('missing-version',['--mobile-task-flow-version'],'mobile_task_flow_version_missing'),('duplicate-version',['--mobile-task-flow-version','3','--mobile-task-flow-version','3'],'mobile_task_flow_duplicate_option')]
 for label,extra,error in cases:
  for sentinel in [False,True]:host_refusal('host-'+label+('-sentinel' if sentinel else ''),extra,expected=error,exists=sentinel)
 host_refusal('host-task-prerequisites',['--mobile-task-flow-version','3'],expected='mobile_task_v3_options_unsupported')
 host_refusal('host-task-combat',['--mobile-task-flow-version','3','--mobile-combat-practice','true'],'task','mobile_task_v3_profile_combination_unsupported')
 host_refusal('host-task-root',['--mobile-task-flow-version','3'],'root','mobile_task_v3_options_unsupported')

def godot_case(label,mode='plain',extra=None,rejection='',task=0,combat=False,registered=False,upstream=None,reconnect=False,client=CLIENT,login=None,register=True,authfail=False,export=False,medicine=2,custom_args=None):
 wire=Wire(upstream);env=dict(ENV,LAUNCH_EXPECT_TASK=str(task),LAUNCH_EXPECT_ENABLED=str(combat).lower(),LAUNCH_EXPECT_REGISTERED=str(registered).lower(),LAUNCH_EXPECT_REJECT=rejection,LAUNCH_REQUIRE_AUTH=str(upstream is not None).lower(),LAUNCH_RECONNECT=str(reconnect).lower(),LAUNCH_REGISTER=str(register).lower(),LAUNCH_EXPECT_AUTH_FAILURE=str(authfail).lower(),LAUNCH_EXPORT=str(export).lower())
 if login:env['LAUNCH_PRIVATE_LOGIN']=str(login)
 args=(custom_args if custom_args is not None else client_args(mode))+['--business-port',str(wire.port)]+(extra or []);cmd=list(map(str,[GODOT,'--headless','--path',client,'res://NormalLaunchProbe.tscn','--',*args]));archive(label);start=now();cut=False
 with (E/(label+'.log')).open('w') as log:
  p=subprocess.Popen(cmd,cwd=P,env=env,stdout=log,stderr=subprocess.STDOUT,preexec_fn=no_core);deadline=time.monotonic()+50
  try:
   while p.poll() is None and time.monotonic()<deadline:
    if reconnect and not cut and 'INITIAL_AUTH_READY' in (E/(label+'.log')).read_text():time.sleep(.2);wire.interrupt_active();cut=True
    time.sleep(.05)
   if p.poll() is None:p.kill()
   code=p.wait()
  finally:wire.close()
 out=(E/(label+'.log')).read_text();(E/(label+'.command.json')).write_text(json.dumps(dict(command=cmd,exitCode=code,start=start,end=now()),indent=2)+'\n');(E/(label+'-wire.json')).write_text(json.dumps(wire.rows,ensure_ascii=False,indent=2)+'\n')
 sent=[x for x in wire.rows if x['direction']=='C'];received=[x for x in wire.rows if x['direction']=='S' and x['opcode']==1002]
 unexpected_errors=[x for x in out.splitlines() if 'ERROR:' in x and not (rejection.startswith('skill_cost_configuration_unavailable:') and 'SKILL_COST_CONFIGURATION_FAILED' in x)]
 good=code==0 and 'NORMAL_GODOT_ENTRY_PASS' in out and not unexpected_errors and 'ORIGINAL_ROLE_PREVIEW_FAILED' not in out
 if rejection:good=good and wire.accepted==0 and not sent
 else:
  good=good and bool(sent) and all(x['safe'].get('taskFlowVersion',0)==task for x in sent)
  if upstream:
   good=good and bool(received) and all(bool(x['safe'].get('success'))!=authfail for x in received)
   if not authfail:
    good=good and all(x['safe'].get('taskFlowVersionAccepted',0)==task for x in received)
    if mode=='root':good=good and all(x['safe'].get('playerRootCatalogVersion')==46 and x['safe'].get('rootMedicineSelectedVersion')==medicine for x in received)
    if registered:good=good and all(x['safe'].get('registeredSkillTargetsSha256') and not x['safe'].get('bladeRootEnduranceCampAccepted') and x['safe'].get('registeredTargetHealthDomain',{}).get('maxHp')==144 for x in received)
  if reconnect:good=good and cut and len(received)==2 and [x['opcode'] for x in sent]==[1000 if register else 1001,1003] and received[0]['safe']==received[1]['safe']
 if not rejection and mode=='root':good=good and 'SKILL_COST_CONFIGURATION ' in out and out.index('SKILL_COST_CONFIGURATION ')<out.index('ACTUAL_UI_AUTH_TRIGGER ')
 record(label,good,exitCode=code,connections=wire.accepted,interrupted=cut,wire=wire.rows)
 return good

def client_matrix():
 for label,extra,reason in [('version2',['--mobile-task-flow-version','2'],'mobile_task_flow_version'),('alias2',['--mobile-task-flow-v2'],'mobile_task_flow_option_unsupported'),('unknown-version',['--mobile-task-flow-version','4'],'mobile_task_flow_version'),('missing-version',['--mobile-task-flow-version'],'mobile_task_flow_version_missing'),('duplicate-version',['--mobile-task-flow-version','3','--mobile-task-flow-version','0'],'mobile_task_flow_duplicate_option')]:godot_case('godot-'+label,extra=extra,rejection=reason)
 godot_case('godot-task-prerequisites',extra=['--mobile-task-flow-version','3'],rejection='mobile_task_v3_profile_combination_unsupported')
 godot_case('godot-task-combat',mode='task',extra=['--mobile-task-flow-version','3','--mobile-combat-practice','true'],rejection='mobile_task_v3_profile_combination_unsupported')
 godot_case('godot-task-root',mode='root',extra=['--mobile-task-flow-version','3'],rejection='mobile_blade_root_endurance_isolated_profile_required')
 godot_case('godot-task-absent-off');godot_case('godot-task-explicit-zero',extra=['--mobile-task-flow-version','0'])
 godot_case('godot-task3-factory',mode='task',extra=['--mobile-task-flow-version','3'],task=3)

def verify_binaries():
 wanted=json.loads((E/'PRODUCTION_BINARIES.json').read_text());got={side:{str(f.relative_to(d)):sha(f) for f in d.rglob('*') if f.is_file() and f.suffix in ['.dll','.pdb'] and not f.name.startswith('NormalLaunchProbe.')} for side,d in [('host',HOST),('client',BIN)]}
 return record('production-binaries-unchanged',wanted==got)

@contextlib.contextmanager
def actual_host(label,mode='plain',extra=None,host=HOST,save=None):
 if save is None:
  save=P/'saves'/label
  if save.exists():
   prior=P/'attempts';prior.mkdir(exist_ok=True);shutil.move(save,prior/(save.name+'-'+str(time.time_ns())))
 save.parent.mkdir(exist_ok=True);hp=port();cmd=list(map(str,[DOTNET,host/'Jianxia2.BusinessHost.dll',*host_args(save,hp,mode),*(extra or [])]));archive(label);start=now()
 with (E/(label+'.log')).open('w') as log:
  p=subprocess.Popen(cmd,cwd=P,env=ENV,stdout=log,stderr=subprocess.STDOUT,preexec_fn=no_core)
  try:
   deadline=time.monotonic()+40
   while p.poll() is None and time.monotonic()<deadline and f'business-ui listening 127.0.0.1:{hp}' not in (E/(label+'.log')).read_text():time.sleep(.05)
   seen=listeners(hp);ok=p.poll() is None and bool(seen) and all(x['localHex']==f'0100007F:{hp:04X}' for x in seen)
   record(label+'-loopback-listen',ok,listeners=seen)
   if not ok:raise RuntimeError('actual_program_start_failed:'+label)
   mappings=pathlib.Path(f'/proc/{p.pid}/maps').read_text();(E/(label+'-runtime-maps.txt')).write_text('\n'.join(x for x in mappings.splitlines() if str(host) in x)+'\n')
   yield hp
  finally:
   if p.poll() is None:p.send_signal(signal.SIGINT)
   try:p.wait(timeout=15)
   except subprocess.TimeoutExpired:p.kill();p.wait()
   (E/(label+'.command.json')).write_text(json.dumps(dict(command=cmd,exitCode=p.returncode,start=start,end=now()),indent=2)+'\n')
   record(label+'-graceful-stop',p.returncode==0,exitCode=p.returncode)

def live_matrix():
 for name,extra in [('absent',[]),('zero',['--mobile-task-flow-version','0'])]:
  with actual_host('program-task-'+name,extra=extra) as hp:godot_case('program-godot-task-'+name,extra=extra,upstream=hp)
 with actual_host('program-task3','task',['--mobile-task-flow-version','3','--mobile-task-experience-rules-version','2']) as hp:
  godot_case('program-godot-task3-initial-reconnect','task',['--mobile-task-flow-version','3'],task=3,upstream=hp,reconnect=True)
 with actual_host('program-root-original','root') as hp:
  godot_case('program-godot-root-original','root',upstream=hp,reconnect=True)
  godot_case('program-godot-root-no-admission-optin-rejected','root',['--configured-equipment-combat','true'],combat=True,upstream=hp,authfail=True)

def registered_matrix():
 for label,extra,reason in [('invalid',['--mobile-registered-skill-targets','TRUE'],'registered_targets_boolean'),('missing',['--mobile-registered-skill-targets'],'registered_targets_boolean_missing'),('duplicate',['--mobile-registered-skill-targets','true','--mobile-registered-skill-targets','false'],'registered_targets_duplicate_option'),('alias',['--mobile-registered-skill-targets-v1'],'registered_targets_option_unsupported')]:
  host_refusal('host-registered-'+label,extra,expected=reason)
  godot_case('godot-registered-'+label,extra=extra,rejection=reason)
 host_refusal('host-registered-wrong-profile',['--mobile-registered-skill-targets','true'],expected='registered_targets_isolated_endurance')
 host_refusal('host-registered-task',['--mobile-registered-skill-targets','true','--mobile-task-flow-version','3'],'task','registered_targets_isolated_endurance')
 godot_case('godot-registered-wrong-profile',extra=['--mobile-registered-skill-targets','true'],rejection='registered_targets_require_isolated_endurance')
 godot_case('godot-registered-task','task',['--mobile-registered-skill-targets','true','--mobile-task-flow-version','3'],task=3,rejection='registered_targets_require_isolated_endurance')
 godot_case('godot-registered-explicit-false','root',['--mobile-registered-skill-targets','false'])
 godot_case('godot-root-task-explicit-zero','root',['--mobile-task-flow-version','0'])
 godot_case('godot-registered-true-factory','root',['--mobile-registered-skill-targets','true'],registered=True)
 with actual_host('program-registered-targets','root',['--mobile-registered-skill-targets','true']) as hp:
  godot_case('program-godot-registered-targets-initial-reconnect','root',['--mobile-registered-skill-targets','true'],registered=True,upstream=hp,reconnect=True)
 with actual_host('program-registered-explicit-false','root',['--mobile-registered-skill-targets','false']) as hp:
  godot_case('program-godot-registered-explicit-false','root',['--mobile-registered-skill-targets','false'],upstream=hp)

def equipment_matrix():
 for label,extra,reason in [('invalid-bool',['--configured-equipment-combat','TRUE'],'configured_combat_launch_boolean_required'),('duplicate',['--configured-equipment-combat','true','--configured-equipment-combat','false'],'configured_combat_launch_duplicate_or_invalid_flag'),('missing',['--configured-equipment-combat'],'configured_combat_launch_value_required')]:godot_case('godot-equipment-'+label,'root',extra,rejection=reason)
 godot_case('godot-equipment-cli-true','root',['--configured-equipment-combat','true'],combat=True)
 godot_case('godot-equipment-cli-false','root',['--configured-equipment-combat','false'])
 godot_case('godot-equipment-export-true','root',combat=True,export=True)
 godot_case('godot-equipment-cli-false-over-export','root',['--configured-equipment-combat','false'],export=True)
 host_refusal('host-equipment-relative-admission',['--configured-equipment-combat-admission','relative.json'],'root','configured_combat_launch_isolated_root_profile_required')
 host_refusal('host-equipment-missing-admission',['--configured-equipment-combat-admission'],'root','missing_option_value:--configured-equipment-combat-admission')

def cost_matrix():
 variant=W/'config263-cloud/runtime-skill-config/deploy-variant-final/config'
 newhost=P/'host-cost-new';shutil.copytree(HOST,newhost)
 for name in ['runtime-skill-costs.json','runtime-skill-sources']:
  target=newhost/'config'/name
  if target.is_dir():shutil.rmtree(target)
  elif target.exists():target.unlink()
  origin=variant/name
  if origin.is_dir():shutil.copytree(origin,target)
  else:shutil.copy2(origin,target)
 newclient=P/'client-cost-new';shutil.copytree(CLIENT,newclient);shutil.copy2(newhost/'config/runtime-skill-costs.json',newclient/'config/runtime-skill-costs.json')
 baseline={f.name:sha(f) for f in HOST.iterdir() if f.suffix in ['.dll','.pdb']}
 record('cost-variant-identical-binaries',baseline=={f.name:sha(f) for f in newhost.iterdir() if f.suffix in ['.dll','.pdb']},originalConfigSha256=sha(HOST/'config/runtime-skill-costs.json'),newConfigSha256=sha(newhost/'config/runtime-skill-costs.json'))
 with actual_host('program-root-new','root',host=newhost) as hp:godot_case('program-godot-root-new','root',upstream=hp,reconnect=True,client=newclient)
 for mode in ['missing','corrupt']:
  host=P/('host-cost-'+mode);shutil.copytree(HOST,host);manifest=host/'config/runtime-skill-costs.json'
  if mode=='missing':manifest.unlink()
  else:manifest.write_text('{broken')
  host_refusal('host-cost-'+mode,[],'root',host=host,unchanged=False)
  client=P/('client-cost-'+mode);shutil.copytree(CLIENT,client);manifest=client/'config/runtime-skill-costs.json'
  if mode=='missing':manifest.unlink()
  else:manifest.write_text('{broken')
  godot_case('godot-cost-'+mode,'root',rejection='skill_cost_configuration_unavailable:',client=client)

def equipment_fixture(deployment,fixture,login,admission_path=None):
 fixture=pathlib.Path(fixture);deployment=pathlib.Path(deployment);login=pathlib.Path(login)
 baseline=json.loads((E/'EXPECTED_FINAL.json').read_text())
 for name,value in baseline.items():
  if sha(deployment/name)!=value:raise RuntimeError('fixture_binary_mismatch_'+name)
 host=P/'host-equipment-fixture';shutil.copytree(deployment,host)
 client=P/'client-equipment-fixture';shutil.copytree(CLIENT,client)
 shutil.move(client/'config',client/'config-shipping-before-fixture');shutil.copytree(deployment/'config',client/'config')
 record('fixture-current-binaries-and-costs',all(sha(client/'.godot/mono/temp/bin/Debug'/n)==h for n,h in baseline.items() if n.startswith(('Jianxia2.Client','Jianxia2.Shared'))) and snapshot(client/'config')==snapshot(host/'config'),costManifestSha256=sha(host/'config/runtime-skill-costs.json'),configuredSource='current263 composed fixture only')
 save=P/'saves/configured-equipment-combat-normal-program';shutil.copytree(fixture,save)
 admissions=[save/pathlib.Path(admission_path).relative_to(fixture)] if admission_path else [f for f in save.glob('*.json') if f.name.lower().endswith('admission.json')]
 if len(admissions)!=1:raise RuntimeError('fixture_admission_ambiguous')
 admission=admissions[0];originalSha=sha(admission);original=json.loads(admission.read_text());updated=dict(original);updated['SaveDirectory']=str(save);admission.write_text(json.dumps(updated));os.chmod(admission,0o600)
 if {k:v for k,v in original.items() if k!='SaveDirectory'}!={k:v for k,v in updated.items() if k!='SaveDirectory'}:raise RuntimeError('fixture_permission_changed')
 record('fixture-admission-isolated-clone',True,originalSha256=originalSha,cloneSha256=sha(admission),onlyChangedField='SaveDirectory',allowedAccountCount=len(original['AllowedAccounts']),allowedCharacterCount=len(original['AllowedCharacters']),allowedTemplateCount=len(original['AllowedTemplates']),allowedSourceSha256s=original.get('AllowedSources',[]))
 with actual_host('program-equipment-admitted','root',['--configured-equipment-combat-admission',str(admission)],host,save) as hp:
  godot_case('program-godot-equipment-enabled-reconnect','root',['--configured-equipment-combat','true'],combat=True,upstream=hp,reconnect=True,login=login,register=False,medicine=3,client=client)
  godot_case('program-godot-equipment-default-off','root',upstream=hp,login=login,register=False,medicine=3,client=client)
 with actual_host('program-equipment-no-admission','root',host=host,save=save) as hp:
  godot_case('program-godot-equipment-no-admission-off','root',upstream=hp,login=login,register=False,medicine=3,client=client)
  godot_case('program-godot-equipment-no-admission-reject','root',['--configured-equipment-combat','true'],combat=True,upstream=hp,login=login,register=False,authfail=True,medicine=3,client=client)

def main():
 global RESULTS
 p=argparse.ArgumentParser();p.add_argument('--stage',action='store_true');p.add_argument('--expected');p.add_argument('--host',action='store_true');p.add_argument('--client',action='store_true');p.add_argument('--live',action='store_true');p.add_argument('--cost',action='store_true');p.add_argument('--registered',action='store_true');p.add_argument('--equipment',action='store_true');p.add_argument('--fixture-deployment');p.add_argument('--fixture-save');p.add_argument('--fixture-login');p.add_argument('--fixture-admission');opts=p.parse_args()
 if (E/'RESULTS.json').exists():RESULTS=json.loads((E/'RESULTS.json').read_text())
 if opts.stage:
  if not opts.expected:raise RuntimeError('root_final_expected_hashes_required')
  if not stage(json.loads(pathlib.Path(opts.expected).read_text())):raise SystemExit(1)
 if opts.host:host_matrix()
 if opts.client:client_matrix()
 if opts.live:live_matrix()
 if opts.cost:cost_matrix()
 if opts.registered:registered_matrix()
 if opts.equipment:equipment_matrix()
 if opts.fixture_deployment:equipment_fixture(opts.fixture_deployment,opts.fixture_save,opts.fixture_login,opts.fixture_admission)
 if HOST.exists() and BIN.exists():verify_binaries()
if __name__=='__main__':main()
