#!/usr/bin/env python3
"""Root-only actual NPC acceptance. Default is read-only preflight; --execute starts bounded processes.
No installs/builds, no old saves, no product-source edits. Tokens stay in memory or local private token file.
"""
from pathlib import Path
import argparse,fcntl,hashlib,json,os,signal,subprocess,time
ROOT=Path(__file__).absolute().parent.parent;Q=ROOT/'new-world-npc-interaction-qa-20261026';I=ROOT/'new-configured-world-npc-interaction-20261026';P=I/'build/client'
DOTNET=ROOT/'recovery-20261024/sdk/dotnet';ENGINE=ROOT/'godot-mono-smoke-20261026/engine/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64'
SHARED='c5416b690fc0feeec9d3fc67deb63b377aee7a119e32944c369d5b6151583a8e';SOURCE='320e81ce58726da1cf4b718ab3a8e5444aaa072380bfa288cc6ede4c60120b10';MANIFEST='34f179aefe2f2d41fa2f1c757373c5e74800f9154a320d08d502640fb3e0e824'
def sha(p):
 p=Path(p);p.resolve().relative_to(ROOT.resolve());assert p.stat().st_size<=(512 if p==ENGINE else 128)*1024*1024
 with p.open('rb') as f:return hashlib.file_digest(f,'sha256').hexdigest()
def read(p):return json.loads(Path(p).read_text())
def projection(p):
 value=read(p);selected={k:v for k,v in value.items() if any(part in k.casefold() for part in ('inventory','quest','task','reward'))}
 return {'keys':sorted(selected),'sha256':hashlib.sha256(json.dumps(selected,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode()).hexdigest()}
def preflight(execute=False):
 assert sha(I/'manifest.json')==MANIFEST,'integration_manifest_changed';manifest=read(I/'manifest.json');hashes={}
 for item in manifest['outputs']:
  path=I/item['path'];assert sha(path)==item['sha256'],str(path);hashes[str(path.relative_to(ROOT))]=item['sha256']
 for item in manifest['files']:
  path=I/'overlay'/item['path'];assert sha(path)==item['sha256'],str(path)
  if item['path'].startswith('client/'):
   assert sha(P/item['path'][7:])==item['sha256'],('physical_project_input',item['path'])
 assert sha(ENGINE)=='cabf9ac16c55f8ca662da62e1f5908d3c35f765e312be62f104097bd8f78b987'
 cfg=ROOT/'experimental-road170-profile-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json';src=I/'overlay/config/new-configured-world/npc-readonly-source.v1.json.gz';plan=read(Q/'qa/plan.json')
 assert sha(cfg)==plan['configSha256'];assert sha(src)==SOURCE==plan['sourceGzipSha256']
 assert sha(Q/'pure/bin/Release/net8.0/Jianxia2.Shared.dll')==SHARED
 for conf in ['Release']:
  assert sha(P/f'.godot/mono/temp/bin/{conf}/Jianxia2.Shared.dll')==SHARED
 debug=P/'.godot/mono/temp/bin/Debug';release=P/'.godot/mono/temp/bin/Release';debug_ready=all((debug/name).is_file() and sha(debug/name)==sha(release/name) for name in ['Jianxia2.Client.dll','Jianxia2.Shared.dll'])
 proof=read(I/'results/script-path-proof.json');assert proof['passed'] and proof['allWithinProject'] and proof['sourceCopiesMatch'] and proof['BusinessMain']=='res://Business/BusinessMain.cs' and proof['NewNpcReadView']=='res://UI/NewConfiguredNpcReadView.cs'
 for path in proof['paths']:assert path.startswith('res://') and '..' not in Path(path[6:]).parts and (P/path[6:]).is_file()
 assert not any(p.is_symlink() for p in (P/'assets').rglob('*')),'runtime_assets_symlink'
 for kind in ['client','server','shared']:
  v=read(I/f'results/{kind}-pdb-proof.json');assert v['status']=='PASS' and v['assemblyPdbIdentityMatches'] and v['allNewOverlayDocumentsVerified']
 for relative in ['qa/npc_acceptance.gd','qa/npc_acceptance.tscn','qa/plan.json','wire_observer.py','raw_tcp_negatives.py','pure/NpcRuntimeAudit.cs','pure/bin/Release/net8.0/NpcRuntimeAudit.dll']:
  path=Q/relative;hashes[str(path.relative_to(ROOT))]=sha(path)
 if execute:assert debug_ready,'root_must_stage_Release_to_Debug'
 return {'status':'READY' if debug_ready else 'STATIC_PASS_NEEDS_ROOT_DEBUG_STAGE','project':str(P),'configSha256':sha(cfg),'sourceSha256':SOURCE,'sharedSha256':SHARED,'scriptPaths':len(proof['paths']),'debugMatchesRelease':debug_ready,'engineStarted':False,'listenersStarted':False},hashes

def stop(p):
 if p and p.poll() is None:
  os.killpg(p.pid,signal.SIGTERM)
  try:p.wait(timeout=4)
  except subprocess.TimeoutExpired:os.killpg(p.pid,signal.SIGKILL);p.wait()
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--execute',action='store_true');a=ap.parse_args();ready,hashes=preflight(a.execute)
 if not a.execute:print(json.dumps(ready,indent=2));return 0
 lock=open(Q/'serial.lock','a');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 plan=read(Q/'qa/plan.json');cfg=ROOT/'experimental-road170-profile-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json';src=I/'overlay/config/new-configured-world/npc-readonly-source.v1.json.gz';population=ROOT/'semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json';host=I/'build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll'
 os.umask(0o077);out=Q/'runs'/time.strftime('%Y%m%dT%H%M%SZ',time.gmtime());out.mkdir(parents=True);save=out/'isolated-save';token=save/'new-configured-world.access-token';character=save/'new-configured-world.character.json'
 env={**os.environ,'DOTNET_ROOT':str(DOTNET.parent),'DOTNET_CLI_HOME':str(Q/'dotnet-home'),'DOTNET_CLI_TELEMETRY_OPTOUT':'1','DOTNET_NOLOGO':'1','HOME':str(out/'home'),'XDG_CACHE_HOME':str(out/'cache'),'XDG_CONFIG_HOME':str(out/'config'),'XDG_DATA_HOME':str(out/'data'),'XDG_STATE_HOME':str(out/'state'),'JX_POINTER_OUT':str(out),'JX_POINTER_PLAN':str(Q/'qa/plan.json')}
 result={'engineMode':'headless','gpuPixelsVerified':False,'oldSavesAccessed':False,'productBytesModified':False,'preflight':ready,'taskTransitions':0,'rewardWrites':0};enginep=hostp=proxyp=None;logs=[]
 def launch(cmd,name):
  log=open(out/name,'wb');logs.append(log);return subprocess.Popen([str(x) for x in cmd],stdout=log,stderr=subprocess.STDOUT,env=env,start_new_session=True)
 try:
  enginep=launch([ENGINE,'--headless','--path',P,'--check-only','--script',Q/'qa/npc_acceptance.gd'],'syntax-check.log');result['syntaxCheckExit']=enginep.wait(timeout=60)
  assert result['syntaxCheckExit']==0 and not any(s.startswith(('ERROR:','SCRIPT ERROR:')) for s in (out/'syntax-check.log').read_text().splitlines()),'syntax_check'
  common=['--configured-world-profile','new-configured-world-v1','--configured-world-navigation',plan['navigationUse'],'--configured-world-config',cfg,'--configured-world-npc-source',src,'--configured-world-population',population]
  hostp=launch([DOTNET,host,*common,'--configured-world-assets',P,'--data-dir',save,'--port','9007'],'host.log');deadline=time.monotonic()+60
  while time.monotonic()<deadline:
   if hostp.poll() is not None:raise RuntimeError('host_exit')
   if token.exists() and character.exists() and 'listening' in (out/'host.log').read_text():break
   time.sleep(.1)
  else:raise TimeoutError('host_readiness')
  baseline=projection(character);result['beforeTaskInventoryProjection']=baseline
  proxyp=launch(['python',Q/'wire_observer.py','--listen-port','9008','--server-port','9007','--out',out],'observer.log');deadline=time.monotonic()+5
  while not (out/'wire-latest.json').exists():
   if proxyp.poll() is not None or time.monotonic()>deadline:raise TimeoutError('observer_readiness')
   time.sleep(.05)
  enginep=launch([ENGINE,'--headless','--max-fps','60','--path',P,Q/'qa/npc_acceptance.tscn','--',*common,'--configured-world-token-file',token,'--port','9008'],'engine.log');result['engineExit']=enginep.wait(timeout=450)
  assert result['engineExit']==0,'engine_exit'
  assert not any(s.startswith(('ERROR:','SCRIPT ERROR:')) for s in (out/'engine.log').read_text().splitlines()),'engine_errors'
  probe=read(out/'pointer-result.json');assert probe['status']=='PASS_PENDING_OFFLINE_AUDIT_AND_RAW_TCP_NEGATIVES' and all(c['passed'] for c in probe['checks'])
  # Audit engine prefix separately; explicit adversarial TCP phase intentionally repeats request ids.
  (out/'wire-engine.jsonl').write_bytes((out/'wire.jsonl').read_bytes())
  with open(out/'runtime-audit.json','wb') as log:
   audit=subprocess.run([str(DOTNET),str(Q/'pure/bin/Release/net8.0/NpcRuntimeAudit.dll'),str(ROOT),'audit',str(out/'pointer-result.json'),str(out/'wire-engine.jsonl')],stdout=log,stderr=subprocess.STDOUT,env=env,timeout=60)
  result['runtimeAuditExit']=audit.returncode;assert audit.returncode==0,'runtime_audit'
  with open(out/'raw-tcp-negatives.json','wb') as log:
   raw=subprocess.run(['python','-B',str(Q/'raw_tcp_negatives.py'),'--port','9008','--token-file',str(token),'--catalog-sha',plan['configSha256'],'--source-sha',SOURCE],stdout=log,stderr=subprocess.STDOUT,env=env,timeout=90)
  result['rawTcpNegativeExit']=raw.returncode;assert raw.returncode==0,'raw_tcp_negatives'
  after=projection(character);result['afterTaskInventoryProjection']=after;assert baseline==after,'task_inventory_changed'
  result['taskInventoryProjectionUnchanged']=True;assert all(sha(ROOT/path)==expected for path,expected in hashes.items()),'frozen_input_changed'
  result['frozenInputsUnchanged']=True;result['status']='PASS_READONLY_NPC_INTERACTION_NOT_QUEST_COMPLETION'
 except Exception as exc:result['status']='FAIL';result['error']=str(exc)
 finally:
  for p in [enginep,proxyp,hostp]:stop(p)
  for f in logs:f.close()
  result['allOwnedProcessesStopped']=all(p is None or p.poll() is not None for p in [enginep,proxyp,hostp]);(out/'process-result.json').write_text(json.dumps(result,indent=2)+'\n');print(out);print(json.dumps(result))
 return 0 if result.get('status')=='PASS_READONLY_NPC_INTERACTION_NOT_QUEST_COMPLETION' else 1
if __name__=='__main__':raise SystemExit(main())
