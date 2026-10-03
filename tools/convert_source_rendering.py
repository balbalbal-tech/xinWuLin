#!/usr/bin/env python3
"""Export unflattened source renderer geometry without copying/importing textures.
Sorting is metadata, never an artificial vertex height. Source is read-only.
"""
from __future__ import annotations
import argparse, collections, functools, gzip, hashlib, json, pathlib, re
import numpy as np
from convert_maps import Converter, documents, matrix, transform, geometry, packed, rgba, vec, PIN, BUILTINS

class RenderConverter(Converter):
    def texture(self,g):
        if g not in self.tex:
            p=self.out/'textures'/f'{g}.png'
            if not p.is_file():raise ValueError('Existing converted source texture missing: '+g)
            import struct
            with p.open('rb') as f:head=f.read(24)
            if head[:8]!=b'\x89PNG\r\n\x1a\n':raise ValueError('Invalid existing PNG '+g)
            w,h=struct.unpack('>II',head[16:24]);self.tex[g]={'path':'res://assets/maps/textures/'+g+'.png','width':w,'height':h}
        return self.tex[g]
    @functools.lru_cache(None)
    def material(self,g):
        if not g or g in BUILTINS:
            return dict(shader='Sprites/Default',queue=3000,blend='alpha',zwrite=False,alphaCut=0.,tint=[1.,1.,1.,1.],vertexColor=True,uvTransform=[1,1,0,0],source='Unity built-in sprite material')
        m=self.asset(g);sg=m.get('m_Shader',{}).get('guid')
        if sg in BUILTINS:
            if m.get('m_Shader',{}).get('fileID')!=10750:raise ValueError('Unrecognized built-in material shader: '+str(m.get('m_Shader')))
            props=m.get('m_SavedProperties',{});colors={k:v for entry in props.get('m_Colors',[]) for k,v in entry.items()};queue=m.get('m_CustomRenderQueue',-1)
            return dict(shader='Sprites/Default',queue=3000 if queue<0 else queue,blend='alpha',zwrite=False,alphaCut=0.,tint=rgba(colors.get('_Color',{})),vertexColor=True,uvTransform=[1,1,0,0],source=str(self.index[g].relative_to(self.source)))
        if sg not in self.index:raise ValueError('Missing source shader: '+str(sg))
        text=self.path(sg).read_text()
        shader=re.search(r'Shader\s+"([^"]+)"',text);shader=shader[1] if shader else 'unknown'
        # Remove comments before inspecting operative shader settings.
        code=re.sub(r'//[^\n]*|/\*.*?\*/','',text,flags=re.S)
        blend=re.search(r'\bBlend\s+(\w+)\s+(\w+)',code)
        if blend is None:mode='opaque'
        elif blend.groups()==('SrcAlpha','OneMinusSrcAlpha'):mode='alpha'
        elif blend.groups()==('SrcAlpha','One'):mode='additive'
        elif blend.groups()==('One','One'):mode='additive-one'
        elif blend.groups()==('One','OneMinusSrcAlpha'):mode='premultiplied'
        else:raise ValueError('Unsupported source blend '+str(blend.groups()))
        props=m.get('m_SavedProperties',{});floats={k:v for entry in props.get('m_Floats',[]) for k,v in entry.items()};colors={k:v for entry in props.get('m_Colors',[]) for k,v in entry.items()}
        queue=m.get('m_CustomRenderQueue',-1)
        if queue<0:
            tag=re.search(r'"Queue"\s*=\s*"([^\"]+)"',code);value=tag[1] if tag else 'Geometry';q=re.fullmatch(r'(\w+)([+-]\d+)?',value)
            if not q:raise ValueError('Unsupported queue '+value)
            queue={'Background':1000,'Geometry':2000,'AlphaTest':2450,'Transparent':3000,'Overlay':4000}[q[1]]+int(q[2] or 0)
        env=next((entry['_MainTex'] for entry in props.get('m_TexEnvs',[]) if '_MainTex' in entry),{})
        scale=env.get('m_Scale',{'x':1,'y':1});offset=env.get('m_Offset',{'x':0,'y':0})
        return dict(shader=shader,queue=queue,blend=mode,zwrite=not bool(re.search(r'\bZWrite\s+Off',code)),alphaCut=float(floats.get('_AlphaCut',.5)) if re.search(r'\bclip\s*\(',code) and shader=='Unlit/AlphaShader' else 0.,tint=rgba(colors.get('_Color',{})) if '_Color' in code else [1,1,1,1],vertexColor=bool(re.search(r':\s*COLOR\b',code)),uvTransform=[scale['x'],scale['y'],offset['x'],1-scale['y']-offset['y']],source=str(self.index[g].relative_to(self.source)))
    def convert_renderers(self,path):
        docs=documents(path);go={i:d for i,(t,d) in docs.items() if t==1};trs={i:d for i,(t,d) in docs.items() if t==4};gtr={d['m_GameObject']['fileID']:i for i,d in trs.items()}
        @functools.lru_cache(None)
        def world(i):
            d=trs[i];p=d['m_Father']['fileID'];return world(p)@matrix(d) if p else matrix(d)
        @functools.lru_cache(None)
        def active(i):
            d=trs[i];p=d['m_Father']['fileID'];return bool(go[d['m_GameObject']['fileID']]['m_IsActive']) and (active(p) if p else True)
        meshes={};materials={};draws=[];anims={};frames={};warnings=[];tilecells=0
        def material_id(refs):
            guid=refs[0].get('guid') if refs else None;key=guid or 'builtin';materials[key]=self.material(guid);return key
        def mesh_id(g):
            if g not in meshes:
                v,uv,ix,tg,_=self.sprite(g);meshes[g]=dict(vertices=packed(v),uv=packed(uv),indices=packed(ix,'<i4'),texture=tg)
            return g
        animated={}
        for fid,(typ,d) in docs.items():
            if typ==95 and d.get('m_Enabled',1) and d.get('m_Controller',{}).get('guid'):
                gid=d['m_GameObject']['fileID'];clip=self.sprite_animation(d['m_Controller']['guid'])
                if clip:
                    animated[gid]=d['m_Controller']['guid'];anims[animated[gid]]=clip
                    for frame in clip['frames']:mesh_id(frame['sprite'])
        for fid,(typ,d) in docs.items():
            if typ not in (212,23):continue
            gid=d['m_GameObject']['fileID'];tr=gtr[gid]
            if not active(tr) or not d.get('m_Enabled',1):continue
            wm=world(tr);mat=material_id(d.get('m_Materials',[]));layer=self.layers.get(d.get('m_SortingLayerID',0)&0xffffffff,0)
            draw=dict(id=fid,name=go[gid]['m_Name'],layer=layer,sourceOrder=int(d.get('m_SortingOrder',0)),worldZ=float(np.float32(wm[2,3])),matrix=wm[:3].ravel().tolist(),material=mat)
            if typ==212:
                guid=d['m_Sprite'].get('guid')
                if not guid:continue
                draw.update(kind='sprite',sortPoint=d.get('m_SpriteSortPoint',0),mesh=mesh_id(guid),order=-int(np.float32(np.float32(wm[2,3])*np.float32(10))),color=rgba(d['m_Color']),flip=[d['m_FlipX'],d['m_FlipY']])
                if gid in animated:draw['animation']=animated[gid]
            else:
                mf=next((docs[c['component']['fileID']][1] for c in go[gid]['m_Component'] if docs.get(c['component']['fileID'],(0,None))[0]==33),None)
                if not mf:continue
                guid=mf['m_Mesh'].get('guid')
                if not guid or guid in BUILTINS:continue
                mg=d['m_Materials'][0].get('guid') if d.get('m_Materials') else None
                material=self.asset(mg) if mg and mg not in BUILTINS else {};props=material.get('m_SavedProperties',{})
                tex=next((entry['_MainTex']['m_Texture'].get('guid') for entry in props.get('m_TexEnvs',[]) if '_MainTex' in entry),None)
                v,uv,ix=geometry(self.asset(guid))
                if not tex or uv is None:warnings.append('Enabled mesh missing supported texture: '+str(fid));continue
                self.texture(tex);uv=uv.copy();uv[:,1]=1-uv[:,1];key=f'mesh:{guid}:{mat}'
                meshes[key]=dict(vertices=packed(v),uv=packed(uv),indices=packed(ix,'<i4'),texture=tex)
                draw.update(kind='mesh',mesh=key,order=draw['sourceOrder'],color=[1,1,1,1],flip=[0,0])
            draws.append(draw)
        grids={d['m_GameObject']['fileID']:d for t,d in docs.values() if t==156049354};renderers={d['m_GameObject']['fileID']:d for t,d in docs.values() if t==483693784}
        def matrix4(d):return np.array([[float(d.get('e'+str(r)+str(c),1 if r==c else 0)) for c in range(4)] for r in range(4)])
        for fid,(typ,tilemap) in docs.items():
            if typ!=1839735485:continue
            gid=tilemap['m_GameObject']['fileID'];tr=gtr[gid];renderer=renderers[gid]
            if not active(tr) or not renderer.get('m_Enabled',1) or not tilemap.get('m_Enabled',1):continue
            grid_id=tr
            while grid_id and trs[grid_id]['m_GameObject']['fileID'] not in grids:grid_id=trs[grid_id]['m_Father']['fileID']
            grid=grids[trs[grid_id]['m_GameObject']['fileID']]
            if grid.get('m_CellLayout',0)!=0 or grid.get('m_CellSwizzle',0)!=0:raise ValueError('Unsupported grid orientation')
            if tilemap.get('m_AnimatedTiles'):raise ValueError('Unsupported animated tilemap')
            sprites=[x['m_Data'].get('guid') for x in tilemap['m_TileSpriteArray']];matrices=[matrix4(x['m_Data']) for x in tilemap['m_TileMatrixArray']];colors=[rgba(x['m_Data']) for x in tilemap['m_TileColorArray']]
            orientation=matrix4(tilemap['m_TileOrientationMatrix']);wm=world(tr);anchor=vec(tilemap['m_TileAnchor']);step=vec(grid['m_CellSize'])+vec(grid['m_CellGap']);mat=material_id(renderer.get('m_Materials',[]));layer=self.layers.get(renderer['m_SortingLayerID']&0xffffffff,0);groups=collections.defaultdict(list)
            for cell in tilemap['m_Tiles']:
                data=cell['second'];si=data['m_TileSpriteIndex']
                if si in (-1,65535) or si>=len(sprites) or not sprites[si]:continue
                groups[(si,data['m_TileMatrixIndex'],data['m_TileColorIndex'])].append(vec(cell['first']))
            batches={}
            for (si,mi,ci),cells in sorted(groups.items()):
                sg=sprites[si];s=self.asset(sg)
                if not s['m_RD']['texture'].get('guid') and not s.get('m_AtlasRD',{}).get('texture',{}).get('guid'):continue
                sv,uv,ix,tg,_=self.sprite(sg);local=transform(sv,orientation@matrices[mi]);offsets=(np.asarray(cells)+anchor)*step
                centers=transform(offsets+transform(np.zeros((1,3)),orientation@matrices[mi])[0],wm);positions=(local[None,:,:]+offsets[:,None,:])@wm[:3,:3].T+wm[:3,3]
                chunks=np.floor(centers[:,[0,2]]/16).astype(np.int32);unique,inverse=np.unique(chunks,axis=0,return_inverse=True);color=np.asarray(rgba(tilemap['m_Color']))*np.asarray(colors[ci])
                for chunk_no,chunk in enumerate(unique):
                    choose=np.flatnonzero(inverse==chunk_no);n=len(choose);nv=len(sv);key=(tg,int(chunk[0]),int(chunk[1]));b=batches.setdefault(key,dict(v=[],uv=[],ix=[],c=[],n=0,cells=0))
                    b['v'].append(positions[choose].reshape(-1,3));b['uv'].append(np.tile(uv,(n,1)));b['ix'].append((ix[None,:]+np.arange(n)[:,None]*nv+b['n']).ravel());b['c'].append(np.tile(color,(n*nv,1)));b['n']+=n*nv;b['cells']+=n
                tilecells+=len(cells)
            for (tg,cx,cz),b in sorted(batches.items()):
                key=f'tile:{fid}:{tg}:{cx}:{cz}';meshes[key]=dict(vertices=packed(np.concatenate(b['v'])),uv=packed(np.concatenate(b['uv'])),indices=packed(np.concatenate(b['ix']),'<i4'),colors=packed(np.concatenate(b['c'])),texture=tg)
                draws.append(dict(id=fid,name=go[gid]['m_Name'],kind='tilemap',mesh=key,layer=layer,order=renderer['m_SortingOrder'],sourceOrder=renderer['m_SortingOrder'],worldZ=float(np.float32(wm[2,3])),matrix=np.eye(4)[:3].ravel().tolist(),material=mat,color=[1,1,1,1],flip=[0,0],tileCount=b['cells']))
        return dict(schemaVersion=1,sourceCommit=PIN,sourceSceneSha256=hashlib.sha256(path.read_bytes()).hexdigest(),coordinateSystem='source Unity XYZ; runtime reflection Z only; no sorting in geometry',draws=draws,meshes=meshes,materials=materials,animations=anims,statistics=dict(draws=len(draws),meshes=len(meshes),spriteRenderers=sum(d['kind']=='sprite' for d in draws),tileCells=tilecells,tilemapBatches=sum(d['kind']=='tilemap' for d in draws)),warnings=warnings)

def write_payload(path, data):
    raw=(json.dumps(data,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False)+'\n').encode()
    blob=gzip.compress(raw,compresslevel=6,mtime=0)
    if gzip.decompress(blob)!=raw:raise ValueError('Lossless gzip verification failed')
    temporary=path.with_suffix(path.suffix+'.tmp');temporary.write_bytes(blob);temporary.replace(path)

def write_manifest(root):
    results=[]
    for path in sorted(root.glob('*/rendering.json.gz')):
        blob=path.read_bytes();raw=gzip.decompress(blob);data=json.loads(raw)
        original=json.loads(path.with_name('map.json').read_text());empty=sum(item['active'] and not item['sprite'] for item in original['sprites'])
        results.append(dict(map=path.parent.name,**data['statistics'],bytes=len(blob),decodedBytes=len(raw),sha256=hashlib.sha256(blob).hexdigest(),decodedSha256=hashlib.sha256(raw).hexdigest(),sourceSceneSha256=data['sourceSceneSha256'],sourceNullSpriteRenderers=empty))
    payload=dict(schemaVersion=1,sourceCommit=PIN,compression='gzip level6 mtime0',maps=results)
    temporary=root/'source-rendering-manifest.json.tmp';temporary.write_text(json.dumps(payload,sort_keys=True,separators=(',',':'))+'\n');temporary.replace(root/'source-rendering-manifest.json')

def main():
    ap=argparse.ArgumentParser(description=__doc__);ap.add_argument('--source',type=pathlib.Path,required=True);ap.add_argument('--maps-root',type=pathlib.Path,required=True);ap.add_argument('--maps',nargs='*',default=['10001_wulingmeng']);ap.add_argument('--all',action='store_true');ap.add_argument('--manifest-only',action='store_true');args=ap.parse_args()
    if args.manifest_only:write_manifest(args.maps_root.resolve());return
    c=RenderConverter(args.source.resolve(),args.maps_root.resolve(),'hardlink')
    for path in sorted(c.out.glob('*/map.json')):
        if not args.all and path.parent.name not in args.maps:continue
        result=c.convert_renderers(c.source/'Assets/AssetUse/Scene'/f'{path.parent.name}.unity');dest=path.parent/'rendering.json.gz';write_payload(dest,result)
        summary=dict(map=path.parent.name,**result['statistics'],bytes=dest.stat().st_size,sha256=hashlib.sha256(dest.read_bytes()).hexdigest());print(json.dumps(summary),flush=True)
        c.asset.cache_clear();c.sprite.cache_clear();c.sprite_animation.cache_clear()
    write_manifest(c.out)
if __name__=='__main__':main()
