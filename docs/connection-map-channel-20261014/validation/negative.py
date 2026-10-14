from pathlib import Path
import subprocess,json,hashlib,os
R=Path(__file__).resolve().parent;S=R/'source';D='/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet'
env=dict(os.environ,TMPDIR=str(R/'tmp'),TMP=str(R/'tmp'),TEMP=str(R/'tmp'),DOTNET_CLI_HOME=str(R/'dotnet-home'),NUGET_PACKAGES=str(R/'nuget-packages'),MSBUILDDISABLENODEREUSE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',LD_LIBRARY_PATH='/tmp/jianxia-runtime-dependencies-20261014/native-build')
a=S/'client/Networking/GameConnection.cs';b=S/'client/Networking/MobileBootstrap/MobileBootstrapClient.cs';original={p:p.read_bytes() for p in [a,b]};records=[]
mutations=[('drop-closed-admission',a,'if (_client is null || _cancel is null || _cancel.IsCancellationRequested ||\n                !_client.Connected || !Notices.IsEmpty) return ReceiveQueueStatus.Closed;','if (false) return ReceiveQueueStatus.Closed;','closed transport forbids second queued packet eof'),('drop-pump-generation',b,'while (pumpGeneration == ConnectionGeneration && Phase is not','while (Phase is not','old Pump does not consume replacement queue'),('drop-stale-error-guard',b,'if (pumpGeneration != ConnectionGeneration) return;','if (Environment.TickCount64 == long.MinValue) return;','old Pump does not retire replacement invalid-operation')]
try:
 for name,p,old,new,target in mutations:
  for q,data in original.items():q.write_bytes(data)
  text=p.read_text();assert old in text
  # Keep mutation compilable under warnings-as-errors (no constant false unreachable branch).
  if name=='drop-closed-admission':new='if (Environment.TickCount64 == long.MinValue) return ReceiveQueueStatus.Closed;'
  p.write_text(text.replace(old,new));sha=hashlib.sha256(p.read_bytes()).hexdigest()
  inputdir=R/'negative-v3-inputs'/name;inputdir.mkdir(parents=True,exist_ok=True);inputrows=[]
  for q in [a,b,S/'tests/MobileReceiveBoundary/Program.cs',S/'tests/MobileReceiveBoundary/MobileReceiveBoundary.csproj']:
   data=q.read_bytes();(inputdir/q.name).write_bytes(data);inputrows.append({'path':str(q.relative_to(S)),'retainedPath':str((inputdir/q.name).relative_to(R)),'bytes':len(data),'sha256':hashlib.sha256(data).hexdigest()})
  build=R/'logs'/f'negative-v3-{name}-build.log'
  with build.open('w') as o:r=subprocess.run([D,'build',str(S/'tests/MobileReceiveBoundary/MobileReceiveBoundary.csproj'),'-c','Debug','-m:1','-nr:false','-p:UseSharedCompilation=false'],stdout=o,stderr=subprocess.STDOUT,env=env)
  assert r.returncode==0,(name,'mutation did not compile')
  log=R/'logs'/f'negative-v3-{name}-run.log'
  with log.open('w') as o:r=subprocess.run([D,str(S/'tests/MobileReceiveBoundary/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll'),str(S),'/tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak',str(R/f'results-negative-v3-{name}')],stdout=o,stderr=subprocess.STDOUT,env=env)
  content=log.read_text();assert r.returncode!=0 and 'Unhandled exception. System.InvalidOperationException: '+target in content,(name,r.returncode,content[-1000:])
  records.append({'name':name,'changedSourceSha256':sha,'inputs':inputrows,'compiled':True,'exitCode':r.returncode,'targetAssertion':target,'result':'KILLED','buildLog':str(build.relative_to(R)),'runLog':str(log.relative_to(R))});print(name,'KILLED',flush=True)
finally:
 for p,data in original.items():p.write_bytes(data)
 (R/'NEGATIVE_RESULTS.json').write_text(json.dumps(records,indent=2)+'\n')
