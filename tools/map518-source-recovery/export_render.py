#!/usr/bin/env python3
"""Typed source component export, not Godot scene generation or map activation."""
import argparse,collections,hashlib,json,math,pathlib,struct
import recover

def require(ok,why):recover.require(ok,why)
def key(o):return o.assets_file.name+':'+str(o.path_id)
def multiply(a,b):return [[sum(a[i][k]*b[k][j] for k in range(4)) for j in range(4)] for i in range(4)]
def matrix(t):
    x,y,z,w=[t['m_LocalRotation'][k] for k in 'xyzw'];norm=math.sqrt(x*x+y*y+z*z+w*w);require(norm>0 and math.isfinite(norm),'quaternion')
    x,y,z,w=[v/norm for v in (x,y,z,w)];scale=[t['m_LocalScale'][k] for k in 'xyz'];pos=[t['m_LocalPosition'][k] for k in 'xyz']
    r=[[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]]
    require(all(math.isfinite(v) for v in scale+pos),'transform_finite')
    return [[r[i][j]*scale[j] for j in range(3)]+[pos[i]] for i in range(3)]+[[0.,0.,0.,1.]]
def channel(data,index):
    channels=data['m_Channels'];n=data['m_VertexCount'];require(0<n<65536,'vertex_count');c=channels[index]
    require(c['format']==0 and 0<c['dimension']<=4,'float_channel_schema')
    strides={}
    for v in channels:
        if not v['dimension']:continue
        require(v['format']==0 and v['dimension']<=4,'channel_schema')
        strides[v['stream']]=max(strides.get(v['stream'],0),v['offset']+4*v['dimension'])
    offset=0
    for stream,stride in sorted(strides.items()):
        if stream==c['stream']:break
        offset=(offset+stride*n+15)&~15
    raw=bytes(data['m_DataSize']);dimension=c['dimension'];start=offset+c['offset']
    require(start+(n-1)*strides[c['stream']]+dimension*4<=len(raw),'vertex_buffer_bounds')
    values=[list(struct.unpack_from('<'+'f'*dimension,raw,start+i*strides[c['stream']])) for i in range(n)]
    require(all(math.isfinite(v) for row in values for v in row),'nonfinite_vertices')
    return values

def export(folder):
    import UnityPy
    require(UnityPy.__version__=='1.25.4','decoder_version')
    env=UnityPy.load(*(recover.verify(folder/name,*pin) for name,pin in recover.PINS.items()))
    require(list(env.container)==['Assets/AssetUse/Scene/10518_tianlao.unity'],'scene_identity')
    objects=list(env.objects);require(all(f.header.version==21 and f.unity_version=='2019.4.40f1' for f in env.assets),'schema')
    transforms={};go_transforms={};gameobjects={};world={};active={};visiting=set()
    for o in objects:
        if o.type.name=='GameObject':gameobjects[key(o)]=o.read_typetree()
        if o.type.name=='Transform':
            parsed=o.read();go=key(parsed.m_GameObject.deref());parent=key(parsed.m_Father.deref()) if parsed.m_Father.path_id else None
            require(go not in go_transforms,'duplicate_transform');go_transforms[go]=key(o)
            transforms[key(o)]=dict(gameObject=go,parent=parent,local=matrix(o.read_typetree()))
    def resolve(k):
        if k in world:return
        require(k not in visiting and k in transforms,'transform_cycle_or_missing');visiting.add(k);t=transforms[k];parent=t['parent'];local=t['local']
        if parent:resolve(parent)
        world[k]=multiply(world[parent],local) if parent else local
        active[k]=bool(gameobjects[t['gameObject']]['m_IsActive']) and (active[parent] if parent else True);visiting.remove(k)
    for k in transforms:resolve(k)
    textures={};sprites={};materials={};renderers=[];meshes=[];animators=[]
    for o in objects:
        if o.type.name=='Texture2D':
            parsed=o.read();require(0<parsed.m_Width*parsed.m_Height<=16_777_216,'texture_budget');im=parsed.image.convert('RGBA');require(im.size==(parsed.m_Width,parsed.m_Height),'decoded_dimensions')
            textures[key(o)]=dict(name=parsed.m_Name,width=im.width,height=im.height,format=parsed.m_TextureFormat,
                decodedRgbaSha256=hashlib.sha256(im.tobytes()).hexdigest(),rawObjectSha256=hashlib.sha256(o.get_raw_data()).hexdigest())
        elif o.type.name=='Sprite':
            parsed=o.read();t=o.read_typetree();rd=t['m_RD'];p=channel(rd['m_VertexData'],0);uv=channel(rd['m_VertexData'],4)
            require(all(len(v)==3 for v in p) and all(len(v)==2 for v in uv),'sprite_dimensions')
            raw=bytes(rd['m_IndexBuffer']);require(len(raw)%6==0,'triangle_indices');ix=list(struct.unpack('<'+'H'*(len(raw)//2),raw));require(all(i<len(p) for i in ix),'sprite_index_bounds')
            require(len(rd['m_SubMeshes'])==1 and rd['m_SubMeshes'][0]['topology']==0 and rd['m_SubMeshes'][0]['firstByte']==0 and rd['m_SubMeshes'][0]['indexCount']==len(ix),'submesh_schema')
            require(rd['settingsRaw']==64 and rd['downscaleMultiplier']==1.,'unhandled_sprite_packing')
            require(not parsed.m_RD.alphaTexture.path_id and not rd['secondaryTextures'] and not parsed.m_SpriteAtlas.path_id,'unhandled_sprite_texture_semantics')
            tex=key(parsed.m_RD.texture.deref());sprites[key(o)]=dict(name=t['m_Name'],texture=tex,vertices=p,sourceUv=uv,indices=ix,
                textureRect=rd['textureRect'],uvTransform=rd['uvTransform'],settingsRaw=rd['settingsRaw'],pixelsToUnits=t['m_PixelsToUnits'],pivot=t['m_Pivot'])
        elif o.type.name=='Material':
            p=o.read();t=o.read_typetree();shader=p.m_Shader.deref();st=shader.read_typetree()
            materials[key(o)]=dict(name=t['m_Name'],shader=key(shader),shaderName=st.get('m_ParsedForm',{}).get('m_Name',st.get('m_Name','')),renderQueue=t['m_CustomRenderQueue'],savedProperties=json.loads(json.dumps(t['m_SavedProperties'],allow_nan=False)))
        elif o.type.name=='SpriteRenderer':
            p=o.read();t=o.read_typetree();g=key(p.m_GameObject.deref());transform=go_transforms[g]
            require(t['m_DrawMode']==0 and t['m_MaskInteraction']==0,'unhandled_sprite_mode')
            sprite=key(p.m_Sprite.deref()) if p.m_Sprite.path_id else None
            renderers.append(dict(id=key(o),gameObject=g,transform=transform,name=gameobjects[g]['m_Name'],enabled=bool(t['m_Enabled']),activeInHierarchy=active[transform],worldMatrix=world[transform],sprite=sprite,
                materials=[key(v.deref()) if v.path_id else None for v in p.m_Materials],color=t['m_Color'],flipX=t['m_FlipX'],flipY=t['m_FlipY'],sortingLayerID=t['m_SortingLayerID'],sortingLayer=t['m_SortingLayer'],sortingOrder=t['m_SortingOrder'],spriteSortPoint=t['m_SpriteSortPoint']))
        elif o.type.name=='MeshRenderer':
            p=o.read();g=key(p.m_GameObject.deref());meshes.append(dict(id=key(o),gameObject=g,enabled=bool(p.m_Enabled),activeInHierarchy=active[go_transforms[g]]))
        elif o.type.name=='Animator':
            p=o.read();g=key(p.m_GameObject.deref());animators.append(dict(id=key(o),gameObject=g,enabled=bool(p.m_Enabled),activeInHierarchy=active[go_transforms[g]],controller=key(p.m_Controller.deref()) if p.m_Controller.path_id else None))
    require(all(v['texture'] in textures for v in sprites.values()),'missing_texture')
    for sprite in sprites.values():
        # The actual Android payload has zero UV streams, like the retained Unity
        # export. Original uvTransform maps local tight-mesh vertices to pixels.
        require(all(v==0 for pair in sprite['sourceUv'] for v in pair),'unexpected_source_uv_stream')
        tex=textures[sprite['texture']];u=sprite['uvTransform']
        require(all(math.isfinite(v) for v in u.values()),'uv_transform_finite')
        sprite['uv']=[[(v[0]*u['x']+u['y'])/tex['width'],(v[1]*u['z']+u['w'])/tex['height']] for v in sprite['vertices']]
        require(all(-1e-5<=v<=1+1e-5 for pair in sprite['uv'] for v in pair),'derived_uv_bounds')
        sprite['uvOrigin']='bottom-left, derived from original uvTransform; decoded RGBA image rows are top-down'
    require(all(r['sprite'] in sprites and all(m in materials for m in r['materials']) for r in renderers),'missing_renderer_dependency')
    require(not any(r['enabled'] and r['activeInHierarchy'] for r in meshes),'active_mesh_renderer_not_exported')
    return dict(schemaVersion=1,status='SOURCE_RENDER_COMPONENTS_NOT_INSTALLED_NOT_OPEN',source=dict(repository='balbalbal-tech/jx2Res',revision=recover.REVISION,sceneSha256=recover.PINS[recover.SCENE][1],decoder='UnityPy 1.25.4',unity='2019.4.40f1',serializedVersion=21),
        coordinateConvention='Original Unity local vertices, column-vector parent*local world matrices, derived original normalized bottom-left UVs; raw zero UVs retained separately (no engine-specific axis or texture flip applied)',
        limitations=['Animations are referenced, not evaluated or played.','Texture pixels decoded and hashed but not duplicated as PNG assets.','Materials/shaders preserved as source references, not translated into Godot shaders.','Inactive mesh renderers recorded, not converted.','No render, engine, gameplay or visual-closure acceptance.'],
        statistics=dict(transforms=len(transforms),spriteRenderers=len(renderers),activeSpriteRenderers=sum(r['enabled'] and r['activeInHierarchy'] for r in renderers),sprites=len(sprites),textures=len(textures),texturePixels=sum(t['width']*t['height'] for t in textures.values()),materials=len(materials),animators=len(animators),activeAnimators=sum(r['enabled'] and r['activeInHierarchy'] for r in animators)),
        transforms=transforms,renderers=renderers,sprites=sprites,textures=textures,materials=materials,meshRenderers=meshes,animators=animators)
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--input',type=pathlib.Path,default=pathlib.Path(__file__).parent/'input');p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args();d=export(a.input);a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(d,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False)+'\n');print(json.dumps(d['statistics']))
