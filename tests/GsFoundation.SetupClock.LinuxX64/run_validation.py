#!/usr/bin/env python3
"""Finite independent before/current source snapshots; own loopback only."""
import hashlib,json,os,re,shutil,subprocess,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/setup-clock-linux-x64';EVIDENCE=DOC/'evidence';DOTNET=os.environ.get('DOTNET','dotnet')
BASE=json.loads((DOC/'baseline.json').read_text())
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def run(cmd,cwd,log,env=None):
 p=subprocess.run(cmd,cwd=cwd,env=env,capture_output=True,text=True,timeout=120)
 output=p.stdout+p.stderr;log.append(('$ '+' '.join(map(str,cmd))+'\n'+output).replace(str(ROOT),'<stage>').replace(str(ROOT.parents[2]),'<workspace>'))
 if p.returncode:raise RuntimeError(log[-1])
 return output

def main():
 EVIDENCE.mkdir(parents=True,exist_ok=True)
 subprocess.run([sys.executable,'-B',str(ROOT/'tests/GsFoundation.SetupClock.LinuxX64/verify_scope.py')],check=True)
 profiles=['before-source-before-tests','current-source-before-tests','current-source-current-tests'];selected=profiles if len(sys.argv)==1 else sys.argv[1:];assert selected and all(x in profiles for x in selected)
 prior=EVIDENCE/'snapshot-validation.json';records=[] if not prior.exists() else [x for x in json.loads(prior.read_text())['profiles'] if x['profile'] not in selected]
 for profile in selected:
  folder=ROOT/'runtime/gs-foundation/setup-clock-linux-x64'/profile;folder.mkdir(parents=True,exist_ok=True);sources=[]
  for row in BASE['files']:
   old=profile=='before-source-before-tests';src=ROOT/(row['beforePath'] if old else row['path']);dst=folder/row['path'];dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dst);sources.append({'path':row['path'],'sha256':sha(dst),'fromBefore':old})
  added=[]
  if profile!='before-source-before-tests':added=['server/GS/SetupSendLinuxX64/NewLinuxProcessMode0Setup.cs']
  if profile=='current-source-current-tests':added += [str(p.relative_to(ROOT)) for p in (ROOT/'tests/GsFoundation.SetupClock.LinuxX64').glob('*') if p.suffix in ('.cs','.csproj')]
  for path in added:
   dst=folder/path;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/path,dst);sources.append({'path':path,'sha256':sha(dst),'fromBefore':False})
  log=[];runs=[]
  for config in ['Debug','Release']:
   modules=[('SetupClock.LinuxX64','setup-clock-linux-x64')] if profile=='current-source-current-tests' else [('TransportBuffer','transport-buffer'),('SetupPayload','setup-payload'),('SetupSend.LinuxX64','setup-send-linux-x64')]
   for module,directory in modules:
    output=run([DOTNET,'build',f'tests/GsFoundation.{module}/GsFoundation.{module}.Tests.csproj','-c',config,'-p:UseSharedCompilation=false','-m:1'],folder,log);assert '0 Warning(s)' in output and '0 Error(s)' in output
    modes=['normal','--resolver-conflict','--binding-failure'] if module=='SetupSend.LinuxX64' else ['normal','--resolver-conflict'] if module=='SetupClock.LinuxX64' else ['normal']
    for mode in modes:
     env=os.environ.copy()
     if module=='SetupClock.LinuxX64':env['GS_SETUP_CLOCK_EVIDENCE']=str(EVIDENCE/f'{profile}-{config}-{mode.replace("--","")}.json')
     command=[DOTNET,f'runtime/gs-foundation/{directory}/bin/tests/{config}/net8.0/GsFoundation.{module}.Tests.dll']+([] if mode=='normal' else [mode])
     output=run(command,folder,log,env);match=re.search(r'RESULT scenarios=(\d+) assertions=(\d+)',output)
     if match:
      counts=tuple(map(int,match.groups()))
      if module!='SetupClock.LinuxX64':assert counts=={'TransportBuffer':(11,200380),'SetupPayload':(11,79851),'SetupSend.LinuxX64':(8,147)}[module]
      runs.append({'module':module,'configuration':config,'mode':mode,'scenarios':counts[0],'assertions':counts[1]})
     else:
      match=re.search(r'RESULT isolatedBinding(?:Mode=[^ ]+)? assertions=(\d+)',output);assert match; runs.append({'module':module,'configuration':config,'mode':mode,'assertions':int(match[1])})
     print(profile+' '+module+' '+config+' '+mode+' '+match.group(),flush=True)
  (EVIDENCE/(profile+'.txt')).write_text('\n'.join(log));records.append({'profile':profile,'sources':sources,'runs':runs})
 records.sort(key=lambda x:profiles.index(x['profile']));prior.write_text(json.dumps({'profiles':records,'onlyOwnLoopback':True,'originalExecuted':False},indent=2)+'\n')
if __name__=='__main__':main()
