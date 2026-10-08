#!/usr/bin/env python3
"""Small stdlib-only public-layout test. No builds, game, network or real saves."""
import hashlib
import json
import pathlib
import shutil
import subprocess
import sys
import tempfile

ROOT = pathlib.Path(__file__).resolve().parents[2]
MANIFEST = pathlib.Path('docs/TaskJournalDetails/PUBLIC_FILES.json')
checks = []


def check(value, name):
    if not value:
        raise AssertionError(name)
    checks.append(name)


def run(root, *extra):
    result = subprocess.run([sys.executable, str(root / 'tools/task_journal_details/verify_delta.py'),
                             '--root', str(root), *map(str, extra)], capture_output=True, text=True)
    return result, json.loads(result.stdout if result.returncode == 0 else result.stderr)


with tempfile.TemporaryDirectory(prefix='journal-public-layout-') as temporary:
    clean = pathlib.Path(temporary) / 'checkout'
    manifest = json.loads((ROOT / MANIFEST).read_text())
    paths = [entry['path'] for entry in manifest['files']]
    for name in [*paths, str(MANIFEST)]:
        destination = clean / name
        destination.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(ROOT / name, destination)
    check(not (clean / 'TASK_JOURNAL_DETAILS_BASE_MANIFEST.json').exists(), 'clean published layout has no private baseline')
    result, report = run(clean)
    check(result.returncode == 0 and report['publicFiles'] == len(paths), 'public-only canonical LF verification passes')
    check(not report['baselineConservation']['performed'] and not report['writesPerformed'], 'public mode makes no baseline claim and writes nothing')
    result, _ = run(clean, '--raw')
    check(result.returncode == 0, 'exact raw release bytes pass')
    # Neither a coincidental root file nor unrelated generated metadata changes
    # public scope. It must not be auto-loaded or silently used as evidence.
    (clean / 'TASK_JOURNAL_DETAILS_BASE_MANIFEST.json').write_text('invalid private baseline')
    unrelated = clean / 'unrelated-generated.cs.uid'
    unrelated.write_text('unrelated resource identifier')
    result, report = run(clean)
    check(result.returncode == 0 and not report['baselineConservation']['performed'], 'private-name file and unrelated generated UID are ignored')
    target = clean / 'client/Business/TaskJournalModel.cs'
    original = target.read_bytes()
    target.write_bytes(original + b'\n// unexpected edit\n')
    result, report = run(clean)
    check(result.returncode != 0 and 'TaskJournalModel.cs' in report['error'], 'modified public file rejected')
    target.unlink()
    result, report = run(clean)
    check(result.returncode != 0 and 'TaskJournalModel.cs' in report['error'], 'missing public file rejected')
    target.write_bytes(original)
    result, report = run(clean, '--baseline', clean / 'missing-baseline.json')
    check(result.returncode != 0, 'explicit missing baseline fails instead of skipping')
    baseline = {name: hashlib.sha256((clean / name).read_bytes()).hexdigest() for name in paths}
    baseline[unrelated.name] = hashlib.sha256(unrelated.read_bytes()).hexdigest()
    for entry in json.loads((clean / 'docs/TaskJournalDetails/MAIN_PREIMAGES.json').read_text())['files']:
        baseline[entry['path']] = entry['sha256']
    baseline_path = pathlib.Path(temporary) / 'explicit-baseline.json'
    baseline_path.write_text(json.dumps({'files': baseline}))
    result, report = run(clean, '--baseline', baseline_path)
    check(result.returncode == 0 and report['baselineConservation']['performed'] and len(report['baselineConservation']['modifiedPaths']) == 10,
          'explicit complete raw baseline checks admitted ten modifications')
    unrelated.write_text('unexpected unrelated change')
    result, report = run(clean, '--baseline', baseline_path)
    check(result.returncode != 0 and 'baseline changes' in report['error'], 'explicit baseline catches unrelated covered change')
    result, report = run(clean)
    check(result.returncode == 0 and not report['baselineConservation']['performed'], 'public scope still does not claim unrelated conservation')
    # Simulate Windows core.autocrlf=true on every ordinary public text path.
    for name in paths:
        file = clean / name
        file.write_bytes(file.read_bytes().replace(b'\n', b'\r\n'))
    result, report = run(clean)
    check(result.returncode == 0 and set(report['crlfNormalizedFiles']) == set(paths), 'simulated autocrlf CRLF public checkout passes canonical text mode')
    result, report = run(clean, '--raw')
    check(result.returncode != 0, 'CRLF checkout fails explicitly requested raw-byte mode')
    target.write_bytes(original + b'\xff')
    result, report = run(clean)
    check(result.returncode != 0, 'malformed non-UTF8 public text rejected')

print(json.dumps(dict(passed=True, assertions=len(checks), checks=checks,
                     scope='Temporary clean flat public layout only; no runtime or build rerun'), indent=2))
