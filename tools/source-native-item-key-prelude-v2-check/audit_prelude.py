#!/usr/bin/env python3
"""Pure byte-state-machine check of the pinned KTabFile layout and unsupported-row getter prelude."""
import gzip, hashlib, json, pathlib, sys
root = pathlib.Path(sys.argv[1])
legacy_audit = json.loads(pathlib.Path(sys.argv[2]).read_bytes())
d = root / 'config/item-configuration'
mbytes = (d / 'all-source-items.v1.parts.json').read_bytes()
assert hashlib.sha256(mbytes).hexdigest() == 'c15d2af720c5aad5af93bd374f32f0538cbe29e40801f0e15ae28fdbc218efed'
m = json.loads(mbytes)
packed = b''.join((d / 'chunks' / (x['name'] + '.bin')).read_bytes() for x in m['parts'])
assert hashlib.sha256(packed).hexdigest() == m['compressedSha256']
raw = gzip.decompress(packed)
assert hashlib.sha256(raw).hexdigest() == 'a4f4073cfd22aee0d745783259a505680ece0322a80fe8c52d5c3d2a92c7bed7'
tables = {t['sourcePath']: t for t in json.loads(raw)['tables']}
unsupported = {(x['sourcePath'], x['physicalLine']) for x in legacy_audit['unsupportedRows']}

def scan(data):
    # Literal offset/row/column state machine from 0xf5a90c; not a CSV parser.
    offset, row, maximum_column = 0, 0, 0
    metadata = {}
    while offset < len(data):
        column = 0
        while offset < len(data):
            start = offset
            while offset < len(data) and data[offset] not in (9, 13, 10):
                offset += 1
            metadata[row, column] = (start, offset - start)
            if offset >= len(data):
                row += 1
                break
            delimiter = data[offset]
            offset += 1
            if offset >= len(data):
                row += 1
                break
            if delimiter in (13, 10):
                if delimiter == 13 and data[offset] == 10:
                    offset += 1
                row += 1
                break
            column += 1
        maximum_column = max(maximum_column, column)
    return row, maximum_column + 1, metadata

def get(data, height, width, metadata, row, column):
    # row and column already zero based, as after each wrapper subtracts 1.
    if row < 0 or column < 0 or row >= height or column >= width:
        return 0, None
    start, length = metadata.get((row, column), (0, 0))
    if length == 0:
        return -1, b''
    return 1, data[start:start + min(length, 31)]

shapes, observations = [], []
for pin in legacy_audit['tables']:
    table = tables[pin['sourcePath']]
    rawrows = ['\t'.join(r['cells']).encode('gb18030') for r in table['rows']]
    for r, b in zip(table['rows'], rawrows):
        assert hashlib.sha256(b).hexdigest() == r['rawRowSha256']
    sep = b'\n' if pin['lineEnding'] == 'LF' else b'\r\n'
    data = sep.join(rawrows) + (sep if pin['finalLineEnding'] else b'')
    assert len(data) == pin['bytes'] and hashlib.sha256(data).hexdigest() == pin['sha256']
    assert hashlib.sha1(f'blob {len(data)}\0'.encode() + data).hexdigest() == pin['gitBlob']
    height, width, metadata = scan(data)
    assert height == len(table['rows']) and width == max(len(r['cells']) for r in table['rows'])
    # Independently bind every byte cell and every zero-filled missing metadata entry.
    for index, row in enumerate(table['rows']):
        for column in range(width):
            text = row['cells'][column] if column < len(row['cells']) else ''
            status, cell = get(data, height, width, metadata, index, column)
            expected = text.encode('gb18030')[:31]
            assert status == (1 if text else -1) and cell == expected
    shapes.append({'sourcePath': pin['sourcePath'], 'sha256': pin['sha256'], 'gitBlob': pin['gitBlob'], 'height': height, 'width': width, 'dataRowStart': 2, 'dataRowEndInclusive': height})
    for row in table['rows'][1:]:
        if (pin['sourcePath'], row['physicalLine']) not in unsupported:
            continue
        name_status, name_value = get(data, height, width, metadata, row['physicalLine'] - 1, 0)
        calls = [{'physicalColumn': 1, 'returnStatus': name_status, 'int32Output': None, 'stringOutputHex': (name_value or b'').hex(), 'callerDefaultWritten': name_status != 1}]
        if name_status < 0:
            reason = 'EmptyNameColumn1'
            for col in range(2, 5):
                calls.append({'physicalColumn': col, 'returnStatus': None, 'int32Output': None, 'stringOutputHex': None, 'callerDefaultWritten': False})
        else:
            status, value = get(data, height, width, metadata, row['physicalLine'] - 1, 1)
            assert status == -1 and value == b''
            reason = 'EmptyGenreColumn2'
            calls.append({'physicalColumn': 2, 'returnStatus': -1, 'int32Output': 0, 'stringOutputHex': None, 'callerDefaultWritten': True})
            for col in (3, 4):
                calls.append({'physicalColumn': col, 'returnStatus': None, 'int32Output': None, 'stringOutputHex': None, 'callerDefaultWritten': False})
        observations.append({'sourcePath': pin['sourcePath'], 'physicalLine': row['physicalLine'], 'rawRowSha256': row['rawRowSha256'], 'skip': reason, 'calls': calls})
# Boundary cases prove status 0 differs from empty -1 and missing in-range metadata is empty.
h, w, cells = scan(b'name\t0\t1\t2\r\n\r\n')
assert (h, w) == (2, 4)
assert get(b'name\t0\t1\t2\r\n\r\n', h, w, cells, 1, 3) == (-1, b'')
assert get(b'name\t0\t1\t2\r\n\r\n', h, w, cells, 2, 0) == (0, None)
assert get(b'name\t0\t1\t2\r\n\r\n', h, w, cells, -1, 0) == (0, None)
assert get(b'name\t0\t1\t2\r\n\r\n', h, w, cells, 0, 4) == (0, None)
assert scan(b'a\tb\nc\td\n')[:2] == (2, 2)
assert scan(b'a\tb\rc\td\r')[:2] == (2, 2)
assert scan(b'a\tb\r\nc\td\r\n')[:2] == (2, 2)
assert scan(b'a\tb\nc\td')[:2] == (2, 2)
assert len(shapes) == 29 and sum(s['height'] for s in shapes) == 30372
assert len(observations) == 127
assert sum(o['skip'] == 'EmptyNameColumn1' for o in observations) == 123
assert sum(o['skip'] == 'EmptyGenreColumn2' for o in observations) == 4
print(json.dumps({'status': 'PASS', 'version': 2, 'scope': 'conditional exact-untransformed-source-bytes prelude only; no load, atoi or native execution', 'tableShapes': shapes, 'unsupportedRows': observations, 'summary': {'tables': 29, 'physicalRowsIncludingHeaders': 30372, 'legacyUnsupportedRows': 127, 'skipAtName': 123, 'skipAtGenre': 4, 'numericConversionReached': 0, 'newStoredKeys': 0}}, ensure_ascii=False, indent=2))
