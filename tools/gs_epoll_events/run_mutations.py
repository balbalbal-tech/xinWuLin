#!/usr/bin/env python3
"""Twelve bounded compiled mutations in one private source-only temporary copy."""
import json,os,subprocess,tempfile
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'docs/gs-foundation/epoll-events/evidence'
L='server/GS/SetupSendLinuxX64/New_LinuxEpollEvents.cs'
CASES=[
 ('capacity_collapsed_to_requested',L,[('int capacity = checked(Count + Math.Max(Count, added));','int capacity = requested;')]),
 ('equal_resize_erases_old_events',L,[('if (requested <= Count) { Count = requested; return; }','if (requested <= Count) { Storage.AsSpan(0, requested).Clear(); Count = requested; return; }')]),
 ('unused_capacity_claimed_known',L,[('nextKnown.AsSpan(Count * 12, added * 12).Fill(1);','nextKnown.AsSpan().Fill(1);')]),
 ('scratch_count_becomes_native_n',L,[('if (wait.Result >= 0) acceptor.container.NewObserveReturnedEvents(wait.Result);','if (wait.Result >= 0) { acceptor.container.Count = wait.Result; acceptor.container.NewObserveReturnedEvents(wait.Result); }')]),
 ('returned_knownness_after_probe',L,[('if (wait.Result >= 0) acceptor.container.NewObserveReturnedEvents(wait.Result);\n            probe?.Inject(NewEpollEventFault.AfterWaitReturned);','probe?.Inject(NewEpollEventFault.AfterWaitReturned);\n            if (wait.Result >= 0) acceptor.container.NewObserveReturnedEvents(wait.Result);')]),
 ('native_maxevents_forced_one',L,[('Wait(descriptor, first, maximum, 0);','Wait(descriptor, first, 1, 0);')]),
 ('second_row_repeats_first_key',L,[('rows[sourceCount].Key = acceptor.container.Storage[i].Key;','rows[sourceCount].Key = acceptor.container.Storage[0].Key;')]),
 ('release_admission_enters_cleanup_catch','server/GS/SetupSendLinuxX64/New_LinuxFormalAccept.cs',[('            NewRequireNoEventBorrow(); // NEW admission before retirement and cleanup catch.\n','')]),
 ('native_accept_ignores_active_event','server/GS/SetupSendLinuxX64/NewLinuxAcceptCandidate.cs',[('            NewRequireNoEventBorrow(); // NEW exclusive event scope, before native accept.\n','')]),
 ('foreign_generation_not_checked',L,[('if (generation != Generation) return NewEpollEventObservation.ForeignGeneration;','if (generation == long.MinValue) return NewEpollEventObservation.ForeignGeneration;')]),
 ('ended_scope_can_still_read',L,[('RequireThread(); ObjectDisposedException.ThrowIf(ended, this);\n            if (!ReferenceEquals(acceptor.newActiveEventScope, this)) throw new InvalidOperationException("Foreign event scope.");','RequireThread(); // mutant: expired scope identity is ignored')]),
 ('borrow_dispose_consumes_installed_owners',L,[('            // Never RetireAll, DEL, source Release or installed-owner Dispose.','            if (acceptor.newFormalStates is not null)\n                foreach (var state in acceptor.newFormalStates)\n                    if (state is not null && !state.Released) acceptor.NewReleaseInstalled(state);')])]
def main():
 dotnet=os.environ.get('DOTNET','dotnet');rows=[];(ROOT/'runtime').mkdir(exist_ok=True)
 with tempfile.TemporaryDirectory(prefix='epoll-events-mutants-',dir=ROOT/'runtime') as temp:
  root=Path(temp)
  for folder in ['server/GS/AsyncStream','server/GS/TransportBuffer','server/GS/SetupPayload','server/GS/SocketStartup','server/GS/SetupSendLinuxX64','tests/GsFoundation.EpollEvents']:
   for p in (ROOT/folder).iterdir():
    if p.suffix in ['.cs','.csproj']:
     q=root/p.relative_to(ROOT);q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes())
  controlBuild=subprocess.run([dotnet,'build','tests/GsFoundation.EpollEvents/GsFoundation.EpollEvents.Tests.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=120)
  (OUT/'mutation-control-build.txt').write_text(controlBuild.stdout)
  if controlBuild.returncode:raise RuntimeError('normal private control build failed')
  controlRun=subprocess.run([dotnet,'runtime/gs-foundation/epoll-events/bin/tests/Release/net8.0/GsFoundation.EpollEvents.Tests.dll'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=120)
  (OUT/'mutation-control-tests.txt').write_text(controlRun.stdout)
  if controlRun.returncode:raise RuntimeError('normal private control run failed')
  (OUT/'mutation-control-result.json').write_text(json.dumps({'buildExit':0,'runExit':0,'summary':controlRun.stdout.strip().splitlines()[-1]},indent=2)+'\n')
  print('NORMAL private source-only control:',controlRun.stdout.strip().splitlines()[-1],flush=True)
  with (OUT/'mutation-run.txt').open('w') as log:
   for name,path,replacements in CASES:
    p=root/path;before=p.read_text();after=before
    for old,new in replacements:
     if after.count(old)!=1:raise ValueError('nonunique mutation anchor '+name)
     after=after.replace(old,new)
    p.write_text(after)
    try:
     build=subprocess.run([dotnet,'build','tests/GsFoundation.EpollEvents/GsFoundation.EpollEvents.Tests.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=120)
     log.write(name+'\n'+build.stdout);log.flush()
     if build.returncode:raise RuntimeError('build failure is not detection: '+name)
     run=subprocess.run([dotnet,'runtime/gs-foundation/epoll-events/bin/tests/Release/net8.0/GsFoundation.EpollEvents.Tests.dll'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=120)
     log.write(run.stdout);log.flush();rows.append({'name':name,'compiled':True,'runExit':run.returncode,'terminalOutput':run.stdout.strip().splitlines()[-12:]})
     (OUT/'mutation-progress.json').write_text(json.dumps(rows,indent=2)+'\n');print(name,'compiled; run exit',run.returncode,flush=True)
     if run.returncode==0:raise RuntimeError('mutation survived: '+name)
    finally:p.write_text(before)
 (OUT/'compiled-mutations.json').write_text(json.dumps({'qualification':'Review actual terminal errors before classifying. No compiler failure, timeout or unrelated environment error counts as detection.','rows':rows},indent=2)+'\n')
if __name__=='__main__':main()
