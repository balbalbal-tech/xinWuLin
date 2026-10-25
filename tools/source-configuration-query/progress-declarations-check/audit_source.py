"""Independent original-byte and full declaration/link audit; no GS/Lua execution.
Usage: RESOURCES INVENTORY_JSON AUDIT_JSON"""
from pathlib import Path
import json,base64,hashlib,re,collections,sys
root,inventory,out=map(Path,sys.argv[1:]);d=json.loads(inventory.read_text());checks=0
sha=lambda b:hashlib.sha256(b).hexdigest()
def check(v,m):
 global checks
 checks+=1
 if not v:raise AssertionError(m)
manifest=json.loads((root/'manifest.json').read_text());raw={};pins=[]
expected_pins={'settings/gtask/gtask_main.txt':'7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926','settings/gtask/gtask_condition.txt':'07142c8fc043276b71d4c61b16cfaadc86f86006f7c07672938e90ecc93af025','settings/gtask/gtask_prize.txt':'2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f','script/task/global_task/gtask_head.lua':'5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026'}
for path,wanted in expected_pins.items():
 b=(root/'original'/path).read_bytes();check(sha(b)==wanted,'exact source '+path);p=next(x for x in manifest['files'] if x['path']==path);check(p['bytes']==len(b) and p['gitBlob']==hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest(),'manifest blob '+path);raw[path]=b;pins.append(p)
artifact=(root/'source-kill-trigger.v1.json').read_bytes();killmeta=json.loads(artifact);kb=base64.b64decode(killmeta['sourceBase64']);check(len(kb)==63659 and sha(kb)==killmeta['sha256']=='76b956bed14bb5b14b5423299d73b355f2c1c991264ba53f81995797f8e1084d','kill source byte pin');check(hashlib.sha1(b'blob 63659\0'+kb).hexdigest()==killmeta['gitBlob']=='aabc2615c8aa400ac35fd0336a11505834ff2afb','kill source blob pin');check(kb.decode('gbk').encode('gbk')==kb,'strict kill CP936 roundtrip')
def integer(s):
 if s is None:return dict(raw=None,value=None,status='missing-cell')
 if s=='':return dict(raw=s,value=None,status='empty-cell')
 ok=bool(re.fullmatch('-?[0-9]+',s)) and -2147483648<=int(s)<=2147483647
 return dict(raw=s,value=int(s) if ok else None,status='integer-source-value-not-admission' if ok else 'unsupported-integer-text')
def table(name,key):
 rows=[]
 for n,b in enumerate(raw['settings/gtask/gtask_'+name+'.txt'].splitlines(),1):
  c=b.decode('gbk').split('\t')
  if len(c)>key and re.fullmatch('[0-9]+',c[key]):rows.append(dict(table=name,line=n,id=int(c[key]),cells=c,origin='original-gs-pinned'))
 return rows
mains=table('main',1);prizes=table('prize',0);conditions=table('condition',0)
killrows=[line.split('\t') for line in kb.decode('gbk').replace('\r\n','\n').split('\n')];check(d['killSourceRows']==killrows,'all original kill rows including header/empty rows retained')
definitions=[]
for n,c in enumerate(killrows,1):
 val=integer(c[0])['value']
 if val is None or val<0:continue
 target=c[3];b=target.encode('gbk');definitions.append(dict(line=n,id=val,rawCells=c,eventType=integer(c[1]),triggerType=integer(c[2]),targetName=target,targetMap=integer(c[4]),totalCount=integer(c[5]),scriptFile=c[6],scriptFunction=c[7],nativeEffectiveTargetNameHex=b[:31].hex(),nativeTargetNameTruncated=len(b)>31))
check(len(definitions)==800 and len(d['killDefinitions'])==800,'all800 definitions')
for a,b in zip(definitions,d['killDefinitions']):check(a==b,'definition exact raw/numeric/byte prefix/order')
byid=collections.defaultdict(list)
for row in definitions:byid[row['id']].append(row)
triggers=[]
for row in prizes:
 c=row['cells']
 if c[1]!='Trigger':continue
 typ=integer(c[2]);id=integer(c[3]);matches=byid[id['value']] if typ['value']==0 and id['value'] is not None else []
 status='unsupported-trigger-type-text' if typ['value'] is None else 'trigger-type-not-indexed' if typ['value']!=0 else 'unsupported-trigger-definition-id' if id['value'] is None else 'missing-kill-definition' if not matches else 'one-kill-definition-not-admission' if len(matches)==1 else 'duplicate-kill-definitions-no-selected-winner'
 triggers.append(dict(prizeRow=row,type=typ,definitionId=id,resolution=status,candidates=matches))
killers=[dict(conditionRow=row,targetName=row['cells'][2],requestedCount=integer(row['cells'][3]),runtimeStatus='unsupported-runtime-no-name-join-or-kill-receipt') for row in conditions if row['cells'][1]=='Killer']
check(len(triggers)==512 and len(killers)==470,'complete original cohorts')
for actual,expected in zip(d['triggerDeclarations'],triggers):check(actual==expected,'Trigger exact source arguments/candidate order')
for actual,expected in zip(d['killerDeclarations'],killers):check(actual==expected,'Killer raw name/count not actor receipt')
check(len(d['triggerDeclarations'])==512 and len(d['killerDeclarations'])==470,'no output omissions')
tr_by=collections.defaultdict(list);ki_by=collections.defaultdict(list)
for t in triggers:tr_by[t['prizeRow']['id']].append(t)
for k in killers:ki_by[k['conditionRow']['id']].append(k)
links=[]
for row in mains:
 for col,phase in [(5,'acceptConditions'),(6,'finishConditions'),(7,'acceptActions'),(8,'finishRewards')]:
  expression=row['cells'][col]
  for ordinal,m in enumerate(re.finditer('[0-9]+',expression)):
   id=int(m[0]);ts=tr_by[id] if col in (7,8) else [];ks=ki_by[id] if col in (5,6) else []
   if ts or ks:links.append(dict(mainId=row['id'],mainLine=row['line'],phase=phase,sourceColumn=col,rawExpression=expression,ordinal=ordinal,rawToken=m[0],characterOffset=m.start(),characterLength=len(m[0]),sourceId=id,triggerPrizeLines=[t['prizeRow']['line'] for t in ts],killerConditionLines=[k['conditionRow']['line'] for k in ks]))
check(len(links)==806 and len(d['lexicalLinks'])==806,'all806 linked lexical occurrences')
for a,b in zip(links,d['lexicalLinks']):check(a==b,'exact linked source occurrence ordering')
windows=[];head='script/task/global_task/gtask_head.lua';lines=raw[head].splitlines(keepends=True)
for first,last in [(683,709),(1251,1253),(1491,1507),(1511,1525),(1609,1629),(1897,1905),(1923,1938)]:
 b=b''.join(lines[first-1:last]);windows.append(dict(path=head,sourceSha256=expected_pins[head],firstPhysicalLine=first,lastPhysicalLine=last,sha256=sha(b),rawBase64=base64.b64encode(b).decode()))
# Whole pinned handler text is evidence only, not run. The constant return is not
# converted into a completion, and authored argument3 is not the synthesized ID.
text=raw[head].decode('gbk').splitlines();check(text[1251].strip()=='return 1;' and 'GetTaskTemp' in text[1615] and 'CreateTrigger' in text[1624] and 'GT_TRIGGER_OFFSET+TaskID*10+nCount+1' in text[1623],'exact stateful original handler boundary')
report=dict(status='PASS',checks=checks,sourceRevision=manifest['sourceCommit'],sourcePins=pins,killSourceSha256=sha(kb),killSourceGitBlob=killmeta['gitBlob'],killArtifactSha256=sha(artifact),triggerDeclarations=512,killerDeclarations=470,killDefinitions=800,sourceKillRows=len(killrows),typeZeroTriggers=sum(t['type']['value']==0 for t in triggers),uniqueDefinitionLinks=sum(len(t['candidates'])==1 for t in triggers),twoCandidateLinks=sum(len(t['candidates'])==2 for t in triggers),unsupportedTypeTokens=sum(t['type']['value'] is None for t in triggers),lexicalReferences=len(links),phaseCounts=dict(collections.Counter(x['phase'] for x in links)),sourceWindows=windows,originalExecuted=False,luaExecuted=False,liveProgressEvaluated=False,npcNameOrSceneJoined=False)
out.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n');print(json.dumps({k:report[k] for k in ['status','checks','triggerDeclarations','killerDeclarations','killDefinitions','lexicalReferences']}))
