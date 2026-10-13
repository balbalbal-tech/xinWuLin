"""Recapture static GS evidence from separately supplied ELF and architecture DB.

This script reads the ELF and runs objdump; it never executes the ELF.
Publication preparation only changes input/output handling, output-path redaction,
and error handling. The original ranges, jump-table checks and byte witnesses
remain unchanged. No binary or architecture database is included in this package.
"""

import argparse
import hashlib
import json
import pathlib
import re
import sqlite3
import struct
import subprocess

EXPECTED_ELF_SHA256 = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf"
FUNCTIONS = [
    0x4889EC, 0x674478, 0x51ED2C, 0x52111A, 0x64C6EA, 0xE63883,
    0x6B4DD0, 0x485DF4, 0x48643C, 0x49B88E, 0x49B95E, 0x4A6906,
    0x4A6C74, 0x67B1C8,
]
WITNESSES = {
    0x64C700: "c645e032", 0x64C704: "c645e103", 0x64C70B: "668945e2",
    0x64C712: "668945e4", 0x64C72B: "ba06000000", 0x5212DF: "488345c004",
    0x5212E7: "3b45bc", 0x5212EA: "0f9cc0", 0x521270: "0fbfd0",
    0x52127A: "0fbfd8",
}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--elf", required=True, type=pathlib.Path,
                        help="Separately obtained SO2GameSvrD.unpacked.elf")
    parser.add_argument("--architecture-db", required=True, type=pathlib.Path,
                        help="Separately obtained architecture.sqlite (opened read-only)")
    parser.add_argument("--output-dir", required=True, type=pathlib.Path,
                        help="Dedicated output directory; generated evidence files are replaced")
    args = parser.parse_args()
    elf = args.elf.resolve(strict=True)
    database = args.architecture_db.resolve(strict=True)
    output = args.output_dir
    b = elf.read_bytes()
    elf_sha = hashlib.sha256(b).hexdigest()
    if elf_sha != EXPECTED_ELF_SHA256:
        raise ValueError("ELF SHA256 differs from the audited input")
    if b[:6] != b"\x7fELF\x02\x01":
        raise ValueError("Expected a little-endian ELF64 input")
    phoff = struct.unpack_from("<Q", b, 32)[0]
    phsize, phnum = struct.unpack_from("<HH", b, 54)

    def va(address, length):
        for i in range(phnum):
            kind, _, offset, start, _, file_size, _, _ = struct.unpack_from(
                "<IIQQQQQQ", b, phoff + i * phsize
            )
            if kind == 1 and start <= address and address + length <= start + file_size:
                return b[offset + address - start:offset + address - start + length]
        raise ValueError(f"Unmapped address: {address:#x}")

    def disassemble(start, end, name):
        text = subprocess.check_output([
            "objdump", "-d", "-Mintel", f"--start-address={start}",
            f"--stop-address={end}", str(elf),
        ], text=True)
        text = re.sub(r" <[^>]*>", "", text)
        header = f"{elf}:     file format elf64-x86-64"
        if text.count(header) != 1:
            raise ValueError("Unexpected objdump header; refusing unredacted output")
        text = text.replace(header, "SO2GameSvrD.unpacked.elf:     file format elf64-x86-64", 1)
        (output / name).write_text(text, encoding="utf-8")

    stages = [hex(0x136BD20 + x) for x in struct.unpack("<11i", va(0x136BD20, 44))]
    if stages[1] != "0x51efec":
        raise ValueError("Unexpected database-load stage1 target")
    callback = 0x13AD840 + struct.unpack("<i", va(0x13AD844, 4))[0]
    if callback != 0x676AB6:
        raise ValueError("Unexpected type1 callback target")
    for address, expected in WITNESSES.items():
        if va(address, len(bytes.fromhex(expected))).hex() != expected:
            raise ValueError(f"Instruction witness mismatch at {address:#x}")

    output.mkdir(parents=True, exist_ok=True)
    functions = []
    connection = sqlite3.connect(database.as_uri() + "?mode=ro", uri=True)
    try:
        for start in FUNCTIONS:
            row = connection.execute("select end from functions where start=?", (start,)).fetchone()
            if row is None or not isinstance(row[0], int) or row[0] <= start:
                raise ValueError(f"Missing or invalid function range at {start:#x}")
            end = row[0]
            name = f"{start:x}.asm"
            code_sha = hashlib.sha256(va(start, end - start)).hexdigest()
            disassemble(start, end, name)
            functions.append(dict(start=hex(start), end=hex(end), codeSha256=code_sha,
                                  disassembly=name))
    finally:
        connection.close()

    # Retained from the original capture script. These two helper snippets are
    # regenerated on request, but are not part of the 14-file publication payload.
    for start, end, name in [
        (0x452E83, 0x452EA8, "send-registration.asm"),
        (0x676A4F, 0x676AE1, "callback-switch.asm"),
    ]:
        disassemble(start, end, name)

    manifest = dict(
        elfSha256=elf_sha, functions=functions, dbStageTargets=stages,
        sendRegistrationType1Target=hex(callback),
        byteWitnesses={hex(address): expected for address, expected in WITNESSES.items()},
        verified=True, mode="static byte and objdump analysis only; no native execution",
    )
    (output / "EVIDENCE_MANIFEST.json").write_text(json.dumps(manifest, indent=2), encoding="utf-8")
    print("PASS: SHA, stage1, callback type1, 10 instruction-byte witnesses; saved 14 function ranges")


if __name__ == "__main__":
    main()
