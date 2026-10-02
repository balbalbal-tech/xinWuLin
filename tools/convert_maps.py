#!/usr/bin/env python3
"""Deterministic readonly Unity YAML -> Godot 4 native mesh payload converter.
Requires Python 3, PyYAML and numpy. Source assets are never modified.
"""
from __future__ import annotations
import argparse, base64, collections, functools, hashlib, json, math, os, pathlib, re, shutil, struct, sys
import numpy as np
import yaml

VERSION=1
PIN='10997606fbcb870f23762487239e6a5fa9f7db72'
BUILTINS={'0000000deadbeef15deadf00d0000000','0000000000000000e000000000000000','0000000000000000f000000000000000','00000000000000000000000000000000'}
DOC=re.compile(r'^--- !u!(\d+) &(-?\d+)(?: stripped)?\n',re.M)
GUID=re.compile(r'guid: ([0-9a-f]{32})')

def documents(path):
    text=path.read_text(encoding='utf-8')
    text=re.sub(r'(?m)^(\s*(?:m_IndexBuffer|_typelessdata):) ([0-9a-fA-F]+)$',r'\1 "\2"',text)
    parts=DOC.split(text)
    return {int(parts[i+1]):(int(parts[i]),next(iter(yaml.load(parts[i+2],Loader=yaml.CSafeLoader).values()))) for i in range(1,len(parts),3)}

def canonical(path,data):
    path.parent.mkdir(parents=True,exist_ok=True)
    encoded=json.dumps(data,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False)+'\n'
    if path.name=='map.json' and len(encoded.encode('utf-8'))>=95_000_000:raise ValueError('Map payload exceeds 95MB; split geometry required: '+str(path))
    path.write_text(encoded,encoding='utf-8')

def vec(v,fields='xyz',default=0.):return np.array([v.get(k,default) for k in fields],dtype=np.float64)
def packed(a,typ='<f4'):return base64.b64encode(np.asarray(a,dtype=typ).tobytes()).decode('ascii')
def clean(a):return np.round(np.asarray(a,dtype=float),6).tolist()
def rgba(c):return [float(c.get(k,1)) for k in 'rgba']

def matrix(t):
    q=vec(t['m_LocalRotation'],'xyzw');q=q/np.linalg.norm(q);x,y,z,w=q
    r=np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]])
    m=np.eye(4);m[:3,:3]=r@np.diag(vec(t['m_LocalScale']));m[:3,3]=vec(t['m_LocalPosition']);return m

def transform(v,m):return np.asarray(v)@m[:3,:3].T+m[:3,3]

# Unity vertex streams start at 16-byte aligned offsets; stream strides are maxima of channels.
def channel(vd,which):
    n=vd['m_VertexCount'];cs=vd['m_Channels'];c=cs[which]
    if not c['dimension']:return None
    sizes={0:4,1:2,2:1,3:1,4:2,5:2,6:1,7:1,8:2,9:2,10:4,11:4}
    dtypes={0:'<f4',1:'<f2',2:'u1',3:'i1',4:'<u2',5:'<i2',6:'u1',7:'i1',8:'<u2',9:'<i2',10:'<u4',11:'<i4'}
    strides={}
    for a in cs:
        if a['dimension']:strides[a['stream']]=max(strides.get(a['stream'],0),a['offset']+sizes[a['format']]*(a['dimension']&15))
    off=0
    for stream,stride in sorted(strides.items()):
        if stream==c['stream']:break
        off=(off+stride*n+15)&~15
    raw=bytes.fromhex(str(vd['_typelessdata']));dim=c['dimension']&15
    arr=np.ndarray((n,dim),dtype=dtypes[c['format']],buffer=raw,offset=off+c['offset'],strides=(strides[c['stream']],sizes[c['format']])).astype(np.float64)
    if c['format'] in [2,4]:arr/=255 if c['format']==2 else 65535
    if c['format'] in [3,5]:arr=np.maximum(arr/(127 if c['format']==3 else 32767),-1)
    return arr

def geometry(data):
    v=channel(data['m_VertexData'],0)
    ix=np.frombuffer(bytes.fromhex(str(data['m_IndexBuffer'])),dtype='<u4' if data.get('m_IndexFormat',0)==1 else '<u2').astype(np.int32)
    uv=channel(data['m_VertexData'],4)
    if len(ix)%3 or (len(ix) and int(ix.max())>=len(v)):raise ValueError('Invalid triangle index buffer')
    if not np.isfinite(v).all():raise ValueError('Nonfinite mesh vertices')
    return v,uv,ix

class Converter:
    def __init__(self,source,out,mode):
        self.source=source;self.out=out;self.mode=mode;self.index={};self.used={};self.tex={};self.hashes={}
        for p in sorted((source/'Assets').rglob('*.meta')):
            m=re.search(r'^guid: ([0-9a-f]{32})',p.read_text(errors='replace'),re.M)
            if m:self.index[m[1]]=pathlib.Path(str(p)[:-5])
        tag=next(iter(documents(source/'ProjectSettings/TagManager.asset').values()))[1]
        self.layers={int(x['uniqueID'])&0xffffffff:i for i,x in enumerate(tag['m_SortingLayers'])}

    def path(self,g):
        if g not in self.index:raise ValueError('Missing GUID '+str(g))
        p=self.index[g];self.record_source(p);return p

    def record_source(self,p):
        key=str(p.relative_to(self.source))
        if key not in self.hashes:self.hashes[key]=hashlib.sha256(p.read_bytes()).hexdigest()
        self.used[key]=self.hashes[key]

    @functools.lru_cache(maxsize=None)
    def asset(self,g):return next(iter(documents(self.path(g)).values()))[1]

    def texture(self,g):
        if g not in self.tex:
            p=self.path(g)
            with p.open('rb') as f:
                head=f.read(24)
            if head[:8]!=b'\x89PNG\r\n\x1a\n':raise ValueError('Non-PNG texture '+str(p))
            w,h=struct.unpack('>II',head[16:24]);name='textures/'+g+'.png';dst=self.out/name;dst.parent.mkdir(parents=True,exist_ok=True)
            if not dst.exists():
                if self.mode=='hardlink':os.link(p,dst)
                else:shutil.copyfile(p,dst)
            self.tex[g]={'path':'res://assets/maps/'+name,'width':w,'height':h,'source':str(p.relative_to(self.source)),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()}
        return self.tex[g]

    @functools.lru_cache(maxsize=None)
    def sprite(self,g):
        s=self.asset(g);rd=s['m_RD']
        if not rd['texture'].get('guid') and s.get('m_AtlasRD',{}).get('texture',{}).get('guid'):rd=s['m_AtlasRD']
        if not rd['texture'].get('guid'):raise ValueError('Source Sprite has no texture: '+str(g))
        v,uv,ix=geometry(rd);tg=rd['texture']['guid'];tex=self.texture(tg)
        # Exported Unity sprites have zero-filled UV channels. uvTransform stores the exact
        # original mapping from local tight-mesh vertices to uncropped texture pixels.
        ut=rd['uvTransform'];uv=np.column_stack(((v[:,0]*ut['x']+ut['y'])/tex['width'],1-(v[:,1]*ut['z']+ut['w'])/tex['height']))
        return v,uv,ix,tg,s

    def sprite_blend(self,materials):
        if not materials:return 'alpha'
        guid=materials[0].get('guid')
        if not guid or guid in BUILTINS:return 'alpha'
        material=self.asset(guid);shader=material.get('m_Shader',{}).get('guid')
        if shader in self.index:
            text=self.path(shader).read_text(errors='replace')
            if re.search(r'Blend\s+(?:SrcAlpha|One)\s+One(?:\s|$)',text):return 'additive'
        return 'alpha'

    @functools.lru_cache(maxsize=None)
    def sprite_animation(self,controller):
        ds=documents(self.path(controller));base=next(d for t,d in ds.values() if t==91)
        machine=ds[base['m_AnimatorLayers'][0]['m_StateMachine']['fileID']][1]
        state=ds[machine['m_DefaultState']['fileID']][1];clip=state['m_Motion'].get('guid')
        if not clip:return None
        data=self.asset(clip)
        curve=next((x for x in data.get('m_PPtrCurves',[]) if x.get('attribute')=='m_Sprite' and not x.get('path')),None)
        if curve is None:return None
        frames=[{'time':float(f['time']),'sprite':f['value']['guid']} for f in curve['curve'] if f['value'].get('guid')]
        if not frames:return None
        rate=float(data.get('m_SampleRate',12));settings=data.get('m_AnimationClipSettings',{})
        duration=float(settings.get('m_StopTime',frames[-1]['time']+1/rate))
        return {'controller':controller,'clip':clip,'name':data['m_Name'],'frames':frames,'duration':duration,'loop':bool(settings.get('m_LoopTime',1)),'speed':float(state.get('m_Speed',1))}

    def augment_tilemaps(self,p,data=None,docs=None,write=True):
        """Restore every serialized Unity Tilemap cell using source sprite geometry.
        Preserve existing navigation and SpriteRenderer geometry exactly."""
        target=self.out/p.stem/'map.json'
        if data is None:data=json.loads(target.read_text())
        if docs is None:docs=documents(p)
        digest=lambda value:hashlib.sha256(json.dumps(value,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode()).hexdigest()
        before_nav=digest(data['navigation']);base_batches=[b for b in data['batches'] if b.get('sourceKind')!='tilemap']
        before_sprite=digest(base_batches);before_file=hashlib.sha256(target.read_bytes()).hexdigest() if target.exists() else None
        def projected_digest(bs):
            h=hashlib.sha256()
            for b in bs:
                h.update(b['texture'].encode());h.update(base64.b64decode(b['indices']));h.update(base64.b64decode(b['uv']));h.update(base64.b64decode(b['colors']));h.update(np.frombuffer(base64.b64decode(b['vertices']),dtype='<f4').reshape(-1,3)[:,[0,2]].tobytes())
            return h.hexdigest()
        before_projected=projected_digest(base_batches)
        old_scale=data['coordinateSystem']['orderScale'];all_tile_orders=[abs(td['m_SortingOrder']) for tt,td in docs.values() if tt==483693784]
        new_scale=min(old_scale,1.5/max([1]+all_tile_orders))
        if new_scale!=old_scale:
            for b in base_batches:
                vv=np.frombuffer(base64.b64decode(b['vertices']),dtype='<f4').reshape(-1,3).copy();vv[:,1]+=(new_scale-old_scale)*b['order'];b['vertices']=packed(vv)
            data['coordinateSystem']['orderScale']=new_scale

        self.used=dict(data['sources']);self.record_source(p)
        go={i:d for i,(t,d) in docs.items() if t==1};trs={i:d for i,(t,d) in docs.items() if t==4};gtr={d['m_GameObject']['fileID']:i for i,d in trs.items()}
        grids={d['m_GameObject']['fileID']:d for t,d in docs.values() if t==156049354}
        renderers={d['m_GameObject']['fileID']:d for t,d in docs.values() if t==483693784}
        @functools.lru_cache(None)
        def world(i):
            d=trs[i];f=d['m_Father']['fileID'];return (world(f)@matrix(d)) if f else matrix(d)
        @functools.lru_cache(None)
        def active(i):
            d=trs[i];f=d['m_Father']['fileID'];return bool(go[d['m_GameObject']['fileID']]['m_IsActive']) and (active(f) if f else True)
        def matrix4(d):return np.array([[float(d.get('e'+str(row)+str(col),1 if row==col else 0)) for col in range(4)] for row in range(4)])
        batches={};records=[];source_cells=visible_cells=null_cells=inactive_cells=unresolved_texture_cells=depth_clamped_cells=0;atlas_guids=set();sprite_guids=set();tile_asset_guids=set()
        for fid,(typ,tilemap) in docs.items():
            if typ!=1839735485:continue
            gid=tilemap['m_GameObject']['fileID'];trid=gtr[gid];renderer=renderers.get(gid)
            if renderer is None:raise ValueError('Tilemap without source renderer: '+str(fid))
            enabled=bool(tilemap.get('m_Enabled',1)) and bool(renderer.get('m_Enabled',1)) and active(trid)
            grid_id=trid
            while grid_id and trs[grid_id]['m_GameObject']['fileID'] not in grids:grid_id=trs[grid_id]['m_Father']['fileID']
            if not grid_id:raise ValueError('Tilemap without source Grid: '+str(fid))
            grid=grids[trs[grid_id]['m_GameObject']['fileID']]
            if grid.get('m_CellLayout',0)!=0 or grid.get('m_CellSwizzle',0)!=0:raise ValueError('Unsupported Grid layout/swizzle: '+str(fid))
            if tilemap.get('m_AnimatedTiles'):raise ValueError('Animated Tilemap cells need explicit conversion: '+str(fid))
            sprite_array=[x['m_Data'].get('guid') for x in tilemap['m_TileSpriteArray']]
            asset_array=[x['m_Data'].get('guid') for x in tilemap['m_TileAssetArray']]
            tile_asset_guids.update(g for g in asset_array if g in self.index)
            tile_matrix=[matrix4(x['m_Data']) for x in tilemap['m_TileMatrixArray']]
            tile_colors=[rgba(x['m_Data']) for x in tilemap['m_TileColorArray']]
            orientation=matrix4(tilemap['m_TileOrientationMatrix']);wm=world(trid);anchor=vec(tilemap['m_TileAnchor']);step=vec(grid['m_CellSize'])+vec(grid['m_CellGap'])
            layer=self.layers.get(renderer['m_SortingLayerID']&0xffffffff,0);order=renderer['m_SortingOrder'];scale=data['coordinateSystem']['orderScale']
            if abs(order*scale)>1.500001:raise ValueError('Tilemap order exceeds bounded source-layer depth: '+str(fid))
            rows=[];groups=collections.defaultdict(list);non_sprite=0
            for cell_no,cell in enumerate(tilemap['m_Tiles']):
                xyz=cell['first'];v=cell['second'];si=v['m_TileSpriteIndex'];mi=v['m_TileMatrixIndex'];ci=v['m_TileColorIndex'];oi=v['m_TileObjectToInstantiateIndex']
                rows.append([xyz['x'],xyz['y'],xyz['z'],si,mi,ci,v['m_TileIndex'],oi,v['m_AllTileFlags']])
                if oi not in (-1,65535):raise ValueError('Tile object instance needs explicit conversion: '+str(fid)+':'+str(cell_no))
                if si in (-1,65535) or si>=len(sprite_array) or not sprite_array[si]:non_sprite+=1;continue
                if enabled:groups[(si,mi,ci)].append(cell_no)
            cells=np.array(rows,dtype=np.int32).reshape(-1,9);count=len(cells);source_cells+=count
            null_cells+=non_sprite if enabled else 0;inactive_cells+=count if not enabled else 0
            converted=0;unresolved=[]
            for (si,mi,ci),cell_ids in sorted(groups.items()):
                sg=sprite_array[si];source_sprite=self.asset(sg)
                if not source_sprite['m_RD']['texture'].get('guid') and not source_sprite.get('m_AtlasRD',{}).get('texture',{}).get('guid'):
                    non_sprite+=len(cell_ids);null_cells+=len(cell_ids);unresolved_texture_cells+=len(cell_ids);self.record_source(self.index[sg])
                    for cell_no in cell_ids:unresolved.append({'cell':cells[cell_no,:3].tolist(),'sprite':sg,'spriteName':source_sprite['m_Name'],'reason':'Source Sprite render data and atlas render data both have texture fileID 0; no replacement invented','asset':asset_array[int(cells[cell_no,6])] if int(cells[cell_no,6])<len(asset_array) else None})
                    continue
                sv,uv,ix,tg,sprite=self.sprite(sg);sprite_guids.add(sg);atlas_guids.add(tg)
                if not np.isfinite(tile_matrix[mi]).all():raise ValueError('Referenced nonfinite source tile matrix: '+str(fid)+':'+str(mi))
                local=transform(sv,orientation@tile_matrix[mi]);offsets=(cells[cell_ids,:3].astype(float)+anchor)*step
                centers=transform(offsets+transform(np.zeros((1,3)),orientation@tile_matrix[mi])[0],wm)
                depth_clamped_cells+=int(np.sum(np.abs(centers[:,2])>500.))
                positions=(local[None,:,:]+offsets[:,None,:])@wm[:3,:3].T+wm[:3,3]
                chunks=np.floor(centers[:,[0,2]]/16).astype(np.int32);unique,inverse=np.unique(chunks,axis=0,return_inverse=True)
                color=np.asarray(rgba(tilemap['m_Color']))*np.asarray(tile_colors[ci])
                for chunk_no,chunk in enumerate(unique):
                    choose=np.flatnonzero(inverse==chunk_no);wv=positions[choose].copy();n=len(choose);nv=len(sv)
                    height=(layer-8)*4+order*scale-np.clip(centers[choose,2],-500.,500.)*.0001+fid*1e-10+np.asarray(cell_ids)[choose]*1e-12
                    wv[:,:,1]=height[:,None]+wv[:,:,1]*1e-6;wv[:,:,2]*=-1
                    key=(tg,layer,order,int(chunk[0]),int(chunk[1]));b=batches.setdefault(key,{'v':[],'uv':[],'i':[],'c':[],'n':0,'cells':0})
                    b['v'].append(wv.reshape(-1,3));b['uv'].append(np.tile(uv,(n,1)));b['c'].append(np.tile(color,(n*nv,1)));b['i'].append((ix[None,:]+np.arange(n)[:,None]*nv+b['n']).ravel());b['n']+=n*nv;b['cells']+=n
                converted+=len(cell_ids)
            visible_cells+=converted
            records.append({'id':fid,'gameObject':gid,'name':go[gid]['m_Name'],'active':enabled,'sourceCellCount':count,'renderedCellCount':converted,'nullSpriteCellCount':non_sprite,'unresolvedCells':unresolved,'sortingLayer':layer,'sortingOrder':order,'rendererMode':renderer.get('m_Mode',0),'rendererSortOrder':renderer.get('m_SortOrder',0),'grid':{'cellSize':clean(vec(grid['m_CellSize'])),'cellGap':clean(vec(grid['m_CellGap'])),'cellLayout':0,'cellSwizzle':0,'worldMatrix':clean(world(grid_id)[:3].ravel())},'worldMatrix':clean(wm[:3].ravel()),'tileAnchor':clean(anchor),'origin':clean(vec(tilemap['m_Origin'])),'size':clean(vec(tilemap['m_Size'])),'orientation':clean(orientation.ravel()),'spriteGuids':sprite_array,'assetGuids':asset_array,'tileMatrices':[[round(float(v),6) if np.isfinite(v) else ('NaN' if np.isnan(v) else ('Infinity' if v>0 else '-Infinity')) for v in x.ravel()] for x in tile_matrix],'tileColors':tile_colors,'color':rgba(tilemap['m_Color']),'cells':packed(cells,'<i4'),'cellStride':9,'cellFields':['x','y','z','sprite','matrix','color','asset','object','flags']})
        out=[]
        for key,b in sorted(batches.items()):
            out.append({'sourceKind':'tilemap','texture':key[0],'layer':key[1],'order':key[2],'chunk':[key[3],key[4]],'vertices':packed(np.concatenate(b['v'])),'uv':packed(np.concatenate(b['uv'])),'indices':packed(np.concatenate(b['i']),'<i4'),'colors':packed(np.concatenate(b['c'])),'vertexCount':b['n'],'tileCount':b['cells']})
        for g in sprite_guids:self.record_source(self.index[g]);self.record_source(self.index[self.sprite(g)[3]])
        for g in tile_asset_guids:self.record_source(self.index[g])
        for g in atlas_guids:data['textures'][g]=self.tex[g]
        data['batches']=base_batches+out;data['tilemaps']=records;data['sources']=dict(sorted(self.used.items()))
        data['conversion']='native-sprite-mesh-tilemap-and-scenery-animation'
        source_warning='Source Tilemap has '+str(unresolved_texture_cells)+' active cell(s) whose Sprite has no source texture; cells retained as unresolved metadata without invented replacement'
        data['warnings']=[w for w in data['warnings'] if not w.startswith('Source Tilemap has ')]
        if unresolved_texture_cells:data['warnings'].append(source_warning)
        stats=data['statistics'];stats.update(sourceTilemaps=len(records),sourceTilemapRenderers=len(renderers),sourceTileCells=source_cells,visibleTileCells=visible_cells,sourceNullTextureTileCells=unresolved_texture_cells,tileDepthClampedCells=depth_clamped_cells,nullSpriteTileCells=null_cells,inactiveTileCells=inactive_cells,nativeTilemapBatches=len(out),tilemapVertices=sum(b['vertexCount'] for b in out),activeTilemaps=sum(r['active'] for r in records),nativeBatches=len(data['batches']),vertices=sum(b['vertexCount'] for b in data['batches']),textures=len(data['textures']))
        if not depth_clamped_cells:stats.pop('tileDepthClampedCells',None)
        proof={'map':data['name'],'sourceTilemaps':len(records),'sourceTilemapRenderers':len(renderers),'sourceCells':source_cells,'renderedCells':visible_cells,'nullSpriteCells':null_cells,'sourceNullTextureCells':unresolved_texture_cells,'tileDepthClampedCells':depth_clamped_cells,'inactiveCells':inactive_cells,'newBatches':len(out),'newVertices':sum(b['vertexCount'] for b in out),'referencedTileAtlasTextures':len(atlas_guids),'beforePayloadSha256':before_file,'navigationSha256Before':before_nav,'navigationSha256After':digest(data['navigation']),'spriteGeometrySha256Before':before_sprite,'spriteGeometrySha256After':digest(base_batches),'spriteProjectedGeometrySha256Before':before_projected,'spriteProjectedGeometrySha256After':projected_digest(base_batches),'sourceOrderScaleBefore':old_scale,'sourceOrderScaleAfter':new_scale,'tileGeometrySha256':digest(out)}
        if proof['navigationSha256Before']!=proof['navigationSha256After'] or proof['spriteProjectedGeometrySha256Before']!=proof['spriteProjectedGeometrySha256After']:raise ValueError('Tilemap augmentation changed frozen navigation or projected sprite geometry')
        if source_cells!=visible_cells+null_cells+inactive_cells:raise ValueError('Tile cell accounting does not balance')
        if write:
            canonical(target,data);proof['afterPayloadSha256']=hashlib.sha256(target.read_bytes()).hexdigest();proof['payloadBytes']=target.stat().st_size
            report_path=self.out/'tilemap-conversion-report.json';report=json.loads(report_path.read_text()) if report_path.exists() else {'schemaVersion':1,'sourceCommit':PIN,'correction':'Prior payloads omitted Unity TilemapRenderer geometry; dependency closure alone did not establish visual completeness.','maps':[]}
            report['maps']=[r for r in report['maps'] if r['map']!=data['name']]+[proof];report['maps'].sort(key=lambda r:r['map']);canonical(report_path,report)
        return data,proof

    def direct_missing(self,p):
        return sorted(g for g in set(GUID.findall(p.read_text())) if g not in self.index and g not in BUILTINS)

    def convert(self,p):
        self.used={};docs=documents(p);self.used[str(p.relative_to(self.source))]=hashlib.sha256(p.read_bytes()).hexdigest()
        go={i:d for i,(t,d) in docs.items() if t==1};trs={i:d for i,(t,d) in docs.items() if t==4};gtr={d['m_GameObject']['fileID']:i for i,d in trs.items()};counts=collections.Counter(t for t,d in docs.values())
        @functools.lru_cache(maxsize=None)
        def world(i):
            d=trs[i];m=matrix(d);father=d['m_Father']['fileID'];return world(father)@m if father else m
        @functools.lru_cache(maxsize=None)
        def active(i):
            d=trs[i];a=bool(go[d['m_GameObject']['fileID']]['m_IsActive']);f=d['m_Father']['fileID'];return a and (active(f) if f else True)
        navv=[];navi=[];colliders=[];hidden=[];spritelist=[];batches={};maptextures=set();warnings=[];renderbounds=[];animations={};animation_instances=[];frame_assets={};animated_gameobjects={}
        order_scale=.3 # Canonical float32 staging; finalize_spawn bounds order depth identically for fresh/incremental runs.
        for aid,(typ,ad) in docs.items():
            if typ==95 and ad.get('m_Enabled') and ad['m_Controller'].get('guid'):
                gid=ad['m_GameObject']['fileID'];controller=ad['m_Controller']['guid']
                try:
                    anim=self.sprite_animation(controller)
                    if anim:animations[controller]=anim;animated_gameobjects[gid]=controller
                except (KeyError,ValueError,StopIteration) as e:warnings.append('Animator '+str(aid)+' retained in saved pose: '+str(e))
        def add_batch(v,uv,ix,tg,color,layer,order,pivot,stable,source_y):
            # Discrete source layer/order dominate Z sorting. Values have room for actors.
            # Source custom axis Z: lower Z is in front. Depth is visual-only; collision uses original coordinates.
            height=(layer-8)*4+order*order_scale-pivot[2]*.0001+stable*1e-10
            gv=v.copy();gv[:,2]*=-1;gv[:,1]=height+source_y*1e-6
            key=(tg,layer,order,int(math.floor(pivot[0]/16)),int(math.floor(pivot[2]/16)))
            b=batches.setdefault(key,{'v':[],'uv':[],'i':[],'c':[],'n':0})
            b['v'].append(gv);b['uv'].append(uv);b['i'].append(ix+b['n']);b['c'].append(np.tile(color,(len(v),1)));b['n']+=len(v)
            maptextures.add(tg);renderbounds.extend([v.min(0),v.max(0)])
        for fid,(typ,d) in docs.items():
            if typ not in [212,23,64,65]:continue
            gid=d['m_GameObject']['fileID'];game=go[gid];trid=gtr[gid];m=world(trid);a=active(trid) and bool(d.get('m_Enabled',1));pivot=m[:3,3]
            if typ==212:
                guid=d['m_Sprite'].get('guid');entry={'id':fid,'gameObject':gid,'name':game['m_Name'],'active':a,'sprite':guid,'matrix':clean(m[:3].ravel()),'color':rgba(d['m_Color']),'flip':[d['m_FlipX'],d['m_FlipY']],'layer':self.layers.get(d['m_SortingLayerID']&0xffffffff,0),'order':d['m_SortingOrder'],'sortPoint':d.get('m_SpriteSortPoint',0),'blend':self.sprite_blend(d.get('m_Materials',[]))};spritelist.append(entry)
                if not guid:continue
                v,uv,ix,tg,s=self.sprite(guid);v=v.copy();v[:,0]*=-1 if d['m_FlipX'] else 1;v[:,1]*=-1 if d['m_FlipY'] else 1
                if a and gid in animated_gameobjects:
                    entry['animation']=animated_gameobjects[gid];animation_instances.append(entry);wv=transform(v,m);renderbounds.extend([wv.min(0),wv.max(0)])
                elif a:
                    wv=transform(v,m);add_batch(wv,uv,ix,tg,entry['color'],entry['layer'],entry['order'],pivot,fid,wv[:,1])
            elif typ==23:
                mf=next((docs[c['component']['fileID']][1] for c in game['m_Component'] if docs.get(c['component']['fileID'],(0,None))[0]==33),None)
                record={'id':fid,'name':game['m_Name'],'active':a,'matrix':clean(m[:3].ravel()),'mesh':mf.get('m_Mesh') if mf else None,'materials':d['m_Materials']}
                if mf and mf['m_Mesh'].get('guid') not in BUILTINS and mf['m_Mesh'].get('guid'):
                    v,uv,ix=geometry(self.asset(mf['m_Mesh']['guid']));record.update(vertices=packed(v),indices=packed(ix,'<i4'))
                    if a:
                        # Render every genuine enabled source mesh; material's first main texture.
                        mg=d['m_Materials'][0].get('guid') if d['m_Materials'] else None
                        mat=self.asset(mg) if mg and mg not in BUILTINS else {}
                        envs=mat.get('m_SavedProperties',{}).get('m_TexEnvs',[]);tg=None
                        for env in envs:
                            if '_MainTex' in env:tg=env['_MainTex']['m_Texture'].get('guid');break
                        if tg and uv is not None:
                            self.texture(tg);uv=uv.copy();uv[:,1]=1-uv[:,1];wv=transform(v,m);add_batch(wv,uv,ix,tg,[1,1,1,1],6,0,pivot,fid,wv[:,1])
                        else:warnings.append('Enabled mesh '+str(fid)+' has no supported main texture; retained in meshRecords')
                hidden.append(record)
            elif typ==64:
                v,uv,ix=geometry(self.asset(d['m_Mesh']['guid']));wv=transform(v,m);co={'id':fid,'type':'mesh','name':game['m_Name'],'active':a,'trigger':bool(d['m_IsTrigger']),'vertices':clean(wv.ravel()),'indices':ix.tolist(),'sourceMesh':d['m_Mesh']['guid']};colliders.append(co)
                if a and not co['trigger']:
                    # The explicit source road collider is the click/walk plane. Do not turn invisible world boxes into obstacles.
                    if game['m_Name'].lower() in ('road','ground') or game['m_Layer']==28:
                        offset=len(navv);navv.extend(wv[:,[0,2]].tolist());navi.extend((ix+offset).tolist())
            else:colliders.append({'id':fid,'type':'box','name':game['m_Name'],'active':a,'trigger':bool(d['m_IsTrigger']),'matrix':clean(m[:3].ravel()),'center':clean(vec(d['m_Center'])),'size':clean(vec(d['m_Size']))})
        cams=[(fid,d) for fid,(t,d) in docs.items() if t==20]
        if cams:
            fid,cam=cams[0];cm=world(gtr[cam['m_GameObject']['fileID']]);camera={'position':clean(cm[:3,3]),'rotationMatrix':clean(cm[:3,:3].ravel()),'orthographic':bool(cam['orthographic']),'size':float(cam['orthographic size'])*2,'near':float(cam['near clip plane']),'far':float(cam['far clip plane'])};candidate=cm[[0,2],3]
        else:camera={'position':[0,10,0],'orthographic':True,'size':7};candidate=np.array([0.,0.])
        if p.stem=='10001_wulingmeng':candidate=np.array([0.,12.]) # New-game plaza spawn; source editor camera retained above.
        nav=np.asarray(navv);indices=np.asarray(navi,dtype=np.int32)
        if len(nav):
            tri=nav[indices.reshape(-1,3)];u=tri[:,1]-tri[:,0];v=tri[:,2]-tri[:,0];w=candidate-tri[:,0];den=u[:,0]*v[:,1]-u[:,1]*v[:,0];den=np.where(abs(den)<1e-10,np.nan,den);aa=(w[:,0]*v[:,1]-w[:,1]*v[:,0])/den;bb=(u[:,0]*w[:,1]-u[:,1]*w[:,0])/den
            spawn=candidate if np.any((aa>=0)&(bb>=0)&(aa+bb<=1)) else tri.mean(1)[np.argmin(np.sum((tri.mean(1)-candidate)**2,axis=1))]
            navigation={'kind':'source-road-collider-triangles','coordinateSystem':'unity-x-z','vertices':clean(nav.ravel()),'indices':navi,'bounds':clean([*nav.min(0),*nav.max(0)]),'spawn':clean(spawn),'sourceBinaryNavMeshDecoded':False}
        else:
            warnings.append('No explicit active road collider; authoritative walkable surface unavailable');navigation={'kind':'unavailable','vertices':[],'indices':[],'bounds':[],'spawn':clean(candidate),'sourceBinaryNavMeshDecoded':False}
        for anim in animations.values():
            for frame in anim['frames']:
                sg=frame['sprite']
                if sg not in frame_assets:
                    v,uv,ix,tg,source_sprite=self.sprite(sg);maptextures.add(tg)
                    frame_assets[sg]={'texture':tg,'vertices':packed(v),'uv':packed(uv),'indices':packed(ix,'<i4')}
        # Rebuild exact geometry provenance independently of asset-cache hit order.
        self.used={};self.record_source(p)
        self.record_source(self.source/'ProjectSettings/TagManager.asset')
        self.record_source(self.source/'ProjectSettings/GraphicsSettings.asset')
        for entry in spritelist:
            if entry['sprite']:
                self.record_source(self.index[entry['sprite']]); self.record_source(self.index[self.sprite(entry['sprite'])[3]])
        for anim in animations.values():
            self.record_source(self.index[anim['controller']]);self.record_source(self.index[anim['clip']])
        for sg in frame_assets:
            self.record_source(self.index[sg]);self.record_source(self.index[self.sprite(sg)[3]])
        for record in hidden:
            g=(record.get('mesh') or {}).get('guid')
            if g in self.index:self.record_source(self.index[g])
        for record in colliders:
            g=record.get('sourceMesh')
            if g in self.index:self.record_source(self.index[g])
        outputb=[]
        for k,b in sorted(batches.items()):
            outputb.append({'texture':k[0],'layer':k[1],'order':k[2],'chunk':[k[3],k[4]],'vertices':packed(np.concatenate(b['v'])),'uv':packed(np.concatenate(b['uv'])),'indices':packed(np.concatenate(b['i']),'<i4'),'colors':packed(np.concatenate(b['c'])),'vertexCount':b['n']})
        bounds=np.array(renderbounds)
        result={'schemaVersion':VERSION,'sourceCommit':PIN,'name':p.stem,'id':int(p.stem.split('_')[0]),'conversion':'native-geometry-and-sprite-animation','coordinateSystem':{'authoritative':'unity-x-z','godot':'x,y,-z','orderScale':order_scale,'renderDepth':'(sourceLayer-8)*4+sourceOrder*orderScale-sourcePivotZ*0.0001; visual only'},'camera':camera,'navigation':navigation,'bounds':clean([*bounds.min(0),*bounds.max(0)]) if len(bounds) else [],'batches':outputb,'animations':animations,'animationInstances':animation_instances,'spriteFrames':frame_assets,'textures':{g:self.tex[g] for g in sorted(maptextures)},'sprites':spritelist,'meshRecords':hidden,'colliders':colliders,'statistics':{'sourceSpriteRenderers':counts[212],'visibleSpriteRenderers':sum(x['active'] for x in spritelist),'sourceMeshRenderers':counts[23],'visibleMeshRenderers':sum(x['active'] for x in hidden),'sourceAnimators':counts[95],'activeSourceAnimators':sum(bool(ad.get('m_Enabled',1)) and active(gtr[ad['m_GameObject']['fileID']]) for at,ad in docs.values() if at==95),'inactiveSourceAnimators':sum(not (bool(ad.get('m_Enabled',1)) and active(gtr[ad['m_GameObject']['fileID']])) for at,ad in docs.values() if at==95),'convertedAnimatedInstances':len(animation_instances),'animationClips':len(animations),'nativeBatches':len(outputb),'vertices':sum(b['vertexCount'] for b in outputb),'textures':len(maptextures),'navigationTriangles':len(navi)//3},'limitations':['Unity binary NavMeshData is retained in source but is not decoded. Walkability uses original active road collider triangles.','Only default-state root SpriteRenderer sprite curves are played; gameplay MonoBehaviours and non-sprite animator curves are not executed.'],'warnings':warnings,'sources':dict(sorted(self.used.items()))}
        finalize_spawn(result)
        navigation=result['navigation']
        result,tile_proof=self.augment_tilemaps(p,result,docs,write=False)
        apply_reviewed_camp_spawn(result)
        canonical(self.out/p.stem/'map.json',result)
        return {'name':p.stem,'displayName':result['displayName'],'id':result['id'],'status':'converted','path':'res://assets/maps/'+p.stem+'/map.json','statistics':result['statistics'],'navigation':{k:v for k,v in navigation.items() if k not in ['vertices','indices']},'warnings':warnings,'sha256':hashlib.sha256((self.out/p.stem/'map.json').read_bytes()).hexdigest()}

DISPLAY_NAMES={10001:'武林盟',10002:'成都',10003:'成都府南',10004:'峨眉',10005:'唐门',10007:'少林',10008:'泉州府西',10009:'泉州府北',10012:'汴京',10014:'汴京府东',10022:'襄阳',10025:'泉州',10027:'五毒教',10029:'扬州',10033:'明教',10034:'丐帮',10035:'天波杨府',10036:'武当',10037:'翠烟',10038:'昆仑',10039:'汴京府南',10041:'杏花村',10067:'玉融峰',10071:'大理府',10086:'雁门关',10093:'会宁府',10105:'华山',10107:'凤翔府',10134:'武林盟·故园',10168:'胭脂小筑',10169:'天涯海角',10170:'洞房花烛',10171:'云山之巅',10513:'夺宝奇兵·准备',10514:'夺宝奇兵·一',10515:'夺宝奇兵·二',10516:'夺宝奇兵·三',10517:'成都·特别场景',10518:'天牢',10519:'胭脂小筑·婚礼',10520:'天涯海角·婚礼',10521:'洞房花烛·婚礼',10522:'云山之巅·婚礼'}

# Explicit new-game camp design after reviewing the native 29-map tour. These do
# not modify source road geometry, painted scenery, or the original editor camera.
REVIEWED_CAMP_SPAWNS={10025:[61.,49.9],10038:[82.,55.3],10071:[70.,43.]}

def apply_reviewed_camp_spawn(data):
    if data['id'] not in REVIEWED_CAMP_SPAWNS:return None
    nav=data['navigation'];spawn=np.asarray(REVIEWED_CAMP_SPAWNS[data['id']]);nv=np.asarray(nav['vertices']).reshape(-1,2);tri=nv[np.asarray(nav['indices'],dtype=int).reshape(-1,3)]
    def cross(a,b):return a[...,0]*b[...,1]-a[...,1]*b[...,0]
    tri=tri[np.abs(cross(tri[:,1]-tri[:,0],tri[:,2]-tri[:,0]))>1e-5]
    def inside(tri,p):
        if not len(tri):return False
        a=tri[:,1]-tri[:,0];b=tri[:,2]-tri[:,0];d=p-tri[:,0];den=cross(a,b);valid=np.abs(den)>1e-7;den=np.where(valid,den,1);u=cross(d,b)/den;v=cross(a,d)/den
        return bool(np.any(valid&(u>=-1e-6)&(v>=-1e-6)&(u+v<=1.000001)))
    def segment(a,b):
        intervals=[]
        for t in tri:
            sign=np.sign(cross(t[1]-t[0],t[2]-t[0]));lo=0.;hi=1.
            for u,v in zip(t,np.roll(t,-1,axis=0)):
                start=sign*cross(v-u,a-u);slope=sign*cross(v-u,b-a)
                if abs(slope)<1e-5:
                    if start< -1e-5:lo=2.;break
                    continue
                edge=(-1e-5-start)/slope
                if slope>0:lo=max(lo,edge)
                else:hi=min(hi,edge)
                if lo>hi:break
            if lo<=hi and hi>=0 and lo<=1:intervals.append((max(0.,lo),min(1.,hi)))
        covered=0.
        for lo,hi in sorted(intervals):
            if lo>covered+.0001:return False
            covered=max(covered,hi)
            if covered>=.9999:return True
        return False
    roles=['player','merchant','quest','forge'];points=spawn+np.asarray([[0,0],[-2.5,0],[2.5,0],[0,2.5]])
    samples=[p+[x,z] for p in points for x in [-.5,-.25,0,.25,.5] for z in [-.5,-.25,0,.25,.5]]
    if not all(inside(tri,p) for p in samples):raise ValueError('Reviewed camp footprint leaves navigation: '+data['name'])
    pairs=[(i,j) for i in range(4) for j in range(i+1,4)]
    if not all(segment(points[i],points[j]) for i,j in pairs):raise ValueError('Reviewed camp has an obstructed navigation segment: '+data['name'])
    # Preserve the field's nine-sample meaning, now including restored Tilemaps.
    ground_points=spawn+np.asarray([[x,z] for x in [-2.5,0,2.5] for z in [-1.75,0,1.75]]);supported=np.zeros(9,dtype=bool)
    for batch in data['batches']:
        if batch['layer']>6:continue
        v=np.frombuffer(base64.b64decode(batch['vertices']),dtype='<f4').reshape(-1,3)[:,[0,2]].astype(float);v[:,1]*=-1
        ix=np.frombuffer(base64.b64decode(batch['indices']),dtype='<i4').reshape(-1,3);bt=v[ix];low=bt.min((0,1));high=bt.max((0,1))
        for i,p in enumerate(ground_points):
            if not supported[i] and np.all(p>=low) and np.all(p<=high):supported[i]=inside(bt,p)
        if supported.all():break
    proof={'selection':'explicit new-game camp reviewed against original scenery','positions':{role:clean(p) for role,p in zip(roles,points)},'footprintHalfWidth':.5,'footprintSampleSpacing':.25,'walkableFootprintSamples':len(samples),'walkableStraightSegments':len(pairs),'visualReview':'Original decoded geometry reviewed for building/tree clearance; native rerender remains an integrated QA gate'}
    nav['spawn']=clean(spawn);nav['spawnValidatedWalkable']=True;nav['spawnGroundCoverageSamples']=int(supported.sum());nav['spawnSelection']=proof['selection'];nav['campSpawnValidation']=proof
    return proof

def finalize_spawn(data):
    """New-game names/spawns are explicit presentation, not recovered original game rules."""
    order_scale=min(.3,1.5/max([1]+[abs(x['order']) for x in data['sprites']]+[abs(b['order']) for b in data['batches']]))
    old_scale=data['coordinateSystem'].get('orderScale',.3)
    if old_scale!=order_scale:
        for batch in data['batches']:
            v=np.frombuffer(base64.b64decode(batch['vertices']),dtype='<f4').reshape(-1,3).copy()
            v[:,1]+=(order_scale-old_scale)*batch['order'];batch['vertices']=packed(v)
    data['coordinateSystem']['orderScale']=order_scale
    data['coordinateSystem']['renderDepth']='(sourceLayer-8)*4+sourceOrder*orderScale-sourcePivotZ*0.0001; visual only'
    data['displayName']=DISPLAY_NAMES.get(data['id'],data['name'])
    data['displayNameSource']='new-game display label based on source scene name'
    nav=data['navigation'];nv=np.asarray(nav['vertices']).reshape(-1,2);ni=np.asarray(nav['indices'],dtype=int).reshape(-1,3)
    if not len(ni):nav['spawnValidatedWalkable']=False;return
    nt=nv[ni]
    def inside(tri,point):
        if not len(tri):return False
        a=tri[:,1]-tri[:,0];b=tri[:,2]-tri[:,0];d=np.asarray(point)-tri[:,0];den=a[:,0]*b[:,1]-a[:,1]*b[:,0]
        valid=abs(den)>1e-7;den=np.where(valid,den,1);u=(d[:,0]*b[:,1]-d[:,1]*b[:,0])/den;v=(a[:,0]*d[:,1]-a[:,1]*d[:,0])/den
        return bool(np.any(valid&(u>=-1e-6)&(v>=-1e-6)&(u+v<=1.000001)))
    floors=[]
    for batch in data['batches']:
        if batch.get('sourceKind')=='tilemap' or batch['layer']>6 or batch['order']>0:continue
        v=np.frombuffer(base64.b64decode(batch['vertices']),dtype='<f4').reshape(-1,3)[:,[0,2]].astype(float);v[:,1]*=-1
        ix=np.frombuffer(base64.b64decode(batch['indices']),dtype='<i4').reshape(-1,3);floors.append(v[ix])
    floor=np.concatenate(floors) if floors else np.empty((0,3,2));grid=collections.defaultdict(list)
    if len(floor):
        lo=np.floor(floor.min(1)/8).astype(int);hi=np.floor(floor.max(1)/8).astype(int)
        for i in range(len(floor)):
            for x in range(lo[i,0],hi[i,0]+1):
                for z in range(lo[i,1],hi[i,1]+1):grid[(x,z)].append(i)
    grid={k:floor[v] for k,v in grid.items()}
    def covered(point):return inside(grid.get(tuple(np.floor(np.asarray(point)/8).astype(int)),[]),point)
    current=np.array(nav['spawn'],dtype=float)
    if data['id']==10001:current=np.array([0.,12.])
    offsets=np.array([[0,0],[-2.5,0],[2.5,0],[0,-1.75],[0,1.75],[-2.5,-1.75],[-2.5,1.75],[2.5,-1.75],[2.5,1.75]])
    def support(point):return sum(covered(point+off) for off in offsets)
    score=support(current) if covered(current) else 0;chosen=current
    if not inside(nt,current) or score<5:
        candidates=nt.mean(1)
        if len(floor):
            fc=floor.mean(1);fc=fc[np.argsort(np.sum((fc-current)**2,axis=1),kind='stable')[:600]];candidates=np.concatenate([candidates,fc])
        candidates=candidates[np.argsort(np.sum((candidates-current)**2,axis=1),kind='stable')]
        best=(-1,None)
        for point in candidates:
            if not covered(point) or not inside(nt,point):continue
            candidate_score=support(point)
            if candidate_score>best[0]:best=(candidate_score,point)
            if candidate_score>=5:best=(candidate_score,point);break
        if best[1] is not None:score,chosen=best
    nav['spawn']=clean(chosen);nav['spawnValidatedWalkable']=inside(nt,chosen);nav['spawnGroundCoverageSamples']=int(score)
    nav['spawnSelection']='new-game plaza' if data['id']==10001 else 'nearest source-road point with source-ground sprite support'
    if not nav['spawnValidatedWalkable']:raise ValueError('Unable to select walkable spawn for '+data['name'])
    warning='Spawn is walkable but the source scene has insufficient visible ground support; outdoor floor gaps require separate presentation work'
    data['warnings']=[w for w in data['warnings'] if w!=warning]
    if score<5:data['warnings'].append(warning)
    apply_reviewed_camp_spawn(data)


def write_manifest(out):
    """Publishable, deterministic inventory; never equates conversion with visual QA."""
    maps=[];textures={};totals=collections.Counter();degenerate=[]
    for file in sorted(out.glob('*/map.json')):
        data=json.loads(file.read_text());stats=data['statistics'];n=data['navigation']
        for batch in data['batches']:
            v=np.frombuffer(base64.b64decode(batch['vertices']),dtype='<f4').reshape(-1,3)
            uv=np.frombuffer(base64.b64decode(batch['uv']),dtype='<f4').reshape(-1,2)
            ix=np.frombuffer(base64.b64decode(batch['indices']),dtype='<i4')
            if not np.isfinite(v).all() or not np.isfinite(uv).all() or len(v)!=len(uv) or len(ix)%3 or ix.min()<0 or ix.max()>=len(v):raise ValueError('Structural validation failed: '+str(file))
        tile_records=data.get('tilemaps',[])
        if tile_records:
            total_cells=sum(r['sourceCellCount'] for r in tile_records);rendered_cells=sum(r['renderedCellCount'] for r in tile_records)
            if total_cells!=stats['sourceTileCells'] or rendered_cells!=stats['visibleTileCells']:raise ValueError('Tilemap count mismatch: '+data['name'])
            if total_cells!=rendered_cells+stats['nullSpriteTileCells']+stats['inactiveTileCells']:raise ValueError('Unaccounted source tile cells: '+data['name'])
            if sum(b.get('tileCount',0) for b in data['batches'] if b.get('sourceKind')=='tilemap')!=rendered_cells:raise ValueError('Tile batch cell count mismatch: '+data['name'])
            for record in tile_records:
                cells=np.frombuffer(base64.b64decode(record['cells']),dtype='<i4').reshape(-1,record['cellStride'])
                if len(cells)!=record['sourceCellCount']:raise ValueError('Serialized tile audit count mismatch: '+data['name'])
        for guid,frame in data.get('spriteFrames',{}).items():
            v=np.frombuffer(base64.b64decode(frame['vertices']),dtype='<f4').reshape(-1,3)
            uv=np.frombuffer(base64.b64decode(frame['uv']),dtype='<f4').reshape(-1,2)
            ix=np.frombuffer(base64.b64decode(frame['indices']),dtype='<i4')
            if not np.isfinite(v).all() or not np.isfinite(uv).all() or len(v)!=len(uv) or len(ix)%3 or ix.min()<0 or ix.max()>=len(v):raise ValueError('Animated-frame validation failed: '+guid)
            if frame['texture'] not in data['textures']:raise ValueError('Animated-frame texture missing: '+guid)
        for clip in data.get('animations',{}).values():
            times=[f['time'] for f in clip['frames']]
            if times!=sorted(times) or not np.isfinite(times).all() or clip['duration']<=0:raise ValueError('Invalid animation timing: '+clip['name'])
            if any(f['sprite'] not in data['spriteFrames'] for f in clip['frames']):raise ValueError('Animation frame missing: '+clip['name'])
        for guid,texture in data['textures'].items():
            texturefile=out/'textures'/str(guid+'.png')
            if not texturefile.is_file():raise ValueError('Missing emitted texture '+guid)
            textures[guid]={**texture,'bytes':texturefile.stat().st_size}
        nv=np.asarray(n['vertices']).reshape(-1,2);ni=np.asarray(n['indices'],dtype=int).reshape(-1,3)
        if len(ni):
            tri=nv[ni];a=tri[:,1]-tri[:,0];b=tri[:,2]-tri[:,0];bad=np.where(np.abs(a[:,0]*b[:,1]-a[:,1]*b[:,0])<1e-9)[0].tolist()
            if bad:degenerate.append({'map':data['name'],'triangles':bad,'handling':'Retain source data; navigation consumers must reject zero-area triangles'})
        source_anims=stats.get('sourceAnimators',0);active_anims=stats.get('activeSourceAnimators',source_anims);converted_anims=stats.get('convertedAnimatedInstances',0)
        maps.append({'id':data['id'],'name':data['name'],'displayName':data.get('displayName',DISPLAY_NAMES.get(data['id'],data['name'])),'payload':str(file.relative_to(out)),'sha256':hashlib.sha256(file.read_bytes()).hexdigest(),'bytes':file.stat().st_size,'conversion':data['conversion'],'tilemapConversionComplete':bool(tile_records) and stats.get('sourceTilemapRenderers')==len(tile_records) and stats.get('sourceNullTextureTileCells',0)==0,'sourceSceneryAnimators':source_anims,'activeSourceSceneryAnimators':active_anims,'convertedAnimatedInstances':converted_anims,'sceneryAnimationComplete':active_anims==converted_anims,'spawn':n['spawn'],'spawnValidatedWalkable':n.get('spawnValidatedWalkable',False),'spawnGroundCoverageSamples':n.get('spawnGroundCoverageSamples',0),'bounds':n['bounds'],'statistics':stats,'warnings':data['warnings']})
        totals.update({k:v for k,v in stats.items() if isinstance(v,int)})
    failures=json.loads((out/'failed-maps.json').read_text())['maps'] if (out/'failed-maps.json').exists() else []
    canonical(out/'conversion-manifest.json',{'schemaVersion':1,'sourceCommit':PIN,'mapCount':len(maps),'failedMapCount':len(failures),'textureCount':len(textures),'maps':maps,'failedMaps':failures,'textures':dict(sorted(textures.items())),'totals':dict(sorted(totals.items())),'degenerateSourceNavigation':degenerate,'validation':'Finite vertices/UVs, valid triangle indices, and emitted texture existence checked. Conversion is separate from integrated runtime/visual QA.','sourceNavMeshBinaryDecoded':False})


def main():
    ap=argparse.ArgumentParser(description=__doc__);ap.add_argument('--source',type=pathlib.Path,required=True);ap.add_argument('--output',type=pathlib.Path,required=True);ap.add_argument('--maps',nargs='*',default=['10001_wulingmeng']);ap.add_argument('--all',action='store_true');ap.add_argument('--finalize-existing',action='store_true');ap.add_argument('--augment-tilemaps',action='store_true');ap.add_argument('--texture-mode',choices=['hardlink','copy'],default='hardlink');args=ap.parse_args();c=Converter(args.source.resolve(),args.output.resolve(),args.texture_mode)
    scenes=sorted((c.source/'Assets/AssetUse/Scene').glob('*.unity'));catalogfile=c.out/'catalog.json';old=json.loads(catalogfile.read_text()) if catalogfile.exists() else {'schemaVersion':1,'maps':[]};results={v['name']:v for v in old['maps']}
    # Refresh summaries from immutable completed payloads so incremental runs never retain stale statistics.
    for existing in sorted(c.out.glob('*/map.json')):
        data=json.loads(existing.read_text())
        if args.finalize_existing:finalize_spawn(data);canonical(existing,data)
        navigation=data['navigation']
        results[data['name']]={'name':data['name'],'displayName':data.get('displayName',DISPLAY_NAMES.get(data['id'],data['name'])),'id':data['id'],'status':'converted' if 'animations' in data else 'converted-static','path':'res://assets/maps/'+data['name']+'/map.json','statistics':data['statistics'],'navigation':{k:v for k,v in navigation.items() if k not in ['vertices','indices']},'warnings':data['warnings'],'sha256':hashlib.sha256(existing.read_bytes()).hexdigest()}
    for p in scenes:
        missing=c.direct_missing(p)
        if missing:
            results[p.stem]={'name':p.stem,'displayName':DISPLAY_NAMES.get(int(p.stem.split('_')[0]),p.stem),'id':int(p.stem.split('_')[0]),'status':'failed-missing-source-references','missingGuids':missing};continue
        if not args.all and p.stem not in args.maps:continue
        print('Converting '+p.stem,flush=True)
        try:
            if args.augment_tilemaps:
                data,proof=c.augment_tilemaps(p);navigation=data['navigation'];r={'name':data['name'],'displayName':data.get('displayName',data['name']),'id':data['id'],'status':'converted','path':'res://assets/maps/'+data['name']+'/map.json','statistics':data['statistics'],'navigation':{k:v for k,v in navigation.items() if k not in ['vertices','indices']},'warnings':data['warnings'],'sha256':proof['afterPayloadSha256']};print(json.dumps(proof,ensure_ascii=False),flush=True)
            else:r=c.convert(p)
            results[p.stem]=r;print(json.dumps(r,ensure_ascii=False),flush=True)
        except Exception as e:
            import traceback;traceback.print_exc();results[p.stem]={'name':p.stem,'status':'failed-conversion','error':str(e)}
        canonical(catalogfile,{'schemaVersion':1,'sourceCommit':PIN,'maps':[results[k] for k in sorted(results)]})
    canonical(catalogfile,{'schemaVersion':1,'sourceCommit':PIN,'maps':[results[k] for k in sorted(results)]})
    canonical(c.out/'failed-maps.json',{'sourceCommit':PIN,'maps':[results[k] for k in sorted(results) if results[k]['status'].startswith('failed')]})
    write_manifest(c.out)

if __name__=='__main__':main()
