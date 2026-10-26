#!/usr/bin/env python3
"""ROOT ONLY: explicit invocation starts bounded fresh Host + observer + headless engine.
The preparer has NOT invoked this script. No build, mutation of product bytes, or old saves.
"""
from pathlib import Path
import subprocess,os,time,json,signal,hashlib
ROOT=Path(__file__).resolve().parent.parent
Q=ROOT/'live-pointer-movement-20261026';P=ROOT/'configured-world-client-build-20261026';SRC=ROOT/'semantic-integration-20261025/src'
DOTNET=ROOT/'recovery-20261024/sdk/dotnet';ENGINE=ROOT/'godot-mono-smoke-20261026/engine/Godot_v4.6.3-stable_mono_linux_x86_64/Godot_v4.6.3-stable_mono_linux.x86_64'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def stop(p):
 if p and p.poll() is None:
  os.killpg(p.pid,signal.SIGTERM)
  try:p.wait(timeout=4)
  except subprocess.TimeoutExpired:os.killpg(p.pid,signal.SIGKILL);p.wait()
def main():
 import fcntl
 lock=open(Q/'serial.lock','a');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 plan=json.loads((Q/'qa/plan.json').read_text());assert sha(ENGINE)=='cabf9ac16c55f8ca662da62e1f5908d3c35f765e312be62f104097bd8f78b987'
 host=SRC/'server-business/Online/bin/Release/net8.0/Jianxia2.BusinessHost.dll';assert sha(host)==plan['hostDllSha256']
 for conf in ['Debug','Release']:
  assert sha(P/f'.godot/mono/temp/bin/{conf}/Jianxia2.Client.dll')==plan['clientDllSha256'];assert sha(P/f'.godot/mono/temp/bin/{conf}/Jianxia2.Shared.dll')==plan['sharedDllSha256']
 cfg=SRC/'config/configured-world/maps.v1.json';pop=SRC/'config/new-configured-world/population.packed.v1.json';assert sha(cfg)==plan['configSha256']
 os.umask(0o077);out=Q/'runs'/time.strftime('%Y%m%dT%H%M%SZ',time.gmtime());out.mkdir();save=out/'isolated-save';token=save/'new-configured-world.access-token'
 env=os.environ.copy();env.update(DOTNET_ROOT=str(DOTNET.parent),DOTNET_CLI_HOME=str(Q/'dotnet-home'),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',HOME=str(out/'home'),XDG_CACHE_HOME=str(out/'cache'),XDG_CONFIG_HOME=str(out/'config'),XDG_DATA_HOME=str(out/'data'),XDG_STATE_HOME=str(out/'state'),JX_POINTER_OUT=str(out),JX_POINTER_PLAN=str(Q/'qa/plan.json'))
 result={'engineMode':'headless','gpuPixelsVerified':False,'oldSavesAccessed':False,'productBytesModified':False,'transportTransitionDelaySeconds':.25};hostp=proxyp=enginep=None;logs=[]
 def launch(cmd,name):
  f=open(out/name,'wb');logs.append(f);return subprocess.Popen([str(x) for x in cmd],stdout=f,stderr=subprocess.STDOUT,env=env,start_new_session=True)
 try:
  hostp=launch([DOTNET,host,'--configured-world-profile','new-configured-world-v1','--configured-world-config',cfg,'--configured-world-assets',P,'--configured-world-population',pop,'--data-dir',save,'--port','9007'],'host.log')
  deadline=time.monotonic()+60
  while time.monotonic()<deadline:
   if hostp.poll() is not None:raise RuntimeError('host exited')
   if token.exists() and 'listening' in (out/'host.log').read_text():break
   time.sleep(.1)
  else:raise TimeoutError('host readiness')
  proxyp=launch(['python',Q/'wire_observer.py','--listen-port','9008','--server-port','9007','--out',out],'observer.log')
  deadline=time.monotonic()+5
  while not (out/'wire-latest.json').exists():
   if proxyp.poll() is not None or time.monotonic()>deadline:raise TimeoutError('observer readiness')
   time.sleep(.05)
  args=[ENGINE,'--headless','--path',P,Q/'qa/live_pointer.tscn','--','--configured-world-profile','new-configured-world-v1','--configured-world-config',cfg,'--configured-world-population',pop,'--configured-world-token-file',token,'--port','9008']
  enginep=launch(args,'engine.log');result['engineExit']=enginep.wait(timeout=210)
  if result['engineExit']!=0:raise RuntimeError('engine exit '+str(result['engineExit']))
  if any(line.startswith(('ERROR:','SCRIPT ERROR:')) for line in (out/'engine.log').read_text().splitlines()):raise RuntimeError('engine errors')
  probe=json.loads((out/'pointer-result.json').read_text());assert probe['status']=='PASS_PENDING_OFFLINE_NAVIGATION_AUDIT',probe.get('failedCheck')
  with open(out/'navigation-audit.json','wb') as f:
   audit=subprocess.run([str(DOTNET),str(Q/'pure/bin/Release/net8.0/PointerPlan.dll'),str(ROOT),'verify',str(out/'pointer-result.json'),str(out/'wire.jsonl')],stdout=f,stderr=subprocess.STDOUT,env=env,timeout=60)
  result['navigationAuditExit']=audit.returncode;result['status']='PASS' if audit.returncode==0 else 'FAIL_NAVIGATION_AUDIT'
 except Exception as exc:result['status']='FAIL';result['error']=str(exc)
 finally:
  for p in [enginep,proxyp,hostp]:stop(p)
  for f in logs:f.close()
  result['allOwnedProcessesStopped']=all(p is None or p.poll() is not None for p in [enginep,proxyp,hostp]);(out/'process-result.json').write_text(json.dumps(result,indent=2)+'\n');print(out);print(json.dumps(result))
 return 0 if result.get('status')=='PASS' else 1
if __name__=='__main__':raise SystemExit(main())
