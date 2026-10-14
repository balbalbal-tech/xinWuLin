#!/usr/bin/env python3
"""Run real validation entry points with tampered temporary fixtures.
Original frozen files stay untouched. Both normal Python and -O must reject
coedited fixture+manifest, zero/missing/duplicate/reordered/value-changed cases.
Optional --dotnet/--runner checks the actual compiled C# coverage gate too.
"""
from pathlib import Path
import argparse
import copy
import hashlib
import json
import subprocess
import sys
import tempfile
from verify_frozen import CASE_IDS, FROZEN_SHA256, load_frozen, require

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--dotnet')
parser.add_argument('--runner')
args = parser.parse_args()
require(bool(args.dotnet) == bool(args.runner), '--dotnet and --runner must be supplied together')
root = Path(__file__).resolve().parent
original = load_frozen()
original_raw = (root / 'CASES_EXPECTED.json').read_bytes()
original_freeze = json.loads((root / 'FREEZE.json').read_text())
mutations = []
for name in ('zero', 'missing', 'duplicate', 'reorder', 'value'):
    changed = copy.deepcopy(original)
    rows = changed['cases']
    if name == 'zero': changed['cases'] = []
    elif name == 'missing': rows.pop()
    elif name == 'duplicate': rows[-1] = copy.deepcopy(rows[0])
    elif name == 'reorder': rows[0], rows[1] = rows[1], rows[0]
    elif name == 'value': rows[0]['expected']['cursor_after'] = 0
    mutations.append((name, changed))

entries = ('verify_frozen.py', 'check_expected.py', 'negative_oracle_checks.py')
results = []
with tempfile.TemporaryDirectory(prefix='gs-region-coverage-negative-') as directory:
    temp = Path(directory)
    path = temp / 'CASES_EXPECTED.json'
    # Positive control exercises the actual entry points under -O as well.
    path.write_bytes(original_raw)
    (temp / 'FREEZE.json').write_text(json.dumps(original_freeze))
    for optimized in (False, True):
        for entry in entries:
            command = [sys.executable] + (['-O'] if optimized else []) + [str(root / entry), str(path)]
            run = subprocess.run(command, capture_output=True, text=True)
            require(run.returncode == 0, f'Positive control failed: {entry}/optimized={optimized}: {run.stderr}')
    if args.runner:
        run = subprocess.run([args.dotnet, args.runner, str(path)], capture_output=True, text=True)
        require(run.returncode == 0, f'C# positive coverage control failed: {run.stderr}')
    for name, changed in mutations:
        raw = (json.dumps(changed, indent=2) + '\n').encode()
        for coedit_manifest in (False, True):
            path.write_bytes(raw)
            freeze = copy.deepcopy(original_freeze)
            if coedit_manifest:
                freeze['sha256'] = hashlib.sha256(raw).hexdigest()
                freeze['cases'] = len(changed['cases'])
            (temp / 'FREEZE.json').write_text(json.dumps(freeze))
            for optimized in (False, True):
                for entry in entries:
                    command = [sys.executable] + (['-O'] if optimized else []) + [str(root / entry), str(path)]
                    run = subprocess.run(command, capture_output=True, text=True)
                    require(run.returncode != 0, f'Tampered coverage accepted: {name}/{coedit_manifest}/{entry}/{optimized}')
                    require('Frozen source fixture SHA256 mismatch' in run.stderr,
                            f'Unexpected failure instead of hard-pin rejection: {run.stderr}')
                    results.append({'mutation': name, 'coedited_manifest': coedit_manifest,
                                    'entry': entry, 'optimized': optimized, 'status': 'REJECTED_HARD_PIN'})
            if args.runner:
                run = subprocess.run([args.dotnet, args.runner, str(path)], capture_output=True, text=True)
                require(run.returncode != 0 and 'Frozen fixture hash mismatch' in run.stderr,
                        f'C# did not reject through hard-pin gate: {name}/{coedit_manifest}: {run.stderr}')
                results.append({'mutation': name, 'coedited_manifest': coedit_manifest,
                                'entry': 'compiled_CSharp_runner', 'status': 'REJECTED_HARD_PIN'})
require((root / 'CASES_EXPECTED.json').read_bytes() == original_raw, 'Original fixture was modified')
print(json.dumps({'status': 'PASS_HARD_PINNED_COVERAGE_NEGATIVES',
                  'frozen_sha256': FROZEN_SHA256, 'fixed_count': len(CASE_IDS),
                  'checks': len(results), 'compiled_runner_checked': bool(args.runner),
                  'original_fixture_unchanged': True, 'results': results}, indent=2))
