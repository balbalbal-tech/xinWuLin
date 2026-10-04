#!/usr/bin/env python3
"""Finite real own-code mutants. Neither build failures nor timeouts are kills."""
import hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/accept-candidate';DOTNET=os.environ.get('DOTNET','dotnet');P='server/GS/SetupSendLinuxX64/NewLinuxAcceptCandidate.cs'
MUTANTS=[
 ('repeat_candidate_retirement','if (closed) return;','// mutant omits the closed guard'),
 ('missing_install','if (descriptor != -1) Marshal.InitHandle(owned.handle, (nint)descriptor);','// mutant omits installation'),
 ('observer_before_install','if (descriptor != -1) Marshal.InitHandle(owned.handle, (nint)descriptor);','if (descriptor != -1) { observation?.AfterInstallation(owned.handle, address, length); Marshal.InitHandle(owned.handle, (nint)descriptor); }'),
 ('nonowning_wrapper','private readonly SafeSocketHandle handle = new();','private readonly SafeSocketHandle handle = new(-1, false);'),
 ('second_owning_wrapper','owned.socket = new Socket(owned.handle);','owned.socket = new Socket(new SafeSocketHandle(owned.handle.DangerousGetHandle(), true));'),
 ('wrapper_forces_nonblocking','owned.socket = new Socket(owned.handle);','owned.socket = new Socket(owned.handle); owned.socket.Blocking = false;'),
 ('omit_handle_disposal','                handle.Dispose();','                // mutant omits same-handle disposal'),
 ('accepts_bad_length','length != 16 || address.Family != 2','length == uint.MaxValue || address.Family != 2'),
 ('accepts_bad_family','length != 16 || address.Family != 2','length != 16 || address.Family == ushort.MaxValue'),
 ('wouldblock_is_fatal','error == 11 ? NewAcceptErrorDisposition.WouldBlock','error == 12 ? NewAcceptErrorDisposition.WouldBlock'),
 ('eintr_is_fatal','error == 4 ? NewAcceptErrorDisposition.Retry','error == 5 ? NewAcceptErrorDisposition.Retry'),
 ('wrong_native_buffer_length','address = default; length = 16;','address = default; length = 8;'),
 ('nonzero_native_buffer','address = default; length = 16;','address = new NewNativePeer { Zero = 1 }; length = 16;'),
 ('different_acceptor_lock','lock (gate)\n        {\n            ObjectDisposedException.ThrowIf(closed, this);','lock (new object())\n        {\n            ObjectDisposedException.ThrowIf(closed, this);'),
]
def main():
 paths=[r['path'] for r in json.loads((DOC/'baseline.json').read_text())['files']]+[P,'tests/GsFoundation.AcceptCandidate/Program.cs','tests/GsFoundation.AcceptCandidate/GsFoundation.AcceptCandidate.Tests.csproj'];results=[]
 for name,before,after in MUTANTS:
  folder=ROOT/'runtime/gs-foundation/accept-candidate/mutations'/name;folder.mkdir(parents=True,exist_ok=True)
  for path in paths:
   dst=folder/path;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/path,dst)
  p=folder/P;t=p.read_text();assert t.count(before)==1,(name,t.count(before));p.write_text(t.replace(before,after))
  build=subprocess.run([DOTNET,'build','tests/GsFoundation.AcceptCandidate/GsFoundation.AcceptCandidate.Tests.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false'],cwd=folder,capture_output=True,text=True,timeout=120);assert build.returncode==0,build.stdout+build.stderr
  run=subprocess.run([DOTNET,'runtime/gs-foundation/accept-candidate/bin/tests/Release/net8.0/GsFoundation.AcceptCandidate.Tests.dll'],cwd=folder,capture_output=True,text=True,timeout=30);output=run.stdout+run.stderr;assert run.returncode!=0 and 'Unhandled exception. System.Exception:' in output,(name,output)
  results.append({'name':name,'path':P,'before':before,'after':after,'sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'compiled':True,'killedByAssertion':True,'result':output.replace(str(folder),'<mutant>')});print('PASS killed '+name,flush=True)
 (DOC/'evidence/compiled-mutations.json').write_text(json.dumps({'mutants':results,'compileErrorsCountAsKill':False,'timeoutsCountAsKill':False,'originalExecuted':False},indent=2)+'\n')
if __name__=='__main__':main()
