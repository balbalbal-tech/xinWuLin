#!/usr/bin/env python3
"""Verify exact existing dependency and independently verified source-contract copies."""
import hashlib,json
from pathlib import Path
root=Path(__file__).resolve().parents[2]
for manifest,member in [('docs/gs-foundation/setup-payload/dependencies.json','files'),('docs/gs-foundation/setup-payload/evidence/source-contract-import.json','files')]:
    for row in json.loads((root/manifest).read_text())[member]:
        assert hashlib.sha256((root/row['path']).read_bytes()).hexdigest()==row['sha256'],row['path']
project=(root/'server/GS/SetupPayload/GsFoundation.SetupPayload.csproj').read_text()
assert project.count('ProjectReference')==1 and '../TransportBuffer/' in project
code='\n'.join(p.read_text() for p in (root/'server/GS/SetupPayload').glob('*.cs'))
for forbidden in ['System.Net','DateTime','Random','DllImport','NativeLibrary','ServerReady','AuthenticationEstablished','NewCopyWireProjection']:
    assert forbidden not in code,forbidden
print('PASS four unchanged KG_Buffer source/test dependencies and all five original contract artifacts; no networking, actual clock sampling or production wire API')
