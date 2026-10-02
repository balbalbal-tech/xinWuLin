#!/usr/bin/env python3
"""Combine real client runs; engine errors are a failure, missing phases are not a pass."""
import json, pathlib, re, sys
root = pathlib.Path(sys.argv[1]).resolve()
checks, phases, errors, warnings = [], {}, [], []
tour = (root / 'results-map-tour.json').exists() or (root / 'map-tour.json').exists()
expected_phases = ('map-tour',) if tour else ('exercise', 'verify')
for phase in expected_phases:
    report = root / f'results-{phase}.json'
    if not report.exists():
        errors.append(f'Missing client {phase} report')
        continue
    exit_status = root / f'client-{phase}.exit-code'
    if exit_status.exists() and exit_status.read_text().strip() != '0':
        errors.append(f'Client {phase} process exited with code {exit_status.read_text().strip()}')
    payload = json.loads(report.read_text())
    phases[phase] = payload.get('passed') is True
    checks.extend({'phase': phase, **row} for row in payload['checks'])
    log = root / f'client-{phase}.log'
    for number, line in enumerate(log.read_text(errors='replace').splitlines(), 1):
        if re.search(r'(^|\s)(ERROR:|SCRIPT ERROR:|Unhandled exception|QA_REPORT_WRITE_FAILED)', line):
            errors.append(f'{log.name}:{number}: {line[:700]}')
        elif 'WARNING:' in line:
            warnings.append(f'{log.name}:{number}: {line[:700]}')
for name in ('source-after-check.log', 'binaries-after-check.log', 'maps-after-check.log'):
    path = root / name
    if path.exists():
        failures = [line for line in path.read_text(errors='replace').splitlines() if 'FAILED' in line or 'could not be read' in line]
        errors.extend(f'{name}: {line}' for line in failures)
summary = {
    'suite': 'jianxia2-rendered-map-tour-v1' if tour else 'jianxia2-client-ui-v1',
    'passed': len(phases) == len(expected_phases) and all(phases.values()) and not errors,
    'phases': phases,
    'assertionsPassed': sum(c['Status'] == 'pass' for c in checks),
    'assertionsFailed': sum(c['Status'] == 'fail' for c in checks),
    'notRun': [c for c in checks if c['Status'] == 'not_run'],
    'engineErrors': errors,
    'engineWarnings': warnings,
    'sourceManifest': 'source-before.sha256' if (root / 'source-before.sha256').exists() else None,
    'binaryManifest': 'binaries-before.sha256' if (root / 'binaries-before.sha256').exists() else None,
    'method': 'Real TCP server, real Godot client, synthetic in-engine UI/input events; not manual desktop CUA',
    'persistence': 'Not part of rendered map tour' if tour else 'Server process terminated cleanly and restarted with the same isolated save',
    'checks': checks,
}
if tour:
    report = root / 'map-tour.json'
    if report.exists():
        rendered = json.loads(report.read_text())
        summary['mapTour'] = {key: rendered.get(key) for key in ('expectedMaps', 'visited', 'attempted', 'succeeded', 'failed', 'notRun', 'videoAdapter', 'videoVendor', 'slowestLoads', 'slowestFrames', 'sourceCoverageComplete', 'sourceNullTextureCells', 'sourceWarnings')}
        summary['passed'] = summary['passed'] and rendered.get('passed') is True and rendered.get('succeeded') == 29
        missing_images = [row.get('Screenshot') for row in rendered.get('maps', []) if row.get('Status') == 'pass' and not (root / row.get('Screenshot', '')).is_file()]
        if missing_images:
            errors.append('Missing map viewport screenshots: ' + ', '.join(missing_images))
            summary['passed'] = False
    else:
        errors.append('Missing rendered map-tour report')
        summary['passed'] = False
(root / 'summary.json').write_text(json.dumps(summary, ensure_ascii=False, indent=2))
print(f"QA_AGGREGATE {'PASS' if summary['passed'] else 'FAIL'}: {summary['assertionsPassed']} passed, "
      f"{summary['assertionsFailed']} failed, {len(errors)} engine/report errors")
for error in errors[:10]:
    print(error)
sys.exit(0 if summary['passed'] else 1)
