#!/usr/bin/env python3
"""Verify the exact frozen candidate, expanding only its losslessly packed JSON."""
import argparse
import gzip
import hashlib
import io
import json
from pathlib import Path, PurePosixPath

ROOT = Path(__file__).resolve().parents[2]
PREFIX = 'docs/gs-foundation/lua-stdio-output-aliases'

def relative_path(value):
    path = PurePosixPath(value)
    if path.is_absolute() or str(path) != value or any(x in ('', '.', '..') for x in path.parts):
        raise ValueError('Invalid evidence path')
    if not value.startswith(PREFIX + '/evidence/'):
        raise ValueError('Outside the fixed evidence directory')
    return path

def expand(data, entry):
    if not 0 < entry['originalBytes'] <= 8 * 1024 * 1024 or not 0 < entry['packedBytes'] <= 2 * 1024 * 1024:
        raise ValueError('Evidence size outside the bounded delivery domain')
    if len(data) != entry['packedBytes'] or hashlib.sha256(data).hexdigest() != entry['packedSha256']:
        raise ValueError('Compressed evidence identity mismatch')
    with gzip.GzipFile(fileobj=io.BytesIO(data), mode='rb') as stream:
        raw = stream.read(entry['originalBytes'] + 1)
    if len(raw) != entry['originalBytes'] or hashlib.sha256(raw).hexdigest() != entry['originalSha256']:
        raise ValueError('Expanded evidence identity mismatch')
    json.loads(raw)
    return raw

def verify(root=ROOT):
    manifest = json.loads((root / PREFIX / 'evidence-packaging.json').read_text())
    if manifest['schemaVersion'] != 1 or manifest['format'] != 'gzip':
        raise ValueError('Unsupported packaging manifest')
    recovered = {}
    for entry in manifest['entries']:
        source = str(relative_path(entry['originalPath']))
        packed = str(relative_path(entry['packedPath']))
        if source in recovered or packed != source + '.gz' or not source.endswith('.json'):
            raise ValueError('Duplicate or mismatched evidence path')
        recovered[source] = expand((root / packed).read_bytes(), entry)
    count = 1  # SHA256SUMS itself is the frozen checksum list.
    covered = set()
    sums = (root / PREFIX / 'SHA256SUMS').read_bytes()
    if hashlib.sha256(sums).hexdigest() != 'c9c50b02fd19a449dec076de2bf4c87f0f0b56ebf49eb72871549b6a1c8c82c2':
        raise ValueError('Original frozen checksum list changed')
    for line in sums.decode('utf-8').splitlines():
        expected, name = line.split('  ', 1)
        raw = recovered[name] if name in recovered else (root / name).read_bytes()
        if hashlib.sha256(raw).hexdigest() != expected:
            raise ValueError('Original frozen identity mismatch: ' + name)
        if name in recovered:
            covered.add(name)
        count += 1
    if covered != set(recovered):
        raise ValueError('Packed dataset not present in frozen checksum list')
    return recovered, count

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument('--verify-only', action='store_true')
    mode.add_argument('--output', type=Path)
    args = parser.parse_args()
    recovered, count = verify()
    if args.output is not None:
        destination = args.output.resolve()
        destination.mkdir(parents=True, exist_ok=False)
        for name, raw in recovered.items():
            output = destination / name
            output.parent.mkdir(parents=True, exist_ok=True)
            with output.open('xb') as stream:
                stream.write(raw)
    print(json.dumps({'status': 'PACKAGED_EVIDENCE_VERIFIED', 'originalFrozenFiles': count,
                      'packedDatasets': len(recovered), 'originalBytes': sum(map(len, recovered.values())),
                      'materialized': args.output is not None}))

if __name__ == '__main__':
    main()
