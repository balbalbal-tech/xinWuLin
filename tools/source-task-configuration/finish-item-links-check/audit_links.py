#!/usr/bin/env python3
"""Independent pinned-byte join audit, not native execution or inventory evidence."""
from pathlib import Path
from collections import defaultdict, Counter
import argparse, gzip, hashlib, json, re
parser=argparse.ArgumentParser();parser.add_argument('repo',type=Path);parser.add_argument('inventory',type=Path);parser.add_argument('output',type=Path);a=parser.parse_args()
def sha(b): return hashlib.sha256(b).hexdigest()
def key(k): return None if k is None else (k.get('genre',k.get('Genre')),k.get('detail',k.get('Detail')),k.get('particular',k.get('Particular')))
def cardinality(index,keys):return dict(Counter('NoMatch'if len(index.get(k,[]))==0 else'OneSourceCandidate'if len(index[k])==1 else'MultipleSourceCandidates'for k in keys))
pins={'main':'7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926','condition':'07142c8fc043276b71d4c61b16cfaadc86f86006f7c07672938e90ecc93af025','prize':'2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f'}
original=a.repo/'server-business/Online/StarterStory/Resources/original';tables={};rawlines={}
for name in pins:
 b=(original/f'settings/gtask/gtask_{name}.txt').read_bytes();assert sha(b)==pins[name];assert b.decode('cp936').encode('cp936')==b
 rawlines[name]=b.splitlines();col=1 if name=='main'else 0
 tables[name]=[dict(line=i,cells=c,id=int(c[col]))for i,s in enumerate(b.decode('cp936').splitlines(),1)if len(c:=s.split('\t'))>col and re.fullmatch('[0-9]+',c[col])]
parts=a.repo/'config/item-configuration';manifest_bytes=(parts/'all-source-items.v1.parts.json').read_bytes();m=json.loads(manifest_bytes);zs=[]
for p in m['parts']:
 b=(parts/'chunks'/f"{p['name']}.bin").read_bytes();assert len(b)==p['bytes']and sha(b)==p['sha256'];zs.append(b)
z=b''.join(zs);assert len(z)==m['compressedBytes']and sha(z)==m['compressedSha256'];raw=gzip.decompress(z)
assert len(raw)==m['expandedBytes']and sha(raw)==m['expandedSha256']=='a4f4073cfd22aee0d745783259a505680ece0322a80fe8c52d5c3d2a92c7bed7';document=json.loads(raw)
canonical=defaultdict(list);parsed=defaultdict(list);stored=defaultdict(list)
for t in document['tables']:
 for r in t['rows']:
  if r['sourceKey'] is not None:canonical[key(r['sourceKey'])].append((t,r))
cs=(a.repo/'server-business/Online/SourceItems/SourceNativeItemTemplateKeyConfiguration.cs').read_text()
native_pins=re.findall(r'new\("(settings/item/[^\"]+)", \d+, "[0-9a-f]+", "[0-9a-f]+", (\d+),',cs);assert len(native_pins)==29
for path,order in native_pins:
 t=next(t for t in document['tables']if t['sourcePath']==path)
 for r in t['rows'][1:]:
  fields=r['cells'][1:4]
  if len(fields)==3 and all(re.fullmatch('[0-9]+',v)and int(v)<=2147483647 for v in fields):
   k=tuple(map(int,fields));entry=(t,r,int(order),k);parsed[k].append(entry);stored[(k[0]%256,k[1]%256,k[2]%65536)].append(entry)
prize_by_key=defaultdict(list);prize_rows=[];unsupported=[]
for r in tables['prize']:
 if r['cells'][1]!='Item':continue
 arguments=r['cells'][2].split(',');k=None;q=None
 if 4<=len(arguments)<=32 and all(re.fullmatch('[0-9]+',x)and int(x)<=2147483647 for x in arguments[:4])and int(arguments[3])>0:
  k=tuple(map(int,arguments[:3]));q=int(arguments[3]);prize_by_key[k].append(r)
 else:unsupported.append(r)
 prize_rows.append((r,arguments,k,q))
condition={r['id']:r for r in tables['condition']};item_rows=[r for r in tables['condition']if r['cells'][1]=='Item'];all_keys=[tuple(map(int,r['cells'][2:5]))for r in item_rows]
finish=[]
for r in tables['main']:
 for ordinal,token in enumerate(re.finditer('[0-9]+',r['cells'][6])):
  c=condition.get(int(token.group()))
  if c and c['cells'][1]=='Item':finish.append((r,ordinal,token,c,tuple(map(int,c['cells'][2:5]))))
finish_keys=[x[4]for x in finish]
expected=dict(conditionDomain=dict(rows=len(all_keys),distinctRawTuples=len(set(all_keys)),canonical=cardinality(canonical,all_keys),nativeParsed=cardinality(parsed,all_keys),nativeRawToStoredDiagnosticEquality=cardinality(stored,all_keys),prize=cardinality(prize_by_key,all_keys)),
 finishOccurrenceDomain=dict(rows=len(finish),distinctRawTuples=len(set(finish_keys)),canonical=cardinality(canonical,finish_keys),nativeParsed=cardinality(parsed,finish_keys),nativeRawToStoredDiagnosticEquality=cardinality(stored,finish_keys),prize=cardinality(prize_by_key,finish_keys)),
 prizeItemRows=len(prize_rows),supportedPrizeTuplePrefixes=len(prize_rows)-len(unsupported),unsupportedPrizeRows=[dict(id=r['id'],physicalLine=r['line'],rawCells=r['cells'])for r in unsupported])
assert expected['conditionDomain']['canonical']==dict(MultipleSourceCandidates=614,OneSourceCandidate=272,NoMatch=7)
assert expected['finishOccurrenceDomain']['canonical']==dict(MultipleSourceCandidates=479,OneSourceCandidate=254,NoMatch=13)
assert len(prize_rows)==386 and len(unsupported)==9
inventory_bytes=a.inventory.read_bytes();inventory=json.loads(inventory_bytes)
def task_row(actual,table,r):
 assert actual['SourcePath']==f'settings/gtask/gtask_{table}.txt'and actual['SourceSha256']==pins[table]and actual['PhysicalLine']==r['line']and actual['SourceId']==r['id']
 assert actual['RawCells']==r['cells']and actual['RawRowSha256']==sha(rawlines[table][r['line']-1])and actual['Origin']=='original-gs-pinned'
assert len(inventory['prizeDeclarations'])==len(prize_rows)
for actual,(r,arguments,k,q)in zip(inventory['prizeDeclarations'],prize_rows):
 task_row(actual['SourceRow'],'prize',r)
 assert actual['RawArguments']==r['cells'][2]and actual['RawArgumentTokens']==arguments and actual['RawTail']==arguments[4:]
 assert key(actual['RawTuple'])==k and actual['DeclaredQuantity']==q
 assert actual['status']==('SourceTupleQuantityPrefix'if k else'UnsupportedArguments')and actual['RuntimeEnabled']is False and actual['TransactionAuthority']is False
assert len(inventory['plans'])==len(tables['main']);seen=[];candidate_checks=0
for actual,r in zip(inventory['plans'],tables['main']):
 task_row(actual['MainRow'],'main',r);assert actual['RawExpression']==r['cells'][6]
 assert actual['RuntimeEnabled']is False and actual['TransactionAuthority']is False
 expected_occurrences=[v for v in finish if v[0]['line']==r['line']];assert len(actual['items'])==len(expected_occurrences)
 assert actual['planSupported']==(r['id']not in[924,949,1007,1009])
 if not actual['planSupported']:assert actual['Diagnostics']
 for link,(_,ordinal,token,c,k)in zip(actual['items'],expected_occurrences):
  occurrence=link['SourceOccurrence'];assert occurrence['Ordinal']==ordinal and occurrence['CharacterOffset']==token.start()and occurrence['RawToken']==token.group()and occurrence['SourceId']==c['id']
  task_row(occurrence['CandidateRows'][0],'condition',c)
  identity='\n'.join(['finish-consumption-occurrence-v1',actual['MainRow']['SourcePath'],pins['main'],str(r['line']),actual['MainRow']['RawRowSha256'],'6',str(ordinal),str(token.start()),token.group(),pins['condition']+':'+str(c['line'])+':'+occurrence['CandidateRows'][0]['RawRowSha256']])
  assert occurrence['Identity']==sha(identity.encode());seen.append(occurrence['Identity'])
  assert key(link['RawTuple'])==k and key(link['ExactRawToStoredComparisonKey'])==k
  expected_canonical=canonical.get(k,[]);assert len(link['canonicalCandidates'])==len(expected_canonical)
  for candidate,(table,row)in zip(link['canonicalCandidates'],expected_canonical):
   candidate_checks+=1;assert key(candidate['Key'])==k and candidate['SourcePath']==table['sourcePath']and candidate['PhysicalLine']==row['physicalLine']and candidate['SourceSha256']==table['sha256']and candidate['GitBlob']==table['gitBlob']and candidate['RawRowSha256']==row['rawRowSha256']
  for actual_name,index in [('nativeParsedDeclarations',parsed),('nativeStoredEqualityDeclarations',stored)]:
   expected_native=index.get(k,[]);assert len(link[actual_name])==len(expected_native)
   for candidate,(table,row,order,native_key)in zip(link[actual_name],expected_native):
    candidate_checks+=1;assert candidate['SourcePath']==table['sourcePath']and candidate['SourceSha256']==table['sha256']and candidate['GitBlobSha1']==table['gitBlob']and candidate['InitializerOrder']==order and candidate['PhysicalLine']==row['physicalLine']and candidate['RawRowSha256']==row['rawRowSha256']
    assert key(candidate['ParsedInt32Tuple'])==native_key and key(candidate['InitializerStoredKey'])==(native_key[0]%256,native_key[1]%256,native_key[2]%65536)and key(candidate['CanonicalSourceKey'])==key(row['sourceKey'])
    assert candidate['loadSuccess']==candidate['rowEligibility']==candidate['nativeDuplicateOutcome']=='Unknown'and candidate['RuntimeEnabled']is False
  expected_prize=prize_by_key.get(k,[]);assert len(link['matchingPrizeDeclarations'])==len(expected_prize)
  for candidate,prize in zip(link['matchingPrizeDeclarations'],expected_prize):
   candidate_checks+=1;assert candidate['SourceId']==prize['id']and candidate['PhysicalLine']==prize['line']and candidate['RawRowSha256']==sha(rawlines['prize'][prize['line']-1])
  assert link['actualAvailability']=='Unknown'and link['RuntimeEnabled']is False and link['TransactionAuthority']is False
assert len(seen)==len(set(seen))==746
head=(original/'script/task/global_task/gtask_head.lua').read_bytes();assert sha(head)=='5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026'
head_lines=head.decode('cp936').splitlines()
result=dict(status='PASS-independent-byte-and-source-order-join-audit',sourceRevision='5988037fa7f800370581c30c23d3b12a37655a9c',sourceHashes=pins,
 canonicalCorpusExpandedSha256=sha(raw),canonicalManifestSha256=sha(manifest_bytes),nativeKeyReaderSha256=sha(cs.encode()),inventorySha256=sha(inventory_bytes),
 prizeSourceSemantics=dict(path='script/task/global_task/gtask_head.lua',sha256=sha(head),first=1698,last=1709,lines=[dict(line=i,text=head_lines[i-1])for i in range(1698,1710)]),preservedOccurrenceIdentities=len(seen),orderedCandidateChecks=candidate_checks,expected=expected,runtimeEnabled=False,transactionAuthority=False,originalExecuted=False,inventoryObserved=False)
a.output.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(json.dumps(result,ensure_ascii=False))
