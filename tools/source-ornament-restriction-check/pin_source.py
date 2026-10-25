#!/usr/bin/env python3
"""Read/hash source and disassemble a supplied data-only ELF; never execute it.

Usage: python pin_source.py REPO_ROOT DERIVED_ELF OUTPUT_DIRECTORY
Writes reproducible ORNAMENT_PINS.json, compressed row projections, and disassembly.
"""
from pathlib import Path
import collections
import gzip
import hashlib
import json
import re
import struct
import subprocess
import sys

root, elf, output = map(Path, sys.argv[1:])
digest = lambda b: hashlib.sha256(b).hexdigest()
blob = lambda b: hashlib.sha1(b"blob " + str(len(b)).encode() + b"\0" + b).hexdigest()
expected_elf = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf"
data = elf.read_bytes()
assert digest(data) == expected_elf
ph = struct.unpack_from("<Q", data, 32)[0]
size, count = struct.unpack_from("<HH", data, 54)
segments = []
for i in range(count):
    kind, _, offset, va, _, file_size, _, _ = struct.unpack_from("<IIQQQQQQ", data, ph + i * size)
    if kind == 1:
        segments.append((offset, va, file_size))

def read(va, length):
    offset = next(o + va - a for o, a, n in segments if a <= va and va + length <= a + n)
    return data[offset:offset + length]

literal = b"\\settings\\item\\ornament.txt\0"
assert read(0x13ef0df, len(literal)) == literal
call = read(0x78a235, 5)
assert call[0] == 0xe8 and 0x78a235 + 5 + struct.unpack_from("<i", call, 1)[0] == 0x78a288

frames = subprocess.check_output(["readelf", "-wf", str(elf)], text=True)
ranges = {(int(a, 16), int(z, 16)) for a, z in re.findall(r"pc=([0-9a-f]+)\.\.([0-9a-f]+)", frames)}
functions = [
    (0x78a040, 0x78a288, "ef88d4fde181b1052d8fd47ae3b60dd461876d30c66809a3f928d6fb6e120914"),
    (0x78a288, 0x78c11d, "b9dc5d4c55e53de9a73ed5da8404e9ec020f10b0fa1d4b1ad51fcb020b33994a"),
    (0x77aea6, 0x77c0cc, "4d6b550ff07e9973846eb9f8bbb02e6288b249dfba110b62910a13531d0a027d"),
]
pins, disassembly = [], []
for start, end, expected in functions:
    assert (start, end) in ranges and digest(read(start, end - start)) == expected
    pins.append(dict(start=hex(start), endExclusive=hex(end), bytes=end-start, sha256=expected))
    text = subprocess.check_output(["objdump", "-d", "-M", "intel", f"--start-address={start}", f"--stop-address={end}", str(elf)], text=True)
    disassembly.append(re.sub(r" <[^>]+>", "", text).replace(str(elf), "hash-verified-data-only-ELF"))

# Recheck the existing getter/copy/default-byte evidence, rather than infer it
# from matching column labels or assume that ornament uses a new numeric grammar.
previous = root / "docs/item-configuration/native-restrictions/CLOSURE_PINS.json"
closure = json.loads(previous.read_bytes())
assert closure["derivedElfSha256"] == expected_elf
reused = []
for pin in closure["functions"] + closure["windows"]:
    start, end = int(pin["start"], 16), int(pin["endExclusive"], 16)
    raw = read(start, end-start)
    assert digest(raw) == pin["sha256"]
    reused.append(dict(start=pin["start"], endExclusive=pin["endExclusive"], sha256=pin["sha256"]))
assert struct.unpack("<Q", read(0x1c269b0+0x50, 8))[0] == 0xf5afd8
windows = []
for name, start, end in [
    ("ornament-path-call", 0x78a227, 0x78a23a),
    ("ornament-loader-domain-119-through-121", 0x78b0ec, 0x78b119),
    ("ornament-sex-body-default-zero-and-decrement", 0x78b178, 0x78b20a),
    ("common-route-column28-default-zero", 0x78bdb6, 0x78bdf5),
    ("ornament-constructor-domain-119-through-121", 0x77b50e, 0x77b528),
    ("ornament-constructor-restriction-stores", 0x77b54e, 0x77b587),
]:
    raw = read(start, end-start)
    windows.append(dict(name=name, start=hex(start), endExclusive=hex(end), sha256=digest(raw), hex=raw.hex()))

base = root / "config/item-configuration"
manifest_bytes = (base / "all-source-items.v1.parts.json").read_bytes()
manifest = json.loads(manifest_bytes)
compressed = []
for i, part in enumerate(manifest["parts"]):
    assert part["index"] == i and part["name"] == f"part-{i:03d}"
    raw = (base / "chunks" / (part["name"] + ".bin")).read_bytes()
    assert len(raw) == part["bytes"] and digest(raw) == part["sha256"]
    compressed.append(raw)
compressed = b"".join(compressed)
assert len(compressed) == manifest["compressedBytes"] and digest(compressed) == manifest["compressedSha256"]
expanded = gzip.decompress(compressed)
assert len(expanded) == manifest["expandedBytes"] and digest(expanded) == manifest["expandedSha256"]
corpus = json.loads(expanded)
assert corpus["commit"] == "5988037fa7f800370581c30c23d3b12a37655a9c"
table = next(t for t in corpus["tables"] if t["sourcePath"] == "settings/item/ornament.txt")
assert table["sha256"] == "7ec3832551d47282cc68db876f8622021fc48bce18435d109f621b819f5a0570"
assert table["gitBlob"] == "8dd3305bee736c4bb8caf464c366d5798e6d12e4"
rows, raw_rows, cell_counts = [], [], collections.Counter()
for row in table["rows"]:
    raw = "\t".join(row["cells"]).encode("gb18030")
    assert digest(raw) == row["rawRowSha256"]
    raw_rows.append(raw)
    if not row["sourceKey"]:
        continue
    assert row["sourceKey"]["genre"] == 0 and row["sourceKey"]["detail"] in (119, 120, 121) and len(row["cells"]) == 30
    fields = [row["cells"][i] for i in (15, 16, 27)]
    values = []
    for text in fields:
        if not text:
            cell_counts["EmptyCellDefaultZero"] += 1
            values.append(0)
        else:
            value = int(text)
            assert str(value) == text and -(2**31) <= value < 2**31
            cell_counts["CanonicalSignedInt32"] += 1
            values.append(value)
    signed16 = lambda v: ((v + 32768) & 65535) - 32768
    rows.append(dict(physicalLine=row["physicalLine"], rawRowSha256=row["rawRowSha256"], sourceKey=row["sourceKey"],
                     rawRestrictionCells=fields, nativeRestrictionFields=[signed16(values[0]), signed16(values[1]-1), signed16(values[2])]))
raw = b"\r\n".join(raw_rows)
if len(raw) + 2 == table["bytes"]:
    raw += b"\r\n"
assert len(raw) == table["bytes"] and digest(raw) == table["sha256"] and blob(raw) == table["gitBlob"]
assert len(rows) == 1058 and dict(cell_counts) == {"EmptyCellDefaultZero": 1166, "CanonicalSignedInt32": 2008}
output.mkdir(parents=True, exist_ok=True)
row_bytes = json.dumps(dict(schemaVersion=1, sourcePath=table["sourcePath"], rows=rows),
                       ensure_ascii=False, separators=(",", ":")).encode("utf-8")
row_gzip = gzip.compress(row_bytes, compresslevel=9, mtime=0)
row_file = "ornament-row-projections.v1.json.gz"
(output / row_file).write_bytes(row_gzip)
result = dict(sourceRevision=corpus["commit"], elfSha256=expected_elf, originalExecuted=False,
              functions=pins, reverifiedExistingClosure=reused, windows=windows,
              pathLiteral=dict(va="0x13ef0df", callVa="0x78a235", loaderVa="0x78a288", sha256=digest(literal)),
              sourceIdentity={k:table[k] for k in ("sourcePath", "sha256", "gitBlob", "bytes")},
              physicalRowsIncludingHeader=len(raw_rows), descriptors=len(rows), restrictionCells=3174,
              fieldCounts=dict(cell_counts),
              rowProjectionArtifact=dict(file=row_file, rows=len(rows), compressedBytes=len(row_gzip),
                  expandedBytes=len(row_bytes), compressedSha256=digest(row_gzip), expandedSha256=digest(row_bytes)))
(output / "ORNAMENT_PINS.json").write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n")
(output / "ornament-disassembly.txt").write_text("\n".join(disassembly))
print(json.dumps({k:result[k] for k in ("sourceIdentity", "physicalRowsIncludingHeader", "descriptors", "restrictionCells", "fieldCounts", "originalExecuted")}, ensure_ascii=False))
