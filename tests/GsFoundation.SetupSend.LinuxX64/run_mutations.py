#!/usr/bin/env python3
"""Finite compiled own-code mutants. Real IO remains exclusively own loopback."""
import hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/setup-send-linux-x64';DOTNET=os.environ.get('DOTNET','dotnet')
B='server/GS/TransportBuffer/Recovered_KgBufferAllocator.cs';P='server/GS/SetupPayload/Recovered_Mode0SetupProducer.cs'
N='server/GS/SetupSendLinuxX64/NewLinuxSend44.cs';S='server/GS/SetupSendLinuxX64/Recovered_LinuxMode0SetupSender.cs';L='server/GS/SetupSendLinuxX64/NewPinnedSystemLibc.cs'
FILES=[r['path'] for r in json.loads((DOC/'baseline.json').read_text())['files'] if r['path']!='server/Jianxia2.Server.csproj']
FILES += [str(p.relative_to(ROOT)) for directory in [ROOT/'server/GS/SetupSendLinuxX64',ROOT/'tests/GsFoundation.SetupSend.LinuxX64'] for p in directory.glob('*') if p.suffix in ('.cs','.csproj')]
MUTANTS=[
 ('copied_envelope_instead_of_actual_backing',B,'return bytes.AsSpan(6, 44);','return bytes.AsSpan(6, 44).ToArray();'),
 ('allocator_wrong_thread_guard_removed',B,'Environment.CurrentManagedThreadId != threadId','Environment.CurrentManagedThreadId == 0'),
 ('producer_wrong_thread_guard_removed',P,'Environment.CurrentManagedThreadId != threadId','Environment.CurrentManagedThreadId == 0'),
 ('allocator_writer_guard_removed',B,'if (newActiveMode0Borrows != 0) throw new InvalidOperationException("Cannot write while this allocator has a synchronous mode0 borrow.");','// MUTANT permits reentrant writing.'),
 ('borrow_budget_guard_removed',B,'if (newActiveMode0Borrows >= Budget.Buffers)','if (newActiveMode0Borrows < 0)'),
 ('owner_dispose_guard_removed',P,'if (newActiveSetupBorrows != 0) throw new InvalidOperationException("Cannot dispose producer during a synchronous setup borrow.");','// MUTANT permits owner disposal.'),
 ('states_not_committed',P,'outputs = temporary.ReadStates();','_ = temporary.ReadStates();'),
 ('temporary_not_released',P,'try { owner.NewRelease(payload!); }','try { /* MUTANT leaks actual temporary. */ }'),
 ('borrow_guard_not_decremented',P,'owner.newActiveSetupBorrows--;','// MUTANT retains active borrow guard.'),
 ('partial_progress_ends_early',N,'offset += checked((int)sent);','offset += checked((int)sent); if (offset < bytes.Length) return 1;'),
 ('poll_timeout_treated_success',N,'if (pollResult == 0) return 0;','if (pollResult == 0) return 1;'),
 ('poll_eintr_not_retried',N,'if (pollResult < 0) { if (error == 4) continue; return -1; }','if (pollResult < 0) { return -1; }'),
 ('send_eagain_retried',N,'if (sent < 0) { if (error == 4) continue; return -1; }','if (sent < 0) { if (error == 4 || error == 11) continue; return -1; }'),
 ('send_zero_treated_success',N,'if (sent == 0) return -1;','if (sent == 0) return 1;'),
 ('raw_error_mapped_setup_success',S,'== 1 ? 1 : 0;','== 1 ? 1 : 1;'),
 ('unrelated_library_hijacked',L,'name == "libc.so.6" ? handle : 0;','name == "libc.so.6" ? handle : handle;'),
 ('wrong_libc_identity_refused',L,'9792e3cbb541c8f44c7acf5f14f4022ea62998ecc787d326bed4d8b6547dfd92','0792e3cbb541c8f44c7acf5f14f4022ea62998ecc787d326bed4d8b6547dfd92'),
 ('missing_libc_export_refused',L,'NativeLibrary.GetExport(opened, "send")','NativeLibrary.GetExport(opened, "NEW_TEST_EXPORT_ABSENT")'),
]
def main():
 out=ROOT/'runtime/gs-foundation/setup-send-linux-x64/mutations';out.mkdir(parents=True,exist_ok=True);results=[]
 for name,path,before,after in MUTANTS:
  source=(ROOT/path).read_text();assert source.count(before)==1,(name,source.count(before));trial=out/name;trial.mkdir(exist_ok=True)
  for p in FILES:
   d=trial/p;d.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/p,d)
  (trial/path).write_text(source.replace(before,after))
  build=subprocess.run([DOTNET,'build','tests/GsFoundation.SetupSend.LinuxX64/GsFoundation.SetupSend.LinuxX64.Tests.csproj','-c','Release','-p:UseSharedCompilation=false','-m:1'],cwd=trial,capture_output=True,text=True,timeout=90)
  if build.returncode:raise RuntimeError(name+' failed to compile, not a killed executable mutant\n'+build.stdout+build.stderr)
  env=os.environ.copy();env.pop('GS_SETUP_SEND_EVIDENCE',None)
  executed=subprocess.run([DOTNET,'runtime/gs-foundation/setup-send-linux-x64/bin/tests/Release/net8.0/GsFoundation.SetupSend.LinuxX64.Tests.dll'],cwd=trial,env=env,capture_output=True,text=True,timeout=20)
  if executed.returncode==0:raise RuntimeError('SURVIVED '+name)
  diagnostic=next((x.strip() for x in (executed.stdout+executed.stderr).splitlines() if 'Exception:' in x),'nonzero executable result')
  results.append({'name':name,'compiled':True,'exitCode':executed.returncode,'diagnostic':diagnostic});print('KILLED '+name,flush=True)
 artifact={'sourceSha256':{p:hashlib.sha256((ROOT/p).read_bytes()).hexdigest() for p in [B,P,N,S,L]},'count':len(results),'allCompiledAndKilled':True,'ownLoopbackOnly':True,'originalExecuted':False,'results':results}
 (DOC/'evidence/compiled-mutations.json').write_text(json.dumps(artifact,indent=2)+'\n')
if __name__=='__main__':main()
