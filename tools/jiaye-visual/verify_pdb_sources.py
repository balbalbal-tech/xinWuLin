"""Read-only PE/portable-PDB linkage and embedded source-checksum verification.

This reads metadata; it never executes an assembly. External/generated documents
without physical project files are listed separately rather than read elsewhere.
"""
from pathlib import Path
import argparse
import hashlib
import json
import struct
import uuid

ROOT = Path(__file__).resolve().parents[2]


def u16(data, at):
    return struct.unpack_from("<H", data, at)[0]


def u32(data, at):
    return struct.unpack_from("<I", data, at)[0]


def compressed(data, at):
    first = data[at]
    if first < 0x80:
        return first, at + 1
    if first < 0xC0:
        return ((first & 0x3F) << 8) | data[at + 1], at + 2
    if first < 0xE0:
        return ((first & 0x1F) << 24) | (data[at + 1] << 16) | (data[at + 2] << 8) | data[at + 3], at + 4
    raise ValueError("invalid_compressed_metadata_integer")


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--dll", type=Path, required=True)
    p.add_argument("--pdb", type=Path, required=True)
    p.add_argument("--output", type=Path, required=True)
    args = p.parse_args()
    dll, pdb = args.dll.read_bytes(), args.pdb.read_bytes()
    assert pdb[:4] == b"BSJB", "portable_pdb_signature"
    at = (16 + u32(pdb, 12) + 3) & ~3
    stream_count = u16(pdb, at + 2)
    at += 4
    streams, stream_offsets = {}, {}
    for _ in range(stream_count):
        offset, size = u32(pdb, at), u32(pdb, at + 4)
        end = pdb.index(b"\0", at + 8)
        name = pdb[at + 8:end].decode("ascii")
        streams[name] = pdb[offset:offset + size]
        stream_offsets[name] = offset
        at = (end + 4) & ~3
    pdb_id = streams["#Pdb"][:20]
    table = streams["#~"]
    heap_sizes = table[6]
    valid = struct.unpack_from("<Q", table, 8)[0]
    at = 24
    rows = {}
    for i in range(64):
        if valid & (1 << i):
            rows[i] = u32(table, at)
            at += 4
    assert all(i >= 48 for i in rows), "portable_pdb_debug_tables_only"
    blob_size, guid_size = (4 if heap_sizes & 4 else 2), (4 if heap_sizes & 2 else 2)
    blobs, guids = streams["#Blob"], streams["#GUID"]

    def index(size):
        nonlocal at
        value = u32(table, at) if size == 4 else u16(table, at)
        at += size
        return value

    def blob(i):
        length, start = compressed(blobs, i)
        return blobs[start:start + length]

    documents, generated = [], []
    for _ in range(rows[48]):
        name_id, algorithm_id, hash_id, _language = index(blob_size), index(guid_size), index(blob_size), index(guid_size)
        name = blob(name_id)
        cursor, parts = 1, []
        while cursor < len(name):
            part, cursor = compressed(name, cursor)
            parts.append(blob(part).decode("utf-8"))
        path = chr(name[0]).join(parts)
        algorithm = str(uuid.UUID(bytes_le=guids[(algorithm_id - 1) * 16:algorithm_id * 16]))
        expected = blob(hash_id).hex()
        physical = Path(path)
        if not physical.is_absolute():
            physical = ROOT / physical
        physical = physical.resolve()
        if ROOT not in physical.parents or not physical.is_file():
            generated.append({"name": Path(path).name, "checksum": expected, "algorithmGuid": algorithm, "scope": "external_or_generated_document_not_read"})
            continue
        raw = physical.read_bytes()
        digest = hashlib.sha256(raw).hexdigest() if algorithm == "8829d00f-11b8-4213-878b-770e8597ac16" else hashlib.sha1(raw).hexdigest() if algorithm == "ff1816ec-aa5e-4d10-87f7-6f4963833460" else None
        assert digest is not None, "unsupported_pdb_source_hash_algorithm"
        documents.append({"path": physical.relative_to(ROOT).as_posix(), "bytes": len(raw), "pdbChecksum": expected, "currentChecksum": digest, "matches": digest == expected})

    pe = u32(dll, 0x3C)
    assert dll[pe:pe + 4] == b"PE\0\0", "pe_signature"
    sections, optional_size = u16(dll, pe + 6), u16(dll, pe + 20)
    optional = pe + 24
    directories = optional + (112 if u16(dll, optional) == 0x20B else 96)
    debug_rva, debug_size = u32(dll, directories + 48), u32(dll, directories + 52)

    def offset(rva):
        for i in range(sections):
            section = optional + optional_size + i * 40
            virtual_size, virtual_address, raw_size, raw_pointer = [u32(dll, section + n) for n in (8, 12, 16, 20)]
            if virtual_address <= rva < virtual_address + max(virtual_size, raw_size):
                return raw_pointer + rva - virtual_address
        raise ValueError("debug_directory_rva_unmapped")

    debug = offset(debug_rva)
    linked = False
    checksum_linked = False
    normalized_pdb = bytearray(pdb)
    normalized_pdb[stream_offsets["#Pdb"]:stream_offsets["#Pdb"] + 20] = bytes(20)
    deterministic_checksum = hashlib.sha256(normalized_pdb).hexdigest()
    for i in range(debug_size // 28):
        entry = debug + i * 28
        if u32(dll, entry + 12) == 19:
            payload, size = u32(dll, entry + 24), u32(dll, entry + 16)
            checksum = dll[payload:payload + size]
            checksum_linked = checksum[:7] == b"SHA256\0" and checksum[7:].hex() == deterministic_checksum
        if u32(dll, entry + 12) != 2:
            continue
        payload = u32(dll, entry + 24)
        assert dll[payload:payload + 4] == b"RSDS", "codeview_signature"
        linked = dll[payload + 4:payload + 20] == pdb_id[:16] and u32(dll, payload + 20) == 1
    mismatches = [d for d in documents if not d["matches"]]
    result = {"success": linked and checksum_linked and not mismatches, "scope": "Current source bytes checked against compiler-embedded portable-PDB checksums, with PE CodeView and deterministic PDB SHA256 checksum linkage. Only the20-byte PDB content-ID field is zeroed for the deterministic checksum. This is not an execution-time pre/post snapshot.",
              "dll": {"path": args.dll.resolve().relative_to(ROOT).as_posix(), "sha256": hashlib.sha256(dll).hexdigest()},
              "pdb": {"path": args.pdb.resolve().relative_to(ROOT).as_posix(), "sha256": hashlib.sha256(pdb).hexdigest(), "codeViewLinked": linked,
                      "peDeterministicChecksumVerified": checksum_linked, "deterministicChecksum": deterministic_checksum},
              "physicalProjectDocuments": len(documents), "documents": documents, "unmaterializedGeneratedDocuments": generated, "mismatches": mismatches}
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(result, indent=2) + "\n")
    print(json.dumps({"success": result["success"], "codeViewLinked": linked, "peDeterministicChecksumVerified": checksum_linked, "physicalProjectDocuments": len(documents), "unmaterializedGeneratedDocuments": len(generated), "mismatches": len(mismatches)}))
    return 0 if result["success"] else 1


if __name__ == "__main__":
    raise SystemExit(main())
