from pathlib import Path
import json,gzip,base64,hashlib,collections,csv,re
out=Path(__file__).resolve().parent
base=Path('recovery-2350/combined-client')
def read(p):return json.loads(p.read_text())
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def blob(p):
 b=p.read_bytes();return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def write(n,v):(out/n).write_text(json.dumps(v,ensure_ascii=False,indent=2)+'\n')
for original in read(out/'original/SOURCE.json'):assert blob(out/'original'/original['path'])==original['gitBlob']
meta=read(out/'MAIN_BLOBS.json');pins=meta['files']+read(out/'REGISTRY_BLOBS.json')
for x in pins:assert blob(base/x['path'])==x['sha'],x['path']
catalog=read(base/'config/configured-world/maps.NEW168-170.v1.json')
packed=read(base/'config/new-configured-world/population.packed.v1.json');raw=gzip.decompress(base64.b64decode(packed['data']));population=json.loads(raw)
chain=json.loads(gzip.decompress((base/'config/source-map-resource-chain/catalog.v1.json.gz').read_bytes()))
registry=read(base/'config/new-configured-world/all31-monster-registry.v1.json')
coverage={x['clientMapId']:x for x in population['coverage']};source={x['mapId']:x for x in chain['maps']}
counts=collections.Counter((x['clientMapId'],x['role'])for x in population['entities']);ids=set()
for x in population['entities']:
 assert x['entityId'] not in ids;ids.add(x['entityId']);assert x['provenance']==f"NEW-authoring:retained-worlddb:{population['inputSha256']}:{x['sourceTable']}:{x['sourceId']}"
for k,c in coverage.items():
 for role in ['Npc','Monster','Portal']:assert counts[k,role]==c['configured'+role+'Count']
visible=read(Path('recovery-2350/client/configured31-same-baseline-coverage/coverage.json'));views={x['mapId']:x for x in visible['rows']}
enumtext=(out/'original/MapInfo.cs').read_text();enumblock=re.search(r'public enum Type\s*\{(.*?)\}',enumtext,re.S).group(1);typenames=[x.strip().strip(',')for x in enumblock.splitlines()if x.strip()];typeenum=dict(enumerate(typenames));failure_result=read(Path('recovery-2350/map-reference-failures/RESULT.json'));failure_counts={x['mapId']:x['missingGuidCount'] for x in failure_result['mapFailures']};rows=[]
for m in catalog['maps']:
 k=m['clientMapId'];s=source[k];assert s['originalMap']['Id']==k and s['sceneId']==m['sceneId'] and s['sourceResourceFile']==m['resourceName']
 enabled=m['availability']=='NativeNavigationAvailable' or bool(m.get('experimentalNavigation'))
 r={'mapId':k,'name':m['displayName'],'resourceName':m['resourceName'],'sceneId':m['sceneId'],'originalType':s['originalMap']['type'],'originalSubType':s['originalMap']['subType'],'sourceFlags':s['originalMap']['flags'],'sourceTypeName':typeenum.get(s['originalMap']['type'],'Unknown enum value'),'classification':'Type label from original MapInfo.Type; subtype and current activity/playability not inferred from names','configuredPlayable':enabled,'availability':m['availability'],'navigation':'native' if m['availability']=='NativeNavigationAvailable' else 'NEW point-road' if enabled else None,'npc':counts[k,'Npc'],'monster':counts[k,'Monster'],'portal':counts[k,'Portal'],'sourceRowsExactCoverageMatch':True,'localConvertedAssetDirectoryExists':(Path('recovery-2350/assets-restore/client/assets/maps')/m['resourceName']).is_dir(),'rawWorlddbReparsedThisAudit':False}
 if enabled:
  v=views[k];assert v['entityCount']==r['npc']+r['monster'];r['priorActualMainEvidence']={z:v[z]for z in ['runtimeLoaded','actualPointerMovement','entityCount','observedVisibleMeshCount','missingMeshIds','fallbackCountInMinimalQaClosure']};r['reasonNotFinalOriginalCoverage']='Retained client rows; source script/activity/dynamic gates not recovered; models/quests/portal links not all original-verified.'
 else:r['missingReason']='Catalog NotConverted: no admitted native navigation or converted local asset closure.' if m['availability']=='NotConverted' else 'Catalog SourceReferenceConversionFailed: no admitted native/experimental navigation; converted local asset closure absent. Underlying extraction failure is not re-diagnosed in this read-only audit.'
 if k in failure_counts:r['missingSourceGuidCount']=failure_counts[k];r['missingReason']='Actual failed-maps receipt: failed-missing-source-references before convert_maps geometry conversion; unresolved scene GUIDs from Assets meta index. Not a Windows hash error or proven native-navigation parse error.'
 rows.append(r)
gs=[]
for p in sorted((base/'config/source-populations-v1').glob('maps-*.json')):
 for x in read(p):
  a=x['sourceEntry'];gs.append({'gsMapId':x['gsMapId'],'stem':a['stem'],'selectedByServer1':a['selectedByServer1'],'mapListLine':a.get('mapListLine'),'worldSetLine':a.get('worldSetLine'),'worldAssignment':a.get('worldAssignment'),'regionFilesPresent':a.get('regionFilesPresent'),'regionFilesMissing':a.get('regionFilesMissing'),'regionFilesUnresolved':a.get('regionFilesUnresolved'),'fixedRecordsDecoded':a.get('fixedRecordsDecoded'),'fixedRecordsMaterialized':len(x['fixedRecords']),'dynamicCandidatePoints':a.get('dynamicCandidatePoints'),'runtimeBinding':x.get('runtimeBinding'),'diagnostics':a.get('diagnostics',[]),'runtimePlayableProven':False})
assert len(gs)==len({x['gsMapId']for x in gs})==693
opened=[x for x in rows if x['configuredPlayable']];missing=[x for x in rows if not x['configuredPlayable']]
assert len(opened)==31 and len(missing)==158
summary={'mainRef':meta['ref'],'all48SourceBlobMatches':len(pins)==48,'sourceBlobCount':len(pins),'populationDecodedSha256':hashlib.sha256(raw).hexdigest(),'configuredOpenMaps':len(opened),'openTotals':{r:sum(x[r]for x in opened)for r in ['npc','monster','portal']},'retainedClientDefinitions':len(rows),'retainedClientSceneRows':next(x['decodedRows']for x in chain['tableEvidence']if x['table']=='scene_info'),'resourceModelRowsNotMapCount':len(chain['resources']),'uniqueClientResourceNames':len({x['resourceName']for x in rows}),'uniqueClientSceneIds':len({x['sceneId']for x in rows}),'sourceTypeCounts':dict(collections.Counter(x['sourceTypeName']for x in rows)),'sourceDungeonFlagMaps':[x['mapId']for x in rows if x['sourceFlags']['isDungeon']],'unopenedRetainedClientDefinitions':len(missing),'unopenedReasons':dict(collections.Counter(x['availability']for x in missing)),'gsMapIds':len(gs),'gsDistinctStems':len({x['stem']for x in gs}),'gsServer1SelectedIds':sum(x['selectedByServer1']for x in gs),'gsServer1SelectedDistinctStems':len({x['stem']for x in gs if x['selectedByServer1']}),'gsExplicitBindings':[x for x in gs if x['runtimeBinding']],'rawWorlddbCurrentlyAvailable':False,'originalPlayableMapTotalProven':False,'limitations':['189 are retained client map definitions, not proof all were originally playable; 693 are PC GS configuration IDs with repeated stems, not693 distinct scenes.','Raw worlddb unavailable as bytes in present connected source (LFS pointer); source extraction evidence is retained, not independently reparsed now.','No original GS/Lua executed; original spawn gates, dynamic script spawns and all cross-version coordinates remain unproven.','31 is current conversion/validation scope, not a desired final whitelist.','Prior actual Main31 receipts are cited, not rerun or represented as current-main binary tests; their visible entity count covers NPC+Monster, not portal effects.','168/170 have zero retained placement rows; this does not prove original empty maps.','No production/config changes; asset-directory existence is local closure observation, not claim original bundles lack assets.']}
write('SUMMARY.json',summary);write('CONFIGURED31.json',opened);write('UNOPENED158.json',missing);write('GS693.json',gs)
with (out/'CONFIGURED31.csv').open('w') as f:
 w=csv.writer(f);w.writerow(['mapId','name','NPC','Monster','Portal','navigation']);w.writerows((x['mapId'],x['name'],x['npc'],x['monster'],x['portal'],x['navigation'])for x in opened)
print(json.dumps({k:v for k,v in summary.items()if k not in ['gsExplicitBindings','limitations']},ensure_ascii=False))
