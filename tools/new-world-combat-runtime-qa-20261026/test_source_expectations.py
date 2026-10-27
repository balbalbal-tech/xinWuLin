import copy,hashlib,json
from pathlib import Path
Q=Path(__file__).resolve().parent
row=json.loads((Q/'source1202-exact-expectations.json').read_text())['quest1202'];fields=row['sourceFields']
def validate(f):
 assert hashlib.sha256(json.dumps(f,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode()).hexdigest()=='3c348b913aeaed6515a4acb0a2e1e22351818414515c154c48ea239ad22575e6'
 assert f['questTypeID']==1202 and f['questReqQuests']==[1201]
 assert f['questPublisher']==f['questVerifier']=={'objType':2,'objID':13420}
 assert f['questRewardCheques']==[{'chequeType':1,'chequeValue':200,'isExtra':False,'chance':0.0}]
 assert f['questRewardItems'] is None and f['questRewardExtra']=={'scriptIDs':None,'scriptArgs':None}
 assert f['questConditions']==[{'conditionType':2,'conditionIds':[1087],'conditionNum':3,'conditionArgs':[4],'conditionFlags':[False,False],'forNavInfo':{'objType':0,'objID':0}}]
 assert not f['questFlags']['isAutoSubmit'] and not f['questFlags']['isAutoAccept']
validate(fields);checks=[{'name':'exact_full_row_and_reward_fields','passed':True}]
for key,value in [('chequeType',2),('chequeValue',201),('isExtra',True),('chance',1.0)]:
 f=copy.deepcopy(fields);f['questRewardCheques'][0][key]=value
 try:validate(f)
 except AssertionError:checks.append({'name':'reward_'+key+'_mutation_rejected','passed':True});continue
 raise AssertionError('mutation_accepted')
print(json.dumps({'status':'PASS_PURE_EXACT_SOURCE_EXPECTATIONS','checks':checks,'originalChanceSemanticsRecovered':False,'runtimeEnabled':False},indent=2))
