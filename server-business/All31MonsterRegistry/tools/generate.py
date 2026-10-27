#!/usr/bin/env python3
"""Pinned WorldDB schema-only decode and exact typed population reconciliation. No original execution."""
import argparse,base64,collections,gzip,hashlib,io,json,pathlib,sys
with (pathlib.Path(__file__).resolve().parent/'pinned_decoder.py').open('rb') as _f:_decoder=_f.read(19452)
if len(_decoder)!=19451 or hashlib.sha256(_decoder).hexdigest()!='e1b5e2d60ec96977abb032cb53bd9e3e2a8aace813fdde0d7418129f97d4faf5':raise ValueError('decoder_pin_before_import')
import pinned_decoder as d
ROOT=pathlib.Path(__file__).resolve().parents[1]
WORLD='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
POP='0cc8f13dd07f5bd1923fb9e1c5cc66f4f0c826708b14b8110aab26b4933f9816'
SCHEMA='28a9d045635b830e32b03ef55364de13c1c4f6d8'
MAPS='b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8'
IDS=[1,2,3,4,5,7,8,9,12,14,22,25,27,29,33,34,35,36,37,38,39,41,67,71,86,93,105,107,134,168,170]
def need(v,msg):
 if not v:raise ValueError(msg)
def sha(b):return hashlib.sha256(b).hexdigest()
def canon(o):return json.dumps(o,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False).encode()
def unique(pairs):
 out={}
 for k,v in pairs:need(k not in out,'duplicate_json_key');out[k]=v
 return out
def parse(b):return json.loads(b,object_pairs_hook=unique,parse_constant=lambda x:(_ for _ in ()).throw(ValueError('nonfinite')))
def bounded(p,n):
 p=pathlib.Path(p);need(not p.is_symlink(),'symlink')
 with p.open('rb')as f:b=f.read(n+1)
 need(len(b)<=n,'size_limit');return b
def write(p,o):
 p=pathlib.Path(p);p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(o,ensure_ascii=False,indent=2,allow_nan=False)+'\n')
def build(world,packed,maps,scope):
 for pin in parse(bounded(ROOT/'tools/source-pins.json',65536)):
  need(sha(bounded(ROOT/pin['path'],1024*1024))==pin['sha256'],'schema_pin:'+pin['path'])
 need(len(world)==3607550 and sha(world)==WORLD,'world_pin');need(scope['version']==1 and len(scope['mapIds'])==31 and len(set(scope['mapIds']))==31,'scope31')
 need(scope['mapIds']==IDS and scope['mapConfigurationSha256']==MAPS and sha(maps)==MAPS,'map_scope_pin');ids=set(scope['mapIds']);schema=d.Schemas(ROOT/'tools/schema-root');tables={};hashes={};proof=[]
 wanted={'map_info','creature_spawn','char_prototype','staticobject_spawn','sobj_prototype','auto_map_special'}
 blocks=d.indexed_blocks(world)
 for block in blocks:
  n=block['name']
  if n not in wanted:continue
  rows,r=d.decode_table(block['data'],schema.tables[n],schema,n);tables[n]=rows;raw,_=d.decompress(block['data'],n);reader=d.Reader(raw);need(reader.uint7()==len(rows),'row_count');h={}
  for row in rows:
   start=reader.pos;need(schema.read(schema.tables[n],reader)==row,'reread');h[row[schema.tables[n].key]]=sha(raw[start:reader.pos])
  reader.eof();hashes[n]=h;proof.append(dict(table=n,offset=block['offset'],storedSha256=sha(block['data']),**r))
 need(set(tables)==wanted,'tables_missing')
 p=parse(packed);need(p['format']=='NEW-configured-population-packed-v1' and p['version']==1 and p['encoding']=='gzip-base64' and p['decodedSha256']==POP,'population_header')
 compressed=base64.b64decode(p['data'],validate=True);need(len(compressed)==p['compressedBytes'] and sha(compressed)==p['compressedSha256'],'packed_hash')
 with gzip.GzipFile(fileobj=io.BytesIO(compressed))as f:raw=f.read(32*1024*1024+1)
 need(len(raw)<=32*1024*1024 and len(raw)==p['decodedBytes'] and sha(raw)==POP,'population_pin');pop=parse(raw)
 need(pop['inputSha256']==WORLD and pop['sourceSchemaRevision']==SCHEMA,'population_source')
 byMap={r['Id']:r for r in tables['map_info']};spawns={r['spawnId']:r for r in tables['creature_spawn']};protos={r['charTypeId']:r for r in tables['char_prototype']};static={r['spawnId']:r for r in tables['staticobject_spawn']};mapConfig={r['clientMapId']:r for r in parse(maps)['maps']}
 need(ids<=set(byMap) and ids<=set(mapConfig),'missing_source_map');selected=[e for e in pop['entities']if e['clientMapId']in ids];monsters=[];excluded=[];counts=collections.Counter();seen=set()
 for e in selected:
  need(e['entityId'] not in seen,'duplicate_entity');seen.add(e['entityId']);counts[e['clientMapId'],e['role']]+=1
  if e['role']!='Monster':
   excluded.append({'entityId':e['entityId'],'mapId':e['clientMapId'],'role':e['role'],'sourceTable':e['sourceTable'],'spawnId':e['sourceId'],'prototypeId':e['prototypeId']});continue
  need(e['sourceTable']=='creature_spawn','monster_table');s=spawns[e['sourceId']];p=protos[s['entry']]
  expected='Npc'if p['charElite']==1 or p['charRace']==3 else 'Monster'if p['charElite']in[2,3,4,5,6,7]else'Npc';need(expected=='Monster','source_role')
  need(e['entityId']==100000000+s['spawnId'] and e['clientMapId']==s['map_id'] and e['sourceMapType']==s['map_type'] and e['prototypeId']==s['entry'] and e['modelId']==p['modelId'],'source_identity')
  need(e['sourceRecordSha256']==hashes['creature_spawn'][s['spawnId']],'binary_hash');need(all(e[a]==s[b]for a,b in [('x','x'),('y','y'),('z','z'),('heading','o')]),'source_pose');need(e['respawn']==s['flags']['isRespawn'],'respawn_flag')
  monsters.append(dict(entityId=e['entityId'],spawnId=s['spawnId'],mapId=s['map_id'],sourceMapType=s['map_type'],runtimeMapId=1000000+s['map_id'],prototypeId=s['entry'],modelId=p['modelId'],role='Monster',sourceTable='creature_spawn',binarySpawnRowSha256=hashes['creature_spawn'][s['spawnId']],canonicalDecodedSpawnSha256=sha(canon(s)),binaryPrototypeRowSha256=hashes['char_prototype'][p['charTypeId']],canonicalDecodedPrototypeSha256=sha(canon(p)),x=s['x'],y=s['y'],z=s['z'],heading=s['o'],respawn=s['flags']['isRespawn'],placeholder=s['flags']['isPlaceholder'],sourceLevel=s['level'],sourceRound=s['round'],sourceStageIndex=s['stageIndex'],sourceTrait=s['trait'],sourceIdleType=s['idleType'],sourceWayPointId=s['wayPointId'],sourceCharRace=p['charRace'],sourceCharElite=p['charElite'],sourceJoinCombat=p['charFlags']['isJoinCombat'],sourceUndead=p['charFlags']['isUndead'],sourceLossless=p['charFlags']['isLossless'],sourceActivity=p['charFlags']['isActivity'],sourceClientInvisible=p['charFlags']['isClientInvisible'],sourceOutCombatRevive=p['charFlags']['isOutCombatRevive']))
 # Independently derive expected Monster membership from all source rows, not just projection count.
 expected={s['spawnId']for s in spawns.values()if s['map_id']in ids and s['entry']in protos and protos[s['entry']]['charRace']!=3 and protos[s['entry']]['charElite']in[2,3,4,5,6,7]}
 need({r['spawnId']for r in monsters}==expected,'complete_source_membership');need(len(monsters)==6097,'expected6097')
 budgets=[]
 for mid in sorted(ids):
  rows=[r for r in monsters if r['mapId']==mid];m=mapConfig[mid];need(m['runtimeMapId']==1000000+mid,'runtime_namespace')
  budgets.append(dict(mapId=mid,runtimeMapId=m['runtimeMapId'],displayName=m['displayName'],monsterCount=len(rows),npcExcluded=counts[mid,'Npc'],portalExcluded=counts[mid,'Portal'],sourceCreatureRows=len(rows)+counts[mid,'Npc'],prototypeCount=len({r['prototypeId']for r in rows}),sourceMapTypes=sorted({r['sourceMapType']for r in rows}),respawnFlagCount=sum(r['respawn']for r in rows),placeholderFlagCount=sum(r['placeholder']for r in rows),joinCombatFalseCount=sum(not r['sourceJoinCombat']for r in rows),undeadFlagCount=sum(r['sourceUndead']for r in rows),maximumRuntimeTargets=len(rows),healthPagesAt32=(len(rows)+31)//32))
 result=dict(version=1,profile='NEW-all31-source-Monster-registry-v1',worlddbSha256=WORLD,schemaRevision=SCHEMA,populationDecodedSha256=POP,mapConfigurationSha256=sha(maps),scopeSha256=sha(canon(scope)),authority='NEW-one-retained-row-one-entity; not original GS dynamic spawn completeness',combatPolicyBound=False,maps=budgets,monsters=sorted(monsters,key=lambda r:r['entityId']))
 support=dict(worlddbSha256=WORLD,spawnRows=[spawns[r['spawnId']]for r in result['monsters']],prototypeRows=[protos[i]for i in sorted({r['prototypeId']for r in monsters})],excludedEntities=excluded,specialMapRows=[r for r in tables['auto_map_special']if r['map_id']in ids],tableEvidence=proof,binarySpawnRowHashes={str(r['spawnId']):r['binarySpawnRowSha256']for r in monsters},binaryPrototypeRowHashes={str(r['prototypeId']):r['binaryPrototypeRowSha256']for r in monsters},sourceWorldTableNames=[b['name']for b in blocks],sourceConditionalFieldDistributions={k:dict(collections.Counter(str(r[k])for r in monsters))for k in ['sourceRound','sourceStageIndex','sourceTrait','sourceIdleType','sourceWayPointId','placeholder','respawn','sourceJoinCombat']})
 return result,support
if __name__=='__main__':
 a=argparse.ArgumentParser();a.add_argument('--worlddb',required=True);a.add_argument('--population',required=True);a.add_argument('--maps',required=True);a.add_argument('--scope',required=True);a.add_argument('--out',required=True);args=a.parse_args()
 registry,support=build(bounded(args.worlddb,4*1024*1024),bounded(args.population,8*1024*1024),bounded(args.maps,1024*1024),parse(bounded(args.scope,65536)));out=pathlib.Path(args.out);write(out/'registry.v1.json',registry);write(out/'source-support.json',support);print(json.dumps({'maps':len(registry['maps']),'monsters':len(registry['monsters']),'zeroMonsterMaps':[m['mapId']for m in registry['maps']if not m['monsterCount']],'maximumPerMap':max(m['monsterCount']for m in registry['maps']),'sha256':sha((out/'registry.v1.json').read_bytes())}))
