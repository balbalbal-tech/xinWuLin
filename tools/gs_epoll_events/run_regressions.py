#!/usr/bin/env python3
"""Four directly affected historical suites, serial before/current only."""
import argparse,json,os,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/epoll-events'
def main():
 p=argparse.ArgumentParser();p.add_argument('--profile',choices=['before','current'],required=True);a=p.parse_args()
 root=DOC/'before' if a.profile=='before' else ROOT;dotnet=os.environ.get('DOTNET','dotnet');rows=[]
 with (DOC/'evidence'/f'{a.profile}-regressions.txt').open('w') as log:
  for name,folder in [('AcceptorStartup','acceptor-startup'),('FormalAccept','formal-accept'),('AcceptBatch','accept-batch'),('EpollRegistration','epoll-registration')]:
   for config in ['Debug','Release']:
    build=subprocess.run([dotnet,'build',f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj','-c',config,'-m:1','-p:UseSharedCompilation=false'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=120)
    log.write(build.stdout);log.flush()
    if build.returncode:raise RuntimeError('build '+a.profile+name+config)
    for mode in ['normal','--resolver-conflict','--binding-failure'] if name=='AcceptorStartup' else ['normal']:
     run=subprocess.run([dotnet,f'runtime/gs-foundation/{folder}/bin/tests/{config}/net8.0/GsFoundation.{name}.Tests.dll']+([] if mode=='normal' else [mode]),cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=120)
     log.write(run.stdout);log.flush()
     if run.returncode:raise RuntimeError('run '+a.profile+name+config+mode)
     row={'profile':a.profile,'suite':name,'configuration':config,'mode':mode,'buildExit':0,'runExit':0,'summary':run.stdout.strip().splitlines()[-1]};rows.append(row);print(json.dumps(row),flush=True)
 (DOC/'evidence'/f'{a.profile}-regression-results.json').write_text(json.dumps(rows,indent=2)+'\n')
if __name__=='__main__':main()
