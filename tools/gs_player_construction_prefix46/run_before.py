#!/usr/bin/env python3
"""Twenty-one finite exact-baseline checks for original33/34/37/40/43; no ancestor matrix."""
import argparse
import json
import os
from pathlib import Path
import sys
import check_shared_delta as delta
import check_whitelist as whitelist
import run_checks

ROOT = Path(__file__).resolve().parents[2]


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--root', required=True, type=Path)
    p.add_argument('--elf', required=True, type=Path)
    p.add_argument('--settings', required=True, type=Path)
    p.add_argument('--output', type=Path, help='fresh directory under the candidate/runtime')
    a = p.parse_args()
    dotnet = os.environ.get('DOTNET')
    if not dotnet:
        p.error('DOTNET must identify the approved managed host')
    root = a.root.resolve()
    if root == ROOT:
        raise ValueError('before execution requires the separate restored baseline')
    m = json.loads((ROOT / whitelist.MANIFEST).read_text())
    if m['baseCommit'] != delta.BASE:
        raise ValueError('exact accepted baseline')
    whitelist.check_dependencies(m['dependencies'])
    delta.check_records(ROOT, m['changedFiles'])
    expected = {x['path']: x['oldSha256'] for x in m['dependencies'] + m['changedFiles']}
    if len(expected) != 626:
        raise ValueError('exact626 baseline sources')
    for relative, digest in expected.items():
        if delta.sha(delta.safe_path(root, relative)) != digest:
            raise ValueError('exact baseline source ' + relative)
    out = (a.output or ROOT / 'runtime/before-results46').resolve()
    out.relative_to((ROOT / 'runtime').resolve())
    out.mkdir(parents=True, exist_ok=False)
    records = []
    def run(command, label):
        return run_checks.execute(command, label, root, out, records, 'before')
    run([sys.executable, '-B', 'tools/gs_player_construction_prefix43/verify_elf.py', '--elf', a.elf.resolve()],
        'baseline-fixed43-static')
    golden_before = {component: (root / f'docs/gs-foundation/{component}/evidence/original-result.json').read_bytes()
                     for _, component in run_checks.LEGACY}
    for configuration in run_checks.CONFIGURATIONS:
        for name, component in run_checks.LEGACY:
            run([dotnet, 'build', f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj',
                 '-c', configuration, '-m:1'], name + '-build-' + configuration)
            result_path = out / (name + '-' + configuration + '.json')
            run([dotnet, f'runtime/gs-foundation/{component}/bin/tests/{configuration}/net8.0/GsFoundation.{name}.Tests.dll',
                 a.settings.resolve(), root / 'docs/gs-foundation/momentum-specified/evidence/original-result.json', result_path],
                name + '-' + configuration)
            if result_path.read_bytes() != golden_before[component]:
                raise ValueError('before original JSON ' + name)
    for relative, digest in expected.items():
        if delta.sha(root / relative) != digest:
            raise ValueError('baseline source/fixture modified during checks ' + relative)
    if len(records) != 21:
        raise ValueError('exact21 finite before checks')
    (out / 'baseline.json').write_text(json.dumps(dict(schemaVersion=1, baseCommit=delta.BASE,
        exactBaselineFiles=626, checks=21, suites=[x[0] for x in run_checks.LEGACY],
        configurations=list(run_checks.CONFIGURATIONS), goldenFixturesUnchanged=True), indent=2) + '\n')
    print('PASS: 21 exact-baseline checks; original33/34/37/40/43 only; exact golden results and complete raw stdout preserved')

if __name__ == '__main__':
    main()
