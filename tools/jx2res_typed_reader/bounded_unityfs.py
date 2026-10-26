#!/usr/bin/python3
"""Bounded, read-only UnityFS index; no extraction, code execution or auto-discovery.
Header + block-directory only; object payloads are never read.
ClassID and AssetBundle.m_Container need a version-matched parser later.
Real-bundle validation pending.
"""
import argparse
import hashlib
import json
import lzma
import os
from pathlib import Path, PurePosixPath, PureWindowsPath
import re
import resource
import shutil
import stat
import struct
import sys
import time

MiB = 1 << 20
LIMIT = dict(input_bytes=1024*MiB, info_bytes=8*MiB, block_bytes=32*MiB,
             expansion_bytes=256*MiB, ratio=256, entries=50000,
             string_bytes=4096, lzma_dictionary_bytes=32*MiB)

class Rejected(ValueError):
    pass

def require(ok, reason):
    if not ok:
        raise Rejected(reason)

class Reader:
    def __init__(self, data, endian='>'):
        self.data, self.p, self.endian = data, 0, endian
    def take(self, n):
        require(0 <= n <= len(self.data)-self.p, 'truncated or invalid byte range')
        result = self.data[self.p:self.p+n]
        self.p += n
        return result
    def number(self, fmt):
        return struct.unpack(self.endian+fmt, self.take(struct.calcsize(fmt)))[0]
    def zstring(self, limit=4096):
        end = self.data.find(b'\0', self.p, min(len(self.data), self.p+limit+1))
        require(end >= 0, 'unterminated or oversized string')
        result = self.take(end-self.p).decode('utf-8', errors='strict')
        self.take(1)
        return result
    def align(self, n=4):
        self.take((-self.p) % n)
    def count(self, maximum=LIMIT['entries']):
        n = self.number('i')
        require(0 <= n <= maximum, 'count outside budget')
        return n

def safe_open(path):
    """No symlink at any component; openat avoids ancestor TOCTOU races."""
    p = Path(path)
    require('..' not in p.parts, 'parent path traversal rejected')
    p = Path(os.path.abspath(p))
    fd = os.open('/', os.O_RDONLY | os.O_DIRECTORY)
    try:
        for part in p.parts[1:-1]:
            nxt = os.open(part, os.O_RDONLY | os.O_DIRECTORY | os.O_NOFOLLOW, dir_fd=fd)
            os.close(fd)
            fd = nxt
        f = os.open(p.name, os.O_RDONLY | os.O_NOFOLLOW | os.O_NONBLOCK, dir_fd=fd)
    finally:
        os.close(fd)
    try:
        require(stat.S_ISREG(os.fstat(f).st_mode), 'input must be a regular file')
        return os.fdopen(f, 'rb')
    except BaseException:
        os.close(f)
        raise

def check_internal_name(s):
    # These strings are never used as filesystem destinations, even when safe.
    require(s and not any(ord(c) < 32 for c in s), 'empty/control-character internal name')
    p, w = PurePosixPath(s), PureWindowsPath(s)
    require(not p.is_absolute() and not w.drive and not w.root and '\\' not in s
            and '..' not in p.parts, 'unsafe internal path')

def inflate(data, expected, codec, cap):
    require(0 <= expected <= cap, 'decompressed block exceeds budget')
    require(expected <= max(len(data), 1)*LIMIT['ratio'], 'expansion ratio exceeds budget')
    if codec == 0:
        out = data
    elif codec in (2, 3):
        try:
            import lz4.block
        except ImportError:
            raise Rejected('lz4 unavailable: use /usr/bin/python3; do not install automatically')
        try:
            out = lz4.block.decompress(data, uncompressed_size=expected)
        except lz4.block.LZ4BlockError as e:
            raise Rejected('invalid LZ4 block: '+str(e))
    elif codec == 1:
        require(len(data) >= 5, 'truncated LZMA properties')
        prop, dictionary = struct.unpack('<BI', data[:5])
        require(prop < 225 and 0 < dictionary <= LIMIT['lzma_dictionary_bytes'],
                'LZMA properties/dictionary outside budget')
        a, lc = divmod(prop, 9)
        pb, lp = divmod(a, 5)
        dec = lzma.LZMADecompressor(format=lzma.FORMAT_RAW, filters=[
            dict(id=lzma.FILTER_LZMA1, dict_size=dictionary, lc=lc, lp=lp, pb=pb)])
        try:
            out = dec.decompress(data[5:], max_length=expected+1)
        except lzma.LZMAError as e:
            raise Rejected('invalid LZMA block: '+str(e))
        require(not dec.unused_data, 'trailing LZMA compressed bytes')
        require(dec.eof, 'LZMA missing EOS: truncated or unsupported encoder variant')
    else:
        raise Rejected('unsupported compression codec %d' % codec)
    require(len(out) == expected, 'decompressed size mismatch')
    return out

def at(f, offset, n):
    require(offset >= 0 and 0 <= n <= LIMIT['block_bytes'],
            'read range outside budget')
    f.seek(offset)
    data = f.read(n)
    require(len(data) == n, 'truncated input')
    return data

def header(f, size, report):
    r = Reader(at(f, 0, min(size, 1024)))
    signature = r.zstring(32)
    report['signature'] = signature
    require(signature in ('UnityFS','UnityRaw','UnityWeb','UnityArchive'), 'unknown bundle signature')
    version = r.number('I')
    report.update(bundle_format=version, player_version=r.zstring(128), unity_version=r.zstring(128))
    require(signature == 'UnityFS', 'legacy/archive signature: header only; no body parser')
    require(version in (6,7,8), 'unsupported UnityFS format (supported 6..8)')
    declared, ci, ui, flags = (r.number(x) for x in ('q','I','I','I'))
    report.update(declared_file_bytes=declared, compressed_info_bytes=ci,
                  expanded_info_bytes=ui, archive_flags=flags)
    require(declared == size, 'declared file size does not match input')
    require(0 < ci <= LIMIT['info_bytes'] and 0 < ui <= LIMIT['info_bytes'], 'info size exceeds budget')
    require(flags & 0x40 and not flags & ~0x3ff, 'unsupported/encrypted archive flags')
    uv = re.match(r'^(\d+)\.(\d+)\.(\d+)', report['unity_version'])
    v = tuple(map(int, uv.groups())) if uv else None
    modern = bool(v and ((v[0] == 2020 and v >= (2020,3,34)) or
                         (v[0] == 2021 and v >= (2021,3,2)) or
                         (v[0] == 2022 and v >= (2022,1,1)) or v[0] > 2022))
    require(not flags & 0x200 or modern, 'ambiguous old encryption/padding flag rejected')
    # Known exception: some 2019.4.15+ bundles label aligned headers format 6.
    start = r.p
    if version >= 7 or (v and v[0] == 2019 and v >= (2019,4,15)):
        start += (-start) % 16
    info_at = size-ci if flags & 0x80 else start
    data_at = start if flags & 0x80 else start+ci
    if flags & 0x200:
        data_at += (-data_at) % 16
    data_end = info_at if flags & 0x80 else size
    require(info_at >= start and info_at+ci <= size and data_at <= data_end,
            'info/data locations outside input')
    r = Reader(inflate(at(f, info_at, ci), ui, flags & 63, LIMIT['info_bytes']))
    report['uncompressed_data_hash_header'] = r.take(16).hex()
    blocks, expanded, compressed = [], 0, 0
    for _ in range(r.count()):
        u, c, bflags = (r.number(x) for x in ('I','I','H'))
        require(c > 0 and u > 0 and bflags & 63 in (0,1,2,3) and not bflags & ~0x7f,
                'invalid/unsupported block flags or zero size')
        blocks.append(dict(expanded_offset=expanded, file_offset=data_at+compressed,
                           expanded_bytes=u, compressed_bytes=c, flags=bflags))
        expanded += u
        compressed += c
    require(compressed <= data_end-data_at, 'block table extends beyond input data')
    nodes, names = [], set()
    for _ in range(r.count()):
        off, n, nflags = (r.number(x) for x in ('q','q','I'))
        name = r.zstring()
        check_internal_name(name)
        require(name not in names, 'duplicate internal path')
        names.add(name)
        require(0 <= off <= expanded and 0 <= n <= expanded-off, 'node outside expanded stream')
        nodes.append(dict(path=name, offset=off, bytes=n, flags=nflags))
    require(r.p == len(r.data), 'unparsed block-directory bytes')
    issues = []
    if expanded > LIMIT['expansion_bytes']:
        issues.append('declared total expansion exceeds budget')
    for b in blocks:
        if max(b['compressed_bytes'], b['expanded_bytes']) > LIMIT['block_bytes']:
            issues.append('individual block exceeds budget')
        if b['expanded_bytes'] > b['compressed_bytes']*LIMIT['ratio']:
            issues.append('block expansion ratio exceeds budget')
    report.update(block_count=len(blocks), declared_expanded_bytes=expanded,
                  compressed_data_bytes=compressed, unused_data_region_bytes=data_end-data_at-compressed,
                  directory=nodes, blocks=blocks, object_index_preflight_issues=sorted(set(issues)),
                  class_id_index_status='blocked_missing_version_matched_parser',
                  assetbundle_m_container_status='blocked_missing_version_matched_parser',
                  internal_container_kind='UnityFS directory, NOT AssetBundle.m_Container',
                  object_payloads_read=False, data_blocks_decompressed=False)
    return blocks, nodes

def inspect(path):
    report = dict(schema='bounded-unityfs-resource-index-v1', input_path=str(path),
                  limits=LIMIT, real_bundle_validation='pending',
                  code_execution=False, internal_files_written=0)
    with safe_open(path) as f:
        before = os.fstat(f.fileno())
        report['file_bytes'] = before.st_size
        require(before.st_size <= LIMIT['input_bytes'], 'input exceeds 1 GiB budget; no content read')
        sha = hashlib.sha256()
        remaining = before.st_size
        while remaining:
            b = f.read(min(MiB, remaining))
            require(b, 'input truncated during hash')
            sha.update(b)
            remaining -= len(b)
        require(not f.read(1), 'input grew during hash')
        report['sha256'] = sha.hexdigest()
        try:
            header(f, before.st_size, report)
            report['status'] = 'directory_indexed'
        except (ValueError, OSError, ImportError, struct.error) as e:
            report.update(status='rejected_or_unsupported', reason=str(e))
        after = os.fstat(f.fileno())
        require((before.st_dev,before.st_ino,before.st_size,before.st_mtime_ns,before.st_ctime_ns) ==
                (after.st_dev,after.st_ino,after.st_size,after.st_mtime_ns,after.st_ctime_ns), 'input changed during read')
    return report

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('input', help='one explicitly supplied regular file; no directory scan')
    p.add_argument('--output-name', help='new JSON basename in this audit directory (exclusive creation)')
    args = p.parse_args()
    # No process launched; limits apply to this parser only.
    resource.setrlimit(resource.RLIMIT_AS, (512*MiB,512*MiB))
    resource.setrlimit(resource.RLIMIT_CPU, (60,60))
    outdir = Path(__file__).absolute().parent
    require(not outdir.is_symlink(), 'output audit directory must not be symlink')
    try:
        report = inspect(args.input)
    except (ValueError,OSError,ImportError,struct.error) as e:
        report = dict(status='rejected_before_index', input_path=args.input, reason=str(e), limits=LIMIT)
    report['output_disk_available_bytes'] = shutil.disk_usage(outdir).free
    name = args.output_name or ('index-'+str(time.time_ns())+'.json')
    require(bool(re.fullmatch(r'[A-Za-z0-9][A-Za-z0-9_.-]{0,150}\.json',name)), 'output must be a simple JSON basename')
    payload = (json.dumps(report, ensure_ascii=True, indent=2)+'\n').encode()
    require(len(payload) <= 32*MiB, 'report exceeds output budget')
    require(shutil.disk_usage(outdir).free > len(payload)+16*MiB, 'insufficient output disk reserve')
    fd = os.open(outdir/name, os.O_WRONLY|os.O_CREAT|os.O_EXCL|os.O_NOFOLLOW, 0o600)
    with os.fdopen(fd,'wb') as f:
        f.write(payload)
    print(json.dumps(dict(report=str(outdir/name), status=report['status'],
                          reason=report.get('reason'), sha256=report.get('sha256'))))
    return 0 if report['status']=='directory_indexed' else 2

if __name__ == '__main__':
    sys.exit(main())
