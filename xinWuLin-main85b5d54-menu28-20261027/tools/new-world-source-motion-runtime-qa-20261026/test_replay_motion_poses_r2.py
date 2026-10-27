"""Synthetic expected poses over genuine prior wire; unit oracle tests, NOT runtime/GPU evidence."""
import copy,json
from pathlib import Path
import replay_motion_poses_r2 as m
ROOT=Path(__file__).resolve().parent.parent
wire=[json.loads(x) for x in (ROOT/'new-world-quest1203-runtime-qa-20261026/runs/20261026T201945Z/fresh/wire.jsonl').read_text().splitlines()]
fixture,source_error=m.load_fixture();requests={};commits=[];snapshots={};rows=[]
for i,r in enumerate(wire):
 p=r['payload']
 if r['opcode']==63017 and r['direction']=='c2s':requests[p['requestSequence']]=p
 if r['opcode']==63019 and p['code']=='Committed':commits.append(p)
 if r['opcode']==63018:
  if p['page']==0:rows=[]
  rows+=p['rows']
  if p['page']==6:snapshots[p['combatRevision']]=(r.get('seq',i+1),{x['entityId']:x for x in rows})
def sample(p,hero,t):
 req=requests[p['requestSequence']];seq,h=snapshots[p['combatRevision']];health=h[req['entityId']];name='act_k1_m1' if hero else 'die_267' if health['hp']==0 else 'hit_181';clip=fixture['clips'][name];expected=m.expected_pose(clip,t,hero);bones={}
 for (bone,kind),value in expected.items():bones.setdefault(bone,{'name':bone})[kind]=value
 return {'source':name,'request':p['requestSequence'],'actorEntity':1 if hero else req['entityId'],'wireSeq':seq,'logicalPosition':[0,0,0],'scale':[1,1,1],'facingRotation':[0,0,0],'cancelled':False,'sampler':{'age':t,'boundTracks':123,'finished':False} if hero else None,'animation':{} if hero else {'name':clip['importedAlias'],'playing':True,'tracks':m.import_contract()['clips'][clip['importedAlias']]['tracks'],'channels':copy.deepcopy(m.import_contract()['clips'][clip['importedAlias']]['channels']),'position':t,'length':1},'skeletons':[{'path':'synthetic','bones':list(bones.values())}],'nodes':[],'health':{} if hero else health,'dead':False if hero else health['hp']==0,'actorVisible':True,'motionLife':health['generation'],'motionMapEpoch':req['mapEpoch'],'motionCombatRevision':p['combatRevision'],'motionConnection':1}
report={'motionPoseSamples':[sample(p,hero,t) for i,p in enumerate(commits) if i!=8 for hero in [True,False] for t in [.1,.3]],'motionLogicalInvariants':[{k:[0,0,0] for k in ['heroBefore','heroAfter','targetBefore','targetAfter','facingBefore','facingAfter']} for _ in range(12)]}
checks=[]
def good(name,r):m.verify(r,wire);checks.append({'name':name,'passed':True})
def bad(name,fn):
 r=copy.deepcopy(report);fn(r)
 try:m.verify(r,wire)
 except (AssertionError,ValueError,KeyError,TypeError) as e:checks.append({'name':name,'passed':True,'rejected':str(e)});return
 raise AssertionError('mutation accepted:'+name)
good('synthetic_exact_original_poses',report)
q=copy.deepcopy(report)
for s in q['motionPoseSamples']:
 for bone in s['skeletons'][0]['bones']:bone['rotation']=[-v for v in bone['rotation']]
good('quaternion_double_cover_sign_equivalence',q)
bad('wrong_position',lambda r:r['motionPoseSamples'][0]['skeletons'][0]['bones'][0]['position'].__setitem__(0,10))
bad('wrong_normalized_rotation',lambda r:r['motionPoseSamples'][0]['skeletons'][0]['bones'][0].__setitem__('rotation',[0,0,0,1]))
bad('wrong_scale',lambda r:r['motionPoseSamples'][0]['skeletons'][0]['bones'][0]['scale'].__setitem__(0,1.1))
bad('missing_actual_bone',lambda r:r['motionPoseSamples'][0]['skeletons'][0]['bones'].pop())
bad('metadata_only_pose_claim',lambda r:r['motionPoseSamples'][0].__setitem__('skeletons',[]))
bad('wrong_actual_sampler_age',lambda r:r['motionPoseSamples'][0]['sampler'].__setitem__('age',.25))
bad('wrong_target_animation_time',lambda r:next(s for s in r['motionPoseSamples'] if s['source']=='hit_181')['animation'].__setitem__('position',.5))
bad('bad_bind_count',lambda r:r['motionPoseSamples'][0]['sampler'].__setitem__('boundTracks',122))
bad('source_pose_before_full_health',lambda r:r['motionPoseSamples'][0].__setitem__('wireSeq',1))
bad('replayed_unissued_request',lambda r:r['motionPoseSamples'][0].__setitem__('request',9999))
bad('target_claimed_health',lambda r:next(s for s in r['motionPoseSamples'] if s['source']=='hit_181')['health'].__setitem__('hp',100))
bad('death_visible_without_server_dead',lambda r:next(s for s in r['motionPoseSamples'] if s['source']=='die_267').__setitem__('dead',False))
bad('late_cancelled_receipt_animation',lambda r:r['motionPoseSamples'].extend([sample(commits[8],True,.1),sample(commits[8],True,.3)]))
bad('cancellation_flag_cannot_hide_active_sampler',lambda r:r['motionPoseSamples'][0].__setitem__('cancelled',True))
bad('life_generation_changed',lambda r:r['motionPoseSamples'][0].__setitem__('motionLife',2))
bad('wrong_combat_revision',lambda r:r['motionPoseSamples'][0].__setitem__('motionCombatRevision',999))
bad('logical_root_motion',lambda r:r['motionLogicalInvariants'][0]['heroAfter'].__setitem__(0,.01))
bad('heading_replaced_by_attack',lambda r:r['motionLogicalInvariants'][0]['facingAfter'].__setitem__(1,.1))
bad('one_frozen_pose_not_dynamic_samples',lambda r:r['motionPoseSamples'].__delitem__(1))
bad('wrong_runtime_imported_channel_path',lambda r:next(s for s in r['motionPoseSamples'] if s['source']=='hit_181')['animation']['channels'][0].__setitem__('path','fake/Bip001'))
bad('wrong_runtime_imported_channel_type',lambda r:next(s for s in r['motionPoseSamples'] if s['source']=='hit_181')['animation']['channels'][0].__setitem__('kind',3))
bad('wrong_runtime_imported_key_count',lambda r:next(s for s in r['motionPoseSamples'] if s['source']=='die_267')['animation']['channels'][0].__setitem__('keys',32))
bad('source99_not_actual_import_track_count',lambda r:next(s for s in r['motionPoseSamples'] if s['source']=='die_267')['animation'].__setitem__('tracks',99))
def omitted_constant(r):
 s=next(s for s in r['motionPoseSamples'] if s['source']=='die_267');bone=next(b for b in s['skeletons'][0]['bones'] if b['name']=='Bip001 Neck');bone['rotation']=[0,0,0,1]
bad('hurt_to_death_omitted_neck_not_reset',omitted_constant)
result={'passed':True,'checks':checks,'count':len(checks),'fixtureSha256':m.FIXTURE_SHA,'sourceKeyProofMaximumError':source_error,'syntheticPoseFixturesNotEngineEvidence':True};Path(__file__).with_name('motion-oracle-r2-tests.json').write_text(json.dumps(result,indent=2)+'\n');print('PASS',len(checks))
