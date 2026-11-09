"""Original bundle skin/legacy curves to glTF; no map installation or weapon attachment."""
from pathlib import Path
import argparse,copy,hashlib,json,math,sys
import numpy as np
import UnityPy
HERE=Path(__file__).resolve().parent;ROOT=HERE.parents[1];sys.path.insert(0,str(ROOT/'tools'))
from convert_characters import Export,decode_mesh
from recover import PINS,require

def converted(value):
 if isinstance(value,dict):
  if set(value)=={'m_FileID','m_PathID'}:
   require(value['m_FileID']==0,'external_object_pointer');return {'fileID':value['m_PathID']}
  return {k:converted(v) for k,v in value.items()}
 if isinstance(value,list):return [converted(v) for v in value]
 return value

def reflected(value,target):
 v=[float(value[k]) for k in ('xyzw' if target=='rotation' else 'xyz')]
 require(all(math.isfinite(x) for x in v),'finite_curve')
 if target=='rotation':return [-v[0],-v[1],v[2],v[3]]
 if target=='translation':v[2]=-v[2]
 return v

class BundleExport(Export):
 def __init__(self,model,raw,out):
  name,_,oid,size=PINS[model];require(len(raw)==size and hashlib.sha256(raw).hexdigest()==oid,'bundle_pin');require(UnityPy.__version__=='1.25.4','decoder_version')
  self.env=UnityPy.load(raw);self.objects={o.path_id:o for o in self.env.objects};self.rawtrees={k:o.read_typetree() for k,o in self.objects.items() if o.type.name!='Texture2D'}
  require(list(self.env.container)==[f'Assets/AssetUse/{"NPC" if model==4138 else "Weapon"}/{name}.prefab'],'container_identity')
  super().__init__(Path('/original-bundle')/name,out,name,{})
  self.model=model;self.prefab=self.source/'source.prefab';self.docs={k:(o.type.value,converted(self.rawtrees[k])) for k,o in self.objects.items() if o.type.name in ['GameObject','Transform','SkinnedMeshRenderer','MeshRenderer','MeshFilter']}
  self.source_proof={'modelId':model,'bundleSha256':oid,'container':list(self.env.container)[0],'serializedFiles':sorted(f.name for f in self.env.assets),'objects':{},'animations':{}}
  self.g['asset']['generator']='xinWuLin pinned Unity bundle skin and exact legacy Hermite exporter'
  self.g['extras']={'source':self.source_proof,'mapOpened':False,'weaponAttached':False}
 def load(self,path):
  self.used.add(path)
  if path==self.prefab:return self.docs
  pid=int(path.stem);obj=self.objects[pid];tree=copy.deepcopy(self.rawtrees[pid])
  if obj.type.name=='Mesh':
   tree['m_VertexData']['_typelessdata']=bytes(tree['m_VertexData']['m_DataSize']).hex();tree['m_IndexBuffer']=bytes(tree['m_IndexBuffer']).hex()
  return {pid:(obj.type.value,tree)}
 def resolve(self,ref):
  pid=ref['fileID'];require(pid in self.objects,'object_pointer');return self.source/(str(pid)+'.object')
 def material(self,path):
  if str(path) in self.mat_cache:return self.mat_cache[str(path)]
  t=self.rawtrees[int(path.stem)];shader=t['m_Shader'];require(shader['m_FileID']==0,'shader_pointer');sh=self.rawtrees[shader['m_PathID']]['m_ParsedForm'];require(sh['m_Name']=='Unlit/AlphaShader','shader_identity')
  props={p['m_Name'] for p in sh['m_PropInfo']['m_Props']};require(props=={'_MainTex','_AlphaCut'},'shader_properties')
  passes=[p for sub in sh['m_SubShaders'] for p in sub['m_Passes']];require(len(passes)==1,'shader_pass_count');state=passes[0]['m_State'];tags=dict(state['m_Tags']['tags'])
  require(tags.get('RenderType')=='TransparentCutout' and state['culling']['val']==0 and state['zWrite']['val']==1 and state['rtBlend0']['srcBlend']['val']==1 and state['rtBlend0']['destBlend']['val']==0,'material_render_state')
  tex=dict(t['m_SavedProperties']['m_TexEnvs'])['_MainTex'];pointer=tex['m_Texture'];require(pointer['m_FileID']==0 and pointer['m_PathID'] in self.objects,'texture_pointer');texture=self.objects[pointer['m_PathID']].read();im=texture.image.convert('RGBA');folder=self.out/'textures';folder.mkdir(exist_ok=True)
  image_name=hashlib.sha256(im.tobytes()).hexdigest()[:24]+'.png';im.save(folder/image_name);image=len(self.g['images']);self.g['images'].append({'uri':'textures/'+image_name,'name':texture.m_Name});tid=len(self.g['textures']);self.g['textures'].append({'sampler':0,'source':image})
  cutoff=dict(t['m_SavedProperties']['m_Floats'])['_AlphaCut'];require(0<=cutoff<=1,'alpha_cutoff')
  m={'name':t['m_Name'],'pbrMetallicRoughness':{'baseColorFactor':[1,1,1,1],'baseColorTexture':{'index':tid},'metallicFactor':0,'roughnessFactor':1},'doubleSided':True,'alphaMode':'MASK','alphaCutoff':cutoff,'extensions':{'KHR_materials_unlit':{}},'extras':{'sourceMaterialPathId':path.stem,'sourceShader':'Unlit/AlphaShader','unusedSerializedColorIgnored':'_Color is not a declared source shader property'}}
  idx=len(self.g['materials']);self.g['materials'].append(m);self.mat_cache[str(path)]=idx;self.material_uv[idx]=(tex['m_Scale'],tex['m_Offset']);return idx
 def export(self):
  docs,mapping=self.add_skeleton(self.prefab)
  require(len(mapping)==(41 if self.model==4138 else 2),'transform_count')
  for pid,idx in mapping.items():
   source=self.rawtrees[pid];q=source['m_LocalRotation'];require(abs(sum(q[k]**2 for k in 'xyzw')-1)<1e-5,'rest_quaternion')
   self.g['nodes'][idx]['extras']={'sourceTransformPathId':str(pid),'sourceGameObjectPathId':str(source['m_GameObject']['m_PathID'])}
  skins=[(pid,t) for pid,t in self.rawtrees.items() if self.objects[pid].type.name=='SkinnedMeshRenderer']
  for pid,t in skins:
   require(len(t['m_Bones'])==29 and not t['m_BlendShapeWeights'],'skin_contract');mp=self.resolve({'fileID':t['m_Mesh']['m_PathID']});mesh=next(iter(self.load(mp).values()))[1];arrays,_=decode_mesh(mesh)
   require(arrays[12].shape==(531,2) and arrays[13].shape==(531,2),'skin_channels');w=arrays[12];j=arrays[13]
   require(np.all(np.isfinite(w)) and np.all(w>=0) and np.all(w<=1) and np.max(np.abs(w.sum(axis=1)-1))<1e-5 and np.all(j==np.floor(j)) and np.min(j)>=0 and np.max(j)<29,'skin_weights')
   self.source_proof['skin']={'rendererPathId':str(pid),'meshPathId':mp.stem,'rootBonePathId':str(t['m_RootBone']['m_PathID']),'joints':[{'sourceTransformPathId':str(b['m_PathID']),'gltfNode':mapping[b['m_PathID']]} for b in t['m_Bones']],'maximumWeightNormalization':float(np.max(np.abs(w.sum(axis=1)-1)))}
  self.add_prefab_meshes(self.prefab,mapping)
  require(not self.warnings and len(self.g['meshes'])==1 and len(self.g['skins'])==(1 if self.model==4138 else 0),'complete_geometry')
  # glTF skin matrices already yield world-space positions. Preserve every source
  # transform node, but carry the rendered skin on a separate identity scene root.
  for index,node in list(enumerate(self.g['nodes'])):
   if 'skin' not in node:continue
   carrier=len(self.g['nodes']);self.g['nodes'].append({'name':self.name+'_skin_world','mesh':node.pop('mesh'),'skin':node.pop('skin'),'extras':{'sourceTransformNode':index,'identityCarrierReason':'glTF ignores local/parent transforms for skinned meshes'}});self.g['scenes'][0]['nodes'].append(carrier);self.source_proof['skin']['sourceRendererTransformNode']=index;self.source_proof['skin']['identityCarrierNode']=carrier
  clips=[(pid,t) for pid,t in self.rawtrees.items() if self.objects[pid].type.name=='AnimationClip']
  require({t['m_Name'] for _,t in clips}==({'stand','relax'} if self.model==4138 else set()),'clip_set')
  for pid,t in clips:self.add_exact_clip(pid,t)
  for pid,o in self.objects.items():
   if o.type.name in ['Transform','Mesh','AnimationClip','SkinnedMeshRenderer','Animation','Material','Shader']:
    self.source_proof['objects'][str(pid)]={'type':o.type.name,'rawSha256':hashlib.sha256(o.get_raw_data()).hexdigest()}
  if self.model==4138:
   animations=[t for pid,t in self.rawtrees.items() if self.objects[pid].type.name=='Animation'];require(len(animations)==1,'legacy_animation_owner');a=animations[0]
   require(a['m_Animation']['m_PathID'] in self.rawtrees and self.rawtrees[a['m_Animation']['m_PathID']]['m_Name']=='stand','default_clip');self.source_proof['legacyAnimation']={'defaultClip':'stand','playAutomatically':a['m_PlayAutomatically'],'wrapMode':a['m_WrapMode'],'clips':[self.rawtrees[r['m_PathID']]['m_Name'] for r in a['m_Animations']]}
  summary=self.finish();summary.pop('source_files');summary.pop('scene');summary['gltf']=self.name+'.gltf';summary['coordinates']='Unity local coordinates reflected in Z; exact source hierarchy and inverse bind matrices, no world placement or weapon attachment';summary['source']=self.source_proof
  for key in ['skins','animations']:
   if not self.g[key]:self.g.pop(key)
  (self.out/(self.name+'.gltf')).write_text(json.dumps(self.g,separators=(',',':')))
  return summary
 def add_exact_clip(self,pid,t):
  require(t['m_Legacy'] and not t['m_Compressed'] and t['m_WrapMode']==2 and t['m_SampleRate']==30,'legacy_clip_contract')
  require(not any(t.get(k) for k in ['m_CompressedRotationCurves','m_EulerCurves','m_FloatCurves','m_PPtrCurves','m_Events']),'unsupported_animation_channels')
  anim={'name':t['m_Name'],'samplers':[],'channels':[],'extras':{'sourcePathId':str(pid),'sourceWrapMode':2,'loop':True,'interpolation':'original unweighted component Hermite; quaternion result normalized by glTF','muscleStopTimeNotUsed':t['m_MuscleClip']['m_StopTime']}}
  longest=0;keycount=0
  for field,target,n in [('m_RotationCurves','rotation',4),('m_PositionCurves','translation',3),('m_ScaleCurves','scale',3)]:
   require(len(t[field])==39,'track_count')
   for c in t[field]:
    require(c['path'] in self.paths,'exact_bone_path');keys=c['curve']['m_Curve'];times=[k['time'] for k in keys]
    require(len(keys)>=2 and times[0]==0 and all(math.isfinite(x) for x in times) and all(a<b for a,b in zip(times,times[1:])),'curve_times');longest=max(longest,times[-1]);values=[]
    for key in keys:
     require(key['weightedMode']==0,'weighted_tangent')
     if target=='rotation':require(abs(sum(key['value'][k]**2 for k in 'xyzw')-1)<1e-5,'key_quaternion')
     values.extend(reflected(key[k],target) for k in ['inSlope','value','outSlope'])
    sampler=len(anim['samplers']);anim['samplers'].append({'input':self.accessor(times,'SCALAR',bounds=True),'output':self.accessor(values,'VEC4' if n==4 else 'VEC3'),'interpolation':'CUBICSPLINE'});anim['channels'].append({'sampler':sampler,'target':{'node':self.paths[c['path']],'path':target}});keycount+=len(keys)
  anim['extras']['duration']=longest;self.g['animations'].append(anim);self.anim_info[t['m_Name']]={'duration':longest,'tracks':len(anim['channels']),'keyframes':keycount,'loop':True,'unmatched_paths':[]};self.source_proof['animations'][t['m_Name']]=self.anim_info[t['m_Name']]

def run(lfs,out):
 require(not out.exists(),'fresh_output_required');out.mkdir(parents=True);summaries=[]
 for model in [4138,3063]:
  oid=PINS[model][2];p=lfs/oid[:2]/oid[2:4]/oid;summaries.append(BundleExport(model,p.read_bytes(),out).export())
 report={'status':'EXPORTED_ISOLATED_SKIN_AND_LEGACY_CURVES_NOT_INSTALLED','models':summaries,'weaponAttached':False,'mapOpened':False,'visualAccepted':False};(out/'source-proof.json').write_text(json.dumps(report,indent=2)+'\n');return report
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--lfs-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args();r=run(a.lfs_root,a.output);print(json.dumps({'models':[{'id':m['id'],'vertices':m['vertices'],'triangles':m['triangles'],'skins':m['skin_count'],'animations':m['animations']} for m in r['models']]}))
