#!/usr/bin/env python3
"""Independent source-data audit. No production execution or registration."""
import hashlib,json,pathlib,sys
root=pathlib.Path(sys.argv[1]); evidence=root/'evidence'; checks=0
def check(ok,label):
 global checks
 assert ok,label
 checks+=1; print('PASS JINGANG_SOURCE_EVIDENCE '+label)
def pin(name,n,blob,sha):
 b=(evidence/name).read_bytes()
 check(len(b)==n,name+'_original_size')
 check(hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==blob,name+'_official_git_blob')
 check(hashlib.sha256(b).hexdigest()==sha,name+'_sha256')
pin('2376.lua',1412,'3de63fc728c588d4e76babe040c4e15072494ef4','203cafbd15ddc7dbbc9ef13e9e7c6f4626156ada4f9574cb2fe4d2417f5d7b60')
pin('2380.lua',1235,'52618eb1c4c1c5538760619504e4c5093ab61371','8934cc133fd06bc17c666d0213e059bb1ff8dbf99fb151f5db40f3d48e22087a')
pin('skill_sl_3002_m1.anim',466760,'ed7a4a80fbd4b49dd5072166e7ae2b63deaac7f8','4ff06f5e22098da23acde48c037e820b15bafc1621d1a4a9f7e9571c58954e43')
pin('SpellStageType.cs',80,'fa60d94db14f19de4cbeea32ad5d9e33eacc00b7','d81bc9eb7db75f6958a801c2745a74a7916200b65feb5e637fcd42617d6da553')
stage=(evidence/'SpellStageType.cs').read_text(encoding='utf-8-sig')
check([x.strip().rstrip(',') for x in stage.split('{')[1].split('}')[0].splitlines() if x.strip()]==['Chant','Channel','Cast','Cleanup','Stop'],'actual_enum_index3_is_Cleanup_not_Cast')
s=json.loads((evidence/'unity11065-source.json').read_bytes()); n=s['native']; levels=s['levels']; effects=s['effects']; c=s['casts'][0]
check(n['spellID']==11065 and s['name']=='金刚怒目','exact_unity_spell_identity')
check(n['spellLimitWeapons']==2 and n['spellLimitCareers']==8 and n['spellTargetType']==2,'source_unity_weapon_career_target_masks')
check(s['study'][0]['Id']==399 and s['study'][0]['spellid']==11065 and s['initialSkill'] and s['sourceStudySkill'],'real_Study_root399_not_child')
check(s['scriptStatus']=='literal_data_available','Unity_record_is_literal_export_not_raw_Lua_claim')
check(len(levels)==1 and levels[0]['spellStageTime']==[0,266,600,0],'actual_Unity_stage0_266_600_0')
check(levels[0]['spellCostMP']==0 and levels[0]['spellCostJuQiPoint']==0 and levels[0]['spellCDTime']==0,'Unity_display_zero_cost_and_CD_not_GS_cost_authority')
check(levels[0]['spellCastDistMax']==1.600000023841858,'original_1point6_distance_no_NEW_range_admission')
check(len(effects)==1 and effects[0]['spellLevelEffectID']==153,'single_original_effect153')
e=effects[0]
check(e['spellStageTrigger']==3 and e['spellDelayTrigger']==0,'effect_triggers_Cleanup3_with_zero_delay')
check(e['spellEffectFlags']['isMissile'] and e['spellEffectFlags']['isOnlyCreature'],'effect_missile_and_creature_flags')
check(e['spellSelectType']==5 and e['spellSelectMode']==3 and e['spellSelectArgs']==[3.0,1.0,1.0],'original_selector_preserved_not_pvp_or_AOE_claim')
check(e['spellEffectType']==2 and e['spellEffectArgs']=='1,' and e['spellEffectMaxCount']==1,'original_effect_type2_args1_max1')
check(c['animIdChant']=='skill_sl_3002' and c['animIdGo'] is None and c['goTime']==866,'source_action3002_goTime866_distinct')
check(all(c[k] is None for k in ['sfxReady','sfxGo','sfxMissile','sfxMissileHit','soundGo','spellSoundCatalog']),'empty_visual_and_channel_sound_slots_no_substitute')
check(c['missileSoundGo']=='fhqgA','missile_only_sound_key')
profile=json.loads((root/'checkout/client/SkillVisual/Jingang/Source/jingang-m1.json').read_bytes())
check(profile['DefaultStageDurationsMs']==[0,266,600,0] and profile['DefaultNominalEndMs']==866,'stage_duration_versus_nominal_cleanup')
check(len(profile['Tracks'])==123 and sum(len(t['Keys']) for t in profile['Tracks'])==981,'full_original_track_and_key_budget')
check(max(k[0] for t in profile['Tracks'] for k in t['Keys'])==.86666673 and profile['SerializedClipStopTime']==1,'keytail_not_clipped_or_stretched_to_stop')
check(profile['OriginalDamageStage']==3 and profile['SourceCostGasPoint']==2 and not profile['SourceCostOwnerIntegrated'] and not profile['OriginalGameplayRestored'] and not profile['MissileSoundExecuted'],'profile_fail_closed_gameplay_cost_and_audio_boundaries')
print('JINGANG_SOURCE_EVIDENCE_PASS '+str(checks))
