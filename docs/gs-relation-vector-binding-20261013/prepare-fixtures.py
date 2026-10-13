#!/usr/bin/env python3
"""Restore the three test fixtures from this formal package, after original hashes.
Only tiny fixture payloads are materialized into an explicitly selected runtime
directory. No dependency on the review scratch tree, no SDK or network operation.
"""
import argparse, gzip, hashlib, json
from pathlib import Path
ROOT = Path(__file__).resolve().parent / 'review'

def payload(relative):
    path = ROOT / relative
    if path.is_file(): return path.read_bytes()
    packed = Path(str(path) + '.gz')
    if not packed.is_file(): raise FileNotFoundError('Missing packaged fixture/proof: ' + str(path))
    return gzip.decompress(packed.read_bytes())

def verified_payloads():
    frozen = json.loads((ROOT / 'ORACLE_FREEZE.json').read_text())
    result = {}
    for row in frozen['files']:
        value = payload(row['path'])
        assert len(value) == row['bytes'] and hashlib.sha256(value).hexdigest() == row['sha256'], 'Frozen packaged source changed: ' + row['path']
        result[row['path']] = value
    composition = payload('oracle/composition_expected.json')
    frozen_composition = json.loads((ROOT / 'COMPOSITION_ORACLE_FREEZE.json').read_text())
    assert hashlib.sha256(composition).hexdigest() == frozen_composition['expected_sha256'], 'Frozen composition expected changed'
    result['oracle/composition_expected.json'] = composition
    return result

def main():
    p = argparse.ArgumentParser(); p.add_argument('--output', type=Path, required=True); a = p.parse_args()
    values = verified_payloads(); a.output.mkdir(parents=True, exist_ok=True)
    for name in ['binding_cases.json', 'binding_expected.json', 'composition_expected.json']:
        target = a.output / name
        assert not target.is_symlink(), 'Fixture output must be a real file, not a symlink'
        target.write_bytes(values['oracle/' + name])
    print('PASS: all original frozen hashes verified; three fixtures restored under ' + str(a.output.resolve()))

if __name__ == '__main__': main()
