#!/usr/bin/env python3
from pathlib import Path
import argparse,hashlib,json
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--output',type=Path);a=ap.parse_args();R=a.root.resolve();F=P/'independent'
assert P == R/"docs/gs-player-checker-tail-20261014", "formal script and source must share repository root"
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert sha(F/'FREEZE.json')=='af48b1a76374c8f11a13e4e46fe0a8a4c94fc89f6e1b787a9864f4f7b9b9280a'
f=json.loads((F/'FREEZE.json').read_text());assert sha(F/'MANIFEST.json')==f['manifestSha256']
for x in json.loads((F/'MANIFEST.json').read_text())['files']:
 p=F/x['path'];assert p.is_file() and p.stat().st_size==x['bytes'] and sha(p)==x['sha256'],str(p)
deps=json.loads((P/'DEPENDENCIES.json').read_text())['files']
for x in deps:
 p=R/x['path'];assert p.is_file() and p.stat().st_size==x['bytes'] and sha(p)==x['sha256'],str(p)
result={'status':'PASS','sameRepositoryDependencies':len(deps),'frozenManifestFiles':f['files'],'fallbackPaths':False}
if a.output:a.output.write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps(result))
