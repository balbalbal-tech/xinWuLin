from pathlib import Path
import sys,json,hashlib
sys.dont_write_bytecode=True
T=Path(__file__).resolve().parents[1];R=T.parent
sys.path.insert(0,str(R/'population-task-acceptance-matrix-20261026'));import acceptance_catalog as a
_,buffers=a.checked_inputs();tables,proof,hashes=a.decode_sources(buffers)
q=a.by_unique(tables['quest_prototype'],'questTypeID')[1203]
sha=lambda v:hashlib.sha256(json.dumps(v,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode()).hexdigest()
assert sha(q)=='eccd59896f8d0f3474ef558a38d2135609a0ce6507d53b1d3c0a08ee26efe5e0'
assert q['questPublisher']=={'objType':2,'objID':13420} and q['questVerifier']=={'objType':2,'objID':13548}
assert q['questRewardCheques']==[{'chequeType':1,'chequeValue':650,'isExtra':False,'chance':0.0}]
assert q['questReqQuests']==[1202] and q['questConditions']==[{'conditionType':8,'conditionIds':[2],'conditionNum':1,'conditionArgs':[1],'conditionFlags':[True,False],'forNavInfo':{'objType':1,'objID':2}}]
spawns=a.by_unique(tables['creature_spawn'],'spawnId');npc=[]
for sid,proto,pin in [(13420,1002,'4afaf8687a00c1e56a65e732041631b229408b7b9f2c679ef1b576b7122b2fa4'),(13548,1067,'67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94')]:
 row=spawns[sid];assert row['entry']==proto and row['map_id']==1 and hashes['creature_spawn'][sid]==pin;npc.append({'source':row,'binaryRowSha256':pin})
guide=json.loads((R/'new-world-quest1203-explorer-source-20261026/evidence/landmark2.json').read_text())['rows'][0]
assert sha(guide)=='8f7197ba348f5c177b03ab9de23fe63352c2b8759747f6368c93d24462313682' and guide['Id']==2 and guide['map_id']==guide['map_type']==1
model=(T/'overlay/client/UI/NewQuest1203ViewModel.cs').read_text();texts=json.loads((T/'evidence/quest1203-source-texts.json').read_text())['texts']
for text in texts:
 if text['text']:assert text['text'] in model
 else:assert '原任务描述缺失' in model
assets=json.loads((R/'new-world-quest1202-ui-20261026/evidence/asset-dependencies.json').read_text())
for dep in assets:
 p=R/dep['sourcePath'];assert p.stat().st_size==dep['bytes'] and hashlib.sha256(p.read_bytes()).hexdigest()==dep['sha256']
(T/'evidence/asset-dependencies.json').write_text(json.dumps(assets,ensure_ascii=False,indent=2)+'\n')
(T/'evidence/source-verification.json').write_text(json.dumps({'status':'PASS','checks':7,'worlddbSha256':a.WORLD,'questSource':q,'questSha256':sha(q),'npcs':npc,'guideSource':guide,'guideCanonicalSha256':sha(guide),'sourceTextChecks':texts,'assetCount':len(assets)},ensure_ascii=False,indent=2)+'\n')
print('PASS7 source checks: fresh pinned WorldDB quest/NPCbinary rows; Guide2 identity; originaltexts; six existingTaskForm assets')
