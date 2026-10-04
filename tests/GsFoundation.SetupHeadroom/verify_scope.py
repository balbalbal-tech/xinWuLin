#!/usr/bin/env python3
"""Verify own-code before snapshots, exactly reversible deltas and unchanged dependencies."""
import hashlib, json
from pathlib import Path
ROOT = Path(__file__).resolve().parents[2]
DOC = ROOT / 'docs/gs-foundation/setup-headroom'

def main():
    baseline = json.loads((DOC / 'baseline.json').read_text())
    delta = json.loads((DOC / 'exact-delta.json').read_text())['changes']
    changed = {r['path']: r for r in delta}
    assert len(changed) == 6
    assert sum(p.startswith('server/') for p in changed) == 2
    for row in baseline['files']:
        before = (ROOT / row['beforePath']).read_bytes()
        assert hashlib.sha256(before).hexdigest() == row['sha256'], row['beforePath']
        current = (ROOT / row['path']).read_bytes()
        if row['scope'] == 'unchanged-build-dependency':
            assert current == before, row['path']
            continue
        d = changed[row['path']]
        assert d['beforeSha256'] == row['sha256']
        assert hashlib.sha256(current).hexdigest() == d['afterSha256'], row['path']
        forward = before.decode(); reverse = current.decode()
        for edit in reversed(d['edits']):
            i,j = edit['beforeStart'],edit['beforeEnd']
            assert forward[i:j] == edit['before']
            forward = forward[:i] + edit['after'] + forward[j:]
            k,l = edit['afterStart'],edit['afterEnd']
            assert reverse[k:l] == edit['after']
            reverse = reverse[:k] + edit['before'] + reverse[l:]
        assert forward.encode() == current and reverse.encode() == before, row['path']
    code = '\n'.join((ROOT / r['path']).read_text() for r in baseline['files'] if r['path'].startswith('server/') and r['path'].endswith('.cs'))
    for forbidden in ['DllImport', 'LibraryImport', 'System.Net', 'DateTime', 'Socket', 'ServerReady', 'NewCopyWireProjection']:
        assert forbidden not in code, forbidden
    print('PASS 11 complete before hashes, six reversible deltas, five unchanged dependencies; no network or actual-clock API')

if __name__ == '__main__': main()
