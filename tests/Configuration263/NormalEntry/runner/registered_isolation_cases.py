#!/usr/bin/env python3
import json,verify_entry as v
v.RESULTS=json.loads((v.E/'RESULTS.json').read_text())
normal=v.host_args
for profile in ['combat','field']:
 def changed(save,p,mode='plain'):
  args=normal(save,p,'root');args[args.index('--mobile-blade-root-endurance')]='--mobile-blade-root-'+profile;return args
 v.host_args=changed
 v.host_refusal('host-registered-root-'+profile,['--mobile-registered-skill-targets','true'],'root','registered_targets_isolated_endurance')
 args=v.client_args('root');args[args.index('--mobile-blade-root-endurance')]='--mobile-blade-root-'+profile
 v.godot_case('godot-registered-root-'+profile,'root',['--mobile-registered-skill-targets','true'],custom_args=args,rejection='mobile_blade_root_'+profile+'_isolated_profile_required')
 v.godot_case('godot-registered-false-taskzero-root-'+profile,'root',['--mobile-registered-skill-targets','false','--mobile-task-flow-version','0'],custom_args=args)
v.host_args=normal
v.host_refusal('host-registered-health-combination',['--mobile-registered-skill-targets','true','--mobile-gs-npc-health-v2','true'],'root')
v.godot_case('godot-registered-health-combination','root',['--mobile-registered-skill-targets','true','--mobile-gs-npc-health-v2','true'],rejection='mobile_blade_root_endurance_isolated_profile_required')
v.verify_binaries()
