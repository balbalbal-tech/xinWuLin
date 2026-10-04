#!/usr/bin/env python3
"""Pinned source scope, exact source bytes, and bounded textual invariants only."""
import argparse,hashlib,importlib.util,json,re,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/formal-accept'
A='server/GS/AsyncStream/';N='server/GS/SetupSendLinuxX64/'
SHARED={A+'New_UnpublishedAsyncArena.cs',A+'New_AsyncResourceSession.cs',N+'NewLinuxAcceptCandidate.cs',N+'New_AsyncCandidateAccess.cs',N+'New_EpollRegistration.cs'}
NEW={A+'New_InstalledAsyncOwnership.cs',N+'New_LinuxInstalledAsyncOwner.cs',N+'New_LinuxFormalAccept.cs'}
def check(ok,message):
 if not ok:raise ValueError(message)
def sha(data):return hashlib.sha256(data).hexdigest()
def code_checks(texts):
 f=texts[N+'New_LinuxFormalAccept.cs'];i=texts[N+'New_LinuxInstalledAsyncOwner.cs'];o=texts[A+'New_InstalledAsyncOwnership.cs'];e=texts[N+'New_EpollRegistration.cs'];a=texts[A+'New_UnpublishedAsyncArena.cs'];s=texts[A+'New_AsyncResourceSession.cs'];c=texts[N+'New_AsyncCandidateAccess.cs']
 order=['New_AcceptCandidate(', 'New_SendMode0SetupOnce(', 'newFormalArena.NewConstruct()', 'registration.AddUnpublished(', 'NewLinuxAsyncResourceCore.Recovered_Init(', 'registration.NewValidateTransfer(', 'stream.NewCommitInstalledTransfer(', 'owner = preparedOutput;']
 indexes=[f.index(x) for x in order];check(indexes==sorted(indexes),'fixed actual operation order')
 retry=f[f.index('if (setup != 1)'):f.index('NewFormalAcceptFault.AfterSetup')]
 retry=re.sub(r'//[^\n]*','',retry);check('candidate.Dispose();' in retry and 'continue;' in retry and 'return' not in retry,'setup failure closes and retries')
 check('return accepted == NewAcceptCandidateStatus.WouldBlock ? -2 : -1;' in f,'native source return domain')
 tail=f[f.index('// JOINT COMMIT:'):f.index('return 1;',f.index('// JOINT COMMIT:'))]
 tail=re.sub(r'//[^\n]*','',tail)
 check(all(x not in tail for x in ['new ','throw ','inspection','Dispose(', 'Inject(', 'Recovered_']),'no fallible joint commit operation')
 check('state.SourceCallerDescriptor = -1;' in tail and 'state.SourceInitializedLocal = true;' in tail,'source local observations separate from owners')
 check('if (newCleanupState is null && !newPublicationCommitted) registry.RetireAll();' in e,'success epilogue cannot retire')
 check('record.State == NewEpollRegistrationState.Installed) continue;' in e,'ordinary sessions preserve installed rows')
 check('NewRequireCreatingThread(); if (ended) return;' in s and 'newTransferredAway' in s and 'newTransferredAway' in c and 'newPublicationCommitted' in e,'old sessions revoke operation authority but can unlock')
 check('body.NewInstalledOwnership is not null ||' in a,'old public direct destruction blocked')
 known=a[a.index('public byte[] NewCopySourceKnownness'):a.index('private void RequireOwner')]
 check(known.index('body.NewInstalledOwnership is not null') < known.index('return body.NewCopyKnownness();'),'old observation blocked')
 check('Session.Acquire(Arena, PreviousOwner, this)' in o and 'ReferenceEquals(arena.RequireLive(owner), body)' in o,'same original arena member and actual ownership')
 rollback=f[f.index('private void NewCleanupCallerState'):f.index('internal void NewReleaseInstalled')]
 check('NewAsyncResourcePhase.Uninitialized' not in rollback and 'state.Rollback == NewFormalRollbackProgress.NotStarted' in rollback,'rollback uses actual return journal')
 check(re.search(r'else NewLinuxAsyncResourceCore.NewUnInitForTest\(stream, access, state.Probe.UnInit\);\s*state.Rollback = NewFormalRollbackProgress.UnInitReturned;',rollback),'journal immediately follows whichever actual UnInit path returns')
 check(rollback.index('state.Rollback = NewFormalRollbackProgress.UnInitReturned;') < rollback.index('InjectCleanup(NewFormalCleanupFault.AfterUnInit)'),'fault after return journal')
 check('NewLinuxAsyncResourceRelease.Recovered_Release(stream, access)' in f and 'NewLinuxAsyncResourceRelease.NewReleaseForTest(stream, access, state.Probe.Release)' in f,'actual source Release both production/probe paths')
 check('ObjectDisposedException.ThrowIf(acceptor.closed' not in i and 'NewAcquireCleanup' in i,'matching cleanup works after shutdown')
 check('NewFormalOwnerLimit = 32;' in f and f.index('NewReserveFormalState(inspection)') < f.index('New_AcceptCandidate('),'bounded record reserved before acquisition')
 check('newFormalStates![state.Slot] = null;' in f,'actual completed slot is returned')
 for x in [f,i,o]:
  check(all(y not in x for y in ['DllImport','NativeLibrary.Load','Func<','Action<','~NewLinuxInstalledAsyncOwner','Task.Run','.NewBodyForTest(','ReadyToken']),'no new native/return callback/ready/finalizer shortcut')
 check(sum(x.count('.NewRecordReleaseUnInitReturned()') for x in texts.values())==1,'sole fixed production Release-journal caller')
 return 7
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);args=p.parse_args()
 baseline=json.loads((DOC/'baseline.json').read_text());texts={};changed=set()
 for row in baseline['dependencies']:
  before=(DOC/'before'/row['path']).read_bytes();check(sha(before)==row['sha256'] and len(before)==row['bytes'],'before pin '+row['path'])
  current=(ROOT/row['path']).read_bytes()
  if before!=current:changed.add(row['path'])
  if row['path'].endswith('.cs'):texts[row['path']]=current.decode()
 check(changed==SHARED,'exact five shared changes, no old test/core/project changes')
 actual={p.relative_to(ROOT).as_posix() for p in (ROOT/'server/GS').rglob('*.cs')}
 expected={row['path'] for row in baseline['dependencies'] if row['path'].startswith('server/') and row['path'].endswith('.cs')}
 check(actual-expected==NEW,'exact three new production files')
 for path in NEW:texts[path]=(ROOT/path).read_text()
 # The source operation body prefix is byte-for-byte unchanged in this shared file.
 before=(DOC/'before'/ (A+'New_AsyncResourceSession.cs')).read_text();after=texts[A+'New_AsyncResourceSession.cs']
 check(before.split('public sealed partial class NewUnpublishedAsyncArena')[0]==after.split('public sealed partial class NewUnpublishedAsyncArena')[0],'typed source Init/UnInit method bodies unchanged')
 groups=code_checks(texts)
 evidence=json.loads((DOC/'evidence/source-checks.json').read_text());reader=ROOT/'tools/gs_network/verify_elf.py'
 check(sha(reader.read_bytes())==evidence['reader_sha256'],'static reader pin')
 spec=importlib.util.spec_from_file_location('gs_reader',reader);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);elf=m.Elf(args.elf)
 for row in evidence['regions']:
  expected=bytes.fromhex(row['bytes']);check(elf.read(int(row['address'],16),len(expected))==expected,row['meaning'])
 for row in evidence['calls']:
  va=int(row['address'],16);b=elf.read(va,5);check(b[0]==0xe8 and va+5+struct.unpack('<i',b[1:])[0]==int(row['target'],16),'direct call target')
 for row in evidence['functions']:check(sha(elf.read(int(row['address'],16),row['size']))==row['sha256'],row['name'])
 check(struct.unpack('<Q',elf.read(0x1c207a0,8))[0]==0x4aa144,'Release slot10')
 stores=[struct.unpack('<i',x.group(1))[0] for x in re.finditer(rb'\xc7\x45\xc8(.{4})',elf.read(0x4ab4e6,676),re.S)]
 check(stores==[-1,-2,1],'source helper exact result-local values')
 for va,names in evidence['aliases'].items():check(sorted({x['symbol'] for x in elf.symbols if x['address']==int(va,16)})==names,'allocation/deallocation aliases')
 cases=[(N+'New_LinuxFormalAccept.cs','continue;','return -1;'),(N+'New_EpollRegistration.cs','if (newCleanupState is null && !newPublicationCommitted) registry.RetireAll();','registry.RetireAll();'),(A+'New_UnpublishedAsyncArena.cs','body.NewInstalledOwnership is not null ||','false ||'),(N+'New_LinuxFormalAccept.cs','state.Rollback = NewFormalRollbackProgress.UnInitReturned;','state.Rollback = NewFormalRollbackProgress.NotStarted;'),(N+'New_LinuxFormalAccept.cs','NewFormalOwnerLimit = 32;','NewFormalOwnerLimit = 33;'),(N+'New_LinuxFormalAccept.cs','newFormalStates![state.Slot] = null;','state.PendingFailure = false;')]
 for path,old,new in cases:
  check(old in texts[path],'negative target');bad=dict(texts);bad[path]=texts[path].replace(old,new,1)
  try:code_checks(bad)
  except ValueError:pass
  else:raise ValueError('static negative survived')
 print(json.dumps({'staticGroups':groups,'staticNegativeCases':len(cases),'beforeFiles':len(baseline['dependencies']),'shared':5,'new':3,'regions':len(evidence['regions']),'calls':len(evidence['calls']),'functions':len(evidence['functions']),'originalExecuted':False},sort_keys=True))
if __name__=='__main__':main()
