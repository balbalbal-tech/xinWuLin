#!/usr/bin/env python3
"""Verify source binding/baseline ordering; does not itself run a managed or engine test."""
import argparse
import hashlib
import json
from pathlib import Path


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def require(condition, message):
    if not condition:
        raise SystemExit(message)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--source', type=Path, default=Path(__file__).resolve().parents[2])
    parser.add_argument('--core-results', type=Path, help='Fresh core result directory from the documented managed runs')
    parser.add_argument('--keepalive-summary', type=Path)
    parser.add_argument('--engine-report', type=Path)
    args = parser.parse_args()
    source = args.source.resolve()
    evidence = json.loads((source / 'docs/mobile-bootstrap-godot/evidence/independent-review.json').read_text())
    baseline = source / 'tests/MobileBootstrapHost/expected-tests.json'
    require(sha(baseline) == evidence['baseline']['expectedTestsSha256'], 'original37+21 expectation bytes changed')
    expected = json.loads(baseline.read_text())
    require(len(expected['host']) == 37 and len(expected['client']) == 21, 'original baseline counts changed')
    for kind, name in [('host', 'Program.cs'), ('client', 'ClientOnlyTests.cs')]:
        text = (source / 'tests/MobileBootstrapHost' / name).read_text()
        locations = [text.find('"' + label + '"') for label in expected[kind]]
        require(all(i >= 0 for i in locations) and locations == sorted(locations), kind + ' baseline label/order changed')
    files = {}
    for group in evidence['sourceBindings'].values():
        for item in group['files']:
            relative = Path(item['path'])
            require(not relative.is_absolute() and '..' not in relative.parts, 'invalid evidence source path')
            require(sha(source / relative) == item['sha256'], 'reviewed source changed: ' + item['path'])
            files[item['path']] = item['sha256']
    build = evidence['clientBuild']
    recipe = build['sourceSetRecipe']
    inputs = sorted(({'path': path.relative_to(source).as_posix(), 'sha256': sha(path)}
                     for root in recipe['roots'] for path in (source / root).rglob('*')
                     if path.is_file() and path.suffix in recipe['suffixes']
                     and not any(part in recipe['excludePathComponents'] for part in path.relative_to(source).parts)),
                    key=lambda row: row['path'])
    encoded = json.dumps(inputs, sort_keys=True, separators=(',', ':')).encode('utf-8')
    require(len(inputs) == build['sourceInputCount'], 'final client source input count changed')
    require(hashlib.sha256(encoded).hexdigest() == build['sourceSetSha256'], 'final client build source set changed')
    require(evidence['engine']['sourceSetSha256'] == build['sourceSetSha256'], 'build and engine source checkpoints differ')
    require(build['status'] == 'PASS' and {row['configuration'] for row in build['configurations']} == {'Debug', 'Release'}, 'final client build incomplete')
    require(all(row['exitCode'] == row['warnings'] == row['errors'] == 0 for row in build['configurations']), 'client build failed or has diagnostics')
    for suite in evidence['managedSuites']:
        if suite.get('supplementaryDerivedRun'):
            recipe = suite['derivation']
            text = (source / recipe['base']).read_text()
            require(text.count(recipe['replaceExactlyOnce']) == 1, 'supplementary Host derivation no longer unique')
            derived = text.replace(recipe['replaceExactlyOnce'], recipe['with'], 1).encode('utf-8')
            require(hashlib.sha256(derived).hexdigest() == recipe['derivedProgramSha256'], 'supplementary Host derivation differs from executed test')
    if args.core_results:
        for configuration in ['debug', 'release']:
            for kind, relative in [('host', f'host37-{configuration}/RESULT.json'), ('client', f'client21-{configuration}.log')]:
                actual = json.loads((args.core_results / relative).read_text())
                require(actual.get('status') == 'PASS' and actual.get('tests') == len(expected[kind]) and actual.get('passed') == expected[kind],
                        f'{kind} {configuration} baseline result mismatch')
            for suite in ['presentation', 'godot-control', 'cli']:
                actual = json.loads((args.core_results / f'{suite}-{configuration}.log').read_text())
                reviewed = next(row for row in evidence['managedSuites'] if row['suite'] == suite and row['configuration'].lower() == configuration)
                require(actual.get('status') == 'PASS' and actual.get('passed') == reviewed['passed'] and actual.get('tests') == reviewed['tests'],
                        f'{suite} {configuration} result mismatch')
            audience = json.loads((args.core_results / f'godot-audience37-{configuration}/RESULT.json').read_text())
            require(audience.get('status') == 'PASS' and audience.get('tests') == 37 and audience.get('passed') == expected['host'], 'supplementary audience Host result mismatch')
            codec = json.loads((args.core_results / f'world-codec-{configuration}.log').read_text())
            reviewed = next(row for row in evidence['managedSuites'] if row['suite'] == 'world-codec' and row['configuration'].lower() == configuration)
            require(codec.get('passed') and codec.get('fixtures') == reviewed['fixtures'] and codec.get('assertions') == reviewed['assertions'], 'world codec result mismatch')
    if args.keepalive_summary:
        summary = json.loads(args.keepalive_summary.read_text())
        require(summary['status'] == 'PASS' and len(summary['results']) == 2, 'keepalive summary not complete')
        for row in summary['results']:
            report = row['report']
            reviewed = next(item for item in evidence['managedSuites'] if item['suite'] == 'keepalive' and item['configuration'] == row['configuration'])
            require(report['passed'] and report['checks'] == reviewed['tests'] and report['labels'] == reviewed['passed'], 'old keepalive expectations changed')
    if args.engine_report:
        actual = json.loads(args.engine_report.read_text())
        reviewed = evidence['engine']
        require(actual.get('status') == 'PASS' and actual.get('passed') == reviewed['passed'] and actual.get('tests') == reviewed['tests'], 'engine gate labels differ')
        require(actual.get('realBusinessMain') and actual.get('productionHostConnection') and actual.get('hostSamplingChecked') and actual.get('explicit83Checked'), 'engine report lacks actual Host/BusinessMain/sample/83 gates')
        require(not actual.get('visualAcceptance'), 'automated engine report cannot assert human visual acceptance')
        world = [row['Opcode'] for row in actual['trace'] if row['Opcode'] < 1000]
        require(world == [44, 44, 44, 45, 42, 82, 82, 83], 'engine world trace differs from cancellation/entry/retirement contract')
        ready = [row for row in actual['trace'] if row['Direction'] == 'client_to_host' and row['Opcode'] == 45]
        require(len(ready) == 1 and ready[0]['PayloadBytes'] == 0, 'engine must send exactly one empty45')
    print(json.dumps({'status': 'PASS', 'kind': 'SOURCE_AND_SUPPLIED_REPORT_VERIFICATION_ONLY',
                      'reviewedFiles': len(files), 'clientSourceInputs': len(inputs),
                      'clientSourceSetSha256': build['sourceSetSha256'], 'baselineHost': 37, 'baselineClient': 21,
                      'ranSdk': False, 'ranEngine': False, 'visualAcceptance': False}, indent=2))


if __name__ == '__main__':
    main()
