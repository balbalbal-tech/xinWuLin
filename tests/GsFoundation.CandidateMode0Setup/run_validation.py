#!/usr/bin/env python3
"""Independent own-code regression snapshots, actual own loopback only."""
import hashlib,json,os,re,shutil,subprocess,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]; DOC=ROOT/'docs/gs-foundation/candidate-mode0-setup'; EVID=DOC/'evidence'; DOTNET=os.environ.get('DOTNET','dotnet')
BASE=json.loads((DOC/'baseline.json').read_text())
NEW=['server/GS/SetupSendLinuxX64/NewLinuxCandidateMode0Setup.cs']
MODULES=[('SocketStartup','listener-startup'),('TransportBuffer','transport-buffer'),('SetupPayload','setup-payload'),('SetupSend.LinuxX64','setup-send-linux-x64'),('SetupClock.LinuxX64','setup-clock-linux-x64'),('AcceptorStartup','acceptor-startup'),('AcceptCandidate','accept-candidate')]
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def run(cmd,folder,log):
 p=subprocess.run(cmd,cwd=folder,capture_output=True,text=True,timeout=120)
 out=p.stdout+p.stderr;log.append(('$ '+' '.join(cmd)+'\n'+out).replace(str(ROOT),'<stage>'))
 if p.returncode:raise RuntimeError(log[-1])
 return out
def main():
 EVID.mkdir(parents=True,exist_ok=True)
 profiles=['before-source-before-tests','current-source-before-tests','current-source-current-tests']; chosen=sys.argv[1:] or profiles
 prior=EVID/'snapshot-validation.json'; records=[] if not prior.exists() else [r for r in json.loads(prior.read_text())['profiles'] if r['profile'] not in chosen]
 for name in chosen:
  assert name in profiles;folder=ROOT/'runtime/gs-foundation/candidate-mode0-setup'/name;folder.mkdir(parents=True,exist_ok=True)
  paths=[r['path'] for r in BASE['files']]; sources=[]
  for path in paths:
   src=DOC/'before'/path if name=='before-source-before-tests' else ROOT/path; dst=folder/path;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dst);sources.append({'path':path,'sha256':sha(dst)})
  additional=[] if name=='before-source-before-tests' else NEW.copy()
  if name=='current-source-current-tests':additional += [str(p.relative_to(ROOT)) for p in (ROOT/'tests/GsFoundation.CandidateMode0Setup').glob('*') if p.suffix in ('.cs','.csproj')]
  for path in additional:
   dst=folder/path;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/path,dst);sources.append({'path':path,'sha256':sha(dst)})
  runs=[];log=[]
  modules=[('CandidateMode0Setup','candidate-mode0-setup')] if name=='current-source-current-tests' else MODULES
  for config in ['Debug','Release']:
   for module,directory in modules:
    build=run([DOTNET,'build',f'tests/GsFoundation.{module}/GsFoundation.{module}.Tests.csproj','-c',config,'-p:UseSharedCompilation=false','-m:1'],folder,log)
    assert '0 Warning(s)' in build and '0 Error(s)' in build
    modes=['normal','--resolver-conflict','--binding-failure'] if module in ['SetupSend.LinuxX64','AcceptorStartup'] else ['normal','--resolver-conflict'] if module=='SetupClock.LinuxX64' else ['normal']
    for mode in modes:
     cmd=[DOTNET,f'runtime/gs-foundation/{directory}/bin/tests/{config}/net8.0/GsFoundation.{module}.Tests.dll']+([] if mode=='normal' else [mode]);out=run(cmd,folder,log)
     match=re.search(r'RESULT scenarios=(\d+) assertions=(\d+)',out)
     if match:
      scenarios,checks=map(int,match.groups());result={'scenarios':scenarios,'assertions':checks}
      expected={'TransportBuffer':(11,200380),'SetupPayload':(11,79851),'SetupSend.LinuxX64':(8,147),'SetupClock.LinuxX64':(7,186),'AcceptorStartup':(9,1338),'AcceptCandidate':(9,810)}
      if module in expected:assert (scenarios,checks)==expected[module],result
     elif module=='SocketStartup':
      result=json.loads([l for l in out.splitlines() if l.startswith('{')][-1]);assert result['scenarios']==7 and result['actualAcceptedOwnPeers']==4
     else:
      match=re.search(r'RESULT isolatedBinding(?:Mode=[^ ]+)? assertions=(\d+)',out);assert match,out;result={'assertions':int(match[1])}
     runs.append({'module':module,'configuration':config,'mode':mode,'result':result});print(name,module,config,mode,json.dumps(result),flush=True)
  (EVID/(name+'.txt')).write_text('\n'.join(log));records.append({'profile':name,'sources':sources,'runs':runs});prior.write_text(json.dumps({'profiles':records,'ownLoopbackOnly':True,'originalExecuted':False},indent=2)+'\n')
if __name__=='__main__': main()
