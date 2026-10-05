#!/usr/bin/env python3
"""Exact five production deltas, one reversible fixture delta and narrow invariants."""
import hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/epoll-events'
L='server/GS/SetupSendLinuxX64/';A='server/GS/AsyncStream/'
def need(value,message):
 if not value:raise ValueError(message)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def invariants(texts):
 s=texts[L+'New_LinuxEpollEvents.cs'];body=texts[A+'New_AsyncEventBorrow.cs']
 need('int capacity = checked(Count + Math.Max(Count, added));' in s and 'Storage.Length > 62' in s,'source growth and NEW backing budget')
 need('if (requested <= Count) { Count = requested; return; }' in s,'shrink/equal retain bytes')
 need('nextKnown.AsSpan(Count * 12, added * 12).Fill(1);' in s and 'Storage.AsSpan(0, Count).CopyTo(next);' in s,'new-tail knownness and actual copied prefix')
 need('private static extern unsafe int Wait(int epoll, NewNativeEpollEvent* events, int maxevents, int timeout);' in s and 'Wait(descriptor, first, maximum, 0);' in s,'real packed pointer/timeout0 ABI')
 native=s[s.index('internal static unsafe void Read'):s.index('internal enum NewEpollEventObservation')]
 order=['DangerousAddRef','fixed (','NewBeginKernelWrite','journal.Started = true','int returned = Wait','Marshal.GetLastPInvokeError','journal.Result = returned','journal.Returned = true','DangerousRelease']
 positions=[native.index(t) for t in order];need(positions==sorted(positions) and 'Inject' not in native,'short borrow and immediate journal without observer')
 read=s[s.index('internal int Recovered_ReadFresh'):s.index('internal int Count {')]
 need('acceptor.container.Count =' not in read,'logical count never becomes nativeN')
 need(read.index('NewNativeEpollWait.Read')<read.index('NewObserveReturnedEvents')<read.index('Inject(NewEpollEventFault.AfterWaitReturned)'),'known successful native prefix precedes fault checkpoint')
 need(read.index('rows[sourceCount].Flags =')<read.index('rows[sourceCount].Key =')<read.index('sourceCount++;'),'source output prefix order')
 need('rows[sourceCount].Key = acceptor.container.Storage[i].Key;' in read and 'if (wait.Result < 0) { sourceReturn = 0; return 0; }' in read,'real per-entry data and source negative result')
 need('ReferenceEquals(borrowed[index], record)' in s and 'ObjectDisposedException.ThrowIf(ended, this)' in s and 'ReferenceEquals(acceptor.newActiveEventScope, this)' in s,'same active event token')
 need('if (generation != Generation)' in s and 'generationRetired || EpollOwner.IsClosed || EpollOwner.IsInvalid' in s and 'state.PendingFailure' in s,'actual generation/live-root checks')
 need('record.State != NewEpollRegistrationState.Installed' in s and 'NewRequireLiveEvent(state.Ownership' in s and 'body.NewInspectLiveEvent(state.Ownership' in s,'same installed candidate and actual body validation')
 need('body.NewResourceRelease != NewAsyncReleaseProgress.None' in body and 'body.Recovered_ReferenceCountAt20 != 1' in body and 'ReferenceEquals(body.Recovered_DataAt68, buffers.NewGetDataIdentity' in body,'actual resource/ref/data identity')
 dispose=s[s.index('        public void Dispose()'):s.index('        internal sealed class NewBorrowedEpollEvent')]
 need('ended = true;' in dispose and 'newActiveEpollRegistrationSessions--' in dispose and 'Monitor.Exit(acceptor.gate)' in dispose,'actual scope retirement/unlock')
 executable='\n'.join(line.split('//')[0] for line in dispose.splitlines())
 need(all(x not in executable for x in ['Retire','Release','UnInit','registry.','Owner.Dispose']),'borrow Dispose has no ownership cleanup')
 release=texts[L+'New_LinuxFormalAccept.cs'];release=release[release.index('internal void NewReleaseInstalled'):release.index('internal IPEndPoint NewCopyInstalledEndpoint')]
 need(release.index('NewRequireNoEventBorrow();')<release.index('try')<release.index('registration.NewRetireInstalled'),'admission before retirement and PendingFailure catch')
 accept=texts[L+'NewLinuxAcceptCandidate.cs'];need(accept.index('NewRequireNoEventBorrow();')<accept.index('NewPinnedSystemLibc.EnsureAcceptExport()'),'raw accept refuses before native action')
 need(all(x not in s+body for x in ['Func<','Action<','delegate ','~NewEpollEventScope','.NewStateForTest','.NewSnapshotForTest','.NewBodyForTest']),'no callback/finalizer/test-state shortcut')
 return 8
def main():
 b=json.loads((DOC/'baseline.json').read_text());texts={};changed=[]
 for row in b['dependencies']:
  need(sha(DOC/'before'/row['path'])==row['sha256'],'before pin '+row['path'])
  if sha(ROOT/row['path'])!=row['sha256']:changed.append(row['path'])
  if row['path'].endswith('.cs'):texts[row['path']]=(ROOT/row['path']).read_text()
 expected=set(b['permittedProductionEdits'])|{b['permittedOldTestEdit']['path']};need(set(changed)==expected,'exact5 shared and1 test delta')
 deltas={
 L+'Recovered_KG_SocketServerAcceptor.cs':[('internal sealed class NewAcceptorContainer','internal sealed partial class NewAcceptorContainer'),('internal nint[] Storage = [];','internal NewNativeEpollEvent[] Storage = [];')],
 L+'NewPinnedSystemLibc.cs':[('    private nint Resolve(string name)','    internal static void EnsureEpollWaitExport() => _ = NativeLibrary.GetExport(Bound.Value.handle, "epoll_wait");\n    private nint Resolve(string name)')],
 L+'New_EpollRegistration.cs':[('internal sealed class NewEpollRegistry','internal sealed partial class NewEpollRegistry')],
 L+'New_LinuxFormalAccept.cs':[('            NewRequireFormalState(state); state.RequireInstalled();\n            try','            NewRequireNoEventBorrow(); // NEW admission before retirement and cleanup catch.\n            NewRequireFormalState(state); state.RequireInstalled();\n            try')],
 L+'NewLinuxAcceptCandidate.cs':[('            if (listener is null) throw new InvalidOperationException("No owned listener.");','            NewRequireNoEventBorrow(); // NEW exclusive event scope, before native accept.\n            if (listener is null) throw new InvalidOperationException("No owned listener.");')]}
 for path,changes in deltas.items():
  old=(DOC/'before'/path).read_text()
  for before,after in changes:need(old.count(before)==1,'unique shared anchor');old=old.replace(before,after)
  need(texts[path]==old,'shared body exceeded scope '+path)
 delta=json.loads((DOC/'evidence/old-test-delta.json').read_text());path=delta['path'];old=(DOC/'before'/path).read_text();need(old.count(delta['old'])==1 and old.replace(delta['old'],delta['new'])==texts[path],'reversible exact two-line fixture delta')
 new={L+'New_LinuxEpollEvents.cs',A+'New_AsyncEventBorrow.cs'};base={x['path'] for x in b['dependencies']}
 need({p.relative_to(ROOT).as_posix() for p in (ROOT/'server/GS').rglob('*.cs')}-base==new,'exact two new production files')
 for path in new:texts[path]=(ROOT/path).read_text()
 groups=invariants(texts)
 negatives=[(L+'New_LinuxEpollEvents.cs','Count + Math.Max(Count, added)','requested'),(L+'New_LinuxEpollEvents.cs','nextKnown.AsSpan(Count * 12, added * 12).Fill(1);','nextKnown.AsSpan().Fill(1);'),(L+'New_LinuxEpollEvents.cs','Wait(descriptor, first, maximum, 0);','Wait(descriptor, first, maximum, 1);'),(L+'New_LinuxEpollEvents.cs','rows[sourceCount].Key = acceptor.container.Storage[i].Key;','rows[sourceCount].Key = acceptor.container.Storage[0].Key;'),(L+'New_LinuxEpollEvents.cs','if (generation != Generation)','if (generation == 0)'),(A+'New_AsyncEventBorrow.cs','body.Recovered_ReferenceCountAt20 != 1','body.Recovered_ReferenceCountAt20 < 0'),(L+'New_LinuxFormalAccept.cs','NewRequireNoEventBorrow();',''),(L+'New_LinuxEpollEvents.cs','ReferenceEquals(borrowed[index], record)','true')]
 for path,before,after in negatives:
  bad=dict(texts);need(before in bad[path],'negative anchor');bad[path]=bad[path].replace(before,after,1)
  try:invariants(bad)
  except ValueError:pass
  else:raise ValueError('static negative survived')
 print(json.dumps({'sourceGroups':groups,'staticNegatives':len(negatives),'beforeFiles':len(b['dependencies']),'productionShared':5,'productionNew':2,'oldTestDeltas':1,'projectChanges':0,'originalExecuted':False},sort_keys=True))
if __name__=='__main__':main()
