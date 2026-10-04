#!/usr/bin/env python3
"""Thirteen finite original33/34/37 checks on exact2e27d28 source; no ancestor matrix."""
import argparse
import json
import os
from pathlib import Path
import subprocess
import sys
import check_shared_delta as delta
import run_checks

ROOT = Path(__file__).resolve().parents[2]

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--root', required=True, type=Path)
    p.add_argument('--elf', required=True, type=Path)
    p.add_argument('--settings', required=True, type=Path)
    a = p.parse_args()
    root = a.root.resolve()
    out = ROOT / 'runtime/before-results40'
    out.mkdir(parents=True, exist_ok=True)
    records = []
    for relative, expected in delta.BEFORE.items():
        if delta.sha(root / relative) != expected:
            raise ValueError('exact baseline before ' + relative)
    def run(command, label):
        result = subprocess.run([str(s) for s in command], cwd=root, text=True, capture_output=True)
        log = (result.stdout + result.stderr).replace(str(root), '<before>')
        (out / (label + '.txt')).write_text(log)
        tail = '\n'.join(log.rstrip().splitlines()[-4:])
        records.append(dict(check=label, exit=result.returncode, tail=tail))
        (out / 'results.json').write_text(json.dumps(records, indent=2) + '\n')
        print(label + ':\n' + tail, flush=True)
        if result.returncode:
            raise ValueError(label)
    run([sys.executable, '-B', 'tools/gs_player_construction_prefix37/verify_elf.py', '--elf', a.elf.resolve()],
        'baseline-fixed37-static')
    for configuration in ('Debug', 'Release'):
        for name, component in run_checks.LEGACY:
            run([os.environ['DOTNET'], 'build', f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj',
                 '-c', configuration, '-m:1'], name + '-build-' + configuration)
            result_path = out / (name + '-' + configuration + '.json')
            run([os.environ['DOTNET'], f'runtime/gs-foundation/{component}/bin/tests/{configuration}/net8.0/GsFoundation.{name}.Tests.dll',
                 a.settings.resolve(), root / 'docs/gs-foundation/momentum-specified/evidence/original-result.json', result_path],
                name + '-' + configuration)
            if result_path.read_bytes() != (root / f'docs/gs-foundation/{component}/evidence/original-result.json').read_bytes():
                raise ValueError('before original JSON ' + name)
    if len(records) != 13:
        raise ValueError('exact13 finite before checks')
    print('PASS: 13 exact-baseline checks; original33/34/37 only; exact golden results')

if __name__ == '__main__':
    main()
