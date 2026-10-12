#!/usr/bin/env python3
"""Read-only original-art and wiring checks. Never launches SDK/engine or writes source."""
import argparse,hashlib,json,pathlib,re
p=argparse.ArgumentParser();p.add_argument('--base',type=pathlib.Path,required=True);p.add_argument('--overlay',type=pathlib.Path,required=True);a=p.parse_args()
checks=[]
def check(v,n):
 if not v:raise AssertionError(n)
 checks.append(n)
def read(rel):
 f=a.overlay/rel
 return (f if f.is_file() else a.base/rel).read_bytes()
selected=json.loads(read('docs/equipment-appearance-20261012/source-bindings.json'))['items']
closure={}
for uid,gs,model,key in [(1001,[0,3,53],3009,'wea_knife_5'),(1010,[0,8,86],4229,'wea_spear_10')]:
 item=next(x for x in selected if x['native']['itemTypeID']==uid)
 check(item['native']['itemCatalog']==gs,key+'_exact_gs_tuple')
 check(item['equipment']['handType']==2 and item['equipment']['itemModeId']==model,key+'_original_right_hand')
 check(item['model']['native']['strFile']==key and item['model']['native']['Id']==model,key+'_original_resource')
 prefix='client/assets/characters/'
 gltf=json.loads(read(prefix+key+'.gltf'))
 check(gltf['asset']['version']=='2.0',key+'_gltf_version')
 files=[key+'.gltf']+[x['uri'] for x in gltf['buffers']]+[x['uri'] for x in gltf.get('images',[])]
 check(files[1]==key+'.bin',key+'_same_named_buffer')
 check(all('..' not in x and not ':' in x and not x.startswith('/') for x in files),key+'_local_closure_only')
 closure[key]=[]
 for name in files:
  data=read(prefix+name);check(len(data)>0,key+'_'+name+'_present')
  closure[key].append(dict(path=prefix+name,bytes=len(data),sha256=hashlib.sha256(data).hexdigest()))
 check(len(read(prefix+key+'.bin'))==gltf['buffers'][0]['byteLength'],key+'_buffer_exact_length')
 root=gltf['nodes'][gltf['scenes'][gltf.get('scene',0)]['nodes'][0]]
 check(root.get('translation',[0,0,0])==[0,0,0] and root.get('rotation',[0,0,0,1])==[0,0,0,1] and root.get('scale',[1,1,1])==[1,1,1],key+'_root_identity')
for avatar in ['player_unity_1011','player_unity_10212']:
 gltf=json.loads(read('client/assets/characters/'+avatar+'.gltf'))
 check(any(n.get('name')=='$youshou' for n in gltf['nodes']),avatar+'_exact_right_hand_node')
 check(len(gltf.get('skins',[]))>0,avatar+'_original_skinned_body')
actor=read('client/World/ActorView.EquipmentAppearance.cs').decode()
check('ResolveSourceSocket("$youshou")' in actor,'exact_socket_no_guessed_bone')
check('RemoveSourceNode(_weaponAttachment)' in actor,'previous_weapon_is_released')
check('wea_sword_1' not in actor and 'wea_knife_1' not in actor,'no_demo_fallback')
main=read('client/Business/BusinessMain.CombatTest.cs').decode()
check(main.index('if(reply.Saved&&!WantedEnvelopeProbeOnly)')<main.index('_adventure.ObserveCombatTestEquipment('),'equipment_after_saved_gate')
view=read('client/Business/AdventureView.cs').decode()
check('SyncCombatTestEquipment();' in view and 'ClearCombatTestEquipment();' in view,'scene_ready_and_retire_wiring')
print(json.dumps(dict(passed=True,checks=len(checks),checkNames=checks,closure=closure,notRun=['C# build','Godot scene or visual verification']),ensure_ascii=False,indent=2))
