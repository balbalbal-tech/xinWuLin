"""Read/hash only the already authorized original NPC configuration; no execution."""
import argparse,hashlib,json,collections
from pathlib import Path
root=Path(__file__).resolve().parent
p=argparse.ArgumentParser();p.add_argument('--npcs',type=Path,default=root.parent/'item-usable-initial-write-20261025/build-src/server-business/Online/CombatTestMap/Resources/npcs.original.txt');a=p.parse_args()
b=a.npcs.read_bytes();blob=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
assert blob=='5e5d855977571fe3d577b615a24ab88ab1d15c57' and len(b)==699994
lines=b.decode('gb18030').splitlines();h=lines[0].split('\t');assert h[23]=='AI类型' and h[24]=='AI处理时间间隔(游戏祯数)'
counts=collections.Counter();examples={}
for n,line in enumerate(lines[1:],2):
 v=line.split('\t')
 if len(v)<24 or not v[0]:continue
 ai=v[23];counts[ai]+=1
 if ai not in examples:examples[ai]={'physicalLine':n,'name':v[0],'Npc类型':v[1],'AI类型':ai,'rowSha256ExcludingNewline':hashlib.sha256(line.encode('gb18030')).hexdigest()}
assert dict(counts)=={'5':3030,'':1507,'2':183,'32':107,'0':37,'1':24,'6':22,'3':18,'4':17}
out={'status':'PASS','repository':'balbalbal-tech/gs','revision':'5988037fa7f800370581c30c23d3b12a37655a9c','repositoryPath':'settings/npcs.txt','gitBlob':blob,'sha256':hashlib.sha256(b).hexdigest(),'bytes':len(b),'AIHeader':{'zeroBasedColumn':23,'text':h[23]},'intervalHeader':{'zeroBasedColumn':24,'text':h[24]},'countMethod':'nonempty template-name rows with at least24 tab-separated fields; literal strings, not native parse results','literalAiCounts':dict(counts),'firstExamplePerLiteral':examples,'binaryMapping':'5f764f column24 -> WORD template7c; 5add8c signed switch; 32 is outside0..8 only in this conditional block','unobservedRuntimeLoading':True,'originalTablePublished':False,'noAi7Or8RowsInThisExactTable':True,'unityJoinUnknown':True}
(root/'evidence/phase8-config-map.json').write_text(json.dumps(out,ensure_ascii=False,indent=2)+'\n')
print(json.dumps({'status':'PASS','rows':sum(counts.values()),'distinctLiteralAiValues':len(counts),'originalExecuted':False}))
