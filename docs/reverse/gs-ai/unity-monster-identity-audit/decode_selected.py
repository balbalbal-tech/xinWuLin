from pathlib import Path
import sys,json,hashlib,collections
sys.dont_write_bytecode=True
sys.path.insert(0,'new-world-all31-combat-registry-20261026/tools');import pinned_decoder as d
p=Path(__file__).resolve().parent;raw=Path('map-source-linkage-20261025/inputs/worlddb.bin').read_bytes();sha=lambda b:hashlib.sha256(b).hexdigest();assert sha(raw)=='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
s1=d.Schemas(Path('new-world-all31-combat-registry-20261026/tools/schema-root'));s2=d.Schemas(Path('map-source-linkage-20261025/schema-root'));s3=d.Schemas(Path('monster-skill-source-slice-20261027/schema-root'))
want={'char_prototype':s1,'creature_spawn':s1,'map_info':s2,'auto_resource_model':s2,'auto_char_spell_cover':s3,'spell_info':s3,'spell_level_info':s3};tables={};proof=[]
for block in d.indexed_blocks(raw):
 n=block['name']
 if n not in want:continue
 schema=want[n];rows,meta=d.decode_table(block['data'],schema.tables[n],schema,n);tables[n]=rows;proof.append(dict(table=n,offset=block['offset'],storedSha256=sha(block['data']),**meta))
ids={2006,2007,2008,2009};protos=[r for r in tables['char_prototype']if r['charTypeId']in ids];spawns=[r for r in tables['creature_spawn']if r['entry']in ids];modelids={r[k]for r in protos for k in ['modelId','weaponLModelId','weaponRModelId']} -{0};models=[r for r in tables['auto_resource_model']if r['Id']in modelids];covers=[r for r in tables['auto_char_spell_cover']if r['monsterID']in ids];skillids={r['spellID']for r in covers};keys=json.loads(Path('gs-ai-static-recovery-20261028/evidence/phase2-template-keys.json').read_text())['rows'];allids={r['charTypeId']for r in tables['char_prototype']}
j=dict(status='INDEPENDENT_PINNED_WORLDDB_SELECTED_DECODE',worlddbSha256=sha(raw),tableEvidence=proof,prototypes=protos,spawns=spawns,models=models,covers=covers,skills=[r for r in tables['spell_info']if r['spellID']in skillids],levels=[r for r in tables['spell_level_info']if r['spellID']in skillids],map93=[r for r in tables['map_info']if r['Id']==93],map608=[r for r in tables['map_info']if r['Id']==608],gsKeysMatchingAnyUnityPrototype=[r for r in keys if r['computedKeyU32']in allids],counts=dict(allPrototypes=len(tables['char_prototype']),selectedPrototypes=len(protos),selectedSpawns=len(spawns),selectedCovers=len(covers),selectedModels=len(models)),spawnMapCounts={str(k):dict(collections.Counter(x['map_id']for x in spawns if x['entry']==k))for k in sorted(ids)},runtimeMappingEstablished=False)
(p/'unity-selected-decoded.json').write_text(json.dumps(j,ensure_ascii=False,indent=2)+'\n');print(json.dumps(j['counts']));print(j['spawnMapCounts']);print('gskey literal matches',len(j['gsKeysMatchingAnyUnityPrototype']))
