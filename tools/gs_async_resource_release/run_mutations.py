#!/usr/bin/env python3
"""Bounded source-only compiled mutants. No compiler failure counts as detection."""
import json,os,shutil,subprocess,tempfile
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/async-resource-release'
ASYNC='server/GS/AsyncStream/New_AsyncResourceRelease.cs'
LINUX='server/GS/SetupSendLinuxX64/New_LinuxAsyncResourceRelease.cs'
ARENA='server/GS/AsyncStream/New_UnpublishedAsyncArena.cs'
MUTATIONS=[
 ('omit_actual_count_decrement',ASYNC,'Interlocked.Decrement(ref Recovered_ReferenceCountAt20)','0'),
 ('wrong_supported_initial_count',ASYNC,'if (body.Recovered_ReferenceCountAt20 != 1)','if (body.Recovered_ReferenceCountAt20 != 2)'),
 ('allow_direct_destroy_pending_empty',ARENA,'body.NewResourceRelease is NewAsyncReleaseProgress.Pending or NewAsyncReleaseProgress.UnInitCompleted ||','false ||'),
 ('omit_actual_uninit',LINUX,'NewLinuxAsyncResourceCore.Recovered_UnInit(stream, accepted);','// omitted UnInit'),
 ('omit_source_destructor',ASYNC,'body.Recovered_Destructor();','// omitted Destructor'),
 ('omit_exact_arena_remove',ASYNC,'arena.objects.Remove(owner);','// omitted removal'),
 ('omit_actual_drop',ASYNC,'body.NewDropOwnership();','// omitted Drop'),
 ('repeat_completed_uninit',LINUX,'if (stream.NewReleaseNeedsUnInit)','if (true)'),
 ('skip_release_uninit_after_prior_manual',LINUX,'if (stream.NewReleaseNeedsUnInit)','if (stream.NewReleaseNeedsUnInit && stream.Phase != NewAsyncResourcePhase.Uninitialized)'),
 ('invent_resume_source_return',LINUX,'admission == NewAsyncReleaseAdmission.First ? 0 : null','0'),
 ('return_completed_as_second_source_release',LINUX,'new(NewAsyncResourceReleaseStatus.AlreadyReleased, null)','new(NewAsyncResourceReleaseStatus.Released, 0)'),
]
def main():
 rows=[];dotnet=os.environ.get('DOTNET','dotnet'); scratch=ROOT/'runtime/mutations';scratch.mkdir(parents=True,exist_ok=True)
 files=list((ROOT/'server').rglob('*.cs'))+list((ROOT/'server').rglob('*.csproj'))+list((ROOT/'tests/GsFoundation.AsyncResourceRelease').glob('*.cs'))+list((ROOT/'tests/GsFoundation.AsyncResourceRelease').glob('*.csproj'))
 for name,path,before,after in MUTATIONS:
  with tempfile.TemporaryDirectory(prefix=name+'-',dir=scratch) as td:
   dest=Path(td)
   for p in files:
    q=dest/p.relative_to(ROOT);q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(p,q)
   p=dest/path;s=p.read_text()
   if s.count(before)!=1:raise ValueError('nonunique mutation '+name)
   p.write_text(s.replace(before,after))
   build=subprocess.run([dotnet,'build','tests/GsFoundation.AsyncResourceRelease/GsFoundation.AsyncResourceRelease.Tests.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false'],cwd=dest,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=90)
   if build.returncode:raise RuntimeError('mutant did not compile '+name+'\n'+build.stdout)
   run=subprocess.run([dotnet,'runtime/gs-foundation/async-resource-release/bin/tests/Release/net8.0/GsFoundation.AsyncResourceRelease.Tests.dll'],cwd=dest,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=45)
   rows.append({'name':name,'path':path,'before':before,'after':after,'compiled':True,'exitCode':run.returncode,'nonzeroExit':run.returncode!=0,'output':run.stdout.replace(td,'<mutant>')[-6000:]})
   (DOC/'evidence/compiled-mutations.json').write_text(json.dumps({'criterion':'Successfully compiled mutant exits nonzero; cleanup refusal may mask a prior assertion. Compiler errors and timeouts never count.','results':rows},indent=2)+'\n')
   print(name,'COMPILED',run.returncode,flush=True)
   if run.returncode==0:raise RuntimeError('mutant survived '+name)
 print('PASS',len(rows),'compiled nonzero exits; temporary source/build trees removed')
if __name__=='__main__':main()
