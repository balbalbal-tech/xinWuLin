#!/usr/bin/env python3
"""Six directly affected suites, serial before/current; no unrelated matrices."""
import argparse,json,os,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
DOC=ROOT/'docs/gs-foundation/formal-accept'
SUITES=[('AcceptorStartup','acceptor-startup'),('AcceptCandidate','accept-candidate'),
        ('AsyncUnpublished','async-unpublished'),('AsyncInitResources','async-init-resources'),
        ('AsyncResourceRelease','async-resource-release'),('EpollRegistration','epoll-registration')]
def main():
 p=argparse.ArgumentParser();p.add_argument('--profile',choices=['before','current'],required=True);a=p.parse_args()
 root=DOC/'before' if a.profile=='before' else ROOT;dotnet=os.environ.get('DOTNET','dotnet');rows=[]
 with (DOC/'evidence'/f'{a.profile}-regressions.txt').open('w') as log:
  for name,folder in SUITES:
   for configuration in ['Debug','Release']:
    build=subprocess.run([dotnet,'build',f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj','-c',configuration,'-m:1','-p:UseSharedCompilation=false'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=120)
    log.write(build.stdout);log.flush()
    if build.returncode:raise RuntimeError(f'build failed: {a.profile}/{name}/{configuration}')
    for mode in ['normal','--resolver-conflict','--binding-failure'] if name=='AcceptorStartup' else ['normal']:
     command=[dotnet,f'runtime/gs-foundation/{folder}/bin/tests/{configuration}/net8.0/GsFoundation.{name}.Tests.dll']+([] if mode=='normal' else [mode])
     run=subprocess.run(command,cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=120)
     log.write(run.stdout);log.flush()
     if run.returncode:raise RuntimeError(f'run failed: {a.profile}/{name}/{configuration}/{mode}')
     row={'profile':a.profile,'suite':name,'configuration':configuration,'mode':mode,'buildExit':0,'runExit':0,'summary':run.stdout.strip().splitlines()[-1]};rows.append(row)
     print(json.dumps(row),flush=True)
 (DOC/'evidence'/f'{a.profile}-regression-results.json').write_text(json.dumps(rows,indent=2)+'\n')
if __name__=='__main__':main()
