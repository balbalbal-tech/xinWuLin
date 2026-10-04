#!/usr/bin/env python3
"""Bounded compiled own-code mutations; only executable assertions kill."""
import hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/candidate-mode0-setup';DOTNET=os.environ.get('DOTNET','dotnet');A='server/GS/SetupSendLinuxX64/NewLinuxAcceptCandidate.cs';S='server/GS/SetupSendLinuxX64/NewLinuxCandidateMode0Setup.cs'
GUARD='if (newSetupAttempted) throw new InvalidOperationException("NEW candidate setup admits only one attempt.");'
MUTANTS=[
 ('source_mode_forced0',A,'field18 ?? throw new InvalidOperationException("Unknown source setup mode.")','0'),
 ('wrong_source_selector',A,'field18 ?? throw new InvalidOperationException("Unknown source setup mode.")','field1c ?? throw new InvalidOperationException("Unknown source setup mode.")'),
 ('wrong_mode_domain',S,'if (sourceSetupMode != 0)','if (sourceSetupMode == 0)'),
 ('missing_once_admission',S,GUARD,'// mutant omits one-shot admission'),
 ('repeat_closes_successful_owner',S,GUARD,'if (newSetupAttempted) { Dispose(); throw new InvalidOperationException("NEW candidate setup admits only one attempt."); }'),
 ('repeat_writes_new_output',S,'ObjectDisposedException.ThrowIf(closed, this);','sourceOutputs = default; ObjectDisposedException.ThrowIf(closed, this);'),
 ('repeat_clears_prior_states',S,'ObjectDisposedException.ThrowIf(closed, this);','newSetupOutputs = default; ObjectDisposedException.ThrowIf(closed, this);'),
 ('detached_state_copy',S,'int result = NewLinuxProcessMode0Setup.Recovered_SetupMode0(socket, ref newSetupOutputs);','var detached = newSetupOutputs; int result = NewLinuxProcessMode0Setup.Recovered_SetupMode0(socket, ref detached);'),
 ('fabricated_success_result',S,'return result; // Setup0/1 only','return 1; // Setup0/1 only'),
 ('rollback_copied_output',S,'sourceOutputs = newSetupOutputs; // Preserve','sourceOutputs = default; // Preserve'),
 ('omit_zero_cleanup',S,'if (result != 1) Dispose();','if (result == int.MinValue) Dispose();'),
 ('omit_exception_cleanup',S,'Dispose(); // Same actual owner;','// mutant omits exception cleanup; same actual owner;'),
 ('close_success_instead',S,'if (result != 1) Dispose();','if (result == 1) Dispose();'),
 ('wrong_candidate_gate',S,'lock (gate)\n        {','lock (new object())\n        {'),
 ('replace_process_producer',S,'NewLinuxProcessMode0Setup.Recovered_SetupMode0(socket, ref newSetupOutputs)','Recovered_LinuxMode0SetupSender.Recovered_SetupMode0(socket, new Recovered_Mode0SetupProducer(0), ref newSetupOutputs)'),
]
def main():
 paths=[r['path'] for r in json.loads((DOC/'baseline.json').read_text())['files']]+[S,'tests/GsFoundation.CandidateMode0Setup/Program.cs','tests/GsFoundation.CandidateMode0Setup/GsFoundation.CandidateMode0Setup.Tests.csproj'];results=[]
 for name,path,before,after in MUTANTS:
  folder=ROOT/'runtime/gs-foundation/candidate-mode0-setup/mutations'/name;folder.mkdir(parents=True,exist_ok=True)
  for f in paths:
   p=folder/f;p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/f,p)
  p=folder/path;t=p.read_text();assert t.count(before)==1,(name,t.count(before));p.write_text(t.replace(before,after))
  build=subprocess.run([DOTNET,'build','tests/GsFoundation.CandidateMode0Setup/GsFoundation.CandidateMode0Setup.Tests.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false'],cwd=folder,capture_output=True,text=True,timeout=120);assert build.returncode==0,build.stdout+build.stderr
  run=subprocess.run([DOTNET,'runtime/gs-foundation/candidate-mode0-setup/bin/tests/Release/net8.0/GsFoundation.CandidateMode0Setup.Tests.dll'],cwd=folder,capture_output=True,text=True,timeout=30);output=run.stdout+run.stderr;assert run.returncode!=0 and 'Unhandled exception. System.Exception:' in output,(name,output)
  results.append({'name':name,'path':path,'before':before,'after':after,'sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'compiled':True,'killedByAssertion':True,'result':output.replace(str(folder),'<mutant>')});print('PASS killed '+name,flush=True)
 (DOC/'evidence/compiled-mutations.json').write_text(json.dumps({'mutants':results,'compileErrorsCountAsKill':False,'timeoutsCountAsKill':False,'originalExecuted':False},indent=2)+'\n')
if __name__=='__main__':main()
