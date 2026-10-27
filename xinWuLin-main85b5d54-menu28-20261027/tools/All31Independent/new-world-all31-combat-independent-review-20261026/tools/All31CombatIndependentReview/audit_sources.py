"""Independent comparison/membership logic; shares the pinned binary schema decoder, not generator/validator."""
import json,hashlib,sys,base64,gzip,collections
from pathlib import Path
ROOT=Path(__file__).resolve().parent.parent
REG=ROOT/'new-world-all31-combat-registry-20261026'
sys.path.insert(0,str(REG/'tools'))
assert hashlib.sha256((REG/'tools/pinned_decoder.py').read_bytes()).hexdigest()=='e1b5e2d60ec96977abb032cb53bd9e3e2a8aace813fdde0d7418129f97d4faf5'
import pinned_decoder as d
sha=lambda b:hashlib.sha256(b).hexdigest()
canon=lambda x:json.dumps(x,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False).encode()
raw=(ROOT/'map-source-linkage-20261025/inputs/worlddb.bin').read_bytes();assert sha(raw)=='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
schema=d.Schemas(REG/'tools/schema-root');tables={};rawhash={}
for b in d.indexed_blocks(raw):
 name=b['name']
 if name not in ('creature_spawn','char_prototype'):continue
 data,_=d.decompress(b['data'],name);reader=d.Reader(data);count=reader.uint7();rows={};h={}
 for _ in range(count):
  start=reader.pos;r=schema.read(schema.tables[name],reader);key=r[schema.tables[name].key];assert key not in rows;rows[key]=r;h[key]=sha(data[start:reader.pos])
 reader.eof();tables[name]=rows;rawhash[name]=h
registry=json.loads((REG/'config/registry.v1.json').read_text());maps={x['mapId'] for x in registry['maps']};spawns=tables['creature_spawn'];protos=tables['char_prototype']
expected={s['spawnId'] for s in spawns.values() if s['map_id'] in maps and s['entry'] in protos and protos[s['entry']]['charRace']!=3 and protos[s['entry']]['charElite'] in (2,3,4,5,6,7)}
assert {r['spawnId'] for r in registry['monsters']}==expected and len(expected)==6097
pairs={'sourceLevel':'level','sourceRound':'round','sourceStageIndex':'stageIndex','sourceTrait':'trait','sourceIdleType':'idleType','sourceWayPointId':'wayPointId'}
flags={'sourceJoinCombat':'isJoinCombat','sourceUndead':'isUndead','sourceLossless':'isLossless','sourceActivity':'isActivity','sourceClientInvisible':'isClientInvisible','sourceOutCombatRevive':'isOutCombatRevive'}
for row in registry['monsters']:
 s=spawns[row['spawnId']];p=protos[s['entry']]
 want=dict(entityId=100000000+s['spawnId'],spawnId=s['spawnId'],mapId=s['map_id'],sourceMapType=s['map_type'],runtimeMapId=1000000+s['map_id'],prototypeId=s['entry'],modelId=p['modelId'],role='Monster',sourceTable='creature_spawn',binarySpawnRowSha256=rawhash['creature_spawn'][s['spawnId']],canonicalDecodedSpawnSha256=sha(canon(s)),binaryPrototypeRowSha256=rawhash['char_prototype'][p['charTypeId']],canonicalDecodedPrototypeSha256=sha(canon(p)),x=s['x'],y=s['y'],z=s['z'],heading=s['o'],respawn=s['flags']['isRespawn'],placeholder=s['flags']['isPlaceholder'],sourceCharRace=p['charRace'],sourceCharElite=p['charElite'])
 want.update({out:s[inside] for out,inside in pairs.items()});want.update({out:p['charFlags'][inside] for out,inside in flags.items()});assert row==want, row['spawnId']
 assert row['binarySpawnRowSha256']!=row['canonicalDecodedSpawnSha256'] and row['binaryPrototypeRowSha256']!=row['canonicalDecodedPrototypeSha256']
pack=json.loads((ROOT/'semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json').read_text());popbytes=gzip.decompress(base64.b64decode(pack['data']));assert sha(popbytes)=='0cc8f13dd07f5bd1923fb9e1c5cc66f4f0c826708b14b8110aab26b4933f9816'
pop=json.loads(popbytes);selected=[e for e in pop['entities'] if e['clientMapId'] in maps];counts=collections.Counter(e['role'] for e in selected);assert counts=={'Monster':6097,'Npc':748,'Portal':78}
assert {e['entityId'] for e in selected if e['role']=='Monster'}=={r['entityId'] for r in registry['monsters']}
for e in selected:
 if e['role']=='Monster':assert e['sourceRecordSha256']==rawhash['creature_spawn'][e['sourceId']]
result={'passed':True,'decodedSpawnRows':len(spawns),'decodedPrototypeRows':len(protos),'exactFullRegistryRows':len(expected),'maps':len(maps),'roles':dict(counts),'readOnly':sum(r['sourceUndead'] or not r['sourceJoinCombat'] for r in registry['monsters']),'noRespawn':sum(not r['respawn'] for r in registry['monsters']),'comparison':'independently implemented exact source row, flags, membership and binary/canonical domains; shared pinned schema decoder','noHostClaim':True}
Path(__file__).with_name('source-review.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
