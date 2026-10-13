#!/usr/bin/env python3
"""Read-only static ELF/objdump evidence and independent fixture verifier.

Does not load, execute, emulate, or communicate with GS, and does not read C#.
Requires Python 3 and GNU objdump. The ELF is the only external evidence input;
SOURCE_MAP.json and the two TSV fixtures travel with this candidate.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import struct
import subprocess

ELF_SHA256 = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf"
RANGES = [
    (0x5330C8, 0x5331AA, "indexed_selector_helper"),
    (0x5331AA, 0x53326C, "indexed_broadcast_helper"),
    (0x5317D4, 0x5318CD, "selector_caller"),
    (0x5318CE, 0x531FF5, "broadcast_caller"),
    (0x64C262, 0x64C3FF, "ordinary_packet_reference_only"),
    (0x52F964, 0x52FAB1, "cached_packet_reference_only"),
]
CALLER_INDICES = [0, 1, 3, 2, 4, 5, 6, 8, 7, 9, 10, 11, 12, 13, 14, 15, 16, 17]
TABLE_TYPES = [0x1E, 0x1F, 0x2C, 0x20, 0x21, 0x22, 0x23, 0x50, 0x3C,
               0x54, 0x55, 0x45, 0x52, 0x64, 0x66, 0x67, 0x80, 0x81]
# Exact text witnesses supplement, rather than replace, all-instruction matching.
# Whitespace and objdump's nearest-symbol decoration alone are normalized away.
WITNESSES = {
    0x5330DA: "movzx eax,BYTE PTR [rax+0x1bc]",
    0x5330E1: "cmp al,0x4", 0x5330E3: "jle 5330ef",
    0x5330E5: "mov eax,0x0", 0x5330EA: "jmp 5331a8",
    0x5330F2: "mov eax,DWORD PTR [rip+0x19624b0]",
    0x5330FA: "sub ecx,eax", 0x5330FE: "mov DWORD PTR [rbp-0x4],eax",
    0x533101: "cmp DWORD PTR [rbp-0x4],0x0", 0x533105: "js 533112",
    0x533107: "mov eax,DWORD PTR [rip+0x196249f]",
    0x53310D: "cmp DWORD PTR [rbp-0x4],eax", 0x533110: "jle 53311c",
    0x533112: "mov eax,0x0", 0x533117: "jmp 5331a8",
    0x533128: "movsxd rcx,ecx", 0x53312B: "add rcx,0xb0",
    0x533132: "mov WORD PTR [rax+rcx*2+0x8],dx",
    0x533142: "movsx eax,al", 0x533148: "mov eax,DWORD PTR [rbp-0x1c]",
    0x533154: "add rcx,0xd0", 0x53315B: "mov WORD PTR [rax+rcx*2+0x8],dx",
    0x53316B: "movsx eax,al", 0x533170: "lea ecx,[rax+0x1]",
    0x533173: "mov eax,DWORD PTR [rbp-0x20]",
    0x533186: "mov WORD PTR [rax+rcx*2+0x8],dx",
    0x533196: "lea edx,[rax+0x1]", 0x53319D: "mov BYTE PTR [rax+0x1bc],dl",
    0x5331A3: "mov eax,0x1", 0x5331A9: "ret",
    0x5331BC: "movzx eax,BYTE PTR [rax+0x1bc]",
    0x5331C3: "cmp al,0x4", 0x5331C5: "jle 5331d1",
    0x5331C7: "mov eax,0x0", 0x5331CC: "jmp 53326a",
    0x5331DD: "movsxd rcx,ecx", 0x5331E0: "add rcx,0xb8",
    0x5331E7: "mov WORD PTR [rax+rcx*2+0xc],dx",
    0x5331F7: "movsx eax,al", 0x5331FD: "mov edx,DWORD PTR [rbp-0xc]",
    0x533200: "mov rax,QWORD PTR [rip+0x195a781]",
    0x533207: "movsxd rdx,edx", 0x53320A: "mov eax,DWORD PTR [rax+rdx*4]",
    0x533216: "add rcx,0xd0", 0x53321D: "mov WORD PTR [rax+rcx*2+0x8],dx",
    0x53322D: "movsx eax,al", 0x533232: "lea ecx,[rax+0x1]",
    0x533235: "mov eax,DWORD PTR [rbp-0x10]",
    0x533248: "mov WORD PTR [rax+rcx*2+0x8],dx",
    0x533258: "lea edx,[rax+0x1]", 0x53325F: "mov BYTE PTR [rax+0x1bc],dl",
    0x533265: "mov eax,0x1", 0x53326B: "ret",
    0x53181D: "mov DWORD PTR [rbp-0x14],0x0",
    0x53183A: "movzx eax,WORD PTR [rax+rdx*2+0x8]",
    0x53183F: "movsx ebx,ax", 0x531842: "mov eax,DWORD PTR [rip+0x1963d6c]",
    0x531848: "add eax,DWORD PTR [rbp-0x14]",
    0x53185B: "call 4d483a", 0x531860: "cmp ebx,eax",
    0x531869: "mov eax,DWORD PTR [rip+0x1963d45]",
    0x531882: "call 4d483a", 0x531889: "mov eax,DWORD PTR [rip+0x1963d29]",
    0x53188F: "add eax,DWORD PTR [rbp-0x14]", 0x531898: "mov esi,ecx",
    0x53189D: "call 5330c8", 0x5318A2: "test eax,eax",
    0x5318A9: "jne 5318c5", 0x5318AB: "add DWORD PTR [rbp-0x14],0x1",
    0x5318AF: "mov eax,DWORD PTR [rip+0x1963d07]",
    0x5318B5: "cmp DWORD PTR [rbp-0x14],eax", 0x5318B8: "setl al",
    0x5318BD: "jne 531829",
    0x64C296: "sub eax,0x1", 0x64C29B: "shl eax,0x2",
    0x64C29E: "add eax,0xd", 0x64C2BE: "mov BYTE PTR [rax],0x34",
    0x64C2C4: "sub eax,0x1", 0x64C2CD: "mov DWORD PTR [rax+0x1],edx",
    0x64C2E3: "mov DWORD PTR [rdx+0x5],eax", 0x64C2EA: "add rax,0x9",
    0x64C312: "mov WORD PTR [rax],dx", 0x64C337: "mov WORD PTR [rax],dx",
    0x52F9EB: "mov BYTE PTR [rax],0x34", 0x52F9F2: "mov DWORD PTR [rax+0x1],0x50",
    0x52FA09: "mov DWORD PTR [rdx+0x5],eax", 0x52FA10: "add rax,0x9",
    0x52FA24: "mov rax,QWORD PTR [rip+0x195df5d]",
    0x52FA2E: "mov eax,DWORD PTR [rax+rdx*4]", 0x52FA37: "mov WORD PTR [rax],dx",
    0x52FA4C: "add rdx,0xb8", 0x52FA53: "movzx edx,WORD PTR [rax+rdx*2+0xc]",
    0x52FA5C: "mov WORD PTR [rax],dx", 0x52FA68: "cmp DWORD PTR [rbp-0x14],0x11",
    0x52FA6C: "setle al", 0x52FA95: "mov edx,0x51",
}


def require(condition, message):
    if not condition:
        raise ValueError(message)


def sha(raw):
    return hashlib.sha256(raw).hexdigest()


class Elf:
    def __init__(self, path):
        self.path = Path(path).resolve()
        self.raw = self.path.read_bytes()
        require(sha(self.raw) == ELF_SHA256, "Pinned original ELF SHA256 mismatch")
        require(self.raw[:6] == b"\x7fELF\x02\x01", "Expected little-endian ELF64")
        ph = struct.unpack_from("<Q", self.raw, 32)[0]
        entry_size, count = struct.unpack_from("<HH", self.raw, 54)
        self.segments = [struct.unpack_from("<IIQQQQQQ", self.raw, ph + i * entry_size)
                         for i in range(count)]
        sh = struct.unpack_from("<Q", self.raw, 40)[0]
        entry_size, count = struct.unpack_from("<HH", self.raw, 58)
        self.sections = [struct.unpack_from("<IIQQQQIIQQ", self.raw, sh + i * entry_size)
                         for i in range(count)]

    def read(self, va, size):
        for kind, flags, offset, address, physical, file_size, mem_size, alignment in self.segments:
            if kind == 1 and address <= va and va + size <= address + file_size:
                return self.raw[offset + va - address:offset + va - address + size]
        raise ValueError(f"Unmapped ELF file byte range {va:x}+{size}")

    def u32(self, va):
        return struct.unpack("<I", self.read(va, 4))[0]

    def relocation(self):
        found = []
        for section in self.sections:
            if section[1] != 4:  # SHT_RELA
                continue
            symbols = self.sections[section[6]]
            strings = self.sections[symbols[6]]
            for offset in range(section[4], section[4] + section[5], section[9]):
                target, info, addend = struct.unpack_from("<QQq", self.raw, offset)
                if target != 0x1E8D988:
                    continue
                symbol_index, kind = info >> 32, info & 0xFFFFFFFF
                symbol_offset = symbols[4] + symbol_index * symbols[9]
                symbol = struct.unpack_from("<IBBHQQ", self.raw, symbol_offset)
                name_offset = strings[4] + symbol[0]
                name = self.raw[name_offset:self.raw.index(b"\0", name_offset)].decode("ascii")
                require(kind == 6 and addend == 0, "Expected R_X86_64_GLOB_DAT with zero addend")
                require(symbol[4] == 0x1E95560 and symbol[5] == 72, "Type table symbol value/size mismatch")
                require(name == "_ZN16KPlayerSyncCheck13ms_eSyncTypesE", "Wrong type table symbol")
                found.append({"target": hex(target), "kind": kind, "kind_name": "R_X86_64_GLOB_DAT",
                              "addend": addend, "resolved": hex(symbol[4]), "symbol": name,
                              "symbol_size": symbol[5], "relocation_file_offset": hex(offset),
                              "symbol_file_offset": hex(symbol_offset),
                              "relocation_hex": self.raw[offset:offset + 24].hex(),
                              "symbol_hex": self.raw[symbol_offset:symbol_offset + 24].hex()})
        require(len(found) == 1, "Expected exactly one table GOT relocation")
        return found[0]


def normalize(instruction):
    return " ".join(instruction.split("#", 1)[0].split(" <", 1)[0].split())


def disassemble(elf, lo, hi):
    env = dict(os.environ, LC_ALL="C")
    output = subprocess.check_output(["objdump", "-d", "-w", "-M", "intel",
                                      f"--start-address={lo}", f"--stop-address={hi}",
                                      str(elf.path)], env=env, text=True)
    instructions, expected_va = [], lo
    for line in output.splitlines():
        match = re.match(r"\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\t(.*)", line)
        if not match:
            continue
        va, raw = int(match[1], 16), bytes.fromhex(match[2])
        require(va == expected_va, f"Instruction gap or overlap at {va:x}, expected {expected_va:x}")
        require(raw == elf.read(va, len(raw)), f"Instruction/ELF byte mismatch at {va:x}")
        require("(bad)" not in match[3] and ".byte" not in match[3], f"Undecoded instruction at {va:x}")
        instructions.append({"va": hex(va), "source_hex": raw.hex(), "instruction": normalize(match[3])})
        expected_va += len(raw)
    require(instructions and expected_va == hi, f"Incomplete function range {lo:x}..{hi:x}")
    return instructions


def branch_inventory(instructions):
    result = []
    boundaries = {int(row["va"], 16) for row in instructions}
    for row in instructions:
        mnemonic = row["instruction"].split()[0]
        if not (mnemonic.startswith("j") or mnemonic == "ret"):
            continue
        entry = dict(row)
        va, raw = int(row["va"], 16), bytes.fromhex(row["source_hex"])
        if mnemonic != "ret":
            target = int(row["instruction"].split()[1], 16)
            require(target in boundaries, f"Branch target is not in function {va:x}")
            entry["target"] = hex(target)
            entry["fallthrough"] = None if mnemonic == "jmp" else hex(va + len(raw))
        result.append(entry)
    return result


def direct_calls(instructions):
    result = []
    for row in instructions:
        raw = bytes.fromhex(row["source_hex"])
        if raw[:1] != b"\xe8":
            continue
        va = int(row["va"], 16)
        target = va + 5 + struct.unpack("<i", raw[1:])[0]
        require(row["instruction"] == f"call {target:x}", f"Bad E8 decode at {va:x}")
        result.append({"call_va": row["va"], "target": hex(target), "source_hex": raw.hex()})
    return result


def inspect_source(elf):
    functions, all_rows = [], {}
    for lo, hi, role in RANGES:
        instructions = disassemble(elf, lo, hi)
        raw = elf.read(lo, hi - lo)
        functions.append({"start": hex(lo), "end_exclusive": hex(hi), "role": role,
                          "byte_count": len(raw), "source_hex": raw.hex(), "source_sha256": sha(raw),
                          "instructions": instructions, "direct_calls": direct_calls(instructions)})
        all_rows.update({int(row["va"], 16): row for row in instructions})
    for va, instruction in WITNESSES.items():
        require(all_rows[va]["instruction"] == instruction, f"Semantic witness mismatch at {va:x}")
    # Decode the RIP displacements from the fresh instruction bytes, not comments.
    rip_refs = []
    for va, target in [(0x5330F2, 0x1E955A8), (0x533107, 0x1E955AC),
                       (0x533200, 0x1E8D988), (0x531842, 0x1E955B4),
                       (0x531869, 0x1E955B4), (0x531889, 0x1E955B8),
                       (0x5318AF, 0x1E955BC), (0x52FA24, 0x1E8D988)]:
        raw = bytes.fromhex(all_rows[va]["source_hex"])
        require(va + len(raw) + struct.unpack("<i", raw[-4:])[0] == target, f"Bad RIP target at {va:x}")
        rip_refs.append({"va": hex(va), "target": hex(target), "source_hex": raw.hex()})
    constants = []
    for va, value, meaning in [(0x1E955A8, 0x72, "helper selector base"),
                               (0x1E955AC, 10, "helper inclusive index limit"),
                               (0x1E955B4, 0x191, "caller getter base"),
                               (0x1E955B8, 0x72, "caller selector base"),
                               (0x1E955BC, 10, "caller exclusive loop limit")]:
        require(elf.u32(va) == value, f"Wrong ELF default at {va:x}")
        constants.append({"va": hex(va), "value_u32": value, "source_hex": elf.read(va, 4).hex(), "meaning": meaning})
    table_raw = elf.read(0x1E95560, 72)
    table = list(struct.unpack("<18I", table_raw))
    require(table == TABLE_TYPES, "Unexpected 18-DWORD type table")
    require(elf.read(0x1E8D988, 8) == bytes(8), "Unexpected on-disk GOT bytes")
    by_start = {int(row["start"], 16): row for row in functions}
    helper_branches = {hex(start): branch_inventory(by_start[start]["instructions"])
                       for start in [0x5330C8, 0x5331AA]}
    require([row["va"] for row in helper_branches["0x5330c8"]] ==
            [hex(v) for v in [0x5330E3, 0x5330EA, 0x533105, 0x533110, 0x533117, 0x5331A9]],
            "Selector-helper branch inventory mismatch")
    require([row["va"] for row in helper_branches["0x5331aa"]] ==
            [hex(v) for v in [0x5331C5, 0x5331CC, 0x53326B]], "Broadcast-helper branch inventory mismatch")
    selector_calls = [row for row in by_start[0x5317D4]["direct_calls"] if row["target"] == "0x5330c8"]
    require(len(selector_calls) == 1 and selector_calls[0]["call_va"] == "0x53189d", "Selector caller site mismatch")
    broadcast_rows = by_start[0x5318CE]["instructions"]
    calls = []
    for pos, row in enumerate(broadcast_rows):
        if row["instruction"] != "call 5331aa":
            continue
        # Every static helper call has mov esi,imm32 exactly two instructions before it.
        arg = broadcast_rows[pos - 2]
        raw = bytes.fromhex(arg["source_hex"])
        require(len(raw) == 5 and raw[0] == 0xBE, f"Missing fixed index at {row['va']}")
        index = struct.unpack("<I", raw[1:])[0]
        require(arg["instruction"] == f"mov esi,0x{index:x}", "Index argument decode mismatch")
        following = broadcast_rows[pos + 1:pos + 5]
        require([x["instruction"] for x in following[:3]] == ["test eax,eax", "sete al", "test al,al"],
                "Caller must inspect helper result")
        if index == 17:
            require(following[3]["instruction"] == "jmp 531fec", "Final index must unconditionally reach epilogue")
        else:
            require(following[3]["instruction"].startswith("jne "), "Caller must stop on helper failure")
        calls.append({"index": index, "argument_va": arg["va"], "argument_hex": raw.hex(),
                      "call_va": row["va"], "call_hex": row["source_hex"],
                      "result_branch_va": following[3]["va"], "result_branch": following[3]["instruction"],
                      "result_branch_meaning": "unconditional final epilogue" if index == 17 else "exit on zero return"})
    require([row["index"] for row in calls] == CALLER_INDICES, "Broadcast normal caller index order mismatch")
    return {"functions": functions, "helper_branches": helper_branches,
            "rip_references": rip_refs, "constants": constants,
            "table": {"va": "0x1e95560", "width_bits": 32, "count": 18,
                      "source_hex": table_raw.hex(), "source_sha256": sha(table_raw),
                      "types_u32": table},
            "got": {"va": "0x1e8d988", "on_disk_hex": elf.read(0x1E8D988, 8).hex(),
                    "relocation": elf.relocation()},
            "selector_caller": {"helper_call": selector_calls[0], "normal_indices": list(range(10)),
                                "normal_selectors": [hex(0x72 + i) for i in range(10)]},
            "broadcast_caller": {"normal_index_order": CALLER_INDICES, "helper_calls": calls},
            "semantic_witnesses": [all_rows[va] for va in sorted(WITNESSES)]}


def oracle_text(elf):
    """Closed-form address/table projection of verified instructions, not execution."""
    lines = ["function\tinput\tcache_offset\twire_type"]
    for index in range(elf.u32(0x1E955AC) + 1):
        selector = (elf.u32(0x1E955A8) + index) & 0xFFFFFFFF
        lines.append(f"5330c8\t{selector:08x}\t{0x168 + 2 * index:x}\t{selector & 0xFFFF:x}")
    for index, wire_type in enumerate(struct.unpack("<18I", elf.read(0x1E95560, 72))):
        lines.append(f"5331aa\t{index:08x}\t{0x17c + 2 * index:x}\t{wire_type & 0xFFFF:x}")
    return "\n".join(lines) + "\n"


def goldens_text(elf):
    """Independent serialization of source-proven written message fields only."""
    def packet(pairs):
        size = 9 + 4 * len(pairs)
        return struct.pack("<BII", 0x34, size - 1, 0x12345678) + b"".join(
            struct.pack("<HH", wire_type, value) for wire_type, value in pairs)
    ordinary = packet([(0x72, 0xBEEF), (0x7C, 0x1234), (0x2C, 0xFACE), (0x50, 0x8001), (0x3C, 0xFFFF)])
    values = [0x9000 + i for i in range(18)]
    for index, value in [(0, 0x1234), (2, 0xFACE), (7, 0x8001), (8, 0xFFFF)]:
        values[index] = value
    types = struct.unpack("<18I", elf.read(0x1E95560, 72))
    cached = packet([(wire_type & 0xFFFF, value) for wire_type, value in zip(types, values)])
    require(len(ordinary) == 29 and len(cached) == 81, "Golden packet length mismatch")
    return "name\thex\nordinary\t" + ordinary.hex() + "\ncached18\t" + cached.hex() + "\n"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--elf", type=Path, required=True)
    args = parser.parse_args()
    root = Path(__file__).resolve().parent
    fixtures = root.parent.parent / "tests" / "GsIndexedAttributeHelpers"
    manifest = json.loads((root / "SOURCE_MAP.json").read_text())
    require(manifest["source_elf_sha256"] == ELF_SHA256, "Manifest pin mismatch")
    elf = Elf(args.elf)
    snapshot = inspect_source(elf)
    require(snapshot == manifest["snapshot"], "SOURCE_MAP static evidence mismatch")
    for name, expected in [("oracle.tsv", oracle_text(elf)), ("goldens.tsv", goldens_text(elf))]:
        actual = (fixtures / name).read_text()
        require(actual == expected, f"Independent ELF-derived {name} mismatch")
        require(sha(actual.encode()) == manifest["fixtures"][name]["sha256"], f"Fixture SHA256 mismatch: {name}")
    print(json.dumps({"result": "PASS", "mode": "static source bytes, fresh disassembly, table projection; no GS execution/emulation",
                      "primary_functions": 4, "primary_source_bytes": sum(row[1] - row[0] for row in RANGES[:4]),
                      "packet_reference_functions": 2, "packet_reference_source_bytes": sum(row[1] - row[0] for row in RANGES[4:]),
                      "instructions_checked": sum(len(row["instructions"]) for row in snapshot["functions"]),
                      "helper_branch_or_return_instructions": sum(len(v) for v in snapshot["helper_branches"].values()),
                      "semantic_witnesses": len(WITNESSES), "caller_helper_call_sites": 19,
                      "type_table_dwords": 18, "oracle_rows": 29, "golden_lengths": [29, 81]}, indent=2))


if __name__ == "__main__":
    main()
