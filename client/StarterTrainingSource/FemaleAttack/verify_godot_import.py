"""Read-only proof of source123 channels versus Godot4.6.3 default-track removal."""
from pathlib import Path
import collections, hashlib, json, math, struct, sys
root=Path(__file__).resolve().parents[2]
model=root/'assets/characters/player_unity_10212_training.gltf'
g=json.loads(model.read_text()); blob=model.with_suffix('.bin').read_bytes()
closure=json.loads((Path(__file__).parent/'resource-closure.json').read_text())
for row in closure:
    path=root/'assets/characters'/row['name']; data=path.read_bytes()
    assert len(data)==row['bytes'] and hashlib.sha256(data).hexdigest()==row['sha256']
def values(index):
    accessor=g['accessors'][index]; view=g['bufferViews'][accessor['bufferView']]
    size={'SCALAR':1,'VEC3':3,'VEC4':4}[accessor['type']]
    assert accessor['componentType']==5126
    start=view.get('byteOffset',0)+accessor.get('byteOffset',0); stride=view.get('byteStride',size*4)
    return [struct.unpack_from('<'+'f'*size,blob,start+i*stride)for i in range(accessor['count'])]
def normalized(v):
    length=math.sqrt(sum(x*x for x in v));return tuple(x/length for x in v)
clip=next(a for a in g['animations']if a['name']=='attack');rows=[]
for channel in clip['channels']:
    kind=channel['target']['path']; node=g['nodes'][channel['target']['node']]; sampler=clip['samplers'][channel['sampler']]
    assert sampler['interpolation']=='LINEAR'
    times=values(sampler['input']);samples=values(sampler['output'])
    assert len(times)==len(samples)==31 and times[0][0]==0 and times[-1][0]==1
    default=node.get(kind,{'translation':[0,0,0],'rotation':[0,0,0,1],'scale':[1,1,1]}[kind])
    if kind=='rotation':default=normalized(default);samples=[normalized(v)for v in samples]
    deviation=max(max(abs(a-b)for a,b in zip(value,default))for value in samples)
    rows.append({'node':node['name'],'kind':kind,'maximumDeviationFromDefault':deviation,'keep':deviation>1e-5})
retained=[r for r in rows if r['keep']]; dropped=[r for r in rows if not r['keep']]
assert len(rows)==123 and len(retained)==50
assert collections.Counter(r['kind']for r in retained)=={'translation':20,'rotation':30}
assert collections.Counter(r['kind']for r in dropped)=={'translation':21,'rotation':11,'scale':41}
probe=json.loads(Path(sys.argv[1]).read_text());assert probe['success'] and probe['inside_tree'] and probe['tracks']==50 and probe['length']==1
kinds={'translation':1,'rotation':2,'scale':3}
for row in retained:
    assert sum(t['type']==kinds[row['kind']] and (t['path'].endswith(':'+row['node'])or t['path'].endswith('/'+row['node']))for t in probe['paths'])==1
assert len(probe['paths'])==len(retained)
report={'success':True,'sourceChannels':123,'importedTracks':50,'keptKinds':dict(collections.Counter(r['kind']for r in retained)),'droppedKinds':dict(collections.Counter(r['kind']for r in dropped)),
    'maximumRemovedDeviation':max(r['maximumDeviationFromDefault']for r in dropped),'minimumRetainedDeviation':min(r['maximumDeviationFromDefault']for r in retained),
    'source':{'gltfSha256':hashlib.sha256(model.read_bytes()).hexdigest(),'binSha256':hashlib.sha256(blob).hexdigest()},'rows':rows,
    'ruleSource':'https://github.com/godotengine/godot/blob/4.6.3-stable/modules/gltf/gltf_document.cpp#L5245',
    'defaultParameterSource':'https://docs.godotengine.org/en/4.6/classes/class_gltfdocument.html#class-gltfdocument-method-generate-scene',
    'boundary':'Exact static source-default pruning plus clean engine component probe; female gameplay acceptance remains separate.'}
Path(sys.argv[2]).write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
print(json.dumps({k:v for k,v in report.items()if k!='rows'},ensure_ascii=False))
