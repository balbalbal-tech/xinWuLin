#!/usr/bin/env python3
"""Independent normal-entry checks. Runs actual Program and unmodified production Godot DLLs.
No save/token/account data is logged; TCP observation is an explicit allowlist.
"""
import argparse,hashlib,json,os,pathlib,re,resource,shutil,signal,socket,struct,subprocess,threading,time
SOURCE_DIR=pathlib.Path(__file__).resolve().parent
P=pathlib.Path(os.environ['ENTRY_WORK']).resolve()
SRC=pathlib.Path(os.environ['FINAL_SOURCE_ROOT']).resolve()
DOTNET=pathlib.Path(os.environ.get('DOTNET',shutil.which('dotnet') or '')).resolve()
SDK=DOTNET.parent
GODOT=pathlib.Path(os.environ['GODOT']).resolve()
MAPS=pathlib.Path(os.environ['MAPS']).resolve()
E=P/'evidence'; H=P/'home'
E.mkdir(parents=True,exist_ok=True)
for part in ['cache','data','config']:(H/part).mkdir(parents=True,exist_ok=True)
ENV=dict(os.environ,HOME=str(H),XDG_CACHE_HOME=str(H/'cache'),XDG_DATA_HOME=str(H/'data'),XDG_CONFIG_HOME=str(H/'config'),DOTNET_ROOT=str(SDK),DOTNET_PROCESSOR_COUNT='2',DOTNET_CLI_HOME=str(H),DOTNET_CLI_TELEMETRY_OPTOUT='1',LD_LIBRARY_PATH=os.environ['NATIVE_LUA_DIR']+(':'+os.environ['LD_LIBRARY_PATH'] if os.environ.get('LD_LIBRARY_PATH') else ''))
RESULTS=[]
def sha(f):return hashlib.sha256(pathlib.Path(f).read_bytes()).hexdigest()
def no_core():resource.setrlimit(resource.RLIMIT_CORE,(0,0))
def run(cmd,label,env=None,timeout=45):
 for suffix in ['.log','.command.json']:
  prior=E/(label+suffix)
  if prior.exists():
   archive=E/'attempts';archive.mkdir(exist_ok=True);n=1
   while (archive/(label+'.'+str(n)+suffix)).exists():n+=1
   shutil.copy2(prior,archive/(label+'.'+str(n)+suffix))
 p=subprocess.run(list(map(str,cmd)),cwd=P,env=env or ENV,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,timeout=timeout,preexec_fn=no_core)
 (E/(label+'.log')).write_text(p.stdout); (E/(label+'.command.json')).write_text(json.dumps({'command':list(map(str,cmd)),'exitCode':p.returncode},indent=2)+'\n'); return p

def record(label,ok,**data):
 r=dict(case=label,passed=bool(ok),**data);RESULTS.append(r);(E/'RESULTS.json').write_text(json.dumps(RESULTS,indent=2)+'\n');print(('PASS ' if ok else 'FAIL ')+label,flush=True)
 if not ok:raise RuntimeError('check_failed_'+label)
def port():
 with socket.socket() as s:s.bind(('127.0.0.1',0));return s.getsockname()[1]
def snapshot(d):return {str(f.relative_to(d)):sha(f) for f in sorted(d.rglob('*')) if f.is_file()}
def host_args(save,listen_port):return ['--mobile-bootstrap-profile','new-mobile-two-player-equipment-crossmap-v1','--mobile-bootstrap-projection',str(SRC/'docs/mobile-bootstrap-godot/godot-static-projection.json'),'--business-data',str(SRC/'server-business/ModernLua/data/npc-learning'),'--maps',str(MAPS),'--data-dir',str(save),'--adventure-navigation',str(SRC/'server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz'),'--mobile-navigation',str(SRC/'client/assets/maps/10008_quanzhoufuxi/navigation.json.gz'),'--mobile-bounded-portal-lifetime','true','--mobile-multicorner-path','true','--mobile-blade-root-endurance','true','--port',str(listen_port)]
CLIENT_ARGS=['--business-world-profile','mobile-decompressed-bootstrap-v1','--mobile-repeated-v1','--mobile-ordinary-creature-v1','--mobile-equipment-crossmap-v1','--mobile-multicorner-path','true','--mobile-blade-root-endurance','true']
SAFE_KEYS=['success','configuredEquipmentSha256','configuredCombatSha256','playerRootCatalogVersion','bladeRootEndurance','rootMedicineMaxVersion','rootMedicineSelectedVersion']
class Wire:
 def __init__(self,upstream=None):
  self.upstream=upstream;self.server=socket.socket();self.server.bind(('127.0.0.1',0));self.server.listen();self.port=self.server.getsockname()[1];self.rows=[];self.clients=[];self.stop=False
  self.thread=threading.Thread(target=self.accept,daemon=True);self.thread.start()
 def accept(self):
  try:
   a,_=self.server.accept();self.clients.append(a)
   if self.upstream:
    b=socket.create_connection(('127.0.0.1',self.upstream),timeout=5);b.settimeout(None);self.clients.append(b)
    threading.Thread(target=self.pipe,args=(b,a,'S'),daemon=True).start();self.pipe(a,b,'C')
   else:self.pipe(a,None,'C')
  except OSError:pass
 def readn(self,s,n):
  d=b''
  while len(d)<n:
   x=s.recv(n-len(d))
   if not x:raise EOFError()
   d+=x
  return d
 def pipe(self,a,b,direction):
  try:
   while not self.stop:
    h=self.readn(a,4);size,op=struct.unpack('<HH',h);body=self.readn(a,size-4)
    if op in [1000,1001,1002,1003]:
     v=json.loads(body);safe={k:v[k] for k in SAFE_KEYS if k in v};offer=v.get('configuredSourceOffer')
     if offer is not None:safe['configuredSourceOffer']={'version':offer['version'],'sha256':offer['sha256'],'bindingCount':len(offer['bindings']),'sourceSha256s':sorted(set(x['binding']['sourceSha256'] for x in offer['bindings']))}
     self.rows.append({'direction':direction,'opcode':op,'safe':safe})
    if b is not None:b.sendall(h+body)
  except (OSError,EOFError):pass
 def close(self):
  self.stop=True;self.server.close()
  for c in self.clients:
   try:c.shutdown(socket.SHUT_RDWR)
   except OSError:pass
   c.close()
def listening_for_port(port):
 out=[]
 for table in ['tcp','tcp6']:
  for row in pathlib.Path('/proc/net',table).read_text().splitlines()[1:]:
   parts=row.split()
   if parts[3]=='0A' and int(parts[1].rsplit(':',1)[1],16)==port:out.append({'family':table,'localHex':parts[1]})
 return out

def fixture_phase(opts,identities):
 host=P/'host';client=P/'client';dest=client/'.godot/mono/temp/bin/Debug';flag='--configured-equipment-combat-admission'
 # Fresh clone of stopped, normally created current46/world56 fixture. Allowlist sets unchanged.
 fixture=pathlib.Path(opts.fixture_run);saves=list(fixture.glob('configured-equipment-combat-*'))
 if len(saves)!=1:raise RuntimeError('fixture_save_ambiguous')
 save=P/'configured-equipment-combat-normal-program';shutil.copytree(saves[0],save)
 admission=save/'NEW-admission.json';original=json.loads(admission.read_text());clone=dict(original);clone['SaveDirectory']=str(save);admission.write_text(json.dumps(clone));os.chmod(admission,0o600)
 if {k:v for k,v in original.items() if k!='SaveDirectory'}!={k:v for k,v in clone.items() if k!='SaveDirectory'}:raise RuntimeError('authorization_changed')
 hp=port();cmd=[DOTNET,host/'Jianxia2.BusinessHost.dll',*host_args(save,hp),flag,admission];log=E/'program-valid-admission.log'
 with log.open('w') as f:
  process=subprocess.Popen(list(map(str,cmd)),cwd=P,env=ENV,stdout=f,stderr=subprocess.STDOUT,preexec_fn=no_core)
  try:
   deadline=time.monotonic()+35
   while time.monotonic()<deadline:
    if process.poll() is not None:raise RuntimeError('actual_program_failed_before_listen')
    if f'business-ui listening 127.0.0.1:{hp}' in log.read_text():break
    time.sleep(.05)
   listeners=listening_for_port(hp);record('program-valid-loopback-listener',any(x['localHex']==f'0100007F:{hp:04X}' for x in listeners) and all(x['localHex'].startswith('0100007F:') for x in listeners),listeners=listeners)
   for label,expected,extra in [('program-godot-auth-enabled',True,['--configured-equipment-combat','true']),('program-godot-auth-default-off',False,[])]:
    wire=Wire(hp);env=dict(ENV,LAUNCH_EXPECT_ENABLED=str(expected).lower(),LAUNCH_PRIVATE_LOGIN=str(fixture/'PRIVATE_LOGIN.json'),LAUNCH_REQUIRE_AUTH='true')
    try:r=run([GODOT,'--headless','--path',client,'res://NormalLaunchProbe.tscn','--',*CLIENT_ARGS,'--business-port',str(wire.port),*extra],label,env=env,timeout=40)
    finally:wire.close()
    (E/(label+'-wire.json')).write_text(json.dumps(wire.rows,indent=2)+'\n')
    sent=[x['safe'] for x in wire.rows if x['direction']=='C' and x['opcode']==1001];received=[x['safe'] for x in wire.rows if x['direction']=='S' and x['opcode']==1002]
    ok=len(sent)==1 and len(received)==1 and received[0].get('success') and bool(sent[0].get('configuredCombatSha256'))==expected and bool(received[0].get('configuredCombatSha256'))==expected and received[0].get('playerRootCatalogVersion')==46
    if expected:ok=ok and received[0]['configuredCombatSha256']==sent[0]['configuredCombatSha256'] and received[0].get('configuredSourceOffer',{}).get('bindingCount',0)>0 and received[0]['configuredSourceOffer']['sourceSha256s']==sorted(clone['AllowedSources'])
    record(label,r.returncode==0 and 'NORMAL_GODOT_ENTRY_PASS' in r.stdout and 'ERROR:' not in r.stdout and 'ORIGINAL_ROLE_PREVIEW_FAILED' not in r.stdout and ok,exitCode=r.returncode,wire=wire.rows,observer=[x for x in r.stdout.splitlines() if x.startswith('NORMAL_GODOT_ENTRY_PASS')])
  finally:
   process.send_signal(signal.SIGINT)
   try:process.wait(timeout=10)
   except subprocess.TimeoutExpired:process.terminate();process.wait(timeout=10)
  record('program-graceful-stop',process.returncode==0,exitCode=process.returncode)
 (E/'program-valid.command.json').write_text(json.dumps({'command':list(map(str,cmd)),'exitCode':process.returncode},indent=2)+'\n')
 # The real Program default remains off when the admission option is omitted.
 hp=port();cmd=[DOTNET,host/'Jianxia2.BusinessHost.dll',*host_args(save,hp)];log=E/'program-default-off.log'
 with log.open('w') as f:
  process=subprocess.Popen(list(map(str,cmd)),cwd=P,env=ENV,stdout=f,stderr=subprocess.STDOUT,preexec_fn=no_core)
  try:
   deadline=time.monotonic()+35
   while time.monotonic()<deadline:
    if process.poll() is not None:raise RuntimeError('actual_default_program_failed_before_listen')
    if f'business-ui listening 127.0.0.1:{hp}' in log.read_text():break
    time.sleep(.05)
   listeners=listening_for_port(hp);record('program-default-loopback-listener',any(x['localHex']==f'0100007F:{hp:04X}' for x in listeners) and all(x['localHex'].startswith('0100007F:') for x in listeners),listeners=listeners)
   for label,expected in [('program-no-admission-normal-auth',False),('program-no-admission-reject-optin',True)]:
    wire=Wire(hp);env=dict(ENV,LAUNCH_EXPECT_ENABLED=str(expected).lower(),LAUNCH_PRIVATE_LOGIN=str(fixture/'PRIVATE_LOGIN.json'),LAUNCH_REQUIRE_AUTH='true',LAUNCH_EXPECT_AUTH_FAILURE=str(expected).lower())
    extra=['--configured-equipment-combat','true'] if expected else []
    try:r=run([GODOT,'--headless','--path',client,'res://NormalLaunchProbe.tscn','--',*CLIENT_ARGS,'--business-port',str(wire.port),*extra],label,env=env,timeout=40)
    finally:wire.close()
    (E/(label+'-wire.json')).write_text(json.dumps(wire.rows,indent=2)+'\n')
    sent=[x['safe'] for x in wire.rows if x['direction']=='C' and x['opcode']==1001];received=[x['safe'] for x in wire.rows if x['direction']=='S' and x['opcode']==1002]
    ok=len(sent)==1 and len(received)==1 and bool(received[0].get('success'))!=expected and bool(sent[0].get('configuredCombatSha256'))==expected and not received[0].get('configuredCombatSha256') and not received[0].get('configuredSourceOffer')
    record(label,r.returncode==0 and 'NORMAL_GODOT_ENTRY_PASS' in r.stdout and 'ERROR:' not in r.stdout and 'ORIGINAL_ROLE_PREVIEW_FAILED' not in r.stdout and ok,exitCode=r.returncode,wire=wire.rows,observer=[x for x in r.stdout.splitlines() if x.startswith('NORMAL_GODOT_ENTRY_PASS')])
  finally:
   process.send_signal(signal.SIGINT)
   try:process.wait(timeout=10)
   except subprocess.TimeoutExpired:process.terminate();process.wait(timeout=10)
  record('program-default-graceful-stop',process.returncode==0,exitCode=process.returncode)
 (E/'program-default.command.json').write_text(json.dumps({'command':list(map(str,cmd)),'exitCode':process.returncode},indent=2)+'\n')
 record('production-binaries-unchanged',identities=={side:{f.name:sha(f) for f in path.iterdir() if f.suffix in ['.dll','.pdb'] and not f.name.startswith('NormalLaunchProbe.')} for side,path in [('host',host),('client',dest)]})
 print('FINALPASS normal actual Program and Godot Business entry; no GUI/exported EXE claim',flush=True)
def observer_phase(only=None):
 host=P/'host';client=P/'client'
 # Independent external observer assembly only. No production source/DLL changed.
 b=run([DOTNET,'build',P/'client-probe/NormalLaunchProbe.csproj','-p:BuildProjectReferences=false','-m:1','--nologo'],'observer-build',timeout=120)
 record('observer-build',b.returncode==0,exitCode=b.returncode)
 built=P/'client-probe/.godot/mono/temp/bin/Debug';dest=client/'.godot/mono/temp/bin/Debug'
 for f in built.iterdir():
  if f.name.startswith('NormalLaunchProbe.'):shutil.copy2(f,dest/f.name)
 for name in ['NormalLaunchProbe.cs','NormalLaunchProbe.tscn','BusinessExport.tscn']:shutil.copy2(P/'client-probe'/name,client/name)
 project=client/'project.godot';project.write_text(project.read_text().replace('project/assembly_name="Jianxia2.Client"','project/assembly_name="NormalLaunchProbe"'))
 (client/'NormalLaunchProbe.csproj').write_text((P/'client-probe/NormalLaunchProbe.csproj').read_text())
 cases=[('default-off',[],False,False,''),('cli-true',['--configured-equipment-combat','true'],True,False,''),('cli-false',['--configured-equipment-combat','false'],False,False,''),('export-true',[],True,True,''),('cli-false-over-export',['--configured-equipment-combat','false'],False,True,''),('invalid-boolean',['--configured-equipment-combat','TRUE'],False,False,'configured_combat_launch_boolean_required'),('duplicate-client-flag',['--configured-equipment-combat','true','--configured-equipment-combat','false'],False,False,'configured_combat_launch_duplicate_or_invalid_flag'),('missing-client-value',['--configured-equipment-combat'],False,False,'configured_combat_launch_value_required'),('unsupported-client-profile',['--configured-equipment-combat','true'],False,False,'configured_combat_launch_root_profile_required'),('export-unsupported-profile',[],False,True,'configured_combat_launch_root_profile_required')]
 cases.extend([
 ('missing-equipment-prerequisite',['--configured-equipment-combat','true'],False,False,'mobile_multicorner_path_profile_required'),
 ('missing-multicorner-prerequisite',['--configured-equipment-combat','true'],False,False,'mobile_blade_root_endurance_isolated_profile_required'),
 ('missing-repeated-prerequisite',['--configured-equipment-combat','true'],False,False,'mobile_equipment_crossmap_profile_conflict'),
 ('missing-ordinary-prerequisite',['--configured-equipment-combat','true'],False,False,'mobile_equipment_crossmap_profile_conflict')])
 for label,extra,expected,export,rejection in cases:
  if only and label not in only:continue
  wire=Wire();args=list(CLIENT_ARGS) if 'unsupported' not in label else ['--business-world-profile','legacy']
  if label=='missing-equipment-prerequisite':args.remove('--mobile-equipment-crossmap-v1')
  elif label=='missing-multicorner-prerequisite':at=args.index('--mobile-multicorner-path');del args[at:at+2]
  elif label=='missing-repeated-prerequisite':args.remove('--mobile-repeated-v1')
  elif label=='missing-ordinary-prerequisite':args.remove('--mobile-ordinary-creature-v1')
  env=dict(ENV,LAUNCH_EXPECT_ENABLED=str(expected).lower(),LAUNCH_EXPORT=str(export).lower(),LAUNCH_EXPECT_REJECT=rejection)
  try:r=run([GODOT,'--headless','--path',client,'res://NormalLaunchProbe.tscn','--',*args,'--business-port',str(wire.port),*extra],label,env=env,timeout=40)
  finally:wire.close()
  (E/(label+'-wire.json')).write_text(json.dumps(wire.rows,indent=2)+'\n')
  auth=[x for x in wire.rows if x['direction']=='C' and x['opcode']==1001]
  wire_ok=not auth if rejection else len(auth)==1 and bool(auth[0]['safe'].get('configuredCombatSha256'))==expected
  record(label,r.returncode==0 and 'NORMAL_GODOT_ENTRY_PASS' in r.stdout and 'ERROR:' not in r.stdout and wire_ok,exitCode=r.returncode,wire=wire.rows,observer=[x for x in r.stdout.splitlines() if x.startswith(('NORMAL_GODOT_ENTRY_PASS','ACTUAL_UI_AUTH_TRIGGER'))])
def main():
 a=argparse.ArgumentParser();a.add_argument('--host-sha',required=True);a.add_argument('--client-sha',required=True);a.add_argument('--shared-sha',required=True);a.add_argument('--fixture-deployment',default='');a.add_argument('--fixture-run',default='');opts=a.parse_args()
 host_src=SRC/'server-business/Online/bin/Debug/net8.0';client_src=SRC/'client/.godot/mono/temp/bin/Debug'
 for f,wanted in [(host_src/'Jianxia2.BusinessHost.dll',opts.host_sha),(client_src/'Jianxia2.Client.dll',opts.client_sha),(host_src/'Jianxia2.Shared.dll',opts.shared_sha),(client_src/'Jianxia2.Shared.dll',opts.shared_sha)]:
  if sha(f)!=wanted:raise RuntimeError('final_gate_mismatch_'+f.name)
 host=P/'host';client=P/'client'
 if not (P/'client-probe').exists():shutil.copytree(SOURCE_DIR/'observer-source',P/'client-probe')
 if host.exists() or client.exists():raise RuntimeError('fresh_deployment_required')
 shutil.copytree(opts.fixture_deployment or host_src,host);shutil.copytree(SRC/'client',client,ignore=shutil.ignore_patterns('obj'))
 if not opts.fixture_deployment:
  for f in client_src.iterdir():
   if f.suffix in ['.dll','.pdb'] and not (host/f.name).exists():shutil.copy2(f,host/f.name)
 # Full copied deployment is needed for the explicit NEW full-source registry and medicine config.
 for f,wanted in [(host/'Jianxia2.BusinessHost.dll',opts.host_sha),(host/'Jianxia2.Shared.dll',opts.shared_sha),(host/'Jianxia2.Client.dll',opts.client_sha)]:
  if sha(f)!=wanted:raise RuntimeError('fixture_gate_mismatch_'+f.name)
 for assets in ['fonts','ui','characters']:shutil.copytree(SRC/'client/assets'/assets,client/'assets'/assets,dirs_exist_ok=True)
 identities={side:{f.name:sha(f) for f in path.iterdir() if f.suffix in ['.dll','.pdb']} for side,path in [('host',host),('client',client/'.godot/mono/temp/bin/Debug')]}
 (E/'PRODUCTION_BINARIES.json').write_text(json.dumps(identities,indent=2)+'\n')
 h=run([DOTNET,host/'Jianxia2.BusinessHost.dll','--help'],'program-help')
 record('program-help',h.returncode==0 and '--configured-equipment-combat-admission ABSOLUTE_JSON' in h.stdout,exitCode=h.returncode)
 flag='--configured-equipment-combat-admission'
 for label,kind in [('invalid-json','json'),('unknown-json-field','unknown'),('relative-admission','relative'),('missing-admission','missing'),('duplicate-admission','duplicate'),('unsupported-server-profile','profile'),('import-with-admission','import')]:
  save=P/('configured-equipment-combat-reject-'+label);save.mkdir();approval=save/'admission.json';approval.write_text('{"unexpected":true}' if kind=='unknown' else '{}');before=snapshot(save);hp=port();args=host_args(save,hp)
  extra=[flag,str(approval)]
  if kind=='relative':extra=[flag,'relative.json']
  elif kind=='missing':extra=[flag]
  elif kind=='duplicate':extra+=[flag,str(approval)]
  elif kind=='profile':args=args[:-6]+args[-2:]
  elif kind=='import':extra+=['--import-characters','not-opened.json']
  log=E/(label+'.log');seen=[];cmd=list(map(str,[DOTNET,host/'Jianxia2.BusinessHost.dll',*args,*extra]))
  with log.open('w') as f:
   p=subprocess.Popen(cmd,cwd=P,env=ENV,stdout=f,stderr=subprocess.STDOUT,preexec_fn=no_core);deadline=time.monotonic()+20
   while p.poll() is None and time.monotonic()<deadline:seen+=listening_for_port(hp);time.sleep(.003)
   if p.poll() is None:p.kill()
   rc=p.wait()
  after=snapshot(save);text=log.read_text();(E/(label+'.command.json')).write_text(json.dumps({'command':cmd,'exitCode':rc},indent=2)+'\n')
  record(label,rc!=0 and before==after and not seen and 'listening' not in text,exitCode=rc,directoryUnchanged=before==after,listenersObserved=seen,errorLines=[x for x in text.splitlines() if x.startswith('Unhandled exception.')])
 # Plain actual Business scene, original project assembly, before adding any observer.
 smoke=run([GODOT,'--headless','--path',client,'--quit-after','15','res://Business/Business.tscn','--',*CLIENT_ARGS],'godot-original-scene',timeout=60)
 record('godot-original-scene',smoke.returncode==0 and 'ERROR:' not in smoke.stdout and 'SCRIPT ERROR:' not in smoke.stdout,exitCode=smoke.returncode)
 observer_phase()
 if not opts.fixture_run:
  print('EARLYPASS actual Program refusal and Godot configuration cases; valid fixture pending',flush=True);return
 fixture_phase(opts,identities)
if __name__=='__main__':main()
