#!/usr/bin/env python3
"""Run unchanged 12-case standalone AOI trace suite and its focused NEW guards."""
import argparse,fcntl,hashlib,json,os,pathlib,shutil,subprocess,sys
P=pathlib.Path(__file__).resolve().parent
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--root',type=pathlib.Path,required=True);ap.add_argument('--sdk',type=pathlib.Path,required=True);ap.add_argument('--out',type=pathlib.Path,required=True);ap.add_argument('--lock-root',type=pathlib.Path,required=True);a=ap.parse_args();R=a.root.resolve();S=a.sdk.resolve();O=a.out.resolve();O.mkdir(parents=True,exist_ok=True);W=O/'repository'
 for manifest in ['DEPENDENCIES.json','REGRESSION_DEPENDENCIES.json']:
  for x in json.loads((P/manifest).read_text())['files']:
   src=R/x['path'];assert sha(src)==x['sha256'],src;p=W/x['path'];p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,p)
 F=W/'docs/gs-aoi34-fanout-20261013/source'
 for x in json.loads((F/'ORACLE_FREEZE.json').read_text())['files']:
  assert sha(F/x['path'])==x['sha256'],f'pre-SDK frozen AOI fixture: {x["path"]}'
 config=O/'offline.NuGet.Config';config.write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
 env=dict(os.environ,DOTNET_ROOT=str(S),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',MSBuildEnableWorkloadResolver='false',MSBUILDDISABLENODEREUSE='1',PYTHONDONTWRITEBYTECODE='1');commands=[]
 def run(label,args):
  args=list(map(str,args));r=subprocess.run(args,cwd=W,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);(O/(label+'.log')).write_text(r.stdout);commands.append(dict(label=label,command=args,exit_code=r.returncode));assert r.returncode==0,(label,r.stdout[-4000:]);print(label,'PASS',flush=True)
 with (a.lock_root/'.sdk-owner.lock').open('a') as owner:
  fcntl.flock(owner,fcntl.LOCK_EX|fcntl.LOCK_NB);assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode!=0
  dot=S/'dotnet';project=W/'tests/GsAoi34Fanout/GsAoi34Fanout.csproj'
  run('restore',[dot,'restore',project,'--configfile',config,'--disable-parallel','-p:NuGetAudit=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
  run('build',[dot,'build',project,'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
  exe=W/'runtime/gs-foundation/aoi34-fanout/bin/test/Release/net8.0/GsAoi34Fanout.dll';F=W/'docs/gs-aoi34-fanout-20261013/source';inp=F/'INPUTS.json'
  run('actual',[dot,exe,inp,O/'actual.json',sha(inp)]);run('compare',[sys.executable,F/'compare_actual.py',O/'actual.json']);run('new-guards',[dot,exe,'--self-test'])
 (O/'RESULT.json').write_text(json.dumps(dict(result='PASS',production_unchanged=True,commands=commands),indent=2)+'\n')
if __name__=='__main__':main()
