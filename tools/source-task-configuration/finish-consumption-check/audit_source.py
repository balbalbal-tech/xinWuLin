#!/usr/bin/env python3
"""Independent raw CP936 source audit. No original Lua or gameplay execution."""
import argparse, collections, hashlib, json, pathlib, re
p = argparse.ArgumentParser(); p.add_argument('resources', type=pathlib.Path); p.add_argument('output', type=pathlib.Path); p.add_argument('--inventory', type=pathlib.Path); args = p.parse_args()
root = args.resources / 'original'; pins = {
 'settings/gtask/gtask_main.txt': '7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926',
 'settings/gtask/gtask_condition.txt': '07142c8fc043276b71d4c61b16cfaadc86f86006f7c07672938e90ecc93af025',
 'script/task/global_task/gtask_head.lua': '5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026',
 'script/task/global_task/gtask_data.lua': '5249a533167622ba59b208a504c6c912b99ed759a8c24e1d3c6c8f75b95680c9'}
files = {}; rows = {}
for path, expected in pins.items():
 data = (root / path).read_bytes(); sha = hashlib.sha256(data).hexdigest(); assert sha == expected, path
 text = data.decode('cp936'); assert text.encode('cp936') == data
 files[path] = dict(sha256=sha, bytes=len(data), physicalLines=len(text.splitlines()))
 if '/gtask_' in path and path.endswith('.txt'):
  table = 'main' if path.endswith('gtask_main.txt') else 'condition'; key = 1 if table == 'main' else 0
  rows[table] = [dict(line=i, id=int(c[key]), cells=c) for i, line in enumerate(text.splitlines(), 1)
    if len(c := line.split('\t')) > key and re.fullmatch('[0-9]+', c[key])]
condition = collections.defaultdict(list)
for r in rows['condition']: condition[r['id']].append(r)
items = {r['id'] for r in rows['condition'] if r['cells'][1] == 'Item'}
finish = [(r, [int(m.group()) for m in re.finditer('[0-9]+', r['cells'][6]) if int(m.group()) in items]) for r in rows['main']]
finish = [(r, occurrences) for r, occurrences in finish if occurrences]
summary = dict(numericMainRows=len(rows['main']), numericConditionRows=len(rows['condition']), itemConditionRows=len(items),
 finishItemMainRows=len(finish), finishItemOccurrences=sum(len(o) for _, o in finish),
 finishItemUniqueIds=len({i for _, o in finish for i in o}), finishItemOrExpressions=sum('|' in r['cells'][6] for r, _ in finish),
 acceptItemReferences=sum(int(m.group()) in items for r in rows['main'] for m in re.finditer('[0-9]+', r['cells'][5])),
 currentExpConditionRows=sum(r['cells'][1] == 'Exp' for r in rows['condition']),
 conditionTypes=dict(collections.Counter(r['cells'][1] for r in rows['condition'])),
 missingFinishReferences=[dict(taskId=r['id'],physicalLine=r['line'],rawExpression=r['cells'][6],missingId=int(m.group())) for r in rows['main'] for m in re.finditer('[0-9]+',r['cells'][6]) if int(m.group()) not in condition])
assert [summary[k] for k in ['numericMainRows', 'numericConditionRows', 'itemConditionRows', 'finishItemMainRows', 'finishItemOccurrences', 'finishItemUniqueIds', 'finishItemOrExpressions', 'acceptItemReferences', 'currentExpConditionRows']] == [1272,1870,893,634,746,654,0,0,0]
snippets = []
for path, ranges in [('script/task/global_task/gtask_head.lua', [(693,699),(715,715),(1491,1507),(1543,1563),(1593,1603)]), ('script/task/global_task/gtask_data.lua',[(345,381)])]:
 lines=(root/path).read_bytes().decode('cp936').splitlines()
 for lo,hi in ranges: snippets.append(dict(path=path, sha256=pins[path], first=lo, last=hi, lines=[dict(line=i,text=lines[i-1]) for i in range(lo,hi+1)]))
result=dict(classification='independent-static-source-audit-no-runtime-admission', sourceRevisionSha1='5988037fa7f800370581c30c23d3b12a37655a9c',
 files=files, summary=summary, snippets=snippets, orFixturesAreSynthetic=True, runtimeEnabled=False, transactionAuthority=False, originalExecuted=False)
if args.inventory:
 inventory_bytes = args.inventory.read_bytes(); inventory = json.loads(inventory_bytes); plans = inventory['plans']
 assert len(plans) == len(rows['main'])
 raw_rows = {table: (root / f'settings/gtask/gtask_{table}.txt').read_bytes().splitlines() for table in ['main','condition']}
 def verify_row(evidence, table, source):
  path=f'settings/gtask/gtask_{table}.txt'; raw=raw_rows[table][source['line']-1]
  assert evidence['SourcePath']==path and evidence['SourceSha256']==pins[path]
  assert evidence['PhysicalLine']==source['line'] and evidence['SourceId']==source['id']
  assert evidence['RawCells']==source['cells'] and evidence['Origin']=='original-gs-pinned'
  assert evidence['RawRowSha256']==hashlib.sha256(raw).hexdigest()
 occurrences=0
 for plan, main in zip(plans, rows['main']):
  verify_row(plan['MainRow'],'main',main)
  assert plan['RuntimeEnabled'] is False and plan['TransactionAuthority'] is False
  assert plan['RawExpression']==main['cells'][6]
  matches=list(re.finditer('[0-9]+', main['cells'][6])); assert len(matches)==len(plan['occurrences'])
  for ordinal,(token,occurrence) in enumerate(zip(matches,plan['occurrences'])):
   occurrences+=1; candidates=condition.get(int(token.group()),[]); assert len(candidates)<=1; source=candidates[0] if candidates else None
   assert occurrence['Ordinal']==ordinal and occurrence['CharacterOffset']==token.start() and occurrence['CharacterLength']==len(token.group())
   assert occurrence['RawToken']==token.group() and occurrence['SourceId']==int(token.group())
   assert len(occurrence['CandidateRows'])==len(candidates)
   row=occurrence['CandidateRows'][0] if candidates else None
   if row: verify_row(row,'condition',source)
   else: assert occurrence['kind']=='Unsupported' and occurrence['Reason']=='missing-source-row'
   reference_identity=row['SourceSha256']+':'+str(source['line'])+':'+row['RawRowSha256'] if row else ''
   identity='\n'.join(['finish-consumption-occurrence-v1',plan['MainRow']['SourcePath'],plan['MainRow']['SourceSha256'],str(main['line']),
    plan['MainRow']['RawRowSha256'],'6',str(ordinal),str(token.start()),token.group(),reference_identity])
   assert occurrence['Identity']==hashlib.sha256(identity.encode()).hexdigest()
   if source and source['cells'][1]=='Item':
    assert occurrence['kind']=='ItemDeleteRequest'
    assert list(occurrence['ItemDeleteRequest'].values())==list(map(int,source['cells'][2:6]))
 result['inventoryIntegrity']=dict(status='PASS',sha256=hashlib.sha256(inventory_bytes).hexdigest(),mainRows=len(plans),allOccurrences=occurrences,
  exactPhysicalRawRows=True,allOccurrenceIdentitiesIndependentlyRecomputed=True)

args.output.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n'); print(json.dumps(summary,ensure_ascii=False))
