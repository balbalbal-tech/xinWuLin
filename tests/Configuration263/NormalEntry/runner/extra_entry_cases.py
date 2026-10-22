#!/usr/bin/env python3
import json,verify_entry as v
v.RESULTS=json.loads((v.E/'RESULTS.json').read_text())
# Complete the retained262 client profile/prerequisite checks with the current263 DLL.
for label,export in [('unsupported-profile',False),('unsupported-export-profile',True)]:
 v.godot_case('godot-equipment-'+label,'root',extra=[] if export else ['--configured-equipment-combat','true'],combat=True,export=export,custom_args=['--business-world-profile','legacy'],rejection='configured_combat_launch_root_profile_required')
for name,flag,reason in [('equipment','--mobile-equipment-crossmap-v1','mobile_multicorner_path_profile_required'),('multicorner','--mobile-multicorner-path','mobile_blade_root_endurance_isolated_profile_required'),('repeated','--mobile-repeated-v1','mobile_equipment_crossmap_profile_conflict'),('ordinary','--mobile-ordinary-creature-v1','mobile_equipment_crossmap_profile_conflict')]:
 args=v.client_args('root');at=args.index(flag);del args[at:at+(2 if flag=='--mobile-multicorner-path' else 1)]
 v.godot_case('godot-equipment-missing-'+name,'root',['--configured-equipment-combat','true'],combat=True,custom_args=args,rejection=reason)
# Explicit zero now actually supplied to the normal Host, not only to Godot.
with v.actual_host('program-task-zero',extra=['--mobile-task-flow-version','0']) as hp:v.godot_case('program-godot-task-zero',extra=['--mobile-task-flow-version','0'],upstream=hp)
with v.actual_host('program-root-task-zero','root',['--mobile-task-flow-version','0']) as hp:v.godot_case('program-godot-root-task-zero','root',['--mobile-task-flow-version','0'],upstream=hp)
# Missing source paths cannot mask malformed launch rejection.
normal=v.host_args
def nonexistent(save,p,mode='plain'):
 args=normal(save,p,mode)
 for flag in ['--mobile-bootstrap-projection','--business-data','--maps','--adventure-navigation','--mobile-navigation']:args[args.index(flag)+1]=str(v.P/'never-existing-input')
 return args
v.host_args=nonexistent
v.host_refusal('host-task-reject-before-source',['--mobile-task-flow-version','2'],expected='mobile_task_flow_version')
v.host_refusal('host-registered-reject-before-source',['--mobile-registered-skill-targets','TRUE'],expected='registered_targets_boolean')
v.host_args=normal
inputs=v.P/'inputs';inputs.mkdir(exist_ok=True)
for label,content in [('invalid-json','{broken'),('unknown-json-field','{"unknown":true}')]:
 path=inputs/(label+'.json');path.write_text(content)
 v.host_refusal('host-equipment-'+label,['--configured-equipment-combat-admission',str(path)],'root')
v.host_refusal('host-equipment-duplicate-admission',['--configured-equipment-combat-admission',str(path),'--configured-equipment-combat-admission',str(path)],'root','duplicate_option:--configured-equipment-combat-admission')
v.host_refusal('host-equipment-import',['--configured-equipment-combat-admission',str(path),'--import-characters',str(v.P/'not-opened.json')],'root','mobile_bootstrap_incompatible_option:--import-characters')
v.verify_binaries()
