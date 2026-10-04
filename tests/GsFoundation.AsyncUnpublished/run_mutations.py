#!/usr/bin/env python3
"""Compile each bounded ownership mutant; only a compiled test failure counts as killed."""
import hashlib, json, os, shutil, subprocess, tempfile
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
FILE='server/GS/AsyncStream/New_UnpublishedAsyncArena.cs'
SOURCE=(ROOT/FILE).read_text()
MUTANTS=[
 ('fresh-cleanup-before-destructor','body.Recovered_Destructor();','body.Recovered_FreshCleanup(); body.Recovered_Destructor();'),
 ('decrement-source-reference','body.Recovered_Destructor();','body.Recovered_ReferenceCountAt20--; body.Recovered_Destructor();'),
 ('invent-known-plus98','body.Recovered_Destructor();','body.Recovered_ValueAt98 = 0; body.Recovered_Destructor();'),
 ('skip-real-destructor','body.Recovered_Destructor();','/* omitted real destructor */'),
 ('skip-actual-drop','body.NewDropOwnership();','/* omitted ownership drop */'),
 ('constant-destruction-counter','destructions++;','destructions = 1;'),
 ('wrong-budget-fence','objects.Count >= ObjectLimit','objects.Count > ObjectLimit'),
 ('publication-failure-leak','if (body is not null) DirectDestroy(body);','/* lost completed construction */'),
 ('skip-first-completed-prefix-fault','Fail(probe, NewUnpublishedAsyncFault.AfterConstruction);','/* ignored completed prefix fault */'),
 ('lose-owner-before-resource-check','RequireResourceEmpty(body); // Refusal retains this exact owner and its budget.','objects.Remove(owner); RequireResourceEmpty(body); // Lost ownership on refusal.'),
 ('fd-zero-treated-invalid','body.Recovered_DescriptorAt28 != -1','body.Recovered_DescriptorAt28 > 0'),
 ('ignore-buffer-resource','body.Recovered_BufferAt58 is not null || ',' '),
 ('ignore-data-resource','body.Recovered_DataAt68 is not null || ',' '),
 ('shutdown-without-preflight','foreach (KG_AsyncSocketStream body in objects.Values) RequireResourceEmpty(body);','/* missing all-body preflight */'),
 ('destroyed-arena-after-refusal','foreach (KG_AsyncSocketStream body in objects.Values) RequireResourceEmpty(body);','disposed = true; foreach (KG_AsyncSocketStream body in objects.Values) RequireResourceEmpty(body);'),
]
def main():
    results=[]
    (ROOT/'runtime').mkdir(exist_ok=True)
    for name,before,after in MUTANTS:
        if SOURCE.count(before)!=1: raise RuntimeError('nonunique mutant anchor '+name)
        with tempfile.TemporaryDirectory(prefix='async-unpublished-mutant-',dir=ROOT/'runtime') as td:
            tmp=Path(td)
            paths=list((ROOT/'server/GS/AsyncStream').glob('*'))+[ROOT/'tests/GsFoundation.AsyncUnpublished/Program.cs',ROOT/'tests/GsFoundation.AsyncUnpublished/GsFoundation.AsyncUnpublished.Tests.csproj',ROOT/'docs/gs-foundation/async-stream/evidence/source-checks.json']
            for p in paths:
                if not p.is_file(): continue
                q=tmp/p.relative_to(ROOT); q.parent.mkdir(parents=True,exist_ok=True); shutil.copyfile(p,q)
            (tmp/FILE).write_text(SOURCE.replace(before,after))
            dotnet=os.environ.get('DOTNET','dotnet')
            build=subprocess.run([dotnet,'build','tests/GsFoundation.AsyncUnpublished/GsFoundation.AsyncUnpublished.Tests.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false'],cwd=tmp,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,timeout=90)
            if build.returncode: raise RuntimeError('mutant did not compile: '+name+'\n'+build.stdout)
            run=subprocess.run([dotnet,'runtime/gs-foundation/async-unpublished/bin/tests/Release/net8.0/GsFoundation.AsyncUnpublished.Tests.dll'],cwd=tmp,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,timeout=30)
            if run.returncode==0: raise RuntimeError('survived: '+name)
            line=next((x for x in run.stdout.splitlines() if x.startswith('System.Exception:') or x.startswith('System.ObjectDisposedException:')),run.stdout.splitlines()[-1])
            results.append(dict(name=name,compiled=True,killed=True,exitCode=run.returncode,assertion=line))
            print('KILLED '+name,flush=True)
    out=dict(sourceSha256=hashlib.sha256((ROOT/FILE).read_bytes()).hexdigest(),count=len(results),mutants=results,timeoutIsKill=False,compileFailureIsKill=False)
    (ROOT/'docs/gs-foundation/async-unpublished-owner/evidence/compiled-mutations.json').write_text(json.dumps(out,indent=2)+'\n')
if __name__=='__main__': main()
