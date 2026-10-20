#!/usr/bin/env python3
"""Read-only source audit, never executes old GS code or Lua."""
import hashlib, json, pathlib, re, sys
root, export, evidence = map(pathlib.Path, sys.argv[1:4])
pins = json.loads((root/'docs/mobile-wuying-three-impact/SOURCE_PINS.json').read_text())
checks = 0
def check(value, label):
    global checks
    assert value, label
    checks += 1
    print('PASS WUYING_THREE_SOURCE', label)
for p in pins['gsSources']:
    raw = (root/f"server-business/Online/CombatSkills/Resources/wuying/{p['gsId']}.lua").read_bytes()
    check(len(raw)==p['bytes'] and hashlib.sha256(raw).hexdigest()==p['sha256'] and hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==p['gitBlob'],f"exact_original_GBK_{p['gsId']}")
    t=raw.decode('gbk')
    x={42:30,188:30,189:85,190:136,191:188}[p['gsId']]
    check(re.search(r'damage_factor_x\s*=\s*\{\{1,'+str(x)+r'\}',t),f"L1_{p['gsId']}_X{x}")
    check(re.search(r'SKILL_MAGIC_STATE_ATTRIB\s*=.*?\{\s*\}',t,re.S),f"empty_state_{p['gsId']}")
    if p['gsId'] in (42,188,189):
        check(re.search(r'probability_factor_b\s*=\s*\{\{1,20\}',t) and re.search(r'probability_factor_x\s*=\s*\{\{1,100\}',t),f"PB20_PX100_{p['gsId']}")
    if p['gsId']==189:
        for key in ('skill_sub_skill1_probability','skill_sub_skill1_factor','skill_sub_skill2_probability','skill_sub_skill2_factor'):
            check(re.search('"'+key+r'",\{\{1,0\}',t),key+'_L1_zero')
lines=(evidence/'skills.original.txt').read_bytes().decode('gbk').splitlines();header=lines[0].split('\t')
rows={int((v:=l.split('\t'))[0]):dict(zip(header,v)) for l in lines[1:] if l.split('\t')[0].isdigit()}
for sid,nextid in [(42,'188'),(188,'189'),(189,'')]:
    r=rows[sid]
    check(all(r[k]==v for k,v in {'DamageType':'1','Series':'7','UseAR':'1','WeaponLimit':'1','NextSkillID':nextid}.items()),f"table_type_and_exact_next_{sid}")
s=next(x for x in json.loads(export.read_text())['skills'] if x['native']['spellID']==11076)
e=[x for x in s['effects'] if x['spellEffectType']==2]
check([x['spellLevelEffectID'] for x in e]==[189,201,202] and [x['spellDelayEffective'] for x in e]==[0,300,600],'Unity_source_three_effects_separate_GS_ids')
check(all(x['spellStageTrigger']==2 and x['spellDelayTrigger']==0 and x['spellEffectArgs']=='1,' and x['spellEffectiveChance']==1 and x['spellEffectMaxCount']==1 for x in e),'Unity_each_effect_stage2_damage_type_and_one_count')
check([x['spellEffectFlags']['isSubSkillDisable'] for x in e]==[True,True,False],'Unity_first_two_disable_sub_third_enabled')
check(all(not x['spellEffectFlags']['isTargetDeadable'] for x in e),'original_effects_not_dead_targetable')
profile=json.loads((root/'client/SkillVisual/Wuying/Source/wuying-three-m1.json').read_text())
v1_path=root/'client/SkillVisual/Wuying/Source/wuying-m1.json'
if not v1_path.exists(): v1_path=root.parent/'overlay/client/SkillVisual/Wuying/Source/wuying-m1.json'
v1=json.loads(v1_path.read_text())
check(profile['Tracks']==v1['Tracks'] and profile['OriginalClipSettings']==v1['OriginalClipSettings'],'v2_exact_unchanged_original_curves_and_settings')
check(profile['RuntimeExecutionPlanVersion']==2 and profile['AuthoritativeHitCount']==3 and not profile['OriginalGameplayRestored'] and 'no original byte-RNG' in profile['ExecutionBoundary'],'v2_truthful_NEW_three_hit_metadata_not_v1_one_primary_claim')
print('WUYING_THREE_SOURCE_PASS',checks)
