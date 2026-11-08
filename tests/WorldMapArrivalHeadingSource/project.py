"""Bounded retained-data audit only. No original scripts, engine or network run."""
import base64,hashlib,json,pathlib,subprocess,sys,zlib
BASE='b40e2c87871573553ad2340f415fc12a3b67d7a2'
checks=0
pins={}
def check(value,label):
 global checks
 checks+=1
 if not value:raise AssertionError(label)
def source(path):
 raw=subprocess.check_output(['git','show',BASE+':'+path])
 check(len(raw)<=32*1024*1024,'source size '+path)
 pins[path]=hashlib.sha256(raw).hexdigest()
 return raw
def unpack(path):
 wrapper=json.loads(source(path));compressed=base64.b64decode(wrapper['data'],validate=True)
 check(len(compressed)==wrapper['compressedBytes'],'compressed size')
 check(hashlib.sha256(compressed).hexdigest()==wrapper['compressedSha256'],'compressed digest')
 d=zlib.decompressobj(16+zlib.MAX_WBITS);raw=d.decompress(compressed,32*1024*1024+1)
 check(len(raw)<=32*1024*1024 and d.eof and not d.unconsumed_tail and not d.unused_data,'bounded complete gzip')
 check(hashlib.sha256(raw).hexdigest()==wrapper['decodedSha256'],'decoded digest')
 if 'decodedBytes' in wrapper:check(len(raw)==wrapper['decodedBytes'],'decoded size')
 return json.loads(raw)
retained=unpack('docs/configured-world-population/retained-source-fields.gzip-base64.json')
population=unpack('config/new-configured-world/population.packed.v1.json')
check(retained['inputSha256']==population['inputSha256']=='53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7','same retained worlddb identity')
check(retained['sourceSchemaRevision']==population['sourceSchemaRevision']=='28a9d045635b830e32b03ef55364de13c1c4f6d8','same reader identity')
spawns={x['spawnId']:x for x in retained['tables']['staticobject_spawn']}
prototypes={x['sobjTypeId']:x for x in retained['staticPrototypes']}
points={x['Id']:x for x in retained['tables']['teleport_point']}
entities={(x['clientMapId'],x['sourceId']):x for x in population['entities'] if x['role']=='Portal'}
rows=[]
for mapid,spawnid,pointid,source_o,arrival_o in [(25,283,115,90,270),(8,234,163,180,270)]:
 row=entities[mapid,spawnid];spawn=spawns[spawnid];proto=prototypes[spawn['entry']];pt=points[pointid]
 check(row['arrivalPointId']==proto['teleportPointID']==pointid,'exact prototype to point identity')
 check(row['heading']==spawn['o']==source_o and pt['o']==arrival_o,'entry and arrival headings distinct')
 check((row['destinationMapId'],row['arrivalX'],row['arrivalZ'])==(pt['map_id'],pt['x'],pt['z']),'arrival coordinates exact')
 rows.append({'portalKey':f'NEW-source-portal:{mapid}:{spawnid}','sourceMapId':mapid,'spawnId':spawnid,'prototypeId':proto['sobjTypeId'],'sourceHeadingDegrees':source_o,'sourceSpawnRecordSha256':row['sourceRecordSha256'],'arrivalSourceFields':pt,'arrivalSourceHeadingDegrees':pt['o']})
paths=['tools/configured-world-population/derive_population.py','shared/New_ConfiguredWorldContract.cs','shared/New_ConfiguredPlayerHealthProtocol.cs','server-business/Online/New_ConfiguredWorldEntry.cs','server-business/Online/New_ConfiguredWorldTravel.cs','server-business/Online/New_ConfiguredWorldHost.cs','server-business/Online/New_ConfiguredAll31WorldSave.cs','server-business/Online/New_ConfiguredWorldSave.cs','server-business/Online/New_ConfiguredQuest1201Save.cs','client/Business/New_ConfiguredWorldMain.cs','client/Business/New_ConfiguredWorldMain.PlayerHealth.cs','client/Business/New_ConfiguredWorldMain.OrdinaryPlayerLife.cs','client/Business/FieldAi/NewPlayerHealthClientState.Transfer.cs','client/World/ActorView.cs']
for path in paths:source(path)
report={'baseline':BASE,'worlddbSha256':retained['inputSha256'],'readerRevision':retained['sourceSchemaRevision'],'sourceFileSha256':pins,'rows':rows,'status':'DESIGN_PREPARATION_ONLY_NOT_RUNTIME_CONTRACT'}
out=pathlib.Path(sys.argv[1]);check(not out.exists(),'fresh output');out.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
print(f'PASS {checks} source checks; two source point/PortalKey bindings; no runtime/client/TCP claim')
