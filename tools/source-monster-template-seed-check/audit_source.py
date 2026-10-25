#!/usr/bin/env python3
"""Independent static table/source projection cross-check; no runtime/native binary use."""
import hashlib,json,re,sys
from pathlib import Path
raw=Path(sys.argv[1]).read_bytes();sha=lambda b:hashlib.sha256(b).hexdigest()
assert sha(raw)=='914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47'
rows=raw.decode('gbk').split('\r\n');headers=rows[0].split('\t');columns=[1,22,23,24,42]
assert [headers[i] for i in columns]==['Npc类型','视野','AI类型','AI处理时间间隔(游戏祯数)','攻击速度']
def parse(s):
 if len(s)>4096 or any(ord(c)>127 or ord(c)==0 for c in s):return None
 text=s[:31];m=re.match(r'[ \t\r\n\v\f]*([+-]?[0-9]+)',text);v=int(m[1]) if m else 0
 return v if -2**31<=v<2**31 else None
counts=dict(sourceRows=0,seedFields=0,unsupported=0,emptyDefaults=0,narrowedValues=0,signedChanges=0,aiAndAttackIntervalsDiffer=0);hist={};digest=[]
for line,row in enumerate(rows[1:],2):
 if not row:continue
 cells=row.split('\t');assert len(cells)==54;operands=[]
 for n,i in enumerate(columns):
  v=parse(cells[i]);stored=None if v is None else v&((1<<(8 if n==0 else 16))-1);op=None if stored is None else stored if n==0 or stored<32768 else stored-65536
  counts['seedFields']+=1;counts['unsupported']+=v is None;counts['emptyDefaults']+=cells[i]=='';counts['narrowedValues']+=v!=stored;counts['signedChanges']+=stored!=op
  digest.append(':'.join(map(str,[line,i,*['?' if x is None else x for x in (v,stored,op)]]))+'\n');operands.append(op)
 counts['sourceRows']+=1;counts['aiAndAttackIntervalsDiffer']+=operands[3]!=operands[4]
 if operands[2] is not None:hist[str(operands[2])]=hist.get(str(operands[2]),0)+1
counts['projectionSha256']=sha(''.join(digest).encode());counts['tableAiHistogram']=hist
if len(sys.argv)>2:
 c=json.loads(Path(sys.argv[2]).read_text())
 for k,v in counts.items():assert c[k]==v,(k,c[k],v)
print(json.dumps(dict(status='PASS',sourceTableSha256=sha(raw),**counts,originalExecuted=False,scope='independent exact-byte five-field numeric/storage/signed projection'),indent=2))
