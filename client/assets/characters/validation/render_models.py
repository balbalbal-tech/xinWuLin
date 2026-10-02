import json,struct,math,os
from pathlib import Path
import numpy as np
from PIL import Image,ImageDraw
BASE=Path(__file__).resolve().parents[1]
def trs(n):
 x,y,z,w=n.get('rotation',[0,0,0,1]);m=np.eye(4);m[:3,:3]=np.array([[1-2*y*y-2*z*z,2*x*y-2*z*w,2*x*z+2*y*w],[2*x*y+2*z*w,1-2*x*x-2*z*z,2*y*z-2*x*w],[2*x*z-2*y*w,2*y*z+2*x*w,1-2*x*x-2*y*y]])@np.diag(n.get('scale',[1,1,1]));m[:3,3]=n.get('translation',[0,0,0]);return m
NAMES=os.environ.get('MODEL_NAMES','player_m1,player_m2,player_w1,player_w2,monster_10001,monster_10005').split(',')
ALIASES=os.environ.get('MODEL_ANIMATIONS','idle,attack').split(',')
CANVAS=Image.new('RGB',(300*len(NAMES),450*len(ALIASES)),(18,22,29));draw=ImageDraw.Draw(CANVAS)
for mi,name in enumerate(NAMES):
 g=json.load(open(BASE/(name+'.gltf')));blob=(BASE/(name+'.bin')).read_bytes()
 def access(i):
  a=g['accessors'][i];v=g['bufferViews'][a['bufferView']];n={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4,'MAT4':16}[a['type']];arr=np.frombuffer(blob,dtype={5126:'<f4',5123:'<u2',5125:'<u4'}[a['componentType']],count=a['count']*n,offset=v.get('byteOffset',0)+a.get('byteOffset',0));return arr.reshape(a['count'],n)
 for row,alias in enumerate(ALIASES):
  nodes=json.loads(json.dumps(g['nodes']));anim=next((a for a in g['animations'] if a['name']==alias),{'channels':[]})
  for ch in anim['channels']:
   s=anim['samplers'][ch['sampler']];times=access(s['input'])[:,0];values=access(s['output']);t=0 if alias=='idle' else times[-1]*.5;i=min(max(0,np.searchsorted(times,t,side='right')-1),len(times)-2);u=np.clip((t-times[i])/(times[i+1]-times[i]),0,1);value=values[i]*(1-u)+values[i+1]*u
   if ch['target']['path']=='rotation':value/=np.linalg.norm(value)
   nodes[ch['target']['node']][ch['target']['path']]=value.tolist()
  worlds={}
  def walk(i,parent):
   worlds[i]=parent@trs(nodes[i])
   for j in nodes[i].get('children',[]):walk(j,worlds[i])
  for i in g['scenes'][0]['nodes']:walk(i,np.eye(4))
  W,H=300,420;rgb=np.zeros((H,W,3),np.uint8);rgb[:]=(25,30,39);depth=np.ones((H,W))*np.inf
  # Front view looking toward +Z, slight downward angle, identical meter scale.
  camera=np.array([1.5,1.0,-5.]);camera/=np.linalg.norm(camera);right=np.cross(np.array([0,1,0.]),camera);right/=np.linalg.norm(right);up=np.cross(camera,right)
  for ni,node in enumerate(nodes):
   if 'mesh' not in node:continue
   if 'skin' in node:
    skin=g['skins'][node['skin']];ib=access(skin['inverseBindMatrices']).reshape(-1,4,4).transpose(0,2,1);bm=np.array([worlds[j]@ib[k] for k,j in enumerate(skin['joints'])])
   for pr in g['meshes'][node['mesh']]['primitives']:
    a=pr['attributes'];p=access(a['POSITION']);p4=np.concatenate([p,np.ones((len(p),1))],axis=1);skinned=np.zeros((len(p),4))
    if 'skin' in node:
     j=access(a['JOINTS_0']).astype(int);weights=access(a['WEIGHTS_0'])
     for k in range(4):skinned+=np.einsum('nij,nj->ni',bm[j[:,k]],p4)*weights[:,k,None]
    else:skinned=(worlds[ni]@p4.T).T
    p=skinned[:,:3];center=np.array([0,.66,0]);q=p-center;screen=np.column_stack([W/2+q@right*220,H/2-q@up*220,-q@camera]);uv=access(a['TEXCOORD_0']);idx=access(pr['indices']).reshape(-1,3).astype(int);mat=g['materials'][pr['material']];pbr=mat['pbrMetallicRoughness'];tex=g['textures'][pbr['baseColorTexture']['index']];image=g['images'][tex['source']];pixels=np.asarray(Image.open(BASE/image['uri']).convert('RGBA'));color=np.array(pbr.get('baseColorFactor',[1,1,1,1]));cut=mat.get('alphaCutoff',.1)
    for tri in idx:
     v=screen[tri];xmin=max(0,int(np.floor(v[:,0].min())));xmax=min(W-1,int(np.ceil(v[:,0].max())));ymin=max(0,int(np.floor(v[:,1].min())));ymax=min(H-1,int(np.ceil(v[:,1].max())))
     if xmin>xmax or ymin>ymax:continue
     X,Y=np.meshgrid(np.arange(xmin,xmax+1)+.5,np.arange(ymin,ymax+1)+.5);den=(v[1,1]-v[2,1])*(v[0,0]-v[2,0])+(v[2,0]-v[1,0])*(v[0,1]-v[2,1])
     if abs(den)<1e-8:continue
     b0=((v[1,1]-v[2,1])*(X-v[2,0])+(v[2,0]-v[1,0])*(Y-v[2,1]))/den;b1=((v[2,1]-v[0,1])*(X-v[2,0])+(v[0,0]-v[2,0])*(Y-v[2,1]))/den;b2=1-b0-b1;mask=(b0>=0)&(b1>=0)&(b2>=0);z=b0*v[0,2]+b1*v[1,2]+b2*v[2,2];dep=depth[ymin:ymax+1,xmin:xmax+1];mask&=z<dep
     tx=b0*uv[tri[0],0]+b1*uv[tri[1],0]+b2*uv[tri[2],0];ty=b0*uv[tri[0],1]+b1*uv[tri[1],1]+b2*uv[tri[2],1];samp=pixels[(ty%1*pixels.shape[0]).astype(int),(tx%1*pixels.shape[1]).astype(int)]/255*color;mask&=samp[:,:,3]>=cut;dep[mask]=z[mask];rgb[ymin:ymax+1,xmin:xmax+1][mask]=(samp[:,:,:3][mask]*255).astype(np.uint8)
  CANVAS.paste(Image.fromarray(rgb),(mi*300,row*450+25));draw.text((mi*300+8,row*450+8),name+' / '+alias,fill='white')
CANVAS.save(os.environ.get('MODEL_PREVIEW_OUTPUT',str(Path(__file__).with_name('first-six-preview.png'))))
