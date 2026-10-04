#!/usr/bin/env python3
"""Finite serial checks; exact historical stdout/JSON comparison and immutable golden fixtures."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys
import check_shared_delta as delta

ROOT = Path(__file__).resolve().parents[2]
LEGACY = [('PlayerConstructionPrefix', 'player-construction-prefix'),
          ('PlayerConstructionPrefix34', 'player-construction-prefix34'),
          ('PlayerConstructionPrefix37', 'player-construction-prefix37'),
          ('PlayerConstructionPrefix40', 'player-construction-prefix40'),
          ('PlayerConstructionPrefix43', 'player-construction-prefix43')]
NEW = ('PlayerConstructionPrefix46', 'player-construction-prefix46')
CONFIGURATIONS = ('Debug', 'Release')


def sha(raw):
    return hashlib.sha256(raw).hexdigest()

def execute(command, label, root, out, records, role):
    result = subprocess.run([str(s) for s in command], cwd=root, capture_output=True)
    (out / (label + '.stdout.txt')).write_bytes(result.stdout)
    (out / (label + '.stderr.txt')).write_bytes(result.stderr)
    log = (result.stdout + result.stderr).decode('utf-8', errors='replace').replace(str(root), '<' + role + '>')
    (out / (label + '.txt')).write_text(log)
    tail = '\n'.join(log.rstrip().splitlines()[-4:])
    records.append(dict(check=label, exit=result.returncode, tail=tail,
                        stdoutSha256=sha(result.stdout), stderrSha256=sha(result.stderr)))
    (out / 'results.json').write_text(json.dumps(records, indent=2) + '\n')
    print(label + ':\n' + tail, flush=True)
    if result.returncode:
        raise ValueError(label)
    return result

def compare_before(out, before, suites):
    receipt = json.loads((before / 'baseline.json').read_text())
    if receipt.get('baseCommit') != delta.BASE or receipt.get('exactBaselineFiles') != 626 or receipt.get('checks') != 21:
        raise ValueError('completed exact195caab baseline receipt required')
    comparisons = []
    for configuration in CONFIGURATIONS:
        for name, component in suites:
            label = name + '-' + configuration
            row = dict(suite=name, configuration=configuration)
            for extension, field in (('.stdout.txt', 'managedStdout'), ('.stderr.txt', 'managedStderr'), ('.json', 'resultJson')):
                old, current = (before / (label + extension)).read_bytes(), (out / (label + extension)).read_bytes()
                if old != current:
                    raise ValueError(f'exact before/current {field} mismatch: {label}')
                row[field + 'Equal'] = True
                row[field + 'Sha256'] = sha(current)
                if field == 'managedStdout':
                    row['commonExactManagedStdout'] = current.decode('utf-8')
            golden = ROOT / f'docs/gs-foundation/{component}/evidence/original-result.json'
            if (out / (label + '.json')).read_bytes() != golden.read_bytes():
                raise ValueError('historical golden changed ' + label)
            comparisons.append(row)
    (out / 'before-current-comparison.json').write_text(json.dumps(dict(
        schemaVersion=1, baselineCommit=delta.BASE, legacy33SourceUnchanged=True,
        legacy34And37OnlyOneStrictApiAssertionLineChanged=True,
        legacy40OnlyTwoStrictApiLinesChanged=True,
        legacy43OnlyTwoApiLinesAndFirst8StagesAndFirst43RowsBounded=True,
        allOtherLegacyTestLinesByteIdentical=True,
        notClaimingWholeMigratedTestArtifactsUnchanged=True,
        comparisons=comparisons), indent=2) + '\n')

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf', required=True, type=Path)
    p.add_argument('--settings', required=True, type=Path)
    p.add_argument('--output', type=Path, help='fresh directory under this source root/runtime')
    p.add_argument('--before-results', type=Path, help='completed run_before output; required for legacy comparisons')
    p.add_argument('--bootstrap-new-golden', action='store_true', help='Create only the absent new46 golden after Debug succeeds; Release must match')
    mode = p.add_mutually_exclusive_group()
    mode.add_argument('--new-only', action='store_true')
    mode.add_argument('--legacy-only', action='store_true')
    a = p.parse_args()
    dotnet = os.environ.get('DOTNET')
    if not dotnet:
        p.error('DOTNET must identify the approved managed host')
    out = (a.output or ROOT / ('runtime/checks46-new' if a.new_only else 'runtime/checks46-legacy' if a.legacy_only else 'runtime/checks46')).resolve()
    out.relative_to((ROOT / 'runtime').resolve())
    before = (a.before_results or ROOT / 'runtime/before-results46').resolve()
    if not a.new_only and not (before / 'baseline.json').is_file():
        raise ValueError('complete run_before first or supply --before-results; exact stdout comparison is mandatory')
    suites = LEGACY if a.legacy_only else [NEW] if a.new_only else LEGACY + [NEW]
    new_golden = ROOT / f'docs/gs-foundation/{NEW[1]}/evidence/original-result.json'
    if a.bootstrap_new_golden and (a.legacy_only or new_golden.exists()):
        raise ValueError('bootstrap requires an absent new46 golden and cannot use --legacy-only')
    golden_before = {}
    selected_components = {component for _, component in suites}
    for _, component in LEGACY + [NEW]:
        golden = ROOT / f'docs/gs-foundation/{component}/evidence/original-result.json'
        if golden.is_file():
            golden_before[component] = golden.read_bytes()
        elif component in selected_components and (component != NEW[1] or not a.bootstrap_new_golden):
            raise ValueError('missing reviewed golden result for ' + component)
    out.mkdir(parents=True, exist_ok=False)
    records = []
    def run(command, label):
        return execute(command, label, ROOT, out, records, 'candidate')
    if not a.legacy_only:
        for flags in ([], ['--negative']):
            run([sys.executable, '-B', 'tools/gs_player_construction_prefix46/verify_elf.py', '--elf', a.elf.resolve(), *flags],
                'static' + ('-negative' if flags else ''))
        run([sys.executable, '-B', 'tools/gs_player_construction_prefix46/check_shared_delta.py'], 'shared-delta')
    for configuration in CONFIGURATIONS:
        for name, component in suites:
            run([dotnet, 'build', f'tests/GsFoundation.{name}/GsFoundation.{name}.Tests.csproj',
                 '-c', configuration, '-m:1'], name + '-build-' + configuration)
            result_path = out / (name + '-' + configuration + '.json')
            run([dotnet, f'runtime/gs-foundation/{component}/bin/tests/{configuration}/net8.0/GsFoundation.{name}.Tests.dll',
                 a.settings.resolve(), ROOT / 'docs/gs-foundation/momentum-specified/evidence/original-result.json', result_path],
                name + '-' + configuration)
            golden = ROOT / f'docs/gs-foundation/{component}/evidence/original-result.json'
            if a.bootstrap_new_golden and component == NEW[1] and configuration == 'Debug':
                with golden.open('xb') as target:
                    target.write(result_path.read_bytes())
                print('Created absent new46 golden from successful Debug; Release must match', flush=True)
            if result_path.read_bytes() != golden.read_bytes():
                raise ValueError('exact original result mismatch ' + name)
    for component, original in golden_before.items():
        if (ROOT / f'docs/gs-foundation/{component}/evidence/original-result.json').read_bytes() != original:
            raise ValueError('fixture modified during validation ' + component)
    if not a.new_only:
        compare_before(out, before, LEGACY)
    expected = 20 if a.legacy_only else 7 if a.new_only else 27
    if len(records) != expected:
        raise ValueError('finite check count')
    print('PASS:', len(records), 'finite checks; serial Debug/Release; exact golden JSON; historical stdout/result comparison required for every legacy suite')

if __name__ == '__main__':
    main()
