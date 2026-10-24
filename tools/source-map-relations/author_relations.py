#!/usr/bin/env python3
"""Pinned original Unity map relations and non-authoritative GS name candidates.
Configuration authoring only. Reuses the published declarative worlddb decoder.
"""
import argparse
import gzip
import hashlib
import importlib.util
import io
import json
from pathlib import Path
import sys
import tempfile

UNITY = '10997606fbcb870f23762487239e6a5fa9f7db72'
GS = '5988037fa7f800370581c30c23d3b12a37655a9c'
WORLD = '53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
MAPS = 'cfe12c12aaf22273f53cfca03dc042b0bfaa38b4f0d9ad18364e5cef4e2c94da'
DECODER = '55d4d00c5d26bab549cc598d2a311576e3bec233'
PINS = {
 'MapInfo':'be88d3d8633bfab0253d4fe7ac286fc9d658f87b',
 'SceneInfo':'a8591d03094545f289b90efbd6becc2e7f41addd',
 'MapZone':'1e4d7d345c00cdf2ea149de8b99f189f791d5ce3',
 'TeleportPoint':'252d588d5393a4d6758d9167a8c30c78db0d7ca8',
 'DBMgr':'e8de88bc0e9432e03b8c425c5f8c4f4f3fe02847',
 'GameTime':'bcd505767b225961ea42928eace2cdd0a2ded9cf'}
TABLES = {'map_info':189,'scene_info':189,'map_zone':106,'teleport_point':652}
MAX_GZIP = 2 * 1024 * 1024
MAX_JSON = 16 * 1024 * 1024


def read(path, limit):
    with Path(path).open('rb') as f:
        data = f.read(limit + 1)
    if len(data) > limit:
        raise ValueError('input byte budget exceeded')
    return data


def sha(data):
    return hashlib.sha256(data).hexdigest()


def blob(data):
    return hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest()


def unique(pairs):
    result = {}
    for k,v in pairs:
        if k in result:
            raise ValueError('duplicate JSON field: ' + k)
        result[k] = v
    return result


def json_read(data):
    return json.loads(data, object_pairs_hook=unique,
        parse_constant=lambda v: (_ for _ in ()).throw(ValueError('non-finite JSON')))


def unpack(data):
    with gzip.GzipFile(fileobj=io.BytesIO(data)) as f:
        decoded = f.read(MAX_JSON + 1)
    if len(decoded) > MAX_JSON:
        raise ValueError('decoded byte budget exceeded')
    return decoded


def encode(value):
    raw = (json.dumps(value,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False)+'\n').encode()
    if len(raw)>MAX_JSON:
        raise ValueError('output budget exceeded')
    target=io.BytesIO()
    with gzip.GzipFile(filename='',mode='wb',fileobj=target,compresslevel=9,mtime=0) as f:
        f.write(raw)
    data=target.getvalue()
    if len(data)>MAX_GZIP:
        raise ValueError('compressed output budget exceeded')
    return data


def derive(decoder_path, source_root, world_path, maps_path):
    decoder_bytes=read(decoder_path,128*1024)
    if blob(decoder_bytes)!=DECODER:
        raise ValueError('declarative decoder pin mismatch')
    world=read(world_path,4*1024*1024)
    if sha(world)!=WORLD:
        raise ValueError('worlddb pin mismatch')
    map_bytes=read(maps_path,MAX_GZIP)
    if sha(map_bytes)!=MAPS:
        raise ValueError('published GS map authoring catalog pin mismatch')
    gs_maps=json_read(unpack(map_bytes))
    if gs_maps['sourceRevisionSha1']!=GS or len(gs_maps['maps'])!=693:
        raise ValueError('GS catalog revision/count mismatch')
    # Parse only the exact pinned source bodies, never unrelated checkout classes.
    with tempfile.TemporaryDirectory(prefix='map-relations-schema-') as td:
        root=Path(td)
        for name,pin in PINS.items():
            relative='Assets/Scripts/Assembly-CSharp/'+('Core/' if name=='GameTime' else 'Data/')+name+'.cs'
            body=read(Path(source_root)/relative,128*1024)
            if blob(body)!=pin:
                raise ValueError('schema pin mismatch: '+relative)
            target=root/relative; target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(body)
        # Load the verified snapshot, not a path that could change after verification.
        decoder_target=root/'decode_unity_worlddb.py';decoder_target.write_bytes(decoder_bytes)
        spec=importlib.util.spec_from_file_location('pinned_unity_map_decoder',decoder_target)
        module=importlib.util.module_from_spec(spec);sys.modules[spec.name]=module;spec.loader.exec_module(module)
        schemas=module.Schemas(root);tables={};evidence=[]
        for block in module.indexed_blocks(world):
            name=block['name']
            if name not in TABLES: continue
            rows,receipt=module.decode_table(block['data'],schemas.tables[name],schemas,name)
            if len(rows)!=TABLES[name] or name in tables:
                raise ValueError('table count or uniqueness mismatch: '+name)
            tables[name]=rows
            evidence.append({'table':name,'offset':block['offset'],'storedSha256':sha(block['data']),**receipt})
    if set(tables)!=set(TABLES):
        raise ValueError('missing table')
    clients={x['Id']:x for x in tables['map_info']};scenes={x['sceneId']:x for x in tables['scene_info']}
    for x in clients.values():
        if x['sceneId'] not in scenes: raise ValueError('dangling scene key')
    for name in ('map_zone','teleport_point'):
        if any(x['map_id'] not in clients for x in tables[name]):
            raise ValueError('dangling original client map key: '+name)
    common={'version':1,'unityRepository':'balbalbal-tech/jianxia2','unityRevisionSha1':UNITY,
        'worlddbSha256':WORLD,'sourceGsRevisionSha1':GS,'runtimeActivation':False,
        'gsForeignKeyProven':False,'nativeProjection':None,'physicalSceneAssetVerified':False}
    graph={**common,'kind':'NEW-original-unity-map-relations-v1','sourceSchemaGitBlobs':PINS,
        'tableEvidence':sorted(evidence,key=lambda x:x['table']),
        'maps':[{'clientMapId':i,'originalMap':x,'originalScene':scenes[x['sceneId']],
                 'resourceAddress':scenes[x['sceneId']]['strSceneFile'],
                 'gsMapKey':None,'originalNativeFootprint':None}
                for i,x in sorted(clients.items())],
        'teleportPoints':sorted(tables['teleport_point'],key=lambda x:x['Id']),
        'zones':sorted(tables['map_zone'],key=lambda x:x['Id'])}
    names={}
    for x in clients.values(): names.setdefault(x['strName'],[]).append(x['Id'])
    candidates=[]
    for x in gs_maps['maps']:
        ids=sorted(names.get(x['sourceStem'].split('\\')[-1],[]))
        if ids:
            candidates.append({'sourceMapKey':x['key'],'sourceGsMapId':x['sourceGsMapId'],
                'sourceStem':x['sourceStem'],'candidateClientMapIds':ids,
                'evidenceClass':'ExactNameOnlyNotAuthority','admitted':False,
                'missing':['cross-version-key','native-to-client-projection','navigation-pin','fresh-entry']})
    candidates.sort(key=lambda x:x['sourceGsMapId'])
    proposal={**common,'kind':'NEW-blocked-gs-unity-map-candidates-v1',
        'gsCatalogSha256':MAPS,'sourceMapCount':693,'clientMapCount':len(clients),
        'candidateSourceMapCount':len(candidates),'newAdmittedMappings':0,'candidates':candidates,
        'noExactNameCandidateGsMapIds':sorted(x['sourceGsMapId'] for x in gs_maps['maps'] if not names.get(x['sourceStem'].split('\\')[-1])),
        'numericIdOverlapIsNotEvidence':[{'sourceGsMapId':x['sourceGsMapId'],'gsStem':x['sourceStem'],
            'unityName':clients[x['sourceGsMapId']]['strName']}
            for x in sorted(gs_maps['maps'],key=lambda x:x['sourceGsMapId']) if x['sourceGsMapId'] in clients]}
    return {'client-relations.v1.json.gz':graph,'blocked-candidates.v1.json.gz':proposal}


def consume(path,expected):
    """Strict authoring import: no activation; exact re-derived source semantics."""
    data=read(path,MAX_GZIP)
    actual=json_read(unpack(data))
    if actual!=expected or data!=encode(expected):
        raise ValueError('configuration differs from pinned source derivation')
    return actual


def main():
    if len(sys.argv) > 1 and sys.argv[1] == 'query':
        # The read-only published-catalog path does not require private source locators.
        from query_configuration import main as query_main
        del sys.argv[1]
        query_main()
        return
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('command',choices=['export','verify'])
    for name in ('decoder','unity-source-root','worlddb','gs-maps','output-dir'):
        p.add_argument('--'+name,required=True,type=Path)
    args=p.parse_args()
    derived=derive(args.decoder,args.unity_source_root,args.worlddb,args.gs_maps)
    args.output_dir.mkdir(parents=True,exist_ok=True)
    receipts=[]
    for filename,value in derived.items():
        path=args.output_dir/filename
        if args.command=='export':
            with path.open('xb') as f: f.write(encode(value))
        consume(path,value)
        data=read(path,MAX_GZIP)
        receipts.append({'file':filename,'bytes':len(data),'sha256':sha(data)})
    print(json.dumps({'configurationIntegrity':'PASS','clientMaps':189,'teleportPoints':652,'zones':106,
        'nameOnlyCandidates':len(derived['blocked-candidates.v1.json.gz']['candidates']),
        'newAdmittedMappings':0,'runtimeActivation':False,'files':receipts},sort_keys=True))

if __name__=='__main__': main()

