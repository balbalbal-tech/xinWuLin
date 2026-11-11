#!/usr/bin/env python3
"""Read-only repository/excerpt provenance gate. Never compiles or launches .NET."""
from pathlib import Path, PurePosixPath
import argparse, hashlib, json, stat

def require(value, reason):
    if not value:
        raise ValueError(reason)

def relative(value):
    require(isinstance(value, str) and value and '\\' not in value and ':' not in value and '\0' not in value and '\n' not in value and '\r' not in value, 'unsafe_relative_path')
    p = PurePosixPath(value)
    require(not p.is_absolute() and '..' not in p.parts and '.' not in p.parts and p.as_posix() == value, 'unsafe_relative_path')
    return p

def read_from(root, value):
    root = Path(root).resolve()
    path = root.joinpath(*relative(value).parts)
    require(path.resolve().is_relative_to(root), 'source_path_escape')
    require(stat.S_ISREG(path.lstat().st_mode), 'regular_source_required')
    return path.read_bytes()

def digest(value):
    return hashlib.sha256(value).hexdigest()

def verify(read_repo, read_tests):
    lock = json.loads(read_tests('source-lock.json'))
    provenance = json.loads(read_tests('excerpt-lock.json'))
    require(provenance['format'] == 1, 'provenance_version')
    count = 0
    def checked(read, row):
        nonlocal count
        name = str(relative(row['path']))
        data = read(name)
        require(len(data) == row['bytes'] and digest(data) == row['sha256'], 'source_mismatch:' + name)
        if 'git_blob_sha1' in row:
            require(hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest() == row['git_blob_sha1'], 'git_blob_mismatch:' + name)
        count += 1
        return data
    def unique(rows):
        names = [str(relative(r['path'])) for r in rows]
        require(len(names) == len(set(names)), 'duplicate_source')
    for key, expected in [('production', 6), ('tests', 10)]:
        require(len(lock[key]) == expected, 'exact_compiler_sources')
        unique(lock[key])
        for row in lock[key]:
            checked(read_repo if key == 'production' else read_tests, row)
    require(len(provenance['source_files']) == 5 and len(provenance['spans']) == 13, 'exact_excerpt_sources')
    unique(provenance['source_files'])
    sources = {r['path']: checked(read_repo, r).decode('utf-8') for r in provenance['source_files']}
    for span in provenance['spans']:
        origin, target = str(relative(span['origin'])), str(relative(span['target']))
        require(origin in sources and target in {'MainExcerpts.cs', 'ViewExcerpts.cs'}, 'excerpt_path')
        start, end = span['start'], span['end']
        require(type(start) is int and type(end) is int and 0 <= start < end <= len(sources[origin]), 'excerpt_bounds')
        text = sources[origin][start:end]
        require(digest(text.encode()) == span['text_sha256'] and text in read_tests(target).decode('utf-8'), 'excerpt_mismatch')
        count += 1
    unique(provenance['entry_files'])
    require({r['path'] for r in provenance['entry_files']} == {'prepare.py', 'InventoryNavigationDriver.runtimeconfig.json', 'source-lock.json', 'check_sources.py'}, 'exact_entry_files')
    for row in provenance['entry_files']:
        checked(read_tests, row)
    require(digest(read_tests('base14-golden.json')) == lock['golden_sha256'], 'golden_baseline')
    return dict(status='SOURCE_CHECK_PASS',checked_files_and_spans=count,production_sources=6,excerpt_sources=5,excerpts=13,test_sources=10,SDK_started=False)

def main(argv=None):
    parser = argparse.ArgumentParser()
    parser.add_argument('--repo-root', required=True)
    parser.add_argument('--tests-root', default=str(Path(__file__).resolve().parent))
    args = parser.parse_args(argv)
    result = verify(lambda name: read_from(args.repo_root, name), lambda name: read_from(args.tests_root, name))
    print(json.dumps(result))
    return result

if __name__ == '__main__':
    main()
