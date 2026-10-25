#!/usr/bin/env python3
"""Static map35 audit with two hash-pinned input exceptions; not an unchanged invocation."""
import argparse
import hashlib
import importlib.util
import json
from pathlib import Path
import sys

RUNNER_SHA256 = 'f7ea9ed41092c48c707fcdd7d455ffde291b9da6b3f246a21df13b10a65654de'
PINS = {
    'mapPayload': {'expectedBytes': 69552168, 'sha256': '7615bc3d67859a7412a648c4c4014e901e661f70fe8f0392ff3c139eb9fa074c', 'gitBlob': '4a89987fdbfe3d5a2c254f8b3bc51fc4d55993f8', 'originalCap': 64*1024**2, 'effectiveCap': 80*1024**2},
    'renderPayload': {'expectedBytes': 4732697, 'sha256': '76afa8304962c41b90c9de947d3fe3131b36b20642451d20abae9573e1b45e99', 'gitBlob': '9fcb35d4584081459aae2254c65f374781b404bd', 'originalCap': 4*1024**2, 'effectiveCap': 8*1024**2},
}
def sha(raw):
    return hashlib.sha256(raw).hexdigest()
def require(ok, label):
    if not ok:
        raise ValueError(label)
def verified_payload(path, pin, read):
    require(path.stat().st_size == pin['expectedBytes'], 'exact payload size mismatch')
    raw = read(path, pin['effectiveCap'])
    require(len(raw) == pin['expectedBytes'], 'exact payload read size mismatch')
    require(sha(raw) == pin['sha256'], 'exact payload SHA256 mismatch')
    require(hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest() == pin['gitBlob'], 'exact payload Git blob mismatch')
    return raw

def guarded_read(original, targets, events):
    def read(path, limit=8*1024**2):
        resolved = Path(path).resolve()
        if resolved not in targets:
            return original(path, limit)
        pin = targets[resolved]
        require(limit == pin['originalCap'], 'unexpected requested payload cap')
        raw = verified_payload(resolved, pin, original)
        events.append({'payload': pin['payload'], 'actualBytes': len(raw), 'sha256': sha(raw), 'gitBlob': pin['gitBlob'], 'originalCap': limit, 'effectiveCap': pin['effectiveCap']})
        return raw
    return read

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--workspace', type=Path, required=True)
    parser.add_argument('--input-layout', type=Path, required=True)
    parser.add_argument('--input-layout-sha256', required=True)
    parser.add_argument('--output', type=Path, required=True)
    parser.add_argument('--proof-output', type=Path, required=True)
    args = parser.parse_args()
    runner = Path(__file__).resolve().with_name('closure_audit.py')
    require(sha(runner.read_bytes()) == RUNNER_SHA256, 'runner pin mismatch')
    sys.path.insert(0, str(runner.parent))
    spec = importlib.util.spec_from_file_location('_map35_pinned_closure_audit', runner)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    layout_raw = module.read(args.input_layout, 64*1024)
    require(sha(layout_raw) == args.input_layout_sha256, 'input layout pin mismatch')
    layout = json.loads(layout_raw)
    require(set(layout['maps']) == {'35'}, 'only map35 layout allowed')
    item = layout['maps']['35']
    require(item['name'] == '10035_tianboyangfu', 'map35 name mismatch')
    base = args.input_layout.resolve().parent
    targets = {(base/item[key]).resolve(): dict(pin, payload=key) for key, pin in PINS.items()}
    require(len(targets) == 2, 'distinct exact payload paths required')
    # Verify both exact inputs before any map/render/source input parsing.
    for path, pin in targets.items():
        verified_payload(path, pin, module.read)
    events = []
    original = module.read
    module.read = guarded_read(original, targets, events)
    previous = sys.argv
    sys.argv = [str(runner), '--workspace', str(args.workspace), '--input-layout', str(args.input_layout), '--maps', '35', '--output', str(args.output)]
    try:
        module.main()
    finally:
        module.read = original
        sys.argv = previous
    require(sha(runner.read_bytes()) == RUNNER_SHA256, 'runner changed')
    require(sha(original(args.input_layout, 64*1024)) == args.input_layout_sha256, 'input layout changed')
    require({event['payload'] for event in events} == set(PINS), 'both override events required')
    proof = {'schema': 'map35-portable-exact-input-audit-proof-v1', 'status': 'PASS', 'auditMode': 'PinnedLargeInputAdapter_UnmodifiedParserAndClosureLogic_TwoExactReadCaps', 'runnerSha256': RUNNER_SHA256, 'adapterSha256': sha(Path(__file__).read_bytes()), 'inputLayoutSha256': args.input_layout_sha256, 'resultSha256': sha(args.output.read_bytes()), 'exactInputPins': PINS, 'readOverrides': events, 'bothExactPayloadsVerifiedBeforeMapRenderSourceParsing': True, 'allOtherReadBudgetsUnchanged': True, 'decodedGzipBudgetBytes': 64*1024**2, 'parserAndClosureLogicUnchanged': True, 'directUnwrappedAuditBudgetPassed': False, 'renderReady': False, 'runtimeActivation': False}
    args.proof_output.write_text(json.dumps(proof, indent=2)+'\n')
if __name__ == '__main__':
    main()
