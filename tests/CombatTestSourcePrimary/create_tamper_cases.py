from pathlib import Path
import json,copy,sys
valid,legacy,out=map(Path,sys.argv[1:]);base=json.loads((valid/'business-world.json').read_text());row=base['CombatTestWorld']['Players']['1'];idx=next(i for i,x in enumerate(row['Combat']['Resolutions']) if x.get('SourcePrimary'));cases={}
def add(name,fn):
 x=copy.deepcopy(base);t=x['CombatTestWorld']['Players']['1'];fn(x,t,t['Combat']['Resolutions']);cases[name]=x
add('profile_removed',lambda x,t,r:t.pop('SourcePrimary'))
for name,key,value in [('profile_unknown','PolicyId','unknown'),('profile_bad_hash','DefinitionSha256','0'*64),('profile_cursor','ReceiptCursor',0),('spent_mismatch','PotentialSpent',332),('unknown_state_input','NativeStateUnknown',True)]:
 add(name,lambda x,t,r,k=key,v=value:t['SourcePrimary'].__setitem__(k,v))
add('allocation_sum',lambda x,t,r:t['SourcePrimary']['Allocations'].__setitem__(0,66))
add('base_stat',lambda x,t,r:t['SourcePrimary']['NewBaseStats'].__setitem__(0,10))
add('modifier_nonzero',lambda x,t,r:t['SourcePrimary']['NewZeroAttackOwnerValues'].__setitem__(0,1))
add('modifier_unknown',lambda x,t,r:t['SourcePrimary']['NewZeroAttackOwnerValues'].append(0))
add('missing_zero_witness',lambda x,t,r:t['SourcePrimary'].pop('NewZeroAttackOwnerValues'))
add('stamp_missing',lambda x,t,r:r[idx].pop('SourcePrimary'))
for name,key,value in [('stamp_definition','DefinitionSha256','0'*64),('stamp_weapon_generation','WeaponGeneration',2),('stamp_weapon_magic','MagicMin',0),('stamp_target_hp','TargetHp',1),('stamp_world','WorldId','0'*32)]:
 add(name,lambda x,t,r,k=key,v=value:r[idx]['SourcePrimary']['Snapshot'].__setitem__(k,v))
for name,key,value in [('stamp_seed','ProbabilitySeed',1),('stamp_external_seed','ExternalSeed',1),('stamp_identity','IdentitySha256','0'*64)]:
 add(name,lambda x,t,r,k=key,v=value:r[idx]['SourcePrimary'].__setitem__(k,v))
add('trace_changed',lambda x,t,r:r[idx]['SourcePrimary']['Trace'].__setitem__('ExternalDrawCount',123))
add('trace_unknown',lambda x,t,r:r[idx]['SourcePrimary']['Trace'].__setitem__('IgnoreState',True))
add('stamp_on_departure',lambda x,t,r:r[0].__setitem__('SourcePrimary',copy.deepcopy(r[idx]['SourcePrimary'])))
add('stamp_on2376',lambda x,t,r:next(v for v in r if v['Intent']['SkillId']==2376).__setitem__('SourcePrimary',copy.deepcopy(r[idx]['SourcePrimary'])))
add('actual_potential_not_spent',lambda x,t,r:x['Gameplay']['Actors']['1'].__setitem__('Potential',333))
add('actual_level1',lambda x,t,r:x['Gameplay']['Actors']['1'].__setitem__('Level',1))
add('actual_route1',lambda x,t,r:x['AdventurePlayers']['1'].__setitem__('Route',1))
x=json.loads((legacy/'business-world.json').read_text());next(v for v in x['CombatTestWorld']['Players']['1']['Combat']['Resolutions'] if v['Intent']['Action']=='cast-skill')['SourcePrimary']=copy.deepcopy(row['Combat']['Resolutions'][idx]['SourcePrimary']);cases['old_profile_extra_stamp']=x
for name,x in cases.items():p=out/name;p.mkdir(parents=True,exist_ok=False);(p/'business-world.json').write_text(json.dumps(x,ensure_ascii=False,indent=2))
(out/'CASES.json').write_text(json.dumps(list(cases),indent=2)+'\n');print('tamper cases',len(cases))
