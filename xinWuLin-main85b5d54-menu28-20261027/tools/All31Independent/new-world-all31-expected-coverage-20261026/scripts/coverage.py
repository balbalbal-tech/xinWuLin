"""Independent deterministic source coverage and physical dependency audit. No engine/network."""
from pathlib import Path
import base64, collections, gzip, hashlib, json, math, re, struct
W=Path(__file__).resolve().parents[2]
OUT=W/'new-world-all31-expected-coverage-20261026'
INTEGRATED=W/'new-world-all31-integrated-host-20261026'
CLIENT=INTEGRATED/'build/client'
PIN='b7aa79afea00b2d5311ef54a6cf707d1b407b6836d8d9ecd8f490973f2e03a9e'
MAP_IDS=[1,2,3,4,5,7,8,9,12,14,22,25,27,29,33,34,35,36,37,38,39,41,67,71,86,93,105,107,134,168,170]

def require(value, message):
    if not value: raise ValueError(message)
def digest(data): return hashlib.sha256(data).hexdigest()
def canonical(value): return json.dumps(value,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False).encode()
def unique_object(pairs):
    d={}
    for k,v in pairs:
        require(k not in d,'duplicate_json_key:'+k);d[k]=v
    return d
def decode(data): return json.loads(data,object_pairs_hook=unique_object)
def write(path,obj): path.write_bytes(json.dumps(obj,ensure_ascii=False,indent=2,allow_nan=False).encode()+b'\n')
def descriptor(path):
    b=path.read_bytes();return dict(path=path.relative_to(W).as_posix(),bytes=len(b),sha256=digest(b))
def check_desc(row):
    p=W/row['path'];require(p.is_file() and not p.is_symlink(),'staging_file_missing:'+str(p));b=p.read_bytes()
    require(digest(b)==row['sha256'] and len(b)==row['bytes'],'pinned_bytes_mismatch:'+str(p));return b

def load_inputs():
    p=INTEGRATED/'manifest.json';b=p.read_bytes();require(digest(b)==PIN,'integration_manifest_pin')
    m=decode(b)
    raw={Path(x['path']).name:check_desc(x) for x in m['runtimeInputs']}
    ledger=next(x for x in m['checks'] if x['path'].endswith('/staged-files.json'))
    staged=decode(check_desc(ledger))
    closure=next(x for x in m['checks'] if x['path'].endswith('/resource-closure.json'))
    check_desc(closure)
    packed=decode(raw['population.packed.v1.json']);compressed=base64.b64decode(packed['data'],validate=True)
    require(digest(compressed)==packed['compressedSha256'] and len(compressed)==packed['compressedBytes'],'packed_compressed_pin')
    decoded=gzip.decompress(compressed)
    require(digest(decoded)==packed['decodedSha256'] and len(decoded)==packed['decodedBytes'],'packed_decoded_pin')
    catalog=decode(raw['maps.v1.json']);population=decode(decoded);registry=decode(raw['all31-monster-registry.v1.json'])
    require(registry['populationDecodedSha256']==digest(decoded),'registry_population_join')
    require(registry['mapConfigurationSha256']==digest(raw['maps.v1.json']),'registry_catalog_join')
    require(registry['worlddbSha256']==population['inputSha256']==catalog['worlddbSha256'],'worlddb_join')
    pins={x['path']:x for x in staged}
    return catalog,population,registry,pins,dict(integrationManifest=descriptor(p),runtimeInputs=m['runtimeInputs'],stagedFileLedger=ledger,resourceClosure=closure,populationDecodedSha256=digest(decoded))

def scene_closure(row,pins,cache):
    mapid=row['clientMapId'];directory=CLIENT/'assets/maps'/row['resourceName'];files={}
    def read(p):
        rel=p.relative_to(W).as_posix();require(rel in pins,'file_not_in_frozen_staging:'+rel)
        b=check_desc(pins[rel]);files[rel]=dict(resource='res://'+p.relative_to(CLIENT).as_posix(),bytes=len(b),sha256=digest(b))
        cache[rel]=files[rel]  # descriptors only: never retain 1.4GB of texture bytes
        return b
    mapdata=read(directory/'map.json');grounddata=read(directory/'ground.json.gz');renderdata=read(directory/'rendering.json.gz')
    m=decode(mapdata);g=decode(gzip.decompress(grounddata));r=decode(gzip.decompress(renderdata))
    scene='Assets/AssetUse/Scene/'+row['resourceName']+'.unity'
    require(m['name']==row['resourceName'] and m['id']==10000+mapid,'scene_map_identity')
    for part in [m,g,r]:require(part['schemaVersion']==1 and part['sourceCommit']==m['sourceCommit'],'scene_version')
    for part in [g,r]:require(part['sourceSceneSha256']==m['sources'][scene],'scene_source_hash')
    selected=row.get('experimentalNavigation')
    if selected:
        require(mapid in [168,170],'road_scope')
        nb=read(directory/f'NEW-navigation{mapid}.json');n=decode(nb)
        require(digest(nb)==selected['artifactSha256'],'road_artifact_pin')
        require(n['clientMapId']==mapid and n['resourceName']==row['resourceName'],'road_identity')
        for key,data in [('mapSha256',mapdata),('groundSha256',grounddata),('renderingSha256',renderdata)]:require(digest(data)==selected['bundle'][key],'road_bundle_pin:'+key)
        vertices=n['geometry']['verticesUnityXYZ'];indices=n['geometry']['triangleIndices'];navigation_kind='NEW-point-road-radius0-not-native'
    else:
        nb=read(directory/'navigation.json.gz');n=decode(gzip.decompress(nb));nav=n['navigation'];navigation_kind='native-unity-navmesh-v16'
        require(digest(nb)==row['navigationSha256'],'native_navigation_pin')
        require(nav['kind']=='unity-native-navmesh-v16' and nav['source']['scene']==scene and nav['source']['commit']==m['sourceCommit'],'native_navigation_identity')
        vertices=nav['vertices'];indices=nav['indices']
    require(len(indices)>0 and len(indices)%3==0,'navigation_triangles')
    # Native vertices are packed XZ pairs; NEW road vertices are XYZ triples.
    stride=3 if selected else 2
    require(len(vertices)%stride==0 and all(type(i)==int and 0<=i<len(vertices)//stride for i in indices),'navigation_indices')
    require(all(isinstance(x,(int,float)) and math.isfinite(x) for x in vertices),'navigation_finite')
    for tid,texture in m['textures'].items():
        path=texture['path'];require(path.startswith('res://assets/maps/textures/') and '..' not in path and '\\' not in path,'texture_path')
        b=read(CLIENT/path[6:]);require(digest(b)==texture['sha256'],'texture_pin:'+tid)
        require(b[:8]==b'\x89PNG\r\n\x1a\n' and b[12:16]==b'IHDR','png_header:'+tid)
        require(struct.unpack('>II',b[16:24])==(texture['width'],texture['height']),'png_dimensions:'+tid)
    meshes=r['meshes'];materials=r['materials'];animations=r['animations'];used=set()
    def mesh(key):
        require(key in meshes,'render_mesh_missing:'+key)
        used.add(key);require(meshes[key]['texture'] in m['textures'],'render_texture_not_declared:'+key)
    for draw in r['draws']:
        require(draw['material'] in materials,'render_material_missing');mesh(draw['mesh'])
        if 'animation' in draw:
            require(draw['animation'] in animations,'render_animation_missing')
            for frame in animations[draw['animation']]['frames']:mesh(frame['sprite'])
    # Verify float32/int32 arrays consumed by actual AddSourceRenderers, including animated meshes.
    for key in sorted(used):
        v=meshes[key];vb=base64.b64decode(v['vertices'],validate=True);uv=base64.b64decode(v['uv'],validate=True);ib=base64.b64decode(v['indices'],validate=True)
        require(len(vb)%12==0 and len(uv)//8==len(vb)//12 and len(uv)%8==0 and len(ib)%12==0,'render_array_shape:'+key)
        count=len(vb)//12
        require(all(0<=i<count for (i,) in struct.iter_unpack('<i',ib)),'render_mesh_index:'+key)
        if 'colors' in v:require(len(base64.b64decode(v['colors'],validate=True))==count*16,'render_color_shape:'+key)
    fs=sorted(files.values(),key=lambda x:x['resource'])
    return dict(mapId=mapid,resourceName=row['resourceName'],sourceScene=scene,sourceSceneSha256=m['sources'][scene],navigationKind=navigation_kind,navigationSha256=digest(nb),navigationTriangleCount=len(indices)//3,renderDrawCount=len(r['draws']),renderMeshDependencyCount=len(used),textureCount=len(m['textures']),files=fs,closureSha256=digest(canonical(fs)),engineAcceptance='NOT_RUN',pixelAcceptance='NOT_RUN')

def derive(catalog,population,registry):
    # Selection is independent of registry rows, then exact equality rejects missing-map registries.
    selected=[x for x in catalog['maps'] if x['availability']=='NativeNavigationAvailable' or x.get('experimentalNavigation')]
    require([x['clientMapId'] for x in selected]==MAP_IDS,'catalog_playable_scope')
    require([x['mapId'] for x in registry['maps']]==MAP_IDS,'registry_map_scope')
    entities=population['entities'];monsters=registry['monsters']
    ids=[x['entityId'] for x in entities];require(len(ids)==len(set(ids)),'duplicate_population_entity')
    ids=[x['entityId'] for x in monsters];require(len(ids)==len(set(ids)),'duplicate_registry_entity')
    budgets={x['mapId']:x for x in registry['maps']};coverage={x['clientMapId']:x for x in population['coverage']}
    result=[]
    for row in selected:
        mid=row['clientMapId'];rs=[x for x in entities if x['clientMapId']==mid];ms=[x for x in monsters if x['mapId']==mid]
        roles={k:sorted([x for x in rs if x['role']==k],key=lambda x:x['entityId']) for k in ['Npc','Monster','Portal']}
        require(len(rs)==sum(map(len,roles.values())),'unknown_role')
        require({x['entityId'] for x in ms}=={x['entityId'] for x in roles['Monster']},'registry_population_complete_monster_set:'+str(mid))
        indexed={x['entityId']:x for x in roles['Monster']}
        for x in ms:
            e=indexed[x['entityId']]
            for target,source in [('entityId','entityId'),('spawnId','sourceId'),('mapId','clientMapId'),('prototypeId','prototypeId'),('modelId','modelId'),('sourceMapType','sourceMapType'),('binarySpawnRowSha256','sourceRecordSha256'),('sourceCharElite','sourceElite'),('sourceCharRace','sourceRace'),('x','x'),('y','y'),('z','z'),('heading','heading'),('respawn','respawn'),('role','role'),('sourceTable','sourceTable')]:require(x[target]==e[source],'registry_population_field:'+str(mid)+':'+target)
        for role,ck,bk in [('Npc','configuredNpcCount','npcExcluded'),('Monster','configuredMonsterCount','monsterCount'),('Portal','configuredPortalCount','portalExcluded')]:require(len(roles[role])==coverage[mid][ck]==budgets[mid][bk],'coverage_count:'+str(mid)+':'+role)
        eligible=sorted(x['entityId'] for x in ms if x['sourceJoinCombat'] and not x['sourceUndead'])
        readonly=sorted(x['entityId'] for x in ms if not x['sourceJoinCombat'] or x['sourceUndead'])
        respawn=sorted(x['entityId'] for x in ms if x['entityId'] in eligible and x['respawn'])
        flags=[{k:x[k] for k in ['entityId','spawnId','prototypeId','sourceMapType','respawn','placeholder','sourceJoinCombat','sourceUndead','sourceCharElite','sourceCharRace','sourceLossless','sourceActivity','sourceClientInvisible','sourceOutCombatRevive']} for x in sorted(ms,key=lambda x:x['entityId'])]
        f=dict(mapId=mid,runtimeMapId=row['runtimeMapId'],displayName=row['displayName'],resourceName=row['resourceName'],navigationMode='NEW-point-road' if row.get('experimentalNavigation') else 'native',sourceNpcEntityIds=[x['entityId'] for x in roles['Npc']],sourceMonsterEntityIds=[x['entityId'] for x in roles['Monster']],eligibleEntityIds=eligible,readonlyEntityIds=readonly,respawnEntityIds=respawn,nonRespawnEligibleEntityIds=sorted(set(eligible)-set(respawn)),sourceRespawnEntityIds=sorted(x['entityId'] for x in ms if x['respawn']),sourcePortalEntityIds=[x['entityId'] for x in roles['Portal']],sourcePortalSpawnIds=sorted(x['sourceId'] for x in roles['Portal']),newGuideEntityIds=[0xE0000000+mid],newGuideDestinationMapIds=[i for i in MAP_IDS if i!=mid],healthPageCount=max(1,math.ceil(len(eligible)/32)),monsterFlags=flags)
        f['counts']={k[:-3]+'Count':len(v) for k,v in f.items() if k.endswith('Ids')}
        f['expectedActorEntityIds']=sorted([1]+f['sourceNpcEntityIds']+f['sourceMonsterEntityIds']+f['newGuideEntityIds'])
        f['expectedPortalCarrierSpawnIds']=sorted(f['sourcePortalSpawnIds']+f['newGuideEntityIds'])
        f['sourceRowsIdentitySha256']=digest(canonical(roles))
        result.append(f)
    require(sum(len(f['sourceNpcEntityIds']) for f in result)==748,'source_npc_total')
    require(sum(len(f['sourceMonsterEntityIds']) for f in result)==6097,'source_monster_total')
    require(sum(len(f['sourcePortalSpawnIds']) for f in result)==78,'source_portal_total')
    require(sum(len(f['eligibleEntityIds']) for f in result)==6088,'eligible_total')
    require(sum(len(f['readonlyEntityIds']) for f in result)==9,'readonly_total')
    require(sum(len(f['respawnEntityIds']) for f in result)==6077,'respawn_total')
    return result

def generate():
    catalog,population,registry,pins,inputs=load_inputs();maps=derive(catalog,population,registry);cache={};closures=[]
    for row in [x for x in catalog['maps'] if x['clientMapId'] in MAP_IDS]:
        c=scene_closure(row,pins,cache);closures.append(c);print('scene closure PASS',row['clientMapId'],c['textureCount'],flush=True)
    for m,c in zip(maps,closures):m['resourceClosureSha256']=c['closureSha256'];m['navigationSha256']=c['navigationSha256']
    fixture=dict(schema='NEW-all31-independent-source-coverage-v1',inputs=inputs,mapIds=MAP_IDS,nativeMapCount=29,newPointRoadMapIds=[168,170],sourceMonsterZeroMapIds=[m['mapId'] for m in maps if not m['sourceMonsterEntityIds']],eligibleZeroMapIds=[m['mapId'] for m in maps if not m['eligibleEntityIds']],totals=dict(sourceNpc=748,sourceMonster=6097,sourcePortal=78,newGuide=31,eligible=6088,readonly=9,autoRespawn=6077,neverRespawnEligible=11),maps=maps,limitations=['Retained rows are NEW one-row-one-entity configuration; not full original GS/dynamic spawn authority.','Zero retained monsters does not establish an originally empty map.','Static physical resource closure does not establish engine import, actual scene mounting, movement, pixels or gameplay acceptance.','168/170 are explicit NEW source-road point-agent radius0 modes, not recovered native navigation.','Portal destination presence does not authorize travel: live server scope, contact and path admission remain mandatory.','Known unstaged NPC bodies use existing explicit Wulai fallback; absent staging is not absent original source.'])
    write(OUT/'expected-coverage.json',fixture)
    unique={v['resource']:v for c in closures for v in c['files']}
    write(OUT/'resource-closure.json',dict(status='PASS_STATIC_PHYSICAL_DEPENDENCIES',integrationManifestSha256=PIN,maps=closures,uniqueConsumedFiles=len(unique),uniqueConsumedBytes=sum(v['bytes'] for v in unique.values()),engineRun=False))
    return fixture

if __name__=='__main__':generate()
