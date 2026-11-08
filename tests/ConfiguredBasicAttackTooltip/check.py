"""Static production-text contract only. Does not compile or run Godot/Host."""
import hashlib,json,pathlib,subprocess
root=pathlib.Path(__file__).resolve().parents[2]
path='client/Business/New_ConfiguredWorldMain.BasicAttack.cs'
baseline='5f3100d4671c51baf77ef8ddb5b7acac71a180d7'
old='复用当前服务端普通攻击；先点击怪物选择并攻击。没有技能学习、装备授予或原版公式。'
new='NEW普通攻击：先点击怪物选择并攻击。伤害采用已接入的部分来源公式，部分输入仍为NEW。此入口不提供技能学习或装备技能。'
def read(p):return (root/p).read_text()
before=subprocess.check_output(['git','show',baseline+':'+path],cwd=root).decode()
current=read(path)
checks={
 'only_tooltip_and_title_literals_changed':before.count(old)==1 and current==before.replace(old,new).replace('NEW 徒手 · 非原版技能栏','NEW 普通攻击 · 非原版技能栏'),
 'neutral_title_not_invented_equipment_state':'Text="NEW 普通攻击 · 非原版技能栏"' in current and 'NEW 徒手 · 非原版技能栏' not in current,
 'tooltip_bound_to_existing_button':f'TooltipText="{new}"' in current,
 'existing_dispatch_retained':'AttackAll31Monster(entity);RefreshBasicAttackBar();' in current,
 'capture_calls_actual_source_formula':'var r=NewOrdinarySourceDamagePolicy.Resolve(rootHash,target,weapon);' in read('server-business/All31Combat/core/TrainingDamagePolicy.cs'),
 'source_formula_keeps_new_input_boundary':'not-original-full-actor-or-dual-sampler;no-native-RNG-claim' in read('server-business/All31Combat/core/SourceDamagePolicy.cs'),
 'source_formula_uses_recovered_resolver':'PhysicalDamageResolver.Resolve(input' in read('server-business/All31Combat/core/SourceDamagePolicy.cs'),
}
wire=read('shared/New_ConfiguredAll31CombatProtocol.cs').split('public sealed record NewConfiguredAll31Attack(',1)[1].split('public sealed record NewConfiguredAll31AttackResult',1)[0]
checks['no_learned_or_equipped_skill_wire']=all(x not in wire for x in ['SkillId','SkillLevel'])
print(json.dumps({'kind':'static_tooltip_and_production_contract_not_ui_runtime','baseline':baseline,'passed':all(checks.values()),'checks':checks,'fileSha256':hashlib.sha256(current.encode()).hexdigest()},indent=2))
assert all(checks.values())
