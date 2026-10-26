"""Offline-only verification/repack of the seven explicitly locked packages.

Never downloads, resolves dependencies, imports package code, or executes a build
backend. The tpk_ar sdist's eight Python sources are copied byte-for-byte into a
deterministic pure-Python wheel because upstream provides no wheel for 0.2.4.
"""
import argparse
import base64
import csv
import hashlib
import io
import json
from pathlib import Path, PurePosixPath
import os
import tarfile
import zipfile

from bounded_unityfs import safe_open
from run_guarded import open_directory

ROOT = Path(__file__).absolute().parent
TPK_NAMES = {'__init__.py', 'blob.py', 'enums.py', 'file.py', 'string.py',
             'unity.py', 'unityversion.py', 'utils.py'}
ALLOWLIST = {'attrs', 'brotli', 'fsspec', 'lz4', 'pillow', 'tpk_ar', 'UnityPy'}


def read_verified(path, expected_bytes, expected_hash):
    with safe_open(path) as source:
        if os.fstat(source.fileno()).st_size != expected_bytes or expected_bytes > 16*1024*1024:
            raise ValueError('package size mismatch/budget exceeded: ' + path.name)
        data = source.read(expected_bytes + 1)
    if len(data) != expected_bytes or hashlib.sha256(data).hexdigest() != expected_hash:
        raise ValueError('package SHA256 mismatch: ' + path.name)
    return data


def repack_tpk(data):
    files, dist = {}, 'tpk_ar-0.2.4.dist-info/'
    with tarfile.open(fileobj=io.BytesIO(data), mode='r:gz') as tar:
        for member in tar.getmembers():
            path = PurePosixPath(member.name)
            if path.is_absolute() or '..' in path.parts or not (member.isdir() or member.isfile()):
                raise ValueError('source archive path/link rejected')
            if member.size > 100_000:
                raise ValueError('source archive member budget exceeded')
            if path.parent == PurePosixPath('tpk_ar-0.2.4/tpk_ar') and member.isfile():
                if path.name not in TPK_NAMES or 'tpk_ar/' + path.name in files:
                    raise ValueError('unexpected/duplicate source member')
                files['tpk_ar/' + path.name] = tar.extractfile(member).read()
        if len(files) != 8:
            raise ValueError('expected exactly eight reviewed source files')
        files[dist + 'METADATA'] = tar.extractfile('tpk_ar-0.2.4/PKG-INFO').read()
        files[dist + 'LICENSE'] = tar.extractfile('tpk_ar-0.2.4/LICENSE').read()
    files[dist + 'WHEEL'] = b'Wheel-Version: 1.0\nGenerator: project-static-repack\nRoot-Is-Purelib: true\nTag: py3-none-any\n'
    records = io.StringIO()
    writer = csv.writer(records, lineterminator='\n')
    for name, payload in sorted(files.items()):
        digest = base64.urlsafe_b64encode(hashlib.sha256(payload).digest()).rstrip(b'=').decode()
        writer.writerow([name, 'sha256=' + digest, len(payload)])
    writer.writerow([dist + 'RECORD', '', ''])
    files[dist + 'RECORD'] = records.getvalue().encode()
    target = io.BytesIO()
    with zipfile.ZipFile(target, 'w', compression=zipfile.ZIP_DEFLATED) as z:
        for name, payload in sorted(files.items()):
            z.writestr(zipfile.ZipInfo(name, date_time=(2026, 1, 1, 0, 0, 0)), payload)
    return target.getvalue()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--wheelhouse', type=Path, required=True, help='existing directory of explicitly acquired official packages')
    args = parser.parse_args()
    provenance = json.loads((ROOT / 'dependency-provenance.json').read_text())
    if len(provenance) != 7 or {p['name'] for p in provenance} != ALLOWLIST:
        raise ValueError('dependency allowlist does not match seven-package read-only profile')
    lock = (ROOT / 'requirements.lock').read_text()
    outfd = open_directory(args.wheelhouse)
    try:
        for package in provenance:
            line = f"{package['name']}=={package['version']} --hash=sha256:{package['sha256']}"
            if line not in lock.splitlines():
                raise ValueError('provenance/lock disagreement')
            path = args.wheelhouse / package['filename']
            if package['name'] == 'tpk_ar':
                source = read_verified(args.wheelhouse / package['source_sdist_filename'],
                    package['source_sdist_bytes'], package['source_sdist_sha256'])
                wheel = repack_tpk(source)
                if len(wheel) != package['bytes'] or hashlib.sha256(wheel).hexdigest() != package['sha256']:
                    raise ValueError('deterministic tpk_ar wheel differs from reviewed lock')
                if not path.exists():
                    fd = os.open(package['filename'], os.O_WRONLY | os.O_CREAT | os.O_EXCL | os.O_NOFOLLOW,
                                 0o600, dir_fd=outfd)
                    with os.fdopen(fd, 'wb') as output:
                        output.write(wheel)
            read_verified(path, package['bytes'], package['sha256'])
    finally:
        os.close(outfd)
    print(json.dumps({'verified_packages': 7, 'downloads': 0, 'build_hooks_executed': False,
                      'dependency_auto_install': False, 'tpk_ar_repack_hash_matches': True}))


if __name__ == '__main__':
    main()
