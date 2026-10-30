import json,base64,struct,hashlib,collections
from pathlib import Path
out=Path(__file__).resolve().parent
read=lambda p:json.loads(p.read_text())
catpath=Path('recovery-2350/ui-portal-source/addressables-catalog.static.json');a=read(catpath)
data=base64.b64decode(a['m_EntryDataString']);n=struct.unpack_from('<i',data)[0];assert len(data)==4+28*n
entries=[struct.unpack_from('<7i',data,4+28*i)for i in range(n)]
b=base64.b64decode(a['m_BucketDataString']);nb=struct.unpack_from('<i',b)[0];pos=4;buckets=[]
for i in range(nb):
 key,count=struct.unpack_from('<2i',b,pos);pos+=8;assert count>=0 and pos+4*count<=len(b);refs=struct.unpack_from('<'+str(count)+'i',b,pos);pos+=4*count;buckets.append(refs)
assert pos==len(b)
s=read(Path('recovery-2350/map-reference-failures/scenes-fixed-tree.json'));assert not s['truncated'];scenes={x['path'][:-6]:x for x in s['tree']if x['path'].endswith('.unity')}
old=Path('recovery-2350/server/map-population-audit');maps=read(old/'CONFIGURED31.json')+read(old/'UNOPENED158.json');maps.sort(key=lambda x:x['mapId']);bundlemeta={}
for prefix,file in [('vn.adnx.jx2','jx2Res-vn-fixed-tree.json'),('install_time_pack','jx2Res-install-fixed-tree.json')]:
 tree=read(Path('recovery-2350/map-reference-failures')/file);assert not tree['truncated']
 for item in tree['tree']:
  if item['type']=='blob':bundlemeta.setdefault(item['path'].split('/')[-1],[]).append({'path':prefix+'/'+item['path'],'gitBlob':item['sha'],'gitObjectBytes':item.get('size')})
rows=[]
for m in maps:
 name=m['resourceName'];address='Assets/AssetUse/Scene/'+name+'.unity';matches=[(i,e)for i,e in enumerate(entries)if a['m_InternalIds'][e[0]]==address];assert len(matches)==1,(name,len(matches));i,e=matches[0];assert e[2]>=0
 deps=[]
 for di in buckets[e[2]]:
  d=entries[di];deps.append({'entryIndex':di,'internalId':a['m_InternalIds'][d[0]],'provider':a['m_ProviderIds'][d[1]],'type':a['m_resourceTypes'][d[6]]['m_ClassName']})
 row={'mapId':m['mapId'],'name':m['name'],'resourceName':name,'sourceType':m['sourceTypeName'],'sourceTypeRaw':m['originalType'],'sourceSubtypeRaw':m['originalSubType'],'sourceSceneInFixedAssetsSceneDirectory':name in scenes,'sourceSceneGitBlob':scenes[name]['sha']if name in scenes else None,'addressablesSceneEntryIndex':i,'addressablesInternalIdIndex':e[0],'addressablesProvider':a['m_ProviderIds'][e[1]],'addressablesResourceType':a['m_resourceTypes'][e[6]]['m_ClassName'],'addressablesDependencyBucket':e[2],'bundleDependencies':deps,'bundleBinaryInspectedThisAudit':False,'reconstructionNavigation':m['navigation'],'reconstructionPlayableScope':m['configuredPlayable'],'originalWorldMapListEligible':m['originalType']==1 and m['mapId']not in[1,67,134]}
 scene_bundle=next(x['internalId'].split('\\')[-1]for x in deps if 'scene_scenes_'in x['internalId']);row['providedBundleGitMetadata']=bundlemeta.get(scene_bundle,[]);row['providedBundleBytesRecoveredThisAudit']=False
 row['resourceEvidenceClass']='Source scene + verified converted original native navigation' if m['navigation']=='native' else 'Source scene + NEW point-road; original native navigation not recovered' if m['navigation'] else 'Source scene present; unresolved direct references; native navigation not verified' if name in scenes else 'Definition + Addressables scene/dependency entry; source scene absent from inspected directory; binary/navigation unknown'
 rows.append(row)
summary={'sourceUnityCommit':'10997606fbcb870f23762487239e6a5fa9f7db72','sourceSceneDirectoryTree':s['sha'],'sourceSceneDirectoryEntries':len(s['tree']),'sourceUnitySceneFiles':len(scenes),'sourceUnityScenesMatching189Definitions':sum(x['sourceSceneInFixedAssetsSceneDirectory']for x in rows),'sourceUnityScenesOutside189Definitions':sorted(set(scenes)-{x['resourceName']for x in rows}),'addressablesCatalogSha256':hashlib.sha256(catpath.read_bytes()).hexdigest(),'addressablesEntryCount':n,'addressablesBucketCount':nb,'all189HaveExactlyOneSceneEntryAndDependencyBucket':len(rows)==189,'addressablesSceneInternalIds':sum(x.endswith('.unity')for x in a['m_InternalIds']),'resourceEvidenceClasses':dict(collections.Counter(x['resourceEvidenceClass']for x in rows)),'jx2ResFixedCommit':'80d85636b0cd82bd5f334a2a6a360f507f4abdb7','definitionsWithProvidedSceneBundleMetadata':sum(bool(x['providedBundleGitMetadata'])for x in rows),'definitionsWithoutSceneBundleInInspectedTwoTrees':sum(not x['providedBundleGitMetadata']for x in rows),'originalWorldMapListEligibleDefinitions':sum(x['originalWorldMapListEligible']for x in rows),'notWorldMapListEligible':sum(not x['originalWorldMapListEligible']for x in rows),'mapInfoHasExplicitEnabledField':False,'limits':['Absence only applies to fixed Assets/AssetUse/Scene directory; not entire source repository or bundled scene absence.','Addressables scene/provider/dependency entry is stronger than a matching filename, but is not bundle bytes, native NavMesh completeness, server open state or live playability.','Original WorldMapWindow list filter is UI display selection, not server admission.','MapInfo has level/player/pop fields and flags, but no enabled/disabled property in inspected serializer; no global original server map-open state is proven.','Current source type categories and resource-evidence categories are independent axes.','Extra519-522scene files do not create additional map_info rows; no invented maps.']}
(out/'ROWS189.json').write_text(json.dumps(rows,ensure_ascii=False,indent=2)+'\n');(out/'SUMMARY.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n');print(json.dumps(summary,ensure_ascii=False))
