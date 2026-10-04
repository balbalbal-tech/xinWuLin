#!/usr/bin/env python3
"""Bounded source mutants: compilation and timeout failures are never counted as kills."""
import hashlib,json,os,shutil,subprocess,tempfile
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];FILE='server/GS/TransportBuffer/Recovered_KgBufferAllocator.cs';SOURCE=(ROOT/FILE).read_text()
MUTANTS=[
 ('copied-payload-array','borrow = new(owner, identity.body.Bytes, identity.body.ReportedSize, probe);','borrow = new(owner, identity.body.Bytes.ToArray(), identity.body.ReportedSize, probe);'),
 ('wrong-payload-offset','return bytes.AsSpan(SourceHeadroomBytes, payloadSize);','return bytes.AsSpan(0, payloadSize);'),
 ('implicit-source-addref','owner.newActiveDataBorrows++;','identity.body.References++; owner.newActiveDataBorrows++;'),
 ('identity-not-cached','if (body.DataIdentity is not null) return body.DataIdentity;','/* ignore existing actual identity */'),
 ('failed-identity-left-published','catch { body.DataIdentity = null; throw; }','catch { throw; }'),
 ('unpublished-identity-admitted','identity.body.Bytes is null || !ReferenceEquals(identity.body.DataIdentity, identity)','identity.body.Bytes is null'),
 ('released-body-keeps-data','ownedBytes -= bytes.Length;\n        body.Bytes = null;','ownedBytes -= bytes.Length;\n        /* stale actual data remains accessible */'),
 ('release-ignores-data-borrow','if (newActiveMode0Borrows != 0 || newActiveDataBorrows != 0) throw new InvalidOperationException("Cannot release buffer references during a synchronous setup/data borrow.");','if (newActiveMode0Borrows != 0) throw new InvalidOperationException("Cannot release buffer references during a synchronous setup/data borrow.");'),
 ('dispose-ignores-data-borrow','if (newActiveMode0Borrows != 0 || newActiveDataBorrows != 0) throw new InvalidOperationException("Cannot dispose allocator during a synchronous setup/data borrow.");','if (newActiveMode0Borrows != 0) throw new InvalidOperationException("Cannot dispose allocator during a synchronous setup/data borrow.");'),
 ('ordinary-write-ignores-data-borrow','if (newActiveMode0Borrows != 0 || newActiveDataBorrows != 0) throw new InvalidOperationException("Cannot write while this allocator has a synchronous setup/data borrow.");','if (newActiveMode0Borrows != 0) throw new InvalidOperationException("Cannot write while this allocator has a synchronous setup/data borrow.");'),
 ('header-write-ignores-data-borrow','if (newActiveMode0Borrows != 0 || newActiveDataBorrows != 0) throw new InvalidOperationException("Cannot rewrite a header while this allocator has a synchronous setup/data borrow.");','if (newActiveMode0Borrows != 0) throw new InvalidOperationException("Cannot rewrite a header while this allocator has a synchronous setup/data borrow.");'),
 ('mode0-ignores-data-borrow','if (newActiveDataBorrows != 0) throw new InvalidOperationException("Cannot start a mode0 borrow during an exclusive data borrow.");','/* allow mode0 to overlap mutable data */'),
 ('data-ignores-mode0-borrow','owner.newActiveDataBorrows != 0 || owner.newActiveMode0Borrows != 0','owner.newActiveDataBorrows != 0'),
 ('data-allows-reentrant-borrow','owner.newActiveDataBorrows != 0 || owner.newActiveMode0Borrows != 0','owner.newActiveMode0Borrows != 0'),
 ('wrong-thread-check-removed','if (Environment.CurrentManagedThreadId != threadId)\n                    throw new InvalidOperationException("Data borrow belongs to its creating thread.");','/* missing creating-thread check */'),
 ('failed-borrow-not-retired','borrow?.RetireUnderGate();','/* lost failed borrow cleanup */'),
 ('registration-never-returned','owner.newActiveDataBorrows--;','/* lost live borrow decrement */'),
 ('constant-retirement-observation','unchecked { BorrowRetirements++; }','unchecked { BorrowRetirements = 1; }'),
 ('throwing-retirement-observation','unchecked { BorrowRetirements++; }','checked { BorrowRetirements++; }'),
]
def main():
 results=[];(ROOT/'runtime').mkdir(exist_ok=True)
 for name,before,after in MUTANTS:
  if SOURCE.count(before)!=1:raise RuntimeError('nonunique mutation anchor '+name)
  with tempfile.TemporaryDirectory(prefix='buffer-data-mutant-',dir=ROOT/'runtime') as td:
   folder=Path(td)
   paths=list((ROOT/'server/GS/TransportBuffer').glob('*'))+[ROOT/'tests/GsFoundation.BufferDataAlias/Program.cs',ROOT/'tests/GsFoundation.BufferDataAlias/GsFoundation.BufferDataAlias.Tests.csproj']
   for p in paths:
    if p.is_file():q=folder/p.relative_to(ROOT);q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
   (folder/FILE).write_text(SOURCE.replace(before,after))
   dotnet=os.environ.get('DOTNET','dotnet')
   build=subprocess.run([dotnet,'build','tests/GsFoundation.BufferDataAlias/GsFoundation.BufferDataAlias.Tests.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false'],cwd=folder,capture_output=True,text=True,timeout=90)
   if build.returncode:raise RuntimeError('mutant compile failure is not a kill: '+name+'\n'+build.stdout+build.stderr)
   run=subprocess.run([dotnet,'runtime/gs-foundation/buffer-data-alias/bin/tests/Release/net8.0/GsFoundation.BufferDataAlias.Tests.dll'],cwd=folder,capture_output=True,text=True,timeout=30)
   if run.returncode==0:raise RuntimeError('survived: '+name)
   output=run.stdout+run.stderr;lines=output.splitlines();failure=next((x for x in lines if x.startswith('System.')),lines[-1])
   results.append(dict(name=name,compiled=True,killed=True,exitCode=run.returncode,failure=failure));print('KILLED '+name,flush=True)
 (ROOT/'docs/gs-foundation/buffer-data-alias/evidence/compiled-mutations.json').write_text(json.dumps({'sourceSha256':hashlib.sha256((ROOT/FILE).read_bytes()).hexdigest(),'count':len(results),'mutants':results,'timeoutIsKill':False,'compileFailureIsKill':False},indent=2)+'\n')
if __name__=='__main__':main()
