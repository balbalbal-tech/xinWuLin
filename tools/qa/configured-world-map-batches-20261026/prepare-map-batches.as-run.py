"""Static planning only. No product edits, build, engine, server or saved-player IO."""
from pathlib import Path
import base64,gzip,hashlib,json
from PIL import Image
P=Path(__file__).resolve().parent;R=P.parent;Q=P/'qa/map_batches';Q.mkdir(parents=True,exist_ok=True)
sha=lambda f:hashlib.sha256(Path(f).read_bytes()).hexdigest()
configpath=R/'semantic-integration-20261025/src/config/configured-world/maps.v1.json'
poppath=R/'semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json'
config=json.loads(configpath.read_text());packed=json.loads(poppath.read_text());raw=gzip.decompress(base64.b64decode(packed['data']))
assert len(raw)==packed['decodedBytes'] and hashlib.sha256(raw).hexdigest()==packed['decodedSha256']
pop=json.loads(raw);report=json.loads((R/'full-world-asset-materialization-20261026/verification-report.json').read_text())
ids=report['mapIds'];assert len(ids)==29 and len(set(ids))==29 and 25 in ids
byid={m['clientMapId']:m for m in config['maps']};render={m['clientMapId']:m for m in report['maps']};maps={}
for id in ids:
 c=byid[id];meta=json.loads((P/'assets/maps'/c['resourceName']/'map.json').read_text());rows=[e for e in pop['entities'] if e['clientMapId']==id];actors=[e for e in rows if e['role']!='Portal'];portals=[e for e in rows if e['role']=='Portal']
 local=P/f'assets/ui/source/worldmap/local/{c["sceneId"]}.png'
 with Image.open(local) as image:size=list(image.size)
 npc=sum(e['role']=='Npc' for e in actors);mon=sum(e['role']=='Monster' for e in actors)
 assert npc+mon==len(actors)
 maps[str(id)]={'clientMapId':id,'name':c['displayName'],'resourceMapId':meta['id'],'resourceName':c['resourceName'],'entryX':c['entryX'],'entryZ':c['entryZ'],'declaredMapDraws':render[id]['rendering']['draws'],'declaredMapTextureFiles':render[id]['textureFiles'],'expectedNpcCount':npc,'expectedMonsterCount':mon,'expectedSourcePortalCount':len(portals),'expectedEntityIdentityLabelCountIncludingNewGuide':len(actors)+1,'expectedPortalCarrierCountIncludingNewGuide':len(portals)+1,'expectedPopulationRows':len(rows),'newGuideSpawnId':0xE0000000+id,'localTexturePath':f'res://assets/ui/source/worldmap/local/{c["sceneId"]}.png','localTextureSize':size,'localTextureSha256':sha(local),'entities':[{'id':e['entityId'],'sourceId':e['sourceId'],'name':e['name'],'role':e['role']} for e in actors],'sourcePortals':[{'spawnId':e['sourceId'],'name':e['name']} for e in portals]}
weights={id:2*maps[str(id)]['declaredMapDraws']+32*(maps[str(id)]['expectedNpcCount']+maps[str(id)]['expectedMonsterCount'])+4*maps[str(id)]['declaredMapTextureFiles'] for id in ids}
batches=[{'id':str(i+1).zfill(2),'startMapId':25,'targets':[],'estimatedWorkScore':0} for i in range(6)]
for id in sorted((i for i in ids if i!=25),key=lambda i:(-weights[i],i)):
 b=min((b for b in batches if len(b['targets'])<5),key=lambda b:(b['estimatedWorkScore'],len(b['targets']),b['id']))
 b['targets'].append(id);b['estimatedWorkScore']+=weights[id]
for b in batches:
 b['route']=[25]+b['targets'];b['targetNames']=[maps[str(i)]['name'] for i in b['targets']];b['maxMapVisitsIncludingStart']=len(b['route']);b['estimatedWorkScoreIncludingStart']=b['estimatedWorkScore']+weights[25]
assert sorted(i for b in batches for i in b['targets'])==sorted(i for i in ids if i!=25)
result={'version':1,'scope':'All 29 byte-complete maps via real NEW guide UI; headless only, no GPU/original combat claim','environmentSelector':'JX_CONFIGURED_WORLD_BATCH','qaDeadlineMilliseconds':75000,'processTimeoutSeconds':117,'killGraceSeconds':3,'strictProductArgumentsUnchanged':True,'startMapId':25,'requireFreshIsolatedSavePerBatch':True,'serialExecutionRequired':True,'batchCount':6,'uniqueMapsIncludingStart':ids,'configSha256':sha(configpath),'populationPackedSha256':sha(poppath),'populationDecodedSha256':packed['decodedSha256'],'expectedClientDllSha256':'8a55654f58e0206ee67b50dedc84614ca1e2719603a2de6646287246f7322991','sourceFontSha256':'aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8','allocationRule':'Greedy capacity5 targets; static work score=2*draws+32*declaredActors+4*textures; not a measured duration estimate','batches':batches,'maps':maps}
assert sha(P/'.godot/mono/temp/bin/Release/Jianxia2.Client.dll')==result['expectedClientDllSha256']
(Q/'batch-plan.json').write_text(json.dumps(result,ensure_ascii=False,separators=(',',':'))+'\n')
summary={k:v for k,v in result.items() if k!='maps'};(P/'map-batch-plan-summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n');print(json.dumps(summary,ensure_ascii=False,indent=2))
