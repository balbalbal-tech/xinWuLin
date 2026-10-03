#!/usr/bin/env python3
"""Verify read-only ELF witnesses and original configuration bytes; never execute GS."""
import argparse
import base64
import hashlib
import json
from pathlib import Path


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("elf", type=Path)
    args = parser.parse_args()
    here = Path(__file__).parent
    witness = json.loads((here / "evidence/elf-witness.json").read_text())
    data = args.elf.read_bytes()
    if hashlib.sha256(data).hexdigest() != witness["elf_sha256"]:
        raise ValueError("ELF fingerprint mismatch")
    for record in witness["functions"] + witness["strings"]:
        expected = bytes.fromhex(record["hex"])
        begin = record["file_offset"]
        if data[begin:begin + len(expected)] != expected:
            raise ValueError("Changed source bytes at " + record["address"])
    source = json.loads((here / "evidence/server-package-source.json").read_text())
    raw = base64.b64decode(source["raw_base64"])
    if hashlib.sha256(raw).hexdigest() != source["sha256"]:
        raise ValueError("source config SHA256 mismatch")
    if hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() != source["git_blob_sha1"]:
        raise ValueError("source config Git blob mismatch")
    print(f'{len(witness["functions"])} code ranges, {len(witness["strings"])} strings, original config bytes verified')


if __name__ == "__main__":
    main()
