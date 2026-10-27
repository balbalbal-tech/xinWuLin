from pathlib import Path
import subprocess,time,signal,json,hashlib,sys
W=Path.cwd();T=W/'new-world-quest1203-host-20261026';run=T/'results'/('probe-'+Path(sys.argv[1]).stem+'-'+time.strftime('%H%M%S'));run.mkdir();save=run/'fresh-save'
args=[str(W/'recovery-20261024/sdk/dotnet'),str(T/'build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll'),'--configured-world-profile','new-configured-world-v1','--configured-world-navigation','NEW-map168-map170-point-agent-isolated-test-v1','--configured-world-config',str(W/'experimental-road170-profile-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json'),'--configured-world-assets',str(W/'new-world-quest1201-host-20261026/build/client'),'--configured-world-population',str(W/'semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json'),'--configured-world-npc-source',str(W/'population-task-acceptance-matrix-20261026/runtime-source-v1/npc-readonly-source.v1.json.gz'),'--configured-world-start-map','1','--configured-world-quest-execution','NEW-worlddb-quest1201-execution-v1','--configured-world-quest-policy',str(W/'new-world-quest-execution-source-20261026/config/quest1201-new-policy.v1.json'),'--configured-world-combat','NEW-worlddb-quest1201-combat1202-v1','--configured-world-combat-registry',str(W/'new-world-authoritative-combat-core-20261026/config/monster1087-registry.v1.json'),'--configured-world-guide','NEW-worlddb-quest1203-explicit-guide2-test-v1','--data-dir',str(save),'--port','19172']
script=W/'new-world-quest1203-runtime-qa-20261026'/Path(sys.argv[1]).name
assert script.is_file() and script.name.startswith('raw_')
with (run/'host.log').open('w') as log:
 p=subprocess.Popen(args,stdout=log,stderr=subprocess.STDOUT);started=time.time()
 try:
  for _ in range(600):
   if p.poll() is not None:raise RuntimeError('host exited '+(run/'host.log').read_text()[-2000:])
   if (save/'guide1203.access-token').exists() and 'listening 127.0.0.1:19172' in (run/'host.log').read_text():break
   time.sleep(.1)
  else:raise TimeoutError('host startup')
  result=subprocess.run(['python','-B',str(script),'--execute','--port','19172','--token-file',str(save/'guide1203.access-token'),'--out',str(run/'evidence')],stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,timeout=180)
  (run/'probe.stdout').write_text(result.stdout)
  if result.returncode:raise RuntimeError('probe failed '+result.stdout[-2500:])
 finally:
  if p.poll() is None:p.send_signal(signal.SIGTERM)
  try:code=p.wait(timeout=15)
  except subprocess.TimeoutExpired:p.kill();code=p.wait()
 proof=dict(pid=p.pid,hostExitCode=code,allOwnedProcessesStopped=True,elapsed=time.time()-started,engineExecuted=False,serverSha256=hashlib.sha256(Path(args[1]).read_bytes()).hexdigest(),probeSha256=hashlib.sha256(script.read_bytes()).hexdigest())
 (run/'process-receipt.json').write_text(json.dumps(proof,indent=2)+'\n')
 assert code==0
 if script.name=='raw_movement_read_cancel_probe.py':
  with (run/'reopened-host.log').open('w') as restartlog:
   second=subprocess.Popen(args,stdout=restartlog,stderr=subprocess.STDOUT)
   try:
    for _ in range(600):
     if second.poll() is not None:raise RuntimeError('restart exited')
     if 'listening 127.0.0.1:19172' in (run/'reopened-host.log').read_text():break
     time.sleep(.1)
    else:raise TimeoutError('restart startup')
    reopened=subprocess.run(['python','-B',str(script),'--execute','--phase','reopened','--expect-fresh',str(run/'evidence/result.json'),'--port','19172','--token-file',str(save/'guide1203.access-token'),'--out',str(run/'reopened')],stdout=subprocess.PIPE,stderr=subprocess.STDOUT,text=True,timeout=180)
    (run/'reopened.stdout').write_text(reopened.stdout)
    if reopened.returncode:raise RuntimeError('reopened probe failed '+reopened.stdout[-2500:])
   finally:
    if second.poll() is None:second.send_signal(signal.SIGTERM)
    try:secondcode=second.wait(timeout=15)
    except subprocess.TimeoutExpired:second.kill();secondcode=second.wait()
   proof.update(restartedHostPid=second.pid,restartedHostExitCode=secondcode,actualRestart=True)
   assert secondcode==0
   (run/'process-receipt.json').write_text(json.dumps(proof,indent=2)+'\n')
 (T/'results'/('latest-'+script.stem+'.json')).write_text(json.dumps({'directory':str(run)},indent=2)+'\n')
 print(json.dumps(proof,indent=2))
