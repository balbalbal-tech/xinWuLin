"""Independent comparisons; quest decoder shared, landmark row reader independently implemented."""
from pathlib import Path
import hashlib,importlib.util,json,sys,struct
HERE=Path(__file__).resolve().parent;ROOT=HERE.parent;sys.dont_write_bytecode=True
path=ROOT/'population-task-acceptance-matrix-20261026/acceptance_catalog.py';assert hashlib.sha256(path.read_bytes()).hexdigest()=='7ee6f0b05a6b232ec2f1bd0a334c67cfe2c126b33e83b7c282e578c1f3071420'
spec=importlib.util.spec_from_file_location('independent1203_decode',path);a=importlib.util.module_from_spec(spec);sys.modules[spec.name]=a;spec.loader.exec_module(a)
pins,buffers=a.checked_inputs();tables,proof,binary=a.decode_sources(buffers);population,popsha=a.unwrap_population(buffers)
q=next(x for x in tables['quest_prototype'] if x['questTypeID']==1203);checks=[]
def check(name,test):checks.append({'name':name,'passed':bool(test)});assert test,name
h=lambda x:hashlib.sha256(x).hexdigest()
check('full_original_quest1203_row',h(a.canonical(q))=='eccd59896f8d0f3474ef558a38d2135609a0ce6507d53b1d3c0a08ee26efe5e0' and q==json.loads((ROOT/'new-world-quest1203-new-policy-20261026/evidence/quest1203.json').read_text())['sourceFields'])
check('exact_prerequisite1202',q['questReqQuests']==[1202])
check('explicit_not_auto_accept_submit',not q['questFlags']['isAutoAccept'] and not q['questFlags']['isAutoSubmit'])
check('typed_guide_not_travelnpc',q['questConditions']==[{'conditionType':8,'conditionIds':[2],'conditionNum':1,'conditionArgs':[1],'conditionFlags':[True,False],'forNavInfo':{'objType':1,'objID':2}}])
check('exact650_fixed_NEW_interpretation',q['questRewardCheques']==[{'chequeType':1,'chequeValue':650,'isExtra':False,'chance':0.0}] and q['questRewardItems'] is None)
check('level_and_career_source_mask_not_enum',q['questReqMinLv']==1 and q['questReqMaxLv']==0 and q['questReqCareer']==2)
for key in ['questReqExtra','questInitExtra','questRewardExtra','questSubmitTest','questSubmitRevise','questWatchPlay']:check(key+'_no_script',q[key]=={'scriptIDs':None,'scriptArgs':None})
check('five_script_groups_empty',q['questScripts']==[{'scriptIDs':None,'scriptArgs':None}]*5)
identities=[]
for role,spawn,proto,expected in [('publisher',13420,1002,'4afaf8687a00c1e56a65e732041631b229408b7b9f2c679ef1b576b7122b2fa4'),('verifier',13548,1067,'67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94')]:
 row=next(x for x in tables['creature_spawn']if x['spawnId']==spawn);e=next(x for x in population['entities']if x['entityId']==100000000+spawn);check(role+'_typed_spawn_reference',q['quest'+role.title()]=={'objType':2,'objID':spawn});check(role+'_original_binary_hash',binary['creature_spawn'][spawn]==expected==e['sourceRecordSha256']);check(role+'_npc_role_not_prototype_collision',e['role']=='Npc' and e['sourceTable']=='creature_spawn' and e['prototypeId']==proto and e['clientMapId']==1);identities.append({'role':role,'entity':e,'canonicalDecodedRowSha256':h(a.canonical(row)),'originalBinaryRowSha256':expected})
# Use shared indexed-block/decompression only; independent fixed-layout/varint row parser.
d=sys.modules['acceptance_pinned_decoder'];world=a.get(buffers,'map-source-linkage-20261025/inputs/worlddb.bin');block=next(b for b in d.indexed_blocks(world) if b['name']=='landmark_point');raw,_=d.decompress(block['data'],'landmark_point');check('landmark_table_pin',h(raw)=='b54b572938465e8242444a992cda885c7f4710df590707a1430cd49a4ee9c298');cursor=0
def varint():
 global cursor
 val=0
 for shift in range(0,35,7):
  byte=raw[cursor];cursor+=1;val|=(byte&127)<<shift
  if byte<128:return val
 raise AssertionError('varint_overflow')
def scalar(fmt):
 global cursor
 v=struct.unpack_from('<'+fmt,raw,cursor)[0];cursor+=4;return v
count=varint();landmarks=[]
for _ in range(count):
 start=cursor;identity=scalar('I');length=varint();name=None if length==0 else raw[cursor:cursor+length].decode('utf-8');cursor+=length;row={'Id':identity,'name':name,'map_id':scalar('I'),'map_type':scalar('I'),'x':scalar('f'),'y':scalar('f'),'z':scalar('f')};landmarks.append({'row':row,'binarySha256':h(raw[start:cursor])})
check('all81_landmarks_complete',count==81 and cursor==len(raw) and len({r['row']['Id']for r in landmarks})==81)
guide=next(r for r in landmarks if r['row']['Id']==2);check('Guide2_exact_original_map1_type1_XYZ',guide['row']=={'Id':2,'name':'耶律飞鸿','map_id':1,'map_type':1,'x':-34.79999923706055,'y':0.0,'z':-10.699999809265137})
original=(ROOT/'new-world-quest1203-explorer-source-20261026/source/GameSession.cs').read_text();body=original.split('public void SendPlayExplorer(')[1].split('\n\t}')[0];check('original363_request_only_no_completion', 'NetPacket.New(363)'in body and body.count('netPacket.Write(')==1 and 'netPacket.Write(targetGuid)'in body)
contract=json.loads((ROOT/'new-world-quest1203-explorer-source-20261026/contract.json').read_text());check('original_completion_still_not_admitted',not contract['completionAdmission'] and contract['progressDelta']==contract['rewardDelta']==0)
result={'status':'PASS','passed':len(checks),'checks':checks,'questDecoderShared':True,'landmarkRowParserIndependent':True,'worlddbSha256':a.WORLD,'populationDecodedSha256':popsha,'guide2':guide,'npcIdentities':identities,'sourceOnly':True};(HERE/'source-audit.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print('PASS',len(checks))
