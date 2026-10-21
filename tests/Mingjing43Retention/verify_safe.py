import json,re,base64,hashlib,sys
from pathlib import Path
D=json.JSONDecoder();issues=[];counts={'parsedJsonValues':0,'binaryFrames':0,'derived2961':0}
def scan(x,path):
 if isinstance(x,list):
  for i,v in enumerate(x):scan(v,path+f'[{i}]')
 if not isinstance(x,dict):return
 for k,v in x.items():
  if re.search('token|password|secret',k,re.I):issues.append(path+'.'+k)
  scan(v,path+'.'+k)
 if 'payloadBase64' in x:
  op=x.get('Opcode',x.get('opcode'))
  if op in {2961,2432,2433,2434}:issues.append(path+':FORBIDDEN_RAW_OPCODE')
  b=base64.b64decode(x['payloadBase64'],validate=True);counts['binaryFrames']+=1
  try:p=json.loads(b.decode());scan(p,path+'.DECODED')
  except (ValueError,UnicodeError):pass
 if x.get('Opcode')==2961 and 'derivedPayload' in x:counts['derived2961']+=1
for root in map(Path,sys.argv[1:]):
 for p in sorted(root.rglob('*')):
  if not p.is_file() or p.suffix not in {'.json','.jsonl','.log','.txt'}:continue
  s=p.read_text();i=0
  while i<len(s):
   m=re.search(r'[\[{]',s[i:])
   if not m:break
   k=i+m.start()
   try:x,i=D.raw_decode(s,k)
   except ValueError:i=k+1;continue
   counts['parsedJsonValues']+=1;scan(x,str(p.relative_to(root)))
print(json.dumps({'passed':not issues,'counts':counts,'issues':issues},indent=2));sys.exit(bool(issues))
