"""Strict source-bound result consumption; no SDK, image or audible claim."""
from pathlib import Path
import json,hashlib,math,re
ROOT=Path(__file__).resolve().parent
CONTRACT=json.loads((ROOT/'NATIVE_CONTRACT.json').read_text())
class Invalid(ValueError): pass
def need(value,code):
    if not value: raise Invalid(code)
def pairs(values):
    out={}
    for k,v in values:
        need(k not in out,'duplicate_json_key');out[k]=v
    return out
def strict(raw):
    need(type(raw) is bytes and 0<len(raw)<=CONTRACT['outputByteLimit'],'result_bound')
    try: value=json.loads(raw.decode('utf-8','strict'),object_pairs_hook=pairs,parse_constant=lambda x:(_ for _ in ()).throw(Invalid('nonfinite_json')))
    except (UnicodeError,json.JSONDecodeError) as e: raise Invalid('strict_json') from e
    finite(value);return value
def finite(v):
    if type(v) is float:need(math.isfinite(v),'nonfinite_number')
    elif type(v) is list:
        for x in v:finite(x)
    elif type(v) is dict:
        for x in v.values():finite(x)
def integer(v,low=0,high=2**63-1):return type(v) is int and low<=v<=high
def number(v,low=0,high=300):return type(v) in (int,float) and math.isfinite(v) and low<=v<=high
def quaternion(v):return type(v) is list and len(v)==4 and all(number(x,-1.001,1.001) for x in v)
FLAGS={'actualHostServicePages':True,'actualOriginalFieldAndMovement':True,'syntheticSavedCasts':True,'syntheticField40AndGenerations':True,'fullServerConstructor':False,'tcp':False,'renderedPixelsCaptured':False,'audibilityVerified':False}
STANDARD={'group','phase','stage','sourceClientSkillId','targetId','targetGeneration','firstEvent','lastEvent','cast','impact','hurt','death','damageText','missText','diagnostic','ChantCount','ImpactCount','HitSoundCount','HurtCount','DeathCount','DamageTextCount','MissTextCount','ActiveVisualCount','activeSound','soundPlaying','streamLength','soundPath','owner','ownerExitBound','impactAge','actors'}
def validate(raw,mode,input_sha,producer):
    need(mode in CONTRACT['modes'],'mode');cfg=CONTRACT['modes'][mode];r=strict(raw)
    need(type(r) is dict,'result_object')
    need(set(r)=={'schema','mode','passed','error','checks','assertions','attempts','groups','observations','failures','inputSha256','producer',*FLAGS},'result_keys')
    need(r['schema']==CONTRACT['producerSchema'] and r['mode']==mode,'schema_mode')
    need(r['passed'] is True and r['error'] is None and r['failures']==[],'complete_pass')
    need(input_sha==CONTRACT['input']['exactSha256'] and r['inputSha256']==input_sha,'actual_host_raw_sha')
    need(set(producer)=={'Path','Sha256','Mvid','DiskMvid','LoadKind'} and r['producer']==producer,'exact_producer')
    need(producer['Mvid']==producer['DiskMvid'] and re.fullmatch('[0-9a-f]{64}',producer['Sha256']) and re.fullmatch('[0-9a-f-]{36}',producer['Mvid']),'producer_mvid')
    need(all(type(r[k]) is bool and r[k] is v for k,v in FLAGS.items()),'scope')
    labels=cfg['orderedLabels'];need(integer(r['checks']) and r['checks']==len(labels) and r['assertions']==labels,'exact_ordered_labels')
    need(type(r['attempts']) is list and len(r['attempts'])==len(labels),'attempt_count')
    expected_groups=['input']*2+[g for g in cfg['groups'] for _ in CONTRACT['groups'][g]]+['cleanup']
    for a,l,g in zip(r['attempts'],labels,expected_groups):need(a=={'group':g,'label':l,'passed':True} and a['passed'] is True,'attempt_exact')
    need(type(r['groups']) is list and len(r['groups'])==len(cfg['groups']),'group_count')
    for item,g in zip(r['groups'],cfg['groups']):need(item=={'name':g,'passed':True,'cleanupComplete':True,'error':None} and item['passed'] is True and item['cleanupComplete'] is True,'group_exact_clean')
    obs=r['observations'];need(type(obs) is list and 0<len(obs)<=256,'observations_bound')
    phase_counts={
      'human_nonlethal':{'receipt':1,'natural_tail':1},'human_lethal':{'receipt':1,'after_death':1,'lethal_tail':1},
      'human_miss':{'receipt':1,'miss_tail':1},'three_humanoids':{'receipt':1,'isolated_instances':1,'three_pose':1,'view_respawn':1},
      'replay_retirement':{'receipt':7,'explicit_retirement':1,'stale_callback_after_new_owner':2,'target_same_frame_exit':1,'caster_same_frame_exit':1},
      'anchor_negative':{'receipt':7,'rabbit_offset':1,'missing_socket':1,'reparented_socket':1,'scaled_target':1,'changed_projection':1},
      'female_negative':{'receipt':1},'sound_negative':{'receipt':1,'sound_failure_tail':1}}
    expected_phases={(g,p):n for g in cfg['groups'] for p,n in phase_counts[g].items()}
    actual_phases={}
    for o in obs:
        need(type(o) is dict and type(o.get('group')) is str and type(o.get('phase')) is str,'observation_identity')
        k=(o['group'],o['phase']);actual_phases[k]=actual_phases.get(k,0)+1
    need(actual_phases==expected_phases,'exact_observation_phases')
    def one(group,phase):
        rows=[x for x in obs if x.get('group')==group and x.get('phase')==phase];need(len(rows)==1,'one_'+group+'_'+phase);return rows[0]
    for o in obs:
        need(type(o) is dict and o.get('group') in cfg['groups'] and type(o.get('phase')) is str,'observation_group')
        if 'stage' not in o:continue
        need(set(o)==STANDARD,'observation_fields')
        need(type(o['stage']) is str and re.fullmatch('wenshu-human-[1-9][0-9]*',o['stage']),'stage_name')
        need(o['soundPath']=='assets/audio/wscyt.ogg','own_sound')
        for k in ['ChantCount','ImpactCount','HitSoundCount','HurtCount','DeathCount','DamageTextCount','MissTextCount','ActiveVisualCount','activeSound']:need(integer(o[k],0,100),'count_'+k)
        need(o['activeSound']<=1 and type(o['soundPlaying']) is bool and type(o['ownerExitBound']) is bool,'sound_state')
        need(o['streamLength'] is None or number(o['streamLength'],0,3),'stream_length');need(o['impactAge'] is None or number(o['impactAge'],0,2),'impact_age')
        need(o['owner'] is None or integer(o['owner'],1,100),'owner')
        for k in ['cast','impact','hurt','death','damageText','missText']:need(o[k] is None or type(o[k]) is bool,'flag_'+k)
        if o['phase']=='receipt':
            need(o['sourceClientSkillId']==11073 and type(o['sourceClientSkillId']) is int and integer(o['targetId'],105001,105040) and integer(o['targetGeneration'],1,2),'receipt_identity')
            need(integer(o['firstEvent'],1) and integer(o['lastEvent'],1) and 3<=o['lastEvent']-o['firstEvent']+1<=6,'receipt_event_range')
        need(type(o['actors']) is list and 1<=len(o['actors'])<=40,'actor_bound')
        need(len({a['id'] for a in o['actors']})==len(o['actors']) and len({a['instance'] for a in o['actors']})==len(o['actors']),'actor_unique')
        for a in o['actors']:
            need(set(a)=={'id','instance','model','clip','dead','position'} and integer(a['id'],105001,105040) and type(a['instance']) is str and a['instance'].isdigit() and type(a['dead']) is bool,'actor_shape')
            need(type(a['position']) is list and len(a['position'])==3 and all(number(v,-100,100) for v in a['position']),'actor_position')
    receipt_counts={'human_nonlethal':1,'human_lethal':1,'human_miss':1,'three_humanoids':1,'replay_retirement':7,'anchor_negative':7,'female_negative':1,'sound_negative':1}
    for g in cfg['groups']:need(sum(o.get('group')==g and o.get('phase')=='receipt' for o in obs)==receipt_counts[g],'receipt_count_'+g)
    if mode=='main':
        hit=one('human_nonlethal','receipt');need(all(hit[k] is True for k in ['cast','impact','hurt','damageText']) and hit['death'] is False and hit['HitSoundCount']==1 and hit['soundPlaying'] is True and number(hit['streamLength'],.01,3),'nonlethal_initial')
        n=one('human_nonlethal','natural_tail');need(set(n)=={'group','phase','chantAge','impactAge','chantDone','impactDone','soundFinished','maxLayers','wallMs','hurtStart','hurtMiddle','castStart','castMiddle','activeVisual','activeSound','activeText'},'natural_keys')
        need(n['chantDone'] is True and n['impactDone'] is True and n['soundFinished'] is True and number(n['chantAge'],1,1.001) and number(n['impactAge'],1.5,2) and type(n['maxLayers']) is int and n['maxLayers']==4 and integer(n['wallMs'],1900,300000),'natural_lifetimes')
        need(all(quaternion(n[k]) for k in ['hurtStart','hurtMiddle','castStart','castMiddle']) and n['hurtStart']!=n['hurtMiddle'] and n['castStart']!=n['castMiddle'] and all(type(n[k]) is int and n[k]==0 for k in ['activeVisual','activeSound','activeText']),'natural_poses_and_cleanup')
        dead=one('human_lethal','receipt');need(dead['death'] is True and dead['hurt'] is False and dead['impact'] is True and dead['HitSoundCount']==1,'lethal_layers')
        n=one('human_lethal','lethal_tail');need(set(n)=={'group','phase','endAge','first','middle','activeVisual','activeSound'} and number(n['endAge'],1.5,2) and quaternion(n['first']) and quaternion(n['middle']) and n['first']!=n['middle'] and n['activeVisual']==0 and n['activeSound']==0,'lethal_tail')
        miss=one('human_miss','receipt');need(miss['cast'] is True and miss['missText'] is True and all(miss[k] is False for k in ['impact','hurt','death','damageText']) and miss['HitSoundCount']==0,'miss_layers')
        multi=one('three_humanoids','receipt');need(len(multi['actors'])==40 and sum(a['model']=='res://assets/characters/monster_10019.gltf' for a in multi['actors'])==36,'field40_instances')
        n=one('three_humanoids','three_pose');need(set(n)=={'group','phase','ids','actors','animations','before','after'} and n['ids']==[105004,105006,105007] and len(set(n['actors']))==3 and len(set(n['animations']))==3 and len(n['before'])==len(n['after'])==3,'three_pose_shape')
        need(all(quaternion(q) for q in n['before']+n['after']) and n['before'][0]!=n['after'][0] and n['before'][1:]==n['after'][1:],'three_pose_isolation')
        life=one('three_humanoids','view_respawn');need(set(life)=={'group','phase','oldId','newId','activeSound','soundPlaying','impactFinished','sameAdapter','unchangedOtherActors','generation'},'view_respawn_shape')
        need(type(life['oldId']) is str and life['oldId'].isdigit() and type(life['newId']) is str and life['newId'].isdigit() and life['oldId']!=life['newId'] and life['sameAdapter'] is True and life['soundPlaying'] is False and life['impactFinished'] is True and type(life['activeSound']) is int and life['activeSound']==0 and type(life['unchangedOtherActors']) is int and life['unchangedOtherActors']==39 and type(life['generation']) is int and life['generation']==2,'view_respawn_lifecycle')
        for who in ['target','caster']:
            e=one('replay_retirement',who+'_same_frame_exit');need(e['activeSound']==0 and e['soundPlaying'] is False and e['ownerExitBound'] is False and e['ActiveVisualCount']==0,'same_frame_exit_'+who)
        callbacks=[o for o in obs if o.get('group')=='replay_retirement' and o.get('phase')=='stale_callback_after_new_owner'];need(len(callbacks)==2 and all(o['soundPlaying'] is True and o['activeSound']==1 and o['HitSoundCount']==2 and o['impact'] is True for o in callbacks),'old_callbacks')
        anchors=[o for o in obs if o.get('group')=='anchor_negative' and o.get('phase')=='receipt']
        need(all(o['cast'] is True and o['impact'] is False and o['hurt'] is True and o['damageText'] is True and o['HitSoundCount']==0 for o in anchors),'anchor_failure_feedback')
        f=one('female_negative','receipt');need(f['cast'] is False and f['impact'] is False and f['hurt'] is True and f['damageText'] is True and f['HitSoundCount']==0,'female_no_borrow')
    else:
        n=one('sound_negative','receipt');need(n['cast'] is True and n['impact'] is False and n['hurt'] is True and n['damageText'] is True and n['HitSoundCount']==0 and n['activeSound']==0 and n['soundPlaying'] is False and n['streamLength'] is None and str(n['diagnostic']).startswith('source_impact_failed:'),'sound_failure_independent_feedback')
        tail=one('sound_negative','sound_failure_tail');need(tail['ActiveVisualCount']==0 and tail['activeSound']==0,'sound_failure_tail')
    return {'passed':True,'mode':mode,'checks':len(labels),'groups':cfg['groups'],'inputSha256':input_sha,'clientSha256':producer['Sha256'],'mvid':producer['Mvid'],'resultSha256':hashlib.sha256(raw).hexdigest(),'pixels':False,'audibility':False,'syntheticSavedCasts':True}
def read(path):
    with open(path,'rb') as f:raw=f.read(CONTRACT['outputByteLimit']+1)
    return raw
def aggregate(results,original30):
    need(set(results)==set(CONTRACT['requiredRuntimeModes']),'all_three_modes_required')
    need(all(v.get('passed') is True and v.get('mode')==k for k,v in results.items()),'modes_pass')
    first=results['main'];need(all((v['clientSha256'],v['mvid'],v['inputSha256'])==(first['clientSha256'],first['mvid'],first['inputSha256']) for v in results.values()),'same_producer_and_actual_pages')
    need(original30=={'passed':True,'checks':30,'clientSha256':first['clientSha256'],'mvid':first['mvid'],'inputSha256':first['inputSha256']},'strict_original30_same_new_producer')
    return {'passed':True,'categories':8,'newChecksByMode':{k:v['checks'] for k,v in results.items()},'originalSourceRegression':30,'clientSha256':first['clientSha256'],'mvid':first['mvid'],'pixels':False,'audibility':False,'fullTcp':False}
