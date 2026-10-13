#!/usr/bin/env python3
"""Offline managed verification of an integrated repository or local verification tree.
Requires the already installed .NET SDK 8.0.425. Never downloads or executes GS."""
from pathlib import Path
import argparse,fcntl,hashlib,json,os,subprocess
D=Path(__file__).resolve().parent
p=argparse.ArgumentParser(description=__doc__)
p.add_argument('--repo',required=True,type=Path,help='repository root containing server/GS and tests')
p.add_argument('--sdk',required=True,type=Path,help='existing SDK 8.0.425 dotnet executable')
p.add_argument('--lock',required=True,type=Path,help='shared SDK ownership flock file')
p.add_argument('--logs',required=True,type=Path,help='local-only build and compact actual result output')
a=p.parse_args();repo=a.repo.resolve();sdk=a.sdk.resolve();logs=a.logs.resolve();logs.mkdir(parents=True,exist_ok=True)
config=logs/'offline.NuGet.Config';config.write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
env=os.environ.copy();env.update(DOTNET_ROOT=str(sdk.parent),DOTNET_CLI_HOME=str(logs/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBUILDDISABLENODEREUSE='1',SLOT5_ORACLE_DIRECTORY=str(D/'source/oracle'),SLOT5_ACTUAL_RESULTS=str(logs/'actual-slot5-results.json'))
log=logs/'build-and-test.log'
with a.lock.open('w') as lock,log.open('w') as out:
 fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
 if subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode==0:raise SystemExit('Refuse concurrent dotnet process')
 version=subprocess.check_output([str(sdk),'--version'],env=env,text=True).strip();assert version=='8.0.425',version
 for name in ['GsSlot5AttributeCaller','GsScalarPairAttributeHelpers','GsAttributePackets','GsCacheReset']:
  project=repo/'tests'/name/(name+'.csproj')
  for args in [
   ['restore',str(project),'--configfile',str(config),'--disable-parallel','-p:NuGetAudit=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'],
   ['build',str(project),'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'],
   ['run','--project',str(project),'--configuration','Release','--no-build','--no-restore']]:
   subprocess.run([str(sdk),*args],env=env,stdout=out,stderr=subprocess.STDOUT,check=True)
assets=[]
for file in [file for name in ['attribute-packets','scalar-pair-helpers','cache-reset','slot5-caller'] for file in (repo/'runtime/gs-foundation'/name).rglob('project.assets.json')]:
 data=json.loads(file.read_text());assert not data['project']['restore'].get('sources'),file
 assert all(x['type']=='project' for x in data['libraries'].values()),file
 assets.append({'path':str(file.relative_to(repo)),'sha256':hashlib.sha256(file.read_bytes()).hexdigest(),'package_count':0})
assert len(assets)==8,'expected exactly eight required asset files'
(logs/'offline-assets-audit.json').write_text(json.dumps(assets,indent=2)+'\n')
print('PASS: all four suites; SDK8.0.425, empty package sources and zero external packages; compact actual results at',logs)
