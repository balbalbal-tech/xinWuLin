#!/usr/bin/env python3
"""Twelve finite compiled mutants in one private source-only temporary copy."""
import json,os,subprocess,tempfile
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'docs/gs-foundation/accept-batch/evidence'
L='server/GS/SetupSendLinuxX64/New_LinuxAcceptBatch.cs';A='server/GS/AsyncStream/New_AsyncBatchField98.cs'
CASES=[
 ('ignore_source08_quota',L,[('batch.NewAcceptedThisCall < scope.SourceLimit08','batch.NewAcceptedThisCall < capacity')]),
 ('ignore_output_capacity',L,[('batch.NewSourceCount < capacity &&','batch.NewSourceCount < 32 &&')]),
 ('omit_actual_field98_write',A,[('body.Recovered_StoreBatchValueAt98(sourceValue);','// mutant: source store omitted')]),
 ('field98_constant_zero',A,[('Recovered_ValueAt98 = unchecked((uint)value);','Recovered_ValueAt98 = 0;')]),
 ('row_binds_different_body',L,[('rows[index].BodyBinding = body;','rows[index].BodyBinding = new object();')]),
 ('uncounted_current_not_released',L,[('TryRelease(ref pendingCurrent, -1, ref first);','// mutant: uncounted current not released')],1),
 ('rollback_runs_forward',L,[('while (sourceCount > 0)\n        {\n            int index = --sourceCount;','int originalCount = sourceCount;\n        while (sourceCount > 0)\n        {\n            int index = originalCount - sourceCount; sourceCount--;')]),
 ('cleanup_stops_at_first_failure',L,[('first ??= failure;','first ??= failure;\n            throw;')]),
 ('take_keeps_disposal_permission',L,[('owner = owners[index]; owners[index] = null;','owner = owners[index]; // mutant: disposal permission not consumed')]),
 ('public_dispose_runs_forward',L,[('for (int index = owners.Length - 1; index >= 0; index--)','for (int index = 0; index < owners.Length; index++)')]),
 ('same_thread_shutdown_not_guarded','server/GS/SetupSendLinuxX64/Recovered_KG_SocketServerAcceptor.cs',[('newActiveEpollRegistrationSessions != 0 || newActiveAcceptBatchScope is not null','newActiveEpollRegistrationSessions != 0')]),
 ('cleanup_error_minted_as_source0',L,[('if (cleanup is not null) throw cleanup; // NEW failure, not source0.','// mutant: cleanup exception ignored and source0 returned')])]
def main():
 dotnet=os.environ.get('DOTNET','dotnet');rows=[];(ROOT/'runtime').mkdir(exist_ok=True)
 with tempfile.TemporaryDirectory(prefix='accept-batch-mutants-',dir=ROOT/'runtime') as temp:
  root=Path(temp)
  for directory in ['server/GS/AsyncStream','server/GS/TransportBuffer','server/GS/SetupPayload','server/GS/SocketStartup','server/GS/SetupSendLinuxX64','tests/GsFoundation.AcceptBatch']:
   for p in (ROOT/directory).iterdir():
    if p.suffix in ['.cs','.csproj']:
     q=root/p.relative_to(ROOT);q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes())
  with (OUT/'mutation-run.txt').open('w') as log:
   for item in CASES:
    name,path,replacements=item[:3];limit=item[3] if len(item)>3 else None;p=root/path;before=p.read_text();after=before
    for old,new in replacements:
     if limit is None and after.count(old)!=1:raise ValueError('nonunique anchor '+name)
     if limit is not None and old not in after:raise ValueError('missing anchor '+name)
     after=after.replace(old,new,limit or -1)
    p.write_text(after)
    try:
     build=subprocess.run([dotnet,'build','tests/GsFoundation.AcceptBatch/GsFoundation.AcceptBatch.Tests.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=120)
     log.write(name+'\n'+build.stdout);log.flush()
     if build.returncode:raise RuntimeError('compile failure is not mutation detection: '+name)
     run=subprocess.run([dotnet,'runtime/gs-foundation/accept-batch/bin/tests/Release/net8.0/GsFoundation.AcceptBatch.Tests.dll'],cwd=root,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,timeout=120)
     log.write(run.stdout);log.flush();rows.append({'name':name,'compiled':True,'runExit':run.returncode,'terminalOutput':run.stdout.strip().splitlines()[-9:]})
     (OUT/'mutation-progress.json').write_text(json.dumps(rows,indent=2)+'\n')
     print(name,'compiled; run exit',run.returncode,flush=True)
     if run.returncode==0:raise RuntimeError('surviving mutant '+name)
    finally:p.write_text(before)
 (OUT/'compiled-mutations.json').write_text(json.dumps({'qualification':'Inspect observed failures; no compile failure, timeout or unrelated environment error counts. Cleanup refusals may mask earlier assertions.','rows':rows},indent=2)+'\n')
if __name__=='__main__':main()
