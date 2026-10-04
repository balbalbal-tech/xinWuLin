#!/usr/bin/env python3
"""Four affected historical suites only. Serial source-only before/current."""
import json,os,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/epoll-registration'
def main():
 rows=[];dotnet=os.environ.get('DOTNET','dotnet')
 for which,root in [('before',DOC/'before'),('current',ROOT)]:
  with (DOC/'evidence'/f'{which}-regressions.txt').open('w') as log:
   for name,folder in [('AcceptorStartup','acceptor-startup'),('AcceptCandidate','accept-candidate'),('AsyncInitResources','async-init-resources'),('AsyncResourceRelease','async-resource-release')]:
    for config in ['Debug','Release']:
     build=subprocess.run([dotnet,'build',f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj','-c',config,'-m:1','-p:UseSharedCompilation=false'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=90)
     log.write(build.stdout);log.flush()
     if build.returncode:raise RuntimeError('build '+which+name+config)
     modes=['normal','--resolver-conflict','--binding-failure'] if name=='AcceptorStartup' else ['normal']
     for mode in modes:
      command=[dotnet,f'runtime/gs-foundation/{folder}/bin/tests/{config}/net8.0/GsFoundation.{name}.Tests.dll']+([] if mode=='normal' else [mode])
      result=subprocess.run(command,cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=90)
      log.write(result.stdout);log.flush()
      if result.returncode:raise RuntimeError('run '+which+name+config+mode)
      row={'source':which,'suite':name,'configuration':config,'mode':mode,'summary':result.stdout.strip().splitlines()[-1],'exitCode':result.returncode};rows.append(row)
      print(which,name,config,mode,row['summary'],flush=True)
 (DOC/'evidence/regression-results.json').write_text(json.dumps(rows,indent=2)+'\n')
if __name__=='__main__':main()
