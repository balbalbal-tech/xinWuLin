#!/usr/bin/env python3
"""Read/hash source and disassemble a supplied data-only ELF; never execute it.

Usage: python pin_source.py REPO_ROOT DERIVED_ELF OUTPUT_DIRECTORY
Writes reproducible BOOK_PINS.json, compressed row projections, and disassembly.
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

literal = b"\\settings\\item\\book.txt\0"
assert read(0x13eee62, len(literal)) == literal
call = read(0x78a05a, 5)
assert call[0] == 0xe8 and 0x78a05a + 5 + struct.unpack_from("<i", call, 1)[0] == 0x78a288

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
# from matching column labels or assume that book uses a new numeric grammar.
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
    ("book-path-call", 0x78a04c, 0x78a05f),
    ("book-loader-domain-107-and-112", 0x78a591, 0x78a5ba),
    ("book-columns16-and17-are-string-quality-not-restrictions", 0x78a94a, 0x78aa08),
    ("book-special-loader-jumps-to-common", 0x78aa61, 0x78aa6c),
    ("common-route-column28-default-zero", 0x78bdb6, 0x78bdf5),
    ("book-constructor-domain-107-and-112", 0x77b2aa, 0x77b2c0),
    ("book-constructor-sex-and-body-constants", 0x77b384, 0x77b3a4),
    ("book-constructor-route-store-and-final-flag-call", 0x77b3a4, 0x77b3d5),
    ("CanEquip-default-slot-resolver-caller", 0x763f5d, 0x763fa3),
]:
    raw = read(start, end-start)
    windows.append(dict(name=name, start=hex(start), endExclusive=hex(end), sha256=digest(raw), hex=raw.hex()))

# Resolve the ELF relocation, not an unrelocated zero GOT value.
relocations = subprocess.check_output(["readelf", "-rW", str(elf)], text=True)
relocation = next(line.strip() for line in relocations.splitlines() if re.match(r"0*1e896c0\s", line))
assert "R_X86_64_GLOB_DAT" in relocation and "0000000001e96400 g_nItemEquipMap + 0" in relocation
slot_bytes = read(0x1e96400, 72)
assert digest(slot_bytes) == "5baebd7f923a35ebc7affedd0878b98e91a0ca0df12b5bbbddb1826b529f2848"
slot_values = struct.unpack("<36h", slot_bytes)
assert {d:slot_values.index(d) for d in (107,112)} == {107:11,112:9}
for start, end in [(0x762704,0x76278d),(0x74cf50,0x74cf68),(0x74cf86,0x74cf9e),(0x74cee6,0x74cf32)]:
    assert (start,end) in ranges
    pins.append(dict(start=hex(start),endExclusive=hex(end),bytes=end-start,sha256=digest(read(start,end-start))))
    text = subprocess.check_output(["objdump", "-d", "-M", "intel", f"--start-address={start}", f"--stop-address={end}", str(elf)], text=True)
    disassembly.append(re.sub(r" <[^>]+>", "", text).replace(str(elf), "hash-verified-data-only-ELF"))
# Include the exact bounded call site, with no execution of the predicate.
text = subprocess.check_output(["objdump", "-d", "-M", "intel", "--start-address=0x763f5d", "--stop-address=0x763fa3", str(elf)], text=True)
disassembly.append(re.sub(r" <[^>]+>", "", text).replace(str(elf), "hash-verified-data-only-ELF"))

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
table = next(t for t in corpus["tables"] if t["sourcePath"] == "settings/item/book.txt")
assert table["sha256"] == "f7208c755495b2018bebd0611b08ca8d26f7aa1adf070ea0bdeb6dc8865166bc"
assert table["gitBlob"] == "e91595b73ad6776a441ef4cc75519721f9fb21bb"
rows, raw_rows, cell_counts = [], [], collections.Counter()
for row in table["rows"]:
    raw = "\t".join(row["cells"]).encode("gb18030")
    assert digest(raw) == row["rawRowSha256"]
    raw_rows.append(raw)
    if not row["sourceKey"]:
        continue
    assert row["sourceKey"]["genre"] == 0 and row["sourceKey"]["detail"] in (107,112) and len(row["cells"]) == 30
    text = row["cells"][27]
    if not text:
        cell_counts["EmptyCellDefaultZero"] += 1
        value = 0
    else:
        value = int(text)
        assert str(value) == text and -(2**31) <= value < 2**31
        cell_counts["CanonicalSignedInt32"] += 1
    signed16 = lambda v: ((v + 32768) & 65535) - 32768
    rows.append(dict(physicalLine=row["physicalLine"], rawRowSha256=row["rawRowSha256"], sourceKey=row["sourceKey"],
                     rawRoute=text, rawNonRestrictionColumns16And17=row["cells"][15:17],
                     routeGetterInt32=value, constructorConstants=dict(nativeSex=0,nativeBody=-1),
                     nativeRoute=signed16(value)))
raw = b"\r\n".join(raw_rows)
if len(raw) + 2 == table["bytes"]:
    raw += b"\r\n"
assert len(raw) == table["bytes"] and digest(raw) == table["sha256"] and blob(raw) == table["gitBlob"]
assert len(rows) == 273 and dict(cell_counts) == {"CanonicalSignedInt32":170,"EmptyCellDefaultZero":103}
assert dict(collections.Counter(r["sourceKey"]["detail"] for r in rows)) == {107:246,112:27}
output.mkdir(parents=True, exist_ok=True)
row_bytes = json.dumps(dict(schemaVersion=1, sourcePath=table["sourcePath"], rows=rows),
                       ensure_ascii=False, separators=(",", ":")).encode("utf-8")
row_gzip = gzip.compress(row_bytes, compresslevel=9, mtime=0)
row_file = "book-row-projections.v1.json.gz"
(output / row_file).write_bytes(row_gzip)
result = dict(sourceRevision=corpus["commit"], elfSha256=expected_elf, originalExecuted=False,
              functions=pins, reverifiedExistingClosure=reused, windows=windows,
              equipmentClassification=dict(resolver="0x762704",got="0x1e896c0",relocation=relocation,
                  mapVa="0x1e96400",mapSha256=digest(slot_bytes),signedShortValues=list(slot_values),
                  bookSlots={str(d):slot_values.index(d) for d in (107,112)},notEquipApproval=True),
              pathLiteral=dict(va="0x13eee62", callVa="0x78a05a", loaderVa="0x78a288", sha256=digest(literal)),
              sourceIdentity={k:table[k] for k in ("sourcePath", "sha256", "gitBlob", "bytes")},
              physicalRowsIncludingHeader=len(raw_rows), descriptors=len(rows), authoredRestrictionCells=273,constructorConstantAssignments=546,
              fieldCounts=dict(cell_counts),
              detailCounts=dict(collections.Counter(r["sourceKey"]["detail"] for r in rows)),
              constructorConstants=dict(nativeSex=0,nativeBody=-1,origin="direct-immediate-stores-not-authored-cells"),
              rowProjectionArtifact=dict(file=row_file, rows=len(rows), compressedBytes=len(row_gzip),
                  expandedBytes=len(row_bytes), compressedSha256=digest(row_gzip), expandedSha256=digest(row_bytes)))
previous_families = {"weapon", "cloth", "cap", "shoe", "ring", "horse", "ornament", "armory"}
inventory = []
for candidate in corpus["tables"]:
    if Path(candidate["sourcePath"]).stem in previous_families:
        continue
    counts = collections.Counter((r["sourceKey"]["genre"],r["sourceKey"]["detail"]) for r in candidate.get("rows",[]) if r.get("sourceKey"))
    if not counts:
        continue
    inventory.append(dict(sourcePath=candidate["sourcePath"], descriptors=sum(counts.values()),
        tupleGroups=[dict(genre=g,detail=d,descriptors=n,
            nativeDefaultSlotIndices=([2] if 0<=d<=14 else [i for i,x in enumerate(slot_values) if x==d]) if g==0 else ([12] if g==2 and d in (11,15,16,20) else []))
            for (g,d),n in sorted(counts.items())]))
assert sum(t["descriptors"] for t in inventory)==21490
(output / "book-remaining-family-inventory.json").write_text(json.dumps(dict(
    sourceRevision=corpus["commit"],canonicalExpandedSha256=manifest["expandedSha256"],
    canonicalDescriptors=38339,previousRecoveredDescriptors=16849,previousUnsupportedDescriptors=21490,
    inventory=inventory,classificationOnly=True,sourceRowsAreNotLoadedTemplates=True,
    slotMapIsNotEquipmentAdmission=True,runtimeEnabled=False),ensure_ascii=False,indent=2)+"\n")
(output / "BOOK_PINS.json").write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n")
(output / "book-disassembly.txt").write_text("\n".join(disassembly))
print(json.dumps({k:result[k] for k in ("sourceIdentity", "physicalRowsIncludingHeader", "descriptors", "authoredRestrictionCells", "constructorConstantAssignments", "fieldCounts", "originalExecuted")}, ensure_ascii=False))
