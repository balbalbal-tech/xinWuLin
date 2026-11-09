from pathlib import Path
import subprocess,json,hashlib
r=Path(__file__).resolve().parents[2]
p='client/Business/New_ConfiguredWorldMain.CombatNumbers.cs'
s=(r/p).read_text();before=subprocess.check_output(['git','show','710af630ef354a3cf90cfd9ee37242e4e6072072:'+p],cwd=r).decode()
checks={'only_admitted_all31_dispatch_changes':s==before.replace('Numbers().Show(target, damage, false, currentOwner);','Numbers().Show(target, damage, false, currentOwner, confirmedDefeat:cue.Death && cue.ServerHp==0 && damage>0);'), 'miss_separate':'cue.Miss ? Numbers().ShowMiss(target, currentOwner)' in s,'current_life_guard':all(x in s for x in ['current.Generation == cue.Generation','current.LifeId == cue.LifeId','all31NumberScope == scope','all31Client.InstanceId == scope.InstanceId'])}
paths=[p,'client/Business/All31MotionState.cs','client/UI/NewConfiguredCombatNumberQueue.cs','client/UI/NewConfiguredCombatNumbers.cs','config/new-configured-world/all31-monster-registry.v1.json']
print(json.dumps({'kind':'static_production_contract_not_live_Godot','checks':checks,'passed':all(checks.values()),'sha256':{p:hashlib.sha256((r/p).read_bytes()).hexdigest() for p in paths}},indent=2));assert all(checks.values())
