#!/usr/bin/env python3
"""Finite own-code snapshots and actual own-loopback tests; never starts the historical server."""
import hashlib,json,os,re,shutil,subprocess,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/setup-send-linux-x64';EVIDENCE=DOC/'evidence';DOTNET=os.environ.get('DOTNET','dotnet')
BASE=json.loads((DOC/'baseline.json').read_text())
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def run(cmd,cwd,log,env=None):
 p=subprocess.run(cmd,cwd=cwd,env=env,capture_output=True,text=True,timeout=90)
 text=p.stdout+p.stderr;log.append(('$ '+' '.join(map(str,cmd))+'\n'+text).replace(str(ROOT),'<stage>').replace(str(ROOT.parents[2]),'<workspace>'))
 if p.returncode:raise RuntimeError(log[-1])
 return text
def main():
 EVIDENCE.mkdir(parents=True,exist_ok=True)
 subprocess.run([sys.executable,'-B',str(ROOT/'tests/GsFoundation.SetupSend.LinuxX64/verify_scope.py')],check=True)
 native_files=[str(p.relative_to(ROOT)) for directory in [ROOT/'server/GS/SetupSendLinuxX64',ROOT/'tests/GsFoundation.SetupSend.LinuxX64'] for p in directory.glob('*') if p.suffix in ('.cs','.csproj')]
 profiles=['before-source-before-tests','current-source-before-tests','current-source-current-tests']
 selected=profiles if len(sys.argv)==1 else sys.argv[1:]
 assert selected and all(x in profiles for x in selected)
 previous=EVIDENCE/'snapshot-validation.json'
 records=[] if not previous.exists() else [r for r in json.loads(previous.read_text())['profiles'] if r['profile'] not in selected]
 for profile in selected:
  folder=ROOT/'runtime/gs-foundation/setup-send-linux-x64'/profile;folder.mkdir(parents=True,exist_ok=True);copied=[]
  for row in BASE['files']:
   old=profile=='before-source-before-tests';source=ROOT/(row['beforePath'] if old else row['path']);target=folder/row['path'];target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,target)
   copied.append({'path':row['path'],'sha256':sha(target),'fromBefore':old})
  if profile=='current-source-current-tests':
   for path in native_files:
    dest=folder/path;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/path,dest);copied.append({'path':path,'sha256':sha(dest),'fromBefore':False})
  log=[];runs=[]
  for config in ['Debug','Release']:
   modules=[('SetupSend.LinuxX64','setup-send-linux-x64')] if profile=='current-source-current-tests' else [('TransportBuffer','transport-buffer'),('SetupPayload','setup-payload')]
   for module,directory in modules:
    project=f'tests/GsFoundation.{module}/GsFoundation.{module}.Tests.csproj'
    build=run([DOTNET,'build',project,'-c',config,'-p:UseSharedCompilation=false','-m:1'],folder,log);assert '0 Warning(s)' in build and '0 Error(s)' in build
    modes=['normal','--resolver-conflict','--binding-failure'] if module=='SetupSend.LinuxX64' else ['normal']
    for mode in modes:
     env=os.environ.copy();dest=EVIDENCE/f'{profile}-{config}-{mode.replace("--","")}.json'
     if module=='SetupSend.LinuxX64':env['GS_SETUP_SEND_EVIDENCE']=str(dest)
     cmd=[DOTNET,f'runtime/gs-foundation/{directory}/bin/tests/{config}/net8.0/GsFoundation.{module}.Tests.dll']+([] if mode=='normal' else [mode])
     output=run(cmd,folder,log,env);match=re.search(r'RESULT scenarios=(\d+) assertions=(\d+)',output)
     if match:
      counts=tuple(map(int,match.groups()))
      if module!='SetupSend.LinuxX64':assert counts=={'TransportBuffer':(11,200380),'SetupPayload':(11,79851)}[module]
      runs.append({'module':module,'configuration':config,'mode':mode,'scenarios':counts[0],'assertions':counts[1]})
     else:
      match=re.search(r'RESULT isolatedBindingMode=([^ ]+) assertions=(\d+)',output);assert match
      runs.append({'module':module,'configuration':config,'mode':mode,'assertions':int(match[2])})
     print(profile+' '+module+' '+config+' '+mode+' '+match.group(),flush=True)
  (EVIDENCE/(profile+'.txt')).write_text('\n'.join(log));records.append({'profile':profile,'sources':copied,'runs':runs})
 records.sort(key=lambda r:profiles.index(r['profile']))
 (EVIDENCE/'snapshot-validation.json').write_text(json.dumps({'profiles':records,'originalExecuted':False,'onlyOwnLoopback':True},indent=2)+'\n')
if __name__=='__main__':main()
