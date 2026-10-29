"""Postflight of real observer output only; never sends gameplay data."""
import json,pathlib,math,sys,hashlib
TARGET=100013186

def audit(rows,clientResult):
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
if __name__=='__main__':
 p=pathlib.Path(sys.argv[1]);rows=[json.loads(x) for x in p.read_text().splitlines()];client=json.loads(pathlib.Path(sys.argv[2]).read_text());result=audit(rows,client);result['wireSha256']=hashlib.sha256(p.read_bytes()).hexdigest();print(json.dumps(result))
