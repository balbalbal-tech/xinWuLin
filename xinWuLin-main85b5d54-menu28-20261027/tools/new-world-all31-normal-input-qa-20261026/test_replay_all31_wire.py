"""Synthetic independent wire fixtures, not new actual Host/engine evidence."""
from pathlib import Path
import copy,json,hashlib
import replay_all31_wire as o
ROOT=Path(__file__).resolve().parent.parent
entries={m['clientMapId']:((m['entryX'],m['entryZ']) if m['entryX'] is not None else (m.get('experimentalNavigation',{}).get('entryX'),m.get('experimentalNavigation',{}).get('entryZ'))) for m in json.loads((ROOT/'experimental-road170-profile-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json').read_text())['maps']};inputs=o.load_inputs(ROOT);registry=json.loads((ROOT/'new-world-all31-combat-registry-20261026/config/registry.v1.json').read_text())['monsters'];by={r['entityId']:r for r in registry}
def digest(x):return hashlib.sha256(json.dumps(x,separators=(',',':')).encode()).hexdigest()
def smoke(reopened=False):
 rows=[];inst={m:hashlib.md5(str(m).encode()).hexdigest() for m in inputs};epoch=9 if reopened else 2;world=epoch;rev=3 if reopened else 0;mapid=1;damaged=reopened
 def emit(op,p,d='s2c'):
  rows.append({'direction':d,'opcode':op,'payload':p,'session':1,'seconds':len(rows)*.01,'seq':len(rows)+1})
 def pos():return {'clientMapId':mapid,'runtimeMapId':1000000+mapid,'mapEpoch':epoch,'revision':world,'x':entries[mapid][0],'z':entries[mapid][1]}
 def snap():
  rr=[{'entityId':i,'generation':1,'lifeId':f'{inst[mapid]}:{i}:1','targetRevision':2 if i==o.PERSISTENT_TARGET and damaged else 1,'hp':75 if i==o.PERSISTENT_TARGET and damaged else 100,'maxHp':100} for i in inputs[mapid][1]]
  x={'version':1,'mapId':mapid,'runtimeMapId':1000000+mapid,'mapEpoch':epoch,'worldRevision':world,'combatInstanceId':inst[mapid],'combatRevision':rev,'registrySha256':o.REGISTRY_SHA,'mapSubsetSha256':inputs[mapid][0]['subsetSha256'],'checkpoint':hashlib.sha256(f'{mapid}:{rev}'.encode()).hexdigest(),'rows':rr};return x
 def health():
  x=snap();n=max(1,(len(x['rows'])+31)//32)
  for page in range(n):emit(63029,{k:v for k,v in x.items() if k!='rows'}|{'snapshotSha256':digest(x),'page':page,'pages':n,'totalRows':len(x['rows']),'rows':x['rows'][page*32:(page+1)*32]})
 def roster():emit(63006,{'mapEpoch':epoch,'page':0,'pages':1,'entities':[{'entityId':r['entityId'],'sourceId':r['spawnId'],'prototypeId':r['prototypeId'],'generation':1,'role':'Monster'} for r in registry if r['mapId']==mapid]})
 emit(63001,{'accepted':True,'combatMode':o.MODE,'combatRegistrySha256':o.REGISTRY_SHA,'position':pos(),'all31CombatInstanceId':inst[1],'all31MapSubsetSha256':inputs[1][0]['subsetSha256']});roster();health()
 emit(63022,{'requestId':1,'operation':'Read','action':'Accept','targetEntityId':0,'mapEpoch':epoch,'worldRevision':world},'c2s')
 emit(63023,{'mapEpoch':epoch,'worldRevision':world,'version':1,'requestId':1,'accepted':True,'code':'state','mode':o.GUIDE_MODE,'policyId':o.GUIDE_POLICY,'sourceQuestRowSha256':o.GUIDE_SOURCE,'mapId':1,'view':{'phase':'NotAccepted','totalExperience':0,'questInstance':None,'explorationEvent':None,'submissionEvent':None},'receipt':None,'prompt':None})
 if not reopened:
  req={'version':1,'requestSequence':1,'mapId':1,'mapEpoch':epoch,'worldRevision':world,'entityId':o.PERSISTENT_TARGET,'generation':1,'targetRevision':1};emit(63028,req,'c2s');rev=1;damaged=True;x=snap();emit(63030,{'version':1,'requestSequence':1,'mapId':1,'mapEpoch':epoch,'worldRevision':world,'code':'Committed','combatInstanceId':inst[1],'combatRevision':1,'checkpoint':x['checkpoint']});health()
  for m in (2,36,67,168,170,1):emit(63004,{'mapEpoch':epoch,'revision':world,'portalKey':f'NEW-guide:{mapid}:{m}'},'c2s');mapid=m;epoch+=1;world+=1;rev=2 if m==1 else 0;emit(63003,{'position':pos()});roster();health()
 return rows
checks=[]
def test(name,fn,accept=True):
 try:fn();passed=accept;error=''
 except (AssertionError,ValueError,KeyError,TypeError) as e:passed=not accept;error=str(e)
 checks.append({'name':name,'passed':passed,'expectedAccept':accept,'error':error});assert passed,name+':'+error
fresh=smoke();restored=smoke(True)
test('smoke all six maps real-shaped zero XP',lambda:o.replay(fresh,stage='smoke'))
test('smoke reopened same75',lambda:o.compare_reopen(o.replay(fresh,stage='smoke'),o.replay(restored,reopened=True,stage='smoke')))
def mutate(fn):r=copy.deepcopy(fresh);fn(r);return o.replay(r,stage='smoke')
test('smoke is never full acceptance',lambda:o.replay(fresh),False)
test('plaintext capability rejected',lambda:mutate(lambda r:r[0]['payload'].update(accessToken='secret')),False)
test('old epoch HP rejected',lambda:mutate(lambda r:next(x for x in r if x['opcode']==63029)['payload'].update(mapEpoch=1)),False)
test('wrong registry rejected',lambda:mutate(lambda r:next(x for x in r if x['opcode']==63029)['payload'].update(registrySha256='0'*64)),False)
test('wrong map commit rejected',lambda:mutate(lambda r:next(x for x in r if x['opcode']==63030)['payload'].update(mapId=2)),False)
test('missing maximum map rejected',lambda:o.replay([x for x in fresh if not (x['opcode']==63029 and x['payload']['mapId']==36)],stage='smoke'),False)
test('smoke reward cannot hide in guide',lambda:mutate(lambda r:next(x for x in r if x['opcode']==63023)['payload']['view'].update(totalExperience=650)),False)
test('fake guide source rejected',lambda:mutate(lambda r:next(x for x in r if x['opcode']==63023)['payload'].update(sourceQuestRowSha256='0'*64)),False)
test('portal typed as monster rejected',lambda:mutate(lambda r:next(x for x in r if x['opcode']==63006)['payload']['entities'][0].update(role='Portal')),False)

# Full synthetic wire is built from the separately preserved actual All31 task frames,
# then explicitly modifies one persistent extra hit and appends generated travel frames.
# It tests replay correctness, never claims those synthetic trips occurred.
def full_fixture():
 base=ROOT/'new-world-all31-combat-host-20261026/results/tcp-all31-quests-150621/fresh';raw=[]
 for path,offset in [(base/'actual-prerequisite1201-1202/wire.jsonl',0),(base/'wire.jsonl',2)]:
  for l in path.read_text().splitlines():
   r=json.loads(l);r['session']=r.get('session',1)+offset;raw.append(r)
 result=[];first_done=False;pending=[]
 def rehash_pages(pages):
  whole={k:pages[0][k] for k in ('version','mapId','runtimeMapId','mapEpoch','worldRevision','combatInstanceId','combatRevision','registrySha256','mapSubsetSha256','checkpoint')};whole['rows']=sum((p['rows'] for p in pages),[]);sha=digest(whole)
  for p in pages:p['snapshotSha256']=sha
 def adjust(p):
  p['combatRevision']+=1;p['checkpoint']=hashlib.sha256((p['checkpoint']+'extra').encode()).hexdigest()
  for x in p.get('rows',[]):
   if x['entityId']==o.PERSISTENT_TARGET:x.update(hp=75,targetRevision=2)
 for r in raw:
  p=r['payload'];op=r['opcode']
  if op in (63028,63030) and 'requestSequence' in p:p['requestSequence']+=1
  if op==63030 and p['code']=='Committed':adjust(p)
  if op==63029:
   pending.append(r)
   if p['page']!=p['pages']-1:continue
   ps=[x['payload'] for x in pending]
   if first_done:
    for x in ps:adjust(x)
    rehash_pages(ps);result.extend(pending)
   else:
    result.extend(copy.deepcopy(pending));s=copy.deepcopy(ps);req={'version':1,'requestSequence':1,'mapId':1,'mapEpoch':p['mapEpoch'],'worldRevision':p['worldRevision'],'entityId':o.PERSISTENT_TARGET,'generation':1,'targetRevision':1};result.append({'direction':'c2s','opcode':63028,'session':r['session'],'payload':req})
    for x in s:adjust(x)
    rehash_pages(s);result.append({'direction':'s2c','opcode':63030,'session':r['session'],'payload':{'version':1,'requestSequence':1,'mapId':1,'mapEpoch':p['mapEpoch'],'worldRevision':p['worldRevision'],'code':'Committed','combatInstanceId':p['combatInstanceId'],'combatRevision':1,'checkpoint':s[0]['checkpoint']}});result.extend({'direction':'s2c','opcode':63029,'session':r['session'],'payload':x} for x in s);first_done=True
   pending=[];continue
  result.append(r)
 # Preserve enough actual wire relative time for the 30s respawn; the two captured phases have local clocks.
 offset=0;previous=-1
 for i,r in enumerate(result):
  local=r.get('seconds',previous+.001-offset)
  if local+offset<previous:offset=previous+.001-local
  r['seconds']=local+offset;previous=r['seconds'];r['seq']=i+1
 last=next(r for r in reversed(result) if r['opcode']==63003);pos=copy.deepcopy(last['payload']['position']);session=last['session'];map1pages=[r['payload'] for r in result if r['opcode']==63029 and r['session']==session];lastpage=map1pages[-1];savedrows=sum((x['rows'] for x in map1pages[-lastpage['pages']:]),[]);instance=lastpage['combatInstanceId'];map1rev=lastpage['combatRevision']
 def emit(op,p,d='s2c'):result.append({'direction':d,'opcode':op,'payload':p,'session':session,'seconds':result[-1]['seconds']+.01,'seq':len(result)+1})
 for m in [i for i in inputs if i!=1]+[1]:
  pos['x'],pos['z']=entries[pos['clientMapId']];emit(63003,{'position':copy.deepcopy(pos)});emit(63004,{'mapEpoch':pos['mapEpoch'],'revision':pos['revision'],'portalKey':f"NEW-guide:{pos['clientMapId']}:{m}"},'c2s');pos={'clientMapId':m,'runtimeMapId':1000000+m,'mapEpoch':pos['mapEpoch']+1,'revision':pos['revision']+1,'x':entries[m][0],'z':entries[m][1]};emit(63003,{'position':copy.deepcopy(pos)});emit(63006,{'mapEpoch':pos['mapEpoch'],'page':0,'pages':1,'entities':[{'entityId':r['entityId'],'sourceId':r['spawnId'],'prototypeId':r['prototypeId'],'generation':next((x['generation'] for x in savedrows if x['entityId']==r['entityId']),1) if m==1 else 1,'role':'Monster'} for r in registry if r['mapId']==m]});iid=instance if m==1 else hashlib.md5(str(m).encode()).hexdigest();rr=copy.deepcopy(savedrows) if m==1 else [{'entityId':i,'generation':1,'lifeId':f'{iid}:{i}:1','targetRevision':1,'hp':100,'maxHp':100} for i in inputs[m][1]];x={'version':1,'mapId':m,'runtimeMapId':1000000+m,'mapEpoch':pos['mapEpoch'],'worldRevision':pos['revision'],'combatInstanceId':iid,'combatRevision':map1rev+1 if m==1 else 0,'registrySha256':o.REGISTRY_SHA,'mapSubsetSha256':inputs[m][0]['subsetSha256'],'checkpoint':hashlib.sha256(f'return:{m}'.encode()).hexdigest(),'rows':rr};pages=max(1,(len(rr)+31)//32)
  for pg in range(pages):emit(63029,{k:v for k,v in x.items() if k!='rows'}|{'page':pg,'pages':pages,'totalRows':len(rr),'snapshotSha256':digest(x),'rows':rr[pg*32:(pg+1)*32]})
 return result
full=full_fixture();test('full synthetic13hits31maps920',lambda:o.replay(full))
test('missing actual1201 nonce rejected',lambda:o.replay([r for r in full if r['opcode']!=63014]),False)
test('guide reward651 rejected',lambda:o.replay([dict(r,payload=dict(r['payload'],receipt=dict(r['payload']['receipt'],experienceDelta=651))) if r['opcode']==63023 and r['payload'].get('receipt',{} ) and r['payload']['receipt'].get('experienceDelta')==650 else r for r in full]),False)
test('travel outside sourceguide contact rejected',lambda:mutate(lambda r:r[0]['payload']['position'].update(x=100000)),False)
test('missing readonly monster rejected',lambda:mutate(lambda r:next(x for x in r if x['opcode']==63006)['payload'].update(entities=[e for e in next(x for x in r if x['opcode']==63006)['payload']['entities'] if not by[e['entityId']]['sourceUndead']])),False)
print(json.dumps({'status':'PASS','checks':checks,'syntheticOnly':True,'fullFixtureSeed':'actual All31 task packets modified explicitly; appended maps are generated, not runtime evidence'},indent=2))
