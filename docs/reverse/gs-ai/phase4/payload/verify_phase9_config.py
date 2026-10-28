"""Read/hash the pinned NPC source; never execute table/script/native content."""
import argparse,hashlib,json,collections
from pathlib import Path
root=Path(__file__).resolve().parent
p=argparse.ArgumentParser();p.add_argument('--npcs',required=True,type=Path);a=p.parse_args()
b=a.npcs.read_bytes();blob=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
assert blob=='5e5d855977571fe3d577b615a24ab88ab1d15c57' and len(b)==699994
lines=b.decode('gb18030').splitlines();header=lines[0].split('\t')
assert header[23]=='AI类型' and header[52]=='行为树脚本'
rows=[];other=[];counts=collections.Counter()
for n,line in enumerate(lines[1:],2):
 v=line.split('\t')
 if len(v)<=52 or not v[0]:continue
 if v[52]:counts[v[23]]+=1
 if v[23]=='32' or v[52]:
  item={'physicalLine':n,'name':v[0],'kindLiteral':v[1],'aiLiteral':v[23],'scriptPath':v[52],
        'rowSha256ExcludingNewline':hashlib.sha256(line.encode('gb18030')).hexdigest()}
  (rows if v[23]=='32' else other).append(item)
assert len(rows)==107 and sum(bool(x['scriptPath'])for x in rows)==101
assert dict(counts)=={'32':101,'2':1} and other[0]['physicalLine']==4396
normalize=lambda s:s.replace('\\','/').lstrip('/').removeprefix('script/')
paths=sorted(set(normalize(x['scriptPath'])for x in rows if x['scriptPath']))
tree=json.loads((root/'evidence/phase9-script-tree.json').read_text())
assert tree['gitTree']=='5319ec7381b0392c9d400caf8fd8d064961db646' and tree['entryCount']==9864 and not tree['truncated']
assert paths==[x['path']for x in tree['normalizedPaths']] and len(paths)==75
assert all(not x['exactPresent']and not x['caseInsensitivePresent']for x in tree['normalizedPaths'])
out={'status':'PASS','repository':'balbalbal-tech/gs','revision':'5988037fa7f800370581c30c23d3b12a37655a9c',
 'repositoryPath':'settings/npcs.txt','gitBlob':blob,'sha256':hashlib.sha256(b).hexdigest(),'bytes':len(b),
 'columnsZeroBased':{'AI类型':23,'行为树脚本':52},'ai32Rows':rows,'otherAiRowsWithScript':other,
 'counts':{'ai32':107,'ai32ScriptNonempty':101,'ai32ScriptEmpty':6,'uniqueAi32ScriptPaths':75},
 'nonemptyScriptCountsByLiteralAi':dict(counts),'scope':'exact same-commit source fields only; no loaded runtime assertion',
 'treeEvidence':'phase9-script-tree.json: fixed recursive tree absence only, not deployed archive absence',
 'originalExecuted':False,'fullOriginalTablePublished':False,'unityJoinUnknown':True}
(root/'evidence/phase9-config-map.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n')
print(json.dumps({'status':'PASS','counts':out['counts'],'otherAiScriptRows':len(other),'originalExecuted':False}))
