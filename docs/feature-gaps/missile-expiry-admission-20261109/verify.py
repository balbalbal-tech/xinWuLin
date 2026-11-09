"""Read-only static evidence checks; no runtime, damage or integration claim."""
import hashlib
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
checks = []
for folder, entry in [('missile-phase-one-cost-script-20261108', 'e2494c'),
                      ('missile-phase2-20261108', 'e27224')]:
    pins = json.loads((ROOT / 'docs/feature-gaps' / folder / 'SOURCE_PINS.json').read_text())
    pin = next(p for p in pins['functions'] if p['entry'] == '0x' + entry)
    source = ROOT / 'docs/reverse/gs-ai/phase2/payload/evidence' / (entry + '.asm')
    address, data = int(entry, 16), bytearray()
    for line in source.read_text().splitlines():
        match = re.match(r'^\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)', line)
        if not match:
            continue
        assert int(match[1], 16) == address
        chunk = bytes.fromhex(match[2])
        data.extend(chunk)
        address += len(chunk)
    assert len(data) == pin['bytes']
    assert address == int(pin['end_exclusive'], 16)
    assert hashlib.sha256(data).hexdigest() == pin['sha256']
    checks.append({'entry': pin['entry'], 'bytes': len(data), 'sha256': pin['sha256']})

asm = (ROOT / 'docs/reverse/gs-ai/phase2/payload/evidence/e2494c.asm').read_text()
first = re.search(r'e249fc:.*call\s+e27224', asm)
second = re.search(r'e24a12:.*call\s+e275c4', asm)
assert first and second and first.start() < second.start()
paths = {
    'server-business/Online/ActiveSkills/BasicAttackMissileSource.cs': [
        'not-native-visit-clock', 'return new(74,1,1,5,11);',
        'return elapsed>=allocation.LifeFrames?TickAction.Retire:TickAction.ProbeCollision;'],
    'server-business/Online/ActiveSkills/DaxumiMissileSource.cs': [
        'stationary;one-action-per-accepted-Core-frame;not-native-visit-clock',
        'This root has no Next stage.', 'if (stageOrdinal != 0 || missileOrdinal != 0)',
        'return new(48, 3, 9, 15);', 'StationaryMissileLifecycle.Inspect('],
}
current = []
for path, anchors in paths.items():
    raw = (ROOT / path).read_bytes()
    for anchor in anchors:
        assert anchor in raw.decode(), (path, anchor)
    current.append({'path': path, 'sha256': hashlib.sha256(raw).hexdigest(), 'anchor_checks': len(anchors)})
print(json.dumps({'status': 'PASS', 'scope': 'static expiry admission evidence only',
                  'runtime_or_integration_test': False, 'elf_or_fde_reverified': False,
                  'ordered_expiry_callsite_check': True,
                  'original_functions': checks, 'current_files': current}, indent=2))
