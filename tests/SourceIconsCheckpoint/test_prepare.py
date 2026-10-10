#!/usr/bin/env python3
"""Exercise actual LF/CRLF repository preparation and rejection; never run an SDK."""
from pathlib import Path
import argparse
import hashlib
import json
import shutil
import subprocess
import sys

RELATIVE = Path('tests/SourceIconsCheckpoint')


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--repository-root', required=True, type=Path)
    parser.add_argument('--work-root', required=True, type=Path)
    parser.add_argument('--dotnet', required=True, type=Path)
    parser.add_argument('--godot', required=True, type=Path)
    args = parser.parse_args()
    repository, work = args.repository_root.resolve(), args.work_root.resolve()
    if work.exists() or work.is_relative_to(repository):
        raise RuntimeError('fresh_work_root_outside_repository_required')
    package = repository / RELATIVE
    manifest = json.loads((package / 'PACKAGE_FILE_BINDINGS.json').read_bytes())
    assets = json.loads((package / 'ORIGINAL_ASSET_BINDINGS.json').read_bytes())
    items = manifest['files'] + assets['files']
    paths = {item['path'] for item in items} | {str(RELATIVE / 'PACKAGE_FILE_BINDINGS.json')}
    text_paths = {item['path'] for item in items if item.get('text') is True}
    text_paths.add(str(RELATIVE / 'PACKAGE_FILE_BINDINGS.json'))
    expected = {item['path']: item['sha256'] for item in items}
    work.mkdir(parents=True)
    results = []

    def checkout(name, crlf=False):
        target = work / (name + '-checkout')
        for relative in sorted(paths):
            raw = (repository / relative).read_bytes()
            if crlf and relative in text_paths:
                raw = raw.replace(b'\r\n', b'\n').replace(b'\n', b'\r\n')
            destination = target / relative
            destination.parent.mkdir(parents=True, exist_ok=True)
            destination.write_bytes(raw)
        return target

    def prepare(name, target, success):
        before = {relative: sha(target / relative) for relative in paths}
        stage = work / (name + '-stage')
        command = [sys.executable, str(target / RELATIVE / 'prepare_checkpoint.py'),
                   '--repository-root', str(target), '--work-directory', str(stage),
                   '--dotnet', str(args.dotnet.resolve()), '--godot', str(args.godot.resolve())]
        result = subprocess.run(command, capture_output=True, text=True, timeout=90)
        (work / (name + '-prepare.log')).write_text(result.stdout + result.stderr)
        if (result.returncode == 0) != success:
            raise RuntimeError(name + ':unexpected_prepare_exit:' + str(result.returncode))
        if {relative: sha(target / relative) for relative in paths} != before:
            raise RuntimeError(name + ':checkout_was_modified')
        entry = {'case': name, 'passed': True, 'prepareExitCode': result.returncode, 'checkoutUnchanged': True}
        if success:
            stage_count = 0
            prefix = str(RELATIVE / 'templates') + '/'
            for relative, wanted in expected.items():
                if relative.startswith(prefix):
                    suffix = relative[len(prefix):]
                    staged = stage / ('tree/' + suffix if suffix.startswith('client/') else suffix)
                elif relative.startswith('client/'):
                    staged = stage / 'tree' / relative
                else:
                    continue
                if sha(staged) != wanted:
                    raise RuntimeError(name + ':noncanonical_stage:' + relative)
                stage_count += 1
            provenance = json.loads((stage / 'PREPARATION_PROVENANCE.json').read_bytes())
            normalized = [x['path'] for x in provenance['normalization'] if x['mode'] == 'crlf-to-lf']
            if name == 'crlf' and set(normalized) != text_paths - {str(RELATIVE / 'PACKAGE_FILE_BINDINGS.json')}:
                raise RuntimeError('all_declared_text_inputs_must_exercise_crlf_normalization')
            if name == 'lf' and normalized:
                raise RuntimeError('canonical_lf_inputs_unexpectedly_normalized')
            entry.update(canonicalStageFiles=stage_count, normalizedTextFiles=len(normalized),
                         sourceBindingsSha256=sha(stage / 'SOURCE_BINDINGS.json'),
                         runnerSha256=sha(stage / 'run_source_icons_checks.py'))
        elif stage.exists() or 'input_hash_mismatch:' not in result.stderr:
            raise RuntimeError(name + ':expected_hash_rejection_before_stage_creation')
        results.append(entry)

    prepare('lf', checkout('lf'), True)
    prepare('crlf', checkout('crlf', True), True)
    tampered = checkout('changed-text', True)
    source = tampered / 'client/UI/SourceIcons.cs'
    source.write_bytes(source.read_bytes() + b'// Non-newline content change must be rejected.\r\n')
    prepare('changed-text', tampered, False)
    tampered = checkout('changed-binary', True)
    png = tampered / 'client/assets/ui/source/UI_Item_1_48766e6738.png'
    raw = png.read_bytes()
    if b'\r\n' not in raw:
        raise RuntimeError('original_png_signature_missing_crlf')
    png.write_bytes(raw.replace(b'\r\n', b'\n'))
    prepare('changed-binary', tampered, False)
    summary = {'passed': True, 'sdkExecuted': False, 'runtimePassInherited': False,
               'realOriginalAssetsUsed': True, 'cases': results}
    (work / 'PREPARE_TEST_RESULT.json').write_text(json.dumps(summary, indent=2) + '\n')
    print(json.dumps(summary))


if __name__ == '__main__':
    main()
