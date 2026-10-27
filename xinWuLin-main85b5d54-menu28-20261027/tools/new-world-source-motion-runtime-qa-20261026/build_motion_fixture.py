"""Offline source extraction only. No engine or product files changed."""
import json,hashlib,struct,yaml,math,bisect,shutil
from pathlib import Path
ROOT=Path(__file__).resolve().parent.parent;OUT=Path(__file__).resolve().parent/'motion-source';OUT.mkdir(exist_ok=True)
SRC=ROOT/'new-world-combat-source-motion-20261026/source';ASSETS=ROOT/'new-world-quest1201-host-20261026/build/client/assets/characters'
sha=lambda b:hashlib.sha256(b).hexdigest()
pins={};clips={}
for name in ['act_k1_m1','hit_181','die_267']:
 (OUT/'raw').mkdir(exist_ok=True);shutil.copy2(SRC/(name+'.anim'),OUT/'raw'/(name+'.anim'));b=(SRC/(name+'.anim')).read_bytes();pins[name+'.anim']={'sha256':sha(b),'bytes':len(b),'gitBlob':hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()};d=yaml.safe_load(b.decode().split('\n',3)[3])['AnimationClip'];tracks=[]
 for field,kind,dims in [('m_PositionCurves','position','xyz'),('m_RotationCurves','rotation','xyzw'),('m_ScaleCurves','scale','xyz')]:
  for row in d[field]:
   keys=[]
   for k in row['curve']['m_Curve']:
    assert k['weightedMode']==0
    keys.append([k['time']]+[[k[f][a] for a in dims] for f in ['value','inSlope','outSlope']])
   tracks.append({'name':row['path'].split('/')[-1],'sourcePath':row['path'],'kind':kind,'keys':keys})
 clips[name]={'sourceTracks':tracks,'sourceStopTime':d['m_AnimationClipSettings']['m_StopTime'],'sourceLastKey':max(k[0] for tr in tracks for k in tr['keys'])}
gltfbytes=(ASSETS/'monster_10019.gltf').read_bytes();binary=(ASSETS/'monster_10019.bin').read_bytes();g=json.loads(gltfbytes)
pins['monster_10019.gltf']={'sha256':sha(gltfbytes),'bytes':len(gltfbytes)};pins['monster_10019.bin']={'sha256':sha(binary),'bytes':len(binary)}
def accessor(i):
 a=g['accessors'][i];v=g['bufferViews'][a['bufferView']];n={'SCALAR':1,'VEC3':3,'VEC4':4}[a['type']];assert a['componentType']==5126 and v['buffer']==0
 off=v.get('byteOffset',0)+a.get('byteOffset',0);return [list(struct.unpack_from('<'+'f'*n,binary,off+j*v.get('byteStride',n*4))) for j in range(a['count'])]
for alias,name in [('hurt','hit_181'),('death','die_267')]:
 a=next(x for x in g['animations'] if x['name']==alias);tracks=[]
 for c in a['channels']:
  s=a['samplers'][c['sampler']];assert s.get('interpolation','LINEAR')=='LINEAR';tracks.append({'name':g['nodes'][c['target']['node']]['name'],'kind':{'translation':'position','rotation':'rotation','scale':'scale'}[c['target']['path']],'times':[x[0] for x in accessor(s['input'])],'values':accessor(s['output'])})
 assert len(tracks)==99;names={x['name'] for x in tracks};missing=sorted({x['sourcePath'] for x in clips[name]['sourceTracks'] if x['name'] not in names});assert len(missing)==7 and all(x.endswith('Nub') for x in missing)
 clips[name].update({'importedAlias':alias,'importedTracks':tracks,'missingOriginalPaths':missing,'importedDuration':max(x['times'][-1] for x in tracks)})
assert len(clips['act_k1_m1']['sourceTracks'])==123
b=json.dumps({'version':1,'clips':clips,'sourcePins':pins},ensure_ascii=False,separators=(',',':')).encode();(OUT/'curves.json').write_bytes(b);(OUT/'pins.json').write_text(json.dumps({'fixtureSha256':sha(b),'fixtureBytes':len(b),'sources':pins},indent=2)+'\n');print('fixture',len(b),sha(b))
