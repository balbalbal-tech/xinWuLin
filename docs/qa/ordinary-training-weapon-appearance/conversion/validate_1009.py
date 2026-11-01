#!/usr/bin/env python3
"""Structural/data tests only. Does not instantiate Godot or claim rendered appearance."""
import hashlib,json,math,re,struct,tempfile,shutil
from pathlib import Path
import convert_1009 as conv
checks=0
def check(v,label):
 global checks
 if not v:raise AssertionError(label)
 checks+=1;print('PASS',label)
root=Path(__file__).resolve().parent;source=root.parent/'next-equipment-followup-audit/source';assets=root/'assets/characters'
s=(source/'wea_stick_4.asset').read_text();raw=bytes.fromhex(re.search(r'_typelessdata: ([0-9a-f]+)',s)[1]);original=[struct.unpack_from('<12f',raw,i*48) for i in range(58)];indices=list(struct.unpack('<138H',bytes.fromhex(re.search(r'm_IndexBuffer: ([0-9a-f]+)',s)[1])))
d=json.loads((assets/'wea_stick_4.gltf').read_bytes());b=(assets/'wea_stick_4.bin').read_bytes()
check(d['images']==[{'uri':'textures/81421336a796c008.png'}],'actual SourceModelLoader safe image URI')
check(d['buffers']==[{'uri':'wea_stick_4.bin','byteLength':len(b)}],'exact local buffer and length')
def read(index):
 a=d['accessors'][index];view=d['bufferViews'][a['bufferView']];fmt={5126:'f',5125:'I'}[a['componentType']];n={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4}[a['type']];size=struct.calcsize('<'+fmt*n);start=view['byteOffset'];check(start%4==0 and view['byteLength']==size*a['count'] and start+view['byteLength']<=len(b),'bounded aligned accessor '+str(index));return [struct.unpack_from('<'+fmt*n,b,start+i*size) for i in range(a['count'])]
p=d['meshes'][0]['primitives'][0];pos=read(p['attributes']['POSITION']);normal=read(p['attributes']['NORMAL']);uv=read(p['attributes']['TEXCOORD_0']);outindices=[x[0] for x in read(p['indices'])]
check(len(pos)==58 and len(outindices)==138 and p['mode']==4,'58 vertices / 46 triangles, no decimation')
f32=lambda x:struct.unpack('<f',struct.pack('<f',x))[0]
check(pos==[(v[0],v[1],-v[2]) for v in original],'all positions exact Z reflection')
check(normal==[(v[3],v[4],-v[5]) for v in original],'all source normals preserved with Z reflection')
check('TANGENT' not in p['attributes'] and len(b)==2408,'unlit layout omits unused tangent; matches existing manifest buffer bytes')
check(uv==[(v[10],f32(1-v[11])) for v in original],'all UV U preserved and V converted exactly at float32')
check(outindices==[k for i in range(0,138,3) for k in (indices[i],indices[i+2],indices[i+1])],'every triangle winding reversed exactly')
for i in range(0,138,3):
 a,c,e=(pos[j] for j in outindices[i:i+3]);u=[c[j]-a[j] for j in range(3)];v=[e[j]-a[j] for j in range(3)];cross=[u[1]*v[2]-u[2]*v[1],u[2]*v[0]-u[0]*v[2],u[0]*v[1]-u[1]*v[0]];n=normal[outindices[i]];check(sum(cross[j]*n[j] for j in range(3))>0,'positive normal-facing triangle '+str(i//3))
check(d['nodes'][0]['children']==[1] and d['nodes'][0]['translation']==[0,0,0] and d['nodes'][0]['scale']==[1,1,1] and d['nodes'][0]['rotation']==[0,0,0,1],'source root identity and child hierarchy')
q=d['nodes'][1]['rotation'];check(abs(q[0]-math.sqrt(.5))<1e-7 and q[1]==q[2]==0 and abs(q[3]-math.sqrt(.5))<1e-7,'source child -90degree X reflected and normalized, not baked')
mat=d['materials'][0];check(mat['pbrMetallicRoughness']['baseColorFactor']==[1,1,1,1] and mat['extensions']=={'KHR_materials_unlit':{}},'actual shader no serialized gray _Color multiplication')
check(mat['doubleSided'] and mat['alphaMode']=='MASK' and mat['alphaCutoff']==.5,'unlit cutout/cull source contract')
check(d['samplers'][0]=={'magFilter':9729,'minFilter':9729,'wrapS':10497,'wrapT':10497},'source linear/no mipmap and repeat UV wrap')
check((assets/'textures/81421336a796c008.png').read_bytes()==(source/'wea_stick_3_0.png').read_bytes(),'original PNG byte-identical, not regenerated')
from PIL import Image
im=Image.open(assets/'textures/81421336a796c008.png');check(im.size==(128,128) and im.mode=='RGBA' and im.getchannel('A').getextrema()==(255,255),'all source texture pixels opaque: no semi-transparent material approximation')
with tempfile.TemporaryDirectory(prefix='equipment1009-') as tmp:
 tmp=Path(tmp);out=tmp/'output';conv.convert(source,out)
 check(all((out/p.relative_to(assets)).read_bytes()==p.read_bytes() for p in assets.rglob('*') if p.is_file()),'reconversion deterministic byte-for-byte')
 for name in conv.PINS:
  bad=tmp/'bad';shutil.copytree(source,bad,dirs_exist_ok=True);f=bad/name;f.write_bytes(f.read_bytes()+b'!');dest=tmp/'rejected-output'
  try:conv.convert(bad,dest)
  except ValueError as e:check(str(e)=='source_pin:'+name and not dest.exists(),'changed source rejected before output '+name)
  else:raise AssertionError('invalid source accepted '+name)
print('FINALPASS',checks)
