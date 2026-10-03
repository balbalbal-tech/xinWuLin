#!/usr/bin/env python3
"""Read-only static witness/source validation. No original code is loaded or run."""
import argparse
import base64
import hashlib
import json
from pathlib import Path
import struct

ROOT = Path(__file__).resolve().parent
PIN = "5988037fa7f800370581c30c23d3b12a37655a9c"
ELF_SHA = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf"


def sha(data):
    return hashlib.sha256(data).hexdigest()


def elf_reader(data):
    if len(data) != 26589960 or sha(data) != ELF_SHA:
        raise ValueError("wrong pinned static-derived ELF")
    if data[:6] != b"\x7fELF\x02\x01":
        raise ValueError("expected little-endian ELF64")
    phoff = struct.unpack_from("<Q", data, 32)[0]
    size, count = struct.unpack_from("<HH", data, 54)
    if size < 56 or count > 1024 or phoff + size * count > len(data):
        raise ValueError("invalid program header table")
    segments = []
    for i in range(count):
        kind, flags, off, va, paddr, filesz, memsz, align = struct.unpack_from("<II6Q", data, phoff + i * size)
        if off + filesz > len(data):
            raise ValueError("invalid segment bound")
        if kind == 1:
            segments.append((va, off, filesz))
    def read(address, length):
        if not 0 <= length <= 4096:
            raise ValueError("invalid witness length")
        for va, off, size in segments:
            if va <= address and address + length <= va + size:
                begin = off + address - va
                return data[begin:begin + length]
        raise ValueError("unmapped witness")
    return read


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--elf", type=Path)
    parser.add_argument("--source-dir", type=Path)
    args = parser.parse_args()
    count = 0
    def check(condition, label):
        nonlocal count
        if not condition:
            raise AssertionError(label)
        count += 1
    doc = json.loads((ROOT / "evidence/elf-witness.json").read_text())
    check(doc["commit"] == PIN and doc["source_blob"] == "dc8bf07d56e203fba4999f2c08d2f87ad8c903cc", "GS pin")
    check(doc["derived_elf_sha256"] == ELF_SHA and doc["derived_elf_bytes"] == 26589960, "ELF pin")
    read = elf_reader(args.elf.read_bytes()) if args.elf else None
    check(len(doc["witnesses"]) == 27 and len(doc["calls"]) == 17 and len(doc["vtables"]) == 8, "witness inventory")
    by_label = {}
    for row in doc["witnesses"]:
        check(row["label"] not in by_label, "unique witness label")
        raw = bytes.fromhex(row["hex"])
        by_label[row["label"]] = raw
        check(len(raw) == row["length"] and sha(raw) == row["sha256"], "witness integrity")
        if read:
            check(read(int(row["va"], 16), len(raw)) == raw, "exact original code bytes " + row["label"])
    for row in doc["calls"]:
        raw = bytes.fromhex(row["hex"])
        check(len(raw) == 5 and raw[0] == 0xe8, "rel32 opcode")
        check(int(row["va"], 16) + 5 + struct.unpack("<i", raw[1:])[0] == int(row["target"], 16), "rel32 destination")
        if read:
            check(read(int(row["va"], 16), 5) == raw, "original call " + row["label"])
    for row in doc["vtables"]:
        raw = bytes.fromhex(row["hex"])
        check(int(row["address_point"], 16) == int(row["symbol_base"], 16) + 16, "Itanium ABI address point")
        check(int(row["va"], 16) == int(row["address_point"], 16) + int(row["slot"], 16), "slot address")
        check(struct.unpack("<Q", raw)[0] == int(row["target"], 16), "slot pointer")
        if read:
            check(read(int(row["va"], 16), 8) == raw, "original vtable slot")
    check(by_label["startup_sets_loose_first"][:5] == bytes.fromhex("bf00000000"), "startup argument is zero")
    check(by_label["data_default_flag"] == b"\x01\0\0\0", "data default is one, overridden by startup")
    check(bytes.fromhex("c745d001000000c745d402000000") in by_label["backend_selection"], "zero branch order 1 then 2")
    check(bytes.fromhex("0fbec0") in by_label["ini_hash"], "signed char hash")
    check(bytes.fromhex("69c00b000080") in by_label["ini_hash"], "hash modulus constant")
    check(bytes.fromhex("3578563412") in by_label["ini_hash"], "hash xor constant")
    check(bytes.fromhex("5b4d4149") in by_label["ini_default_section"] and bytes.fromhex("4e5d0000") in by_label["ini_default_section"], "default MAIN")
    check(bytes.fromhex("b8ffffffff") in by_label["tab_empty_cell"], "empty table cell status -1")
    check(bytes.fromhex("41b820000000") in by_label["ini_integer"], "integer buffer 32")
    check(bytes.fromhex("817dc400100000") in by_label["ini_string_default"], "default capacity check 4096")
    for delim in (9, 10, 13):
        check(bytes([0x3c, delim]) in by_label["tab_separator_tests"], "TAB/CR/LF byte delimiter")
    fixtures = json.loads((ROOT / "evidence/source-fixtures.json").read_text())["files"]
    allowed = {"server_package.ini", "maps/江南区/罗浮山.ini", "settings/task/collection/npc.txt", "settings/task/killer/killer_mode.txt"}
    check({row["path"] for row in fixtures} == allowed and len(fixtures) == 4, "safe source allowlist")
    for row in fixtures:
        raw = base64.b64decode(row["raw_base64"], validate=True)
        check(row["commit"] == PIN, "source pin")
        check(len(raw) == row["bytes"] and sha(raw) == row["sha256"], "source size and SHA256")
        blob = hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest()
        check(blob == row["git_blob_sha1"], "source original Git blob")
        if args.source_dir:
            check((args.source_dir / row["path"]).read_bytes() == raw, "source backup agrees")
    print(f"PASS: {count} static evidence checks; elf={'verified' if read else 'not supplied'}; source backups={'verified' if args.source_dir else 'not supplied'}")
    print("Scope: exact static bytes plus our transcription tests; original GS/Lua never executed")


if __name__ == "__main__":
    main()
