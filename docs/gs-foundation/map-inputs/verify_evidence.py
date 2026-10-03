#!/usr/bin/env python3
"""Verify original bytes and forensic reports; execute neither GS nor stored scripts."""
import argparse
import hashlib
import importlib.util
import json
from pathlib import Path
import struct
import sys


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--elf", type=Path, required=True)
    parser.add_argument("--maps", type=Path, required=True)
    parser.add_argument("--pak-reader", type=Path, required=True)
    args = parser.parse_args()
    root = Path(__file__).parent / "evidence"
    witness = json.loads((root / "elf-witness.json").read_text())
    data = args.elf.read_bytes()
    if hashlib.sha256(data).hexdigest() != witness["elf_sha256"]:
        raise ValueError("ELF identity mismatch")
    for record in witness["functions"] + witness["strings"]:
        raw = bytes.fromhex(record["hex"]); offset = record["file_offset"]
        if data[offset:offset + len(raw)] != raw:
            raise ValueError("ELF witness mismatch at " + record["address"])
    # Only import the exact already-reviewed, frozen local Python reader.
    reader = args.pak_reader.read_bytes()
    if hashlib.sha256(reader).hexdigest() != "56ffb28fcc285402518cc9c696f62b8746bfd1085ee699efd34e21faf2c8eca3":
        raise ValueError("Pak reader is not the reviewed frozen implementation")
    spec = importlib.util.spec_from_file_location("verified_gs_pak", args.pak_reader)
    module = importlib.util.module_from_spec(spec); sys.modules[spec.name] = module
    spec.loader.exec_module(module)
    pak = module.PakArchive.open(args.maps)
    if hashlib.sha256(pak.data).hexdigest() != "97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585":
        raise ValueError("maps_s.pak fingerprint mismatch")
    candidates = json.loads((root / "quanzhou-regions.json").read_text())
    npcs = json.loads((root / "quanzhou-fixed-npcs.json").read_text())
    digest = hashlib.sha256(); npc_digest = hashlib.sha256(); found = absent = 0
    cached = {}
    for item in candidates:
        path = bytes.fromhex(item["pathHex"]); file_id = module.filename_hash(path)
        if f"{file_id:08x}" != item["fileId"]:
            raise ValueError("path hash mismatch")
        entry = pak.by_id.get(file_id)
        digest.update(struct.pack("<iiIB", item["X"], item["Y"], file_id, int(entry is not None)))
        if entry is None:
            absent += 1
            if item["status"] != "AbsentRegionMember": raise ValueError("missing-member status mismatch")
            continue
        found += 1; raw = pak.extract(entry); cached[file_id] = raw
        actual = hashlib.sha256(raw).digest(); digest.update(actual)
        if actual.hex() != item["sha256"] or len(raw) != item["bytes"]:
            raise ValueError("member content identity mismatch")
    for npc in npcs:
        raw = cached[int(npc["sourceFileId"], 16)]; offset = npc["FileOffset"]
        record = bytes.fromhex(npc["raw80Hex"]); script = bytes.fromhex(npc["scriptPayloadHex"])
        if raw[offset:offset + 80] != record or raw[offset + 80:offset + 80 + len(script)] != script:
            raise ValueError("NPC source-byte witness mismatch")
        if struct.unpack_from("<ii", record, 64) != (npc["GsPositionX"], npc["GsPositionY"]):
            raise ValueError("NPC coordinate witness mismatch")
        if struct.unpack_from("<H", record, 78)[0] != len(script):
            raise ValueError("NPC script length mismatch")
        npc_digest.update(record + script)
    if (len(candidates), found, absent, len(npcs)) != (540, 301, 239, 38):
        raise ValueError("census mismatch")
    if digest.hexdigest() != "400721dd1e676f206832a698e69f6e5ba192731911d6a7a71ec1d47013b2121c":
        raise ValueError("candidate digest mismatch")
    if npc_digest.hexdigest() != "1e284d7c516a527de429cbada69a7003d1fc664af80a023981670d5d10731391":
        raise ValueError("NPC digest mismatch")
    print("14 ELF ranges/16 strings; 540 paths/301 members/239 absences; 38 raw NPC records verified")


if __name__ == "__main__":
    main()
