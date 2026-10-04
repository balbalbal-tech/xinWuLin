#!/usr/bin/env python3
"""Finite serial current-stage checks; all result JSON must match existing golden bytes."""
import argparse
import json
import os
from pathlib import Path
import subprocess
import sys

ROOT = Path(__file__).resolve().parents[2]
LEGACY = [('PlayerConstructionPrefix', 'player-construction-prefix'),
          ('PlayerConstructionPrefix34', 'player-construction-prefix34'),
          ('PlayerConstructionPrefix37', 'player-construction-prefix37')]
NEW = ('PlayerConstructionPrefix40', 'player-construction-prefix40')

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf', required=True, type=Path)
    p.add_argument('--settings', required=True, type=Path)
    p.add_argument('--bootstrap-new-golden', action='store_true', help='Explicitly create only the absent new40 golden after Debug succeeds; Release must match')
    mode = p.add_mutually_exclusive_group()
    mode.add_argument('--new-only', action='store_true')
    mode.add_argument('--legacy-only', action='store_true')
    a = p.parse_args()
    out = ROOT / ('runtime/checks40-new' if a.new_only else 'runtime/checks40-legacy' if a.legacy_only else 'runtime/checks40')
    out.mkdir(parents=True, exist_ok=True)
    records = []
    def run(command, label):
        result = subprocess.run([str(s) for s in command], cwd=ROOT, text=True, capture_output=True)
        log = (result.stdout + result.stderr).replace(str(ROOT), '<candidate>')
        (out / (label + '.txt')).write_text(log)
        tail = '\n'.join(log.rstrip().splitlines()[-4:])
        records.append(dict(check=label, exit=result.returncode, tail=tail))
        (out / 'results.json').write_text(json.dumps(records, indent=2) + '\n')
        print(label + ':\n' + tail, flush=True)
        if result.returncode:
            raise ValueError(label)
    suites = LEGACY if a.legacy_only else [NEW] if a.new_only else LEGACY + [NEW]
    new_golden = ROOT / 'docs/gs-foundation/player-construction-prefix40/evidence/original-result.json'
    if a.bootstrap_new_golden and (a.legacy_only or new_golden.exists()):
        raise ValueError('bootstrap requires an absent new40 golden and cannot use --legacy-only')
    # Older fixtures are always strict. New40 may be established only by the explicit flag.
    for _, component in suites:
        golden = ROOT / f'docs/gs-foundation/{component}/evidence/original-result.json'
        if not golden.is_file() and not (component == NEW[1] and a.bootstrap_new_golden):
            raise ValueError('missing reviewed golden result for ' + component)
    if not a.legacy_only:
        for flags in ([], ['--negative']):
            run([sys.executable, '-B', 'tools/gs_player_construction_prefix40/verify_elf.py', '--elf', a.elf.resolve(), *flags],
                'static' + ('-negative' if flags else ''))
        run([sys.executable, '-B', 'tools/gs_player_construction_prefix40/check_shared_delta.py'], 'shared-delta')
    for configuration in ('Debug', 'Release'):
        for name, component in suites:
            run([os.environ['DOTNET'], 'build', f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj',
                 '-c', configuration, '-m:1'], name + '-build-' + configuration)
            result_path = out / (name + '-' + configuration + '.json')
            run([os.environ['DOTNET'], f'runtime/gs-foundation/{component}/bin/tests/{configuration}/net8.0/GsFoundation.{name}.Tests.dll',
                 a.settings.resolve(), ROOT / 'docs/gs-foundation/momentum-specified/evidence/original-result.json', result_path],
                name + '-' + configuration)
            golden = ROOT / f'docs/gs-foundation/{component}/evidence/original-result.json'
            if a.bootstrap_new_golden and component == NEW[1] and configuration == 'Debug':
                with golden.open('xb') as target:
                    target.write(result_path.read_bytes())
                print('Created absent new40 golden from successful Debug result; Release must match', flush=True)
            if result_path.read_bytes() != golden.read_bytes():
                raise ValueError('original result mismatch ' + name)
    expected = 12 if a.legacy_only else 7 if a.new_only else 19
    if len(records) != expected:
        raise ValueError('finite check count')
    print('PASS:', len(records), 'finite checks; fixed prefix suites only; serial builds; exact golden results')

if __name__ == '__main__':
    main()
