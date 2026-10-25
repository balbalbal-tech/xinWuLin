#!/usr/bin/env python3
"""Independent exact-catalog audit; declarations/seeds, never effective native state."""
from pathlib import Path
import hashlib,json,sys
raw=Path(sys.argv[1]).read_bytes();sha=lambda b:hashlib.sha256(b).hexdigest()
assert sha(raw)=='500bf4019dc2dc8783d72b8ea2cbe0d3cf8c72684e020284eda6ebdd942353be'
j=json.loads(raw);assert j['source']['sha256']=='6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5'
assert [(i,j['columns'][i])for i in [2,7,38,39,46]]==[(2,'MaxLevel'),(7,'Type'),(38,'ValidObject'),(39,'UseRange'),(46,'LvlSetScript')]
def div100(n):return n//100 if n>=0 else -((-n)//100)
counts=dict(masterRows=0,normalizedChanges=0,minusOne=0,rangeBlank=0,validBlank=0,maxBlank=0);examples=[];lines=[]
for row in j['skills']:
 c=row['cells'];sid=row['sourceSkillId'];counts['masterRows']+=1
 for n in [7,38,39]:
  assert not c[n] or str(int(c[n]))==c[n]
  assert -2147483648<=int(c[n] or 0)<=2147483647
 original=int(c[7]);t=0 if original==-1 else original;q=div100(t);selector=t-q*100
 if selector!=original:
  counts['normalizedChanges']+=1;examples.append(dict(id=sid,line=row['sourceLine'],rawType=original,selector4=selector,quotient=q))
 counts['minusOne']+=original==-1;counts['rangeBlank']+=c[39]=='';counts['validBlank']+=c[38]=='';counts['maxBlank']+=c[2]==''
 lines.append(f"{sid}:{row['sourceLine']}:{original}:{selector}:{int(c[38] or 0)}:{int(c[39] or 0)}\n")
assert counts==dict(masterRows=2895,normalizedChanges=20,minusOne=18,rangeBlank=265,validBlank=77,maxBlank=5)
result=dict(status='PASS',catalogSha256=sha(raw),originalTableDeclaredSource=j['source'],**counts,projectionSha256=sha(''.join(lines).encode()),normalizedExamples=examples,
 scope='exact authenticated catalog raw Type/ValidObject/UseRange initialization seeds; MaxLevel blank remains unavailable; no manager object/cache, scripts or effective range')
if len(sys.argv)>2:
 c=json.loads(Path(sys.argv[2]).read_text())
 for name,value in counts.items():assert c[name]==value
 assert c['projectionSha256']==result['projectionSha256'] and c['normalizedExamples']==examples
 result['csharpCrossCheck']='PASS'
print(json.dumps(result,ensure_ascii=False,indent=2))
