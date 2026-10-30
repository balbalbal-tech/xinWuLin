from pathlib import Path
import json,sys
O=Path('recovery-2350/store/wild-death-interaction-audit')
for name in sys.argv[1:]:
 r=Path('recovery-2350/client')/name;m=json.loads((r/'main-result.json').read_text());frames=json.loads((r/'death-render-frames.json').read_text());roots=json.loads((O/(name+'-ROOT_AUDIT.json')).read_text());assert roots['deaths']==1 and len(roots['respawns'])==1
 zero=next(e for e in m['events'] if e['kind']=='death-first-authoritative-zero-frame');finished=[e for e in m['events'] if e['kind']=='actual-source-animation-finished' and e['value']['clip']=='death'];respawn=next(e for e in m['events'] if e['kind']=='death-baseline-natural-respawn');transitions=[];prior=None
 for f in frames:
  state=(f['Visible'],f['Dead'],f['clip'],f['hp']['Generation'])
  if state!=prior:transitions.append({'at':f['at'],'visible':f['Visible'],'dead':f['Dead'],'clip':f['clip'],'generation':f['hp']['Generation'],'hp':f['hp']['Hp'],'animationPlaying':f['animationPlaying'],'pickable':f['pickable']});prior=state
  assert f['requests']==4
 afterZeroInputs=[{'at':e['at'],'kind':e['kind']} for e in m['events'] if e['at']>zero['at'] and (e['kind']=='input' or e['kind'].startswith('death-input-'))]
 assert len(finished)==1
 hidden=[f for f in frames if not f['Visible'] and f['hp']['Hp']==0];assert hidden and all(f['at']>=finished[0]['at'] for f in hidden)
 before=[e for e in m['events'] if e['kind']=='death-input-before-press'];after=[e for e in m['events'] if e['kind']=='death-input-after-press']
 if before:
  assert len(before)==len(after)==1;a=before[0]['value']['snapshot'];b=after[0]['value']['snapshot'];assert a['owner']==b['owner'] and a['owner'] and a['visible'] and b['visible'] and a['dead'] and b['dead'] and a['clip']==b['clip']=='death' and not b['cancelled'] and not b['naturalFinished']
 dead=roots['hits'][-1];sp=roots['respawns'][0];result={'timingAuditPassed':True,'mainPassed':m['passed'],'productGapReproduced':not finished,'run':str(r),'uniqueStoreDeathRoot':dead['root'],'respawnRoot':sp['root'],'serverLogicalRespawnDelayMilliseconds':sp['observedAtMilliseconds']-dead['diedAtMilliseconds'],'firstHpZeroObservedAt':zero['at'],'sourceDeathFinishedEvents':[{'at':x['at'],'actor':x['value']['actor'],'animation':x['value']['animation']} for x in finished],'renderObservationTransitions':transitions,'inputEventsAfterFirstHpZero':afterZeroInputs,'frames':len(frames),'observedRespawnDelaySeconds':respawn['value']['elapsedSinceObservedHp0'],'scope':'Correlates actual Main actor/AnimationPlayer observations with independently audited Store roots. These logs are not a claim that Store proves rendered pixels. No manufactured HP, animation_finished event or timer.'};(O/(name+'-TIMING_AUDIT.json')).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
