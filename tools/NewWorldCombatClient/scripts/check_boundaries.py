from pathlib import Path
root=Path(__file__).resolve().parents[1]
s=(root/'overlay/client/Business/New_ConfiguredWorldMain.cs').read_text()
checks={
 'server playable ids plus explicit combat map1': 'bool Allowed(uint id)=>playable.Contains(id)&&(options?.CombatEnabled!=true||id==1);' in s,
 'guide source allowed': 'configuration.Maps.Where(m=>Allowed(m.ClientMapId))' in s,
 'guide destination allowed': 'Allowed(m.ClientMapId)&&m.ClientMapId!=source.ClientMapId' in s,
 'portal unavailable in combat': 's.Available&&options?.CombatEnabled!=true' in s,
 'other maps explicit unavailable label': '当前NEW战斗实验未接入；请用原31图只读模式' in s,
 'direct portal action blocked': 'if(options?.CombatEnabled==true){status.Text="NEW战斗实验固定地图1；跨图请使用原31图只读模式";return;}' in s,
 'input priority portal before npc before monster': s.index('presentation.TryPickPortal')<s.index('presentation.TryPickNpc')<s.index('presentation.TryPickCombatMonster'),
 'all modal UI captures attack': '!worldMap.IsOpen&&!npcView.IsOpen&&!questClient.IsOpen&&!quest1202.IsOpen' in s,
 '1202 label context only from combat flag': 'npcView.Show(value,ReadNpc,options?.QuestPolicy is not null,options?.CombatEnabled==true);' in s,
 'accepted NPC status combat accurate': 'status.Text=value.NpcName+(options?.CombatEnabled==true?" · 来源菜单不执行；任务1201/1202可进入NEW服务端核验，其余任务/功能仍只读"' in s,
 'new1202 opt in source menu': 'options?.CombatEnabled==true&&key is "quest:1202:publisher" or "quest:1202:verifier"' in s,
}
for k,v in checks.items():
 print(('PASS ' if v else 'FAIL ')+k)
assert all(checks.values())
print('RESULT',len(checks),'static boundary checks PASS; actual engine not implied')
