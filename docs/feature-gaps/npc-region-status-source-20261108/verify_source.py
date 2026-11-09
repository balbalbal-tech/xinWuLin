"""Static source decoding in the validated sample domain; never executes GS."""
import collections, hashlib, json, pathlib, struct
root = pathlib.Path(__file__).resolve().parent
pin = json.loads((root / 'SOURCE_RESOURCE.json').read_text())
b = (root / '147_Region_S.original.dat').read_bytes()
assert len(b) == pin['bytes']
assert hashlib.sha256(b).hexdigest() == pin['sha256']
assert hashlib.sha1(b'blob ' + str(len(b)).encode() + b'\0' + b).hexdigest() == pin['git_blob']
sections, = struct.unpack_from('<I', b)
assert sections == 6
base = 4 + sections * 8
offset, size = struct.unpack_from('<II', b, 12)
start = base + offset
assert start + size <= len(b)  # explicit safe sample domain, not original short-read handling
raw = b[start:start + size]
count, = struct.unpack_from('<I', raw)
assert size == 12 + count * 8
plane = [0] * 512
records = []
for i in range(count):
    x, y, run, ignored, code = struct.unpack_from('<BBBBI', raw, 12 + i * 8)
    accepted = y <= 31 and x + run - 1 <= 15
    records.append(dict(x=x, y=y, run=run, code=f'{code:08X}', accepted=accepted))
    if accepted:
        for j in range(run):
            plane[(x + j) * 32 + y] = code
mapping = {k:i+1 for i,k in enumerate([0xA18EAD86,0x6CD626FF,0x6EAD2F84,0x6864D509,0x6A33DA9E,0x678AC023])}
assert count == 5 and sum(v != 0 for v in plane) == 13
assert all(mapping.get(v, 0) == 0 for v in plane)
result = dict(status='PASS', sections=sections, second_segment_absolute=start, second_segment_bytes=size,
              records=records, nonzero_cells=13, mapped_nonzero_status_cells=0,
              code_counts={f'{k:08X}':v for k,v in sorted(collections.Counter(plane).items())},
              scope='Static one-file decode; not GS execution, live NPC or transport validation')
(root / 'DECODE_REPORT.json').write_text(json.dumps(result, indent=2) + '\n')
print(json.dumps(result))
