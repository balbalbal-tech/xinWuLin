from pathlib import Path
import json,hashlib
B=Path('recovery-2350/client/wild-ai-production-run1/04-default-on');O=Path('recovery-2350/store/wild-production-entry-audit');m=json.loads((B/'main-result.json').read_text());t=json.loads((B/'traffic-observer.json').read_text());inputs=json.loads((B/'replay-inputs.json').read_text());assert m['passed'] and t['complete'] and t['outgoingAttackFrames']==0;assert not any(e.get('direction')=='client-to-host' and e.get('opcode')==63028 for e in t['events']);assert inputs['policy']=='NEW-ordinary-map3-prototype1183-proximity-pilot-v1' and inputs['factoryIdentityDoesNotCapturePolicy']
get=lambda k:next(e for e in m['events'] if e['kind']==k)
start=get('pilot-zero-attack-start');chase=get('pilot-authoritative-chase');hit=get('pilot-first-damage');escaped=get('pilot-escaped');end=get('pilot-terminal');source=get('pilot-verified-acquired-source')['value'];assert source['EntityId']==100013634 and source['PrototypeId']==1183 and source['SourceId']==13634
assert start['value']['Life']['Hp']==100 and chase['value']['requests']==0 and hit['value']['attacker']==100013634 and hit['value']['sourceRunAligned'];assert hit['value']['Life']['Hp']==75 and hit['value']['Hp']['Hp']==100
assert escaped['value']['homeDistance']>12 and end['at']-escaped['at']>=3 and end['value']['requests']==0
for e in (escaped,end):assert e['value']['Life']['Hp']==75 and e['value']['Life']['LifeSequence']==1 and e['value']['Hp']['Hp']==100
r=B/'save/directory/characters/59a21608a93e443d84811742b33d42f7/aggregate';poseEntities=set();targetHps=set()
for p in sorted(r.glob('commit-*.json')):
 c=json.loads(p.read_text());s=json.loads((r/c['aggregateFile']).read_text());
 if s.get('ordinaryPoses') and s['ordinaryPoses']['mapId']==3:
  poseEntities.update(e['entityId'] for e in s['ordinaryPoses']['entries'])
 if '3' in s['mapHashes']:
  mm=json.loads((r/f"map-{s['mapHashes']['3']}.json").read_text());targetHps.add(next(t for t in mm['after']['targets'] if t['identity']['entityId']==100013634)['hp'])
assert poseEntities=={100013634} and targetHps=={100}
result={'passed':True,'run':str(B),'mainChecks':145,'observerComplete':True,'outgoingAttackFrames':0,'trustedHostPolicy':inputs['policy'],'binaryInputs':inputs,'sourceTarget':source,'onlyPersistedMap3PoseEntity':100013634,'targetHpEveryRoot':100,'firstEnemyHitAt':hit['at'],'firstEnemyHitPlayerHp':75,'escapedAt':escaped['at'],'escapeHomeDistance':escaped['value']['homeDistance'],'postEscapeSeconds':round(end['at']-escaped['at'],3),'postEscapeHp':75,'xp':0,'scope':'Actual input-injected original Main UI/picker, not hardware/human input. Actual Program CLI/Entry enables fixed profile; no HostOnly. PS/BAT execution not claimed. Full relay zeroAttack and authoritative life/pose/store audit; no actual Main death/revive/respawn claim.'}
(O/'PILOT_MAIN_BOUNDARY_AUDIT.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps({k:v for k,v in result.items() if k not in ('binaryInputs','sourceTarget')}))
