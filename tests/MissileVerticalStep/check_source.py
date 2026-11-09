import hashlib,json
from pathlib import Path
p=Path('docs/reverse/gs-ai/phase2/payload/evidence/e2494c.asm');b=p.read_bytes();s=b.decode()
pins=['e24b17:\t0f b6 40 14','e24b1d:\t74 52','e24b2e:\t0f be c0','e24b31:\t01 c2',
'e24b37:\t89 50 0c','e24b43:\t79 0b','e24b49:\tc7 40 0c 00 00 00 00','e24b5e:\t0f b6 40 15',
'e24b64:\t28 c1','e24b6e:\t88 50 14']
for pin in pins:assert pin in s,pin
print(json.dumps({'source':str(p),'sha256':hashlib.sha256(b).hexdigest(),'instructionPins':len(pins),'passed':True},indent=2))
