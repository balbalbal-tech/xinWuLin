#!/usr/bin/env python3
"""Compile/run finite mutants of our managed fresh-only implementation."""
import hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
MODEL=Path('server/GS/AsyncStream/KG_AsyncSocketStream.cs')
ARENA=Path('server/GS/AsyncStream/Recovered_AsyncStreamArena.cs')
FILES=[MODEL,ARENA,Path('server/GS/AsyncStream/GsFoundation.AsyncStream.csproj'),Path('tests/GsFoundation.AsyncStream/Program.cs'),Path('tests/GsFoundation.AsyncStream/GsFoundation.AsyncStream.Tests.csproj'),Path('docs/gs-foundation/async-stream/evidence/source-checks.json')]
MUTANTS=[
 ('wrong_descriptor',MODEL,'Recovered_DescriptorAt28 = -1; Wrote','Recovered_DescriptorAt28 = 0; Wrote'),
 ('wrong_first_sentinel',MODEL,'Recovered_ValueAt30 = -1; Wrote','Recovered_ValueAt30 = 0; Wrote'),
 ('wrong_length_width',MODEL,'Recovered_LengthWidthAt90 = 4; Wrote','Recovered_LengthWidthAt90 = 2; Wrote'),
 ('constructor_invents_known98',MODEL,'// No source write to +0x98 or padding.','Recovered_ValueAt98 = 0; Wrote(0x98, 4, 0); // MUTANT invents a source write.'),
 ('wrong_initial_vtable_identity',MODEL,'Recovered_SourceVtableAt00 = 0x1c20670;','Recovered_SourceVtableAt00 = 0x1c20990;'),
 ('missing_base_store_witness',MODEL,'Recovered_IdentifyInStateAt1c = 0; Wrote(0x1c, 4, 0);\n    }\n}\n\ninternal sealed class KG_AsyncSocketStream','Recovered_IdentifyInStateAt1c = 0;\n    }\n}\n\ninternal sealed class KG_AsyncSocketStream'),
 ('nonpositive_instead_of_equal_zero',MODEL,'=> postReleaseCount == 0;','=> postReleaseCount <= 0;'),
 ('premature_cleanup',ARENA,'if (KG_AsyncSocketStream.Recovered_FinalizeForPostReleaseCount(remaining))','if (remaining <= 1)'),
 ('missing_fresh_cleanup',ARENA,'body.Recovered_FreshCleanup();','// MUTANT omits fresh cleanup.'),
 ('unknown_tail_marked_known',MODEL,'NewOwnershipDropped = true;','NewOwnershipDropped = true; Wrote(0x9c, 4, 0);'),
 ('missing_body_limit',ARENA,'bodies.Count >= Budget.Objects || ',' '),
 ('per_body_instead_of_total_ref_limit',ARENA,'if (references.Count >= Budget.References) throw','if (body.Recovered_ReferenceCountAt20 >= Budget.References) throw'),
 ('retain_commit_before_failure',ARENA,'references.Add(retained, body);\n                Fail(probe, NewAsyncFault.BeforeRetainPublication);\n                resultingCount = ++body.Recovered_ReferenceCountAt20;','references.Add(retained, body);\n                body.Recovered_ReferenceCountAt20++;\n                Fail(probe, NewAsyncFault.BeforeRetainPublication);\n                resultingCount = body.Recovered_ReferenceCountAt20;'),
 ('missing_failure_cleanup',ARENA,'if (body is not null) ReleaseBody(body);','if (body is not null) bodies.Remove(body);'),
 ('missing_cross_owner_guard',ARENA,'if (!ReferenceEquals(reference.Owner, this))','if (ReferenceEquals(reference.Owner, null))'),
 ('duplicate_release_fabricates_count',ARENA,'new(Recovered_AsyncReleaseStatus.AlreadyReleased, null)','new(Recovered_AsyncReleaseStatus.AlreadyReleased, 0)'),
]
def main():
    output=ROOT/'runtime/gs-foundation/async-stream/mutations';output.mkdir(parents=True,exist_ok=True)
    dotnet=os.environ.get('DOTNET','dotnet');results=[]
    for name,source,before,after in MUTANTS:
        original=(ROOT/source).read_text();assert original.count(before)==1,(name,original.count(before))
        trial=output/name;trial.mkdir(exist_ok=True)
        for p in FILES:
            dest=trial/p;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/p,dest)
        (trial/source).write_text(original.replace(before,after))
        build=subprocess.run([dotnet,'build','tests/GsFoundation.AsyncStream/GsFoundation.AsyncStream.Tests.csproj','-c','Release','-p:UseSharedCompilation=false','-m:1'],cwd=trial,capture_output=True,text=True,timeout=60)
        if build.returncode:raise RuntimeError(name+' failed compilation, not a killed executable mutant\n'+build.stdout+build.stderr)
        run=subprocess.run([dotnet,'runtime/gs-foundation/async-stream/bin/tests/Release/net8.0/GsFoundation.AsyncStream.Tests.dll'],cwd=trial,capture_output=True,text=True,timeout=30)
        if run.returncode==0:raise RuntimeError('SURVIVED: '+name)
        diagnostic=next((x.strip() for x in (run.stdout+run.stderr).splitlines() if 'Exception:' in x),'nonzero executable result')
        results.append(dict(name=name,compiled=True,exitCode=run.returncode,diagnostic=diagnostic));print('KILLED '+name,flush=True)
    (ROOT/'docs/gs-foundation/async-stream/evidence/compiled-mutations.json').write_text(json.dumps({'sourceSha256':{str(p):hashlib.sha256((ROOT/p).read_bytes()).hexdigest() for p in [MODEL,ARENA]},'count':len(results),'allCompiledAndKilled':True,'nativeExecuted':False,'results':results},indent=2)+'\n')
if __name__=='__main__':main()
