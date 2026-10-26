from pathlib import Path
import subprocess,os,time,json,signal,sys
batch=sys.argv[1] if len(sys.argv)==2 else ""
assert batch in {"01","02","03","04","05","06"}
r=Path.cwd(); q=r/'configured-world-integration-20261026';stamp=time.strftime('%Y%m%dT%H%M%SZ',time.gmtime());out=q/('real-map-batch-'+batch+'-'+stamp);out.mkdir(); os.umask(0o077)
project=r/'configured-world-client-build-20261026'; src=r/'semantic-integration-20261025/src';save=out/'isolated-save';dotnet=r/'recovery-20261024/sdk/dotnet'
env=os.environ.copy();env.update(JX_CONFIGURED_WORLD_BATCH=batch,DOTNET_ROOT=str(dotnet.parent),DOTNET_CLI_HOME=str(r/'cumulative-compile-20261025/home'),DOTNET_GENERATE_ASPNET_CERTIFICATE='false',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1')
config=str(src/'config/configured-world/maps.v1.json');population=str(src/'config/new-configured-world/population.packed.v1.json');args=[str(dotnet),str(src/'server-business/Online/bin/Release/net8.0/Jianxia2.BusinessHost.dll'),'--configured-world-profile','new-configured-world-v1','--configured-world-config',config,'--configured-world-assets',str(project),'--configured-world-population',population,'--data-dir',str(save),'--port','9007'];result={'batch':batch,'profile':'new-configured-world-v1','oldSavesAccessed':False,'gpuPixelsVerified':False,'saveContainsPrivateTemporaryToken':True};start=time.monotonic();p=None
try:
 with open(out/'server.log','wb') as log:
  p=subprocess.Popen(args,stdout=log,stderr=subprocess.STDOUT,env=env,start_new_session=True)
  token=save/'new-configured-world.access-token'
  for i in range(600):
   if p.poll() is not None: raise RuntimeError('server exited '+str(p.returncode))
   if token.exists() and 'listening' in (out/'server.log').read_text(errors='replace').lower(): break
   time.sleep(.1)
  else: raise TimeoutError('server readiness did not complete within60s')
  command=['bash',str(project/'run-godot-map-batch-bounded.sh'),'--configured-world-profile','new-configured-world-v1','--configured-world-config',config,'--configured-world-population',population,'--configured-world-token-file',str(token),'--port','9007']
  with open(out/'engine-wrapper.log','wb') as engineLog:
   completed=subprocess.run(command,stdout=engineLog,stderr=subprocess.STDOUT,env=env,timeout=125)
  result['engineWrapperExit']=completed.returncode
except Exception as exc:
 result['error']=str(exc)
finally:
 if p is not None and p.poll() is None:
  os.killpg(p.pid,signal.SIGTERM)
  try:p.wait(timeout=5)
  except subprocess.TimeoutExpired:os.killpg(p.pid,signal.SIGKILL);p.wait()
 result['serverExit']=p.returncode if p else None;result['elapsedSeconds']=round(time.monotonic()-start,3);result['serverProcessStopped']=p is None or p.poll() is not None
 (out/'process-result.json').write_text(json.dumps(result,indent=2)+'\n');print(str(out));print(json.dumps(result))
