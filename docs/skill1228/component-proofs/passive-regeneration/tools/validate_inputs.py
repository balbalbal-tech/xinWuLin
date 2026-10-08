#!/usr/bin/env python3
"""Verify frozen input identities; never execute GS or regenerate oracle outputs."""
from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[1]
manifest=json.loads((root/'input-sources.json').read_text())
for entry in manifest['sources']:
    source=root.parent/entry['path']
    data=source.read_bytes()
    assert hashlib.sha256(data).hexdigest()==entry['sha256'],entry['path']
    if 'candidate_copy' in entry:
        assert (root/entry['candidate_copy']).read_bytes()==data
    if 'git_blob' in entry:
        assert len(data)==entry['bytes']
        assert hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()==entry['git_blob']
hp=json.loads((root/'tests/PassiveRegeneration1228/evidence/golden-vectors.json').read_text())
owner=json.loads((root/'tests/PassiveRegeneration1228/evidence/ownership-vectors.json').read_text())
assert len(hp['cases'])==42 and len(hp['finite_input_admission_diagnostics'])==4
assert len(owner['cases'])==13 and sum(len(c['steps']) for c in owner['cases'])==48
print(json.dumps({'input_hashes':'PASS','hp_cases':42,'owner_sequences':13,'owner_transitions':48,
                  'original_gs_executed':False,'dotnet_run':False,'production_host_integrated':False}))
