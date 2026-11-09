#!/usr/bin/env python3
"""Recover pinned map518 source navigation, never install/open a runtime map."""
import argparse, collections, hashlib, importlib.util, json, pathlib
ROOT=pathlib.Path(__file__).resolve().parents[2]
REVISION='80d85636b0cd82bd5f334a2a6a360f507f4abdb7'
SCENE='scene_scenes_10518_tianlao.bundle'
SHADER='37b79cc81a4f760e00a53924468da54a_unitybuiltinshaders.bundle'
PINS={SCENE:(593839,'57de9d86c141cc45e5c73c85a8c6688926d92b307b4600241ada0520b3abe882'),
      SHADER:(125978,'225c8109be59b85790b1415d9ec4c97dc7e7ce6716b298807893d0ae924bf948')}
def require(ok,why):
    if not ok: raise ValueError(why)
def verify(path,size,digest):
    require(path.stat().st_size==size,'source_size')
    with path.open('rb') as f:data=f.read(size+1)
    require(len(data)==size and hashlib.sha256(data).hexdigest()==digest,'source_sha256')
    require(data.startswith(b'UnityFS\0'),'not_bundle')
    return data
def recover(folder):
    import UnityPy
    require(UnityPy.__version__=='1.25.4','decoder_version')
    # Only exact reviewed inputs; do not auto-load unrelated directory contents.
    inputs={name:verify(folder/name,*pin) for name,pin in PINS.items()}
    env=UnityPy.load(*inputs.values())
    require(list(env.container)==['Assets/AssetUse/Scene/10518_tianlao.unity'],'scene_identity')
    require(all(f.unity_version=='2019.4.40f1' and f.header.version==21 for f in env.assets),'serialized_schema')
    objects=list(env.objects)
    navs=[o for o in objects if o.type.name=='NavMeshData'];settings=[o for o in objects if o.type.name=='NavMeshSettings']
    require(len(navs)==len(settings)==1,'navigation_ownership_count')
    nav=navs[0];owner=settings[0].read().m_NavMeshData.deref()
    require(owner.path_id==nav.path_id and owner.assets_file is nav.assets_file,'navigation_pointer')
    tree=nav.read_typetree()
    require(tree['m_Rotation']==dict(x=0.,y=0.,z=0.,w=1.) and tree['m_Position']==dict(x=0.,y=0.,z=0.),'navigation_transform')
    require(not tree['m_Heightmaps'] and not tree['m_HeightMeshes'] and not tree['m_OffMeshLinks'],'unsupported_navigation_semantics')
    require(0<len(tree['m_NavMeshTiles'])<=1000,'tile_budget')
    spec=importlib.util.spec_from_file_location('native',ROOT/'tools/convert_native_navigation.py');native=importlib.util.module_from_spec(spec);spec.loader.exec_module(native)
    tiles=[native.read_tile(bytes(tile['m_MeshData'])) for tile in tree['m_NavMeshTiles']]
    build=tree['m_NavMeshBuildSettings'];raw=nav.get_raw_data()
    asset=dict(tiles=tiles,unity=nav.assets_file.unity_version,sourceSha256=hashlib.sha256(raw).hexdigest(),
       agent=dict(type=build['agentTypeID'],radius=build['agentRadius'],height=build['agentHeight'],slope=build['agentSlope'],climb=build['agentClimb']))
    result=native.export_navigation(asset)
    # That shared geometry exporter defaults to the older standalone-asset provenance.
    # Replace it explicitly: this raw object is from a v21 Android scene bundle.
    result['source']=dict(repository='balbalbal-tech/jx2Res',commit=REVISION,bundleSha256=PINS[SCENE][1],
        sha256=asset['sourceSha256'],sha256Scope='NavMeshData raw object bytes, not standalone asset',
        unity=asset['unity'],serializedVersion=21,tileVersion=16,serializedFile=nav.assets_file.name,pathId=nav.path_id,
        ownerSerializedFile=settings[0].assets_file.name,ownerPathId=settings[0].path_id)
    result['recovery']=dict(clientMapId=518,sceneResource='10518_tianlao',status='SOURCE_ONLY_NOT_INSTALLED_NOT_OPEN',
        decoder='UnityPy 1.25.4 + existing validated VAND16 geometry decoder',
        sceneObjectCounts=dict(sorted(collections.Counter(o.type.name for o in objects).items())),
        buildSettings=build,sourceBounds=tree['m_SourceBounds'],sourceTransform=dict(rotation=tree['m_Rotation'],position=tree['m_Position']))
    require(all(0<=i<len(result['vertices'])//2 for i in result['indices']),'export_indices')
    return result
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--input',type=pathlib.Path,default=pathlib.Path(__file__).parent/'input');p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args()
    data=recover(a.input);a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(data,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False)+'\n')
    print(json.dumps({'status':data['recovery']['status'],'statistics':data['statistics'],'bounds':data['bounds'],'source':data['source']},ensure_ascii=False))
