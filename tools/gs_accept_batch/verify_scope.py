#!/usr/bin/env python3
"""Exact candidate scope and bounded source invariants; no runtime execution."""
import hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/accept-batch'
L='server/GS/SetupSendLinuxX64/';A='server/GS/AsyncStream/'
def need(value,message):
 if not value:raise ValueError(message)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def checks(texts):
 batch=texts[L+'New_LinuxAcceptBatch.cs'];field=texts[A+'New_AsyncBatchField98.cs']
 need('return acceptor.NewAcceptFormal(out pendingCurrent, observation);' in batch,'actual acquisition writes directly into reserved holder')
 need('batch.NewSourceCount < capacity && batch.NewAcceptedThisCall < scope.SourceLimit08' in batch,'independent output/source08 bounds')
 need('acceptor.field40 is null' in batch and 'field40 is not int value' in batch and '?? 0' not in batch,'Known source40, never default substitution')
 need('stream.NewStoreInstalledBatchValue98(access.ActualCandidateIdentity, value)' in batch,'actual source40 argument')
 need('body.NewInstalledOwnership is null' in field and 'body.Recovered_ReferenceCountAt20 != 1' in field and 'body.NewResourceRelease != NewAsyncReleaseProgress.None' in field,'same actual installed sole reference')
 need('body.Recovered_StoreBatchValueAt98(sourceValue);' in field and 'Recovered_ValueAt98 = unchecked((uint)value);' in field and 'Wrote(0x98, 4, unchecked((uint)value));' in field,'actual DWORD/body knownness store')
 order=['pendingCurrent.NewApplyAcceptorBatchField98(acceptor)','rows[index].Flags = 0x800000','rows[index].BodyBinding = body','owners[index] = pendingCurrent','pendingCurrent = null','acceptedThisCall++','sourceCount++']
 positions=[batch.index(x) for x in order];need(positions==sorted(positions),'actual setter/source row/local clear/count order')
 tail=batch[batch.index('owners[index] = pendingCurrent'):batch.index('sourceCount++;')]
 need('Inject' not in tail and 'new ' not in tail and 'Dispose' not in tail,'nonthrowing reserved append tail')
 rollback=batch[batch.index('internal Exception? NewRollbackAll'):batch.index('private void TryRelease')]
 need(rollback.index('TryRelease(ref pendingCurrent')<rollback.index('while (sourceCount > 0)'),'uncounted current released first')
 need(rollback.index('int index = --sourceCount;')<rollback.index('rows[index].Flags = 0;')<rollback.index('rows[index].BodyBinding = null;')<rollback.index('TryRelease(ref owners[index]'),'source reverse clear-before-Release order')
 release=batch[batch.index('private void TryRelease'):batch.index('private void RequirePublished')]
 need('holder.Dispose();' in release and 'holder = null;' in release and 'first ??= failure;' in release,'real Dispose with retained failed holder')
 need('throw;' not in release,'cleanup continues after a failed owner')
 need('owner = owners[index]; owners[index] = null;' in batch,'take consumes exact owning slot')
 need('if (cleanup is not null) throw cleanup;' in batch,'NEW cleanup error cannot mint source0')
 need('if (result == -2) break;' in batch,'helper exhaustion is source success')
 need('newActiveAcceptBatchScope is not null' in texts[L+'Recovered_KG_SocketServerAcceptor.cs'],'same-thread shutdown guard')
 for text in [batch,field]:
  need(all(x not in text for x in ['DllImport','epoll_wait','Func<','Action<','.NewStateForTest','.NewBodyForTest','~NewLinuxOwnedAcceptBatch']),'no native/callback/test-getter/finalizer shortcut')
 return 6
def main():
 baseline=json.loads((DOC/'baseline.json').read_text());texts={};changed=[]
 for row in baseline['dependencies']:
  path=row['path'];need(sha(DOC/'before'/path)==row['sha256'],'before pin '+path)
  if sha(ROOT/path)!=row['sha256']:changed.append(path)
  if path.endswith('.cs'):texts[path]=(ROOT/path).read_text()
 need(set(changed)==set(baseline['permittedProductionEdits']) and len(changed)==2,'exact two shared files')
 owner=L+'New_LinuxInstalledAsyncOwner.cs';old=(DOC/'before'/owner).read_text()
 need(texts[owner]==old.replace('public sealed class NewLinuxInstalledAsyncOwner : IDisposable','public sealed partial class NewLinuxInstalledAsyncOwner : IDisposable'),'owner declaration only')
 acceptor=L+'Recovered_KG_SocketServerAcceptor.cs';old=(DOC/'before'/acceptor).read_text()
 need(texts[acceptor]==old.replace('if (newActiveEpollRegistrationSessions != 0) throw new InvalidOperationException("Cannot dispose acceptor while an epoll registration session is active.");','if (newActiveEpollRegistrationSessions != 0 || newActiveAcceptBatchScope is not null) throw new InvalidOperationException("Cannot dispose acceptor while a registration or accept-batch scope is active.");'),'one active-batch guard only')
 added={A+'New_AsyncBatchField98.cs',L+'New_LinuxAcceptBatch.cs'};base={x['path'] for x in baseline['dependencies']}
 need({p.relative_to(ROOT).as_posix() for p in (ROOT/'server/GS').rglob('*.cs')} - base==added,'exact two new files')
 for path in added:texts[path]=(ROOT/path).read_text()
 groups=checks(texts)
 cases=[(L+'New_LinuxAcceptBatch.cs','out pendingCurrent, observation','out var lost, observation'),(L+'New_LinuxAcceptBatch.cs','batch.NewAcceptedThisCall < scope.SourceLimit08','batch.NewAcceptedThisCall < capacity'),(A+'New_AsyncBatchField98.cs','body.Recovered_StoreBatchValueAt98(sourceValue);',''),(L+'New_LinuxAcceptBatch.cs','owner = owners[index]; owners[index] = null;','owner = owners[index];'),(L+'New_LinuxAcceptBatch.cs','if (cleanup is not null) throw cleanup;',''),(L+'New_LinuxAcceptBatch.cs','if (result == -2) break;','if (result == -2) return 0;')]
 for path,old,new in cases:
  bad=dict(texts);need(old in bad[path],'negative anchor');bad[path]=bad[path].replace(old,new,1)
  try:checks(bad)
  except ValueError:pass
  else:raise ValueError('static negative survived')
 print(json.dumps({'sourceGroups':groups,'staticNegatives':len(cases),'beforeFiles':len(baseline['dependencies']),'shared':2,'new':2,'oldTestsChanged':False,'originalExecuted':False},sort_keys=True))
if __name__=='__main__':main()
