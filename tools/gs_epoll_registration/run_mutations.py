#!/usr/bin/env python3
"""Bounded compiled ownership mutants in disposable source-only trees."""
import json,os,shutil,subprocess,tempfile
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/epoll-registration'
NATIVE='server/GS/SetupSendLinuxX64/New_EpollCandidateControl.cs';REGISTRY='server/GS/SetupSendLinuxX64/New_EpollRegistration.cs'
OWNER='server/GS/SetupSendLinuxX64/NewOwnedEpoll.cs';ACCEPTOR='server/GS/SetupSendLinuxX64/Recovered_KG_SocketServerAcceptor.cs'
MUTATIONS=[
 ('omit_actual_add',NATIVE,'int result = Control(epoll, 1, descriptor, ref item);','int result = 0; _ = item;',1),
 ('zero_kernel_userdata',NATIVE,'Key = checked((ulong)key)','Key = 0',1),
 ('omit_edge_trigger',NATIVE,'Events = 0x80000001','Events = 1',1),
 ('reuse_process_identity',REGISTRY,'return next;','return 1;',1),
 ('omit_body_reservation',REGISTRY,'NewEpollBodyAssociations.Add(record);','// omitted actual body reservation',1),
 ('omit_actual_delete',NATIVE,'int result = Control(epoll, 2, descriptor, ref unused);','int result = 0; _ = unused;',1),
 ('forget_failed_delete',NATIVE,'record.State = actual.Result == 0 ? NewEpollRegistrationState.RetiredRemoved : NewEpollRegistrationState.RetiredUncertain;','record.State = NewEpollRegistrationState.RetiredRemoved;',1),
 ('use_retired_candidate',NATIVE,'if (closed || handle.IsClosed)','if (closed && !closed)',1),
 ('retain_epoll_syscall_borrow',NATIVE,'if (epollHeld) record.Registry.EpollOwner.DangerousRelease();','// omitted syscall-borrow release',2),
 ('false_close_returned',OWNER,'internal bool CloseCallStarted, CloseReturned;','internal bool CloseCallStarted, CloseReturned = true;',1),
 ('decrement_source_on_retire',REGISTRY,'NewLinuxAcceptedCandidate? candidate = record.Candidate;','if (record.Body is KG_AsyncSocketStream source) source.Recovered_ReferenceCountAt20--;\n        NewLinuxAcceptedCandidate? candidate = record.Candidate;',1),
 ('permit_foreign_registry',REGISTRY,'if (!ReferenceEquals(record.Registry, this))','if (ReferenceEquals(record.Registry, null))',1),
 ('permit_reentrant_acceptor_close',ACCEPTOR,'if (newActiveEpollRegistrationSessions != 0)','if (newActiveEpollRegistrationSessions < 0)',1),
 ('omit_session_retirement',REGISTRY,'try { registry.RetireAll(); }','try { _ = registry.Generation; }',1),
]
def main():
 rows=[];dotnet=os.environ.get('DOTNET','dotnet');scratch=ROOT/'runtime/mutations';scratch.mkdir(parents=True,exist_ok=True)
 files=list((ROOT/'server').rglob('*.cs'))+list((ROOT/'server').rglob('*.csproj'))+list((ROOT/'tests/GsFoundation.EpollRegistration').glob('*.cs'))+list((ROOT/'tests/GsFoundation.EpollRegistration').glob('*.csproj'))
 for name,path,before,after,occurrences in MUTATIONS:
  with tempfile.TemporaryDirectory(prefix=name+'-',dir=scratch) as td:
   dest=Path(td)
   for p in files:
    q=dest/p.relative_to(ROOT);q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
   p=dest/path;s=p.read_text()
   if s.count(before)!=occurrences:raise ValueError('mutation occurrence mismatch '+name)
   p.write_text(s.replace(before,after,1))
   build=subprocess.run([dotnet,'build','tests/GsFoundation.EpollRegistration/GsFoundation.EpollRegistration.Tests.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false'],cwd=dest,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=90)
   if build.returncode:raise RuntimeError('mutant did not compile '+name+'\n'+build.stdout)
   run=subprocess.run([dotnet,'runtime/gs-foundation/epoll-registration/bin/tests/Release/net8.0/GsFoundation.EpollRegistration.Tests.dll'],cwd=dest,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=45)
   rows.append({'name':name,'path':path,'before':before,'after':after,'replaceFirstOfOccurrences':occurrences,'compiled':True,'exitCode':run.returncode,'nonzeroExit':run.returncode!=0,'output':run.stdout.replace(td,'<mutant>')[-6000:]})
   (DOC/'evidence/compiled-mutations.json').write_text(json.dumps({'criterion':'Successfully compiled mutant exits nonzero. Cleanup refusals may mask earlier assertions; no claim that every intended primary assertion is terminal. Compiler failure and timeout never count.','results':rows},indent=2)+'\n')
   print(name,'COMPILED',run.returncode,flush=True)
   if run.returncode==0:raise RuntimeError('mutant survived '+name)
 print('PASS',len(rows),'compiled nonzero exits; temporary source/build trees removed')
if __name__=='__main__':main()
