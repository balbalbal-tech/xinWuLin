#!/usr/bin/env python3
"""Necessary unchanged Buffer/Producer/native send tests against before and current source."""
import json,os,re,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]; DOC=ROOT/'docs/gs-foundation/buffer-data-alias'; DOTNET=os.environ.get('DOTNET','dotnet')
def main():
 records=[]
 for label,folder in [('before-source-before-tests',DOC/'before'),('current-source-before-tests',ROOT)]:
  log=[]
  for config in ['Debug','Release']:
   for module,directory in [('TransportBuffer','transport-buffer'),('SetupPayload','setup-payload'),('SetupSend.LinuxX64','setup-send-linux-x64')]:
    build=subprocess.run([DOTNET,'build',f'tests/GsFoundation.{module}/GsFoundation.{module}.Tests.csproj','-c',config,'-m:1','-p:UseSharedCompilation=false'],cwd=folder,capture_output=True,text=True,timeout=90)
    log.append(build.stdout+build.stderr)
    if build.returncode or '0 Warning(s)' not in build.stdout or '0 Error(s)' not in build.stdout:raise RuntimeError(log[-1])
    for mode in (['normal','--resolver-conflict','--binding-failure'] if module=='SetupSend.LinuxX64' else ['normal']):
     env=os.environ.copy()
     if module=='SetupSend.LinuxX64':env['GS_SETUP_SEND_EVIDENCE']=str(DOC/'evidence'/f'{label}-{config}-{mode.replace("--","")}.json')
     cmd=[DOTNET,f'runtime/gs-foundation/{directory}/bin/tests/{config}/net8.0/GsFoundation.{module}.Tests.dll']+([] if mode=='normal' else [mode])
     run=subprocess.run(cmd,cwd=folder,env=env,capture_output=True,text=True,timeout=60);log.append(run.stdout+run.stderr)
     if run.returncode:raise RuntimeError(log[-1])
     m=re.search(r'RESULT scenarios=(\d+) assertions=(\d+)',run.stdout)
     if m:record=dict(scenarios=int(m[1]),assertions=int(m[2]))
     else:
      m=re.search(r'RESULT isolatedBindingMode=([^ ]+) assertions=(\d+)',run.stdout)
      if not m:raise RuntimeError('missing suite result '+run.stdout)
      record=dict(assertions=int(m[2]))
     record.update(profile=label,configuration=config,module=module,mode=mode);records.append(record)
     print(json.dumps(record,sort_keys=True),flush=True)
  (DOC/'evidence'/f'{label}.txt').write_text('\n'.join(log))
 (DOC/'evidence/regression-results.json').write_text(json.dumps({'runs':records,'originalGsExecuted':False,'network':'existing own-loopback send tests only'},indent=2)+'\n')
if __name__=='__main__':main()
