#!/usr/bin/env python3
"""Delivery integrity checks; these are not additional managed/runtime passes."""
import hashlib
import importlib.util
import json
from pathlib import Path

root = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location('packaging_check', root / 'tools/gs_lua_stdio_output_aliases/verify_packaged_evidence.py')
module = importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)
recovered, count = module.verify(root)
assert count == 46 and len(recovered) == 8
entry = json.loads((root / module.PREFIX / 'evidence-packaging.json').read_text())['entries'][0]
data = (root / entry['packedPath']).read_bytes()
negative_cases = 0
def rejected(action):
    global negative_cases
    try:
        action()
    except (ValueError, OSError, EOFError):
        negative_cases += 1
    else:
        raise AssertionError('Invalid evidence accepted')
rejected(lambda: module.expand(data[:-1], entry))
rejected(lambda: module.expand(data, {**entry, 'originalBytes': entry['originalBytes'] - 1}))
rejected(lambda: module.expand(data, {**entry, 'originalSha256': '0' * 64}))
rejected(lambda: module.expand(data, {**entry, 'originalBytes': 9 * 1024 * 1024}))
rejected(lambda: module.relative_path('/tmp/unrelated'))
rejected(lambda: module.relative_path(module.PREFIX + '/evidence/../../unrelated'))
assert negative_cases == 6
print(json.dumps({'status': 'PACKAGING_TESTS_PASS', 'frozenFiles': count,
                  'datasets': len(recovered), 'negativeCases': negative_cases,
                  'runtimeRetested': False}))
