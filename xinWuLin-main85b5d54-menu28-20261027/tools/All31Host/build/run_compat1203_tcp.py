from pathlib import Path
import subprocess,time,signal,json,hashlib
W=Path.cwd();T=W/'new-world-all31-combat-host-20261026';run=T/'results'/('tcp-guide1203-'+time.strftime('%H%M%S'));run.mkdir();save=run/'fresh-save'
args=[str(W/'recovery-20261024/sdk/dotnet'),str(T/'build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll'),'--configured-world-profile','new-configured-world-v1','--configured-world-navigation','NEW-map168-map170-point-agent-isolated-test-v1','--configured-world-config',str(W/'experimental-road170-profile-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json'),'--configured-world-assets',str(W/'new-world-quest1201-host-20261026/build/client'),'--configured-world-population',str(W/'semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json'),'--configured-world-npc-source',str(W/'population-task-acceptance-matrix-20261026/runtime-source-v1/npc-readonly-source.v1.json.gz'),'--configured-world-start-map','1','--configured-world-quest-execution','NEW-worlddb-quest1201-execution-v1','--configured-world-quest-policy',str(W/'new-world-quest-execution-source-20261026/config/quest1201-new-policy.v1.json'),'--configured-world-combat','NEW-worlddb-quest1201-combat1202-v1','--configured-world-combat-registry',str(W/'new-world-authoritative-combat-core-20261026/config/monster1087-registry.v1.json'),'--configured-world-guide','NEW-worlddb-quest1203-explicit-guide2-test-v1','--data-dir',str(save),'--port','19186']
script=W/'new-world-quest1203-runtime-qa-20261026/raw_tcp_guide1203.py';receipts=[]
for phase in ['fresh','reopened']:
 with (run/f'host-{phase}.log').open('w') as log:
  p=subprocess.Popen(args,stdout=log,stderr=subprocess.STDOUT);started=time.time()
  try:
   for _ in range(600):
    if p.poll() is not None:raise RuntimeError('host exited early: '+str(p.returncode)+' '+(run/f'host-{phase}.log').read_text()[-2000:])
    if (save/'guide1203.access-token').exists() and 'listening 127.0.0.1:19186' in (run/f'host-{phase}.log').read_text():break
    time.sleep(.1)
   else:raise TimeoutError('host start')
   cmd=['python','-B',str(script),'--execute','--phase',phase,'--port','19186','--token-file',str(save/'guide1203.access-token'),'--out',str(run/phase)]
   if phase=='reopened':cmd+=['--expect-fresh',str(run/'fresh/result.json')]
   tested=subprocess.run(cmd,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,timeout=360)
   (run/f'raw-{phase}.stdout').write_text(tested.stdout)
   if tested.returncode:raise RuntimeError('raw failed '+phase+' '+tested.stdout[-2500:])
  finally:
   p.send_signal(signal.SIGTERM) if p.poll() is None else None
   try:code=p.wait(timeout=15)
   except subprocess.TimeoutExpired:p.kill();code=p.wait()
   receipts.append(dict(phase=phase,exitCode=code,elapsed=time.time()-started,pid=p.pid))
  if code!=0:raise RuntimeError('host nonzero '+str(code))
proof=dict(receipts=receipts,serverSha256=hashlib.sha256(Path(args[1]).read_bytes()).hexdigest(),sharedSha256=hashlib.sha256((T/'build/server/bin/Release/net8.0/Jianxia2.Shared.dll').read_bytes()).hexdigest(),sameSave=str(save),actualRestart=True,engineExecuted=False)
(run/'restart-receipt.json').write_text(json.dumps(proof,indent=2));(T/'results/latest-tcp-run.json').write_text(json.dumps({'directory':str(run)},indent=2));print(json.dumps(proof,indent=2))
