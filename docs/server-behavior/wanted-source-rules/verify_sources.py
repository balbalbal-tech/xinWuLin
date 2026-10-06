#!/usr/bin/env python3
"""Verify source provenance bytes only. Never execute the source scripts or GS."""
from pathlib import Path
import hashlib
import json

root = Path(__file__).resolve().parents[3]
manifest = json.loads(Path(__file__).with_name('source-manifest.json').read_text())
assert manifest['sourceCommit'] == '5988037fa7f800370581c30c23d3b12a37655a9c'
for entry in manifest['entries']:
    path = (root / entry['localPath']).resolve()
    if not path.is_relative_to(root):
        raise ValueError('source path outside repository')
    data = path.read_bytes()
    blob = hashlib.sha1(b'blob ' + str(len(data)).encode('ascii') + b'\0' + data).hexdigest()
    if (len(data), hashlib.sha256(data).hexdigest(), blob) != (entry['bytes'], entry['sha256'], entry['gitBlob']):
        raise ValueError('source identity mismatch: ' + entry['localPath'])
print(json.dumps({'success': True, 'originalSourcesVerified': len(manifest['entries']), 'sourceCommit': manifest['sourceCommit']}))
