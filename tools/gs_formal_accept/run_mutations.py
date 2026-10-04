#!/usr/bin/env python3
"""Fourteen bounded compiled mutants in a private source-only temporary copy."""
import hashlib,json,os,shutil,subprocess,tempfile
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'docs/gs-foundation/formal-accept/evidence'
A='server/GS/AsyncStream/';N='server/GS/SetupSendLinuxX64/'
CASES=[
 ('setup_stops_instead_of_retry',N+'New_LinuxFormalAccept.cs', [('candidate.Dispose(); state.SourceCallerDescriptor = -1; state.Candidate = null;\n                        continue;','candidate.Dispose(); state.SourceCallerDescriptor = -1; state.Candidate = null;\n                        return -1;')]),
 ('native_add_operation_changed',N+'New_EpollCandidateControl.cs',[('Control(epoll, 1, descriptor, ref item)','Control(epoll, 2, descriptor, ref item)')]),
 ('body_authority_marker_omitted',A+'New_InstalledAsyncOwnership.cs',[('body.NewInstalledOwnership = authority;','// mutant: body authority marker omitted')]),
 ('old_candidate_public_close_allowed',N+'NewLinuxAcceptCandidate.cs',[('if (!closed && newInstalledOwnership is not null) throw new InvalidOperationException("Candidate public close authority has transferred.");','// mutant: old public close guard omitted')]),
 ('old_live_body_session_allowed',A+'New_AsyncResourceSession.cs',[('if (newTransferredAway) throw new InvalidOperationException("Resource session transferred its authority.");','if (newTransferredAway && ended) throw new InvalidOperationException("Mutant only refuses after end.");')]),
 ('old_live_candidate_access_allowed',N+'New_AsyncCandidateAccess.cs',[('if (newTransferredAway) throw new InvalidOperationException("Candidate access transferred its authority.");','if (newTransferredAway && ended) throw new InvalidOperationException("Mutant only refuses after end.");')]),
 ('old_live_registration_allowed',N+'New_EpollRegistration.cs',[('if (newPublicationCommitted) throw new InvalidOperationException("Registration session transferred its authority.");','// mutant: old registration revocation omitted\n')]),
 ('success_epilogue_retires_installed',N+'New_EpollRegistration.cs',[(' || record.State == NewEpollRegistrationState.Installed',''),('if (newCleanupState is null && !newPublicationCommitted) registry.RetireAll();','if (newCleanupState is null) registry.RetireAll();')]),
 ('rollback_return_journal_lost',N+'New_LinuxFormalAccept.cs',[('state.Rollback = NewFormalRollbackProgress.UnInitReturned;','state.Rollback = NewFormalRollbackProgress.NotStarted;')]),
 ('installed_lifetime_skips_release',N+'New_LinuxFormalAccept.cs',[('_ = state.Probe is null ? NewLinuxAsyncResourceRelease.Recovered_Release(stream, access) :\n                    NewLinuxAsyncResourceRelease.NewReleaseForTest(stream, access, state.Probe.Release);','_ = NewLinuxAsyncResourceCore.Recovered_UnInit(stream, access);')]),
 ('closed_acceptor_refuses_matching_cleanup',N+'New_LinuxInstalledAsyncOwner.cs',[('acceptor.NewRequireFormalState(state); state.RequireInstalled();','ObjectDisposedException.ThrowIf(acceptor.closed, acceptor);\n                acceptor.NewRequireFormalState(state); state.RequireInstalled();')]),
 ('source_reference_not_decremented',A+'New_AsyncResourceRelease.cs',[('Interlocked.Decrement(ref Recovered_ReferenceCountAt20)','Volatile.Read(ref Recovered_ReferenceCountAt20)')]),
 ('completed_root_budget_not_returned',N+'New_LinuxFormalAccept.cs',[('newFormalStates![state.Slot] = null;','// mutant: completed slot not returned')]),
 ('native_key_not_actual_binding',N+'New_EpollCandidateControl.cs',[('Key = checked((ulong)key)','Key = 0')])]
def main():
 dotnet=os.environ.get('DOTNET','dotnet');rows=[]
 (ROOT/'runtime').mkdir(exist_ok=True)
 with tempfile.TemporaryDirectory(prefix='formal-mutants-',dir=ROOT/'runtime') as temporary:
  root=Path(temporary)
  for directory in ['server/GS/AsyncStream','server/GS/TransportBuffer','server/GS/SetupPayload','server/GS/SocketStartup','server/GS/SetupSendLinuxX64','tests/GsFoundation.FormalAccept']:
   for p in (ROOT/directory).iterdir():
    if p.suffix in ['.cs','.csproj']:
     target=root/p.relative_to(ROOT);target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(p.read_bytes())
  with (OUT/'mutation-run.txt').open('w') as log:
   for name,path,replacements in CASES:
    p=root/path;original=p.read_text();changed=original
    for old,new in replacements:
     if changed.count(old)!=1:raise ValueError('non-unique mutation anchor '+name)
     changed=changed.replace(old,new)
    p.write_text(changed)
    try:
     build=subprocess.run([dotnet,'build','tests/GsFoundation.FormalAccept/GsFoundation.FormalAccept.Tests.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=120)
     log.write(name+'\n'+build.stdout);log.flush()
     if build.returncode:raise RuntimeError('compile failure is not a detected mutant: '+name)
     run=subprocess.run([dotnet,'runtime/gs-foundation/formal-accept/bin/tests/Release/net8.0/GsFoundation.FormalAccept.Tests.dll'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=120)
     log.write(run.stdout);log.flush()
     row={'name':name,'changedFile':path,'compiled':True,'runExit':run.returncode,'sourceSha256':hashlib.sha256(changed.encode()).hexdigest(),'terminalOutput':run.stdout.strip().splitlines()[-8:]};rows.append(row)
     print(name,'compiled; run exit',run.returncode,flush=True)
     if run.returncode==0:raise RuntimeError('surviving mutant: '+name)
    finally:p.write_text(original)
 (OUT/'compiled-mutations.json').write_text(json.dumps({'qualification':'Compiled nonzero exits; terminal errors may be cleanup refusals masking an earlier assertion. No compile failure or timeout counts as detection.','rows':rows},indent=2)+'\n')
if __name__=='__main__':main()
