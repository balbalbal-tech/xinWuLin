from pathlib import Path
import hashlib,json
p=Path('docs/reverse/gs-ai/phase2/payload/evidence/e26cbe.asm');b=p.read_bytes();s=b.decode()
pins=['e26cdd:\t79 0a','e26d14:\t0f 84 c6 00 00 00','e26de4:\t75 10','e26dea:\t75 0a','e26e27:\t03 45 c4','e26e37:\t03 45 c0','e26e42:\t79 16','e26e50:\t05 00 80 00 00','e26e62:\t7e 14','e26e70:\t2d 00 80 00 00','e26e7d:\t79 16','e26e9d:\t7e 14']
for pin in pins:assert pin in s,pin
print(json.dumps({'source':str(p),'sha256':hashlib.sha256(b).hexdigest(),'instructionPins':len(pins),'passed':True},indent=2))
