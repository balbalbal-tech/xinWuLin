#!/usr/bin/env python3
"""Reject missing/empty/truncated frozen inputs using the already-built C# runner.
No expected values are generated or repaired. SDK use remains serialized/offline.
"""
import datetime,fcntl,gzip,hashlib,json,os,pathlib,resource,shutil,subprocess,tempfile
HERE=pathlib.Path(__file__).resolve().parent
OUT=pathlib.Path(os.environ['GS_VERIFICATION_OUTPUT']).resolve();ROOT=pathlib.Path(os.environ['GS_SDK_LOCK_ROOT']).resolve()
SDK=pathlib.Path(os.environ['DOTNET']).resolve();REPO=pathlib.Path(os.environ['GS_REPOSITORY_ROOT']).resolve()
DLL=REPO/'runtime/gs-foundation/slot7-caller/bin/tests/Release/net8.0/GsSlot7RelationCaller.dll'
lock=(ROOT/'.sdk-owner.lock').open('w');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode==1
(ROOT/'.sdk-owner').write_text('gs-slot7 fixture rejection '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
env=os.environ.copy();env.update(DOTNET_ROOT=str(SDK.parent),DOTNET_CLI_HOME=str(OUT/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBUILDDISABLENODEREUSE='1',SLOT7_ACTUAL_RESULTS=str(OUT/'logs/fixture-unexpected-success.json'))
rows=[]
try:
 with tempfile.TemporaryDirectory(prefix='fixture-probes-',dir=OUT) as temp:
  staging=pathlib.Path(temp)
  healthy=staging/'healthy';healthy.mkdir()
  for path in (HERE/'source').rglob('*'):
   if path.is_file():
    dest=healthy/path.relative_to(HERE/'source');dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(path,dest)
  env['SLOT7_SOURCE_DIRECTORY']=str(healthy)
  health=subprocess.run([str(SDK),str(DLL)],env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
  assert health.returncode==0,('healthy real-copy control failed',health.stdout)
  healthy_result=health.stdout.strip()
  for relative in ['oracle/scenarios.json','oracle/expected.json.gz']:
   for mode in ['missing','empty','truncated']:
    target=staging/(mode+'-'+pathlib.Path(relative).name);target.mkdir()
    for path in (HERE/'source').rglob('*'):
     if path.is_file():
      rel=path.relative_to(HERE/'source');dest=target/rel;dest.parent.mkdir(parents=True,exist_ok=True)
      if str(rel)==relative:
       if mode=='empty':dest.write_bytes(gzip.compress(b'{}\n',mtime=0) if relative.endswith('.gz') else b'[]\n')
       elif mode=='truncated':dest.write_bytes(path.read_bytes()[:23])
      else:shutil.copyfile(path,dest)
    env['SLOT7_SOURCE_DIRECTORY']=str(target)
    p=subprocess.run([str(SDK),str(DLL)],env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,preexec_fn=lambda:resource.setrlimit(resource.RLIMIT_CORE,(0,0)))
    assert p.returncode!=0,(relative,mode,'accepted')
    first=p.stdout.splitlines()[0]
    assert str(target/relative) in first,(relative,mode,'failure did not identify intended target',p.stdout)
    rows.append({'file':relative,'mode':mode,'exit':p.returncode,'target_path':str(target/relative),'failure_matches_target':True,'first_failure':first})
 env['SLOT7_SOURCE_DIRECTORY']=str(HERE/'source');env['SLOT7_ACTUAL_RESULTS']=str(OUT/'logs/actual-slot7-results.json')
 p=subprocess.run([str(SDK),str(DLL)],env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);assert p.returncode==0,p.stdout
 raw=(OUT/'logs/actual-slot7-results.json').read_bytes();(OUT/'logs/actual-slot7-results.json.gz').write_bytes(gzip.compress(raw,compresslevel=9,mtime=0))
 (OUT/'logs/fixture-rejection-results.json').write_text(json.dumps({'result':'PASS','copy_method':'real bytes, no symlinks','healthy_copy_control':{'exit':0,'test':healthy_result},'missing':2,'empty':2,'truncated':2,'rows':rows,'restored_final_test':p.stdout.strip(),'restored_actual_sha256':hashlib.sha256(raw).hexdigest()},indent=2)+'\n')
 print('PASS: healthy real-copy control; six frozen-fixture faults each identify their intended target; restored C# suite passed.')
finally:
 (ROOT/'.sdk-owner').write_text('released by slot7 fixture probes at '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
