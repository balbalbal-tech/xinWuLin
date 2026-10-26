#!/usr/bin/env python3
"""Author NEW population from explicitly authorized retained data; no original GS authority.
Only local pinned decoder/schema bytes are inspected. No GS, Unity, C# or Lua code runs.
"""
from pathlib import Path
import argparse,json,sys,hashlib,importlib.util,gzip,collections,base64
h=lambda b:hashlib.sha256(b).hexdigest()
blob=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
LOGIC="28a9d045635b830e32b03ef55364de13c1c4f6d8"
WORLD="53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7"
PINS={'CreatureSpawn.cs': '95b25885643bab7f53f2c1bc450003ad53d6dc7b', 'StaticObjectSpawn.cs': 'ea7d3acf6ca4d059beaa8026d6ee8ba427efd8a2', 'CharPrototype.cs': '419a4cea3dbe84d38d69d3307d4dd976254f1569', 'SObjPrototype.cs': '4e4eea6f3f53170b70641f63dbf6807a94ef5841', 'TeleportPoint.cs': '2fb4f34256f3d8e63c252e3d782315d062223f1e', 'GameTime.cs': '78f8eede05e2f8506ffea5001b1281a41f94dfc8', 'string_text_list.cs': 'a9b2ed3be224347e0e76a8b75cf41b206b7755e9', 'MapInfo.cs': 'b7f89d78cd5059b9b6758e0ff1c7d7cfd4807f24', 'DBMgr.cs': 'aaa15ce8b0856d33f694045d2fdcf96cb904abfe'}
def require(condition,code):
 if not condition: raise ValueError(code)
def bounded(path,limit):
 with path.open('rb') as f: data=f.read(limit+1)
 if not data or len(data)>limit: raise ValueError('input size budget')
 return data
p=argparse.ArgumentParser(description=__doc__)
p.add_argument('--worlddb',required=True,type=Path)
p.add_argument('--decoder',required=True,type=Path)
p.add_argument('--schema-root',required=True,type=Path,help='Root containing Assets/Scripts/Assembly-CSharp/Data and Core/GameTime.cs')
p.add_argument('--output-root',required=True,type=Path)
a=p.parse_args();schema=a.schema_root;world_path=a.worlddb;decoder=a.decoder;output=a.output_root
require(h(bounded(world_path,4*1024*1024))==WORLD,'retained input pin')
require(blob(bounded(decoder,128*1024))=='55d4d00c5d26bab549cc598d2a311576e3bec233','decoder pin')
receipts=[]
for name,pin in PINS.items():
 path=schema/'Assets/Scripts/Assembly-CSharp'/('Core' if name=='GameTime.cs' else 'Data')/name;b=bounded(path,256*1024)
 require(blob(b)==pin,('schema pin',name))
 receipts.append({'path':name,'repository':'balbalbal-tech/jian2Code','revision':LOGIC,'gitBlob':pin,'sha256':h(b)})
spec=importlib.util.spec_from_file_location('checked_population_decoder',decoder);m=importlib.util.module_from_spec(spec);sys.modules[spec.name]=m;spec.loader.exec_module(m)
schemas=m.Schemas(schema);world=bounded(world_path,4*1024*1024);require(h(world)==WORLD,'retained input changed')
want=['map_info','creature_spawn','char_prototype','staticobject_spawn','sobj_prototype','teleport_point','string_text_list']
tables={};proof=[];record_hashes={}
for block in m.indexed_blocks(world):
 if block['name'] not in want:continue
 name=block['name'];s=schemas.tables[name];rows,receipt=m.decode_table(block['data'],s,schemas,name)
 raw,_=m.decompress(block['data'],name);reader=m.Reader(raw);count=reader.uint7();require(count==len(rows),'row count')
 hashes={}
 for row in rows:
  start=reader.pos;again=schemas.read(s,reader);require(again==row,'row reread parity');hashes[row[s.key]]=h(raw[start:reader.pos])
 reader.eof();record_hashes[name]=hashes;tables[name]=rows
 proof.append({'table':name,'offset':block['offset'],'storedBytes':len(block['data']),'storedSha256':h(block['data']),**receipt})
require(set(tables)==set(want),'table set')
# Names use the independently inspected TextMgr/DBMgr lookup: (STRING_TEXT_TYPE <<32)+id, Chinese language.
texts={r['stringID']:r['stringCN'] for r in tables['string_text_list']}
protos={r['charTypeId']:r for r in tables['char_prototype']};sprotos={r['sobjTypeId']:r for r in tables['sobj_prototype']};points={r['Id']:r for r in tables['teleport_point']};maps={r['Id']:r for r in tables['map_info']}
print('tables',{k:len(v) for k,v in tables.items()});print('raceElite',collections.Counter((protos[s['entry']]['charRace'],protos[s['entry']]['charElite']) for s in tables['creature_spawn'] if s['entry'] in protos))
entities=[];excluded=[];missing_names=[]
def entity(s,p,role,table,name):
 key=s['spawnId'];rowhash=record_hashes[table][key]
 e={'entityId':(100_000_000 if table=='creature_spawn' else 200_000_000)+key,'sourceId':key,'clientMapId':s['map_id'],'prototypeId':s['entry'],'modelId':p['modelId'],'name':name,'role':role,'x':s['x'],'y':s['y'],'z':s['z'],'heading':s['o'],'provenance':'NEW-authoring:retained-worlddb:'+WORLD+':'+table+':'+str(key),'respawn':bool(s['flags']['isRespawn']) if role=='Monster' else False,'destinationMapId':None,'arrivalPointId':None,'arrivalX':None,'arrivalZ':None,'sourceTable':table,'sourceRecordSha256':rowhash,'sourceElite':p.get('charElite',0),'sourceRace':p.get('charRace',0),'modelSfx':p['modelSfx'] or '', 'placementPolicy':'NEW-retained-client-row-placement-v1','sourceMapType':s['map_type'],'destinationMapType':None}
 return e
for s in tables['creature_spawn']:
 if s['map_id'] not in maps: excluded.append({'table':'creature_spawn','sourceId':s['spawnId'],'reason':'map_id_absent_from_retained_map_info','clientMapId':s['map_id']});continue
 if s['entry'] not in protos:excluded.append({'table':'creature_spawn','sourceId':s['spawnId'],'reason':'prototype_missing','prototypeId':s['entry']});continue
 p=protos[s['entry']];name=texts.get((9<<32)+s['entry'])
 if not name:missing_names.append({'table':'creature_spawn','sourceId':s['spawnId'],'prototypeId':s['entry']});name='[名称未提供] '+str(s['entry'])
 role='Npc' if p['charElite']==1 or p['charRace']==3 else 'Monster' if p['charElite'] in [2,3,4,5,6,7] else 'Npc'
 entities.append(entity(s,p,role,'creature_spawn',name))
for s in tables['staticobject_spawn']:
 p=sprotos.get(s['entry'])
 if not p or not (p['teleportPointID'] or p['sobjFlags']['isTransfer']):continue
 arrival=points.get(p['teleportPointID'])
 if s['map_id'] not in maps or (arrival and arrival['map_id'] not in maps):
  excluded.append({'table':'staticobject_spawn','sourceId':s['spawnId'],'reason':'portal_map_or_arrival_missing','clientMapId':s['map_id'],'arrivalPointId':p['teleportPointID']});continue
 name=texts.get((13<<32)+s['entry']) or p['sobjRemark']
 if not name:missing_names.append({'table':'staticobject_spawn','sourceId':s['spawnId'],'prototypeId':s['entry']});name='[传送点名称未提供] '+str(s['entry'])
 e=entity(s,p,'Portal','staticobject_spawn',name)
 if arrival:e.update(destinationMapId=arrival['map_id'],arrivalPointId=arrival['Id'],arrivalX=arrival['x'],arrivalZ=arrival['z'],destinationMapType=arrival['map_type'])
 entities.append(e)
entities.sort(key=lambda e:(e['clientMapId'],e['entityId']))
counts=collections.Counter((e['clientMapId'],e['role']) for e in entities)
limits=['Retained client data is authorized NEW test-world configuration, not verified original GS spawn authority.','GS map foreign keys and native-to-client coordinate conversion are not asserted.','Script, trait, stage, placeholder and activity gates are not executed; all retained creature rows are displayed under a NEW preview-all-spawns policy.','Unlisted dynamic/script-generated spawns are unknown; zero configured rows is not proof of an originally empty map.']
coverage=[{'clientMapId':i,'configuredNpcCount':counts[i,'Npc'],'configuredMonsterCount':counts[i,'Monster'],'configuredPortalCount':counts[i,'Portal'],'evidenceStatus':'RetainedClientRowsNotOriginalVerified','originalNpcCount':None,'originalMonsterCount':None,'limitations':limits} for i in sorted(maps)]
config={'version':1,'profile':'NEW-configured-per-map-population-v1','dataAuthority':'NEW-retained-client-data-not-original-authority','inputSha256':WORLD,'sourceSchemaRevision':LOGIC,'coverage':coverage,'entities':entities}
out=output/'config/new-configured-world/population.v1.json';out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(config,ensure_ascii=False,separators=(',',':'),allow_nan=False)+'\n')
# Preserve every consumed raw field separately, including source flags/scripts/level/radii. Not a runtime script input.
used_chars={e['prototypeId'] for e in entities if e['sourceTable']=='creature_spawn'};used_sobjs={e['prototypeId'] for e in entities if e['sourceTable']=='staticobject_spawn'}
source={'dataAuthority':config['dataAuthority'],'inputSha256':WORLD,'sourceSchemaRevision':LOGIC,'tables':{k:tables[k] for k in ['creature_spawn','staticobject_spawn','teleport_point']},'charPrototypes':[p for p in tables['char_prototype'] if p['charTypeId'] in used_chars],'staticPrototypes':[p for p in tables['sobj_prototype'] if p['sobjTypeId'] in used_sobjs]}
source['textNames']=[r for r in tables['string_text_list'] if r['stringID'] in { (9<<32)+p for p in used_chars }|{(13<<32)+p for p in used_sobjs}]
doc=output/'docs/configured-world-population';doc.mkdir(parents=True,exist_ok=True)
b=json.dumps(source,ensure_ascii=False,separators=(',',':'),allow_nan=False).encode();(doc/'retained-source-fields.json.gz').write_bytes(gzip.compress(b,mtime=0))
report={'status':'DATA_PROJECTION_VALIDATED','configurationSha256':h(out.read_bytes()),'configurationBytes':out.stat().st_size,'schemaReceipts':receipts,'tableEvidence':proof,'mapRows':len(maps),'creatureRows':len(tables['creature_spawn']),'projectedCounts':dict(collections.Counter(e['role'] for e in entities)),'mapsWithEntities':len(set(e['clientMapId'] for e in entities)),'mapsWithoutConfiguredEntities':[i for i in maps if not any(e['clientMapId']==i for e in entities)],'maximumPerMap':max(sum(counts[i,r] for r in ['Npc','Monster','Portal']) for i in maps),'excluded':excluded,'missingNames':missing_names,'portalTargetsUnresolved':[{'sourceId':e['sourceId'],'clientMapId':e['clientMapId'],'name':e['name']} for e in entities if e['role']=='Portal' and e['destinationMapId'] is None],'originalGsSpawnVerification':False,'sourceFieldsSha256':h((doc/'retained-source-fields.json.gz').read_bytes())}
(doc/'derivation-evidence.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n');print({k:v for k,v in report.items() if k not in ['schemaReceipts','tableEvidence','mapsWithoutConfiguredEntities']})

# Optional text-only transport artifact; decoded bytes and logical catalog identity are unchanged.
raw=out.read_bytes();compressed=gzip.compress(raw,mtime=0)
packed={'format':'NEW-configured-population-packed-v1','version':1,'encoding':'gzip-base64','compressedBytes':len(compressed),'decodedBytes':len(raw),'compressedSha256':h(compressed),'decodedSha256':h(raw),'data':base64.b64encode(compressed).decode()}
out.with_name('population.packed.v1.json').write_text(json.dumps(packed,separators=(',',':'))+'\n')

# Preserve source fields in a text-only audit carrier for content-addressed publication.
audit=(doc/'retained-source-fields.json.gz').read_bytes()
audit_wrapper={'kind':'NEW-retained-population-source-fields-audit-v1','encoding':'gzip-base64','inputSha256':WORLD,'compressedBytes':len(audit),'compressedSha256':h(audit),'decodedSha256':h(gzip.decompress(audit)),'data':base64.b64encode(audit).decode()}
(doc/'retained-source-fields.gzip-base64.json').write_text(json.dumps(audit_wrapper,separators=(',',':'))+'\n')
