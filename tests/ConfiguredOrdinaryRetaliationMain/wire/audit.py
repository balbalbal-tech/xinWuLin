"""Read-only audit: real Main input evidence + two transparent TCP connections."""
import json,pathlib,sys,hashlib
from original_attack_audit import original_attack_audit,TARGET
MODE='NEW-ordinary-persisted-player-life-v1'
EMPTY=hashlib.sha256(b'').hexdigest()
def audit(rows,client):
 checks=[]
 def require(name,value):
  if not value:raise AssertionError(name)
  checks.append(name)
 def select(cid,op,direction):return [r for r in rows if r['connectionId']==cid and r['opcode']==op and r['direction']==direction]
 def h(cid,op):return select(cid,op,'host-to-client')
 def c(cid,op):return select(cid,op,'client-to-host')
 require('global monotonic complete wire',bool(rows) and [r['sequence'] for r in rows]==list(range(1,len(rows)+1)))
 require('exact two serial connections',set(r['connectionId'] for r in rows)=={1,2} and max(r['sequence'] for r in rows if r['connectionId']==1)<min(r['sequence'] for r in rows if r['connectionId']==2))
 require('no observer error',not any('observationError' in r for r in rows))
 joins=[]
 for cid in (1,2):
  q=c(cid,63000);a=h(cid,63001)
  require(f'connection{cid} one actual accepted Join',len(q)==len(a)==1 and a[0]['fields']['accepted'] is True)
  joins.append(a[0]['fields'])
  require(f'connection{cid} negotiated ordinary life',a[0]['fields']['ordinaryPlayerLifeMode']==MODE and a[0]['fields']['ordinaryPlayerLifeConnectionGeneration']==a[0]['fields']['guideConnectionGeneration'])
 require('same character new authenticated connection',joins[0]['ordinaryPlayerLifeCharacterId']==joins[1]['ordinaryPlayerLifeCharacterId'] and joins[1]['ordinaryPlayerLifeConnectionGeneration']>joins[0]['ordinaryPlayerLifeConnectionGeneration'])
 life1=h(1,63056);life2=h(2,63056)
 require('first connection exact initial four damage and revived',len(life1)==6 and [r['fields']['code'] for r in life1]==['Snapshot','Damaged','Damaged','Damaged','Damaged','Revived'])
 require('reconnect only current durable snapshot',len(life2)==1 and life2[0]['fields']['code']=='Snapshot')
 for i,r in enumerate(life1+life2):
  f=r['fields'];s=f['state'];j=joins[r['connectionId']-1]
  require(f'life{i} accepted version owner',f['accepted'] is True and f['version']==1 and f['mode']==MODE and s['scope']['characterId']==j['ordinaryPlayerLifeCharacterId'] and s['scope']['connectionGeneration']==j['ordinaryPlayerLifeConnectionGeneration'])
  require(f'life{i} legal phase nonce',0<=s['hp']<=s['maxHp'] and s['maxHp']>0 and s['phase']==('Alive' if s['hp']>0 else 'Dead') and ((s['deathNonceLength']==0 and s['deathNonceSha256']==EMPTY) if s['hp']>0 else (s['deathNonceLength']==64 and s['deathNonceSha256']!=EMPTY)))
 def position(cid,cut):
  ps=[r['fields']['position'] for r in rows if r['connectionId']==cid and r['direction']=='host-to-client' and r['opcode'] in (63001,63003) and r['sequence']<cut and 'position' in r.get('fields',{})]
  require(f'actual authority before seq{cut}',bool(ps));return ps[-1]
 def entry(cid,state,cut,label):
  scope=state['scope'];rs=[r for r in h(cid,63006) if r['sequence']<cut and r['fields']['mapEpoch']==scope['mapEpoch']]
  require(label+' roster exists',bool(rs));pages=rs[0]['fields']['pages']
  require(label+' complete exact roster',len(rs)==pages and [r['fields']['page'] for r in rs]==list(range(pages)) and all(r['fields']['pages']==pages for r in rs))
  acks=[r for r in c(cid,63007) if r['sequence']<cut and r['fields']['mapEpoch']==scope['mapEpoch']]
  require(label+' all ACK before life',len(acks)==pages and sorted(r['fields']['page'] for r in acks)==list(range(pages)))
  require(label+' every roster precedes own ACK',all(next(r['sequence'] for r in rs if r['fields']['page']==a['fields']['page'])<a['sequence'] for a in acks))
  hp=[r for r in h(cid,63029) if r['sequence']<cut and r['fields']['mapEpoch']==scope['mapEpoch'] and r['fields']['combatInstanceId']==scope['instanceId']]
  require(label+' published health exists',bool(hp));last=hp[-1]['fields'];batch=[r for r in hp if all(r['fields'][k]==last[k] for k in ('combatRevision','checkpoint','combatInstanceId'))]
  require(label+' complete health after every ACK', [r['fields']['page'] for r in batch]==list(range(last['pages'])) and min(r['sequence'] for r in batch)>max(r['sequence'] for r in acks) and all(r['fields']['mapId']==scope['mapId'] for r in batch))
  p=position(cid,cut)
  require(label+' actual matching world state',p['clientMapId']==scope['mapId'] and p['runtimeMapId']==scope['runtimeMapId'] and p['mapEpoch']==scope['mapEpoch'] and p['revision']==state['worldRevision'])
 initial=life1[0]['fields']['state'];entry(1,initial,life1[0]['sequence'],'initial')
 require('fresh real player100 before attack',initial['hp']==initial['maxHp']==100 and initial['lifeSequence']==1 and initial['healthRevision']==1 and life1[0]['fields']['requestId']==0)
 requests=c(1,63055)+c(2,63055)
 require('one real explicit revive request',len(requests)==1 and requests[0]['connectionId']==1)
 request=requests[0];rf=request['fields'];revived=life1[-1];rv=revived['fields'];new=rv['state']
 newEntry=[r for r in h(1,63003) if r['fields']['position']['mapEpoch']==new['scope']['mapEpoch']]
 require('real new entry follows revive request',bool(newEntry) and request['sequence']<newEntry[0]['sequence']<revived['sequence'])
 # Original36 attack/ACK/input-to-authority assertions apply to the unchanged initial entry.
 prefix=[r for r in rows if r['connectionId']==1 and r['sequence']<newEntry[0]['sequence']]
 attackAudit=original_attack_audit(prefix,client)
 checks.extend('original attack: '+x for x in attackAudit['checks'])
 attacks=c(1,63028)+c(2,63028)
 require('exact one player attack no auto repeat',len(attacks)==1 and attacks[0]['fields']['entityId']==TARGET)
 require('no travel on either connection',not c(1,63004) and not c(2,63004))
 require('player snapshot before attack',life1[0]['sequence']<attacks[0]['sequence'])
 healthKeys=('lifeSequence','healthRevision','hp','maxHp','phase','deathNonceLength','deathNonceSha256')
 def sameHealth(a,b):return all(a[k]==b[k] for k in healthKeys)
 previous=initial;event=0
 for i,row in enumerate(life1[1:5],1):
  f=row['fields'];before=f['previous'];after=f['state'];proof=f['damage']
  require(f'damage{i} no request or scope/life change',f['requestId']==0 and before['scope']==after['scope']==initial['scope'] and after['lifeSequence']==initial['lifeSequence'])
  require(f'damage{i} previous exact held health',sameHealth(before,previous) and before['storeRevision']>=previous['storeRevision'] and (before['storeRevision']!=previous['storeRevision'] or before['aggregateSha256']==previous['aggregateSha256']))
  require(f'damage{i} exact durable delta',after['storeRevision']>before['storeRevision'] and after['healthRevision']==before['healthRevision']+1 and after['maxHp']==before['maxHp'] and after['hp']==before['hp']-proof['damage']==100-25*i and proof['damage']==25)
  require(f'damage{i} global sequence increases',proof['eventSequence']>event);event=proof['eventSequence']
  p=position(1,row['sequence'])
  require(f'damage{i} same actual current world',before['worldRevision']==after['worldRevision']==p['revision'] and p['mapEpoch']==after['scope']['mapEpoch'])
  hs=[(r,e) for r in h(1,63029) if r['sequence']<row['sequence'] and r['fields']['mapEpoch']==after['scope']['mapEpoch'] and r['fields']['combatInstanceId']==after['scope']['instanceId'] for e in r['fields'].get('targetRows',[])]
  require(f'damage{i} actual attacker known',bool(hs));attacker=hs[-1][1]
  require(f'damage{i} original living attacker exact',proof['attackerEntityId']==attacker['entityId']==TARGET and proof['attackerGeneration']==attacker['generation'] and proof['attackerRevision']==attacker['targetRevision'] and attacker['hp']==75 and attacker['lifeId']==f"{after['scope']['instanceId']}:{TARGET}:{attacker['generation']}")
  require(f'damage{i} after player committed attack',row['sequence']>next(r['sequence'] for r in h(1,63030) if r['fields']['code']=='Committed'))
  previous=after
 dead=previous
 require('revive after actual lethal event',request['sequence']>life1[4]['sequence'] and dead['hp']==0)
 require('revive request matches actual current death',rf['version']==1 and rf['mode']==MODE and rf['requestId']>0 and rf['scope']==dead['scope'] and rf['worldRevision']==dead['worldRevision'] and rf['lifeSequence']==dead['lifeSequence'] and rf['healthRevision']==dead['healthRevision'] and rf['deathNonceSha256']==dead['deathNonceSha256'] and rf['deathNonceLength']==64)
 require('no gameplay requests between death and new life',not any(r['direction']=='client-to-host' and r['opcode'] in (63002,63004,63028) and life1[4]['sequence']<r['sequence']<revived['sequence'] for r in rows))
 require('revive unique matching accepted proof',rv['requestId']==rf['requestId'] and rv['previous']['scope']==dead['scope'] and sameHealth(rv['previous'],dead) and rv['previous']['worldRevision']==dead['worldRevision'])
 require('revive previous durable root not older',rv['previous']['storeRevision']>=dead['storeRevision'] and (rv['previous']['storeRevision']!=dead['storeRevision'] or rv['previous']['aggregateSha256']==dead['aggregateSha256']))
 require('revive precise life revision and entry progression',new['scope']['mapId']==dead['scope']['mapId'] and new['scope']['runtimeMapId']==dead['scope']['runtimeMapId'] and new['scope']['mapEpoch']==dead['scope']['mapEpoch']+1 and new['worldRevision']==dead['worldRevision']+1 and new['storeRevision']>rv['previous']['storeRevision'] and new['lifeSequence']==dead['lifeSequence']+1 and new['healthRevision']==dead['healthRevision']+1 and new['hp']==new['maxHp']==100)
 entry(1,new,revived['sequence'],'revived')
 again=life2[0]['fields']['state'];entry(2,again,life2[0]['sequence'],'reconnect')
 require('post-revive reconnect preserves exact health and life',sameHealth(again,new) and again['scope']['characterId']==new['scope']['characterId'] and again['storeRevision']>=new['storeRevision'])
 require('post-revive reconnect root alias forbidden',again['storeRevision']!=new['storeRevision'] or again['aggregateSha256']==new['aggregateSha256'])
 require('no additional damage after revive or reconnect',not any(r['fields']['code']=='Damaged' and r['sequence']>revived['sequence'] for r in life1+life2))
 def lower(v):
  if isinstance(v,dict):return {k[:1].lower()+k[1:]:lower(x) for k,x in v.items()}
  if isinstance(v,list):return [lower(x) for x in v]
  return v
 observations=lower(client.get('observations',[]))
 admitted=[o['state'] for o in observations if o.get('stage')=='admitted-player-life']
 actualStates=[r['fields']['state'] for r in life1+life2]
 def displayState(state):return {k:v for k,v in state.items() if k!='deathNonceSha256'}
 require('client PASS with exact seven admitted life observations',client.get('status')=='PASS' and admitted==[displayState(x) for x in actualStates])
 hud=[o for o in observations if o.get('stage')=='actual-hud-health']
 require('real HUD exact health staircase', [o['hp'] for o in hud]==[100,75,50,25,0,100] and all(o['maxHp']==100 and o['text']==f"{o['hp']}/100" and abs(o['fill']-o['hp']/100)<1e-5 for o in hud))
 button=[o for o in observations if o.get('stage')=='revive-button-before']
 require('real revive button belongs to last admitted damage',len(button)==1 and button[0]['state']==displayState(dead) and button[0]['damageSequence']==event and button[0]['attacker']==TARGET)
 beforeReconnect=[o for o in observations if o.get('stage')=='alive-reconnect-before'];final=[o for o in observations if o.get('stage')=='life-final']
 require('actual alive reconnect observation matches wire',len(beforeReconnect)==len(final)==1 and beforeReconnect[0]['state']==displayState(new) and final[0]['state']==displayState(again) and final[0]['hudHealth']==[100,75,50,25,0,100])
 return {'status':'PASS_ACTUAL_MAIN_RETALIATION_WIRE','checks':checks,'originalAttackChecks':len(attackAudit['checks']),'damageEvents':4,'playerHp':[100,75,50,25,0,100],'reviveRequestId':rf['requestId'],'connections':2,'scope':'Actual input proof is separate client result; post-revive alive reconnect only, not injured/dead reconnect; NEW not original GS balance'}
if __name__=='__main__':
 wire=pathlib.Path(sys.argv[1]);rows=[json.loads(x) for x in wire.read_text().splitlines()];client=json.loads(pathlib.Path(sys.argv[2]).read_text());result=audit(rows,client);result['wireSha256']=hashlib.sha256(wire.read_bytes()).hexdigest();print(json.dumps(result))
