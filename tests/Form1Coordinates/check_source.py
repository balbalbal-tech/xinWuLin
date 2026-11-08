"""Pin exact instruction evidence for the consumed Form1 arithmetic/control leaf."""
import hashlib,json
from pathlib import Path
p=Path('docs/reverse/gs-ai/phase2/payload/evidence/6a40fa.asm')
b=p.read_bytes();s=b.decode()
pins=['6a419c:\t0f af 5d ec','6a41af:\t0f af c3','6a41b2:\tc1 f8 0a','6a41b5:\t03 45 c4',
      '6a41c0:\t0f af 5d ec','6a41d3:\t0f af c3','6a41d6:\tc1 f8 0a','6a41d9:\t03 45 c0',
      '6a41e3:\t78 49','6a41e9:\t78 46','6a4225:\t0f 9e c0','6a423c:\t0f 9c c0']
for pin in pins: assert pin in s,pin
print(json.dumps({'source':str(p),'sha256':hashlib.sha256(b).hexdigest(),'instructionPins':len(pins),'passed':True},indent=2))
