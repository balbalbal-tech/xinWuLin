"""Independent original-source numeric pose replay. Actual skeleton values, never metadata-only proof.
Hero: original unweighted Hermite and reflected normalized quaternion.
Wulai: source-verified 30fps glTF keys, LINEAR vectors/shortest quaternion SLERP; 99/120 source tracks retained.
"""
import argparse,bisect,hashlib,json,math,functools
from pathlib import Path
from capability_redaction import assert_redacted
from health_evidence import HealthEvidence
from replay_combat_wire import IDS,REGISTRY,replay as replay_combat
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

def verify(report,wire_rows,source_root=None):
 fixture,source_error=load_fixture(source_root);rows=list(wire_rows);assert_redacted(report);assert_redacted(rows)
 # Full independent prerequisite/combat proof remains a separate frozen implementation.
 combat=replay_combat(rows);need(combat['acceptedHits']==12 and combat['uniqueDeaths']==3,'required_actual_combat')
 requests={};results={};health={};assemblers={};complete={}
 for i,row in enumerate(rows):
  seq=row.get('seq',i+1);p=row['payload'];session=row.get('session',1);op=row['opcode']
  if row['direction']=='c2s' and op==63017:requests[(session,p['requestSequence'])]=p
  if row['direction']=='s2c' and op==63019 and p['code']=='Committed':
   key=(session,p['requestSequence']);need(key in requests,'unissued_result');need(p['requestSequence'] not in results,'ambiguous_request_scope');results[p['requestSequence']]={'result':p,'request':requests[key],'seq':seq,'session':session}
  if row['direction']=='s2c' and op==63018:
   key=(session,p['mapEpoch'],p['combatInstanceId']);assembler=assemblers.setdefault(key,HealthEvidence(IDS,p['combatInstanceId'],p['mapEpoch'],REGISTRY))
   if assembler.accept(p):complete[(session,p['combatRevision'])]=(seq,{x['entityId']:x for x in assembler.rows})
 ordered=list(results);need(len(ordered)==12,'exact12_results');cancelled_late=ordered[8];required=set(ordered)-{cancelled_late};groups={};sample_count=0;track_checks=0;max_error=0
 for sample in report.get('motionPoseSamples',[]):
  source=sample.get('source');need(source in fixture['clips'],'unknown_motion_source');hero=source=='act_k1_m1';request=sample['request'];need(request in results,'motion_without_committed_attack');r=results[request]
  full=complete.get((r['session'],r['result']['combatRevision']));need(full and sample['wireSeq']>=full[0] and sample['wireSeq']>=r['seq'],'motion_before_full_authority_health')
  need(finite(sample['logicalPosition'],3) and finite(sample['scale'],3) and max(abs(x-1) for x in sample['scale'])<1e-6,'motion_actor_transform')
  sampler=sample.get('sampler');anim=sample.get('animation')or{}
  active=(sampler is not None and sampler.get('finished') is False) if hero else anim.get('playing') is True and anim.get('name','').split('/')[-1] in ('hurt','death')
  if sample.get('cancelled'):
   if hero:need(not active,'cancelled_hero_still_owns_sampler')
   continue
  if not active:continue
  need(request!=cancelled_late,'late_cancelled_receipt_reanimated')
  target=r['request']['entityId'];healthrow=full[1][target]
  need(sample.get('motionLife')==healthrow['generation'] and sample.get('motionMapEpoch')==r['request']['mapEpoch'] and sample.get('motionCombatRevision')==r['result']['combatRevision'] and type(sample.get('motionConnection')) is int and sample['motionConnection']>0,'motion_scope_metadata_correlation')
  if not hero:
   need(sample['actorEntity']==target and sample.get('health')==healthrow,'target_actual_hp_life_receipt');need(sample['dead']==(healthrow['hp']==0),'target_dead_is_server_owned');need(source==('die_267' if healthrow['hp']==0 else 'hit_181'),'target_clip_life');need(sample['actorVisible'] is True,'active_target_clip_hidden')
  checked=compare_sample(sample,fixture['clips'][source],hero);sample_count+=1;track_checks+=checked['tracks'];max_error=max(max_error,checked['maxError']);groups.setdefault((request,'hero' if hero else 'target'),[]).append(checked['time'])
 for request in required:
  for kind in ('hero','target'):
   times=groups.get((request,kind),[]);need(len(times)>=2 and max(times)-min(times)>=.04,'insufficient_dynamic_pose_samples:'+str((request,kind)))
 invariants=report.get('motionLogicalInvariants',[]);need(len(invariants)==12,'logical_motion_invariant_count')
 for v in invariants:
  for a,b in [('heroBefore','heroAfter'),('targetBefore','targetAfter'),('facingBefore','facingAfter')]:need(finite(v[a],3) and finite(v[b],3) and max(abs(x-y) for x,y in zip(v[a],v[b]))<1e-5,'logical_root_or_heading_changed')
 return {'passed':True,'actualPoseSamples':sample_count,'numericTrackChecks':track_checks,'observedRequestGroups':len(groups),'cancelledLateRequest':cancelled_late,'maximumPoseError':max_error,'sourceToGltfMaximumError':source_error,'heroOriginalTracks':123,'wulaiRetainedTracks':99,'godotActualDynamicTracks':{'hurt':22,'death':25},'actualImportContractSha256':IMPORT_CONTRACT_SHA,'wulaiMissingOriginalPathsPerClip':7,'vectorTolerance':VECTOR_TOLERANCE,'quaternionSignInvariantL2Tolerance':QUATERNION_TOLERANCE,'timeTolerance':0,'fixtureSha256':FIXTURE_SHA,'limits':'Numeric local poses plus actual server correlation; not GPU pixel proof or restored original combat timing.'}

def main():
 p=argparse.ArgumentParser();p.add_argument('report');p.add_argument('wire');p.add_argument('--output');a=p.parse_args();r=verify(json.loads(Path(a.report).read_text()),[json.loads(x) for x in Path(a.wire).read_text().splitlines() if x.strip()]);text=json.dumps(r,indent=2);print(text)
 if a.output:Path(a.output).write_text(text+'\n')
if __name__=='__main__':main()
