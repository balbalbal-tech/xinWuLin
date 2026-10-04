#!/usr/bin/env python3
"""Finite own-code compiled mutants; build errors/timeouts never count as kills."""
import hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/acceptor-startup';DOTNET=os.environ.get('DOTNET','dotnet')
A='server/GS/SetupSendLinuxX64/Recovered_KG_SocketServerAcceptor.cs';E='server/GS/SetupSendLinuxX64/NewOwnedEpoll.cs';L='server/GS/SocketStartup/Recovered_LinuxX64LoopbackListener.cs'
MUTANTS=[
 ('epoll_wrong_size',E,'EpollCreate(256)','EpollCreate(255)'),
 ('wrapper_after_acquisition',E,'        var owner = new NewOwnedEpoll(probe);\n        actualResult = EpollCreate(256);','        actualResult = EpollCreate(256);\n        var owner = new NewOwnedEpoll(probe);'),
 ('fd_zero_invalid',E,'handle == -1','handle == 0'),
 ('epoll_close_omitted',E,'int result = Close(descriptor);','int result = 0;'),
 ('invent_constructor_epoll_value',A,'field20, field40;','field20 = -1, field40;'),
 ('clear_drops_storage',A,'internal void Clear() => Count = 0;','internal void Clear() { Storage = []; Count = 0; }'),
 ('init_omits_clear',A,'candidate.container.Clear();','// mutant: omitted Clear'),
 ('field40_before_acquisition',A,'candidate.epoll = NewOwnedEpoll.Acquire','candidate.field40 = 0; candidate.epoll = NewOwnedEpoll.Acquire'),
 ('signal_refusal_bypassed',A,'probe?.RejectSigIgn == true || !Recovered_LinuxMode0SetupSender.NewSigIgnHasPipeIgnore(status)','status.Length < 0'),
 ('socket_failure_returns_success',A,'return 0; // Actual framework OS','return 1; // Actual framework OS'),
 ('nonblock_loses_factory_prefix',L,'if (!factoryReturned) sourceSlot.WriteFactoryFailure();','if (!factoryReturned || sourceSlot.Value.HasValue) sourceSlot.WriteFactoryFailure();'),
 ('factory_output_after_nonblock',L,'sourceSlot?.WriteFactoryOutput(checked((int)owned.Handle));','// mutant: output delayed'),
]
def main():
 paths=[r['path'] for r in json.loads((DOC/'baseline.json').read_text())['files']]+[A,E,'tests/GsFoundation.AcceptorStartup/Program.cs','tests/GsFoundation.AcceptorStartup/GsFoundation.AcceptorStartup.Tests.csproj']
 results=[]
 for name,path,before,after in MUTANTS:
  folder=ROOT/'runtime/gs-foundation/acceptor-startup/mutations'/name;folder.mkdir(parents=True,exist_ok=True)
  for p in paths:
   dest=folder/p;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/p,dest)
  p=folder/path;s=p.read_text();assert s.count(before)==1,(name,s.count(before));s=s.replace(before,after)
  if name=='factory_output_after_nonblock':s=s.replace('            owned.Blocking = false;','            owned.Blocking = false;\n            sourceSlot?.WriteFactoryOutput(checked((int)owned.Handle));')
  p.write_text(s)
  build=subprocess.run([DOTNET,'build','tests/GsFoundation.AcceptorStartup/GsFoundation.AcceptorStartup.Tests.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false'],cwd=folder,capture_output=True,text=True,timeout=120)
  assert build.returncode==0,build.stdout+build.stderr
  run=subprocess.run([DOTNET,'runtime/gs-foundation/acceptor-startup/bin/tests/Release/net8.0/GsFoundation.AcceptorStartup.Tests.dll'],cwd=folder,capture_output=True,text=True,timeout=30)
  output=run.stdout+run.stderr;assert run.returncode!=0 and 'Unhandled exception. System.Exception:' in output,(name,output)
  results.append({'name':name,'path':path,'before':before,'after':after,'mutantSha256':hashlib.sha256(p.read_bytes()).hexdigest(),'compiled':True,'killedByAssertion':True,'result':output.replace(str(folder),'<mutant>')});print('PASS killed '+name,flush=True)
 (DOC/'evidence/compiled-mutations.json').write_text(json.dumps({'mutants':results,'timeoutsCountAsKill':False,'compileErrorsCountAsKill':False,'originalExecuted':False},indent=2)+'\n')
if __name__=='__main__':main()
