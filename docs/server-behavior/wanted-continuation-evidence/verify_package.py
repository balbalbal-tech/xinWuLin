#!/usr/bin/env python3
"""Read-only finite artifact/source checks; original GS is never executed."""
import argparse
import hashlib
import json
from pathlib import Path
import struct


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--elf", type=Path)
    args = parser.parse_args()
    root = Path(__file__).resolve().parent

    def local(name):
        p = (root / name).resolve()
        p.relative_to(root)
        if not p.is_file():
            raise ValueError("missing artifact: " + name)
        return p

    manifest = json.loads(local("ARTIFACT_FILES.json").read_text())
    for item in manifest["files"]:
        b = local(item["path"]).read_bytes()
        assert len(b) == item["bytes"], item["path"]
        assert hashlib.sha256(b).hexdigest() == item["sha256"], item["path"]
    sources = json.loads(local("SOURCE_CATALOG.json").read_text())["sources"]
    for item in sources:
        b = local(item["artifactPath"]).read_bytes()
        assert len(b) == item["bytes"]
        assert hashlib.sha256(b).hexdigest() == item["sha256"], item["path"]
        assert hashlib.sha1(b"blob " + str(len(b)).encode() + b"\0" + b).hexdigest() == item["gitBlob"], item["path"]

    elf_checks = 0
    if args.elf is not None:
        data = args.elf.read_bytes()
        assert len(data) == 26589960
        assert hashlib.sha256(data).hexdigest() == "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf"
        assert data[:6] == b"\x7fELF\x02\x01"
        phoff = struct.unpack_from("<Q", data, 32)[0]
        phsize, phnum = struct.unpack_from("<HH", data, 54)
        segments = []
        for i in range(phnum):
            kind, flags, offset, va, pa, size, memsize, alignment = struct.unpack_from("<IIQQQQQQ", data, phoff + i * phsize)
            if kind == 1:
                segments.append((va, size, offset))

        def number(n):
            return int(n, 0) if isinstance(n, str) else n

        def at_va(va, size):
            va = number(va)
            for base, length, offset in segments:
                if base <= va and va + size <= base + length:
                    return data[offset + va - base:offset + va - base + size]
            raise ValueError("unmapped finite range")

        for section in ("death-context", "item-reward-api", "inventory-count-delete"):
            proof = json.loads(local(section + "/evidence-manifest.json").read_text())
            for item in proof["ranges"]:
                count = item.get("bytes", item.get("length"))
                offset = number(item.get("file_offset", item.get("fileOffset")))
                b = data[offset:offset + count]
                assert hashlib.sha256(b).hexdigest() == item["sha256"], item["name"]
                va = item.get("start_va", item.get("startVA"))
                assert at_va(va, count) == b, item["name"]
                raw = item.get("raw_file")
                if raw:
                    assert local(section + "/" + raw).read_bytes() == b
                elf_checks += 1
            for item in proof.get("registration", []):
                b = bytes.fromhex(item["hex"])
                assert at_va(item["pairVA"], len(b)) == b, item["name"]
                elf_checks += 1
            for item in proof.get("constants", []):
                b = bytes.fromhex(item["hex"])
                assert at_va(item["va"], len(b)) == b, item["name"]
                elf_checks += 1
    print(json.dumps({"success": True, "artifactFiles": len(manifest["files"]), "sourceFiles": len(sources),
                      "finiteElfChecks": elf_checks, "originalExecuted": False, "filesWritten": False}))


if __name__ == "__main__":
    main()
