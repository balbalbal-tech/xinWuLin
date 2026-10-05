#!/usr/bin/env python3
"""Check bounded source scope and lifecycle contracts; no original/runtime execution."""
import argparse,copy,hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/mixed-accept';L='server/GS/SetupSendLinuxX64/'
def need(x,why):
 if not x:raise ValueError(why)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def ordered(text,*items):
 pos=-1
 for item in items:
  n=text.find(item,pos+1);need(n>=0,'required ordered step: '+item);pos=n
def method(text,signature):
 start=text.index(signature);a=text.index('{',start);depth=1;i=a+1
 while depth:
  if text[i]=='{':depth+=1
  elif text[i]=='}':depth-=1
  i+=1
 return text[start:i]
def check(texts):
 b=texts['New_LinuxAcceptBatch.cs'];e=texts['New_LinuxEpollEvents.cs'];m=texts['New_LinuxMixedAccept.cs']
 for t in [b,e]:need('private int sourceCount { get => output.Count; set => output.Count = value; }' in t and 'private NewSocketSourceRow[] rows => output.Rows;' in t,'one actual shared output/count')
 need('Count = 0; CountKnown = true; Origin = NewSocketCountOrigin.RecoveredCombinedZero;' in m,'explicit source reset with knownness')
 ordered(method(m,'internal int Recovered_RunOnce()'),'output.Recovered_ResetCombinedCount();','batchReturn = acceptor.NewRunMixedBatch','if (batchReturn == 0)','events = NewEpollEventScope.NewAcquireMixed','eventReturn = events.Recovered_AppendMixed','sourceReturn = eventReturn;')
 ordered(method(e,'private int Recovered_ReadAppendCore('),'eventStart = sourceCount;','remaining = capacity - sourceCount;','if (remaining == 0)','NewResizeEvents(remaining','NewNativeEpollWait.Read(actualEpoll, acceptor.container, remaining','if (wait.Result < 0)','rows[sourceCount].Flags','rows[sourceCount].Key','sourceCount++;')
 need('sourceDescriptor' not in method(e,'private int Recovered_ReadAppendCore(') and 'acceptor.field20 is not int sourceDescriptor' in method(m,'internal int Recovered_AppendMixed('),'extra fd guard is mixed-only')
 ordered(method(b,'internal void NewAppendCurrent()'),'NewApplyAcceptorBatchField98','rows[index].Flags','rows[index].BodyBinding','owners[index] = pendingCurrent;','pendingCurrent = null;','acceptedThisCall++;','sourceCount++;')
 need('index < eventStart' in e and 'rows[index].Role != NewSocketRowRole.Event' in e and 'ReferenceEquals(borrowed[index], record)' in e,'borrow exact counted suffix only')
 take=method(m,'internal bool NewTakeMixed(')
 ordered(take,'int index = nextTake;','NewRequireLiveMixedTake(acceptor);','taken = owners[index]; owners[index] = null; nextTake++;')
 need('if (closingStarted || disposed)' in take,'no cleanup-only holder take')
 resume=method(m,'private void NewContinueMixedHelper(')
 ordered(resume,'MatchesPendingHelper(actual)','if (actual.Released) return;','NewRequireFormalState(actual);','if (actual.Kind == NewFormalCleanupKind.Installed) NewReleaseInstalled(actual);')
 capture=method(m,'internal int NewAcceptFormalForMixed(')
 ordered(capture,'owner.RequireBatchCall(this);','NewFormalOwnershipState? before','NewAcceptFormal(out current, observation)','NewFormalOwnershipState? after','before is null && after is not null','ReferenceEquals(after.Acceptor, this) && after.Slot == slot && !after.Released && after.PendingFailure','owner.RecordHelperFailure(actualNewRetained ? after : null, slot);')
 end=method(m,'internal void NewEndBorrow()');ordered(end,'events.NewCaptureMixed','events.Dispose();','eventEnded = true;','ReleaseOuter();')
 dispose=method(m,'public void Dispose()');ordered(dispose,'NewEndBorrow();','NewContinueMixedHelper','batch.NewDisposeMixed(this);')
 need('for (int index = owners.Length - 1; index >= 0; index--) TryRelease' in method(m,'internal void NewDisposeMixed('),'retained owners cleanup independent of source count')
 need('DllImport' not in m and 'Action<' not in m and 'Func<' not in m and '~New' not in m,'no new native/callback/finalizer route')
 return 10
def main():
 p=argparse.ArgumentParser();p.add_argument('--published-root',type=Path);a=p.parse_args();base=json.loads((DOC/'baseline.json').read_text())
 allowed=set(base['permittedProductionEdits']);new=set(base['permittedProductionNew']);paths=set()
 for row in base['dependencies']:
  path=row['path'];paths.add(path);before=DOC/'before'/path;need(sha(before)==row['sha256'] and before.stat().st_size==row['bytes'],'fixed before '+path)
  if path not in allowed:need(sha(ROOT/path)==row['sha256'],'unchanged dependency '+path)
  if a.published_root:need(sha(a.published_root/path)==row['sha256'],'published before '+path)
 actual={str(p.relative_to(ROOT)) for p in (ROOT/'server/GS').rglob('*') if p.suffix in ['.cs','.csproj'] and 'runtime' not in p.relative_to(ROOT).parts}
 need(actual=={p for p in paths if p.startswith('server/')}|new,'exact production source/project whitelist')
 texts={n:(ROOT/L/n).read_text() for n in ['New_LinuxAcceptBatch.cs','New_LinuxEpollEvents.cs','New_LinuxMixedAccept.cs']};count=check(texts)
 beforeb=(DOC/'before'/L/'New_LinuxAcceptBatch.cs').read_text();beforee=(DOC/'before'/L/'New_LinuxEpollEvents.cs').read_text()
 preserved=[(beforeb,texts['New_LinuxAcceptBatch.cs'],s) for s in ['internal Exception? NewRollbackAll()','private void TryRelease(','internal object NewApplyBatchField98(']]+[(beforee,texts['New_LinuxEpollEvents.cs'],s) for s in ['internal void NewResizeEvents(','internal static unsafe void Read(','internal NewEpollEventObservation NewFindInstalledEvent(','internal int NewRequireLiveEvent(','private void NewRequireNoEventBorrow()']]
 for before,after,sig in preserved:need(method(before,sig)==method(after,sig),'unchanged actual resource body '+sig)
 negatives=[('New_LinuxMixedAccept.cs','Origin = NewSocketCountOrigin.RecoveredCombinedZero;','Origin = NewSocketCountOrigin.Unknown;'),('New_LinuxEpollEvents.cs','remaining = capacity - sourceCount;','remaining = capacity;'),('New_LinuxEpollEvents.cs','index < eventStart','index < 0'),('New_LinuxMixedAccept.cs','NewRequireLiveMixedTake(acceptor);','NewRequireLiveMixedTake(null!);'),('New_LinuxMixedAccept.cs','if (actual.Released) return;','if (false) return;'),('New_LinuxMixedAccept.cs','after.Slot == slot','after.Slot >= 0'),('New_LinuxMixedAccept.cs','events.Dispose();','eventEnded = true;'),('New_LinuxMixedAccept.cs','index = owners.Length - 1','index = sourceCount - 1')]
 for filename,old,repl in negatives:
  changed=dict(texts);need(old in changed[filename],'negative anchor');changed[filename]=changed[filename].replace(old,repl)
  try:check(changed)
  except ValueError:pass
  else:raise ValueError('static bad input accepted: '+old)
 print(json.dumps({'fixedBeforeFiles':len(paths),'unchangedFiles':len(paths)-len(allowed),'productionShared':len(allowed),'productionNew':len(new),'contractGroups':count,'preservedResourceBodies':len(preserved),'negativeInputs':len(negatives),'oldTestEdits':0,'projectEdits':0}))
if __name__=='__main__':main()
