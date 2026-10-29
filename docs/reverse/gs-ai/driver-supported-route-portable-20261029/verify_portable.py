from pathlib import Path
import json,hashlib,glob,xml.etree.ElementTree as E
p=Path(__file__).resolve().parent
for f in json.loads((p/'manifest.json').read_text())['files']:
 b=(p/f['path']).read_bytes();assert len(b)==f['bytes'] and hashlib.sha256(b).hexdigest()==f['sha256']
g=json.loads((p/'project-graph.json').read_text())
for row in g:
 proj=p/row['project'];actual=[]
 for c in E.parse(proj).iter('Compile'):
  fs=glob.glob(str(proj.parent/c.attrib['Include']));assert fs
  for x in fs:
   q=Path(x).resolve();assert q.is_relative_to(p.resolve());actual.append({'path':str(q.relative_to(p.resolve())),'sha256':hashlib.sha256(q.read_bytes()).hexdigest()})
 assert actual==row['compileInputs']
print(json.dumps({'status':'PASS_PORTABLE_STATIC_CLOSURE_NOT_RUNTIME','projects':len(g),'originalGSExecuted':False}))
