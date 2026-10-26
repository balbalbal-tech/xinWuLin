#!/usr/bin/env python3
"""Data-only plan generation from exact31 frozen inputs; no engine/listener/build/config edits."""
from pathlib import Path
import gzip,base64,json,hashlib,sys,struct,argparse,xml.etree.ElementTree as ET
from roster_audit import identity_digest
H=Path(__file__).resolve().parent;R=H.parent;I=R/'experimental-road170-profile-integration-20261026';BASE=I/'build/client'
ap=argparse.ArgumentParser();ap.add_argument('--project',type=Path,default=BASE);ap.add_argument('--client-dll-sha256');ap.add_argument('--build-evidence',type=Path);args=ap.parse_args();P=args.project.resolve();P.relative_to(R)
if P!=BASE:assert args.client_dll_sha256 and args.build_evidence,'nonbaseline_project_requires_explicit_DLL_SHA_and_build_evidence'

sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
cfg=I/'overlay/config/configured-world/maps.NEW168-170.v1.json';pp=R/'semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json';publication=R/'population-task-acceptance-matrix-20261026/config/population-task-acceptance.v1.json.gz';helper=H/'position-plan-helper/results/expected-position-plan.json'
config=json.loads(cfg.read_text());packed=json.loads(pp.read_text());compressed=base64.b64decode(packed['data']);raw=gzip.decompress(compressed);assert sha(pp)=='527cb607a46e8edd8d1884ee71a72e5a69bd123f56378190941f4078c20a2d54';assert hashlib.sha256(raw).hexdigest()==packed['decodedSha256'];pop=json.loads(raw)
public=json.loads(gzip.decompress(publication.read_bytes()));declared={m['clientMapId']:m for m in public['maps']};positions={m['clientMapId']:m for m in json.loads(helper.read_text())['maps']};old=json.loads((R/'configured-world-client-build-20261026/qa/map_batches/batch-plan.json').read_text());ids=sorted(old['uniqueMapsIncludingStart']+[168,170]);assert len(ids)==len(set(ids))==31
cmap={m['clientMapId']:m for m in config['maps']};entry=lambda c:(c['experimentalNavigation']['entryX'],c['experimentalNavigation']['entryZ']) if c.get('experimentalNavigation') else (c['entryX'],c['entryZ']);maps={}
for mid in ids:
 c=cmap[mid];rows=sorted((e for e in pop['entities'] if e['clientMapId']==mid),key=lambda e:e['entityId']);dg=identity_digest(rows);assert dg==declared[mid]['expectedIdentityDigest'];pos=positions[mid]
 for pe in pos['entities']:pe['expectedIsFallback']=pe['role']!='Portal' and (pe['knownBindingExpectedPath'] is None or pe['knownBindingExpectedPath']!=pe['expectedModelPath'])
 assert {e['entityId'] for e in rows}=={e['entityId'] for e in pos['entities']};counts={role:sum(e['role']==role for e in rows) for role in ['Npc','Monster','Portal']}
 for role in counts:assert sorted(e['entityId'] for e in rows if e['role']==role)==declared[mid]['expectedEntityIds'][role]
 if mid in [168,170]:assert not rows
 directory=P/'assets/maps'/c['resourceName'];metadata=json.loads((directory/'map.json').read_text());assert sha(directory/'ground.json.gz')==pos['groundSha256'];portals=[]
 for e in rows:
  if e['role']=='Portal':portals.append(dict(key=f"NEW-source-portal:{mid}:{e['sourceId']}",sourceClientMapId=mid,spawnId=e['sourceId'],prototypeId=e['prototypeId'],name=e['name'],x=e['x'],z=e['z'],targetClientMapId=e['destinationMapId'] or 0,teleportPointId=e['arrivalPointId'] or 0,targetX=e['arrivalX'] or 0,targetZ=e['arrivalZ'] or 0,rule='NEW-worlddb-retained-portal-link-v1',sourceMapType=e['sourceMapType'],targetMapType=e['destinationMapType'] or 1))
 x,z=entry(c)
 for target in ids:
  if target==mid:continue
  tx,tz=entry(cmap[target]);portals.append(dict(key=f'NEW-guide:{mid}:{target}',sourceClientMapId=mid,spawnId=0xE0000000+mid,prototypeId=0,name='四海传送使',x=x,z=z,targetClientMapId=target,teleportPointId=0,targetX=tx,targetZ=tz,rule='NEW-configured-map-guide-network-v1',sourceMapType=1,targetMapType=1))
 draws=old['maps'][str(mid)]['declaredMapDraws'] if str(mid) in old['maps'] else len(json.loads(gzip.decompress((directory/'rendering.json.gz').read_bytes()))['draws'])
 if c.get('experimentalNavigation'):
  assert mid in [168,170] and c['experimentalNavigation']['kind']=='NEW-source-road-point-navigation-v1' and c['experimentalNavigation']['rule']=='NEW-point-agent-on-source-road-v1'
  runtime_kind=c['experimentalNavigation']['kind'];node_name=f'NEW_PointRoad{mid}'
 else:
  assert mid not in [168,170];native=json.loads(gzip.decompress((directory/'navigation.json.gz').read_bytes()))['navigation'];assert native['kind']=='unity-native-navmesh-v16'
  runtime_kind=native['kind'];node_name=f"SourceMap_{metadata['id']}"
 maps[str(mid)]=dict(runtimeNavigationKind=runtime_kind,expectedMapRootNodeName=node_name,clientMapId=mid,name=c['displayName'],resourceName=c['resourceName'],resourceMapId=metadata['id'],entryX=x,entryZ=z,sourceEntities=rows,expectedIdentityDigest=dg,roleCounts=counts,renderEntities=pos['entities'],guide=pos['guide'],expectedPortalOptions=portals,expectedSourcePortalCount=counts['Portal'],expectedEntityIdentityLabelCountIncludingNewGuide=counts['Npc']+counts['Monster']+1,expectedPortalCarrierCountIncludingNewGuide=counts['Portal']+1,newGuideSpawnId=0xE0000000+mid,declaredMapDraws=draws,groundSha256=pos['groundSha256'],mapJsonSha256=sha(directory/'map.json'))
weights={mid:2*maps[str(mid)]['declaredMapDraws']+32*(maps[str(mid)]['roleCounts']['Npc']+maps[str(mid)]['roleCounts']['Monster']) for mid in ids};batches=[dict(id=f'{i+1:02}',startMapId=25,targets=[],score=0) for i in range(6)]
for mid in sorted((i for i in ids if i!=25),key=lambda i:(-weights[i],i)):
 b=min((b for b in batches if len(b['targets'])<5),key=lambda b:(b['score'],len(b['targets']),b['id']));b['targets'].append(mid);b['score']+=weights[mid]
for b in batches:b['route']=[25]+b['targets']
assert sorted(m for b in batches for m in b['targets'])==[i for i in ids if i!=25]
root_run=R/'map170-runtime-acceptance-20261026/runs/20261026T154413Z/process-result.json';assert json.loads(root_run.read_text())['status']=='PASS'
published=R/'map170-main-integration-20261026/published-receipt.json';receipt=json.loads(published.read_text());assert receipt['commit']==receipt['head']=='cbfb4bfba34a4481995b7c17e011d27d86aa5959'
inputs=[cfg,pp,publication,helper,I/'manifest.json',P/'.godot/mono/temp/bin/Release/Jianxia2.Client.dll',P/'.godot/mono/temp/bin/Release/Jianxia2.Shared.dll',I/'build/server/bin/Release/net8.0/Jianxia2.BusinessHost.dll',root_run,R/'configured-world-client-build-20261026/map-batch-final-aggregate.json',published,R/'map170-main-integration-20261026/manifest.json']
modelpath=P/'assets/characters/monster_10019.gltf';model=json.loads(modelpath.read_text());bufferpath=modelpath.with_suffix('.bin');buffer=bufferpath.read_bytes();primitive=model['meshes'][0]['primitives'][0]
def accessor(index,fmt,width):
 a=model['accessors'][index];v=model['bufferViews'][a['bufferView']];offset=v.get('byteOffset',0)+a.get('byteOffset',0);stride=v.get('byteStride',struct.calcsize(fmt));return [list(struct.unpack_from(fmt,buffer,offset+i*stride)) if width>1 else struct.unpack_from(fmt,buffer,offset+i*stride)[0] for i in range(a['count'])]
vertices=accessor(primitive['attributes']['POSITION'],'<fff',3);indices=accessor(primitive['indices'],'<I',1);assert len(vertices)==430 and len(indices)==1641 and len(model['meshes'])==1
geometry=dict(modelPath='res://assets/characters/monster_10019.gltf',gltfSha256=sha(modelpath),bufferSha256=sha(bufferpath),meshCount=1,surfaceCount=1,vertices=vertices,indices=indices,policy='exact-position-multiset-and-unoriented-triangle-multiset-plus-finite-valid-indexed-geometry; registry-counter-positive-and-source-shader-overrides-also-required')
inputs.extend([modelpath,bufferpath]+[modelpath.parent/i['uri'] for i in model['images']])
assert not args.client_dll_sha256 or sha(P/'.godot/mono/temp/bin/Release/Jianxia2.Client.dll')==args.client_dll_sha256,'explicit_client_DLL_pin'
assert sha(P/'.godot/mono/temp/bin/Release/Jianxia2.Shared.dll')==sha(BASE/'.godot/mono/temp/bin/Release/Jianxia2.Shared.dll'),'shared_must_remain_frozen'
if args.build_evidence:inputs.append(args.build_evidence.resolve())
def project_sources(root):
 return {str(p.relative_to(root)):p for p in root.rglob('*') if p.is_file() and not {'.godot','obj','bin','assets'}&set(p.relative_to(root).parts) and (p.suffix in ['.cs','.csproj','.tscn'] or p.name=='project.godot')}
source=project_sources(P);baseline=project_sources(BASE);assert source.keys()==baseline.keys(),'project_source_scope_changed'
changes=[name for name in sorted(source) if sha(source[name])!=sha(baseline[name])]
if 'Client.csproj' in changes:
 def normalized_project(path):
  root=ET.fromstring(path.read_text())
  for node in root.iter('CompilerGeneratedFilesOutputPath'):node.text='BUILD_OUTPUT_RELOCATION'
  for node in root.iter('WriteLinesToFile'):node.attrib['File']=Path(node.attrib['File']).name
  return ET.tostring(root)
 assert normalized_project(source['Client.csproj'])==normalized_project(baseline['Client.csproj']),'csproj_may_only_relocate_generated_and_inventory_output_paths'
assert set(changes)<={'Business/ConfiguredWorld/NewConfiguredWorldPresentation.cs','Client.csproj'},'only_root_guide_parent_lifecycle_fix_and_build_output_relocation_in_scope'
inputs.extend(source.values())
for m in maps.values():
 for name in ['rendering.json.gz','navigation.json.gz','NEW-navigation168.json','NEW-navigation170.json']:
  path=P/'assets/maps'/m['resourceName']/name;oldpath=BASE/'assets/maps'/m['resourceName']/name
  assert path.exists()==oldpath.exists(),'map_sidecar_presence_changed'
  if path.exists():assert sha(path)==sha(oldpath),'map_sidecar_changed';inputs.append(path)
inputs=list(dict.fromkeys(inputs))
plan=dict(schemaVersion=1,qaRevision=4,baselineProjectPath=str(BASE.relative_to(R)),clientBuildEvidencePath=str(args.build_evidence.resolve().relative_to(R)) if args.build_evidence else None,projectSourceChangesFromAccepted170=changes,bodyGeometryReference=geometry,baselineMainCommit=receipt['commit'],staticSourceCatalogContext=public['sourceContextCommit'],expectedMissingKnownModelPaths=sorted({e['knownBindingExpectedPath'] for m in maps.values() for e in m['renderEntities'] if e['knownBindingExpectedPath'] and e['knownBindingExpectedPath']!=e['expectedModelPath']}),classification='NEW31-population-node-and-wire-acceptance-plan-not-executed',sourceConfigPath=str(cfg.relative_to(R)),projectPath=str(P.relative_to(R)),populationPath=str(pp.relative_to(R)),navigationUse='NEW-map168-map170-point-agent-isolated-test-v1',configSha256=sha(cfg),populationPackedSha256=sha(pp),populationDecodedSha256=packed['decodedSha256'],expectedClientDllSha256=sha(inputs[5]),sharedDllSha256=sha(inputs[6]),serverDllSha256=sha(inputs[7]),sourceFontSha256=old['sourceFontSha256'],sourceAuthority='NEW-retained-client-data-not-original-authority',identityDigestFields=list(__import__('roster_audit').IDENTITY_FIELDS),identityDigestEncoding='UTF8 sort_keys=True compact separators ensure_ascii=False; ascending entityId',mapIds=ids,batches=batches,maps=maps,entityCount=sum(len(m['sourceEntities']) for m in maps.values()),roleCounts={role:sum(m['roleCounts'][role] for m in maps.values()) for role in ['Npc','Monster','Portal']},newGuideCount=31,sourceZeroPopulationMaps=[168,170],positionTolerance=0.0001,qaDeadlineMilliseconds=150000,processTimeoutSeconds=180,requiresRootSerialExecution=True,gpuPixelsVerified=False,aiCombatVerified=False,questInteractionsVerified=False,engineExecutedByPreparer=False,listenerStartedByPreparer=False,inputPins=[dict(path=str(p.relative_to(R)),sha256=sha(p)) for p in inputs])
(H/'qa/plan.json').write_text(json.dumps(plan,ensure_ascii=False,separators=(',',':'))+'\n');summary={k:v for k,v in plan.items() if k!='maps'};summary['planSha256']=sha(H/'qa/plan.json');(H/'plan-summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n');print(json.dumps({k:summary[k] for k in ['mapIds','entityCount','roleCounts','newGuideCount','planSha256','batches']},ensure_ascii=False,indent=2))
