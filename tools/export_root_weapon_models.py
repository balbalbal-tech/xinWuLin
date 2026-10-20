#!/usr/bin/env python3
"""Exact source-backed stick/spear models; no primitive substitute or game authority.
Usage: export_root_weapon_models.py ORIGINAL_UNITY_ROOT OUTPUT_CHARACTER_DIR [--check]
ActorView's existing alpha material conversion is required (source alpha blend + cut + ZWrite).
"""
import argparse,hashlib,json,re,struct,math
from pathlib import Path
import yaml
PINS={
'Assets/Resources/wea_stick_4.prefab':'0625a0e94de71f94808b70bd780154e0e0d31495',
'Assets/Mesh/wea_stick_4.asset':'7401be09b3bd47b9cceb4824dfbf7438be547f85',
'Assets/Mesh/wea_stick_4.asset.meta':'6ad7f401845cc7ceca0f2ce785ddc17f01734ab1',
'Assets/Material/wea_stick_3_0.mat':'7427fd5973dc4b9081570bd80c0e4cc70abd39a1',
'Assets/Material/wea_stick_3_0.mat.meta':'4f60b440f2bf2adaa88bb6a4c1627b1acf87f68e',
'Assets/Texture2D/wea_stick_3_0.png':'5382bffa44b1fd6e38e7ed7206cc76c255eed7a1',
'Assets/Texture2D/wea_stick_3_0.png.meta':'7b18f0e0a20e63b5bac095f4abf1fcf2376a948a',
'Assets/Resources/wea_spear_4.prefab':'9c67845cf25a051d81d8744817d214075fbd372c',
'Assets/Mesh/wea_spear_4.asset':'18cbae299aa29805269bfeb2920e0fae09c0804e',
'Assets/Mesh/wea_spear_4.asset.meta':'93b5747600709cd372bd12e7dca4edbed491a386',
'Assets/Material/wea_spear_4.mat':'221be2064500b2ee225ad684e7a825007071d519',
'Assets/Material/wea_spear_4.mat.meta':'516211f4533a29bc50ed55ad52ce1cf82aca18ba',
'Assets/Texture2D/wea_spear_4.png':'a3fa316e9c02ef3ee42a4ec23c5a831e817cc1ff',
'Assets/Texture2D/wea_spear_4.png.meta':'65e5c1e6093025fbf5508ecd370ad45ebd2a2b9d',
'Assets/Shader/Unlit_AlphaShader.shader':'1080c57208a450bef2d28ed0991b21a614a29a2a',
'Assets/Shader/Unlit_AlphaShader.shader.meta':'d79b3e7f3ff197812adbae105dd02f353e2d2ccc'}
p=argparse.ArgumentParser();p.add_argument('source',type=Path);p.add_argument('output',type=Path);p.add_argument('--check',action='store_true');a=p.parse_args()
raw={p:(a.source/p).read_bytes() for p in PINS}
for p,b in raw.items():assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==PINS[p],p

def docs(path):return [(int(i),yaml.safe_load(s)) for i,s in re.findall(r'--- !u!\d+ &(\d+)\n(.*?)(?=--- !u!|\Z)',raw[path].decode(),re.S)]
def guid(path):return re.search(r'^guid: ([a-f0-9]+)$',raw[path+'.meta'].decode(),re.M)[1]
def write(name,b):
 p=a.output/name
 if a.check:assert p.read_bytes()==b, name+' drift'
 else:p.parent.mkdir(exist_ok=True,parents=True);p.write_bytes(b)
 return dict(path=name,bytes=len(b),sha256=hashlib.sha256(b).hexdigest())
def vec(v,axes):return [v[k] for k in axes]
results=[]
for name,materialName,nv,ni in [('wea_stick_4','wea_stick_3_0',58,138),('wea_spear_4','wea_spear_4',63,147)]:
 prefabPath='Assets/Resources/'+name+'.prefab';meshPath='Assets/Mesh/'+name+'.asset';matPath='Assets/Material/'+materialName+'.mat';pngPath='Assets/Texture2D/'+materialName+'.png'
 d=dict(docs(prefabPath)); gos={k:v['GameObject'] for k,v in d.items() if 'GameObject' in v};trs={k:v['Transform'] for k,v in d.items() if 'Transform'in v};mf=[v['MeshFilter'] for v in d.values() if 'MeshFilter'in v];mr=[v['MeshRenderer'] for v in d.values() if 'MeshRenderer'in v]
 assert len(gos)==len(trs)==2 and len(mf)==len(mr)==1 and mf[0]['m_Mesh']['guid']==guid(meshPath) and mr[0]['m_Materials']==[dict(fileID=2100000,guid=guid(matPath),type=2)]
 assert mr[0]['m_Enabled']==1 and all(g['m_IsActive']==1 for g in gos.values())
 mesh=docs(meshPath)[0][1]['Mesh'];vertices=mesh['m_VertexData'];assert vertices['m_VertexCount']==nv and mesh['m_IndexFormat']==0 and len(mesh['m_SubMeshes'])==1 and mesh['m_SubMeshes'][0]['indexCount']==ni and mesh['m_SubMeshes'][0]['topology']==0
 assert [(x['stream'],x['offset'],x['format'],x['dimension']) for x in vertices['m_Channels'][:5]]==[(0,0,0,3),(0,12,0,3),(0,24,0,4),(0,0,0,0),(0,40,0,2)]
 vb=bytes.fromhex(vertices['_typelessdata']);ib=bytes.fromhex(mesh['m_IndexBuffer']);assert len(vb)==nv*48 and len(ib)==ni*2
 v=[struct.unpack_from('<12f',vb,i*48) for i in range(nv)];idx=list(struct.unpack('<'+'H'*ni,ib));assert all(i<nv for i in idx)
 assert b''.join(struct.pack('<12f',*x) for x in v)==vb
 pos=[[r[0],r[1],-r[2]]for r in v];normal=[[r[3],r[4],-r[5]]for r in v];uv=[[r[10],1-r[11]]for r in v]
 for i in range(0,ni,3):idx[i+1],idx[i+2]=idx[i+2],idx[i+1]
 mat=docs(matPath)[0][1]['Material'];assert mat['m_Shader']['guid']==guid('Assets/Shader/Unlit_AlphaShader.shader')=='2b1303af94f41064ea580a9919128ae8'
 tex=mat['m_SavedProperties']['m_TexEnvs'][0]['_MainTex'];assert tex['m_Texture']['guid']==guid(pngPath) and tex['m_Scale']==dict(x=1,y=1) and tex['m_Offset']==dict(x=0,y=0)
 floats={k:v for row in mat['m_SavedProperties']['m_Floats']for k,v in row.items()};assert floats['_AlphaCut']==.5
 # Source shader has neither _Color nor COLOR: the retained material _Color is not applied.
 shader=raw['Assets/Shader/Unlit_AlphaShader.shader'];assert b'_Color' not in shader and b'COLOR' not in shader and b'ZWrite On' in shader and b'Blend SrcAlpha OneMinusSrcAlpha' in shader
 chunks=[b''.join(struct.pack('<3f',*p)for p in pos),b''.join(struct.pack('<3f',*p)for p in normal),b''.join(struct.pack('<2f',*p)for p in uv),struct.pack('<'+'I'*ni,*idx)]
 views=[];access=[];offset=0
 for i,b in enumerate(chunks):
  view=dict(buffer=0,byteOffset=offset,byteLength=len(b),target=34962 if i<3 else 34963)
  if i<3:view['byteStride']=[12,12,8][i]
  views.append(view);offset+=len(b)
  item=dict(bufferView=i,componentType=5126 if i<3 else 5125,count=nv if i<3 else ni,type=['VEC3','VEC3','VEC2','SCALAR'][i])
  if i==0:item.update(min=[min(v[j]for v in pos)for j in range(3)],max=[max(v[j]for v in pos)for j in range(3)])
  access.append(item)
 tid=next(k for k,t in trs.items()if t['m_Father']['fileID']==0);ordered=[tid,trs[tid]['m_Children'][0]['fileID']];nodes=[dict(name=name,children=[1])]
 for i,tid in enumerate(ordered):
  t=trs[tid];q=vec(t['m_LocalRotation'],'xyzw');norm=math.sqrt(sum(x*x for x in q));q=[-q[0]/norm,-q[1]/norm,q[2]/norm,q[3]/norm];p=vec(t['m_LocalPosition'],'xyz');p[2]=-p[2]
  node=dict(name=gos[t['m_GameObject']['fileID']]['m_Name'],translation=p,rotation=q,scale=vec(t['m_LocalScale'],'xyz'))
  if i==0:assert p==[0,0,0] and q==[0,0,0,1] and node['scale']==[1,1,1];node['children']=[2]
  else:assert t['m_GameObject']['fileID']==mf[0]['m_GameObject']['fileID'];node['mesh']=0
  nodes.append(node)
 texture='textures/'+hashlib.sha256(raw[pngPath]).hexdigest()[:16]+'.png'
 gltf=dict(asset=dict(version='2.0',generator='source-pinned-root-weapon-model-export-v1'),scene=0,scenes=[dict(nodes=[0])],nodes=nodes,
  meshes=[dict(name=name,primitives=[dict(attributes=dict(POSITION=0,NORMAL=1,TEXCOORD_0=2),indices=3,material=0)])],skins=[],
  materials=[dict(name=materialName,pbrMetallicRoughness=dict(baseColorFactor=[1,1,1,1],metallicFactor=0,roughnessFactor=1,baseColorTexture=dict(index=0)),doubleSided=True,alphaMode='MASK',alphaCutoff=.5,extensions=dict(KHR_materials_unlit={}))],
  textures=[dict(sampler=0,source=0)],images=[dict(uri=texture,name=materialName)],samplers=[dict(magFilter=9729,minFilter=9987,wrapS=10497,wrapT=10497)],accessors=access,bufferViews=views,animations=[],extensionsUsed=['KHR_materials_unlit'],buffers=[dict(byteLength=offset,uri=name+'.bin')])
 results.append(dict(model=name,vertices=nv,indices=ni,sourceMeshVertexSha256=hashlib.sha256(vb).hexdigest(),sourceMeshIndexSha256=hashlib.sha256(ib).hexdigest(),files=[write(name+'.gltf',(json.dumps(gltf,ensure_ascii=False,indent=2)+'\n').encode()),write(name+'.bin',b''.join(chunks)),write(texture,raw[pngPath])]))
print(json.dumps(dict(check=a.check,models=results),ensure_ascii=False,indent=2))
