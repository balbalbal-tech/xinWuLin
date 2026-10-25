#!/usr/bin/env python3
"""Independent exact-source four-field oracle; no native or gameplay execution."""
import hashlib,json,re,sys
from pathlib import Path
b=Path(sys.argv[1]).read_bytes();sha=lambda b:hashlib.sha256(b).hexdigest();assert sha(b)=='914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47';rows=b.decode('gbk').split('\r\n');h=rows[0].split('\t');assert h[5:9]==['移动速度','受伤动作持续时间(游戏桢数)','闪避动作持续时间(游戏桢数)','防御动作持续时间(游戏桢数)']
def parse(s):
 if len(s)>4096 or any(ord(x)>127 or x=='\0'for x in s):return None
 m=re.match(r'[ \t\r\n\v\f]*([+-]?[0-9]+)',s[:31]);v=int(m[1])if m else 0;return v if -2**31<=v<2**31 else None
counts=dict(sourceRows=0,seedFields=0,unsupported=0,narrowed=0,negativeSigned=0);empty=[0]*4;digest=[]
for line,row in enumerate(rows[1:],2):
 if not row:continue
 c=row.split('\t');assert len(c)==54;counts['sourceRows']+=1
 for i in range(4):
  raw=c[i+5];p=parse(raw);stored=None if p is None else p&255;signed=None if stored is None else stored if stored<128 else stored-256;actor=stored if i==0 else None if signed is None else signed&65535
  counts['seedFields']+=1;counts['unsupported']+=p is None;counts['narrowed']+=p!=stored;counts['negativeSigned']+=signed is not None and signed<0;empty[i]+=raw==''
  digest.append(':'.join(map(str,[line,i+5,*['?'if x is None else x for x in [p,stored,signed,actor]]]))+'\n')
counts['emptyDefaultCounts']=empty;counts['projectionSha256']=sha(''.join(digest).encode())
if len(sys.argv)>2:
 c=json.loads(Path(sys.argv[2]).read_text())
 for k,v in counts.items():assert c[k]==v,(k,c[k],v)
print(json.dumps(dict(status='PASS',sourceTableSha256=sha(b),**counts,originalExecuted=False,scope='independent source BYTE/default0/signed-WORD field projection only'),indent=2))
