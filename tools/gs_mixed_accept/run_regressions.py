#!/usr/bin/env python3
"""Only unchanged Batch and EpollEvents, before/current, serial D/R."""
import argparse,json,os,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/mixed-accept'
def main():
 p=argparse.ArgumentParser();p.add_argument('--profile',choices=['before','current'],required=True);a=p.parse_args()
 root=DOC/'before' if a.profile=='before' else ROOT;dotnet=os.environ.get('DOTNET','dotnet');rows=[]
 for name,folder in [('AcceptBatch','accept-batch'),('EpollEvents','epoll-events')]:
  for config in ['Debug','Release']:
   build=subprocess.run([dotnet,'build',f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj','-c',config,'-m:1','-p:UseSharedCompilation=false'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=180)
   (DOC/'evidence'/f'{a.profile}-{name}-{config}-build.txt').write_text(build.stdout)
   if build.returncode:raise RuntimeError('build '+a.profile+name+config)
   run=subprocess.run([dotnet,f'runtime/gs-foundation/{folder}/bin/tests/{config}/net8.0/GsFoundation.{name}.Tests.dll'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=180)
   (DOC/'evidence'/f'{a.profile}-{name}-{config}-run.txt').write_text(run.stdout)
   if run.returncode:raise RuntimeError('run '+a.profile+name+config)
   row={'profile':a.profile,'suite':name,'configuration':config,'buildExit':0,'runExit':0,'summary':run.stdout.strip().splitlines()[-1]};rows.append(row);print(json.dumps(row),flush=True)
   (DOC/'evidence'/f'{a.profile}-regressions.json').write_text(json.dumps(rows,indent=2)+'\n')
if __name__=='__main__':main()
