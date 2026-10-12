"""Small fail-closed consumer. This validates evidence; it never runs an SDK."""
from pathlib import Path
from collections import Counter
import argparse,hashlib,json,math,re
ROOT=Path(__file__).resolve().parent
CONTRACT=json.loads((ROOT/'LUOHAN_JIAYE_CONTRACT.json').read_text())
class Invalid(ValueError):pass
def need(v,label):
    if not v:raise Invalid(label)
def strict(raw):
    need(type(raw) is bytes and 0<len(raw)<=CONTRACT['resultByteLimit'],'byte_bound')
    def pairs(items):
        d={}
        for k,v in items:need(k not in d,'duplicate_json_key');d[k]=v
        return d
    def finite(v):
        if type(v) is float:need(math.isfinite(v),'nonfinite_number')
        elif type(v) is list:
            for x in v:finite(x)
        elif type(v) is dict:
            for x in v.values():finite(x)
    try:r=json.loads(raw.decode('utf-8','strict'),object_pairs_hook=pairs,parse_constant=lambda _:(_ for _ in ()).throw(Invalid('nonfinite_json')))
    except (ValueError,UnicodeError) as e:raise Invalid('strict_json') from e
    finite(r);return r
def number(v,low=0,high=300):return type(v) in (int,float) and math.isfinite(v) and low<=v<=high
def integer(v,low=0,high=2**63-1):return type(v) is int and low<=v<=high
def vector(v,n=3):return type(v) is list and len(v)==n and all(number(x,-10,10) for x in v)
def near(v,w):return vector(v,len(w)) and all(abs(x-y)<.00001 for x,y in zip(v,w))
def hex64(v):return type(v) is str and re.fullmatch('[0-9a-f]{64}',v) is not None
SOUND={35:('SkillVisual/Source/lhq.ogg','d86dd01345623ba9a663ffc0d881574d04b0c683c7f9ee355311e39a02b1524a'),36:('SkillVisual/JiayeSource/jyt.ogg','55f53f3f0398a35a3ffb8eac679479944c9ae14e7873f395d476c6ec9f9d1b8e')}
HUMAN='res://assets/characters/monster_10019.gltf';RABBIT='res://assets/characters/monster_10025.gltf';MALE='res://assets/characters/player_unity_1011.gltf';FEMALE='res://assets/characters/player_unity_10212.gltf'
PHASES={'human_nonlethal':['receipt','original_audio','natural_tail'],'human_lethal':['receipt','original_audio','natural_tail'],'human_miss':['receipt','miss_tail'],
'generation_retirement':['receipt','retired_gen1','receipt','new_life','stale_owner_callback'],'wrong_socket_position':['receipt','negative_tail'],'wrong_socket_parent':['receipt','negative_tail'],
'rabbit_regression':['receipt','original_audio','rabbit_tail'],'female_boundary':['receipt'],
 'target_same_frame_exit':['receipt','same_frame_exit','receipt','after_natural_audio','after_audio_same_frame_exit'],
 'caster_same_frame_exit':['receipt','same_frame_exit','receipt','after_natural_audio','after_audio_same_frame_exit']}
COUNTS=['ChantCount','ImpactCount','HitSoundCount','HurtCount','DeathCount','DamageTextCount','MissTextCount','ActiveVisualCount','ActiveFeedbackTextCount','activeSound','ownerExitCount']
FLAGS=['cast','impact','hurt','death','damageText','missText']
STANDARD=set('group phase skill stage sourceClientSkillId targetGeneration firstEvent lastEvent cast impact hurt death damageText missText diagnostic ChantCount ImpactCount HitSoundCount HurtCount DeathCount DamageTextCount MissTextCount ActiveVisualCount ActiveFeedbackTextCount activeSound soundPlaying streamLength soundPath ownerExitCount impactAge placement impactPosition impactOwnSocket socketPath socketPosition socketParent casterInstance casterModel targetInstance targetModel targetId targetDead targetClip'.split())
def validate(raw,input_sha,producer):
    r=strict(raw);scope=CONTRACT['scope']
    need(type(r) is dict and set(r)=={'schema','passed','error','checks','assertions','attempts','groups','observations','failures','inputSha256','producer',*scope},'result_fields')
    need(r['schema']==CONTRACT['producerSchema'] and r['passed'] is True and r['error'] is None and r['failures']==[],'complete_pass')
    need(hex64(input_sha) and r['inputSha256']==input_sha,'parent_host_sha')
    need(type(producer) is dict and set(producer)=={'Path','Sha256','Mvid','DiskMvid','LoadKind'} and r['producer']==producer,'external_producer_match')
    need(hex64(producer['Sha256']) and producer['Mvid']==producer['DiskMvid'] and type(producer['Mvid']) is str and re.fullmatch('[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}',producer['Mvid']) and type(producer['Path']) is str and Path(producer['Path']).is_absolute() and producer['LoadKind'] in ('godot-byte-loaded-mvid-verified','assembly-location-mvid-verified'),'producer_identity')
    need(all(type(r[k]) is bool and r[k] is v for k,v in scope.items()),'honest_scope')
    labels=CONTRACT['orderedLabels'];need(integer(r['checks']) and r['checks']==104 and r['assertions']==labels,'ordered_labels')
    wanted=[{'group':x.split('.')[0],'label':x,'passed':True} for x in labels]
    need(r['attempts']==wanted and all(x['passed'] is True for x in r['attempts']),'exact_attempts')
    need(r['groups']==[{'name':g,'passed':True,'cleanupComplete':True,'error':None} for g in CONTRACT['groups']] and all(g['passed'] is True and g['cleanupComplete'] is True for g in r['groups']),'all_twenty_groups_clean')
    obs=r['observations'];need(type(obs) is list and len(obs)<=100,'observations_bound')
    expected=[(g,p) for g in CONTRACT['groups'] for p in PHASES[g[5:]]]
    need(all(type(o) is dict for o in obs) and [(o.get('group'),o.get('phase')) for o in obs]==expected,'ordered_observation_phases')
    def one(g,p):
        rows=[o for o in obs if o['group']==g and o['phase']==p];need(len(rows)==1,'one_observation');return rows[0]
    for o in obs:
        k=int(o['group'][2:4]);kind=o['group'][5:]
        if 'stage' not in o:continue
        need(set(o)==STANDARD and o['skill']==k and type(o['skill']) is int,'observation_shape')
        need(type(o['stage']) is str and re.fullmatch('luohan-jiaye-human-[1-9][0-9]*',o['stage']),'stage_identity')
        need(all(integer(o[n],0,100) for n in COUNTS) and o['activeSound']<=1 and o['ownerExitCount']<=1,'integer_counts')
        need(all(o[f] is None or type(o[f]) is bool for f in FLAGS) and type(o['soundPlaying']) is bool and type(o['impactOwnSocket']) is bool and type(o['targetDead']) is bool,'boolean_fields')
        need(o['soundPath']==SOUND[k][0] and o['socketPath']==('$hit/0' if k==35 else '$hit/1'),'own_source_paths')
        need(o['streamLength'] is None or number(o['streamLength'],.01,2),'stream_length')
        need(o['impactAge'] is None or number(o['impactAge'],0,2),'impact_age')
        need(o['impactPosition'] is None or vector(o['impactPosition']),'impact_vector');need(o['socketPosition'] is None or vector(o['socketPosition']),'socket_vector')
        need(o['casterModel']==(FEMALE if kind=='female_boundary' else MALE) and o['targetModel']==(RABBIT if kind=='rabbit_regression' else HUMAN),'actual_model_paths')
        need(type(o['targetId']) is int and o['targetId']==(105001 if kind=='rabbit_regression' else 105004),'actual_target_id')
        need(all(type(o[x]) is str and o[x].isdigit() and int(o[x])>0 for x in ['casterInstance','targetInstance']),'actual_instance_ids')
        if o['phase']=='receipt':
            need(type(o['sourceClientSkillId']) is int and o['sourceClientSkillId']==(11069 if k==35 else 11070) and integer(o['targetGeneration'],1,2),'original_book_mapping')
            need(integer(o['firstEvent'],1) and integer(o['lastEvent'],1) and 3<=o['lastEvent']-o['firstEvent']+1<=5,'event_range')
            positive=kind not in ('human_miss','wrong_socket_position','wrong_socket_parent','female_boundary')
            need(o['cast'] is (kind!='female_boundary') and o['impact'] is positive and o['hurt'] is (kind not in ('human_miss','human_lethal')) and o['death'] is (kind=='human_lethal') and o['damageText'] is (kind!='human_miss') and o['missText'] is (kind=='human_miss'),'receipt_layers')
            need(o['HitSoundCount']==(2 if kind=='generation_retirement' and o['targetGeneration']==2 else int(positive)) and o['activeSound']==int(positive) and o['soundPlaying'] is positive,'receipt_audio_once')
            if positive:
                need(o['impactOwnSocket'] is True and o['socketParent']=='$hit','original_socket_parent')
                if kind=='rabbit_regression':
                    need(o['placement']==('new-monster10025-hit-anchor-v1' if k==35 else 'new-gs36-rabbit-hit1-anchor-v1') and near(o['impactPosition'],[-.7100001,-.37,.050000012] if k==35 else [0,-.30000004,.208]) and near(o['socketPosition'],[0,.0076,-.0255] if k==35 else [0,.0394,0]),'rabbit_own_placement')
                else:need(o['placement']==f'gs{k}-monster10019-original-hit{0 if k==35 else 1}-v1' and near(o['impactPosition'],[0,0,0]) and near(o['socketPosition'],[0,0,0] if k==35 else [0,.642,0]),'human_no_compensation')
            else:need(o['placement'] is None and o['impactAge'] is None,'no_partial_impact')
    for g in CONTRACT['groups']:
        k=int(g[2:4]);kind=g[5:]
        if kind in ('human_nonlethal','human_lethal','rabbit_regression'):
            a=one(g,'original_audio');need(set(a)=={'group','phase','path','sha256','length','actualLength','playing'} and a['path']==SOUND[k][0] and a['sha256']==SOUND[k][1] and a['playing'] is True and number(a['length'],.01,2) and a['length']==a['actualLength'],'original_audio_bytes')
        if kind in ('human_nonlethal','human_lethal'):
            t=one(g,'natural_tail');need(set(t)=={'group','phase','impactEnd','chantEnd','soundDone','particles','start','middle','castStart','castMiddle','activeVisual','activeSound','activeText','targetDead','targetClip'},'tail_fields')
            need(number(t['impactEnd'],1.5,2) and number(t['chantEnd'],.4666667 if k==35 else .6,1) and t['soundDone'] is True and type(t['particles']) is int and t['particles']==(8 if k==35 else 6),'original_natural_lifetimes')
            need(all(vector(t[x],4) for x in ['start','middle','castStart','castMiddle']) and t['start']!=t['middle'] and t['castStart']!=t['castMiddle'],'actual_weighted_pose_motion')
            need(all(type(t[x]) is int and t[x]==0 for x in ['activeVisual','activeSound','activeText']) and t['targetDead'] is (kind=='human_lethal') and t['targetClip']==('death' if kind=='human_lethal' else 'idle'),'natural_tail_cleanup')
        if kind in ('human_miss','wrong_socket_position','wrong_socket_parent','rabbit_regression'):
            t=one(g,{'human_miss':'miss_tail','rabbit_regression':'rabbit_tail'}.get(kind,'negative_tail'));need(t['ActiveVisualCount']==t['ActiveFeedbackTextCount']==t['activeSound']==0,'feedback_tail_cleanup')
        if kind=='generation_retirement':
            old=one(g,'retired_gen1');need(old['activeSound']==old['ActiveVisualCount']==old['ownerExitCount']==0 and old['soundPlaying'] is False,'immediate_retirement')
            n=one(g,'new_life');need(set(n)=={'group','phase','oldInstance','newInstance','generation','hitSoundCount','activeSound','sameAdapter','syntheticGenerationSnapshot'} and n['oldInstance']!=n['newInstance'] and n['generation']==2 and type(n['generation']) is int and n['hitSoundCount']==2 and n['activeSound']==1 and n['sameAdapter'] is True and n['syntheticGenerationSnapshot'] is True,'new_actor_same_adapter')
            stale=one(g,'stale_owner_callback');need(stale['targetInstance']==n['newInstance'] and stale['targetGeneration']==2 and stale['soundPlaying'] is True and stale['activeSound']==stale['ownerExitCount']==1 and stale['HitSoundCount']==2,'stale_owner_not_current')
            receipts=[o for o in obs if o['group']==g and o['phase']=='receipt'];need(receipts[0]['stage']==receipts[1]['stage'] and receipts[0]['targetInstance']==n['oldInstance'] and receipts[1]['targetInstance']==n['newInstance'] and receipts[1]['firstEvent']>receipts[0]['lastEvent'],'new_receipt_not_batch_copy')
        if kind in ('target_same_frame_exit','caster_same_frame_exit'):
            for phase in ('same_frame_exit','after_audio_same_frame_exit'):
                e=one(g,phase);need(e['activeSound']==e['ActiveVisualCount']==e['ownerExitCount']==0 and e['soundPlaying'] is False,'same_frame_cleanup')
            e=one(g,'after_natural_audio');need(e['activeSound']==0 and e['soundPlaying'] is False and e['ownerExitCount']==1 and number(e['impactAge'],.01,1.499999) and e['impactOwnSocket'] is True,'watch_survives_real_sound_finished')
            a,b=[o for o in obs if o['group']==g and o['phase']=='receipt'];need(a['targetInstance']!=b['targetInstance'] and a['casterInstance']!=b['casterInstance'] and a['stage']!=b['stage'],'late_case_has_fresh_actors')
    return {'passed':True,'groups':20,'checks':104,'inputSha256':input_sha,'clientSha256':producer['Sha256'],'mvid':producer['Mvid'],'resultSha256':hashlib.sha256(raw).hexdigest(),**scope}
def main():
    p=argparse.ArgumentParser();p.add_argument('result');p.add_argument('--input-sha256',required=True);p.add_argument('--producer',required=True);a=p.parse_args()
    with open(a.result,'rb') as f:raw=f.read(CONTRACT['resultByteLimit']+1)
    with open(a.producer,'rb') as f:producer=strict(f.read(CONTRACT['resultByteLimit']+1))
    print(json.dumps(validate(raw,a.input_sha256,producer),indent=2))
if __name__=='__main__':main()
