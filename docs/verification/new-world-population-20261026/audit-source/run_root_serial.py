#!/usr/bin/env python3
"""Root-only real run. Default is read-only preflight; preparer never uses --execute."""
from pathlib import Path
import argparse,fcntl,hashlib,importlib.util,json,os,signal,subprocess,time,sys
H=Path(__file__).resolve().parent;R=H.parent;I=R/'experimental-road170-profile-integration-20261026';ENGINE=R/'godot-mono-smoke-20261026/engine/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64';DOTNET=R/'recovery-20261024/sdk/dotnet'
def read(p):return json.loads(p.read_text())
def sha(p):
 with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def preflight():
 p=read(H/'qa/plan.json');P=(R/p['projectPath']).resolve();P.relative_to(R);assert len(p['mapIds'])==31 and p['sourceZeroPopulationMaps']==[168,170];assert p['navigationUse']=='NEW-map168-map170-point-agent-isolated-test-v1'
 for pin in p['inputPins']:assert sha(R/pin['path'])==pin['sha256'],('input_changed',pin['path'])
 for path in p['expectedMissingKnownModelPaths']:assert path.startswith('res://') and not (P/path[6:]).exists(),('known_model_presence_changed_regenerate_plan',path)
 for m in p['maps'].values():
  d=P/'assets/maps'/m['resourceName'];assert sha(d/'map.json')==m['mapJsonSha256'] and sha(d/'ground.json.gz')==m['groundSha256'],'map_or_ground_changed'
 spec=importlib.util.spec_from_file_location('accepted170_preflight',R/'map170-runtime-acceptance-20261026/run_root_serial.py');module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module);base,_=module.preflight(True);assert base['status']=='READY'
 for configuration in ['Release','Debug']:
  assert sha(P/'.godot/mono/temp/bin'/configuration/'Jianxia2.Client.dll')==p['expectedClientDllSha256'];assert sha(P/'.godot/mono/temp/bin'/configuration/'Jianxia2.Shared.dll')==p['sharedDllSha256']
 helper=read(H/'position-plan-helper/results/input-pins.json')
 # The child helper's separate verifier is data-only and is invoked separately in pure checks.
 return dict(status='READY_FOR_ROOT_SERIAL_EXECUTION_NOT_RUN',mapCount=31,sourceEntities=p['entityCount'],roleCounts=p['roleCounts'],newGuideCount=31,planSha256=sha(H/'qa/plan.json'),project=str(P),baselineMainCommit=p['baselineMainCommit'],engineStarted=False,listenersStarted=False),p

def stop(p):
 if p is not None and p.poll() is None:
  os.killpg(p.pid,signal.SIGTERM)
  try:p.wait(timeout=4)
  except subprocess.TimeoutExpired:os.killpg(p.pid,signal.SIGKILL);p.wait()
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--execute',action='store_true');ap.add_argument('--batch',choices=[f'{i:02}' for i in range(1,7)],default='01');a=ap.parse_args();ready,plan=preflight();P=(R/plan['projectPath']).resolve()
 if not a.execute:print(json.dumps(ready,ensure_ascii=False,indent=2));return 0
 lock=open(H/'serial.lock','a');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 # Also honor the previous31-map acceptance lock; root must keep all9007/9008 runs serial.
 priorlock=open(R/'map170-runtime-acceptance-20261026/serial.lock','a');fcntl.flock(priorlock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 os.umask(0o077);run_id=time.strftime('%Y%m%dT%H%M%SZ',time.gmtime())+'-'+str(os.getpid())+'-batch'+a.batch;out=H/'runs'/run_id;out.mkdir(parents=True);save=out/'isolated-save';token=save/'new-configured-world.access-token';cfg=R/plan['sourceConfigPath'];pop=R/plan['populationPath'];host=I/'build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll'
 env={**os.environ,'DOTNET_ROOT':str(DOTNET.parent),'DOTNET_CLI_HOME':str(H/'dotnet-home'),'DOTNET_CLI_TELEMETRY_OPTOUT':'1','DOTNET_NOLOGO':'1','HOME':str(out/'home'),'XDG_CACHE_HOME':str(out/'cache'),'XDG_CONFIG_HOME':str(out/'config'),'XDG_DATA_HOME':str(out/'data'),'XDG_STATE_HOME':str(out/'state'),'JX_POPULATION_OUT':str(out),'JX_POPULATION_PLAN':str(H/'qa/plan.json'),'JX_POPULATION_BATCH':a.batch,'JX_POPULATION_RUN_ID':run_id}
 procs=[];logs=[];result=dict(status='RUNNING',batchId=a.batch,preflight=ready,engineMode='headless',gpuPixelsVerified=False,aiCombatVerified=False,questInteractionsVerified=False,tokenPersistedByObserver=False,oldSavesAccessed=False)
 def launch(cmd,name):
  f=(out/name).open('wb');logs.append(f);p=subprocess.Popen([str(v) for v in cmd],stdout=f,stderr=subprocess.STDOUT,env=env,start_new_session=True);procs.append(p);return p
 def clean_log(path):return not any(s.startswith(('ERROR:','SCRIPT ERROR:')) for s in path.read_text(errors='replace').splitlines())
 try:
  syntax=launch([ENGINE,'--headless','--path',P,'--check-only','--script',H/'qa/population_acceptance.gd'],'syntax-check.log');result['syntaxCheckExit']=syntax.wait(timeout=60);assert result['syntaxCheckExit']==0 and clean_log(out/'syntax-check.log'),'syntax_check'
  hp=launch([DOTNET,host,'--configured-world-profile','new-configured-world-v1','--configured-world-navigation',plan['navigationUse'],'--configured-world-config',cfg,'--configured-world-assets',P,'--configured-world-population',pop,'--data-dir',save,'--port','9007'],'host.log');until=time.monotonic()+60
  while not (token.exists() and 'listening' in (out/'host.log').read_text()):
   assert hp.poll() is None and time.monotonic()<until,'host_readiness';time.sleep(.1)
  proxy=launch([sys.executable,H/'observe_roster.py','--listen-port','9008','--server-port','9007','--out',out,'--plan',H/'qa/plan.json','--batch',a.batch],'observer.log');until=time.monotonic()+5
  while not (out/'wire-latest.json').exists():
   assert proxy.poll() is None and time.monotonic()<until,'observer_readiness';time.sleep(.05)
  ep=launch([ENGINE,'--headless','--max-fps','60','--path',P,H/'qa/population_acceptance.tscn','--','--configured-world-profile','new-configured-world-v1','--configured-world-navigation',plan['navigationUse'],'--configured-world-config',cfg,'--configured-world-population',pop,'--configured-world-token-file',token,'--port','9008'],'engine.log');result['engineExit']=ep.wait(timeout=plan['processTimeoutSeconds']);assert result['engineExit']==0 and clean_log(out/'engine.log'),'engine_exit_or_errors'
  audit=subprocess.run([sys.executable,str(H/'validate_run.py'),str(out)],capture_output=True,text=True,timeout=30);(out/'offline-audit.log').write_text(audit.stdout+audit.stderr);assert audit.returncode==0,'offline_population_audit'
  marker=read(save/'new-configured-world.profile.json');assert marker['catalogSha256']==plan['configSha256'],'fresh_save_identity';preflight();result.update(status='PASS',frozenInputsUnchanged=True)
 except BaseException as exc:result.update(status='FAIL',error=type(exc).__name__+':'+str(exc))
 finally:
  for p in reversed(procs):stop(p)
  for f in logs:f.close()
  result['allOwnedProcessesStopped']=all(p.poll() is not None for p in procs);(out/'process-result.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(str(out));print(json.dumps(result,ensure_ascii=False))
 return 0 if result['status']=='PASS' else 1
if __name__=='__main__':raise SystemExit(main())
