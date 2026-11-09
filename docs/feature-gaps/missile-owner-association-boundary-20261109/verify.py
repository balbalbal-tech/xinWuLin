"""Read-only static comparison; no compilation, original execution, or runtime claim."""
import hashlib
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
CASES = [
    ('missile-post-create-links-20261108', '6b5190'),
    ('missile-post-create-links-20261108', '6b5524'),
    ('held-effect-association-producer-20261108', '4f5058'),
]
results = []
for folder, entry in CASES:
    base = ROOT / 'docs/feature-gaps' / folder
    pins = json.loads((base / 'SOURCE_PINS.json').read_text())
    pin = next(p for p in pins['functions'] if p['entry'] == '0x' + entry)
    data = bytearray()
    address = int(entry, 16)
    for line in (base / (entry + '.asm')).read_text().splitlines():
        match = re.match(r'^\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)', line)
        if not match:
            continue
        assert int(match[1], 16) == address, (entry, 'noncontiguous', line)
        chunk = bytes.fromhex(match[2])
        data.extend(chunk)
        address += len(chunk)
    digest = hashlib.sha256(data).hexdigest()
    assert len(data) == pin['bytes'], (entry, 'length')
    assert address == int(pin['end_exclusive'], 16), (entry, 'end')
    assert digest == pin['sha256'], (entry, 'sha256')
    results.append({'entry': pin['entry'], 'bytes': len(data), 'sha256': digest})

paths = {
    'server-business/Online/ActiveSkills/StationaryMissileLifecycle.cs': [
        'Pure lifecycle decision only', 'child dispatch, or state mutation.',
        'internal enum Action { Wait, Activate, ProbeCollision, Retire }',
        'return elapsed >= lifeFrames ? Action.Retire : Action.ProbeCollision;'],
    'server-business/Online/MobileOrdinaryRootCastPolicy.cs': [
        'internal sealed record StoredOrdinaryRootMissile(',
        'public long? RetiredFrame{get;init;}',
        'ordinary_root_source_not_closed', 'ordinary_root_retirement_pair'],
}
current = []
for relative, anchors in paths.items():
    raw = (ROOT / relative).read_bytes()
    content = raw.decode()
    for anchor in anchors:
        assert anchor in content, (relative, anchor)
    current.append({'path': relative, 'sha256': hashlib.sha256(raw).hexdigest(),
                    'anchor_checks': len(anchors)})
print(json.dumps({'status': 'PASS', 'scope': 'static existing-byte-pin and current-code boundary check',
                  'elf_or_fde_reverified': False, 'runtime_or_integration_test': False,
                  'original_functions': results, 'current_files': current}, indent=2))
