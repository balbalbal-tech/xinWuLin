from pathlib import Path
import hashlib,json,re,sys
b=Path(sys.argv[1]).read_bytes()
assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
results=[]
for name in ['e250ba','e26cbe']:
 p=Path('docs/reverse/gs-ai/phase2/payload/evidence')/(name+'.asm');count=0
 for line in p.read_text().splitlines():
  m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)',line)
  if not m:continue
  a=int(m[1],16);raw=bytes.fromhex(m[2]);assert b[a-0x400000:a-0x400000+len(raw)]==raw
  count+=len(raw)
 assert count>0
 results.append({'source':str(p),'matchedBytes':count})
print(json.dumps({'passed':True,'disassemblyBytes':results},indent=2))
