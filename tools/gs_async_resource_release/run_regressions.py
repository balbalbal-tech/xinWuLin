#!/usr/bin/env python3
"""Only the three affected historical managed suites, serial before/current."""
import json,os,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]; DOC=ROOT/'docs/gs-foundation/async-resource-release'
def main():
 rows=[];dotnet=os.environ.get('DOTNET','dotnet')
 for which,root in [('before',DOC/'before'),('current',ROOT)]:
  with (DOC/'evidence'/f'{which}-regressions.txt').open('w') as log:
   for name,folder in [('AsyncStream','async-stream'),('AsyncUnpublished','async-unpublished'),('AsyncInitResources','async-init-resources')]:
    for config in ['Debug','Release']:
     project=f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj'
     build=subprocess.run([dotnet,'build',project,'-c',config,'-m:1','-p:UseSharedCompilation=false'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=90)
     log.write(build.stdout);log.flush()
     if build.returncode:raise RuntimeError('build '+which+name+config)
     result=subprocess.run([dotnet,f'runtime/gs-foundation/{folder}/bin/tests/{config}/net8.0/GsFoundation.{name}.Tests.dll'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=90)
     log.write(result.stdout);log.flush()
     if result.returncode:raise RuntimeError('run '+which+name+config)
     rows.append({'source':which,'suite':name,'configuration':config,'summary':result.stdout.strip().splitlines()[-1],'exitCode':result.returncode})
     print(which,name,config,rows[-1]['summary'],flush=True)
 (DOC/'evidence/regression-results.json').write_text(json.dumps(rows,indent=2)+'\n')
if __name__=='__main__':main()
