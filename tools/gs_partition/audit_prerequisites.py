#!/usr/bin/env python3
"""Authenticate complete 261..267 source references. Read-only; never admission."""
import argparse, hashlib, json
from pathlib import Path
PINS={
 'gtask_main.txt':'7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926',
 'gtask_condition.txt':'07142c8fc043276b71d4c61b16cfaadc86f86006f7c07672938e90ecc93af025',
 'gtask_prize.txt':'2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f'}
def require(ok,why):
 if not ok: raise ValueError(why)
def audit(raw):
 tables={}
 for name,digest in PINS.items():
  b=raw[name];require(len(b)<1024*1024 and hashlib.sha256(b).hexdigest()==digest,'source_pin:'+name)
  tables[name]=[(n,line.split('\t')) for n,line in enumerate(b.decode('gb18030').splitlines(),1)]
 def row(name,key,id):
  matches=[(n,c) for n,c in tables[name] if len(c)>key and c[key]==str(id)]
  require(len(matches)==1,'unique_reference'); n,c=matches[0];return {'id':id,'line':n,'cells':c}
 def refs(value,table):
  return [row(table,0,int(x)) for x in value.split('&')] if value else []
 tasks=[]
 for id in range(261,268):
  m=row('gtask_main.txt',1,id);c=m['cells'];require(len(c)==14 and c[9:13]==['3;50','3;50','-1','-1'],'original_room_rules')
  tasks.append({'taskId':id,'main':m,'acceptConditions':refs(c[5],'gtask_condition.txt'),'finishConditions':refs(c[6],'gtask_condition.txt'),'acceptActions':refs(c[7],'gtask_prize.txt'),'finishActions':refs(c[8],'gtask_prize.txt')})
 def cells(table,id):return row(table,0,id)['cells']
 require(cells('gtask_condition.txt',805)[1:3]==['Sex','1'] and cells('gtask_condition.txt',806)[1:3]==['Sex','2'],'sex_not_career')
 require(cells('gtask_condition.txt',7000)[1:6]==['Equip','2','0','0','10015'],'exact_prerequisite_weapon')
 require(cells('gtask_prize.txt',244)[1:4]==['Item','0,0,10015,1,1,-1,-1,-1,-1,-1,-1','侠少护腕'],'original_weapon_reward')
 require(cells('gtask_prize.txt',253)[1:4]==['Item','2,96,1,1','新手上衣包'],'package_not_cloth')
 require(cells('gtask_prize.txt',246)[1:3]==['Exp','20'],'package_xp')
 require(cells('gtask_prize.txt',254)[1:4]==['Item','0,102,45,1,1,-1,-1,-1,-1,-1,-1','新手玉佩'],'pendant_not_free_claim')
 require(cells('gtask_condition.txt',297)[1:4]==['TaskID','263','1'] and cells('gtask_condition.txt',804)[1:4]==['TaskID','263','1'],'both_source_conjuncts_preserved')
 require(cells('gtask_prize.txt',241)[1:5]==['Tv','3359','1',''] and cells('gtask_prize.txt',657)[1:5]==['Tv','3378','0','1'],'add_vs_set')
 return {'kind':'read-only-gs261-267-registration-preconditions','sourceCommit':'5988037fa7f800370581c30c23d3b12a37655a9c','sourcePins':PINS,'executionEnabled':False,'migrationEnabled':False,'tasks':tasks,
 'blockingContracts':[
  'Authoritative original Sex1/2 is absent from current schema16 named-career creation; career1/2/3 must not be used as sex.',
  'Task263 needs exact equipped0/0/10015 from task262, not the current training weapon0/5/29; reward instance and source slot2 need new pinned multi-source policy.',
  'Task264/265 reward2/96/1 is a package plus20XP, not a direct cloth grant; preserve complete reward without silently executing package contents.',
  'Preserve both297 and804 TaskID263 conjuncts plus805/806 sex predicate; do not choose a branch by NPC name alone.',
  'Root must own active/aux, completion bitmap,3359/3378, package/weapon/pendant receipts, cash and aggregate XP; do not import Adventure long IDs or old progress.',
  'Native event-to-NPC-script evidence does not prove global_task hook admission; no new contact permission.',
  'New fresh-only manifest/schema and startup capability required; schema16 source/equipment/creation policy must remain immutable.']}
def main():
 p=argparse.ArgumentParser();p.add_argument('repo',type=Path);p.add_argument('output',type=Path);a=p.parse_args()
 root=a.repo/'server-business/ModernLua/data/player-events/gtask';raw={name:(root/name).read_bytes() for name in PINS};result=audit(raw);checks=1
 for name in PINS:
  for mutation in ('append','flip','truncate'):
   changed=dict(raw);b=bytearray(raw[name]);
   if mutation=='append':b+=b'X'
   elif mutation=='flip':b[len(b)//2]^=1
   else:b=b[:-1]
   changed[name]=bytes(b)
   try:audit(changed)
   except ValueError:checks+=1
   else:raise AssertionError('accepted_source_mutation')
 require(len(result['tasks'])==7 and len(result['tasks'][3]['acceptConditions'])==3,'all_seven_tasks_and_conjuncts');checks+=1
 require(result['tasks'][3]['finishActions'][0]['id']==253 and result['tasks'][4]['finishActions'][0]['id']==253,'both_package_branches');checks+=1
 require(not result['executionEnabled'] and not result['migrationEnabled'],'no_authority');checks+=1
 a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(f'GS_PREREQUISITE_REGISTRATION {checks} PASS; seven source tasks, no profile or permission changes')
if __name__=='__main__':main()
