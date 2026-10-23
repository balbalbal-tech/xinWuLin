"""Create an exact GS level-script source index. No downloads or cast admission."""
import argparse
import hashlib
import json
import os
import tempfile
from pathlib import Path


def hex_digest(value, size):
    return isinstance(value, str) and len(value) == size and all(c in '0123456789abcdef' for c in value)


def generate(catalog, tree_bytes, pin):
    if (hashlib.sha256(tree_bytes).hexdigest() != pin['snapshotSha256'] or
            catalog['source']['commit'] != pin['commit'] or catalog['source']['repository'] != pin['repository']):
        raise ValueError('script tree/source identity mismatch')
    tree = json.loads(tree_bytes)
    if tree['truncated'] is not False or tree['sha'] != pin['treeGitBlob']:
        raise ValueError('incomplete or unexpected script tree')
    if not hex_digest(tree['sha'], 40):
        raise ValueError('invalid tree identity')
    by_path = {}
    for entry in tree['tree']:
        path = entry['path']
        if not path or path.startswith('/') or '\\' in path or any(p in ('', '.', '..') for p in path.split('/')):
            raise ValueError('unsafe tree path')
        if path in by_path:
            raise ValueError('duplicate tree path')
        by_path[path] = entry
        if entry['type'] == 'blob' and (not hex_digest(entry['sha'], 40) or type(entry.get('size')) is not int or entry['size'] < 0):
            raise ValueError('invalid script blob identity')
    scripts, references, seen = {}, [], set()
    for row in catalog['skills']:
        sid = row['sourceSkillId']
        if type(sid) is not int or sid <= 0 or sid in seen:
            raise ValueError('duplicate or invalid skill identity')
        seen.add(sid)
        original = row['cells'][46]
        if not original:
            references.append(dict(sourceSkillId=sid, status='no-level-script', sourcePath=original))
            continue
        # Normalize only the GS path separator, never case, encoding or basename.
        exact = original.replace('\\', '/')
        prefix = '/script/skill/'
        relative = exact[len(prefix):] if exact.startswith(prefix) else None
        entry = by_path.get(relative) if relative is not None else None
        if entry is None or entry['type'] != 'blob':
            references.append(dict(sourceSkillId=sid, status='missing-exact-path', sourcePath=original))
            continue
        path = 'script/skill/' + relative
        scripts.setdefault(path, dict(path=path, gitBlob=entry['sha'], bytes=entry['size'], sourceSkillIds=[]))['sourceSkillIds'].append(sid)
        references.append(dict(sourceSkillId=sid, status='indexed-not-downloaded-not-executed', sourcePath=original,
                               path=path, maxLevel=row['maxLevel']))
    return dict(schemaVersion=1, authority='source-index-only-not-execution-admission',
                source=dict(repository=pin['repository'], commit=pin['commit'], treeGitBlob=pin['treeGitBlob']),
                counts=dict(skills=len(references), indexedReferences=sum(r['status'].startswith('indexed') for r in references),
                            uniqueScripts=len(scripts), missingExactPaths=sum(r['status']=='missing-exact-path' for r in references)),
                scripts=[scripts[p] for p in sorted(scripts)], references=references)


def write_output_atomic(path, data):
    """Publish a complete file without replacing any existing destination."""
    path = Path(path)
    path.parent.mkdir(parents=True, exist_ok=True)
    descriptor, temporary = tempfile.mkstemp(prefix='.skill-index-', suffix='.tmp', dir=path.parent)
    try:
        with os.fdopen(descriptor, 'wb') as stream:
            stream.write(data)
            stream.flush()
            os.fsync(stream.fileno())
        # Same-directory hard-link creation is atomic and fails if the final
        # name exists. Unlike replace/rename, it cannot clobber user data.
        # Filesystems without hard links fail closed; no unsafe fallback.
        os.link(temporary, path)
    finally:
        os.unlink(temporary)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--catalog', type=Path, required=True)
    parser.add_argument('--tree', type=Path, required=True)
    parser.add_argument('--pin', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    index = generate(json.loads(args.catalog.read_bytes()), args.tree.read_bytes(), json.loads(args.pin.read_bytes()))
    write_output_atomic(args.output, (json.dumps(index, ensure_ascii=False, separators=(',', ':'))+'\n').encode('utf-8'))


if __name__ == '__main__':
    main()
