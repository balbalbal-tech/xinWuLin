#!/usr/bin/env python3
"""Decode the pinned Unity 2021 NavMeshData (serialized v22 / VAND v16).

Read-only source; one bounded asset at a time. No Unity installation, guessed
collider navigation, asset import, texture copying, or third-party package needed.
This intentionally rejects unknown versions/layouts instead of guessing offsets.
"""
from __future__ import annotations
import argparse, collections, gzip, hashlib, json, math, pathlib, re, struct

PIN = '10997606fbcb870f23762487239e6a5fa9f7db72'
MAX_BYTES = 32 * 1024 * 1024

class DecodeError(ValueError): pass

def require(ok, message):
    if not ok: raise DecodeError(message)

def unpack(fmt, data, offset):
    require(offset >= 0 and offset + struct.calcsize(fmt) <= len(data), 'truncated ' + fmt)
    return struct.unpack_from(fmt, data, offset)

def bounded_read(path, limit, label):
    # stat is only a cheap early rejection; enforce the budget on the consumed
    # snapshot too, since a file can grow between stat and read.
    require(path.stat().st_size <= limit, label+' exceeds bounded input limit')
    with path.open('rb') as stream:
        data=stream.read(limit+1)
    require(len(data) <= limit, label+' exceeds bounded input limit')
    return data

def read_asset(path):
    return read_asset_bytes(bounded_read(path,MAX_BYTES,'asset'))

def read_asset_bytes(data):
    require(len(data) <= MAX_BYTES, 'asset exceeds bounded input limit')
    require(unpack('>I', data, 8)[0] == 22, 'unsupported serialized version')
    metadata_size, file_size, data_offset, reserved = unpack('>Iqqq', data, 20)
    require(file_size == len(data) and data[16] == 0 and reserved == 0, 'invalid v22 header')
    pos = 48; end = data.find(b'\0', pos, pos + 100)
    require(end >= pos, 'missing Unity version')
    unity = data[pos:end].decode('ascii'); pos = end + 1
    platform, tree, types = unpack('<iBi', data, pos); pos += 9
    require(unity in ('2020.3.49f1c1','2021.3.45f2c1') and tree == 1 and types == 1, 'unsupported source schema')
    class_id, stripped, script = unpack('<iBh', data, pos); pos += 7
    require(class_id == 238 and stripped == 0 and script == -1, 'not a native NavMeshData')
    type_hash = data[pos:pos+16].hex(); pos += 16
    node_count, string_size = unpack('<ii', data, pos); pos += 8
    require(0 < node_count < 1000 and 0 < string_size < 10000, 'invalid type tree bounds')
    pos += node_count * 32
    strings = data[pos:pos+string_size]; pos += string_size
    require(b'm_NavMeshTiles\0' in strings and b'm_MeshData\0' in strings, 'missing native tile schema')
    require(unpack('<i', data, pos)[0] == 0, 'unexpected type dependencies'); pos += 4
    require(unpack('<i', data, pos)[0] == 1, 'expected exactly one object'); pos += 4
    pos = (pos + 3) & ~3
    path_id, start, size, type_index = unpack('<qQIi', data, pos)
    require(path_id == 23800000 and type_index == 0 and start == 0 and data_offset + size == len(data), 'invalid object boundaries')
    require(metadata_size <= data_offset and pos + 24 <= data_offset, 'metadata overlaps object')
    # Object: flags uint32, three 12-byte editor/prefab PPtrs, aligned name.
    pos = data_offset
    require(data[pos:pos+40] == bytes(40), 'unsupported editor/prefab references')
    name_size = unpack('<i', data, pos+40)[0]; pos += 44
    require(0 < name_size < 256, 'invalid name length')
    name = data[pos:pos+name_size].decode('utf8'); pos = (pos + name_size + 3) & ~3
    tile_count = unpack('<i', data, pos)[0]; pos += 4
    require(0 < tile_count <= 100000, 'invalid tile count')
    tiles = []
    for index in range(tile_count):
        length = unpack('<i', data, pos)[0]; pos += 4
        require(72 <= length <= MAX_BYTES and pos + length + 16 <= len(data), 'invalid tile byte length')
        tile = read_tile(data[pos:pos+length]); tile['hash'] = data[(pos+length+3)&~3:((pos+length+3)&~3)+16].hex()
        tiles.append(tile); pos = ((pos + length + 3) & ~3) + 16
    # Pinned files have no heightmaps, height meshes, or off-mesh links. Reject
    # any future nonempty arrays rather than silently dropping their semantics.
    require(len(data) - pos == 132, 'unsupported height mesh/off-mesh payload')
    require(data[pos+64:pos+76] == bytes(12), 'nonempty height/off-mesh arrays')
    agent_type, radius, height, slope, climb = unpack('<i4f', data, pos)
    rotation_position = unpack('<7fi', data, len(data)-32)
    require(rotation_position == (0.,0.,0.,1.,0.,0.,0.,agent_type), 'unsupported NavMesh transform')
    return dict(name=name, unity=unity, serializedVersion=22, tileVersion=16,
                sourceSha256=hashlib.sha256(data).hexdigest(), typeHash=type_hash,
                agent=dict(type=agent_type,radius=radius,height=height,slope=slope,climb=climb), tiles=tiles)

def read_tile(data):
    h = unpack('<11i7f', data, 0)
    magic, version, tx, tz, layer, np, nv, nd, ndv, ndt, nb = h[:11]
    require(magic == 0x444e4156 and version == 16, 'unsupported VAND tile')
    require(0 < np < 65536 and 0 < nv < 65536 and nd == np and 0 <= ndv < 100000 and ndt >= 0 and nb == np * 2, 'invalid tile counts')
    # 72 header + vertices + 32-byte polygons + 12-byte detail records +
    # detail vertices + 8-byte detail triangles + 16-byte BV records.
    expected = 72 + nv*12 + np*32 + nd*12 + ndv*12 + ndt*8 + nb*16
    require(len(data) == expected, f'invalid tile layout: {len(data)} != {expected}')
    require(all(math.isfinite(v) for v in h[11:]), 'nonfinite tile bounds')
    vertices = [list(unpack('<3f', data, 72+i*12)) for i in range(nv)]
    require(all(math.isfinite(v) for p in vertices for v in p), 'nonfinite vertex')
    polygons = []; offset = 72 + nv*12
    for i in range(np):
        values = unpack('<12HIBBH', data, offset+i*32)
        count, area, poly_type = values[13:16]
        require(3 <= count <= 6 and poly_type == 0, 'unsupported polygon type')
        indices, neighbors = list(values[:count]), list(values[6:6+count])
        require(all(v < nv for v in indices), 'polygon vertex out of range')
        require(all(n == 0 or n & 0x8000 or n <= np for n in neighbors), 'polygon neighbor out of range')
        require(all(not n & 0x8000 or n in (0x8000,0x8002,0x8004,0x8006) for n in neighbors), 'unsupported portal direction')
        area2=sum(vertices[a][0]*vertices[b][2]-vertices[b][0]*vertices[a][2] for a,b in zip(indices,indices[1:]+indices[:1]))
        require(abs(area2)>1e-8, 'degenerate native polygon')
        polygons.append(dict(vertices=indices, neighbors=neighbors, flags=values[12], area=area))
    return dict(x=tx,z=tz,layer=layer,vertices=vertices,polygons=polygons)

def export_navigation(asset):
    vertices=[]; polygons=[]; indices=[]; internals=[]; external=collections.defaultdict(list)
    for ti,tile in enumerate(asset['tiles']):
        vb,pb=len(vertices),len(polygons)
        vertices.extend([[p[0],p[2]] for p in tile['vertices']])
        for local,p in enumerate(tile['polygons']):
            ids=[vb+i for i in p['vertices']]; pi=len(polygons)
            polygons.append(dict(vertices=ids,flags=p['flags'],area=p['area'],tile=ti))
            for j in range(1,len(ids)-1):indices.extend([ids[0],ids[j],ids[j+1]])
            for j,neighbor in enumerate(p['neighbors']):
                a,b=ids[j],ids[(j+1)%len(ids)]
                if neighbor & 0x8000:
                    pa,pbpoint=vertices[a],vertices[b]
                    axis=0 if abs(pa[0]-pbpoint[0])<1e-4 else 1
                    require(abs(pa[axis]-pbpoint[axis])<1e-4,'non-axis-aligned external portal')
                    key=(axis,round((pa[axis]+pbpoint[axis])*0.5,3),tile['layer'])
                    external[key].append((pi,a,b,neighbor&7,tile['x'],tile['z']))
                elif neighbor:internals.append((pi,pb+neighbor-1,a,b))
    links={}; unmatched=0
    def link(a,b,p,q):
        if a==b:return
        key=(min(a,b),max(a,b));value=[p[0],p[1],q[0],q[1]]
        if key not in links: links[key]=value
    for a,b,p,q in internals:link(a,b,vertices[p],vertices[q])
    for group in external.values():
        for i,(a,ap,aq,side,tx,tz) in enumerate(group):
            pa,qa=vertices[ap],vertices[aq];axis=0 if abs(pa[0]-qa[0])<1e-4 else 1;other=1-axis;matched=False
            for b,bp,bq,bside,btx,btz in group:
                if (side+4)%8!=bside or abs(tx-btx)+abs(tz-btz)!=1:continue
                p,q=vertices[bp],vertices[bq]
                lo=max(min(pa[other],qa[other]),min(p[other],q[other]));hi=min(max(pa[other],qa[other]),max(p[other],q[other]))
                if hi-lo<=1e-5:continue
                u=list(pa);v=list(pa);u[other]=lo;v[other]=hi;link(a,b,u,v);matched=True
            if not matched:unmatched+=1
    return dict(kind='unity-native-navmesh-v16',vertices=[v for p in vertices for v in p],indices=indices,
                polygons=polygons,portals=[[a,b,*v] for (a,b),v in sorted(links.items())],
                bounds=[min(p[0] for p in vertices),min(p[1] for p in vertices),max(p[0] for p in vertices),max(p[1] for p in vertices)],
                source=dict(commit=PIN,sha256=asset['sourceSha256'],unity=asset['unity'],serializedVersion=22,tileVersion=16),
                agent=asset['agent'],statistics=dict(tiles=len(asset['tiles']),polygons=len(polygons),triangles=len(indices)//3,portals=len(links),unmatchedExternalEdges=unmatched))

def validated_spawn(nav, point):
    """Keep the reviewed camp unless the native bake excludes it (10027: 0.059m)."""
    vertices=nav['vertices'];best=None;best_distance=math.inf
    for polygon in nav['polygons']:
        ids=polygon['vertices'];cross=[]
        for i,j in zip(ids,ids[1:]+ids[:1]):
            a=vertices[i*2:i*2+2];b=vertices[j*2:j*2+2];dx=b[0]-a[0];dz=b[1]-a[1];length=math.hypot(dx,dz)
            cross.append(((point[0]-a[0])*dz-(point[1]-a[1])*dx)/max(length,1e-12))
            t=max(0.,min(1.,((point[0]-a[0])*dx+(point[1]-a[1])*dz)/max(length*length,1e-20)))
            p=[a[0]+t*dx,a[1]+t*dz];distance=sum((v-w)**2 for v,w in zip(point,p))
            if distance<best_distance:best_distance=distance;best=p
        if not(min(cross)<-0.0001 and max(cross)>0.0001):return point,False
    require(best is not None and best_distance<1.,'existing camp is over one unit outside native mesh; manual review required')
    return best,True

def write_json(path,data):
    path.parent.mkdir(parents=True,exist_ok=True)
    raw=(json.dumps(data,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False)+'\n').encode()
    path.write_bytes(gzip.compress(raw,compresslevel=6,mtime=0) if path.suffix=='.gz' else raw)

def configured_navigation(source, request_path, request_sha256, out):
    """Decode one pinned source asset without requiring converted scenery/map.json.

    The explicit spawn is NEW client presentation input, never a GS projection.
    No nearest-boundary repair is allowed in this path.
    """
    require(re.fullmatch(r'[0-9a-f]{64}', request_sha256 or '') is not None, 'request SHA256 required')
    raw=bounded_read(request_path,16384,'request')
    require(hashlib.sha256(raw).hexdigest()==request_sha256, 'request SHA256 mismatch')
    def unique(pairs):
        result={}
        for key,value in pairs:
            require(key not in result, 'duplicate request key: '+key)
            result[key]=value
        return result
    request=json.loads(raw,object_pairs_hook=unique)
    fields={'schemaVersion','sourceCommit','map','sceneSha256','navAsset','navAssetSha256','navMetaSha256','spawn','spawnPolicy'}
    require(isinstance(request,dict) and set(request)==fields, 'request fields')
    require(type(request['schemaVersion']) is int and request['schemaVersion']==1 and request['sourceCommit']==PIN, 'request version/source pin')
    name=request['map']
    require(isinstance(name,str) and re.fullmatch(r'[0-9]+_[a-zA-Z0-9_]+',name) is not None, 'unsafe scene name')
    nav_name=request['navAsset']
    require(isinstance(nav_name,str) and re.fullmatch(r'[a-zA-Z0-9_.-]+\.asset',nav_name) is not None, 'unsafe nav asset name')
    spawn=request['spawn']
    require(isinstance(spawn,list) and len(spawn)==2 and all(type(v) in (int,float) and math.isfinite(v) for v in spawn), 'invalid explicit spawn')
    policy=request['spawnPolicy']
    require(isinstance(policy,str) and policy.startswith('NEW-') and 4<len(policy)<=256, 'explicit NEW spawn policy required')
    require(not out.exists() and out.parent.is_dir(), 'new output directory required')
    def pinned(relative,key,limit):
        path=source/relative
        require(not path.is_symlink() and path.resolve().is_relative_to(source.resolve()), 'source path escape')
        digest=request[key]
        require(isinstance(digest,str) and re.fullmatch(r'[0-9a-f]{64}',digest) is not None, 'invalid '+key)
        data=bounded_read(path,limit,key);require(hashlib.sha256(data).hexdigest()==digest, 'source pin mismatch: '+key)
        return path,data
    scene,scene_bytes=pinned('Assets/AssetUse/Scene/'+name+'.unity','sceneSha256',64*1024*1024)
    asset,asset_bytes=pinned('Assets/NavMeshData/'+nav_name,'navAssetSha256',MAX_BYTES)
    meta,meta_bytes=pinned('Assets/NavMeshData/'+nav_name+'.meta','navMetaSha256',65536)
    guids=re.findall(rb'^guid: ([0-9a-f]{32})$',meta_bytes,re.M)
    references=re.findall(rb'm_NavMeshData: \{fileID: 23800000, guid: ([0-9a-f]{32}), type: 2\}',scene_bytes)
    require(len(guids)==1 and len(references)==1 and guids==references, 'scene/nav GUID binding mismatch')
    decoded=read_asset_bytes(asset_bytes)
    nav=export_navigation(decoded)
    checked,changed=validated_spawn(nav,spawn)
    require(not changed, 'explicit spawn outside native mesh; configuration review required')
    nav.update(spawn=checked,spawnValidatedWalkable=True,spawnSource='explicit NEW configuration validated against native polygons',spawnPolicy=policy)
    nav['source'].update(asset=str(asset.relative_to(source)),scene=str(scene.relative_to(source)),guid=guids[0].decode(),sceneSha256=request['sceneSha256'],metaSha256=request['navMetaSha256'],configurationSha256=request_sha256)
    # Reserve only after complete validation; never overwrite an existing bundle.
    out.mkdir()
    dest=out/name/'navigation.json.gz';write_json(dest,dict(schemaVersion=1,navigation=nav))
    result=dict(map=name,**nav['statistics'],sha256=hashlib.sha256(dest.read_bytes()).hexdigest(),decodedSha256=hashlib.sha256(gzip.decompress(dest.read_bytes())).hexdigest())
    write_json(out/'native-navigation-manifest.json',dict(schemaVersion=1,sourceCommit=PIN,maps=[result],totalPolygons=result['polygons'],totalTiles=result['tiles'],configurationSha256=request_sha256))
    print(json.dumps(result),flush=True)

def main():
    ap=argparse.ArgumentParser(description=__doc__);ap.add_argument('--source',type=pathlib.Path,required=True);ap.add_argument('--maps-root',type=pathlib.Path);ap.add_argument('--maps',nargs='*');ap.add_argument('--output',type=pathlib.Path);ap.add_argument('--request',type=pathlib.Path);ap.add_argument('--request-sha256');args=ap.parse_args()
    if args.request is not None:
        require(args.output is not None and args.maps_root is None and args.maps is None, 'request mode requires output and excludes maps-root/maps')
        configured_navigation(args.source.resolve(),args.request,args.request_sha256,args.output.resolve());return
    require(args.maps_root is not None and args.request_sha256 is None, 'maps-root required without request')
    source=args.source.resolve();root=args.maps_root.resolve();out=(args.output or root).resolve()
    assets={}
    for p in sorted((source/'Assets/NavMeshData').glob('*.asset.meta')):
        match=re.search(r'^guid: ([0-9a-f]{32})$',p.read_text(),re.M)
        if match:assets[match[1]]=p.with_suffix('')
    results=[]
    for path in sorted(root.glob('*/map.json')):
        if args.maps and path.parent.name not in args.maps:continue
        scene=source/'Assets/AssetUse/Scene'/f'{path.parent.name}.unity'
        match=re.search(r'm_NavMeshData: \{fileID: 23800000, guid: ([0-9a-f]{32}), type: 2\}',scene.read_text())
        require(match is not None and match[1] in assets,'missing native source reference: '+str(scene))
        asset=read_asset(assets[match[1]]);nav=export_navigation(asset)
        original_spawn=json.loads(path.read_text())['navigation']['spawn']
        spawn,changed=validated_spawn(nav,original_spawn)
        nav['spawn']=spawn;nav['spawnValidatedWalkable']=True
        nav['spawnSource']='existing camp validated against native polygons' if not changed else 'nearest native boundary to existing camp'
        if changed:nav['previousRoadSpawn']=original_spawn
        nav['source'].update(asset=str(assets[match[1]].relative_to(source)),scene=str(scene.relative_to(source)),guid=match[1])
        dest=out/path.parent.name/'navigation.json.gz';write_json(dest,dict(schemaVersion=1,navigation=nav))
        result=dict(map=path.parent.name,**nav['statistics'],sha256=hashlib.sha256(dest.read_bytes()).hexdigest());results.append(result);print(json.dumps(result),flush=True)
    # Incremental one-map repair must not erase completed-map inventory.
    results=[]
    for path in sorted(out.glob('*/navigation.json.gz')):
        decoded=gzip.decompress(path.read_bytes());nav=json.loads(decoded)['navigation']
        results.append(dict(map=path.parent.name,**nav['statistics'],sha256=hashlib.sha256(path.read_bytes()).hexdigest(),decodedSha256=hashlib.sha256(decoded).hexdigest()))
    write_json(out/'native-navigation-manifest.json',dict(schemaVersion=1,sourceCommit=PIN,maps=results,totalPolygons=sum(r['polygons'] for r in results),totalTiles=sum(r['tiles'] for r in results)))

if __name__=='__main__':main()

