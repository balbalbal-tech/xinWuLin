#!/usr/bin/env python3
"""Build/run only six original prefix suites in Debug/Release on exact742 accepted baseline bytes."""
import argparse
import json
from pathlib import Path
import check_shared_delta as delta
import check_whitelist as whitelist
import run_checks

ROOT = whitelist.ROOT


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', required=True, type=Path)
    parser.add_argument('--settings', required=True, type=Path)
    parser.add_argument('--output', required=True, type=Path)
    parser.add_argument('--timeout', type=int, default=240)
    args = parser.parse_args()
    dotnet = run_checks.sdk(parser)
    root, output = args.root.resolve(), args.output.resolve()
    root.relative_to((ROOT / 'runtime').resolve())
    output.relative_to((ROOT / 'runtime').resolve())
    delta.require(args.timeout > 0 and args.settings.is_file() and root != ROOT, 'restored baseline, actual PAK and positive timeout required')
    _, _, expected = whitelist.baseline(ROOT)
    run_checks.require_preserved(root, expected)
    source_paths = {path.relative_to(root).as_posix() for path in root.rglob('*') if path.is_file() and 'runtime' not in path.relative_to(root).parts}
    delta.require(source_paths == set(expected), 'restored source tree must contain exactly742 accepted source/evidence files')
    output.mkdir(parents=True, exist_ok=False)
    records = []
    try:
        with run_checks.managed_window():
            for configuration in run_checks.CONFIGURATIONS:
                for suite in run_checks.LEGACY:
                    label = suite[0] + '-' + configuration
                    build_label = suite[0] + '-build-' + configuration
                    run_checks.require_success(run_checks.invoke(run_checks.build_command(dotnet, suite, configuration),
                        build_label, root, output, records, args.timeout), build_label, True)
                    result = output / (label + '.json')
                    run_checks.require_success(run_checks.invoke(run_checks.test_command(dotnet, suite, configuration,
                        root, args.settings.resolve(), result), label, root, output, records, args.timeout), label)
                    delta.require(result.read_bytes() == run_checks.golden_path(root, suite).read_bytes(), 'exact baseline golden ' + label)
    finally:
        run_checks.require_preserved(root, expected)
    delta.require(len(records) == 24, 'exact24 finite baseline build/test invocations')
    (output / 'baseline.json').write_text(json.dumps(dict(schemaVersion=1, baseCommit=delta.BASE,
        exactBaselineFiles=742, checks=24, suites=[suite[0] for suite in run_checks.LEGACY],
        configurations=list(run_checks.CONFIGURATIONS), goldenFixturesUnchanged=True,
        oldOriginalTestBytesUnchanged=True, noHistoricalComponentMatrix=True), indent=2) + '\n')
    print('PASS: 24 exact-baseline invocations; only original33/34/37/40/43/46; exact golden JSON and complete raw streams retained')


if __name__ == '__main__':
    main()
