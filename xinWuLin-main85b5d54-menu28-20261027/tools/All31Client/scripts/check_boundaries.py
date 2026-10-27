from pathlib import Path
import json,hashlib
T=Path(__file__).resolve().parents[1];O=T/'overlay/client';main=(O/'Business/New_ConfiguredWorldMain.cs').read_text();guide=(O/'Business/New_ConfiguredGuide1203Client.cs').read_text();state=(O/'Business/All31/NewAll31CombatClientState.cs').read_text();view=(O/'Business/ConfiguredWorld/NewConfiguredWorldPresentation.All31.cs').read_text();opt=(O/'Business/New_ConfiguredWorldLaunchOptions.cs').read_text();checks={
'new_protocol_routes':all(s in main for s in ['case NewConfiguredAll31CombatProtocol.HealthPage','case NewConfiguredAll31CombatProtocol.Result']),
'input_priority_preserved':main.index('presentation.TryPickPortal(camera')<main.index('presentation.TryPickNpc(camera')<main.index('presentation.TryPickAll31Monster(camera')<main.index('presentation.TryPickCombatMonster(camera'),
'modal_capture_preserved':'if(questClient.IsOpen||quest1202.IsOpen||guide1203.IsOpen)' in main and 'if(worldMap.IsOpen)' in main,
'worldmap_only_old_mode_fixed1':'options?.CombatEnabled!=true||id==1' in main,
'guide_outside_map_not_admitted':'position.ClientMapId==1?new(generation,guideServerGeneration' in main,
'guide_map_rebind_no_reset_session':'public void ResumeAuthenticatedMap' in guide and 'view.ResetSession()' not in guide.split('public void ResumeAuthenticatedMap')[1].split('public void Authenticate(')[0],
'guide_rebind_authenticated_connection':all(s in guide for s in ['c.ConnectionGeneration!=authenticatedLocal','c.ServerConnectionGeneration!=authenticatedServer']),
'empty_map_complete_flag':'HasPublished=true' in state and 'Math.Max(1,(count+31)/32)' in state,
'not_fixed210_7':'!=210' not in state and '!=7' not in state,
'full_round_hash':'NewConfiguredAll31CombatProtocol.Hash(snapshot)' in state,
'no_hp_for_readonly':'all31Registry.Candidates.ContainsKey(r.EntityId)' in view,
'new_mode_not_auto_motion':'sourceMotion&&(!combat' in opt,
'no_guide_legacy_flag_mix':'values.ContainsKey(NewConfiguredGuide1203Protocol.ModeOption)' in opt,
'newmode_source_quest_wording':'本图NPC来源只读；任务1201/1202/1203仅在源地图1执行' in main,
'road_difference_label_retained':'未恢复半径/高度/动态障碍' in main,
'old_package_source_untouched':all(hashlib.sha256((T.parent/package/e['path']).read_bytes()).hexdigest()==e['sha256'] for package in ['new-world-combat-source-motion-20261026','new-world-combat-source-motion-r2-20261026','new-world-quest1203-client-20261026'] for m in [json.loads((T.parent/package/'manifest.json').read_text())] for e in m.get('entries',m.get('files',[])) if e['path'].startswith('overlay/'))}
assert all(checks.values()),checks
(T/'evidence/static-boundaries.json').write_text(json.dumps(checks,ensure_ascii=False,indent=2)+'\n');print('PASS',len(checks),'static source boundaries (not engine)')
