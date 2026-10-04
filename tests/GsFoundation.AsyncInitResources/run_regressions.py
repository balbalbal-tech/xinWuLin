#!/usr/bin/env python3
"""Bounded prior source/ownership regressions; choose one profile to share build windows."""
import argparse,json,os,re,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/async-init-resources';DOTNET=os.environ.get('DOTNET','dotnet')
MODULES=[('AsyncStream','async-stream'),('AsyncUnpublished','async-unpublished'),('TransportBuffer','transport-buffer'),('BufferDataAlias','buffer-data-alias'),('SetupPayload','setup-payload'),('SetupSend.LinuxX64','setup-send-linux-x64'),('AcceptorStartup','acceptor-startup'),('AcceptCandidate','accept-candidate'),('CandidateMode0Setup','candidate-mode0-setup')]
def main():
 p=argparse.ArgumentParser();p.add_argument('profile',choices=['before','current']);a=p.parse_args();folder=DOC/'before' if a.profile=='before' else ROOT;records=[];log=[]
 for config in ['Debug','Release']:
  for module,directory in MODULES:
   build=subprocess.run([DOTNET,'build',f'tests/GsFoundation.{module}/GsFoundation.{module}.Tests.csproj','-c',config,'-m:1','-p:UseSharedCompilation=false'],cwd=folder,capture_output=True,text=True,timeout=90);log.append(build.stdout+build.stderr)
   if build.returncode or '0 Warning(s)' not in build.stdout or '0 Error(s)' not in build.stdout:raise RuntimeError(log[-1])
   for mode in (['normal','--resolver-conflict','--binding-failure'] if module=='SetupSend.LinuxX64' else ['normal']):
    cmd=[DOTNET,f'runtime/gs-foundation/{directory}/bin/tests/{config}/net8.0/GsFoundation.{module}.Tests.dll']+([] if mode=='normal' else [mode]);run=subprocess.run(cmd,cwd=folder,capture_output=True,text=True,timeout=90);log.append(run.stdout+run.stderr)
    if run.returncode:raise RuntimeError(log[-1])
    record=None
    for line in run.stdout.splitlines():
     if line.startswith('{'):
      try:
       d=json.loads(line)
       if 'scenarios' in d and 'assertions' in d:record=dict(scenarios=d['scenarios'],assertions=d['assertions'])
      except json.JSONDecodeError:pass
    m=re.search(r'RESULT scenarios=(\d+) assertions=(\d+)',run.stdout)
    if m:record=dict(scenarios=int(m[1]),assertions=int(m[2]))
    if record is None:
     m=re.search(r'RESULT isolatedBindingMode=([^ ]+) assertions=(\d+)',run.stdout)
     if not m:raise RuntimeError('missing result '+run.stdout)
     record=dict(assertions=int(m[2]))
    record.update(profile=a.profile,configuration=config,module=module,mode=mode);records.append(record);print(json.dumps(record,sort_keys=True),flush=True)
 (DOC/'evidence'/f'{a.profile}-source-before-tests.txt').write_text('\n'.join(log))
 (DOC/'evidence'/f'{a.profile}-regression-results.json').write_text(json.dumps({'runs':records,'builds':18,'warnings':0,'errors':0,'originalGsExecuted':False},indent=2)+'\n')
if __name__=='__main__':main()
