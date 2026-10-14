"""Read-only static source verification. Never executes the original GS."""
from pathlib import Path
import hashlib, json, re, struct
R = Path(__file__).resolve().parent
S = R / 'source'
D = R / 'overlay/docs/player-localqueue-consumer-20261014'
pins = json.loads((D / 'PINS.json').read_text())
elf = Path('/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf').read_bytes()
assert hashlib.sha256(elf).hexdigest() == pins['elfSha256']
assert hashlib.sha256((D / 'SOURCE_STUDY.md').read_bytes()).hexdigest() == '33cb4209a2cc0b0d0fb6d7287f3d480fb17e73f0777a8b5a060778c3166221db'
for record in pins['files']:
    name = Path(record['path']).name
    p = D / ('SOURCE_STUDY.md' if name == 'REPORT.md' else name)
    if name == 'Recovered_IntrusiveLists.cs': p = S / 'server/GS/IntrusiveLists' / name
    elif name not in ['REPORT.md', 'CALL_GRAPH.json']: p = D / 'evidence' / name
    assert hashlib.sha256(p.read_bytes()).hexdigest() == record['sha256'], p
phoff = struct.unpack_from('<Q', elf, 32)[0]
phsize, phcount = struct.unpack_from('<HH', elf, 54)
segments = []
for i in range(phcount):
    kind, flags, off, va, pa, filesz, memsz, align = struct.unpack_from('<IIQQQQQQ', elf, phoff+i*phsize)
    if kind == 1: segments.append((va, off, filesz))
calls, verified = [], 0
for record in pins['checks']:
    p = D / 'evidence' / record['path']
    count = 0
    for line in p.read_text().splitlines():
        m = re.match(r'\s*([0-9a-f]+):\s+((?:[0-9a-f]{2}(?:\s+|$))+)(.*)', line)
        if not m: continue
        address, value = int(m[1], 16), bytes.fromhex(m[2])
        actual = [elf[off+address-va:off+address-va+len(value)] for va, off, sz in segments if va <= address and address+len(value) <= va+sz]
        assert actual == [value], (p, line)
        count += len(value)
        if m[3].strip().startswith('call'):
            calls.append({'function': p.stem, 'site': m[1], 'instruction': m[3].strip()})
    assert count == record['verifiedBytes'], (p, count)
    verified += count
assert verified == 1540
expected = json.loads((D / 'CALL_GRAPH.json').read_text())
assert len(calls) == len(expected) == 41
assert sorted(calls, key=lambda c:c['site']) == sorted(expected, key=lambda c:c['site'])
dependencies = json.loads((R / 'remote-dependencies.json').read_text())
assert dependencies['commit'] == 'ba3ee95f840c21762610032d084eac8ac1a353b2'
for record in dependencies['files']:
    b = (S / record['path']).read_bytes()
    assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest() == record['remoteBlob'], record
print('PASS: pinned report; six ASM files / 1540 ELF bytes; 41 exact call sites; four fixed-main dependency blobs. Original GS was read only, never executed.')
