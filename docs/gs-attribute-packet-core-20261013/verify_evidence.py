#!/usr/bin/env python3
"""Read-only source-byte and fixed-table verification; never load or execute GS.

This verifies the original evidence, not behavioral equivalence of the C# port.
The managed tests separately compare the port to instruction-derived literal goldens.
"""
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--elf", required=True, type=Path)
args = parser.parse_args()
root = Path(__file__).resolve().parent
source = json.loads((root / "SOURCE_MAP.json").read_text())
elf = args.elf.read_bytes()
assert hashlib.sha256(elf).hexdigest() == source["source_sha256"]
assert elf[:6] == b"\x7fELF\x02\x01"
phoff = struct.unpack_from("<Q", elf, 32)[0]
phents, phnum = struct.unpack_from("<HH", elf, 54)
segments = []
for index in range(phnum):
    kind, _, offset, va, _, size, _, _ = struct.unpack_from("<IIQQQQQQ", elf, phoff + phents * index)
    if kind == 1:
        segments.append((va, va + size, offset))

def read(va, size):
    for start, end, offset in segments:
        if start <= va and va + size <= end:
            return elf[offset + va - start:offset + va - start + size]
    raise ValueError(f"Not file backed: {va:#x}+{size}")

instructions = {}
total = 0
for entry in source["ranges"]:
    asm = (root / entry["file"]).read_bytes()
    assert hashlib.sha256(asm).hexdigest() == entry["asm_sha256"]
    cursor = int(entry["first_va"], 16)
    chunks = []
    for line in asm.decode().splitlines():
        fields = line.split("\t")
        if len(fields) < 2 or not re.fullmatch(r"\s*[0-9a-f]+:", fields[0]):
            continue
        if not re.fullmatch(r"(?:[0-9a-f]{2}\s*)+", fields[1].strip()):
            continue
        va = int(fields[0].strip()[:-1], 16)
        data = bytes.fromhex(fields[1])
        assert va == cursor, (entry["file"], "non-contiguous", hex(va), hex(cursor))
        assert read(va, len(data)) == data, (entry["file"], hex(va))
        chunks.append(data)
        instructions[va] = line
        cursor += len(data)
    payload = b"".join(chunks)
    assert cursor == int(entry["last_byte_exclusive"], 16)
    assert len(payload) == entry["verified_bytes"]
    assert hashlib.sha256(payload).hexdigest() == entry["source_bytes_sha256"]
    total += len(payload)

table = source["table"]
table_bytes = bytes.fromhex((root / table["file"]).read_text())
assert len(table_bytes) == table["byte_count"] == 72
assert read(int(table["first_va"], 16), 72) == table_bytes
assert hashlib.sha256(table_bytes).hexdigest() == table["source_bytes_sha256"]
assert list(struct.unpack("<18I", table_bytes)) == [int(x, 16) for x in table["types"]]

# Resolve the table's actual ELF relocation; the unrelocated GOT QWORD is zero.
shoff = struct.unpack_from("<Q", elf, 40)[0]
shents, shnum, _ = struct.unpack_from("<HHH", elf, 58)
sections = [struct.unpack_from("<IIQQQQIIQQ", elf, shoff + i * shents) for i in range(shnum)]
got = int(table["got_slot"], 16)
relocations = []
for section in sections:
    if section[1] != 4:  # SHT_RELA
        continue
    symbols = sections[section[6]]
    names = sections[symbols[6]]
    for offset in range(section[4], section[4] + section[5], section[9]):
        target, info, addend = struct.unpack_from("<QQq", elf, offset)
        if target != got:
            continue
        symbol = struct.unpack_from("<IBBHQQ", elf, symbols[4] + (info >> 32) * symbols[9])
        name_start = names[4] + symbol[0]
        name = elf[name_start:elf.index(b"\0", name_start)].decode()
        assert info & 0xffffffff == 6 and addend == 0
        assert symbol[4] == int(table["first_va"], 16) and symbol[5] == 72
        assert name == table["symbol"]
        relocations.append({"got": hex(target), "target": hex(symbol[4]), "type": 6, "symbol": name})
assert len(relocations) == 1

# Explicit instruction witnesses complement the complete contiguous byte ranges.
witnesses = {
    0x533286: "0x4", 0x533288: "jle", 0x533297: "0xf", 0x53329a: "jne",
    0x5332b9: "0x3", 0x5332bc: "jle", 0x5332ca: "QWORD PTR [rax+0xa8]",
    0x53330e: "0xffff00000000", 0x533389: "0xffff0000", 0x5333bf: "0xffff",
    0x533435: "eax,0x1", 0x53343c: "eax,0x0", 0x533443: "eax,0x0",
    0x64c2be: "0x34", 0x64c2cd: "[rax+0x1]", 0x64c2e3: "[rdx+0x5]",
    0x64c312: "WORD PTR", 0x64c337: "WORD PTR", 0x52f9f2: "0x50",
    0x52fa37: "WORD PTR", 0x52fa53: "WORD PTR", 0x52fa68: "0x11", 0x52fa95: "0x51",
}
for va, fragment in witnesses.items():
    assert fragment in instructions[va], (hex(va), fragment)
print(json.dumps({
    "status": "PASS", "source_sha256": source["source_sha256"],
    "contiguous_functions_verified": len(source["ranges"]), "instruction_bytes_verified": total,
    "table_bytes_verified": 72, "instruction_witnesses": len(witnesses), "table_relocation": relocations[0],
    "scope": "Original static evidence only. Does not prove the C# port equivalent or execute GS."
}, indent=2))
