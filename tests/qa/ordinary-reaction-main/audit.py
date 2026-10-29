"""Postflight of real observer output only; never sends gameplay data."""
import json,pathlib,math,sys,hashlib
TARGET=100013186

def original_attack_audit(rows,clientResult):
 checks=[]
 def require(label,condition):
  if not condition:raise AssertionError(label)
  checks.append(label)
 require('nonempty monotonic wire sequence',bool(rows) and [r['sequence'] for r in rows]==list(range(1,len(rows)+1)))
 joins=[r for r in rows if r['direction']=='client-to-host' and r['opcode']==63000]
 require('exact one actual join',len(joins)==1)
 joinReplies=[r for r in rows if r['direction']=='host-to-client' and r['opcode']==63001]
 require('actual accepted join',len(joinReplies)==1 and joinReplies[0]['fields']['accepted'] is True)
 require('no travel',not any(r['opcode']==63004 for r in rows))
 roster=[r for r in rows if r['direction']=='host-to-client' and r['opcode']==63006]
 require('actual roster delivered',bool(roster))
 pages=roster[-1]['fields']['pages'];epoch=roster[-1]['fields']['mapEpoch']
 require('complete roster pages',sorted({r['fields']['page'] for r in roster if r['fields']['mapEpoch']==epoch})==list(range(pages)))
 acks=[r for r in rows if r['direction']=='client-to-host' and r['opcode']==63007 and r['fields']['mapEpoch']==epoch]
 require('real complete roster ACKs',sorted({r['fields']['page'] for r in acks})==list(range(pages)))
 finalAck=max(acks,key=lambda r:r['sequence'])
 entities=[e for r in roster for e in r['fields'].get('targetEntities',[])]
 require('original target source identified',len(entities)==1 and entities[0].get('prototypeId')==1087)
 target=entities[0]
 attacks=[r for r in rows if r['direction']=='client-to-host' and r['opcode']==63028]
 require('actual product attack exists',bool(attacks))
 require('only selected source attacked',all(r['fields']['entityId']==TARGET for r in attacks))
 attack=attacks[0];a=attack['fields']
 beforeAcks=[r for r in acks if r['sequence']<attack['sequence']]
 require('all roster pages ACKed before attack',sorted({r['fields']['page'] for r in beforeAcks})==list(range(pages)))
 for ack in beforeAcks:
  require('roster page precedes ACK '+str(ack['fields']['page']),any(r['fields']['mapEpoch']==epoch and r['fields']['page']==ack['fields']['page'] and r['sequence']<ack['sequence'] for r in roster))
 finalAck=max(beforeAcks,key=lambda r:r['sequence'])
 require('attack after complete ACK',attack['sequence']>finalAck['sequence'] and a['mapEpoch']==epoch)
 require('attack roster same generation alive',target.get('generation')==a['generation'] and target.get('alive') is True)
 moves=[r for r in rows if r['direction']=='client-to-host' and r['opcode']==63002 and finalAck['sequence']<r['sequence']<attack['sequence']]
 require('real movement before attack',bool(moves))
 clicks=[o for o in clientResult['observations'] if o.get('stage')=='target-click-before']
 require('one actual target click marker',len(clicks)==1)
 click=clicks[0]
 clickDistance=math.hypot(click['x']-target['x'],click['z']-target['z'])
 require('target click starts strictly outside1.5',clickDistance>1.5 and abs(clickDistance-click['distanceToTarget'])<.0001 and click['mapEpoch']==epoch)
 postClickMoves=[r for r in moves if r['fields'].get('revision')==click['worldRevision'] and r['fields'].get('mapEpoch')==click['mapEpoch']]
 require('new actual Move from target-click revision',len(postClickMoves)==1)
 selectedMove=postClickMoves[0]
 beforeStates=[r['fields']['position'] for r in rows if r['direction']=='host-to-client' and r['opcode'] in (63001,63003) and r['sequence']<selectedMove['sequence'] and 'position' in r.get('fields',{}) and r['fields']['position'].get('revision')==click['worldRevision'] and r['fields']['position'].get('mapEpoch')==click['mapEpoch']]
 require('click marker matches actual preMove authority',bool(beforeStates) and math.hypot(beforeStates[-1]['x']-click['x'],beforeStates[-1]['z']-click['z'])<.0001)
 advanced=[r['fields']['position'] for r in rows if r['direction']=='host-to-client' and r['opcode']==63003 and selectedMove['sequence']<r['sequence']<attack['sequence'] and 'position' in r['fields'] and r['fields']['position']['revision']>click['worldRevision']]
 require('new authority movement after target click',any(math.hypot(p['x']-click['x'],p['z']-click['z'])>.1 for p in advanced))
 states=[r['fields']['position'] for r in rows if r['direction']=='host-to-client' and r['opcode']==63003 and r['sequence']<attack['sequence'] and 'position' in r['fields']]
 require('server state before attack',bool(states))
 pos=states[-1];distance=math.hypot(pos['x']-target['x'],pos['z']-target['z'])
 require('server authority contact <=1.5',distance<=1.5 and pos['mapEpoch']==a['mapEpoch'] and pos['revision']==a['worldRevision'])
 replies=[r for r in rows if r['direction']=='host-to-client' and r['opcode']==63030 and r['fields']['requestSequence']==a['requestSequence']]
 require('server committed matching attack',len(replies)==1 and replies[0]['fields']['code']=='Committed' and replies[0]['sequence']>attack['sequence'])
 hp=[(r,e) for r in rows if r['direction']=='host-to-client' and r['opcode']==63029 for e in r['fields'].get('targetRows',[])]
 initial=[(r,e) for r,e in hp if r['sequence']<attack['sequence']]
 after=[(r,e) for r,e in hp if r['sequence']>replies[0]['sequence']]
 require('initial authoritative target HP100 same scope',bool(initial) and initial[-1][1]['hp']==100 and initial[-1][1]['maxHp']==100 and initial[-1][1]['generation']==a['generation'] and initial[-1][1]['targetRevision']==a['targetRevision'] and initial[-1][0]['fields']['mapEpoch']==a['mapEpoch'] and initial[-1][0]['fields']['mapId']==a['mapId'])
 require('first committed authoritative HP75',bool(after) and after[0][1]['hp']==75 and after[0][1]['generation']==a['generation'] and after[0][1]['maxHp']==100 and after[0][1]['targetRevision']>a['targetRevision'] and after[0][0]['fields']['mapEpoch']==a['mapEpoch'] and after[0][0]['fields']['mapId']==a['mapId'])
 return {'status':'PASS_ACTUAL_TCP_ONLY_NOT_INPUT_PROOF','checks':checks,'target':TARGET,'clickBeforeDistance':clickDistance,'clickBeforeRevision':click['worldRevision'],'postClickMoveSequence':selectedMove['sequence'],'attackWireSequence':attack['sequence'],'contactDistance':distance,'attackRequestSequence':a['requestSequence'],'initialHp':100,'firstPostCommitHp':75,'inputEventAndPickProof':'REQUIRES separate actual Main fixture result','windowsGpuProof':False}

def audit(rows,client):
 result=original_attack_audit(rows,client);checks=result['checks']
 def require(name,value):
  if not value:raise AssertionError(name)
  checks.append(name)
 require('no observation errors',not any('observationError'in r for r in rows))
 attack=[r for r in rows if r['direction']=='client-to-host' and r['opcode']==63028]
 reaction=[r for r in rows if r['direction']=='host-to-client' and r['opcode']==63053]
 require('exact one actual attack and server reaction',len(attack)==len(reaction)==1)
 r=reaction[0];f=r['fields'];a=attack[0]['fields']
 joined=next(x['fields'] for x in rows if x['direction']=='host-to-client' and x['opcode']==63001)
 require('reaction authenticated selected owner from Join',joined.get('ordinaryReactionMode')=='NEW-ordinary-source-reactive-facing-v1' and f['targetCharacterId']==joined['ordinaryReactionCharacterId'] and f['connectionGeneration']==joined['guideConnectionGeneration'])
 reply=next(x for x in rows if x['direction']=='host-to-client' and x['opcode']==63030 and x['fields']['requestSequence']==a['requestSequence'])
 require('reaction after committed result exact combat identity',reply['sequence']<r['sequence'] and reply['fields']['code']=='Committed' and all(f[k]==reply['fields'][k] for k in ['mapId','mapEpoch','worldRevision','combatInstanceId','combatRevision','checkpoint']))
 require('reaction same target and monotonic request owner',f['entityId']==a['entityId']==TARGET and f['generation']==a['generation'] and f['reactionSequence']==a['requestSequence'] and f['version']==1)
 hp=[x for x in rows if x['direction']=='host-to-client' and x['opcode']==63029 and reply['sequence']<x['sequence']<r['sequence']]
 require('complete matching health before reaction',bool(hp) and [x['fields']['page'] for x in hp]==list(range(hp[0]['fields']['pages'])) and all(all(x['fields'][k]==f[k] for k in ['mapId','mapEpoch','combatInstanceId','combatRevision','checkpoint']) for x in hp))
 health=[e for x in hp for e in x['fields'].get('targetRows',[])]
 require('reaction exact surviving health life revision',len(health)==1 and f['hp']==health[0]['hp']==75 and f['generation']==health[0]['generation'] and f['targetRevision']==health[0]['targetRevision'])
 states=[x['fields']['position'] for x in rows if x['direction']=='host-to-client' and x['opcode']==63003 and reply['sequence']<x['sequence']<r['sequence']]
 require('server state before reaction',bool(states) and states[-1]['revision']==f['worldRevision'] and states[-1]['mapEpoch']==f['mapEpoch'])
 entity=next(e for x in rows if x['opcode']==63006 for e in x['fields'].get('targetEntities',[]) if e['entityId']==TARGET)
 dx=states[-1]['x']-entity['x'];dz=states[-1]['z']-entity['z'];length=math.hypot(dx,dz)
 require('direction independently recomputed from actual selected player',length>0 and abs(f['directionX']-dx/length)<1e-9 and abs(f['directionZ']-dz/length)<1e-9)
 visual=[o for o in client['observations'] if o.get('stage')=='reaction-admitted'];terminal=[o for o in client['observations'] if o.get('stage')=='reaction-terminal']
 require('actual client observation same wire event',len(visual)==len(terminal)==1 and visual[0]['server']==f)
 require('actual facing final HP preserved',terminal[0]['hp']==75 and abs(math.remainder(terminal[0]['actualHeading']-terminal[0]['expectedHeading'],2*math.pi))<=.03)
 result.update(status='PASS_ACTUAL_REACTION_INPUT_TCP_AND_FACING',checks=checks,reactionSequence=f['reactionSequence'],scope='NEW ordinary facing only; not pursuit/damage/full original GS AI')
 return result
if __name__=='__main__':
 rows=[json.loads(x) for x in pathlib.Path(sys.argv[1]).read_text().splitlines()];client=json.loads(pathlib.Path(sys.argv[2]).read_text());print(json.dumps(audit(rows,client)))
