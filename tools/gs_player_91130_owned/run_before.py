#!/usr/bin/env python3
"""Four finite managed checks of the exact 16-file original Attribute baseline."""
import argparse
import json
import os
from pathlib import Path
import run_checks

ROOT = run_checks.ROOT


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', required=True, type=Path)
    parser.add_argument('--output', type=Path)
    parser.add_argument('--timeout', type=int, default=240)
    args = parser.parse_args()
    dotnet = os.environ.get('DOTNET')
    if not dotnet:
        parser.error('DOTNET must identify the separately approved managed SDK host')
    if args.timeout <= 0:
        parser.error('--timeout must be positive')
    root = args.root.resolve()
    if root == ROOT:
        raise ValueError('before execution requires its separate restored16-file tree')
    expected = run_checks.verify_regression_files(root, after=False)
    # Refuse accidental expansion to historical matrices or new implementation files.
    actual_sources = {str(path.relative_to(root)) for prefix in ('server', 'tests', 'docs', 'tools')
        for path in (root / prefix).rglob('*') if path.is_file()}
    if actual_sources != set(expected):
        raise ValueError('before source tree is not exactly the finite16-file inventory')
    output = (args.output or ROOT / 'runtime/gs-foundation/player-91130-owned/before-results').resolve()
    output.relative_to((ROOT / 'runtime').resolve())
    output.mkdir(parents=True, exist_ok=False)
    records = []
    try:
        for configuration in run_checks.CONFIGURATIONS:
            run_checks.execute([dotnet, 'build', run_checks.LEGACY_PROJECT, '-c', configuration, '-m:1'],
                'AttributeConstruction-build-' + configuration, root, output, records, args.timeout)
            run_checks.execute([dotnet, run_checks.LEGACY_DLL.format(configuration)],
                'AttributeConstruction-' + configuration, root, output, records, args.timeout)
    finally:
        run_checks.verify_regression_files(root, after=False)
    for stream in ('stdout', 'stderr'):
        if (output / ('AttributeConstruction-Debug.' + stream + '.txt')).read_bytes() != (output / ('AttributeConstruction-Release.' + stream + '.txt')).read_bytes():
            raise ValueError('baseline Debug/Release raw ' + stream + ' differs')
    if len(records) != 4:
        raise ValueError('exact four checks required')
    (output / 'baseline.json').write_text(json.dumps(dict(schemaVersion=1, exactBaselineFiles=16,
        checks=4, suites=['AttributeConstruction'], configurations=list(run_checks.CONFIGURATIONS),
        sourceSha256=expected, sourceAndFixtureBytesUnchanged=True,
        crossConfigurationStdoutEqual=True, crossConfigurationStderrEqual=True), indent=2) + '\n')
    print('PASS: four checks of exact16 baseline files; original Attribute Debug/Release raw stdout/stderr preserved; no golden bootstrapping')


if __name__ == '__main__':
    main()
