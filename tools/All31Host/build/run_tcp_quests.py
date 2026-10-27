#!/usr/bin/env python3
"""Own isolated TCP host only; no engine/9007. Bearers stay memory-only, not logged."""
from pathlib import Path
import json,socket,struct,subprocess,time,signal,hashlib,uuid
W=Path.cwd();T=W/'new-world-all31-combat-host-20261026';run=T/'results'/('tcp-all31-quests-'+time.strftime('%H%M%S'));run.mkdir();save=run/'fresh-save';port=19184
MODE='NEW-all31-source-gated-combat-quest1201-1203-v1';REG='a679db3057e01b1f7927ac59f4712f12bf97bcaab2a77d73c2a124ed528fb990'
CONFIG='b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8';NPC='320e81ce58726da1cf4b718ab3a8e5444aaa072380bfa288cc6ede4c60120b10';POLICY='84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7';GM='NEW-worlddb-quest1203-explicit-guide2-test-v1';GP='NEW-quest1203-guide2-explicit-confirm-v1'
scopes={r['mapId']:r for r in json.loads((W/'new-world-all31-combat-core-20261026/evidence/tests.json').read_text())['mapScopes']};checks=[];sessions=[]
def check(name,ok,**data):
 checks.append(dict(name=name,passed=bool(ok),**data));assert ok,name
args=[str(W/'recovery-20261024/sdk/dotnet'),str(T/'build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll'),'--configured-world-profile','new-configured-world-v1','--configured-world-navigation','NEW-map168-map170-point-agent-isolated-test-v1','--configured-world-config',str(W/'experimental-road170-profile-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json'),'--configured-world-assets',str(W/'new-world-quest1201-host-20261026/build/client'),'--configured-world-population',str(W/'semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json'),'--configured-world-npc-source',str(W/'population-task-acceptance-matrix-20261026/runtime-source-v1/npc-readonly-source.v1.json.gz'),'--configured-world-start-map','1','--configured-world-quest-execution','NEW-worlddb-quest1201-execution-v1','--configured-world-quest-policy',str(W/'new-world-quest-execution-source-20261026/config/quest1201-new-policy.v1.json'),'--configured-world-all31-combat',MODE,'--configured-world-all31-registry',str(W/'new-world-all31-combat-registry-20261026/config/registry.v1.json'),'--data-dir',str(save),'--port',str(port)]

receipts=[]
for phase in ['fresh','reopened']:
 with (run/f'host-{phase}.log').open('w') as log:
  proc=subprocess.Popen(args,stdout=log,stderr=subprocess.STDOUT)
  try:
   for _ in range(600):
    if proc.poll() is not None:raise RuntimeError((run/f'host-{phase}.log').read_text()[-3000:])
    if 'listening 127.0.0.1:'+str(port) in (run/f'host-{phase}.log').read_text():break
    time.sleep(.1)
   else:raise TimeoutError('host start')
   cmd=['python','-B',str(T/'build/qa/raw_tcp_guide1203.py'),'--execute','--phase',phase,'--port',str(port),'--token-file',str(save/'all31combat.access-token'),'--out',str(run/phase),'--registry-file',str(W/'new-world-all31-combat-registry-20261026/config/registry.v1.json'),'--protocol-file',str(W/'new-world-quest1203-host-20261026/overlay/shared/New_ConfiguredGuide1203Protocol.cs')]
   if phase=='reopened':cmd+=['--expect-fresh',str(run/'fresh/result.json')]
   with (run/f'probe-{phase}.stdout').open('w') as output:tested=subprocess.run(cmd,stdout=output,stderr=subprocess.STDOUT,timeout=400)
   if tested.returncode:raise RuntimeError('quest probe failed '+phase+' '+(run/f'probe-{phase}.stdout').read_text()[-1500:])
  finally:
   if proc.poll() is None:proc.send_signal(signal.SIGTERM)
   try:code=proc.wait(20)
   except subprocess.TimeoutExpired:proc.kill();code=proc.wait()
   receipts.append(dict(phase=phase,pid=proc.pid,exitCode=code))
  if code!=0:raise RuntimeError('host nonzero')
(run/'restart.json').write_text(json.dumps(dict(status='PASS',actualRestart=True,receipts=receipts,engine=False),indent=2));print(run)
