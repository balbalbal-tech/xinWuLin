#!/usr/bin/env python3
"""Exact, inert headgear extraction. Never import Unity or change generic conversion."""
from pathlib import Path
import argparse, collections, hashlib, json, re, shutil, sys
sys.dont_write_bytecode=True
HERE=Path(__file__).resolve().parents[1]
INPUT=HERE/'source-contract'
SOURCE=HERE/'source'
RUNTIME=None
import importlib.util
import numpy as np
from PIL import Image

def configure(repository, runtime):
 global RUNTIME,unity_docs,decode_mesh,matrix_pose,S
 repository=Path(repository).resolve();RUNTIME=Path(runtime).resolve()
 dependencies=json.loads((HERE/'DEPENDENCIES.json').read_text())
 for entry in dependencies['files']:
  path=repository/entry['path']
  raw=path.read_bytes()
  if len(raw)!=entry['bytes'] or hashlib.sha256(raw).hexdigest()!=entry['sha256']:
   raise ValueError('repository dependency mismatch: '+entry['path'])
 module_spec=importlib.util.spec_from_file_location('headgear_pinned_unity_decoder',repository/'tools/convert_characters.py')
 decoder=importlib.util.module_from_spec(module_spec);module_spec.loader.exec_module(decoder)
 unity_docs=decoder.unity_docs;decode_mesh=decoder.decode_mesh;matrix_pose=decoder.matrix_pose;S=decoder.S
PIN='cddab05a6f7c0aa56d1026dbc68b9a6604771060494d205fa4e15c5daea4f361'
def sha(b):return hashlib.sha256(b).hexdigest()
def encode(o):return (json.dumps(o,ensure_ascii=False,indent=2)+'\n').encode()
def check(b,expected):
 if sha(b)!=expected:raise ValueError('source hash mismatch')
def extract():
 manifest=(INPUT/'source-manifest.json').read_bytes();check(manifest,PIN)
 entries=json.loads(manifest)['files'];files={e['path']:e for e in entries}
 for e in entries:check((SOURCE/e['path']).read_bytes(),e['sha256'])
 audit=json.loads((INPUT/'extraction-contract.json').read_text())
 index={re.search(r'^guid: (\w+)$',p.read_text(),re.M)[1]:p.with_suffix('') for p in SOURCE.rglob('*.meta')}
 def resolve(ref,cls):
  p=index[ref['guid']];d=unity_docs(p)
  if d[ref['fileID']][0]!=cls:raise ValueError('wrong local id or class')
  return p,d[ref['fileID']][1]
 result={};textures={}
 for part in audit['parts']:
  p=SOURCE/part['prefab'];docs=unity_docs(p);r=docs[part['rendererLocalId']][1]
  mp,m=resolve(r['m_Mesh'],43);matp,mat=resolve(r['m_Materials'][0],21)
  assert str(mp.relative_to(SOURCE))==part['mesh'] and str(matp.relative_to(SOURCE))==part['material']
  shader=mat['m_Shader'];assert shader=={'fileID':4800000,'guid':'2b1303af94f41064ea580a9919128ae8','type':3}
  env={k:v for x in mat['m_SavedProperties']['m_TexEnvs'] for k,v in x.items()}['_MainTex']
  floats={k:v for x in mat['m_SavedProperties']['m_Floats'] for k,v in x.items()}
  assert float(floats['_AlphaCut'])==.5 and env['m_Scale']=={'x':1,'y':1} and env['m_Offset']=={'x':0,'y':0}
  tp=index[env['m_Texture']['guid']];assert str(tp.relative_to(SOURCE))==part['texture']['path']
  arrays,idx=decode_mesh(m);assert arrays[13].shape==(part['vertices'],1) and 12 not in arrays
  pos=arrays[0].copy();pos[:,2]*=-1
  normals=arrays[1].copy();normals[:,2]*=-1
  uv=arrays[4].copy();uv[:,1]=1-uv[:,1]
  go={i:d for i,(c,d) in docs.items() if c==1};tr={i:d for i,(c,d) in docs.items() if c==4}
  bones=[go[tr[b['fileID']]['m_GameObject']['fileID']]['m_Name'] for b in r['m_Bones']]
  png=tp.read_bytes();texname=sha(png)+'.png';textures[texname]=png
  with Image.open(tp) as image:alpha=collections.Counter(image.getchannel('A').get_flattened_data())
  joints=np.pad(arrays[13].astype(int),((0,0),(0,3)))
  weights=np.tile([1.,0.,0.,0.],(part['vertices'],1))
  # Godot ArrayMesh is clockwise. glTF export reverses source indices once;
  # the Godot glTF importer reverses again. Direct ArrayMesh retains source order.
  result[str(part['modelId'])+'.json']={
   'format':1,'modelId':part['modelId'],'role':part['existingRole'],'slot':part['partIndex'],
   'prefabSha256':files[part['prefab']]['sha256'],'meshGuid':r['m_Mesh']['guid'],'meshLocalId':r['m_Mesh']['fileID'],
   'material':{'guid':r['m_Materials'][0]['guid'],'localId':r['m_Materials'][0]['fileID'],
    'sha256':files[part['material']]['sha256'],'shaderGuid':shader['guid'],
    'shaderSha256':files[part['shader']]['sha256'],'alphaCut':.5,'blendRgb':['SrcAlpha','OneMinusSrcAlpha'],
    'blendAlpha':['SrcAlpha','OneMinusSrcAlpha'],'zwrite':True,'ztest':'LEqual','cull':'Off','unlit':True,'queue':'Transparent',
    'usesSerializedColor':False,'texture':texname,'textureGuid':env['m_Texture']['guid'],'textureSha256':sha(png),
    'sourceAboveCutoffNonopaqueTexels':sum(v for a,v in alpha.items() if 128<=a<255)},
   'positions':pos.astype('<f4').tolist(),'normals':normals.astype('<f4').tolist(),'uv':uv.astype('<f4').tolist(),
   'indices':idx.astype(int).tolist(),'joints':joints.tolist(),'weights':weights.tolist(),
   'bones':bones,'inverseBindMatrices':[(S@matrix_pose(b)@S).astype('<f4').flatten().tolist() for b in m['m_BindPose']],
   'sourceBindposesPreserved':True,'canonicalSkeletonRequired':True,'prefabRestTransformsApplied':False}
 return result,textures

def payloads():
 result,textures=extract();out={('assets/headgear/'+n):encode(v) for n,v in result.items()}
 out.update({('assets/headgear/'+n):b for n,b in textures.items()})
 closure={'format':1,'sourceManifestSha256':PIN,'roles':{},'parts':{},'productionEnabled':False,'transparentTargetAllowed':False}
 for role in [1011,10212]:
  p=RUNTIME/f'assets/characters/player_unity_{role}.gltf';g=json.loads(p.read_text());paths=[p.name,g['buffers'][0]['uri']]+[i['uri'] for i in g['images']]
  closure['roles'][str(role)]={'files':{rel:sha((p.parent/rel).read_bytes()) for rel in paths},'modelIds':[1151,1152] if role==1011 else [1287,1288], 'defaultNodes':['mod_m1_1010_0_mesh','mod_m1_1010_1_mesh'] if role==1011 else ['mod_w1_1010_0_mesh','mod_w1_1010_1_mesh']}
 for n,data in result.items():closure['parts'][str(data['modelId'])]={'file':'assets/headgear/'+n,'sha256':sha(out['assets/headgear/'+n]),'material':data['material']}
 out['assets/headgear/closure.json']=encode(closure)
 out['Appearance/SourcePins.gd']=('extends RefCounted\nconst CLOSURE_SHA256 = "'+sha(out['assets/headgear/closure.json'])+'"\n').encode()
 return out

def main():
 ap=argparse.ArgumentParser();ap.add_argument('--repo-root',required=True,type=Path);ap.add_argument('--runtime-dir',required=True,type=Path);ap.add_argument('--check',action='store_true');a=ap.parse_args();configure(a.repo_root,a.runtime_dir);out=payloads()
 for rel,b in out.items():
  p=RUNTIME/rel
  if a.check:assert p.read_bytes()==b,'stale generated '+rel
  else:p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes(b)
 print('HEADGEAR_EXTRACTION_PASS',len(out),'files',sum(len(b) for b in out.values()),'bytes')
if __name__=='__main__':main()
