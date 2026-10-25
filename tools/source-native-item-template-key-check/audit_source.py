#!/usr/bin/env python3
"""Independent fixed-corpus byte/key audit. No original binary or gameplay execution."""
import collections, gzip, hashlib, json, pathlib, re, sys
root = pathlib.Path(sys.argv[1])
d = root / 'config/item-configuration'
mbytes = (d / 'all-source-items.v1.parts.json').read_bytes()
assert hashlib.sha256(mbytes).hexdigest() == 'c15d2af720c5aad5af93bd374f32f0538cbe29e40801f0e15ae28fdbc218efed'
m = json.loads(mbytes)
parts = [(d / 'chunks' / (p['name'] + '.bin')).read_bytes() for p in m['parts']]
for p, b in zip(m['parts'], parts):
    assert len(b) == p['bytes'] and hashlib.sha256(b).hexdigest() == p['sha256']
packed = b''.join(parts)
assert len(packed) == m['compressedBytes'] and hashlib.sha256(packed).hexdigest() == m['compressedSha256']
raw = gzip.decompress(packed)
assert len(raw) == m['expandedBytes'] and hashlib.sha256(raw).hexdigest() == 'a4f4073cfd22aee0d745783259a505680ece0322a80fe8c52d5c3d2a92c7bed7'
c = json.loads(raw)
ebytes = (root / 'docs/source-monster-drop-item-reference/native-initializer/evidence.json').read_bytes()
assert hashlib.sha256(ebytes).hexdigest() == '9b096740296775968a23f93ee4ef2f608f27094c6263b42c711d3a164d0f2d5a'
e = json.loads(ebytes)
assert len(e['calls']) == 30 and [x['order'] for x in e['calls']] == list(range(30))
tables = {t['sourcePath']: t for t in c['tables']}
pins, allrows, unsupportedrows = [], [], []
for call in e['calls']:
    if call['loaderVa'] != '0x78a288':
        assert call['path'] == 'settings/item/surface.txt'
        continue
    t = tables[call['path']]
    keys, unsupported, rawrows = [], [], []
    for r in t['rows']:
        b = '\t'.join(r['cells']).encode('gb18030')
        assert hashlib.sha256(b).hexdigest() == r['rawRowSha256']
        rawrows.append(b)
        fields = r['cells'][1:4]
        key = tuple(map(int, fields)) if r['physicalLine'] > 1 and len(fields) == 3 and all(re.fullmatch('[0-9]+', x) and int(x) <= 2147483647 for x in fields) else None
        if key is not None:
            keys.append((r['physicalLine'], key, r['sourceKey']))
            allrows.append((t['sourcePath'], r['physicalLine'], key))
        else:
            if r['physicalLine'] > 1: unsupported.append({'sourcePath': t['sourcePath'], 'physicalLine': r['physicalLine'], 'rawFields': fields, 'rawRowSha256': r['rawRowSha256']})
    # These two explicit physical formats are admitted only after whole-source hash agreement.
    candidates = [(sep, final, sep.join(rawrows) + (sep if final else b'')) for sep in (b'\r\n', b'\n') for final in (False, True)]
    matches = [(sep, final, b) for sep, final, b in candidates if len(b) == t['bytes'] and hashlib.sha256(b).hexdigest() == t['sha256']]
    assert len(matches) == 1
    sep, final, b = matches[0]
    assert hashlib.sha1(f'blob {len(b)}\0'.encode() + b).hexdigest() == t['gitBlob']
    pins.append({k: t[k] for k in ['sourcePath', 'bytes', 'sha256', 'gitBlob', 'encoding', 'status']} | {'initializerOrder': call['order'], 'lineEnding': 'CRLF' if sep == b'\r\n' else 'LF', 'finalLineEnding': final, 'physicalRows': len(t['rows']), 'supportedRows': len(keys), 'unsupportedRows': len(unsupported), 'canonicalNullSupportedRows': sum(x[2] is None for x in keys)})
    unsupportedrows += unsupported
stored, lookup = collections.defaultdict(list), collections.defaultdict(list)
for p, line, key in allrows:
    s = (key[0] & 255, key[1] & 255, key[2] & 65535)
    n = s[:2] + (1,) if s[:2] in [(2, 14), (1, 6)] else s
    stored[s].append((p, line, key))
    lookup[n].append((p, line, key))
coverage = {'tables': len(pins), 'physicalRowsIncludingHeaders': sum(p['physicalRows'] for p in pins), 'physicalDataRows': sum(p['physicalRows'] - 1 for p in pins), 'supportedRows': len(allrows), 'unsupportedRows': len(unsupportedrows), 'canonicalNullSupportedRows': sum(p['canonicalNullSupportedRows'] for p in pins), 'rawDuplicateGroups': sum(len(v) > 1 for v in stored.values()), 'narrowingCollisionGroups': sum(len(set(x[2] for x in v)) > 1 for v in stored.values()), 'lookupCoalescedGroups': sum(len(set(x[2] for x in v)) > 1 for v in lookup.values()), 'changedNarrowingRows': sum(k != (k[0] & 255, k[1] & 255, k[2] & 65535) for _, _, k in allrows), 'lookupForcedRows': sum((k[0] & 255, k[1] & 255) in [(2, 14), (1, 6)] for _, _, k in allrows)}
assert (coverage['tables'], coverage['physicalDataRows'], coverage['supportedRows'], coverage['unsupportedRows'], coverage['canonicalNullSupportedRows'], coverage['narrowingCollisionGroups']) == (29, 30343, 30216, 127, 84, 0)
print(json.dumps({'status': 'PASS', 'authority': 'declarations_only_not_load_success_or_eligibility', 'tables': pins, 'coverage': coverage, 'unsupportedRows': unsupportedrows}, ensure_ascii=False, indent=2))
