from pathlib import Path
import hashlib,json,glob,xml.etree.ElementTree as E
p=Path(__file__).resolve().parent;r=p.parents[1]
for f in json.loads((p/'manifest.json').read_text())['files']:
 b=(p/f['path']).read_bytes();assert len(b)==f['bytes'] and hashlib.sha256(b).hexdigest()==f['sha256']
for f in json.loads((p/'reuse.json').read_text()):
 b=(p/f['local']).read_bytes();assert hashlib.sha256(b).hexdigest()==f['sha256'];assert b==(r/f['upstream']).read_bytes()
project=p/'tests/NegativeRowCheck.csproj';inputs=[]
for e in E.parse(project).iter('Compile'):
 fs=glob.glob(str(project.parent/e.attrib['Include']));assert fs
 for x in fs:assert Path(x).resolve().is_relative_to(p);inputs.append(x)
assert len(inputs)==7
print(json.dumps({'status':'PASS_STATIC_ONLY_NOT_RUNTIME','exactReuses':5,'compileInputs':7,'newCompleteNativeFunctions':0,'integerFragmentBytes':229}))
