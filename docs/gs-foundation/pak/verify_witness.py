#!/usr/bin/env python3
"""Check exact recovered instruction bytes; read the original ELF only as data."""
import argparse
import hashlib
import json
from pathlib import Path


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("elf", type=Path)
    args = parser.parse_args()
    evidence = json.loads((Path(__file__).parent / "evidence/elf-witness.json").read_text())
    data = args.elf.read_bytes()
    if hashlib.sha256(data).hexdigest() != evidence["elf_sha256"]:
        raise ValueError("ELF is not the pinned decoder-verified input")
    for item in evidence["functions"]:
        start = item["file_offset"]
        actual = data[start:start + item["size"]]
        if actual.hex() != item["hex"]:
            raise ValueError("Changed instruction range: " + item["address"])
    print(f'{len(evidence["functions"])} exact instruction ranges verified; ELF never executed')


if __name__ == "__main__":
    main()
