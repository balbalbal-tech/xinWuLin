#!/usr/bin/env python3
import pathlib,json,hashlib
HERE=pathlib.Path(__file__).resolve().parent;ROOT=HERE.parent
p=ROOT/'new-world-authoritative-combat-core-20261026/config/monster1087-registry.v1.json';b=p.read_bytes();d=json.loads(b)
f=json.loads((ROOT/'new-world-quest1202-source-preparation-20261026/evidence/source-facts.json').read_text());s={r['sourceFields']['spawnId']:r['sourceFields']for r in f['creatureSpawns1087']}
h={r['spawnId']:r for r in json.loads((HERE/'source-identity-hash-matrix.json').read_text())['rows']};checks=[]
def check(name,value):checks.append({'name':name,'passed':bool(value)})
check('exact210_unique_registry',len(d['monsters'])==len({r['entityId']for r in d['monsters']})==210 and {r['spawnId']for r in d['monsters']}==set(s))
for r in d['monsters']:
 raw=s[r['spawnId']];pins=h[r['spawnId']]
 check('exact_source_'+str(r['spawnId']),r['entityId']==pins['entityId']and r['prototypeId']==1087 and r['mapId']==raw['map_id']==1 and r['role']=='Monster'and r['sourceTable']=='creature_spawn'and r['binarySpawnRowSha256']==pins['binarySerializedSpawnRowSha256']and r['canonicalDecodedSpawnSha256']==pins['canonicalDecodedSpawnRowSha256']and all(r[k]==raw[k]for k in['x','y','z'])and r['respawn']==raw['flags']['isRespawn'])
check('staticobject201_not_registered',all(r['entityId']!=200000201 and r['spawnId']!=201 for r in d['monsters']))
check('source_world_pin',d['worlddbSha256']==f['worlddbSha256'])
result={'status':'PASS'if all(x['passed']for x in checks)else'FAIL','passed':sum(x['passed']for x in checks),'failed':sum(not x['passed']for x in checks),'registrySha256':hashlib.sha256(b).hexdigest(),'checks':checks,'runtimeCombatVerified':False}
(HERE/'registry-audit.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps({k:v for k,v in result.items()if k!='checks'}));raise SystemExit(result['status']!='PASS')
