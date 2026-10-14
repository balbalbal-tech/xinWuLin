#!/usr/bin/env python3
"""Actual standard offline projects; input-only executables then independent comparator."""
from pathlib import Path
import argparse,fcntl,hashlib,json,os,subprocess
P=Path(__file__).resolve().parent
import sys
sys.dont_write_bytecode = True
from output_safety import guard
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);ap.add_argument('--lock-root',type=Path,required=True);a=ap.parse_args()
R=a.root.resolve();S=a.sdk.resolve();O=guard(R,a.out,P,[S]);O.mkdir(parents=True,exist_ok=True);(O/"RESULT.json").write_text(json.dumps({"status":"RUNNING","entry":'reproduce.py'})+"\n");F=P/'independent'
assert P == R/"docs/gs-player-checker-tail-20261014", "formal script and source must share repository root"
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
freeze=json.loads((F/'FREEZE.json').read_text());assert sha(F/'FREEZE.json')=='af48b1a76374c8f11a13e4e46fe0a8a4c94fc89f6e1b787a9864f4f7b9b9280a'
for name,key in [('INPUTS.json','standaloneInputSha256'),('EXPECTED.json','standaloneExpectedSha256'),('COMPOSITION_INPUTS.json','compositionInputSha256'),('COMPOSITION_EXPECTED.json','compositionExpectedSha256')]:assert sha(F/name)==freeze[key],name
commands=[]
with (a.lock_root/'.sdk-owner.lock').open('a') as owner:
 fcntl.flock(owner,fcntl.LOCK_EX|fcntl.LOCK_NB);assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode!=0,'another dotnet process'
 env=dict(os.environ,DOTNET_ROOT=str(S),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBuildEnableWorkloadResolver='false',MSBUILDDISABLENODEREUSE='1',PYTHONDONTWRITEBYTECODE='1')
 def run(label,args):
  result=subprocess.run(list(map(str,args)),cwd=R,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);(O/(label+'.log')).write_text(result.stdout)
  commands.append({'label':label,'command':list(map(str,args)),'exitCode':result.returncode})
  (O/'COMMANDS.json').write_text(json.dumps(commands,indent=2)+'\n')
  assert result.returncode==0,(label,result.stdout[-7000:]);print(label,'PASS',flush=True)
 run('same-repository-preflight',['python3',P/'verify_preflight.py','--root',R,'--output',O/'PREFLIGHT.json'])
 run('static-source',['python3',P/'verify_source.py','--output',O/'STATIC_SOURCE.json'])
 for suite,inp,exp,key in [('GsPlayerCheckerTail','INPUTS.json','EXPECTED.json','standaloneInputSha256'),('GsPlayerCheckerTailComposition','COMPOSITION_INPUTS.json','COMPOSITION_EXPECTED.json','compositionInputSha256')]:
  project=R/'tests'/suite/(suite+'.csproj')
  run(suite+'-restore',[S/'dotnet','restore',project,'--configfile',P/'offline.NuGet.Config','--disable-parallel','-p:NuGetAudit=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
  run(suite+'-build',[S/'dotnet','build',project,'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
  actual=O/(suite+'.actual.json')
  run(suite+'-run',[S/'dotnet','run','--project',project,'--configuration','Release','--no-build','--no-restore','--',F/inp,actual,freeze[key]])
  run(suite+'-compare',['python3',P/'compare_exact.py',F/exp,actual])
  if suite=='GsPlayerCheckerTail':run('new-guards',[S/'dotnet','run','--project',project,'--configuration','Release','--no-build','--no-restore','--','--guards',O/'NEW_GUARDS.json'])
  else:run('type-ownership',[S/'dotnet','run','--project',project,'--configuration','Release','--no-build','--no-restore','--','--identity',O/'TYPE_OWNERSHIP.json'])
 assets=[]
 for p in sorted(list((R/'server').rglob('project.assets.json'))+list((R/'tests').rglob('project.assets.json'))):
  j=json.loads(p.read_text());assert not j['project']['restore'].get('sources'),p;assert all(x['type']=='project' for x in j['libraries'].values()),p
  assets.append({'path':str(p.relative_to(R)),'sha256':sha(p),'packageCount':0,'sources':{}})
 assert assets
 (O/'OFFLINE_ASSETS.json').write_text(json.dumps(assets,indent=2)+'\n')
 summary={'status':'PASS','standardProjects':3,'standaloneCases':93,'compositionCases':6,'compositionVisits':9,'newManagedGuards':5,'typeOwnership':'PASS','thirdPartyPackages':0,'sdkDotnetSha256':sha(S/'dotnet'),'freezeSha256':sha(F/'FREEZE.json'),'commands':commands}
# The original regression entry acquires the same lock itself, after ours is released.
run('old-composition-regression',['python3',R/'docs/gs-checker-composition-20261013/reproduce-standard.py','--root',R,'--sdk',S,'--out',O/'old-composition','--lock-root',a.lock_root])
legacy=json.loads((O/'old-composition/RESULT.json').read_text());assert legacy['result']=='PASS'
summary['oldCompositionCases']=sum(x['rows'] for x in legacy['groups']);assert summary['oldCompositionCases']==102
summary['oldCompositionResultSha256']=sha(O/'old-composition/RESULT.json')
(O/'RESULT.json').write_text(json.dumps(summary,indent=2)+'\n')
