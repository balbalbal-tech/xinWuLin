#!/usr/bin/env python3
"""Independent row-level semantic check using exported pinned source support; no HP authority."""
import json,pathlib,hashlib,collections,math
ROOT=pathlib.Path(__file__).resolve().parents[1]
def need(ok,why):
 if not ok:raise ValueError(why)
def canonical(v):return json.dumps(v,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False).encode()
def sha(v):return hashlib.sha256(canonical(v)).hexdigest()
def validate(r,s):
 need(r['version']==1 and not r['combatPolicyBound'],'header');need(len(r['monsters'])==6097 and len(r['maps'])==31,'counts')
 sp={x['spawnId']:x for x in s['spawnRows']};pr={x['charTypeId']:x for x in s['prototypeRows']};need(len(sp)==6097 and len(pr)==64,'source_duplicates');ph={i:sha(v)for i,v in pr.items()};seen=set();counts=collections.Counter()
 for x in r['monsters']:
  need(x['entityId']not in seen,'duplicate_entity');seen.add(x['entityId']);v=sp[x['spawnId']];p=pr[v['entry']]
  need(x['role']=='Monster' and x['sourceTable']=='creature_spawn' and p['charElite']in[2,3,4,5,6,7] and p['charRace']!=3,'typed_role')
  for a,b in [('spawnId','spawnId'),('mapId','map_id'),('sourceMapType','map_type'),('prototypeId','entry'),('x','x'),('y','y'),('z','z'),('heading','o'),('sourceLevel','level'),('sourceRound','round'),('sourceStageIndex','stageIndex'),('sourceTrait','trait'),('sourceIdleType','idleType'),('sourceWayPointId','wayPointId')]:need(type(x[a])is type(v[b]) and x[a]==v[b],'spawn_field:'+a)
  need(x['entityId']==100000000+v['spawnId'] and x['runtimeMapId']==1000000+v['map_id'],'namespace');need(x['modelId']==p['modelId']and x['sourceCharRace']==p['charRace']and x['sourceCharElite']==p['charElite'],'prototype_identity')
  for a,b in [('respawn','isRespawn'),('placeholder','isPlaceholder')]:need(type(x[a])is bool and x[a]==v['flags'][b],'spawn_flag')
  for a,b in [('sourceJoinCombat','isJoinCombat'),('sourceUndead','isUndead'),('sourceLossless','isLossless'),('sourceActivity','isActivity'),('sourceClientInvisible','isClientInvisible'),('sourceOutCombatRevive','isOutCombatRevive')]:need(type(x[a])is bool and x[a]==p['charFlags'][b],'prototype_flag')
  need(x['canonicalDecodedSpawnSha256']==sha(v)and x['binarySpawnRowSha256']==s['binarySpawnRowHashes'][str(v['spawnId'])],'spawn_hash_domains');need(x['canonicalDecodedPrototypeSha256']==ph[p['charTypeId']]and x['binaryPrototypeRowSha256']==s['binaryPrototypeRowHashes'][str(p['charTypeId'])],'prototype_hash_domains');counts[x['mapId']]+=1
 need({x['spawnId']for x in r['monsters']}==set(sp),'completeness')
 need(len({m['mapId']for m in r['maps']})==31 and set(counts)<=set(m['mapId']for m in r['maps']),'map_scope')
 for m in r['maps']:need(m['monsterCount']==counts[m['mapId']] and m['maximumRuntimeTargets']==m['monsterCount'] and m['healthPagesAt32']==(m['monsterCount']+31)//32,'map_budget')
 return {'rows':len(seen),'prototypes':len(pr),'maps':len(r['maps'])}
if __name__=='__main__':print(json.dumps(validate(json.loads((ROOT/'config/registry.v1.json').read_text()),json.loads((ROOT/'config/source-support.json').read_text()))))
