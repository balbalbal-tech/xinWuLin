import hashlib,json
from pathlib import Path
p=Path('docs/reverse/gs-ai/phase2/payload/evidence/e250ba.asm');b=p.read_bytes();s=b.decode()
pins=['e250ef:\t0f 84 8c 00 00 00','e25165:\t0f b6 c0','e2516b:\t83 7d ec 01','e25171:\t83 7d ec 03','e25199:\t84 c0','e251b7:\t83 7d d4 00','e251c5:\t84 c0','e251e9:\t0f be c0','e251f4:\t83 f8 03','e25215:\t0f af 45 d4','e25226:\t0f af 45 d4','e25241:\t83 f0 01','e25244:\t84 c0']
for pin in pins: assert pin in s,pin
print(json.dumps({'source':str(p),'sha256':hashlib.sha256(b).hexdigest(),'instructionPins':len(pins),'passed':True},indent=2))
