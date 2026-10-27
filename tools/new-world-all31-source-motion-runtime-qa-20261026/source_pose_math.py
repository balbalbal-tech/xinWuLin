"""Independent original-source numeric pose replay. Actual skeleton values, never metadata-only proof.
Hero: original unweighted Hermite and reflected normalized quaternion.
Wulai: source-verified 30fps glTF keys, LINEAR vectors/shortest quaternion SLERP; 99/120 source tracks retained.
"""
import argparse,bisect,hashlib,json,math,functools
from pathlib import Path
FIXTURE_SHA='4e467e6d96aa2a161992912d3bb3b15b8465fd58436c856c10d1ce3dc26a0132'
IMPORT_CONTRACT_SHA='bdd97a3041028e0231d85235d9f9b49505e18287b88cfe192675829a8645eec0'
@functools.lru_cache(maxsize=1)
def import_contract():
 p=Path(__file__).with_name('motion-import-r2');b=(p/'contract.json').read_bytes();need(hashlib.sha256(b).hexdigest()==IMPORT_CONTRACT_SHA,'actual_import_contract_pin');c=json.loads(b);need(hashlib.sha256((p/'actual-import-diagnostic.json').read_bytes()).hexdigest()==c['diagnosticSha256'],'actual_import_diagnostic_pin');return c
VECTOR_TOLERANCE=1e-4
QUATERNION_TOLERANCE=2e-4

def need(ok,label):
 if not ok:raise AssertionError(label)
def finite(v,n):return isinstance(v,(list,tuple)) and len(v)==n and all(type(x) in (int,float) and math.isfinite(x) for x in v)
def normalize(q):
 need(finite(q,4),'invalid_quaternion');l=math.sqrt(sum(v*v for v in q));need(l>1e-10,'zero_quaternion');return [v/l for v in q]
def qdistance(a,b):return min(math.sqrt(sum((x-y)**2 for x,y in zip(a,b))),math.sqrt(sum((x+y)**2 for x,y in zip(a,b))))
def reflected(v,kind):
 if kind=='position':return [v[0],v[1],-v[2]]
 if kind=='rotation':return normalize([-v[0],-v[1],v[2],v[3]])
 return v

def hermite(track,t):
 keys=track['keys'];ts=[k[0] for k in keys];i=bisect.bisect_right(ts,t)
 if i==0:return keys[0][1][:]
 if i==len(keys):return keys[-1][1][:]
 a,b=keys[i-1:i+1];dt=b[0]-a[0];u=(t-a[0])/dt
 return [(2*u**3-3*u*u+1)*x+(u**3-2*u*u+u)*dt*o+(-2*u**3+3*u*u)*y+(u**3-u*u)*dt*inc for x,o,y,inc in zip(a[1],a[3],b[1],b[2])]
def slerp(a,b,u):
 a=normalize(a);b=normalize(b);dot=sum(x*y for x,y in zip(a,b))
 if dot<0:b=[-x for x in b];dot=-dot
 if dot>.9995:return normalize([(1-u)*x+u*y for x,y in zip(a,b)])
 angle=math.acos(min(1,dot));den=math.sin(angle);return [(math.sin((1-u)*angle)*x+math.sin(u*angle)*y)/den for x,y in zip(a,b)]
def imported(track,t):
 ts=track['times'];values=track['values'];i=bisect.bisect_right(ts,t)
 if i==0:return values[0][:]
 if i==len(ts):return values[-1][:]
 u=(t-ts[i-1])/(ts[i]-ts[i-1]);a,b=values[i-1:i+1]
 return slerp(a,b,u) if track['kind']=='rotation' else [(1-u)*x+u*y for x,y in zip(a,b)]
def expected_pose(clip,t,hero=False):
 tracks=clip['sourceTracks'] if hero else clip['importedTracks']
 return {(x['name'],x['kind']):reflected(hermite(x,t),x['kind']) if hero else imported(x,t) for x in tracks}
def load_fixture(source_root=None):
 p=Path(source_root) if source_root else Path(__file__).with_name('motion-source');raw=(p/'curves.json').read_bytes();need(hashlib.sha256(raw).hexdigest()==FIXTURE_SHA,'source_fixture_pin');data=json.loads(raw)
 for name in ('act_k1_m1.anim','hit_181.anim','die_267.anim'):
  need(hashlib.sha256((p/'raw'/name).read_bytes()).hexdigest()==data['sourcePins'][name]['sha256'],'original_animation_source_pin')
 need(len(data['clips']['act_k1_m1']['sourceTracks'])==123,'hero123');need(import_contract()['sourceGltfSha256']==data['sourcePins']['monster_10019.gltf']['sha256'],'import_contract_source_gltf');maximum=0
 for name in ('hit_181','die_267'):
  clip=data['clips'][name];need(len(clip['sourceTracks'])==120 and len(clip['importedTracks'])==99 and len(clip['missingOriginalPaths'])==7,'wulai_retained99_missing7')
  source={(t['name'],t['kind']):t for t in clip['sourceTracks']}
  for tr in clip['importedTracks']:
   for t,value in zip(tr['times'],tr['values']):
    wanted=reflected(hermite(source[tr['name'],tr['kind']],t),tr['kind']);error=qdistance(wanted,value) if tr['kind']=='rotation' else max(abs(x-y) for x,y in zip(wanted,value));maximum=max(maximum,error);need(error<1e-6,'gltf_not_original_source_sample')
 return data,maximum

def compare_sample(sample,clip,hero):
 if hero:
  sampler=sample.get('sampler');need(isinstance(sampler,dict) and sampler.get('boundTracks')==123 and sampler.get('finished') is False,'hero_actual_sampler');t=sampler.get('age');need(type(t) in (float,int) and math.isfinite(t) and 0<=t<clip['sourceLastKey']+1e-6,'hero_sample_time')
 else:
  a=sample['animation'];contract=import_contract()['clips'][clip['importedAlias']];need(a['name'].split('/')[-1]==clip['importedAlias'] and a['playing'] is True and a['tracks']==contract['tracks'],'actual_target_animation');need(a.get('channels')==contract['channels'],'actual_imported_channel_bindings');t=a['position'];need(type(t) in (float,int) and math.isfinite(t) and 0<=t<=clip['importedDuration']+1e-6 and abs(a['length']-clip['importedDuration'])<1e-5,'actual_target_time')
 expected=expected_pose(clip,t,hero);names={name for name,kind in expected};bones={};nodes={}
 for skeleton in sample.get('skeletons',[]):
  for bone in skeleton['bones']:
   name=bone['name']
   if name not in names:continue
   need(name not in bones,'ambiguous_actual_bone');bones[name]=bone
 for node in sample.get('nodes',[]):
  name=node['name']
  if name not in names or name in bones:continue
  need(name not in nodes,'ambiguous_actual_node');nodes[name]=node
 actual=bones|nodes;need(set(actual)==names,'missing_actual_source_bindings');errors=[]
 for (name,kind),wanted in expected.items():
  observed=actual[name].get(kind);need(finite(observed,4 if kind=='rotation' else 3),'invalid_actual_pose')
  if kind=='rotation':
   need(abs(sum(x*x for x in observed)-1)<1e-3,'nonunit_actual_rotation');error=qdistance(wanted,observed);tol=QUATERNION_TOLERANCE
  else:error=max(abs(x-y) for x,y in zip(wanted,observed));tol=VECTOR_TOLERANCE
  need(error<=tol,f'pose_mismatch:{sample["source"]}:{name}:{kind}:{error:.9g}');errors.append(error)
 return {'time':t,'tracks':len(expected),'maxError':max(errors)}

# Pure numeric source-curve functions only; no old protocol or old registry dependency.
