#!/usr/bin/env python3
"""Read/hash source and disassemble a supplied data-only ELF; never execute it.

Usage: python pin_source.py REPO_ROOT DERIVED_ELF OUTPUT_DIRECTORY
Writes reproducible ARMORY_PINS.json, compressed row projections, and disassembly.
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

literal = b"\\settings\\item\\armory.txt\0"
assert read(0x13ef0fb, len(literal)) == literal
call = read(0x78a248, 5)
assert call[0] == 0xe8 and 0x78a248 + 5 + struct.unpack_from("<i", call, 1)[0] == 0x78a288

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
# from matching column labels or assume that armory uses a new numeric grammar.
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
    ("armory-path-call", 0x78a23a, 0x78a24d),
    ("armory-loader-domain-113-through-116", 0x78af31, 0x78af5e),
    ("armory-113-through-116-sex-body-default-zero-and-decrement", 0x78b05a, 0x78b0ec),
    ("detail117-excludes-ornament-loader", 0x78b0ec, 0x78b119),
    ("detail117-excludes-genre2-and-left-pearl-loader", 0x78b20a, 0x78b23e),
    ("detail117-excludes-left-pearl-loader", 0x78b4bf, 0x78b4dd),
    ("generic-sex-body-default-zero-and-decrement", 0x78b87f, 0x78b92c),
    ("detail117-faction-text-flag-outside-subset", 0x78b9e1, 0x78ba39),
    ("common-route-column28-default-zero", 0x78bdb6, 0x78bdf5),
    ("armory-constructor-domain-113-through-117", 0x77b3d5, 0x77b3ef),
    ("armory-constructor-restriction-stores", 0x77b435, 0x77b46e),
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
assert {d:slot_values.index(d) for d in range(113,118)} == {113:25,114:26,115:27,116:24,117:28}
for start, end in [(0x762704,0x76278d),(0x74cf50,0x74cf68),(0x74cf86,0x74cf9e)]:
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
table = next(t for t in corpus["tables"] if t["sourcePath"] == "settings/item/armory.txt")
assert table["sha256"] == "5244f6d4b99fb97a3b73d5bf7c2dd40e2e0c714f6ab964f314f1f1a578fe86cc"
assert table["gitBlob"] == "f141d65e3d94744287d87fa379bc9f34fffce81c"
rows, raw_rows, cell_counts = [], [], collections.Counter()
for row in table["rows"]:
    raw = "\t".join(row["cells"]).encode("gb18030")
    assert digest(raw) == row["rawRowSha256"]
    raw_rows.append(raw)
    if not row["sourceKey"]:
        continue
    assert row["sourceKey"]["genre"] == 0 and row["sourceKey"]["detail"] in (113, 114, 115, 116, 117) and len(row["cells"]) == 30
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
                     nativeProducerBranch="armory-special-113-through-116" if row["sourceKey"]["detail"]<=116 else "generic-117",
                     rawRestrictionCells=fields, nativeRestrictionFields=[signed16(values[0]), signed16(values[1]-1), signed16(values[2])]))
raw = b"\r\n".join(raw_rows)
if len(raw) + 2 == table["bytes"]:
    raw += b"\r\n"
assert len(raw) == table["bytes"] and digest(raw) == table["sha256"] and blob(raw) == table["gitBlob"]
assert len(rows) == 340 and dict(cell_counts) == {"EmptyCellDefaultZero": 800, "CanonicalSignedInt32": 220}
assert dict(collections.Counter(r["sourceKey"]["detail"] for r in rows)) == {116:69,113:69,114:69,115:69,117:64}
assert all(r["rawRestrictionCells"][:2] == ["", ""] for r in rows)
output.mkdir(parents=True, exist_ok=True)
row_bytes = json.dumps(dict(schemaVersion=1, sourcePath=table["sourcePath"], rows=rows),
                       ensure_ascii=False, separators=(",", ":")).encode("utf-8")
row_gzip = gzip.compress(row_bytes, compresslevel=9, mtime=0)
row_file = "armory-row-projections.v1.json.gz"
(output / row_file).write_bytes(row_gzip)
result = dict(sourceRevision=corpus["commit"], elfSha256=expected_elf, originalExecuted=False,
              functions=pins, reverifiedExistingClosure=reused, windows=windows,
              equipmentClassification=dict(resolver="0x762704",got="0x1e896c0",relocation=relocation,
                  mapVa="0x1e96400",mapSha256=digest(slot_bytes),signedShortValues=list(slot_values),
                  armorySlots={str(d):slot_values.index(d) for d in range(113,118)},notEquipApproval=True),
              pathLiteral=dict(va="0x13ef0fb", callVa="0x78a248", loaderVa="0x78a288", sha256=digest(literal)),
              sourceIdentity={k:table[k] for k in ("sourcePath", "sha256", "gitBlob", "bytes")},
              physicalRowsIncludingHeader=len(raw_rows), descriptors=len(rows), restrictionCells=1020,
              fieldCounts=dict(cell_counts),
              detailCounts=dict(collections.Counter(r["sourceKey"]["detail"] for r in rows)),
              producerBranchCounts=dict(collections.Counter(r["nativeProducerBranch"] for r in rows)),
              rowProjectionArtifact=dict(file=row_file, rows=len(rows), compressedBytes=len(row_gzip),
                  expandedBytes=len(row_bytes), compressedSha256=digest(row_gzip), expandedSha256=digest(row_bytes)))
previous_families = {"weapon", "cloth", "cap", "shoe", "ring", "horse", "ornament"}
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
assert sum(t["descriptors"] for t in inventory)==21830
(output / "armory-remaining-family-inventory.json").write_text(json.dumps(dict(
    sourceRevision=corpus["commit"],canonicalExpandedSha256=manifest["expandedSha256"],
    canonicalDescriptors=38339,previousRecoveredDescriptors=16509,previousUnsupportedDescriptors=21830,
    inventory=inventory,classificationOnly=True,sourceRowsAreNotLoadedTemplates=True,
    slotMapIsNotEquipmentAdmission=True,runtimeEnabled=False),ensure_ascii=False,indent=2)+"\n")
(output / "ARMORY_PINS.json").write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n")
(output / "armory-disassembly.txt").write_text("\n".join(disassembly))
print(json.dumps({k:result[k] for k in ("sourceIdentity", "physicalRowsIncludingHeader", "descriptors", "restrictionCells", "fieldCounts", "originalExecuted")}, ensure_ascii=False))
