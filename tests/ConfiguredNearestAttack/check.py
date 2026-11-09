"""Static integration contracts only; not a live Godot input/Host test."""
from pathlib import Path
import hashlib,json,re,subprocess
r=Path(__file__).resolve().parents[2]
def read(p): return (r/p).read_text()
p='client/Business/New_ConfiguredWorldMain.NearestAttack.cs';s=read(p)
main=read('client/Business/New_ConfiguredWorldMain.cs');selector=read('client/Business/New_ConfiguredNearestAttack.cs')
server=read('server-business/All31Combat/core/Contracts.cs');click=read('client/Business/New_ConfiguredWorldMain.ClickAttack.cs')
checks={
 'same_existing_server_range':re.search(r'const double Range=([\d.]+)',server).group(1)==re.search(r'const double Range=([\d.]+)',selector).group(1)=='1.5' and 'dx*dx+dz*dz<=NewConfiguredNearestAttack.Range*NewConfiguredNearestAttack.Range' in click,
 'old_click_only_constant_factored':click==subprocess.check_output(['git','show','1f50c5c0c2e3229ba456e52cdd31fdad661e5d44:client/Business/New_ConfiguredWorldMain.ClickAttack.cs'],cwd=r).decode().replace('dx*dx+dz*dz<=1.5*1.5','dx*dx+dz*dz<=NewConfiguredNearestAttack.Range*NewConfiguredNearestAttack.Range'),
 'explicit_q_only':'Pressed:true,Echo:false,Keycode:Key.Q' in s,
 'modifiers_focus_rejected':all(x in s for x in ['key.CtrlPressed','key.AltPressed','key.MetaPressed','key.ShiftPressed','BasicAttackTextFocused','BasicAttackModalOpen']),
 'owner_ready_movement_gates':all(x in s for x in ['!ClickAttackAdmitted','BasicAttackOwner is null','ClickAttackOwner is null','!all31Client.Ready','commandRevision is not null','queuedMove is not null','!GuideDestinationMotionSettled(p)']),
 'per_target_current_health_pose_geometry':all(x in s for x in ['all31Client.Published','hp.Hp<=0','!BasicAttackInputAllowed(pair.Key)','!ClickAttackTargetPosition(pair.Key,hp','!map.IsNativeOrdinarySegment(p.X,p.Z,x,z)']),
 'no_new_loop':all(x not in s for x in ['clickAttack.Begin','RequestClickAttack(','queuedMove=','SendAsync','Task.Delay']),
 'existing_single_attack_dispatch':'Candidates(),AttackAll31Monster)' in s and 'CancelClickAttack();' in s,
 'handler_before_unchanged_one':main.count('if(HandleNearestBasicAttackShortcut(input))return;')==1 and main.index('if(HandleNearestBasicAttackShortcut(input))return;')<main.index('if(HandleBasicAttackShortcut(input))return;'),
 'modal_and_death_gate_in_shared_admission':all(x in click for x in ['!PlayerHealthHeroDead','!BasicAttackModalOpen','!BasicAttackTextFocused','PlayerHealthAllowsAction']),
}
paths=[p,'client/Business/New_ConfiguredNearestAttack.cs','client/Business/New_ConfiguredWorldMain.cs','client/Business/New_ConfiguredWorldMain.BasicAttack.cs','client/Business/New_ConfiguredWorldMain.ClickAttack.cs','client/Business/New_ConfiguredWorldMain.GuideDestination.cs','server-business/All31Combat/core/Contracts.cs']
print(json.dumps({'kind':'static_not_online','passed':all(checks.values()),'checks':checks,'sha256':{p:hashlib.sha256((r/p).read_bytes()).hexdigest() for p in paths}},indent=2))
assert all(checks.values())
