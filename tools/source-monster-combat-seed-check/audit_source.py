#!/usr/bin/env python3
"""Independent static configuration oracle, no native/Lua/runtime execution."""
import hashlib,json,re,sys
from pathlib import Path
b=Path(sys.argv[1]).read_bytes();sha=lambda b:hashlib.sha256(b).hexdigest();assert sha(b)=='914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47'
rows=b.decode('gbk').split('\r\n');h=rows[0].split('\t');cols=[4,39,18,19,20,21]
assert [h[i] for i in cols]==['生命','等级','物理防御','物理防御百分数','内功防御','内功防御百分数']
def parse(s):
 if len(s)>4096 or any(ord(c)>127 or c=='\0' for c in s):return None
 m=re.match(r'[ \t\r\n\v\f]*([+-]?[0-9]+)',s[:31]);v=int(m[1]) if m else 0
 return v if -2**31<=v<2**31 else None
count=dict(sourceRows=0,seedFields=0,unsupported=0,emptyDefaults=0,healthFallbackSeeds=0,levelWordTruncations=0,defenseWordTruncations=0,negativeDefenseArguments=0);digest=[];examples=[]
for line,row in enumerate(rows[1:],2):
 if not row:continue
 c=row.split('\t');assert len(c)==54;p=[parse(c[i]) for i in cols];stored=[None if v is None else v&((1<<(32 if j<2 else 16))-1) for j,v in enumerate(p)]
 hp=None if p[0] is None else p[0] if p[0]>0 else 1;level=None if p[1] is None else p[1]&65535;defense=[None if s is None else s if s<32768 else s-65536 for s in stored[2:]]
 count['sourceRows']+=1;count['seedFields']+=6;count['unsupported']+=p.count(None);count['emptyDefaults']+=sum(c[i]=='' for i in cols);count['healthFallbackSeeds']+=p[0] is not None and p[0]<=0
 count['levelWordTruncations']+=stored[1] is not None and stored[1]!=level;count['defenseWordTruncations']+=sum(v is not None and (v&0xffffffff)!=s for v,s in zip(p[2:],stored[2:]));count['negativeDefenseArguments']+=sum(v is not None and v<0 for v in defense)
 for i,v,s in zip(cols,p,stored):digest.append(':'.join(map(str,[line,i,'?' if v is None else v,'?' if s is None else s]))+'\n')
 digest.append(':'.join(map(str,[line,'initial',*['?' if x is None else x for x in [hp,level,*defense]]]))+'\n')
 if p[0] is not None and p[0]<=0 and len(examples)<8:examples.append(dict(line=line,name=c[0],rawHealth=c[4],conditionalHealthArgument=hp,rawLevel=c[39],conditionalLevelWord=level))
count['projectionSha256']=sha(''.join(digest).encode())
if len(sys.argv)>2:
 result=json.loads(Path(sys.argv[2]).read_text())
 for k,v in count.items():assert result[k]==v,(k,result[k],v)
print(json.dumps(dict(status='PASS',sourceTableSha256=sha(b),**count,fallbackExamples=examples,originalExecuted=False,scope='six exact source fields and conditional scalar constructor-argument oracle'),ensure_ascii=False,indent=2))
