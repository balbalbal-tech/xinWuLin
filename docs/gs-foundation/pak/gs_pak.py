#!/usr/bin/env python3
"""Bounded, static KAPK reader, recovered from the pinned GS ELF (never loaded).

Evidence addresses: header/index f81bc4; hash f5680b; method dispatch f823c4;
NRV2B-style 8-bit decoder f83c78; fragmented directory f82fca/f838ca.
All path inputs are raw original bytes. Text CLI paths are explicitly GBK encoded.
No executable code or archive member paths are ever evaluated or used for output.
"""
from __future__ import annotations

import argparse
from dataclasses import asdict, dataclass
import hashlib
import json
from pathlib import Path
import struct
import zlib

U32 = 0xFFFFFFFF
SIZE_MASK = 0x07FFFFFF  # f82b4b, not all 28 low bits
METHOD_MASK = 0xF0000000
MAX_ARCHIVE = 512 * 1024 * 1024
MAX_ENTRY = 32 * 1024 * 1024
MAX_ENTRIES = 1_000_000
MAX_TOTAL_OUTPUT = 512 * 1024 * 1024


class PakError(ValueError):
    pass


def filename_hash(path: bytes) -> int:
    """Exact f5680b hash, including signed-char GBK bytes and uint32 wrapping.

    This hashes the supplied bytes, without guessing a working directory. The
    lookup adapter accepts only archive-absolute paths (leading slash/backslash).
    """
    if not path or b"\0" in path or len(path) > 259:
        raise PakError("path must contain 1..259 non-NUL bytes")
    value = 0
    for index, byte in enumerate(path, 1):
        if 65 <= byte <= 90:
            byte += 32
        elif byte == 47:
            byte = 92
        signed = byte if byte < 128 else byte - 256
        value = (value + index * signed) & U32
        if value >= 0x8000000B:
            value -= 0x8000000B
        value = (-17 * value) & U32
    return value ^ 0x12345678


def canonical_archive_path(path: bytes) -> bytes:
    """Restricted stable lookup subset, not a guessed emulation of GS cwd state.

    GS f5e850 prefixes '/', f56292 removes the input leading separator and calls
    f55e84 (dot segments) plus lowercase. Here ambiguous relative/dot paths fail.
    """
    if not path.startswith((b"/", b"\\")):
        raise PakError("archive lookup requires an explicit leading separator")
    result = path.replace(b"\\", b"/")
    if any(part in (b"", b".", b"..") for part in result[1:].split(b"/")):
        raise PakError("empty/dot path components are unsupported")
    filename_hash(result)  # checks byte bounds
    return result


def decompress_method2(data: bytes, expected_size: int) -> bytes:
    """Safe translation of f83c78..f84062, with stricter EOF/output checks.

    Original decoder is NRV2B-style, byte-refilled MSB-first control bits. Guard
    every read (including bit refill), output byte and backreference; demand the
    terminal marker, exact input consumption and exact declared output length.
    """
    if not 0 <= expected_size <= MAX_ENTRY:
        raise PakError("decoded size exceeds limit")
    ip = 0
    bits = 0
    out = bytearray()
    last_offset = 1

    def byte() -> int:
        nonlocal ip
        if ip >= len(data):
            raise PakError("truncated compressed stream")
        result = data[ip]
        ip += 1
        return result

    def bit() -> int:
        nonlocal bits
        bits = bits * 2 if bits & 0x7F else byte() * 2 + 1
        bits &= U32
        return (bits >> 8) & 1

    while True:
        while bit():
            if len(out) >= expected_size:
                raise PakError("literal exceeds declared output")
            out.append(byte())
        offset = 1
        while True:
            offset = offset * 2 + bit()
            if offset > 0x1000002:
                raise PakError("invalid backreference prefix")
            if bit():
                break
        if offset == 2:
            offset = last_offset
        else:
            offset = ((offset - 3) * 256 + byte()) & U32
            if offset == U32:
                break
            offset += 1
            last_offset = offset
        length = bit() * 2 + bit()
        if length == 0:
            length = 1
            while True:
                length = length * 2 + bit()
                if length > expected_size:
                    raise PakError("backreference length exceeds output limit")
                if bit():
                    break
            length += 2
        length += int(offset > 0xD00) + 1
        if offset > len(out) or offset == 0:
            raise PakError("backreference before start of output")
        if length > expected_size - len(out):
            raise PakError("backreference exceeds declared output")
        # Repeating patterns intentionally observe freshly appended bytes.
        for _ in range(length):
            out.append(out[-offset])
    if ip != len(data):
        raise PakError("compressed stream has trailing data")
    if len(out) != expected_size:
        raise PakError("decoded output differs from declared size")
    return bytes(out)


@dataclass(frozen=True)
class Entry:
    file_id: int
    offset: int
    decoded_size: int
    size_flags: int

    @property
    def stored_size(self) -> int:
        return self.size_flags & SIZE_MASK

    @property
    def method(self) -> int:
        return self.size_flags & METHOD_MASK


class PakArchive:
    def __init__(self, data: bytes):
        if len(data) < 32 or len(data) > MAX_ARCHIVE:
            raise PakError("archive size outside supported bounds")
        magic, count, index, start, *opaque = struct.unpack_from("<4s7I", data)
        if magic != b"KAPK":
            raise PakError("invalid KAPK signature")
        if not 0 < count <= MAX_ENTRIES:
            raise PakError("invalid directory entry count")
        if not 32 <= start <= index or index + count * 16 != len(data):
            raise PakError("directory/data bounds or trailing bytes invalid")
        # Both original archives' +0x10 match this checksum exactly. The original
        # f81bc4 loader does not check it; we deliberately harden the offline tool.
        if zlib.crc32(data[index:]) != opaque[0]:
            raise PakError("directory CRC32 differs from header +0x10")
        self.data = data
        self.index_offset = index
        self.data_offset = start
        self.opaque_header_words = opaque
        self.directory_crc32 = opaque[0]
        self.entries = tuple(Entry(*struct.unpack_from("<4I", data, index + i * 16))
                             for i in range(count))
        if sum(entry.decoded_size for entry in self.entries) > MAX_TOTAL_OUTPUT:
            raise PakError("aggregate declared output exceeds limit")
        self.by_id = {}
        for entry in self.entries:
            if self.by_id and entry.file_id <= self.entries[len(self.by_id) - 1].file_id:
                raise PakError("directory IDs are not strictly increasing")
            if entry.size_flags & 0x08000000:
                raise PakError("unresolved size flag bit 27")
            if entry.method not in (0, 0x10000000, 0x20000000):
                raise PakError("unsupported entry method flags")
            if entry.decoded_size > MAX_ENTRY:
                raise PakError("entry output size exceeds limit")
            if not start <= entry.offset <= index or entry.stored_size > index - entry.offset:
                raise PakError("entry data outside archive data area")
            if entry.method == 0 and entry.decoded_size != entry.stored_size:
                raise PakError("stored entry size mismatch")
            self.by_id[entry.file_id] = entry
        ranges = sorted((e.offset, e.offset + e.stored_size) for e in self.entries if e.stored_size)
        if any(a[1] > b[0] for a, b in zip(ranges, ranges[1:])):
            raise PakError("overlapping entry ranges")

    @classmethod
    def open(cls, path: Path) -> PakArchive:
        if path.stat().st_size > MAX_ARCHIVE:
            raise PakError("archive exceeds size limit")
        return cls(path.read_bytes())

    def lookup(self, path: bytes) -> Entry:
        file_id = filename_hash(canonical_archive_path(path))
        try:
            return self.by_id[file_id]
        except KeyError:
            raise PakError(f"path hash {file_id:08x} absent from archive") from None

    @staticmethod
    def _decode(data: bytes, size: int, method: int) -> bytes:
        if method == 0:
            if len(data) != size:
                raise PakError("stored fragment size mismatch")
            return data
        if method == 0x20000000:
            return decompress_method2(data, size)
        raise PakError("unsupported fragment method")

    def extract(self, entry: Entry) -> bytes:
        if self.by_id.get(entry.file_id) != entry:
            raise PakError("entry does not belong to this archive")
        payload = self.data[entry.offset:entry.offset + entry.stored_size]
        if entry.method != 0x10000000:
            return self._decode(payload, entry.decoded_size, entry.method)
        if len(payload) < 8:
            raise PakError("truncated fragment header")
        count, table = struct.unpack_from("<2I", payload)
        if not 0 < count <= 65536 or table < 8 or table + count * 12 != len(payload):
            raise PakError("invalid fragment directory bounds")
        result = bytearray()
        ranges = []
        for i in range(count):
            offset, size, flags = struct.unpack_from("<3I", payload, table + i * 12)
            stored = flags & SIZE_MASK
            if flags & 0x08000000 or not 8 <= offset <= table or stored > table - offset:
                raise PakError("invalid fragment data range/flags")
            if size > entry.decoded_size - len(result):
                raise PakError("fragment output exceeds entry output")
            ranges.append((offset, offset + stored))
            result.extend(self._decode(payload[offset:offset + stored], size, flags & METHOD_MASK))
        ranges.sort()
        if any(a[1] > b[0] for a, b in zip(ranges, ranges[1:])):
            raise PakError("overlapping fragments")
        if len(result) != entry.decoded_size:
            raise PakError("fragment output sum differs from entry output")
        return bytes(result)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("archive", type=Path)
    choose = parser.add_mutually_exclusive_group()
    choose.add_argument("--path", help="explicit archive-absolute path, GBK encoded")
    choose.add_argument("--id", type=lambda s: int(s, 0))
    parser.add_argument("--output", type=Path, help="explicit destination; never derived from member name")
    parser.add_argument("--verify-all", action="store_true", help="decode/check each member without saving contents")
    args = parser.parse_args()
    archive = PakArchive.open(args.archive)
    if args.path is not None or args.id is not None:
        entry = archive.lookup(args.path.encode("gbk")) if args.path else archive.by_id[args.id]
        data = archive.extract(entry)
        if args.output is not None:
            with args.output.open("xb") as target:
                target.write(data)
        print(json.dumps({**asdict(entry), "sha256": hashlib.sha256(data).hexdigest(),
                          "bytes": len(data), "output": str(args.output) if args.output else None}))
    else:
        summary = {"entries": len(archive.entries), "data_offset": archive.data_offset,
                   "index_offset": archive.index_offset, "opaque_header_words": archive.opaque_header_words,
                   "verified_directory_crc32": f"{archive.directory_crc32:08x}",
                   "archive_sha256": hashlib.sha256(archive.data).hexdigest(),
                   "decoded_bytes": sum(e.decoded_size for e in archive.entries),
                   "methods": {hex(m): sum(e.method == m for e in archive.entries)
                               for m in sorted({e.method for e in archive.entries})}}
        if args.output:
            raise PakError("--output requires --path or --id")
        if args.verify_all:
            digest = hashlib.sha256()
            for entry in archive.entries:
                data = archive.extract(entry)
                digest.update(struct.pack("<II", entry.file_id, len(data)))
                digest.update(hashlib.sha256(data).digest())
            summary["all_decoded_digest"] = digest.hexdigest()
        print(json.dumps(summary, indent=2))


if __name__ == "__main__":
    main()
