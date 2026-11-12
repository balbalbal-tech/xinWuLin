"""Static binding for this new candidate; leaves every published fixture unchanged."""
from pathlib import Path
import argparse,importlib.util,json,hashlib,xml.etree.ElementTree as ET
P=Path(__file__).resolve().parent;B=P.parents[1]
a=argparse.ArgumentParser();a.add_argument('--write-new',action='store_true');args=a.parse_args()
prior=B/'tests/MobileCombatLessonReopenFeedback.Checks'
spec=importlib.util.spec_from_file_location('published_reopen_extraction',prior/'check_excerpts.py');m=importlib.util.module_from_spec(spec)
# Do not write a __pycache__ into the source inventory.
import sys
sys.dont_write_bytecode=True
spec.loader.exec_module(m)
files,spans=m.make()
for name,content in files.items():assert (prior/name).read_bytes()==content.encode(),name
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
compiled=[]
for name in ('MobileCombatLessonReopenFeedback.Checks','MobileCombatLessonSnapshotIdentity.Checks'):
 project=B/'tests'/name/(name+'.csproj')
 paths=[(project.parent/s).resolve() for x in ET.parse(project).getroot().findall('./ItemGroup/Compile') for s in x.attrib['Include'].split(';')]
 assert len(paths)==len(set(paths)) and all(p.is_file() for p in paths)
 compiled.append({'project':str(project.relative_to(B)),'sources':[{'path':str(p.relative_to(B)),'sha256':sha(p)} for p in paths]})
text=json.dumps({'baseline':'3ba99fcbe3bffa57d0e7e9507e18118b3a0ec4eb','source_spans':spans,'compilations':compiled,'fixture_scope':'controlled Changed snapshot; not a demonstrated live Daxumi-at-map25 scenario'},indent=2)+'\n'
target=P/'SOURCE-IDENTITY.json'
if args.write_new:
 with target.open('x') as f:f.write(text)
else:assert target.read_text()==text,'source identity changed'
print(json.dumps({'static_bindings_pass':True,'SDK_executed':False,'compiled_projects':2,'exact_spans':sum(not x.get('whole_file',False) for x in spans),'whole_bindings':sum(bool(x.get('whole_file')) for x in spans)}))
