#!/usr/bin/env python3
from pathlib import Path
import json,hashlib,sys
here=Path(__file__).resolve().parent
if len(sys.argv)!=5:raise SystemExit("require RepoRoot HostSnapshot NetworkingSnapshot MapsPak")
root,host,network,maps=map(Path,sys.argv[1:]);sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
for f in json.loads((here/'PORTABLE_SOURCE_PINS.json').read_text())['files']:assert sha(here/f['path'])==f['sha256'],f['path']
for f in json.loads((here/'PRODUCTION38_PINS.json').read_text())['files']:assert sha(root/f['path'])==f['sha256'],f['path']
for f in json.loads((here/'NETWORKING_PINS.json').read_text())['files']:assert sha(network/f['path'])==f['sha256'],f['path']
for f in json.loads((here/'VERIFIED_BINARY_PINS.json').read_text())['files']:
 if f['role']=='Client':continue
 assert sha(host/Path(f['path']).name)==f['sha256'],f['role']
assert sha(maps)=='97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585','maps'
print('PORTABLE43_EXACT_SOURCE_AND_HOST_INPUTS')
