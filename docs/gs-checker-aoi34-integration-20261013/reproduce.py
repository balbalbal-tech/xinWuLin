#!/usr/bin/env python3
"""Offline standard-project build of real checker -> adapter -> AOI34; input-only runner.
Source fixtures and expected fixtures stay separate. The executable is never given expected.
"""
import argparse, fcntl, hashlib, json, os, pathlib, shutil, subprocess, sys
P=pathlib.Path(__file__).resolve().parent

def sha(p):
 h=hashlib.sha256()
 with open(p,'rb') as f:
  for b in iter(lambda:f.read(1024*1024),b''):h.update(b)
 return h.hexdigest()
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--root',type=pathlib.Path,default=P.parents[1]);ap.add_argument('--sdk',type=pathlib.Path,required=True);ap.add_argument('--out',type=pathlib.Path,required=True);ap.add_argument('--lock-root',type=pathlib.Path,required=True);a=ap.parse_args()
 R=a.root.resolve();S=a.sdk.resolve();O=a.out.resolve();O.mkdir(parents=True,exist_ok=True);W=O/'repository';F=P/'oracle'
 m=json.loads((P/'DEPENDENCIES.json').read_text())
 for x in m['files']:
  p=R/x['path'];assert p.is_file() and p.stat().st_size==x['bytes'] and sha(p)==x['sha256'],f'same-repository source identity: {p}'
 for x in json.loads((P/'SDK_REFERENCES.json').read_text())['files']:
  assert sha(S/x['path'])==x['sha256'],f'SDK identity: {x["path"]}'
 subprocess.run([sys.executable,str(F/'verify_oracle.py'),'--portable'],check=True)
 for x in m['files']:
  p=W/x['path'];p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(R/x['path'],p)
 config=O/'offline.NuGet.Config';config.write_text('<configuration><packageSources><clear /></packageSources></configuration>\n')
 env=dict(os.environ,DOTNET_ROOT=str(S),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBuildEnableWorkloadResolver='false',MSBUILDDISABLENODEREUSE='1',PYTHONDONTWRITEBYTECODE='1')
 cmds=[]
 def run(label,args):
  args=list(map(str,args));r=subprocess.run(args,cwd=W,env=env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT);(O/(label+'.log')).write_text(r.stdout);cmds.append({'label':label,'args':args,'exit_code':r.returncode});assert r.returncode==0,(label,r.stdout[-6000:]);print(label,'PASS',flush=True)
 with (a.lock_root/'.sdk-owner.lock').open('a') as owner:
  fcntl.flock(owner,fcntl.LOCK_EX|fcntl.LOCK_NB);assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode!=0,'another dotnet process'
  dot=S/'dotnet';project=W/'tests/GsCheckerAoi34Integration/GsCheckerAoi34Integration.csproj'
  run('restore',[dot,'restore',project,'--configfile',config,'--disable-parallel','-p:NuGetAudit=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
  run('build',[dot,'build',project,'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1'])
  exe=W/'tests/GsCheckerAoi34Integration/bin/Release/net8.0/GsCheckerAoi34Integration.dll'
  for group in ['source','instrumentation']:
   inp=F/(group+'.inputs.jsonl.gz');actual=O/(group+'.actual.jsonl.gz');run('actual-'+group,[dot,exe,inp,actual,sha(inp)])
  run('compare',[sys.executable,F/'verify_oracle.py','--fixtures-only','--actual-source',O/'source.actual.jsonl.gz','--actual-instrumentation',O/'instrumentation.actual.jsonl.gz'])
  run('ownership',[dot,exe,'--identity',O/'assembly-type-ownership.json'])
 assets=[]
 for p in sorted(W.rglob('project.assets.json')):
  d=json.loads(p.read_text());assert not d['project']['restore'].get('sources'),p;assert all(v['type']=='project' for v in d['libraries'].values()),p
  assets.append({'path':str(p.relative_to(W)),'sha256':sha(p),'packages':0})
 assert assets
 report={'result':'PASS','route':'standard offline dotnet restore/build and input-only executable, no production algorithm changes','project':str(project.relative_to(W)),'dependency_manifest_sha256':sha(P/'DEPENDENCIES.json'),'oracle_freeze_sha256':sha(F/'FREEZE.json'),'sdk_sha256':sha(S/'dotnet'),'third_party_packages':0,'assets':assets,'commands':cmds}
 (O/'RESULT.json').write_text(json.dumps(report,indent=2)+'\n')
if __name__=='__main__':main()
