#!/usr/bin/env python3
"""Small published-byte and existing-code contract proof; no runtime implementation."""
import argparse,copy,hashlib,importlib.util,json,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/event-record-access-contract'
def need(value,message):
 if not value:raise ValueError(message)
def sha(data):return hashlib.sha256(data).hexdigest()
def method(text,signature):
 start=text.index(signature);i=text.index('{',start)+1;depth=1
 while depth:
  if text[i]=='{':depth+=1
  elif text[i]=='}':depth-=1
  i+=1
 return text[start:i]
def order(text,*steps):
 p=-1
 for s in steps:
  p=text.find(s,p+1);need(p>=0,'ordered actual step '+s)
def source(elf,e):
 for row in e['regions']:
  b=bytes.fromhex(row['bytes']);need(elf.read(int(row['address'],16),len(b))==b,'range '+row['address'])
 for row in e['calls']:
  a=int(row['address'],16);b=elf.read(a,5);need(b[0]==0xe8 and a+5+struct.unpack('<i',b[1:])[0]==int(row['target'],16),'direct call')
 for row in e['functions']:need(sha(elf.read(int(row['address'],16),row['size']))==row['sha256'],'function hash')
 for row in e['indirectCalls']:need(row['bytes']=='ffd0' and elf.read(int(row['address'],16),2).hex()==row['bytes'],'indirect call')
 for row in e['branches']:
  a=int(row['address'],16);n=row['size'];b=elf.read(a,n);offset=struct.unpack('<i' if n==6 else '<b',b[2:] if n==6 else b[1:])[0];need(a+n+offset==int(row['target'],16),'branch')
 need(elf.read(0x4865dd,8).hex()=='48c7400800000000','actual caller row-pointer clear after Release')
 need(struct.unpack('<Q',elf.read(0x1c207a0,8))[0]==0x4aa144,'vtable Release source address')
 return {k:len(e[k]) for k in ['regions','calls','functions','indirectCalls','branches']}
def managed(texts):
 e=texts['New_LinuxEpollEvents.cs'];m=texts['New_LinuxMixedAccept.cs'];f=texts['New_LinuxFormalAccept.cs'];r=texts['New_EpollRegistration.cs'];a=texts['New_AsyncEventBorrow.cs']
 need(m.count('internal sealed class NewMixedAcceptOperation : IDisposable')==1,'single proposed declaration-only shared edit')
 need('NewCaptureEventsAndEndBorrow' not in m and 'NewCapturedEventFrame' not in m,'capture remains a proposal, not implemented code')
 token=method(e,'private void RequireRecord(')
 for bit in ['RequireActive();','index < eventStart','index >= sourceCount','rows[index].Role != NewSocketRowRole.Event','ReferenceEquals(borrowed[index], record)','!rows[index].FlagsKnown','!rows[index].KeyKnown']:need(bit in token,'actual capture provenance prerequisite')
 acquire=method(e,'private static NewEpollEventScope AcquireCore(')
 order(acquire,'Monitor.Enter(acceptor.gate);','ObjectDisposedException.ThrowIf(acceptor.closed','newActiveEventScope is not null','new NewEpollEventScope','acceptor.newActiveEventScope = scope;','acceptor.newActiveEpollRegistrationSessions++;','return scope;')
 need('NewNativeEpollWait.Read' not in acquire and 'NewResizeEvents(' not in acquire,'actual scope acquisition is not a new source wait')
 inspect=method(e,'private NewEpollEventObservation InspectCopied(')
 order(inspect,'RequireActive();','ReferenceEquals(copied.AcceptorIdentity, acceptor)','registry.NewFindInstalledEvent','state.Released || state.PendingFailure','acceptor.NewRequireFormalState(state); state.RequireInstalled();','using var access','using var body','access.NewRequireLiveEvent','body.NewInspectLiveEvent')
 release=method(f,'internal void NewReleaseInstalled(')
 order(release,'NewRequireNoEventBorrow();','try','NewBorrowInstalledRetirement','registration.NewRetireInstalled','NewLinuxAsyncResourceRelease.Recovered_Release')
 need('if (newActiveEventScope is not null)' in method(e,'private void NewRequireNoEventBorrow()'),'early real active-scope marker')
 end=method(e,'public void Dispose()')
 order(end,'RequireThread();','if (ended) return;','ended = true;','acceptor.newActiveEventScope = null;','acceptor.newActiveEpollRegistrationSessions--;','Monitor.Exit(acceptor.gate);')
 for bad in ['registry.Retire(','Recovered_Release(','UnInit(','NewReleaseInstalled(']:need(bad not in end,'event scope disposal has no source cleanup')
 detach=method(m,'internal void NewEndBorrow()');order(detach,'RequireThread();','events.NewCaptureMixed','events.Dispose();','eventEnded = true;','ReleaseOuter();')
 order(method(m,'public void Dispose()'),'cleanupStarted = true;','NewEndBorrow();','NewContinueMixedHelper','batch.NewDisposeMixed(this);')
 for bit in ['body.NewResourcePhase != NewAsyncResourcePhase.Initialized','body.NewResourceRelease != NewAsyncReleaseProgress.None','body.Recovered_ReferenceCountAt20 != 1','body.Recovered_DescriptorAt28 != actualDescriptor','body.NewOwnedReceiveBuffer is null','buffers.NewGetDataIdentity']:need(bit in a,'same actual live resource validator')
 seq=method(r,'internal static long Next()');order(seq,'Volatile.Read(ref last)','if (prior == long.MaxValue)','long next = prior + 1;','Interlocked.CompareExchange')
 need('internal readonly long Generation = NewEpollIdentitySequence.Next();' in r and 'generationRetired = true;' in r,'actual generation lifetime')
 shutdown=method(texts['Recovered_KG_SocketServerAcceptor.cs'],'public int Recovered_UnInit()')
 order(shutdown,'newActiveEpollRegistrationSessions != 0','RetireForEpollShutdown','epoll.Dispose();')
 return 11
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);p.add_argument('--reader',type=Path,required=True);p.add_argument('--published-root',type=Path,required=True);p.add_argument('--managed-root',type=Path,required=True);args=p.parse_args()
 e=json.loads((DOC/'evidence.json').read_text());s=json.loads((DOC/'proposed-scope.json').read_text());prior=[]
 for row in e['publishedEvidence']:
  data=(args.published_root/row['path']).read_bytes();need(sha(data)==row['sha256'],'published evidence pin');prior.append(json.loads(data))
 for k in ['regions','calls','functions','indirectCalls','branches']:
  for row in e[k]:need(any(row in old.get(k,[]) for old in prior),'exact published evidence reuse')
 need(sha(args.reader.read_bytes())==e['readerSha256'],'reader pin');spec=importlib.util.spec_from_file_location('gs_source_reader',args.reader);reader=importlib.util.module_from_spec(spec);spec.loader.exec_module(reader)
 need(reader.PIN==e['elfSha256'],'ELF pin');elf=reader.Elf(args.elf);result=source(elf,e)
 negatives=[('regions','bytes','90'),('calls','target','0x4abb42'),('functions','sha256','0'*64),('indirectCalls','bytes','ffd1'),('branches','target','0x4ab9ce')]
 # First direct call already targets4abb42; choose another distinct wrong target.
 negatives[1]=('calls','target','0x48645e')
 for kind,field,value in negatives:
  bad=copy.deepcopy(e);bad[kind][0][field]=value
  try:source(elf,bad)
  except ValueError:pass
  else:raise ValueError('corrupt byte evidence accepted')
 texts={}
 for row in s['managedInputs']:
  data=(args.managed_root/row['path']).read_bytes();need(sha(data)==row['sha256'] and len(data)==row['bytes'],'managed source pin '+row['path']);texts[Path(row['path']).name]=data.decode()
 result.update({'publishedEvidenceInputs':len(prior),'managedPins':len(texts),'existingLifetimeGroups':managed(texts),'byteNegativeCases':len(negatives),'proposedShared':len(s['proposedShared']),'proposedNew':len(s['proposedNew']),'dotnetExecuted':False,'originalExecuted':False,'runtimeImplementation':False})
 print(json.dumps(result,sort_keys=True))
if __name__=='__main__':main()
