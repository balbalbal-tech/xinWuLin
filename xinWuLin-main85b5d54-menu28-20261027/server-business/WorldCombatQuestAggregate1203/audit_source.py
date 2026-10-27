#!/usr/bin/env python3
import pathlib,json,hashlib
p=pathlib.Path(__file__).resolve().parent
q=json.loads((p/'config/quest1203.json').read_text())['sourceFields']
h=hashlib.sha256(json.dumps(q,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode()).hexdigest()
assert h=='eccd59896f8d0f3474ef558a38d2135609a0ce6507d53b1d3c0a08ee26efe5e0'
assert q['questReqQuests']==[1202]
assert [q[k] for k in ['questReqMinLv','questReqMaxLv','questReqCareer','questReqSect','questReqGender','questReqCamp']]==[1,0,2,0,0,0]
assert q['questPublisher']=={'objType':2,'objID':13420} and q['questVerifier']=={'objType':2,'objID':13548}
assert q['questReqCheques'] is None and q['questReqItems'] is None and q['questRewardItems'] is None
assert q['questRewardCheques']==[{'chequeType':1,'chequeValue':650,'isExtra':False,'chance':0.0}]
for k in ['questReqExtra','questInitExtra','questRewardExtra','questSubmitTest','questSubmitRevise','questWatchPlay']:
 assert q[k]=={'scriptIDs':None,'scriptArgs':None},k
assert len(q['questScripts'])==5 and all(s=={'scriptIDs':None,'scriptArgs':None} for s in q['questScripts'])
assert q['questConditions']==[{'conditionType':8,'conditionIds':[2],'conditionNum':1,'conditionArgs':[1],'conditionFlags':[True,False],'forNavInfo':{'objType':1,'objID':2}}]
assert q['questFlags']['isAutoAccept']==False and q['questFlags']['isAutoSubmit']==False and q['questFlags']['isStoryMode']==False
print('PASS exact full quest row hash; prerequisites, level/career/reward, all empty script hooks, typed Guide2')
