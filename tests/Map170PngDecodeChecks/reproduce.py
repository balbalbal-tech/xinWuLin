"""Static verification / optional local preparation only; never launches Godot."""
import argparse,hashlib,json,shlex,shutil
from pathlib import Path
P=Path(__file__).resolve().parent
n=argparse.ArgumentParser();n.add_argument('--repo',type=Path);n.add_argument('--engine',type=Path);n.add_argument('--out',type=Path);a=n.parse_args()
m=json.loads((P/'ACTUAL-METRICS.json').read_text());i=json.loads((P/'INPUTS.json').read_text());e=json.loads((P/'EXPECTED.json').read_text())
for name,pin in m['actual_files'].items():
 b=(P/name).read_bytes();assert len(b)==pin['bytes'] and hashlib.sha256(b).hexdigest()==pin['sha256']
assert json.loads((P/'ACTUAL-REPORT.json').read_text())==e
assert len(e['rows'])==111 and sum(len(x['targets']) for x in e['rows'])==112
labels=[x for x in (P/'ACTUAL-RUN.log').read_text().splitlines() if x.startswith(('PNG ','PASS '))]
assert labels==['PNG '+x['sha256'] for x in e['rows']]+['PASS FRESH MAP170 PNG111 TARGETS112']
if a.repo:
 for row in i['contents']:
  for target in row['targets']:
   p=a.repo.resolve()/target;assert p.resolve().is_relative_to(a.repo.resolve()) and not p.is_symlink();b=p.read_bytes();assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256']
  row['path']=str((a.repo.resolve()/row['targets'][0]).resolve())
if a.out:
 assert a.repo and a.engine and not a.out.exists()
 assert hashlib.sha256(a.engine.read_bytes()).hexdigest()==m['engine_sha256']
 o=a.out.resolve();o.mkdir(mode=0o700)
 for name in ['observer.gd','project.godot']:shutil.copyfile(P/name,o/name)
 (o/'INPUTS.json').write_text(json.dumps(i))
 print(shlex.join([str(a.engine.resolve()),'--headless','--rendering-method','dummy','--rendering-driver','dummy','--path',str(o),'--log-file',str(o/'engine.log'),'--script',str(o/'observer.gd'),'--',str(o/'INPUTS.json'),str(o/'report.json')]))
else:print('STATIC PACKAGE VERIFIED; no native execution')
