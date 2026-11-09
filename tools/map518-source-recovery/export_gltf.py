#!/usr/bin/env python3
"""Build static engine-import resources. Does not install a runtime map."""
import argparse,base64,hashlib,json,pathlib,struct
import recover,export_render

def require(ok,why):recover.require(ok,why)
def godot_matrix(matrix):
    # Column vectors: reflect both local vertices and world coordinates with D.
    d=[1,1,-1,1]
    return [matrix[row][col]*d[row]*d[col] for col in range(4) for row in range(4)]
def export(folder,output):
    import UnityPy
    components=export_render.export(folder)
    env=UnityPy.load(*(recover.verify(folder/name,*pin) for name,pin in recover.PINS.items()))
    output.mkdir(parents=True,exist_ok=True);(output/'textures').mkdir(exist_ok=True)
    binary=bytearray();views=[];accessors=[];images=[];materials=[];meshes=[];nodes=[];receipts=[]
    def accessor(values,fmt,component,kind,target,bounds=False):
        while len(binary)%4:binary.append(0)
        flat=[v for row in values for v in row] if isinstance(values[0],list) else values
        payload=struct.pack('<'+fmt*len(flat),*flat);start=len(binary);binary.extend(payload)
        views.append(dict(buffer=0,byteOffset=start,byteLength=len(payload),target=target))
        a=dict(bufferView=len(views)-1,componentType=component,count=len(values),type=kind)
        if bounds:a.update(min=[min(v[i] for v in values) for i in range(3)],max=[max(v[i] for v in values) for i in range(3)])
        accessors.append(a);return len(accessors)-1
    objects={export_render.key(o):o for o in env.objects}
    texture_ids={}
    for ident,t in sorted(components['textures'].items()):
        settings=objects[ident].read_typetree()['m_TextureSettings']
        require(settings['m_FilterMode']==1 and settings['m_WrapU']==1 and settings['m_WrapV']==1,'unsupported_texture_sampler')
        image=objects[ident].read().image.convert('RGBA');pixel_hash=hashlib.sha256(image.tobytes()).hexdigest();require(pixel_hash==t['decodedRgbaSha256'],'pixel_receipt')
        filename='textures/'+pixel_hash+'.png';path=output/filename
        image.save(path,format='PNG',compress_level=9)
        payload=path.read_bytes();receipts.append(dict(source=ident,path=filename,bytes=len(payload),sha256=hashlib.sha256(payload).hexdigest(),rgbaSha256=pixel_hash,width=image.width,height=image.height))
        texture_ids[ident]=len(images);images.append(dict(uri=filename,name=t['name']))
        # Static review approximation: original Sprites/Default is transparent,
        # unlit and double-sided. Unity sorting layers remain explicit extras.
        materials.append(dict(name=t['name'],pbrMetallicRoughness=dict(baseColorTexture=dict(index=len(images)-1),metallicFactor=0,roughnessFactor=1),alphaMode='BLEND',doubleSided=True,extensions={'KHR_materials_unlit':{}}))
    sprite_ids={}
    for ident,s in sorted(components['sprites'].items()):
        positions=[[p[0],p[1],-p[2]] for p in s['vertices']];uv=[[u,1-v] for u,v in s['uv']]
        pos=accessor(positions,'f',5126,'VEC3',34962,True);tex=accessor(uv,'f',5126,'VEC2',34962);indices=accessor(s['indices'],'H',5123,'SCALAR',34963)
        sprite_ids[ident]=len(meshes);meshes.append(dict(name=s['name'],primitives=[dict(attributes=dict(POSITION=pos,TEXCOORD_0=tex),indices=indices,material=texture_ids[s['texture']],mode=4)],extras=dict(sourceSprite=ident)))
    for r in components['renderers']:
        if not r['enabled'] or not r['activeInHierarchy']:continue
        require(not r['flipX'] and not r['flipY'] and all(v==1. for v in r['color'].values()),'unsupported_renderer_tint_or_flip')
        require(len(r['materials'])==1 and components['materials'][r['materials'][0]]['shaderName']=='Sprites/Default','unsupported_shader')
        nodes.append(dict(name=r['name']+'_'+r['id'].rsplit(':',1)[1],mesh=sprite_ids[r['sprite']],matrix=godot_matrix(r['worldMatrix']),
            extras=dict(sourceRenderer=r['id'],sourceGameObject=r['gameObject'],sortingLayerID=r['sortingLayerID'],sortingLayer=r['sortingLayer'],sortingOrder=r['sortingOrder'],spriteSortPoint=r['spriteSortPoint'])))
    gltf=dict(asset=dict(version='2.0',generator='xinWuLin pinned map518 source review exporter'),extensionsUsed=['KHR_materials_unlit'],
        scene=0,scenes=[dict(name='Tianlao518_StaticSourceReview_NOT_OPEN',nodes=list(range(len(nodes))))],nodes=nodes,meshes=meshes,materials=materials,
        textures=[dict(source=i,sampler=0) for i in range(len(images))],images=images,samplers=[dict(magFilter=9729,minFilter=9729,wrapS=33071,wrapT=33071)],
        accessors=accessors,bufferViews=views,buffers=[dict(byteLength=len(binary),uri='data:application/octet-stream;base64,'+base64.b64encode(binary).decode())],
        extras=dict(status='STATIC_ENGINE_IMPORT_RESOURCE_NOT_INSTALLED_NOT_OPEN',source=components['source'],coordinatePolicy='Unity XYZ -> engine X,Y,-Z; world matrix D*M*D in glTF column-major; UV V -> 1-V for decoded top-down PNG',
            limitations=['No animation playback; serialized initial state only.','Original sorting layers retained as extras, not implemented as engine transparent sorting.','Unlit double-sided alpha materials approximate Sprites/Default; not source pixel acceptance.','No camera, collision, navigation, gameplay, entry point or runtime installation.']))
    path=output/'tianlao518.gltf';path.write_text(json.dumps(gltf,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False)+'\n')
    receipt=dict(status=gltf['extras']['status'],sourceCommit=recover.REVISION,meshes=len(meshes),instances=len(nodes),textures=receipts,meshBufferBytes=len(binary),gltfBytes=path.stat().st_size,gltfSha256=hashlib.sha256(path.read_bytes()).hexdigest())
    (output/'manifest.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2)+'\n');return receipt
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--input',type=pathlib.Path,default=pathlib.Path(__file__).parent/'input');p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args();r=export(a.input,a.output);print(json.dumps({k:v for k,v in r.items() if k!='textures'}))
