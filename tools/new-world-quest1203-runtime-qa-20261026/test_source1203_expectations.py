import copy,hashlib,json
from pathlib import Path
q=json.loads(Path(__file__).with_name('source1203-exact-expectations.json').read_text())['sourceFields']
def audit(v):
 assert hashlib.sha256(json.dumps(v,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode()).hexdigest()=='eccd59896f8d0f3474ef558a38d2135609a0ce6507d53b1d3c0a08ee26efe5e0'
 assert v['questReqQuests']==[1202] and v['questPublisher']=={'objType':2,'objID':13420} and v['questVerifier']=={'objType':2,'objID':13548}
 assert v['questRewardCheques']==[{'chequeType':1,'chequeValue':650,'isExtra':False,'chance':0.0}] and v['questRewardItems'] is None
 assert v['questConditions']==[{'conditionType':8,'conditionIds':[2],'conditionNum':1,'conditionArgs':[1],'conditionFlags':[True,False],'forNavInfo':{'objType':1,'objID':2}}]
 for k in ['questReqExtra','questInitExtra','questRewardExtra','questSubmitTest','questSubmitRevise','questWatchPlay']:assert v[k]=={'scriptIDs':None,'scriptArgs':None}
 assert all(s=={'scriptIDs':None,'scriptArgs':None} for s in v['questScripts'])
checks=[];audit(q);checks.append({'name':'exact_full_row650_and_landmark_not_NPC','passed':True})
for key,value in [('chequeType',2),('chequeValue',651),('isExtra',True),('chance',1.0)]:
 v=copy.deepcopy(q);v['questRewardCheques'][0][key]=value
 try:audit(v);passed=False
 except AssertionError:passed=True
 checks.append({'name':'reject_reward_'+key,'passed':passed})
assert all(x['passed'] for x in checks);print(json.dumps({'status':'PASS_EXACT_SOURCE1203_EXPECTATIONS','checks':checks,'unknownOriginalEscortOrCombatRecovered':False,'originalChanceSemanticsRecovered':False},indent=2))
