#!/usr/bin/env python3
"""Audit only the pinned Business startup resources. --repair requires stopped services.
Never downloads, changes Git configuration, rewrites unknown content or touches saves.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path
import subprocess
import tempfile

MANIFEST_SHA256 = '20ce5817fe346ec2bd1a428431270082ba3844c149f959329925e8c3199763a0'
COMMIT = 'b3466ff7f2391090282941f6425a145720cccfc4'


def sha(data):
    return hashlib.sha256(data).hexdigest()


def safe_path(root, relative):
    rel = Path(relative)
    if rel.is_absolute() or '..' in rel.parts:
        raise ValueError('unsafe relative path')
    p = root
    for part in rel.parts:
        p = p / part
        if p.is_symlink() or (hasattr(p, 'is_junction') and p.is_junction()):
            raise ValueError('symlink/junction not supported: ' + relative)
    return p


def load_manifest():
    raw = Path(__file__).with_name('business_resource_bytes.json').read_bytes()
    if sha(raw) != MANIFEST_SHA256:
        raise ValueError('Pinned manifest bytes changed; use the matching published tool and manifest')
    manifest = json.loads(raw)
    if manifest['commit'] != COMMIT:
        raise ValueError('wrong manifest commit')
    return manifest


def audit(root, manifest):
    rows, plan = [], []
    for spec in manifest['files']:
        row = {'path': spec['path'], 'expectedSha256': spec['sha256']}
        try:
            path = safe_path(root, spec['path'])
            data = path.read_bytes()
            digest = sha(data)
            row.update(bytes=len(data), sha256=digest)
            if digest == spec['sha256'] and len(data) == spec['bytes']:
                row['status'] = 'original'
            elif digest in spec['knownLineEndingVariants'] and len(data) == spec['knownLineEndingVariants'][digest]['bytes']:
                row['status'] = 'known-line-ending-variant'
                plan.append((spec, data))
            else:
                row['status'] = 'unknown-refused'
        except (OSError, ValueError) as exc:
            row.update(status='unreadable-refused', error=str(exc))
        rows.append(row)
    return rows, plan


def git_original(root, spec):
    # Byte output only. No checkout, filters, shell, network or mutable working-tree manifest.
    env = {k: v for k, v in os.environ.items() if not k.startswith('GIT_')}
    env.update(GIT_CONFIG_NOSYSTEM='1', GIT_CONFIG_GLOBAL=os.devnull, GIT_TERMINAL_PROMPT='0')
    try:
        result = subprocess.run(['git', '--no-pager', 'show', COMMIT + ':' + spec['path']],
                                cwd=root, env=env, stdout=subprocess.PIPE, stderr=subprocess.PIPE,
                                timeout=30)
    except subprocess.TimeoutExpired as exc:
        raise ValueError('Git object read timed out after 30 seconds; no resource replacement started: ' + spec['path']) from exc
    except FileNotFoundError as exc:
        raise ValueError('Git executable not found; use the existing Git installation on PATH, then retry') from exc
    if result.returncode:
        raise ValueError('Pinned Git object unavailable: ' + spec['path'] + '; obtain the matching repository history normally, then retry')
    data = result.stdout
    blob = hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest()
    if len(data) != spec['bytes'] or sha(data) != spec['sha256'] or blob != spec['gitBlob']:
        raise ValueError('Pinned Git object identity mismatch: ' + spec['path'])
    return data


def journal_write(folder, journal):
    tmp = folder / 'journal.tmp'
    with tmp.open('w', encoding='utf-8', newline='\n') as f:
        json.dump(journal, f, indent=2)
        f.write('\n')
        f.flush()
        os.fsync(f.fileno())
    os.replace(tmp, folder / 'journal.json')


def repair(root, manifest, rows, plan, original_reader=git_original):
    if any(row['status'].endswith('refused') for row in rows):
        raise ValueError('Unknown/missing files exist; no resources changed. Review audit first.')
    if not plan:
        return None
    prepared = []
    # Fetch and verify ALL originals before creating backups or replacing any resource.
    for spec, before in plan:
        original = original_reader(root, spec)
        if len(original) != spec['bytes'] or sha(original) != spec['sha256']:
            raise ValueError('Original verification failed')
        lf = original.replace(b'\r\n', b'\n')
        if before not in (lf, lf.replace(b'\n', b'\r\n')):
            raise ValueError('Not an exact permitted whole-file line-ending variant')
        if safe_path(root, spec['path']).read_bytes() != before:
            raise ValueError('File changed after audit; rerun audit')
        prepared.append((spec, before, original))
    runtime = safe_path(root, 'runtime')
    runtime.mkdir(exist_ok=True)
    folder = Path(tempfile.mkdtemp(prefix='business-resource-backup-', dir=runtime))
    journal = {'commit': COMMIT, 'state': 'backing-up', 'files': [
        {'path': spec['path'], 'beforeSha256': sha(before), 'originalSha256': sha(original),
         'backup': 'before/' + spec['path'], 'state': 'pending'} for spec, before, original in prepared]}
    print('Backup/recovery journal:', folder, flush=True)
    try:
        journal_write(folder, journal)
        for i, (spec, before, original) in enumerate(prepared):
            backup = folder / journal['files'][i]['backup']
            backup.parent.mkdir(parents=True, exist_ok=True)
            with backup.open('xb') as f:
                f.write(before)
                f.flush()
                os.fsync(f.fileno())
            if backup.read_bytes() != before:
                raise OSError('backup verification failed')
            journal['files'][i]['state'] = 'backed-up'
        journal['state'] = 'backups-verified'
        journal_write(folder, journal)
        # Each replace is atomic, but the batch is NOT a single transaction.
        for i, (spec, before, original) in enumerate(prepared):
            target = safe_path(root, spec['path'])
            if target.read_bytes() != before:
                raise ValueError('File changed before replacement: ' + spec['path'])
            staged = folder / ('restored-' + str(i) + '.tmp')
            with staged.open('xb') as f:
                f.write(original)
                f.flush()
                os.fsync(f.fileno())
            if sha(staged.read_bytes()) != spec['sha256']:
                raise OSError('staged verification failed')
            journal['files'][i]['state'] = 'replacing'
            journal_write(folder, journal)
            os.replace(staged, target)
            if sha(target.read_bytes()) != spec['sha256']:
                raise OSError('post-write verification failed')
            journal['files'][i]['state'] = 'restored'
            journal_write(folder, journal)
        journal['state'] = 'complete'
        journal_write(folder, journal)
    except Exception as exc:
        journal.update(state='failed-review-required', error=str(exc))
        try:
            journal_write(folder, journal)
        except OSError:
            pass
        raise RuntimeError('Repair stopped; preserve backups and inspect current hashes/journal at ' + str(folder) + '. Do not delete saves or blindly restore the batch.') from exc
    return folder


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=Path, default=Path(__file__).resolve().parents[2])
    parser.add_argument('--repair', action='store_true', help='after stopping all clients/servers: back up then repair only exact known newline variants')
    args = parser.parse_args()
    root = args.root.absolute()
    # Reject root aliases through links, including parent components.
    for p in (root, *root.parents):
        if p.is_symlink() or (hasattr(p, 'is_junction') and p.is_junction()):
            parser.error('root must not traverse symlinks/junctions')
    try:
        manifest = load_manifest()
        rows, plan = audit(root, manifest)
        print(json.dumps({'commit': COMMIT, 'files': rows}, indent=2))
        refused = any(r['status'].endswith('refused') for r in rows)
        if args.repair:
            folder = repair(root, manifest, rows, plan)
            print('Repair complete:', folder if folder else 'all files already original')
            return 0
        print('Audit only; no files changed. Known newline variants:', len(plan))
        return 2 if refused else (1 if plan else 0)
    except (OSError, ValueError, RuntimeError) as exc:
        print('STOP:', str(exc))
        return 2


if __name__ == '__main__':
    raise SystemExit(main())
