#!/usr/bin/env python3
from pathlib import Path
import argparse,hashlib,json,shutil
p=argparse.ArgumentParser();p.add_argument('--foundation',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];root=Path(a.foundation);out=Path(a.output);docs=repo/'docs/gs-foundation/lua-context-array/evidence'
def sha(b):return hashlib.sha256(b).hexdigest()
changes=json.loads((docs/'shared-changes.json').read_text())['files']
variants={r['path']:{r['beforeSha256'],r['afterSha256']} for r in changes}
for row in json.loads((docs/'dependency-baseline.json').read_text())['files']:
 source=root/row['path'];digest=sha(source.read_bytes())
 if digest!=row['sha256'] and digest not in variants.get(row['path'],set()):raise SystemExit('Unreviewed dependency '+row['path'])
 dest=out/row['path'];dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,dest)
for row in changes:
 source=repo/row['path']
 if sha(source.read_bytes())!=row['afterSha256']:raise SystemExit('Staged shared revision mismatch '+row['path'])
 dest=out/row['path'];dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,dest)
for path in ['server/GS/LuaContextSelection/Recovered_ContextProducerWords.cs','docs/gs-foundation/lua-context-array/evidence/context-selection-compatibility.json']:
 dest=out/path;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(repo/path,dest)
print('DEPENDENCIES_PASS: exact before/after revisions only; original test programs copied unchanged')
