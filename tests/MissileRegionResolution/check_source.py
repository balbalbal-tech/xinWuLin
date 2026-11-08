from pathlib import Path
import hashlib,json
p=Path('docs/reverse/gs-ai/phase2/payload/evidence/e26cbe.asm');b=p.read_bytes();s=b.decode()
pins=['e26ef3:\t8b 80 30 01 00 00','e26f0a:\t83 f8 0f','e26f48:\t8b 80 40 01 00 00','e26f5f:\t79 0a','e26f94:\t8b 45 ec','e26fa4:\t8b 80 38 01 00 00','e26fbb:\t83 f8 1f','e26fe2:\t8b 45 ec','e26ff2:\t8b 80 28 01 00 00','e27009:\t79 07','e27019:\t89 90 90 00 00 00','e2704d:\t89 90 a0 00 00 00','e27053:\tb8 01 00 00 00']
for pin in pins:assert pin in s,pin
print(json.dumps({'source':str(p),'sha256':hashlib.sha256(b).hexdigest(),'instructionPins':len(pins),'passed':True},indent=2))
