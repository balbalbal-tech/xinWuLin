import json,numpy as np
from pathlib import Path
T=Path(__file__).resolve().parents[1];A=T.parent/'new-world-source-motion-host-20261026/build/client/assets/characters';g=json.loads((A/'monster_10019.gltf').read_text());buf=(A/'monster_10019.bin').read_bytes();actual=json.loads((T/'evidence/actual-import.json').read_text());reports=[]
def arr(i):
 a=g['accessors'][i];v=g['bufferViews'][a['bufferView']];d={'SCALAR':1,'VEC3':3,'VEC4':4}[a['type']];return np.ndarray((a['count'],d),dtype='<f4',buffer=buf,offset=v.get('byteOffset',0)+a.get('byteOffset',0),strides=(v.get('byteStride',d*4),4)).copy()
for clip in ['hurt','death']:
 imp=next(c for c in actual['clips'] if c['name']==clip);kept={(c['path'].split(':')[-1] if ':' in c['path'] else c['path'].split('/')[-1],{1:'translation',2:'rotation',3:'scale'}[c['kind']]) for c in imp['channels']};a=next(x for x in g['animations'] if x['name']==clip);omitted=[]
 for c in a['channels']:
  n=g['nodes'][c['target']['node']];kind=c['target']['path'];key=(n['name'],kind);v=arr(a['samplers'][c['sampler']]['output']);rest=np.array(n.get(kind,{'translation':[0,0,0],'rotation':[0,0,0,1],'scale':[1,1,1]}[kind]));dynamic=float(np.max(np.abs(v-v[0])));err=float(np.max(np.abs(v-rest)));err=min(err,float(np.max(np.abs(v+rest)))) if kind=='rotation' else err
  if key not in kept:omitted.append({'node':key[0],'kind':kind,'keyCount':len(v),'sourceRange':dynamic,'maxRestError':err,'firstValue':v[0].tolist(),'nodeRest':rest.tolist()})
 reports.append({'clip':clip,'sourceChannels':len(a['channels']),'retainedTracks':len(kept),'omitted':omitted,'maxOmittedSourceRange':max(x['sourceRange'] for x in omitted),'maxOmittedRestError':max(x['maxRestError'] for x in omitted)})
(T/'evidence/omitted-source-vs-rest.json').write_text(json.dumps(reports,indent=2)+'\n');print([(r['clip'],len(r['omitted']),r['maxOmittedSourceRange'],r['maxOmittedRestError']) for r in reports])
