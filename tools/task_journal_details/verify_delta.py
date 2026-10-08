#!/usr/bin/env python3
"""Verify the explicitly listed public journal patch, not the entire repository.

Default: canonical UTF-8 text bytes, normalizing only CRLF to LF in memory.
--raw: exact working-tree/artifact bytes. Original hash-pinned GS inputs are not
in this text manifest; generate_source.py checks those separately as raw bytes.
Baseline conservation is checked only with an explicit --baseline argument.
"""
import argparse
import hashlib
import json
import pathlib
import sys

MANIFEST = 'docs/TaskJournalDetails/PUBLIC_FILES.json'


def path_in(root, name):
    if not isinstance(name, str) or not name or '\\' in name:
        raise ValueError('invalid relative path')
    relative = pathlib.PurePosixPath(name)
    if relative.is_absolute() or any(part in ('.', '..') for part in name.split('/')):
        raise ValueError('unsafe relative path: ' + name)
    result = root / relative
    if not result.resolve().is_relative_to(root.resolve()):
        raise ValueError('path escapes selected root: ' + name)
    return result


def sha256(raw):
    return hashlib.sha256(raw).hexdigest()


def verify(root, raw_mode=False, baseline_path=None):
    manifest = json.loads((root / MANIFEST).read_text(encoding='utf-8'))
    if manifest.get('schema') != 'task-journal-public-files-v1' or manifest.get('hashMode') != 'canonical-utf8-lf':
        raise ValueError('unsupported public manifest')
    entries = manifest.get('files')
    if not isinstance(entries, list) or not entries or len(entries) > 100:
        raise ValueError('invalid public file list')
    names = [entry['path'] for entry in entries]
    if len(set(names)) != len(names) or MANIFEST in names:
        raise ValueError('duplicate/self-referential public manifest path')
    normalized = []
    for entry in entries:
        name = entry['path']
        raw = path_in(root, name).read_bytes()
        canonical = raw if raw_mode else raw.decode('utf-8').replace('\r\n', '\n').encode('utf-8')
        if canonical != raw:
            normalized.append(name)
        if len(canonical) != entry['bytes'] or sha256(canonical) != entry['sha256']:
            raise ValueError('public file hash mismatch: ' + name)
        blob = hashlib.sha1(b'blob ' + str(len(canonical)).encode('ascii') + b'\0' + canonical).hexdigest()
        if blob != entry['gitBlobSha1']:
            raise ValueError('public file Git blob mismatch: ' + name)
    result = dict(passed=True, scope='Only files explicitly listed in ' + MANIFEST,
                  publicFiles=len(entries), hashMode='raw-worktree-bytes' if raw_mode else 'canonical-utf8-lf',
                  crlfNormalizedFiles=normalized, writesPerformed=False,
                  manifestAuthenticity='This manifest is not a signature; verify its trusted Git/release identity separately.',
                  originalGsInputs='Not normalized or covered here; run generate_source.py --check in the full source checkout.',
                  baselineConservation=dict(performed=False, reason='No explicit --baseline was supplied; unrelated files and whole-repository conservation are not checked.'))
    if baseline_path is not None:
        # A separately supplied raw local baseline can cover more than the
        # public patch. Never discover or require a private root manifest.
        baseline = json.loads(baseline_path.read_text(encoding='utf-8'))['files']
        preimages = json.loads((root / 'docs/TaskJournalDetails/MAIN_PREIMAGES.json').read_text(encoding='utf-8'))['files']
        expected = {entry['path']: entry['sha256'] for entry in preimages}
        if not isinstance(baseline, dict) or any(baseline.get(name) != before for name, before in expected.items()):
            raise ValueError('explicit baseline does not contain exact admitted preimages')
        changed = []
        for name, before in baseline.items():
            if sha256(path_in(root, name).read_bytes()) != before:
                changed.append(name)
        if set(changed) != set(expected):
            raise ValueError('explicit baseline changes differ from admitted modified paths: ' + ', '.join(sorted(changed)))
        result['baselineConservation'] = dict(performed=True, hashMode='raw-worktree-bytes',
            scope='Only paths present in the explicitly supplied baseline; no claim about unlisted paths.',
            suppliedPaths=len(baseline), modifiedPaths=sorted(changed), unchangedPaths=len(baseline)-len(changed))
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=pathlib.Path, default=pathlib.Path(__file__).resolve().parents[2])
    parser.add_argument('--raw', action='store_true', help='Require exact artifact bytes, without CRLF normalization.')
    parser.add_argument('--baseline', type=pathlib.Path, help='Optional explicit raw local baseline; never inferred from the checkout.')
    args = parser.parse_args()
    try:
        result = verify(args.root.resolve(), args.raw, args.baseline)
    except (OSError, ValueError, KeyError, TypeError, UnicodeError) as error:
        print(json.dumps(dict(passed=False, error=str(error)), ensure_ascii=False), file=sys.stderr)
        return 1
    print(json.dumps(result, ensure_ascii=False, indent=2))
    return 0


if __name__ == '__main__':
    sys.exit(main())
