#!/usr/bin/env python3
"""Root-only quest1201 Godot run and real host restart. Unfrozen preparation never reports READY.
No package install, download, product edits, old saves, or game-code execution. Explicit --execute only.
"""
import argparse,fcntl,hashlib,json,os,signal,subprocess,time,sys
from pathlib import Path
from replay_guide_wire import replay
from replay_all31_wire import replay as replay_all31, compare_reopen as compare_all31_reopen
ROOT=Path(__file__).absolute().parent.parent;Q=ROOT/'new-world-all31-source-motion-runtime-qa-20261026';I=ROOT/'new-world-all31-source-motion-integrated-20261026';P=I/'build/client'
sys.path.insert(0,str(Q/'coverage-fixture/scripts'))
from verify import verify_all,verify_map,load_fixture
DOTNET=ROOT/'recovery-20261024/sdk/dotnet';ENGINE=ROOT/'godot-mono-smoke-20261026/engine/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64'
def read(p):return json.loads(Path(p).read_text())
def sha(p):
 p=Path(p).absolute();p.relative_to(ROOT);assert p.is_file() and not any(x.is_symlink() for x in (p,*p.parents)) and p.stat().st_size<512*1024*1024
 with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def preflight():
 pins=read(Q/'runtime-pins.json')
 if not pins.get('frozen'):return {'status':'PREPARED_UNFROZEN_NOT_RUNTIME_READY','engineStarted':False,'listenersStarted':False},{}
 assert sha(I/'manifest.json')==pins['integrationManifestSha256'];plan=read(Q/'qa/plan.json')
 hashes=dict(pins['frozenFiles'])
 for relative,digest in hashes.items():assert sha(ROOT/relative)==digest,('frozen_file_mismatch',relative)
 assert sha(P/'.godot/mono/temp/bin/Release/Jianxia2.Client.dll')==sha(P/'.godot/mono/temp/bin/Debug/Jianxia2.Client.dll')==pins['clientSha256'],'root_stage_debug_required'
 assert sha(P/'.godot/mono/temp/bin/Release/Jianxia2.Shared.dll')==pins['sharedSha256']
 assert sha(ENGINE)=='cabf9ac16c55f8ca662da62e1f5908d3c35f765e312be62f104097bd8f78b987'
 proof=read(I/'results/script-path-proof.json');assert proof['status']=='PASS' and proof['allLocal'] and proof['count']==len(proof['paths'])
 for path in proof['paths']:assert path.startswith('res://') and '..' not in Path(path[6:]).parts and (P/path[6:]).is_file()
 for ui_manifest in ('new-world-quest1201-ui-20261026/manifest.json','new-world-quest1201-dialogue-ui-20261026/manifest.json'):
  for asset in read(ROOT/ui_manifest)['existingAssetDependencies']:
   relative=asset['path'].removeprefix('res://').removeprefix('client/')
   assert sha(P/relative)==asset['sha256'],('required_source_ui_not_materialized',relative)
 assert not any(p.is_symlink() for p in (P/'assets').rglob('*'))
 return {'status':'READY_FROZEN_EXPLICIT','integrationManifestSha256':pins['integrationManifestSha256'],'clientSha256':pins['clientSha256'],'sharedSha256':pins['sharedSha256'],'serverSha256':pins['serverSha256'],'scriptPaths':len(proof['paths']),'engineStarted':False,'listenersStarted':False},hashes

def stop(p):
 if p and p.poll() is None:
  os.killpg(p.pid,signal.SIGTERM)
  try:p.wait(timeout=5)
  except subprocess.TimeoutExpired:os.killpg(p.pid,signal.SIGKILL);p.wait()
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--execute',action='store_true');ap.add_argument('--stage',choices=['full'],default='full');a=ap.parse_args();ready,hashes=preflight()
 if not a.execute:print(json.dumps(ready,indent=2));return 0
 assert ready['status']=='READY_FROZEN_EXPLICIT','not_frozen_do_not_run'
 lock=open(Q/'serial.lock','a');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB);os.umask(0o077)
 run=Q/'runs'/time.strftime('%Y%m%dT%H%M%SZ',time.gmtime());run.mkdir(parents=True);save=run/'isolated-all31-save';token=save/'all31combat.access-token';pins=read(Q/'runtime-pins.json');plan=read(Q/'qa/plan.json')
 host=I/'build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll';cfg=ROOT/pins['configPath'];source=ROOT/pins['sourcePath'];policy=ROOT/pins['policyPath'];population=ROOT/pins['populationPath']
 common=['--configured-world-profile','new-configured-world-v1','--configured-world-navigation',plan['navigationUse'],'--configured-world-config',cfg,'--configured-world-population',population,'--configured-world-npc-source',source,'--configured-world-quest-execution',plan['questMode'],'--configured-world-quest-policy',policy,'--configured-world-all31-combat',plan['combatMode'],'--configured-world-all31-registry',ROOT/pins['registryPath']]
 base={**os.environ,'DOTNET_ROOT':str(DOTNET.parent),'DOTNET_CLI_HOME':str(Q/'dotnet-home'),'DOTNET_CLI_TELEMETRY_OPTOUT':'1','JX_POINTER_PLAN':str(Q/'qa/plan.json'),'JX_ALL31_STAGE':a.stage};owned=[];logs=[];result={'status':'RUNNING','preflight':ready,'oldSavesAccessed':False,'productBytesModified':False,'phases':[],'hostRestarts':[]}
 def launch(command,logfile,env):
  log=open(logfile,'wb');logs.append(log);p=subprocess.Popen([str(x) for x in command],stdout=log,stderr=subprocess.STDOUT,env=env,start_new_session=True);owned.append(p);return p
 try:
  env={**base,'HOME':str(run/'syntax-home'),'XDG_CACHE_HOME':str(run/'syntax-cache'),'XDG_CONFIG_HOME':str(run/'syntax-config'),'XDG_DATA_HOME':str(run/'syntax-data'),'XDG_STATE_HOME':str(run/'syntax-state')};p=launch([ENGINE,'--headless','--path',P,'--check-only','--script',Q/'qa/all31_motion_acceptance.gd'],run/'syntax-check.log',env);assert p.wait(timeout=60)==0,'gdscript_syntax'
  previous_pid=None
  for phase in ['fresh','reopened']:
   out=run/phase;out.mkdir();env={**base,'HOME':str(out/'home'),'XDG_CACHE_HOME':str(out/'cache'),'XDG_CONFIG_HOME':str(out/'config'),'XDG_DATA_HOME':str(out/'data'),'XDG_STATE_HOME':str(out/'state'),'JX_POINTER_OUT':str(out),'JX_QUEST_PHASE':phase}
   hostp=launch([DOTNET,host,*common,'--configured-world-assets',P,'--configured-world-start-map','1','--data-dir',save,'--port','9007'],out/'host.log',env);deadline=time.monotonic()+60
   while time.monotonic()<deadline:
    assert hostp.poll() is None,'host_exited'
    if token.is_file() and 'listening' in (out/'host.log').read_text():break
    time.sleep(.1)
   else:raise TimeoutError('host_readiness')
   if previous_pid is not None:result['hostRestarts'].append({'previousPid':previous_pid,'newPid':hostp.pid,'samePrivateSaveDirectory':True,'previousProcessExitedBeforeRestart':True})
   proxy=launch(['python','-B',Q/'wire_observer.py','--listen-port','9008','--server-port','9007','--out',out],out/'observer.log',env);deadline=time.monotonic()+5
   while not (out/'wire-latest.json').exists():
    assert proxy.poll() is None and time.monotonic()<deadline,'observer_readiness';time.sleep(.05)
   engine=launch([ENGINE,'--headless','--max-fps','60','--path',P,Q/'qa/all31_motion_acceptance.tscn','--',*common,'--configured-world-all31-source-motion','NEW-all31-receipt-source-finished-v1','--configured-world-token-file',token,'--port','9008'],out/'engine.log',env);code=engine.wait(timeout=1900);assert code==0,'engine_exit'
   assert not any(s.startswith(('ERROR:','SCRIPT ERROR:')) for s in (out/'engine.log').read_text().splitlines()),'engine_error'
   trace=read(out/'pointer-result.json');assert trace['status']==('PASS_PENDING_ALL31_SMOKE_AUDIT' if a.stage=='smoke' else 'PASS_PENDING_GUIDE_AUDIT') and all(c['passed'] for c in trace['checks']),'probe_failed'
   if phase=='fresh':
    rows=[json.loads(line) for line in (out/'wire.jsonl').read_text().splitlines()]
    from replay_all31_motion_poses import verify as verify_poses
    from verify_all31_motion_facing import verify as verify_facing
    from verify_all31_motion_lifecycle import verify as verify_lifecycle
    for label,checker in [('motion-poses',verify_poses),('motion-facing',verify_facing),('motion-lifecycle',verify_lifecycle)]:
     audit=checker(trace,rows);(out/(label+'-replay.json')).write_text(json.dumps(audit,indent=2)+'\n')
    assert any(p['status']=='PASS' for p in trace.get('all31TransitionGroundInput',[])),'actual_transition_negative_not_observed'
    coverage=verify_all(trace['all31MapObservations'],load_fixture(Q/'coverage-fixture/expected-coverage.json')) if a.stage=='full' else [verify_map(o,load_fixture(Q/'coverage-fixture/expected-coverage.json')) for o in trace['all31MapObservations']]
    if a.stage=='smoke':assert {o['mapId'] for o in trace['all31MapObservations']}=={1,2,36,67,168,170},'exact_smoke_scope'
    (out/'all31-scene-coverage.json').write_text(json.dumps(coverage,indent=2)+'\n')
   stop(proxy)
   all31_replay=replay_all31([json.loads(line) for line in (out/'wire.jsonl').read_text().splitlines()], reopened=phase=='reopened',stage=a.stage)
   replay_result=all31_replay.get('guideReplay',{'totalExperience':0,'stage':'smoke'})
   (out/'all31-wire-replay.json').write_text(json.dumps(all31_replay,indent=2)+'\n')
   (out/'portable-wire-replay.json').write_text(json.dumps(replay_result,indent=2)+'\n')
   if phase=='reopened' and a.stage=='full':
    previous=result['phases'][0]['portableWireReplay']
    assert all(replay_result[key]==previous[key] for key in ('submissionEvent','explorationEvent','questInstance')) and replay_result['totalExperience']==920,'restart_guide_events_or_instance_changed'
   if phase=='reopened':compare_all31_reopen(result['phases'][0]['all31WireReplay'],all31_replay)
   result['phases'].append({'all31WireReplay':all31_replay,'phase':phase,'engineExit':code,'checks':len(trace['checks']),'portableWireReplay':replay_result})
   stop(hostp);assert hostp.poll() is not None;previous_pid=hostp.pid
   private_files=[p for p in save.rglob('*') if p.is_file()]
   result['phases'][-1]['privateSaveMetrics']={'bytes':sum(p.stat().st_size for p in private_files),'files':len(private_files),'mapPayloadFiles':sum('map' in p.name.lower() for p in private_files),'commitFiles':sum('commit' in p.name.lower() for p in private_files),'privateContentsExported':False}
   assert result['phases'][-1]['privateSaveMetrics']['bytes']<=512*1024*1024,'private_store_budget'
  assert len(result['hostRestarts'])==1,'restart_receipt_required';assert all(sha(ROOT/p)==digest for p,digest in hashes.items()),'frozen_input_changed'
  result['frozenInputsUnchanged']=True;result['acceptanceStage']=a.stage;result['status']='PASS_NEW_ALL31_SMOKE_ONLY_NOT_FULL31' if a.stage=='smoke' else 'PASS_NEW_ALL31_SOURCE_MOTION_FULL31_HP75_TOTAL920_ACTUAL_RESTART'
 except Exception as e:result['status']='FAIL';result['errorType']=type(e).__name__;result['error']=str(e)
 finally:
  for p in reversed(owned):stop(p)
  for log in logs:log.close()
  result['allOwnedProcessesStopped']=all(p.poll() is not None for p in owned);(run/'process-result.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(str(run));print(json.dumps(result,ensure_ascii=False))
 return result['status']=='FAIL'
if __name__=='__main__':raise SystemExit(main())
