#!/usr/bin/env python3
"""Independent pinned-byte declaration/reference audit. Never imports C# or executes Lua/GS.
Usage: audit_source.py RESOURCES CONFIGURATION_INVENTORY_JSON AUDIT_JSON"""
from pathlib import Path
import base64,collections,hashlib,json,re,sys
root,inventory,out=map(Path,sys.argv[1:]);p=json.loads(inventory.read_text());checks=0
sha=lambda b:hashlib.sha256(b).hexdigest()
def check(value,label):
 global checks
 checks+=1
 if not value:raise AssertionError(label)
pins={'settings/gtask/gtask_main.txt':'7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926',
 'settings/gtask/gtask_prize.txt':'2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f',
 'script/task/global_task/gtask_head.lua':'5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026',
 'script/lib/globalfunctions.lua':'2bc3f7c1ab77174760b28a7677874d7dbf6e63f7efd2edec63eb781f7b2da4ae'}
raw={};manifest=json.loads((root/'manifest.json').read_text());sourcepins=[]
for name,pin in pins.items():
 b=(root/'original'/name).read_bytes();check(sha(b)==pin,'hardcoded original source hash '+name)
 entry=next(x for x in manifest['files'] if x['path']==name);blob=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
 check(entry['sha256']==pin and entry['bytes']==len(b) and entry['gitBlob']==blob,'manifest byte/blob identity '+name)
 raw[name]=b;sourcepins.append(dict(path=name,sha256=pin,gitBlob=blob,bytes=len(b)))
head='script/task/global_task/gtask_head.lua';glob='script/lib/globalfunctions.lua';main='settings/gtask/gtask_main.txt';prize='settings/gtask/gtask_prize.txt'
def table(name,key):
 rows=[]
 for n,line in enumerate(raw[name].splitlines(),1):
  s=line.decode('gbk');check(s.encode('gbk')==line,'table CP936 roundtrip');c=s.split('\t')
  if len(c)>key and re.fullmatch('[0-9]+',c[key]):rows.append(dict(id=int(c[key]),line=n,cells=c,rowSha=sha(line)))
 return rows
mains=table(main,1);prizes=table(prize,0);byid=collections.defaultdict(list)
for row in prizes:byid[row['id']].append(row)
scalar=[x for x in prizes if x['cells'][1] in ('Exp','Money','Score','YinQuan','Activity')];check(len(mains)==1272 and len(prizes)==1648 and len(scalar)==95,'complete row cohort')
check(len(p['declarations'])==95,'output declarations coverage')
seen_windows={}
def window(path,first,last):
 lines=raw[path].splitlines(keepends=True);offset=sum(map(len,lines[:first-1]));b=b''.join(lines[first-1:last]);w=dict(sourcePath=path,sourceSha256=pins[path],firstPhysicalLine=first,lastPhysicalLine=last,byteOffset=offset,byteLength=len(b),windowSha256=sha(b))
 seen_windows[(path,first,last)]=dict(**w,rawBase64=base64.b64encode(b).decode(),asciiEscaped=b.decode('ascii',errors='backslashreplace'));return w
spec={
 'Exp':('tGtPrize.give_exp',1668,1675,1899,'Exp',[(glob,336,342,'ModifyExp',[])]),
 'Money':('tGtPrize.give_money',1735,1740,1903,'Money',[(glob,347,354,'Earn',[])]),
 'YinQuan':('tGtPrize.give_yinquan',1743,1748,1918,'YinJuan',[(glob,367,369,'ModifyYinJuan',[1])]),
 'Score':('tGtPrize.tong_score',1766,1774,1907,None,[(head,1766,1774,'ModifyPlayerCurWeekScore',[]),(head,1766,1774,'ModifyTongCurWeekScore',[])]),
 'Activity':('tGtPrize.give_activity',1751,1756,1919,None,[])}
for row,d in zip(scalar,p['declarations']):
 c=row['cells'];proof=d['prizeRow'];kind=c[1];arg=c[2];n=int(arg) if re.fullmatch('0|[1-9][0-9]*',arg) and int(arg)<=2147483647 else None
 check(proof==dict(sourcePath=prize,sourceSha256=pins[prize],physicalLine=row['line'],sourceId=row['id'],rawRowSha256=row['rowSha'],rawCells=c,origin='original-gs-pinned'),'exact declaration proof '+str(row['id']))
 check(d['kind']==kind and d['rawArgument']==arg and d['literalAmount']==n,'exact raw/literal split')
 check(d['argumentStatus']==('LiteralNonnegativeInt32' if n is not None else 'LevelExpressionUnevaluated'),'bounded status')
 fn,first,last,reg,selector,calls=spec[kind]
 check(d['sourceHandler']==fn and d['sourceHelperSelector']==selector and d['handlerWindow']==window(head,first,last) and d['registrationWindow']==window(head,reg,reg),'exact source handler/registration')
 check(d['sourceBehavior']==('NoActiveGrantCall' if kind=='Activity' else 'ConditionalSourceCalls') and len(d['conditionalCalls'])==len(calls),'no synthetic Activity grant')
 for i,(call,(path,a,b,callee,trailing)) in enumerate(zip(d['conditionalCalls'],calls)):
  guard=None if n is None else n<=2000000000 if kind=='Exp' else True
  check(call['ordinal']==i and call['callee']==callee and call['literalAmount']==n and call['trailingLiteralArguments']==trailing and call['literalSatisfiesSourceGuard']==guard and call['sourceWindow']==window(path,a,b),'distinct conditional source call')
 check(not d['runtimeEnabled'] and not d['transactionAuthority'] and not d['currentValuesAvailable'],'no live declaration state')
 check(d['unevaluatedDependencies']==(['GetLevel() source read','gsub Lv substitution','dostring Lua expression evaluation'] if n is None else []),'Lv dependency remains unevaluated')
# Inspect executable ASCII source lines only; full raw windows above retain all
# comment/message bytes without pretending the mixed-encoding file is CP936.
h=raw[head].splitlines();g=raw[glob].splitlines()
def active(lines,a,b):return [x.strip() for x in lines[a-1:b] if x.strip() and not x.lstrip().startswith(b'--')]
check(active(h,1751,1756)==[b'function tGtPrize:give_activity(nValue1)',b'if nValue1 == "" then',b'return nil;',b'end',b'end'],'Activity complete active body has no grant call')
check(b'local nLv = GetLevel();' in active(h,1668,1675) and b'nValue1 = gsub(nValue1,"Lv",nLv);' in active(h,1668,1675) and b'dostring("gf_Modify(\'Exp\',"..nValue1..")");' in active(h,1668,1675),'Exp source substitution not tonumber-only')
check(b'if not nCount or nCount > 2000000000 or nCount < -2000000000 then' in active(g,336,342),'source Exp helper guard')
check(b'ModifyYinJuan(nCount, 1);' in active(g,367,369),'YinJuan exact selector/second argument')
window(head,701,709);window(head,1923,1938);window(head,1942,1947);window(glob,333,400)
expected=[];scalar_ids={x['id'] for x in scalar}
for row in mains:
 for col,phase in [(7,'acceptActions'),(8,'finishRewards')]:
  expression=row['cells'][col]
  for ordinal,match in enumerate(re.finditer('[0-9]+',expression)):
   pid=int(match[0]);candidates=byid[pid];linked=[x for x in candidates if x['id'] in scalar_ids and x['cells'][1] in spec]
   if not linked:continue
   identity=sha(('\n'.join([main,pins[main],str(row['line']),row['rowSha'],pins[prize],'prize-reference',str(col),str(ordinal),str(match.start()),match[0]])).encode())
   expected.append(dict(mainId=row['id'],mainLine=row['line'],mainRowSha256=row['rowSha'],phase=phase,sourceColumn=col,rawExpression=expression,ordinal=ordinal,identity=sha(('scalar-prize-reference\n'+identity).encode()),sourceReferenceIdentity=identity,rawToken=match[0],characterOffset=match.start(),characterLength=len(match[0]),sourceId=pid,resolution='one-source-row-not-admission' if len(candidates)==1 else 'ambiguous-source-rows',candidatePrizeLines=[x['line'] for x in candidates],scalarDeclarationLines=[x['line'] for x in linked]))
check(len(expected)==1401 and len(p['taskReferences'])==1401,'all1401 references preserved')
for expected_row,actual in zip(expected,p['taskReferences']):
 check(all(actual[k]==v for k,v in expected_row.items()),'exact lexical identity/order/raw reference')
check(len({r['mainLine'] for r in expected})==1176 and all(r['sourceColumn']==8 for r in expected),'all finish references,1176mainrows')
counts=collections.Counter(x['cells'][1] for x in scalar);refcounts=collections.Counter(byid[x['sourceId']][0]['cells'][1] for x in expected)
report=dict(status='PASS',checks=checks,sourceRevision=manifest['sourceCommit'],sourcePins=sourcepins,declarationCounts=dict(counts),referenceCounts=dict(refcounts),literalDeclarations=94,levelDependentUnevaluatedDeclarations=1,scalarReferenceOccurrences=1401,referencingMainRows=1176,expressionPrize193ReferenceCount=sum(r['sourceId']==193 for r in expected),activityPrize1115ReferenceCount=sum(r['sourceId']==1115 for r in expected),sourceWindows=list(seen_windows.values()),originalExecuted=False,luaExecuted=False,actorContextFabricated=False,grantsPerformed=False)
out.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n');print(json.dumps({k:report[k] for k in ['status','checks','declarationCounts','referenceCounts','scalarReferenceOccurrences']}))
