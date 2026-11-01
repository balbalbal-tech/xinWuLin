#!/usr/bin/env python3
"""Exact pinned Unity1009 cosmetic asset conversion, not gameplay or a general importer."""
import argparse,hashlib,json,math,re,struct
from pathlib import Path
PINS={
 'wea_stick_4.prefab':'a2172eb7635dc724826a60767d3645b17fdaf87074a68593478fbdcd1ea2d429',
 'wea_stick_4.asset':'69c4403b067f9dcb0719c765ee5edf3537ae726386e98acd87182884d3a5fe53',
 'wea_stick_4.asset.meta':'9d748e586039f7c8d322311d3e71d247ab5b817a4ce2ea0e724de26024a43994',
 'wea_stick_3_0.mat':'59b579e010dfbcc1b35df71546f1fcf99aab1720c65995aa56f4a50aaafa4b2e',
 'wea_stick_3_0.mat.meta':'d4cce2c4b27372d5b86fb0c80b4570c1e79d146801453c7a003f9ebeace30817',
 'wea_stick_3_0.png':'81421336a796c0082ef313e0e87b51cfdf8e4978115b5ff074249d27d37a0b44',
 'wea_stick_3_0.png.meta':'773ca4e0be0904373e5cbd46c22332fecbdae49c88d8f7b1daa428de5e6470ba',
 'Unlit_AlphaShader.shader':'15c7c69e113d3f455840f47ffd6c3999ac341f7ca2a20b8dfec5b0dd97a4cc6b',
 'Unlit_AlphaShader.shader.meta':'fcc8b96ed498e4abdd43311e691fa5eaf9a33e4c90812b5ed8465ad6dc64349b'}
def require(v,label):
 if not v:raise ValueError(label)
def decode(root):
 data={n:(root/n).read_bytes() for n in PINS}
 for n,h in PINS.items():require(hashlib.sha256(data[n]).hexdigest()==h,'source_pin:'+n)
 s=data['wea_stick_4.asset'].decode();prefab=data['wea_stick_4.prefab'].decode();mat=data['wea_stick_3_0.mat'].decode()
 for body,guid,meta in [(prefab,'a06a89847d34df74a993918eae464d14','wea_stick_4.asset.meta'),(prefab,'4a1541ef7d9197e48bca13959af25af9','wea_stick_3_0.mat.meta'),(mat,'0846e2374c378184986f17d86fbc80a2','wea_stick_3_0.png.meta'),(mat,'2b1303af94f41064ea580a9919128ae8','Unlit_AlphaShader.shader.meta')]:require(guid in body and ('guid: '+guid) in data[meta].decode(),'guid_link')
 require('m_VertexCount: 58' in s and 'indexCount: 138' in s and 'm_IndexFormat: 0' in s and 'm_DataSize: 2784' in s,'mesh_shape')
 channels=[tuple(map(int,c)) for c in re.findall(r'- stream: (\d+)\s+offset: (\d+)\s+format: (\d+)\s+dimension: (\d+)',s)]
 require(len(channels)==14 and channels[:5]==[(0,0,0,3),(0,12,0,3),(0,24,0,4),(0,0,0,0),(0,40,0,2)] and all(c==(0,0,0,0) for c in channels[5:]),'mesh_channels')
 raw=bytes.fromhex(re.search(r'_typelessdata: ([0-9a-f]+)',s)[1]);require(len(raw)==2784,'vertex_bytes')
 verts=[struct.unpack_from('<12f',raw,i*48) for i in range(58)];require(all(math.isfinite(x) for v in verts for x in v),'finite_vertices')
 indices=list(struct.unpack('<138H',bytes.fromhex(re.search(r'm_IndexBuffer: ([0-9a-f]+)',s)[1])));require(max(indices)<58,'index_range')
 def vec(text,name,dim):return [float(x) for x in re.search(name+r': \{'+', '.join('[xyzw]' + r': ([^,}]+)' for _ in range(dim))+r'\}',text).groups()]
 blocks=re.split(r'--- !u!4 &\d+\n',prefab)[1:];require(len(blocks)==2,'prefab_two_transforms')
 nodes=[]
 for block in blocks:
  t=vec(block,'m_LocalPosition',3);q=vec(block,'m_LocalRotation',4);sc=vec(block,'m_LocalScale',3);norm=math.sqrt(sum(x*x for x in q));require(norm>0,'rotation_norm')
  nodes.append({'translation':[t[0],t[1],-t[2]],'rotation':[-q[0]/norm,-q[1]/norm,q[2]/norm,q[3]/norm],'scale':sc})
 require(nodes[0]['translation']==[0,0,0] and nodes[0]['rotation']==[0,0,0,1] and nodes[0]['scale']==[1,1,1],'prefab_identity_root')
 return data,verts,indices,nodes

def convert(source,output):
 data,v,ix,nodes=decode(source);buf=bytearray();views=[];access=[]
 def add(values,fmt,kind,components,target,bounds=False):
  while len(buf)%4:buf.append(0)
  start=len(buf)
  for row in values:buf.extend(struct.pack('<'+fmt*components,*row))
  views.append({'buffer':0,'byteOffset':start,'byteLength':len(buf)-start,'target':target});a={'bufferView':len(views)-1,'componentType':5126 if fmt=='f' else 5125,'count':len(values),'type':kind}
  if bounds:a.update(min=[min(row[i] for row in values) for i in range(components)],max=[max(row[i] for row in values) for i in range(components)])
  access.append(a);return len(access)-1
 pos=add([(x[0],x[1],-x[2]) for x in v],'f','VEC3',3,34962,True)
 normal=add([(x[3],x[4],-x[5]) for x in v],'f','VEC3',3,34962)
 # The source unlit shader consumes only position/UV; preserve normals for import.
 # Like the existing character exporter, omit unused tangents and use uint32 indices.
 uv=add([(x[10],1-x[11]) for x in v],'f','VEC2',2,34962)
 faces=[(ix[i],ix[i+2],ix[i+1]) for i in range(0,len(ix),3)];index=add([(x,) for f in faces for x in f],'I','SCALAR',1,34963)
 nodes[0].update(name='wea_stick_4',children=[1]);nodes[1].update(name='wea_stick_4_mesh',mesh=0)
 doc={'asset':{'version':'2.0','generator':'NEW pinned1009 Unity YAML cosmetic conversion v1'},'scene':0,'scenes':[{'nodes':[0]}],'nodes':nodes,'meshes':[{'name':'wea_stick_4','primitives':[{'attributes':{'POSITION':pos,'NORMAL':normal,'TEXCOORD_0':uv},'indices':index,'material':0,'mode':4}]}],
 'materials':[{'name':'wea_stick_3_0','extensions':{'KHR_materials_unlit':{}},'pbrMetallicRoughness':{'baseColorTexture':{'index':0},'baseColorFactor':[1,1,1,1],'metallicFactor':0,'roughnessFactor':1},'doubleSided':True,'alphaMode':'MASK','alphaCutoff':0.5}],
 'textures':[{'source':0,'sampler':0}],'images':[{'uri':'textures/81421336a796c008.png'}],'samplers':[{'magFilter':9729,'minFilter':9729,'wrapS':10497,'wrapT':10497}],'buffers':[{'uri':'wea_stick_4.bin','byteLength':len(buf)}],'bufferViews':views,'accessors':access,'extensionsUsed':['KHR_materials_unlit'],
 'extras':{'sourceRepository':'balbalbal-tech/jianxia2','sourceCommit':'10997606fbcb870f23762487239e6a5fa9f7db72','sourceUnityItem':1009,'sourceModel':4226,'sourcePins':PINS,'conversion':'Z reflection; reverse triangle winding; UV V=1-v; quaternion(-x,-y,z,w) normalized; no transform bake','materialLimit':'Source PNG alpha is entirely255; MASK(.5) equals alpha-clip for this texture. Source shader does not use serialized _Color. Cross-engine visual QA still required.','gameplayEffect':'none'}}
 output.mkdir(parents=True,exist_ok=True)
 products={'wea_stick_4.gltf':(json.dumps(doc,separators=(',',':'),ensure_ascii=False)+'\n').encode(),'wea_stick_4.bin':bytes(buf),'textures/81421336a796c008.png':data['wea_stick_3_0.png']}
 for name,b in products.items():
  target=output/name;target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(b)
 return {name:{'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest()} for name,b in products.items()}
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--source-root',type=Path,required=True);p.add_argument('--output-root',type=Path,required=True);a=p.parse_args();print(json.dumps(convert(a.source_root,a.output_root),indent=2))
