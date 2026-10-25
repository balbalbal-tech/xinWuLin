#!/usr/bin/env python3
"""Independent byte/row/target-link audit; never loads .NET, GS, Lua or live state."""
import hashlib,json,re,sys
from pathlib import Path
resources,projection_path,output_path=map(Path,sys.argv[1:])
base=resources/'original'
pins={
 'settings/gtask/gtask_main.txt':'7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926',
 'settings/gtask/gtask_prize.txt':'2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f',
 'script/task/global_task/gtask_head.lua':'5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026'}
checks=0

def check(value,label):
 global checks
 checks+=1
 if not value:raise AssertionError(label)

def sha(b):return hashlib.sha256(b).hexdigest()
raw={path:(base/path).read_bytes() for path in pins}
for path,digest in pins.items():check(sha(raw[path])==digest,'exact pin '+path)

def rows(path,key):
 result=[]
 for line,blob in enumerate(raw[path].splitlines(),1):
  text=blob.decode('gbk');check(text.encode('gbk')==blob,'round-trip')
  cells=text.split('\t')
  if len(cells)>key and cells[key].isascii() and cells[key].isdigit():
   result.append(dict(sourcePath=path,sourceSha256=pins[path],physicalLine=line,sourceId=int(cells[key]),
                      rawRowSha256=sha(blob),rawCells=cells,origin='original-gs-pinned'))
 return result
main=rows('settings/gtask/gtask_main.txt',1);prize=rows('settings/gtask/gtask_prize.txt',0)
check(len(main)==1272 and len(prize)==1648,'numeric source row inventory')
by_main={}
for row in main:by_main.setdefault(row['sourceId'],[]).append(row)
projection=json.loads(projection_path.read_text())
selected=[r for r in prize if r['rawCells'][1] in ('TaskNext','Rand')]
check(len(selected)==25 and len(projection['declarations'])==25,'all 25 declarations retained')

def identity(row,*parts):
 return sha('\n'.join([row['sourcePath'],row['sourceSha256'],str(row['physicalLine']),row['rawRowSha256'],*parts]).encode())
missing=[];parsed=0;tokens=0;all_declarations={}
for row,actual in zip(selected,projection['declarations']):
 check(actual['prizeRow']==row,'prize physical row evidence')
 cells=row['rawCells'];rand=cells[1]=='Rand';targets=cells[2].split(';') if rand else [cells[2]];weights=cells[3].split(';') if rand else []
 check(actual['rawTargetTokens']==targets and actual['rawWeightTokens']==weights,'complete raw lists')
 check(actual['kind']==cells[1] and actual['sourceHandler']==('tGtPrize.rand_task' if rand else 'tGtPrize.task_next'),'source handler mapping')
 check(actual['runtimeEnabled'] is False and actual['transactionAuthority'] is False,'no authority')
 expected_supported=True
 for n,(target,link) in enumerate(zip(targets,actual['targets'])):
  tokens+=1;tid=int(target) if target.isascii() and target.isdigit() and 0<int(target)<=2147483647 else None
  parsed+=tid is not None;weight=weights[n] if rand and n<len(weights) else None;candidates=by_main.get(tid,[])
  check(link['ordinal']==n and link['rawTarget']==target and link['targetTaskId']==tid and link['rawWeight']==weight,'ordered target and weight')
  check(link['candidateMainRows']==candidates,'all ordered exact main row candidates')
  check(link['identity']==identity(row,pins['settings/gtask/gtask_main.txt'],'target',str(n),target,weight if weight is not None else '<not-present>'),'target identity')
  if tid is None or len(candidates)!=1:expected_supported=False
  if tid is not None and not candidates:missing.append(tid)
 if rand and (len(targets)!=len(weights) or not all(w.isascii() and w.isdigit() for w in weights) or not 0<sum(map(int,weights))<=2147483647):expected_supported=False
 check(actual['configurationSupported']==expected_supported,'strict bounded declaration status')
 all_declarations.setdefault(row['sourceId'],[]).append(actual)
refs=[]
for row in main:
 for col,phase in ((7,'acceptActions'),(8,'finishRewards')):
  for ordinal,match in enumerate(re.finditer('[0-9]+',row['rawCells'][col])):
   sid=int(match.group())
   if sid in all_declarations:refs.append((row,col,phase,ordinal,match))
check(len(refs)==9 and len(projection['taskReferences'])==9,'nine lexical source references')
for (row,col,phase,ordinal,match),actual in zip(refs,projection['taskReferences']):
 check((actual['taskId'],actual['physicalLine'],actual['sourceColumn'],actual['phase'],actual['rawExpression'])==
       (row['sourceId'],row['physicalLine'],col,phase,row['rawCells'][col]),'main source occurrence')
 occurrence=actual['reference'];token=occurrence['sourceReference']
 check(occurrence['ordinal']==ordinal and occurrence['identity']==identity(row,pins['settings/gtask/gtask_prize.txt'],'prize-reference',str(col),str(ordinal),str(match.start()),match.group()),'prize occurrence identity')
 check((token['rawToken'],token['characterOffset'],token['characterLength'],token['sourceId'])==(match.group(),match.start(),len(match.group()),int(match.group())),'lexical token offsets')
 check(occurrence['targetDeclarations']==all_declarations[int(match.group())],'every ordered declaration candidate')
lines=raw['script/task/global_task/gtask_head.lua'].decode('gbk').splitlines()
excerpts=[]
for first,last,purpose in [(701,709,'main columns 8/9 bind action/reward functions'),(1631,1665,'TaskNext and Rand source handlers'),(1897,1907,'handler registrations'),(1922,1947,'lazy prize loading, six arguments, unconditional normal return, expression substitution')]:
 excerpts.append(dict(path='script/task/global_task/gtask_head.lua',sha256=pins['script/task/global_task/gtask_head.lua'],firstLine=first,lastLine=last,purpose=purpose,
                      lines=[dict(line=n,text=lines[n-1]) for n in range(first,last+1)]))
summary=dict(mainRows=len(main),prizeRows=len(prize),declarationRows=len(selected),targetTokens=tokens,parsedTargetTokens=parsed,
             missingTargetOccurrences=len(missing),distinctMissingTargets=len(set(missing)),missingTargetIds=sorted(set(missing)),lexicalTaskReferences=len(refs))
for key in ('mainRows','declarationRows','targetTokens','parsedTargetTokens','missingTargetOccurrences','distinctMissingTargets','lexicalTaskReferences'):
 check(projection['summary'][key]==summary[key],'independent count '+key)
output=dict(status='PASS',checks=checks,summary=summary,sourcePins=[dict(path=p,sha256=h,bytes=len(raw[p])) for p,h in pins.items()],
            sourceExcerpts=excerpts,runtimeEnabled=False,transactionAuthority=False,originalGsOrLuaExecuted=False)
output_path.write_text(json.dumps(output,ensure_ascii=False,indent=2)+'\n')
print(json.dumps(dict(status='PASS',checks=checks,summary=summary)))
