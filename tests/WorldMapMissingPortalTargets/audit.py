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
check(0 not in points,'no teleport point zero in retained table')
rows=[]
for map_id,spawn_id,prototype_id in [(86,409,1293),(107,457,1350)]:
 spawn=spawns[spawn_id];proto=prototypes[prototype_id];entity=entities[map_id,spawn_id]
 check(spawn['map_id']==map_id and spawn['entry']==prototype_id,'exact retained spawn/prototype relation')
 check(proto['sobjFlags']['isTransfer'] is True,'source transfer flag')
 check(proto['teleportPointID']==0,'retained point ID is explicit zero, not dropped nonzero')
 check(points.get(proto['teleportPointID']) is None,'no target lookup row')
 check(proto['playScriptIds']==[16] and proto['playScriptArgs']==[None],'script16 has no retained route arguments')
 for field in ['spawnScriptIds','spawnScriptArgs','triggerScriptIds','triggerScriptArgs','triggerReqScriptIds','triggerReqScriptArgs']:
  check(proto[field] is None,'no retained '+field)
 check(proto['triggerSpellID']==0,'no retained trigger spell')
 check(entity['prototypeId']==prototype_id and entity['sourceTable']=='staticobject_spawn','projection source identity')
 for field in ['destinationMapId','arrivalPointId','arrivalX','arrivalZ','destinationMapType']:
  check(entity[field] is None,'projection preserves unresolved '+field)
 check((entity['x'],entity['y'],entity['z'])==(spawn['x'],spawn['y'],spawn['z']),'source coordinates retained')
 rows.append({'mapId':map_id,'spawnId':spawn_id,'prototypeId':prototype_id,'name':entity['name'],
  'retainedSpawn':spawn,'retainedPrototype':proto,'projectedTarget':{k:entity[k] for k in ['destinationMapId','arrivalPointId','arrivalX','arrivalZ','destinationMapType']},
  'sourceRecordSha256':entity['sourceRecordSha256'],
  'conclusion':'retained_explicit_zero_target_no_projection_loss; original_runtime_routing_unresolved'})
control=prototypes[spawns[283]['entry']]
check(spawns[283]['map_id']==25 and control['sobjTypeId']==1165,'control source identity')
check(control['playScriptIds']==[16] and control['playScriptArgs']==[None],'valid target uses same script16 marker')
check(control['teleportPointID']==115 and points[115]['map_id']==8,'control has real target row')
check(entities[25,283]['destinationMapId']==8 and entities[25,283]['arrivalPointId']==115,'control projection resolves target')
derive=source('tools/configured-world-population/derive_population.py').decode()
check("arrival=points.get(p['teleportPointID'])" in derive and 'if arrival:e.update(destinationMapId=' in derive,'projection only populates target from actual point lookup')
index=json.loads(source('docs/configured-world/portal-presentation-review/script-bin-index.json'))
check(index['entryCount']==907 and all(x['name'].startswith('skills/') for x in index['entries']),'reviewed script bundle scope is skills only')
# Preserve the existing script review identity, without loading any original Lua.
review_path='docs/configured-world/portal-presentation-review/SCRIPT-BUNDLE-ACTUAL-REVIEW.md'
source(review_path)
report={'baseline':BASE,'checks':checks,'dataAuthority':retained['dataAuthority'],'inputSha256':retained['inputSha256'],
 'sourceSchemaRevision':retained['sourceSchemaRevision'],'rows':rows,
 'control':{'mapId':25,'spawnId':283,'prototypeId':1165,'playScriptIds':control['playScriptIds'],'teleportPointID':115,'targetMapId':8},
 'scriptEvidence':{'existingReview':review_path,'bundleSha256':index['inputSha256'],'entries':907,'scope':'skills only; no original Lua read or executed by this audit'},
 'sourceFileSha256':pins,
 'limits':['Raw worlddb was not reparsed; conclusions refer to hash-verified retained field snapshots.','Transfer names do not authorize guessing destination map IDs.','Script16 alone cannot prove special runtime routing: the known-target control uses the same marker.','Original dynamic routing, eligibility and missing source handler remain unresolved.','No production changes, map admission, Host, engine, script execution or denied resource access.']}
out=pathlib.Path(sys.argv[1]);check(not out.exists(),'fresh output required');out.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
print(f'PASS {checks} bounded source/projection assertions; two requested unresolved portals only; no runtime admission claim')
