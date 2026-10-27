#!/usr/bin/env python3
import json,hashlib,pathlib
root=pathlib.Path(__file__).resolve().parent;d=json.loads((root/'config/quest1202-source-and-new-policy.json').read_text());q=d['sourceFields'];checks=[]
def check(name,ok):
 if not ok:raise AssertionError(name)
 checks.append(name)
check('entire original row canonical SHA',hashlib.sha256(json.dumps(q,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode()).hexdigest()==d['sourceQuestSha256']=='3c348b913aeaed6515a4acb0a2e1e22351818414515c154c48ea239ad22575e6')
check('quest1202 only',q['questTypeID']==1202)
check('actual prerequisite1201',q['questReqQuests']==[1201])
check('same original publisher/verifier13420',q['questPublisher']==q['questVerifier']=={'objType':2,'objID':13420})
check('only KillNPC1087 three',q['questConditions']==[{'conditionType':2,'conditionIds':[1087],'conditionNum':3,'conditionArgs':[4],'conditionFlags':[False,False],'forNavInfo':{'objType':0,'objID':0}}])
check('only Exp200 fixed interpretation explicit',q['questRewardCheques']==[{'chequeType':1,'chequeValue':200,'isExtra':False,'chance':0.0}])
check('no source reward items',q['questRewardItems'] is None)
for key in ['questReqExtra','questInitExtra','questRewardExtra','questSubmitTest','questSubmitRevise','questWatchPlay']:
 check(key+' has no scripts',q[key]=={'scriptIDs':None,'scriptArgs':None})
check('all five script slots empty',q['questScripts']==[{'scriptIDs':None,'scriptArgs':None}]*5)
check('source career/level fixed seed compatible',q['questReqMinLv']==1 and q['questReqMaxLv']==0 and q['questReqCareer']==2)
check('unsupported cancellation cost retained',q['questCancelCost']==10)
check('no clientWritable totalXP',d['extraXpWritableField'] is False)
print(json.dumps({'status':'PASS','passed':len(checks),'checks':checks},ensure_ascii=False,indent=2))
