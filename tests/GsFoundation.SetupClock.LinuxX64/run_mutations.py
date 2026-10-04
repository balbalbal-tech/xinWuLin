#!/usr/bin/env python3
"""Finite compiled own-code mutants. Real IO remains exclusively own loopback."""
import hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/setup-clock-linux-x64';DOTNET=os.environ.get('DOTNET','dotnet')
P='server/GS/SetupPayload/Recovered_Mode0SetupProducer.cs';L='server/GS/SetupSendLinuxX64/NewPinnedSystemLibc.cs';S='server/GS/SetupSendLinuxX64/NewLinuxProcessMode0Setup.cs'
FILES=[r['path'] for r in json.loads((DOC/'baseline.json').read_text())['files'] if r['path']!='server/Jianxia2.Server.csproj']
FILES += [S]+[str(p.relative_to(ROOT)) for p in (ROOT/'tests/GsFoundation.SetupClock.LinuxX64').glob('*') if p.suffix in ('.cs','.csproj')]
MUTANTS=[
 ('clock_sampled_in_constructor',P,'=> newFirstUseClock = clock;','{ newFirstUseClock = clock; _ = clock(); }'),
 ('clock_reobserved_every_next',P,'if (!clockConsumed)','if (!clockConsumed || newFirstUseClock is not null)'),
 ('negative_time_clamped',P,'unchecked((uint)seconds);','seconds < 0 ? 0U : unchecked((uint)seconds);'),
 ('high32_instead_of_low32',P,'unchecked((uint)seconds);','unchecked((uint)(seconds >> 32));'),
 ('legacy_rand_mask_invented',P,'state = Recovered_Mode0SetupFields.Recovered_StateStep(state);','state = Recovered_Mode0SetupFields.Recovered_StateStep(state) & 32767U;'),
 ('clock_return_not_committed',P,'clockConsumed = true;','clockConsumed = false;'),
 ('failure_rolls_back_generator',P,'if (result is not null) active.Remove(result);','if (result is not null) active.Remove(result); clockConsumed = false; state = 0; advances = 0;'),
 ('clock_fault_leaks_temporary',P,'temporary.Dispose(); probe?.Record(NewSetupStep.TemporaryReleased);','probe?.Record(NewSetupStep.TemporaryReleased);'),
 ('service_recreates_per_connection',S,'socket, Producer.Value, ref outputs);','socket, Create(), ref outputs);'),
 ('clock_owner_dispose_reentry_allowed',P,'if (newActiveSetupBorrows != 0 || newClockObservationActive) throw new InvalidOperationException("Cannot dispose producer during a synchronous setup borrow.");','if (newActiveSetupBorrows != 0) throw new InvalidOperationException("Cannot dispose producer during a synchronous setup borrow.");'),
 ('prebinding_samples_epoch',L,'internal static void EnsureTimeExport() => _ = NativeLibrary.GetExport(Bound.Value.handle, "time");','internal static void EnsureTimeExport() { _ = NativeLibrary.GetExport(Bound.Value.handle, "time"); _ = NewLinuxFirstUseTime.Observe(); }'),
 ('missing_time_export_refused',L,'NativeLibrary.GetExport(Bound.Value.handle, "time")','NativeLibrary.GetExport(Bound.Value.handle, "NEW_TEST_TIME_EXPORT_ABSENT")'),
]
def main():
 out=ROOT/'runtime/gs-foundation/setup-clock-linux-x64/mutations';out.mkdir(parents=True,exist_ok=True);results=[]
 for name,path,before,after in MUTANTS:
  source=(ROOT/path).read_text();assert source.count(before)==1,(name,source.count(before));trial=out/name;trial.mkdir(exist_ok=True)
  for p in FILES:
   d=trial/p;d.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/p,d)
  (trial/path).write_text(source.replace(before,after))
  build=subprocess.run([DOTNET,'build','tests/GsFoundation.SetupClock.LinuxX64/GsFoundation.SetupClock.LinuxX64.Tests.csproj','-c','Release','-p:UseSharedCompilation=false','-m:1'],cwd=trial,capture_output=True,text=True,timeout=90)
  if build.returncode:raise RuntimeError(name+' failed to compile, not a killed executable mutant\n'+build.stdout+build.stderr)
  env=os.environ.copy();env.pop('GS_SETUP_CLOCK_EVIDENCE',None)
  executed=subprocess.run([DOTNET,'runtime/gs-foundation/setup-clock-linux-x64/bin/tests/Release/net8.0/GsFoundation.SetupClock.LinuxX64.Tests.dll'],cwd=trial,env=env,capture_output=True,text=True,timeout=20)
  if executed.returncode==0:raise RuntimeError('SURVIVED '+name)
  diagnostic=next((x.strip() for x in (executed.stdout+executed.stderr).splitlines() if 'Exception:' in x),'nonzero executable result')
  results.append({'name':name,'compiled':True,'exitCode':executed.returncode,'diagnostic':diagnostic});print('KILLED '+name,flush=True)
 artifact={'sourceSha256':{p:hashlib.sha256((ROOT/p).read_bytes()).hexdigest() for p in [P,S,L,"tests/GsFoundation.SetupClock.LinuxX64/Program.cs"]},'count':len(results),'allCompiledAndKilled':True,'ownLoopbackOnly':True,'originalExecuted':False,'results':results}
 (DOC/'evidence/compiled-mutations.json').write_text(json.dumps(artifact,indent=2)+'\n')
if __name__=='__main__':main()
