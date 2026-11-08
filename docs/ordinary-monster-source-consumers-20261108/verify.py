"""Offline source-field/consumer comparison; never activates NPC behavior."""
from pathlib import Path
import collections
import hashlib
import json
import subprocess
import sys

here=Path(__file__).resolve().parent
m=json.loads((here/'manifest.json').read_text());raw={};checks={}
for p,h in m['files'].items():
    raw[p]=subprocess.check_output(['git','-C',sys.argv[1],'show',m['commit']+':'+p])
    checks['hash:'+p]=hashlib.sha256(raw[p]).hexdigest()==h
def has(path,term):checks[term]=term in raw[path].decode('utf-8-sig')
registry=json.loads(raw['config/new-configured-world/all31-monster-registry.v1.json'])
support=json.loads(raw['server-business/All31MonsterRegistry/config/source-support.json'])
source={p['charTypeId']:p for p in support['prototypeRows']}
reaction={p['prototypeId']:p for p in json.loads(raw['server-business/Online/OrdinaryReaction/source-reaction-capabilities.v1.json'])}
rows=registry['monsters'];allowed=[r for r in rows if r['sourceJoinCombat'] and not r['sourceUndead']]
def canon(v):return json.dumps(v,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False).encode()
checks['prototype_identity_matches_source_support']=all(hashlib.sha256(canon(source[r['prototypeId']])).hexdigest()==r['canonicalDecodedPrototypeSha256'] for r in rows)
checks['outcombat_flag_matches_source']=all(r['sourceOutCombatRevive']==source[r['prototypeId']]['charFlags']['isOutCombatRevive'] for r in rows)
reasons=collections.Counter();eligible=[]
for r in rows:
    p=reaction.get(r['prototypeId']);reason='eligible'
    if not r['sourceJoinCombat'] or r['sourceUndead']:reason='readonly_combat_admission'
    elif p is None:reason='reaction_source_missing'
    elif p['modelId']!=r['modelId']:reason='model_mismatch'
    elif not p['joinCombat'] or p['undead']:reason='reaction_source_noncombat'
    elif p['keepDirection']:reason='keep_direction'
    elif p['staticBody']:reason='static_body'
    elif p['runSpeed']<=0:reason='no_positive_run_speed'
    reasons[reason]+=1
    if reason=='eligible':eligible.append(r)
checks['bounded_counts']=(len(rows),len(allowed),len(eligible),len(source))==(6097,6088,6005,64)
checks['reaction_speed_matches_retained_source']=all(reaction[r['prototypeId']]['runSpeed']==source[r['prototypeId']]['speedRun'] for r in eligible)
checks['all_eligible_source_run_speed_one']=all(reaction[r['prototypeId']]['runSpeed']==1 for r in eligible)
falseflag=[r for r in allowed if not r['sourceOutCombatRevive']]
checks['outcombat_false_not_no_respawn']=len(falseflag)==46 and sum(r['respawn'] for r in falseflag)==44
checks['pilot_source_sense_zero']=source[1183]['senseRadius']==0 and source[1183]['aiScriptId']==457
contract=raw['server-business/All31MonsterRegistry/src/Contracts.cs'].decode()
checks['source_ai_fields_not_in_runtime_row']=all(name not in contract for name in ['AiScriptId','SenseRadius','CombatRadius','MinRespawnTime','MaxRespawnTime'])
generate=raw['server-business/All31MonsterRegistry/tools/generate.py'].decode()
checks['generator_omits_ai_script_and_sense']=all(name not in generate for name in ['aiScriptId','senseRadius'])
has('server-business/All31Combat/core/CombatMapRegistry.cs','rows.Where(x=>x.SourceJoinCombat&&!x.SourceUndead)')
has('server-business/Online/OrdinaryReaction/NewConfiguredOrdinaryReactionSource.cs','!s.KeepDirection&&!s.StaticBody&&s.RunSpeed>0')
has('server-business/Online/OrdinaryReaction/NewConfiguredOrdinaryProximityPolicy.cs','Map=3,Prototype=1183,Model=4058')
has('server-business/Online/OrdinaryReaction/NewConfiguredOrdinaryProximityPolicy.cs','Detection=6')
has('server-business/Online/New_ConfiguredManualLevelCombatSession.Proximity.cs','NewConfiguredOrdinaryReactionSource.Eligible(t.Identity)')
has('server-business/All31Combat/core/WorldCombatCore.cs','target.Hp<=0&&target.Identity.Respawn')
has('server-business/Online/New_ConfiguredOrdinaryChasePolicy.cs','Speed=2,StopRange=1.2,Leash=12')
has('docs/qa/ORDINARY_REACTION_20261029.md','do not interpret Unity aiScriptId as a PC GS policy number')
heads=json.loads((here.parent/'ordinary-quest-abandonment-gap-20261108/published-heads.json').read_text())
paths=['server-business/All31MonsterRegistry/src/Contracts.cs','server-business/All31MonsterRegistry/tools/generate.py','server-business/Online/OrdinaryReaction','server-business/Online/New_ConfiguredOrdinaryChasePolicy.cs']
groups=collections.defaultdict(list)
for head in heads['heads']:
    tree=subprocess.check_output(['git','-C',sys.argv[1],'ls-tree',head['commit'],'--',*paths]).decode();groups[tree].append(head['commit'])
base=subprocess.check_output(['git','-C',sys.argv[1],'ls-tree',m['commit'],'--',*paths]).decode()
projection=[dict(prototype=p['charTypeId'],ai_script_id_raw=p['aiScriptId'],sense_radius_raw=p['senseRadius'],run_speed_raw=p['speedRun'],combat_radius_raw=p['combatRadius'],min_respawn_raw=p['minRespawnTime'],max_respawn_raw=p['maxRespawnTime'],outcombat_flag=p['charFlags']['isOutCombatRevive'],source_rows=sum(r['prototypeId']==p['charTypeId'] for r in rows)) for p in sorted(source.values(),key=lambda p:p['charTypeId'])]
print(json.dumps(dict(kind='static_source_consumer_matrix_not_original_ai_admission',commit=m['commit'],passed=all(checks.values()),checks=checks,eligibility_reason_counts=dict(reasons),source_prototypes=projection,outcombat_false_rows=[dict(entity=r['entityId'],map=r['mapId'],prototype=r['prototypeId'],respawn=r['respawn']) for r in falseflag],retaliation_new_policy=json.loads(raw['server-business/Online/OrdinaryReaction/ordinary-retaliation-policy.v1.json']),published_path_comparison=dict(heads=len(heads['heads']),paths=paths,same_as_main=len(groups[base]),absent=len(groups['']),other=sum(len(v) for k,v in groups.items() if k not in ('',base)),groups=[dict(tree=k,heads=len(v),representative=v[0]) for k,v in groups.items()])),indent=2))
sys.exit(0 if all(checks.values()) else 1)
