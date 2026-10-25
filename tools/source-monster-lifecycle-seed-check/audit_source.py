#!/usr/bin/env python3
"""Independent two-field int32/default0/default1 source projection; no original execution."""
import hashlib,json,re,sys
from pathlib import Path
b=Path(sys.argv[1]).read_bytes();sha=lambda b:hashlib.sha256(b).hexdigest();assert sha(b)=='914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47';rows=b.decode('gbk').split('\r\n');h=rows[0].split('\t');assert h[9]=='重生时间(游戏桢数)'and h[45]=='是否回血(0:否;1:是;默认:是)'
def parse(s):
 if not s or len(s)>4096 or any(ord(c)>127 or c=='\0'for c in s):return None
 m=re.match(r'[ \t\r\n\v\f]*([+-]?[0-9]+)',s[:31]);v=int(m[1])if m else 0;return v if -2**31<=v<2**31 else None
counts=dict(sourceRows=0,seedFields=0,unsupported=0);blanks=[0,0];exceptional=[];digest=[];ranges=[[],[]]
for line,raw in enumerate(rows[1:],2):
 if not raw:continue
 c=raw.split('\t');assert len(c)==54;counts['sourceRows']+=1
 for i,col in enumerate([9,45]):
  text=c[col];empty=text=='';p=parse(text);value=i if empty else p;bits=None if value is None else value&0xffffffff
  counts['seedFields']+=1;counts['unsupported']+=value is None;blanks[i]+=empty
  digest.append(':'.join(map(str,[line,col,*['?'if x is None else x for x in [p,value,bits]],'True'if empty else'False']))+'\n')
  if not empty and value is not None:ranges[i].append(value)
  if i==1 and value is not None and value not in(0,1):exceptional.append(dict(line=line,name=c[0],raw=text,getterInteger=value,templateBits=bits))
counts.update(emptyDefaultCounts=blanks,nonBooleanRegenSeeds=exceptional,projectionSha256=sha(''.join(digest).encode()))
if len(sys.argv)>2:
 check=json.loads(Path(sys.argv[2]).read_text())
 for k,v in counts.items():assert check[k]==v,(k,check[k],v)
print(json.dumps(dict(status='PASS',sourceTableSha256=sha(b),**counts,nonemptyCoverage=[dict(column=col,rows=len(v),minimum=min(v),maximum=max(v),distinct=len(set(v)))for col,v in zip([10,46],ranges)],originalExecuted=False),ensure_ascii=False,indent=2))
