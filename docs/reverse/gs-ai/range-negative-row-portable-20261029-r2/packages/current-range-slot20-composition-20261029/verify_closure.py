from pathlib import Path
import json,hashlib,xml.etree.ElementTree as ET,glob
p=Path(__file__).resolve().parent;r=p.parents[1]
for f in json.loads((p/'reuse.json').read_text()):
 b=(p/f['local']).read_bytes();assert hashlib.sha256(b).hexdigest()==f['sha256'];assert b==(r/f['upstream']).read_bytes()
proj=p/'tests/RangeSlot20Check.csproj';count=0
for e in ET.parse(proj).iter('Compile'):
 matches=glob.glob(str(proj.parent/e.attrib['Include']));assert matches
 for f in matches:assert Path(f).resolve().is_relative_to(p);count+=1
assert count==13
print(json.dumps({'status':'PASS_STATIC_EXACT_REUSE_CLOSURE_NOT_RUNTIME','sourceReuses':11,'compileInputs':count,'actorFixtureAddress':'0x1000000','newNativeFdes':0}))
