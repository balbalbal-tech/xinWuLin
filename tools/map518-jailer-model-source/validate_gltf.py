"""Independent source-vs-glTF numeric check; UnityPy MeshHandler decodes source streams."""
from pathlib import Path
import argparse,hashlib,json,math,sys,bisect
import numpy as np
import UnityPy
from UnityPy.helpers.MeshHelper import MeshHandler
from recover import PINS,require
S=np.diag([1.,1.,-1.,1.]);checks=0;worst=0.;poses=0

def check(ok,why):
 global checks
 checks+=1;require(bool(ok),why)
def close(a,b,why,tolerance=2e-6):
 global worst
 a=np.asarray(a,dtype=float);b=np.asarray(b,dtype=float);check(a.shape==b.shape,why+'_shape');error=float(np.max(np.abs(a-b))) if a.size else 0.;worst=max(worst,error);check(np.isfinite(error) and error<=tolerance,why)
def matrix(p,q,s):
 x,y,z,w=np.asarray(q)/np.linalg.norm(q)
 r=np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]])
 m=np.eye(4);m[:3,:3]=r@np.diag(s);m[:3,3]=p;return m
def vec(v,n=3):return np.array([v[k] for k in 'xyzw'[:n]],dtype=float)
def curve_value(times,triples,time,rotation=False):
 if time<=times[0]:v=triples[0,1]
 elif time>=times[-1]:v=triples[-1,1]
 else:
  j=bisect.bisect_right(times,time)-1;dt=times[j+1]-times[j];u=(time-times[j])/dt
  v=(2*u**3-3*u*u+1)*triples[j,1]+(u**3-2*u*u+u)*dt*triples[j,2]+(-2*u**3+3*u*u)*triples[j+1,1]+(u**3-u*u)*dt*triples[j+1,0]
 return v/np.linalg.norm(v) if rotation else v

def validate(model,lfs,folder):
 global poses
 name,_,oid,size=PINS[model];raw=(lfs/oid[:2]/oid[2:4]/oid).read_bytes();check(len(raw)==size and hashlib.sha256(raw).hexdigest()==oid,'source_pin');env=UnityPy.load(raw);objects={o.path_id:o for o in env.objects};trees={k:o.read_typetree() for k,o in objects.items() if o.type.name!='Texture2D'}
 g=json.loads((folder/(name+'.gltf')).read_text());binary=(folder/g['buffers'][0]['uri']).read_bytes();check(g['buffers'][0]['byteLength']==len(binary),'buffer_length')
 def accessor(index):
  a=g['accessors'][index];v=g['bufferViews'][a['bufferView']];n={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4,'MAT4':16}[a['type']];dtype={5126:'<f4',5123:'<u2',5125:'<u4'}[a['componentType']];start=v.get('byteOffset',0)+a.get('byteOffset',0);result=np.frombuffer(binary,dtype=dtype,count=a['count']*n,offset=start).reshape(a['count'],n).astype(float);check(np.all(np.isfinite(result)),'accessor_finite');return result
 transforms={k:t for k,t in trees.items() if objects[k].type.name=='Transform'};nodes={int(n['extras']['sourceTransformPathId']):i for i,n in enumerate(g['nodes']) if 'sourceTransformPathId' in n.get('extras',{})};check(set(nodes)==set(transforms),'transform_identity_set')
 parents={child:i for i,n in enumerate(g['nodes']) for child in n.get('children',[])};paths={};source_children={k:[r['m_PathID'] for r in t['m_Children']] for k,t in transforms.items()}
 def add_path(pid,path):
  check(path not in paths,'unique_source_path');paths[path]=pid
  for child in source_children[pid]:add_path(child,path+'/' +trees[transforms[child]['m_GameObject']['m_PathID']]['m_Name'] if path else trees[transforms[child]['m_GameObject']['m_PathID']]['m_Name'])
 root=next(k for k,t in transforms.items() if not t['m_Father']['m_PathID']);add_path(root,'')
 for pid,t in transforms.items():
  n=g['nodes'][nodes[pid]];check(set(n.get('children',[]))=={nodes[c] for c in source_children[pid]},'child_identity');check(parents[nodes[pid]]==(nodes[t['m_Father']['m_PathID']] if t['m_Father']['m_PathID'] else 0),'parent_identity');close(matrix(n['translation'],n['rotation'],n['scale']),S@matrix(vec(t['m_LocalPosition']),vec(t['m_LocalRotation'],4),vec(t['m_LocalScale']))@S,'rest_transform')
 mesh_id=next(k for k,o in objects.items() if o.type.name=='Mesh');handler=MeshHandler(objects[mesh_id].read());handler.process();position=np.asarray(handler.m_Vertices);source_uv=np.asarray(handler.m_UV0);primitive=g['meshes'][0]['primitives'][0];attrs=primitive['attributes'];position_g=accessor(attrs['POSITION']);close(position_g,position*np.array([1,1,-1]),'position')
 close(accessor(attrs['TEXCOORD_0']),source_uv*np.array([1,-1])+np.array([0,1]),'texture_coordinates')
 triangles=np.asarray(handler.get_triangles()[0]);close(accessor(primitive['indices']).ravel(),triangles[:,[0,2,1]].ravel(),'triangle_winding',0)
 for image in g['images']:
  from PIL import Image
  decoded=Image.open(folder/image['uri']).convert('RGBA');texture=next(o.read() for o in objects.values() if o.type.name=='Texture2D');check(decoded.tobytes()==texture.image.convert('RGBA').tobytes(),'texture_pixels')
 material=g['materials'][0];check(material['alphaMode']=='MASK' and material['alphaCutoff']==.5 and material['doubleSided'],'cutout_material');check(material['pbrMetallicRoughness']['baseColorFactor']==[1,1,1,1],'unused_shader_color')
 source_clips={t['m_Name']:t for k,t in trees.items() if objects[k].type.name=='AnimationClip'};check({a['name'] for a in g.get('animations',[])}==set(source_clips),'clip_set')
 curves={}
 for anim in g.get('animations',[]):
  source=source_clips[anim['name']];channels={(c['target']['node'],c['target']['path']):c for c in anim['channels']};check(len(channels)==117,'all_tracks');pairs={}
  for field,target,n in [('m_RotationCurves','rotation',4),('m_PositionCurves','translation',3),('m_ScaleCurves','scale',3)]:
   sign=np.array([-1,-1,1,1] if target=='rotation' else [1,1,-1] if target=='translation' else [1,1,1])
   for c in source[field]:
    pid=paths[c['path']];channel=channels[(nodes[pid],target)];sampler=anim['samplers'][channel['sampler']];check(sampler['interpolation']=='CUBICSPLINE','interpolation');keys=c['curve']['m_Curve'];times=np.array([k['time'] for k in keys]);src=np.array([[vec(k[s],n) for s in ['inSlope','value','outSlope']] for k in keys]);gt=accessor(sampler['input']).ravel();gv=accessor(sampler['output']).reshape(-1,3,n);close(gt,times,'key_times',0);close(gv,src*sign,'original_keys_and_tangents',0)
    samples=set(times.tolist());samples.update(float(a+(b-a)*f) for a,b in zip(times,times[1:]) for f in [.25,.5,.75])
    for time in samples:close(curve_value(gt,gv,time,target=='rotation'),curve_value(times,src,time,target=='rotation')*sign,'curve_interpolation')
    pairs[(pid,target)]=(times,src,gt,gv)
  curves[anim['name']]=pairs
 if model==4138:
  renderer=next(t for k,t in trees.items() if objects[k].type.name=='SkinnedMeshRenderer');joint_ids=[b['m_PathID'] for b in renderer['m_Bones']];skin=g['skins'][0];check(skin['joints']==[nodes[p] for p in joint_ids],'ordered_joint_identity');ibm=accessor(skin['inverseBindMatrices']).reshape(-1,4,4).transpose(0,2,1);src_ibm=np.array([[[m[f'e{i}{j}'] for j in range(4)] for i in range(4)] for m in trees[mesh_id]['m_BindPose']]);close(ibm,np.array([S@m@S for m in src_ibm]),'inverse_bind_matrices');joints=np.asarray(handler.m_BoneIndices,dtype=int);weights=np.asarray(handler.m_BoneWeights);jg=accessor(attrs['JOINTS_0']).astype(int);wg=accessor(attrs['WEIGHTS_0']);close(jg[:,:2],joints,'joint_vertex_indices',0);close(wg[:,:2],weights,'skin_weights');check(np.all(jg[:,2:]==0) and np.all(wg[:,2:]==0),'zero_padding')
  for clip,pairs in curves.items():
   duration=max(v[0][-1] for v in pairs.values())
   for time in [0,duration*.25,duration*.5,duration*.75,duration]:
    sw={};gw={}
    def pose(pid):
     if pid in sw:return
     t=transforms[pid];n=g['nodes'][nodes[pid]];src={'translation':vec(t['m_LocalPosition']),'rotation':vec(t['m_LocalRotation'],4),'scale':vec(t['m_LocalScale'])};dst={k:np.array(n[k]) for k in src}
     for target in src:
      if (pid,target) in pairs:
       ts,v,gt,gv=pairs[(pid,target)];src[target]=curve_value(ts,v,time,target=='rotation');dst[target]=curve_value(gt,gv,time,target=='rotation')
     sm=matrix(src['translation'],src['rotation'],src['scale']);gm=matrix(dst['translation'],dst['rotation'],dst['scale']);parent=t['m_Father']['m_PathID']
     if parent:pose(parent);sm=sw[parent]@sm;gm=gw[parent]@gm
     sw[pid]=sm;gw[pid]=gm
    for pid in transforms:pose(pid)
    source_skin=np.array([sw[p]@m for p,m in zip(joint_ids,src_ibm)]);target_skin=np.array([gw[p]@m for p,m in zip(joint_ids,ibm)]);v=np.column_stack([position,np.ones(len(position))]);vg=np.column_stack([position_g,np.ones(len(position_g))]);a=np.zeros_like(v);b=np.zeros_like(v)
    for j in range(2):a+=np.einsum('nij,nj->ni',source_skin[joints[:,j]],v)*weights[:,j,None]
    for j in range(4):b+=np.einsum('nij,nj->ni',target_skin[jg[:,j]],vg)*wg[:,j,None]
    close(b,a@S,'animated_skin_world_vertices',1e-5);poses+=1
 else:check(not g.get('skins',[]) and not g.get('animations',[]),'static_weapon')
 return {'model':name,'nodes':len(nodes),'vertices':len(position),'triangles':len(triangles),'clips':list(source_clips)}
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--lfs-root',type=Path,required=True);p.add_argument('--input',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args();models=[validate(m,a.lfs_root,a.input) for m in [4138,3063]];r={'checks':checks,'models':models,'animatedSkinPoses':poses,'maxAbsoluteError':worst,'mapOpened':False,'visualAccepted':False};a.output.write_text(json.dumps(r,indent=2)+'\n');print(json.dumps(r))
