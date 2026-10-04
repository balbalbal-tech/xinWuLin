#!/usr/bin/env python3
"""Source-only independent compiled mutants. --start/--count permit natural batch boundaries."""
import argparse,hashlib,json,os,shutil,subprocess,tempfile
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/async-init-resources'
K='server/GS/AsyncStream/KG_AsyncSocketStream.cs';S='server/GS/AsyncStream/New_AsyncResourceSession.cs';A='server/GS/AsyncStream/New_UnpublishedAsyncArena.cs';C='server/GS/SetupSendLinuxX64/New_AsyncCandidateAccess.cs';L='server/GS/SetupSendLinuxX64/New_LinuxAsyncResourceCore.cs';P='server/GS/SetupSendLinuxX64/NewLinuxAcceptCandidate.cs'
M=[
 ('invent-zero-native-pointer',[(K,'Probe?.Record(new(offset, 8, null, kind, managed, symbol));','Probe?.Record(new(offset, 8, 0, kind, managed, symbol));')]),
 ('retain-old-null-mask',[(K,'if (i < 64) knownLow &= ~(1UL << i);','if (i < 64) knownLow |= 1UL << i;'),(K,'else if (i < 128) knownMiddle &= ~(1UL << (i - 64));','else if (i < 128) knownMiddle |= 1UL << (i - 64);'),(K,'else knownHigh &= ~(1UL << (i - 128));','else knownHigh |= 1UL << (i - 128);')]),
 ('fake-data-binding',[(S,'body.NewStoreData(buffers.NewGetDataIdentity(body.NewOwnedReceiveBuffer!));','body.NewStoreData(new object());')]),
 ('fake-constant-GetSize',[(S,'body.NewStoreSize(buffers.Recovered_GetSize(body.NewOwnedReceiveBuffer!));','body.NewStoreSize(8192);')]),
 ('swap-setup-outgoing-state',[(S,'Recovered_TransformOutStateAt78 = input.Outgoing; Wrote(0x78, 4, input.Outgoing);','Recovered_TransformOutStateAt78 = input.Incoming; Wrote(0x78, 4, input.Incoming);')]),
 ('skip-real-send-buffer-call',[(L,'var option = accepted.SetSendBuffer(); probe?.Record(option);','var option = new NewAsyncOptionResult(nonblock.Descriptor, 0, 0); probe?.Record(option);')]),
 ('nonblock-bit-omitted',[(C,'Fcntl(descriptor, 4, flags | 0x800)','Fcntl(descriptor, 4, flags)')]),
 ('late-fd-store-moved-early',[(L,'stream.StoreSymbols();','stream.StoreSymbols(); stream.CommitInit(nonblock.Descriptor);')]),
 ('full-cleanup-for-failed-Init',[(S,'body.NewResourcePhase = NewAsyncResourcePhase.Failed;','body.Recovered_FreshCleanup(); body.NewResourcePhase = NewAsyncResourcePhase.Failed;')]),
 ('source-null-before-actual-Release',[(S,'var released = allocator.NewRelease(NewOwnedReceiveBuffer);','Recovered_BufferAt58 = null; var released = allocator.NewRelease(NewOwnedReceiveBuffer);')]),
 ('fake-buffer-Release-success',[(S,'var released = allocator.NewRelease(NewOwnedReceiveBuffer);','var released = new Recovered_KgBufferReleaseResult(Recovered_KgBufferReleaseStatus.ReferenceReleased, 0);')]),
 ('foreign-pair-guards-removed',[(S,'if (!ReferenceEquals(body.NewInitCandidateIdentity, candidate)) throw new InvalidOperationException("Foreign candidate cannot uninitialize this actual body.");','/* missing stream pairing */'),(C,'if (!ReferenceEquals(candidate.newAsyncBodyIdentity, body)) throw new InvalidOperationException("Actual candidate/body pairing differs.");','/* missing candidate pairing */')]),
 ('same-candidate-second-body-allowed',[(C,'if (candidate.newAsyncBodyIdentity is not null) throw new InvalidOperationException("Candidate already entered an Async resource attempt.");','/* allow another actual body */')]),
 ('public-candidate-Dispose-reentrant',[(P,'if (newActiveAsyncAccess != 0) throw new InvalidOperationException("Cannot dispose candidate while Async resource access is active.");','/* missing public candidate active-access guard */')]),
 ('public-owner-Dispose-reentrant',[(A,'if (newActiveResourceSessions != 0) throw new InvalidOperationException("Cannot discard while a resource session is active.");','/* missing active session discard guard */')]),
 ('public-arena-Dispose-reentrant',[(A,'if (newActiveResourceSessions != 0) throw new InvalidOperationException("Cannot dispose arena while a resource session is active.");','/* missing active session shutdown guard */')]),
 ('wrong-thread-session-dispose',[(S,'if (Environment.CurrentManagedThreadId != threadId) throw new InvalidOperationException("Resource session belongs to its creating thread.");','/* missing creating-thread guard */')]),
 ('constant-native-call-observation',[(L,'unchecked { NonblockCalls++; }','unchecked { NonblockCalls = 1; }')]),
]
def main():
 p=argparse.ArgumentParser();p.add_argument('--start',type=int,default=0);p.add_argument('--count',type=int,default=len(M));a=p.parse_args()
 output=DOC/'evidence/compiled-mutations.json';existing=json.loads(output.read_text())['mutants'] if output.exists() else []
 results={r['name']:r for r in existing};(ROOT/'runtime').mkdir(exist_ok=True)
 sourceFiles=[p for folder in ['AsyncStream','TransportBuffer','SetupPayload','SocketStartup','SetupSendLinuxX64'] for p in (ROOT/'server/GS'/folder).iterdir() if p.suffix in ['.cs','.csproj']]+[ROOT/'tests/GsFoundation.AsyncInitResources/Program.cs',ROOT/'tests/GsFoundation.AsyncInitResources/GsFoundation.AsyncInitResources.Tests.csproj']
 for name,changes in M[a.start:a.start+a.count]:
  with tempfile.TemporaryDirectory(prefix='async-init-mutant-',dir=ROOT/'runtime') as td:
   stage=Path(td)
   for f in sourceFiles:
    dest=stage/f.relative_to(ROOT);dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(f,dest)
   for path,before,after in changes:
    file=stage/path;text=file.read_text()
    if text.count(before)!=1:raise RuntimeError('nonunique mutant anchor '+name+' '+path)
    file.write_text(text.replace(before,after))
   dotnet=os.environ.get('DOTNET','dotnet')
   build=subprocess.run([dotnet,'build','tests/GsFoundation.AsyncInitResources/GsFoundation.AsyncInitResources.Tests.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false'],cwd=stage,capture_output=True,text=True,timeout=120)
   if build.returncode:raise RuntimeError('compile failure is not a kill: '+name+'\n'+build.stdout+build.stderr)
   run=subprocess.run([dotnet,'runtime/gs-foundation/async-init-resources/bin/tests/Release/net8.0/GsFoundation.AsyncInitResources.Tests.dll'],cwd=stage,capture_output=True,text=True,timeout=90)
   if run.returncode==0:raise RuntimeError('survived: '+name)
   lines=(run.stdout+run.stderr).splitlines();failure=next((s for s in lines if s.startswith('System.')),lines[-1])
   results[name]=dict(name=name,compiled=True,killed=True,exitCode=run.returncode,failure=failure);print('COMPILED NONZERO '+name,flush=True)
   report=dict(interpretation='Compiled mutant nonzero exits; some terminal errors may be cleanup refusals. Intended primary assertion identity is not inferred.',criterion='compiled successfully and exited nonzero, excluding timeout',count=len(results),planned=len(M),mutants=[results[n] for n,c in M if n in results],timeoutIsKill=False,compileFailureIsKill=False,sourceHashes={f.relative_to(ROOT).as_posix():hashlib.sha256(f.read_bytes()).hexdigest() for f in sourceFiles})
   output.write_text(json.dumps(report,indent=2)+'\n')
if __name__=='__main__':main()
