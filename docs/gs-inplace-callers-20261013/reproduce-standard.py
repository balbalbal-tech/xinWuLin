#!/usr/bin/env python3
"""Real original projects and local net8 SDK, offline restore/build/run. No package sources."""
from pathlib import Path
import argparse,fcntl,hashlib,json,os,subprocess
from fixture_transport import materialize_tree,dependency_transports
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--root',required=True,type=Path);ap.add_argument('--sdk',required=True,type=Path);ap.add_argument('--out',required=True,type=Path);ap.add_argument('--lock-root',type=Path);a=ap.parse_args()
R=a.root.resolve();S=a.sdk.resolve();O=a.out.resolve();O.mkdir(parents=True,exist_ok=True);D=materialize_tree(P,O/'transport-docs')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(name,data):(O/name).write_text(json.dumps(data,indent=2)+'\n')
m=json.loads((P/'DEPENDENCIES.json').read_text());paths={}
for d in m['files']:
 p=R/d['path'];assert p.is_file() and p.stat().st_size==d['bytes'] and sha(p)==d['sha256'],('same-repository dependency identity',p);paths[d['path']]=p
dependency_transports(R,O/'dependency-transport',m,paths)
# The standard entry is independently fail-closed, even when invoked without the
# preceding legacy-Roslyn full-suite entry. All original logical freezes survive.
composition='composition' in P.name
F=D/'oracle-root/gs-checker-composition-oracle-20261013' if composition else D/'independent'
if composition:
 for frozen in json.loads((D/'SOURCE_ARCHIVE.json').read_text())['files']:
  fixture=D/'oracle-root'/frozen['path'];assert fixture.stat().st_size==frozen['bytes'] and sha(fixture)==frozen['sha256'],('original source archive changed',fixture)
else:
 for frozen in json.loads((F/'FREEZE.json').read_text())['files']:
  fixture=F/frozen['path'];assert fixture.stat().st_size==frozen['bytes'] and sha(fixture)==frozen['sha256'],('original independent freeze changed',fixture)
for d in json.loads((P/'SDK_REFERENCES.json').read_text())['files']:assert sha(S/d['path'])==d['sha256'],d['path']
lock=(a.lock_root or Path(os.environ.get('GS_SDK_LOCK_ROOT',str(R))))/'.sdk-owner.lock'
with lock.open('a') as owner:
 fcntl.flock(owner,fcntl.LOCK_EX|fcntl.LOCK_NB);assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode!=0,'another dotnet process'
 env=dict(os.environ,DOTNET_ROOT=str(S),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBuildEnableWorkloadResolver='false',MSBUILDDISABLENODEREUSE='1',PYTHONDONTWRITEBYTECODE='1')
 dot=S/'dotnet';composition='composition' in P.name;suite='GsCheckerComposition' if composition else 'GsInplaceAttributeCallers';project=R/'tests'/suite/(suite+'.csproj');assert project.is_file();commands=[]
 def run(label,args):
  result=subprocess.run([str(x) for x in args],cwd=R,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);(O/(label+'.log')).write_text(result.stdout);commands.append({'label':label,'command':list(map(str,args)),'exitCode':result.returncode});assert result.returncode==0,(label,result.stdout[-6000:]);print(label,'PASS',flush=True)
 run('restore',[dot,'restore',project,'--configfile',P/'offline.NuGet.Config','--disable-parallel','-p:NuGetAudit=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
 run('build',[dot,'build',project,'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
 F=D/'oracle-root/gs-checker-composition-oracle-20261013' if composition else D/'independent';groups=['source','instrumentation'] if composition else ['source','new_guards'];counts=[]
 for group in groups:
  inp=F/(group+'.inputs.jsonl.gz');actual=O/(group+'.actual.jsonl.gz');expected=F/(group+'.expected.jsonl.gz')
  run('run-'+group,[dot,'run','--project',project,'--configuration','Release','--no-build','--no-restore','--',inp,actual,sha(inp)])
  compare=D/('compare_exact.py' if composition else 'compare_actual.py');run('compare-'+group,['python3',compare,expected,actual,'--output',O/(group+'.comparison.json')]);counts.append(json.loads((O/(group+'.comparison.json')).read_text()))
 if composition:run('type-ownership',[dot,'run','--project',project,'--configuration','Release','--no-build','--no-restore','--','--identity',O/'assembly-type-ownership.json'])
 assets=[]
 for p in sorted(R.rglob('project.assets.json')):
  if 'transport-docs' in p.parts:continue
  data=json.loads(p.read_text());assert not data['project']['restore'].get('sources'),p;assert all(x['type']=='project' for x in data['libraries'].values()),p
  assets.append({'path':str(p.relative_to(R)),'sha256':sha(p),'sources':{},'packageCount':0,'libraries':{k:v['type'] for k,v in data['libraries'].items()}})
 assert assets;save('offline-assets-audit.json',assets);save('RESULT.json',{'result':'PASS','route':'Actual dotnet restore/build/run on the declared csproj; Release; no Roslyn substitution','project':str(project.relative_to(R)),'projectSha256':sha(project),'orchestratorSha256':sha(Path(__file__).resolve()),'originalFreezeSha256':sha(D/'SOURCE_ARCHIVE.json') if composition else sha(F/'FREEZE.json'),'newTestProject':composition,'dependencyManifestSha256':sha(P/'DEPENDENCIES.json'),'sdkSha256':sha(dot),'offlineConfigSha256':sha(P/'offline.NuGet.Config'),'assetFiles':len(assets),'thirdPartyPackages':0,'groups':counts,'commands':commands,'typeOwnership':'PASS' if composition else 'Not asserted by the historical inplace test harness'})
print('PASS standard offline project build and input-only exact trace comparisons',flush=True)
