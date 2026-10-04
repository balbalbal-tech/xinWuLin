#!/usr/bin/env python3
"""Bounded original-ELF proof for PlayerCohort875a8; never execute GS code.

The parent normal destructor is decoded below, including every returning-path
instruction, jump, direct store and call. Its callees' transitive footprints and
LSDA/throwing behavior are deliberately not inferred from this inventory.
Negative tests use in-memory read/relocation overlays after original SHA checking;
the original ELF, production files and the audit inputs are never modified.
"""
from __future__ import annotations

import argparse
import copy
import hashlib
import importlib.util
import json
import re
import subprocess
import sys
from pathlib import Path

sys.dont_write_bytecode = True
ROOT = Path(__file__).resolve().parents[2]
EVIDENCE = ROOT / "docs/gs-foundation/player-cohort-875a8/evidence"
PIN = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf"
spec = importlib.util.spec_from_file_location("cohort_elf_reader", ROOT / "tools/gs_network/verify_elf.py")
reader = importlib.util.module_from_spec(spec)
spec.loader.exec_module(reader)
Elf = reader.Elf


def require(ok, message):
    if not ok:
        raise ValueError(message)


def number(value):
    return int(value, 0) if isinstance(value, str) else value


def signed(raw):
    return int.from_bytes(raw, "little", signed=True)


def load_evidence():
    adjacent = json.loads((EVIDENCE / "adjacent-audit.json").read_text())
    parent = json.loads((EVIDENCE / "parent-cleanup-audit.json").read_text())
    require(adjacent["source"]["sha256"] == parent["elfSha256"] == PIN, "evidence ELF identity")
    require(len(adjacent["staticSpans"]) == 35 and len(parent["functions"]) == 8, "complete span inventory")
    return adjacent, parent


def spans(adjacent, parent):
    return adjacent["staticSpans"] + parent["functions"]


def instruction_map(adjacent, parent):
    result = {}
    for span in spans(adjacent, parent):
        for item in span["instructions"]:
            site = number(item["site"])
            require(site not in result or result[site]["hex"] == item["hex"], "overlapping instruction disagreement")
            result[site] = item
    return result


def relative(site, raw):
    """Decode only the explicit rel8/rel32 control transfers in this proof."""
    if len(raw) == 5 and raw[0] in (0xe8, 0xe9):
        return ("call" if raw[0] == 0xe8 else "jmp", site + 5 + signed(raw[1:]))
    if len(raw) == 2 and raw[0] == 0xeb:
        return "jmp", site + 2 + signed(raw[1:])
    if len(raw) == 2 and 0x70 <= raw[0] <= 0x7f:
        return "conditional", site + 2 + signed(raw[1:])
    if len(raw) == 6 and raw[0] == 0x0f and 0x80 <= raw[1] <= 0x8f:
        return "conditional", site + 6 + signed(raw[2:])
    return None


def check_call(elf, site, target):
    site, target = number(site), number(target)
    require(relative(site, elf.read(site, 5)) == ("call", target), f"relative call target {site:x}")


def check_spans(elf, adjacent, parent):
    calls = set()
    branches = set()
    for span in spans(adjacent, parent):
        start, end = number(span["start"]), number(span["endExclusive"])
        raw = elf.read(start, end - start)
        require(raw.hex() == span.get("bytesHex", span.get("hex")), f"complete span bytes {start:x}")
        require(hashlib.sha256(raw).hexdigest() == span["sha256"], f"complete span hash {start:x}")
        require(span.get("byteCount", end - start) == end - start, "span byte count")
        cursor, observed_calls = start, []
        for ins in span["instructions"]:
            site, encoded = number(ins["site"]), bytes.fromhex(ins["hex"])
            require(site == cursor and bool(encoded), f"instruction coverage {cursor:x}")
            require(elf.read(site, len(encoded)) == encoded, f"instruction bytes {site:x}")
            cursor += len(encoded)
            decoded = relative(site, encoded)
            mnemonic = ins["operation"].split()[0]
            if mnemonic == "call" or mnemonic.startswith("j"):
                require(decoded is not None, f"undecoded control transfer {site:x}")
            if decoded:
                kind, target = decoded
                expected_kind = "call" if mnemonic == "call" else "jmp" if mnemonic == "jmp" else "conditional"
                require(kind == expected_kind, f"control transfer kind {site:x}")
                require(target == int(ins["operation"].split()[1], 16), f"encoded branch/call destination {site:x}")
                if kind == "call":
                    calls.add((site, target))
                    observed_calls.append((site, target))
                else:
                    branches.add((site, target))
        require(cursor == end, f"complete instruction coverage {start:x}")
        if "directCalls" in span:
            require(observed_calls == [(number(c["site"]), number(c["entry"])) for c in span["directCalls"]],
                    f"complete direct-call inventory {start:x}")
    for group in (parent["callWitnesses"], parent["constructorEhDirectCalls"],
                  parent["parentCleanupAllDirectCalls"], parent["normalParentCleanup"]["calls"]):
        for call in group:
            check_call(elf, call["site"], call["target"])
            require(elf.read(call["site"], 5).hex() == call["hex"], "call witness bytes")
    # The inventories are compared with the entire constructor EH tail and destructor,
    # including unvisited landing pads, without calling those paths normal behavior.
    for lo, hi, items in ((0x4d9c6c, 0x4da29c, parent["constructorEhDirectCalls"]),
                          (0x4da29c, 0x4dacd6, parent["parentCleanupAllDirectCalls"])):
        expected = {(c["site"], c["target"]) for c in items}
        require({c for c in calls if lo <= c[0] < hi} == expected, "full direct EH/cleanup call inventory")
    return calls, branches


def read_fdes(path):
    frames = subprocess.check_output(["readelf", "-wf", str(path)], text=True)
    return {(int(lo, 16), int(hi, 16)) for lo, hi in re.findall(r"pc=([0-9a-f]+)\.\.([0-9a-f]+)", frames)}


def check_fdes(elf, adjacent, parent, bounds):
    checked = set()
    for span in parent["functions"]:
        pair = span["start"], span["endExclusive"]
        require(pair in bounds, f"exact parent FDE {pair[0]:x}")
        checked.add(pair)
    for span in adjacent["staticSpans"]:
        lo, hi = number(span["start"]), number(span["endExclusive"])
        if span["label"] == "player-normal-calls":
            require(lo == 0x4d92dd and hi == 0x4d9301 and (0x4d9010, 0x4da29c) in bounds,
                    "caller slice enclosing FDE")
            continue
        parts = sorted((a, z) for a, z in bounds if lo <= a < z <= hi)
        require(parts and parts[0][0] == lo, f"component FDE start {lo:x}")
        cursor = lo
        for a, z in parts:
            require(a >= cursor, "overlapping component FDEs")
            gap = elf.read(cursor, a - cursor) if a != cursor else b""
            require(gap in (b"", b"\x90", b"\x66\x90"), f"unproved merged-span gap {cursor:x}")
            cursor = z
            checked.add((a, z))
        tail = elf.read(cursor, hi - cursor) if hi != cursor else b""
        if cursor == 0x4f6ad4 and hi == 0x4f6ad6:
            # The input audit captured a two-byte next-function prefix. The REX
            # byte is not a complete instruction and has no semantic claim here.
            require(tail == bytes.fromhex("5548") and any(a == cursor and z > hi for a, z in bounds),
                    "bounded next-function prefix")
        else:
            require(tail in (b"", b"\x90", b"\x66\x90"), f"unproved merged-span tail {cursor:x}")
    return checked


def decode_store(raw):
    """Decode the proof's rax-based immediate or rdx-to-memory stores."""
    width = 8 if raw[:1] == b"\x48" else 4
    p = 1 if width == 8 else 0
    require(len(raw) >= p + 2 and raw[p] in (0xc7, 0x89), "store opcode")
    opcode, modrm = raw[p:p + 2]
    require(modrm & 7 == 0 and modrm >> 6 != 3, "store base must be rax")
    require((modrm >> 3) & 7 == (0 if opcode == 0xc7 else 2), "store value register")
    size = (0, 1, 4)[modrm >> 6]
    p += 2
    offset = signed(raw[p:p + size]) if size else 0
    p += size
    value = signed(raw[p:p + 4]) if opcode == 0xc7 else "rdx"
    require(len(raw) == p + (4 if opcode == 0xc7 else 0), "store exact length")
    return offset, width, value


def raw_instruction(elf, instructions, site):
    require(site in instructions, f"missing instruction boundary {site:x}")
    return elf.read(site, len(bytes.fromhex(instructions[site]["hex"])))


def check_writes(elf, adjacent, parent):
    instructions = instruction_map(adjacent, parent)
    for member in adjacent["members"]:
        require(len(member["normalWrites"]) == member["normalSourceWriteCount"], "normal write count")
        for write in member["normalWrites"]:
            site = number(write["site"])
            raw = raw_instruction(elf, instructions, site)
            offset, width, value = number(write["offset"]), write["width"], write["value"]
            if site in (0xa83393, 0xa833a9):
                check_call(elf, site, 0x44b268)
                count_site = 0xa83386 if site == 0xa83393 else 0xa8339c
                require(elf.read(count_site, 13) == b"\xba" + width.to_bytes(4, "little") + bytes.fromhex("be000000004889c7"),
                        "memset width, fill and destination register")
                require(offset == (0x260 if site == 0xa83393 else 0) and value == 0 and write["kind"] == "scalar",
                        "memset write interval")
                require(elf.read(0xa83380, 6) == bytes.fromhex("480560020000"), "tail memset offset")
                continue
            base = 0
            if 0x9c1000 <= site < 0x9c1900:
                base = 0x1b8
            elif 0xa8cc2c <= site < 0xa8cc69:
                base = 0x238
            elif 0xa8cc6a <= site < 0xa8cc9b or 0xa8c740 <= site < 0xa8c761:
                base = 0x250
            elif 0x4f98b4 <= site < 0x4f98f1:
                base = 0x18
            local, actual_width, actual_value = decode_store(raw)
            require((local + base, actual_width) == (offset, width), f"write offset/width {site:x}")
            if write["kind"] == "scalar":
                require(actual_value == value == 0, f"zero write {site:x}")
            else:
                require(actual_value == "rdx" and width == 8, f"typed pointer write {site:x}")
            if write["kind"] == "selfReference":
                if base == 0x1b8:
                    require(elf.read(site - 8, 8) == bytes.fromhex("488d5008488b45f8") and value == 0x1c0,
                            "tree self-reference source")
                else:
                    require(value == 0x250 and elf.read(site - 8, 8) == bytes.fromhex("488b55f8488b45f8"),
                            "circular self-reference source")


def intervals(indices):
    result = []
    for value in sorted(indices):
        if result and result[-1][1] == value:
            result[-1][1] += 1
        else:
            result.append([value, value + 1])
    return result


def check_unknown_bounds(adjacent, parent):
    expected_members = ((0x90be8, 0x29c, [[0x168, 0x1c0], [0x1c4, 0x1c8], [0x1e8, 0x238]], 63),
                        (0x90e88, 0x40, [[0x34, 0x38]], 8))
    require(len(adjacent["members"]) == 2, "member inventory")
    for member, (offset, extent, unknown, count) in zip(adjacent["members"], expected_members):
        require(number(member["playerOffset"]) == offset and number(member["representedMinimumExtent"]) == extent,
                "member represented extent")
        require(member["nativeSize"] is None and member["exactEnclosingClassName"] is None, "unproved native identity or sizeof")
        require(member["normalSourceWriteCount"] == count, "complete ordered write count")
        known = {}
        for write in member["normalWrites"]:
            start, size = number(write["offset"]), write["width"]
            require(0 <= start < start + size <= extent, "write outside represented extent")
            known.update((i, write["kind"]) for i in range(start, start + size))
        actual = intervals(set(range(extent)) - set(known))
        require(actual == unknown == [[number(a), number(z)] for a, z in member["unknownIntervalsHalfOpen"]],
                "unknown byte intervals widened or filled")
        expected_counts = {"scalarZero": sum(v == "scalar" for v in known.values()),
                           "unknownWithinMinimumExtent": extent - len(known)}
        for key, kind in (("functionIdentity", "functionIdentity"), ("selfReference", "selfReference")):
            if any(v == kind for v in known.values()):
                expected_counts[key] = sum(v == kind for v in known.values())
        require(member["knownByteCounts"] == expected_counts, "typed known-byte counts")
        require(member["freshCleanupSourceWrites"] == [] and member["freshCleanupAllocationReleases"] == 0,
                "fresh cleanup claim changed")
    first = adjacent["members"][0]
    require(number(first["nextMemberBoundaryDistance"]) == 0x2a0 and
            [[number(a), number(z)] for a, z in first["unknownUntilNextMember"]] == [[0x29c, 0x2a0]],
            "adjacent placement gap is unknown")
    facts = parent["construction875a8"]
    expected = {"sourceEntry": 0x4f367a, "playerOffset": 0x875a8, "clearSize": 0x2588,
                "clearOffsets": [0, 0x2588, 0x4b10, 0x7098], "tailDwordOffset": 0x9620,
                "representedExtent": 0x9624, "nextInitializerOffset": 0x90be8, "unknownPlacementGap": 0x1c,
                "allocatingOrExternalHostCalls": []}
    require(all(facts[k] == v for k, v in expected.items()), "875a8 clear bounds / unknown placement gap")
    require(facts["playerOffset"] + facts["representedExtent"] + facts["unknownPlacementGap"] == facts["nextInitializerOffset"],
            "875a8 placement arithmetic")


def check_identities(elf, adjacent, parent):
    instructions = instruction_map(adjacent, parent)
    identities = adjacent["members"][0]["functionIdentities"]
    require(len(identities) == 22 and adjacent["members"][1].get("functionIdentities", []) == [], "22 exact identities")
    for slot, identity in enumerate(identities):
        site, got = number(identity["loadSite"]), number(identity["got"])
        raw = elf.read(site, 7)
        require(raw[:3] == bytes.fromhex("488b15") and site + 7 + signed(raw[3:]) == got, "GOT RIP load")
        relocation = elf.relocations.get(got)
        require(relocation is not None and relocation["type"] == 6 and relocation["addend"] == 0 and
                relocation["symbolType"] == 2 and relocation["address"] == number(identity["target"]) and
                relocation["symbol"] == identity["symbol"], "exact GOT function relocation")
        require(identity["type"] == "R_X86_64_GLOB_DAT" and identity["addend"] == "0" and
                identity["slot"] == slot and number(identity["offset"]) == 16 * slot and identity["nativeCallable"] is False,
                "non-callable identity metadata")
        write_site = number(identity["writeSite"])
        require(write_site == site + 7 and decode_store(raw_instruction(elf, instructions, write_site)) == (16 * slot, 8, "rdx"),
                "GOT identity-to-slot store")
        write = next(w for w in adjacent["members"][0]["normalWrites"] if number(w["site"]) == write_site)
        require(number(write["value"]) == number(identity["target"]), "identity write target")
    require(len({number(x["got"]) for x in identities}) == 22, "duplicate GOT identity")


def normalized_calls(elf, start, end, instructions):
    raw = bytearray(elf.read(start, end - start))
    for site, ins in instructions.items():
        if start <= site < end and ins["operation"].split()[0] == "call":
            require(raw[site - start] == 0xe8, "reuse call opcode")
            raw[site - start + 1:site - start + 5] = bytes(4)
    return bytes(raw)


def check_tree_reuse(elf, adjacent, parent):
    proof = adjacent["reusePlan"]["unchangedTreeRepresentation"]
    require(number(proof["sourceEntry"]) == 0x9ba724 and number(proof["reusedRepresentationEntry"]) == 0x4f3ebe and
            proof["sourceDoesNotCallReusedRepresentationEntry"] is True and proof["exactSourceTreeValueTypeClaimed"] is False,
            "separate source / representation identity")
    instructions = instruction_map(adjacent, parent)
    for a, z, b, y in ((0x9ba724, 0x9ba73e, 0x4f3ebe, 0x4f3ed8),
                       (0x9c0d94, 0x9c0dae, 0x4f620e, 0x4f6228),
                       (0x9c1094, 0x9c1120, 0x4f9984, 0x4f9a10),
                       (0x9c17f8, 0x9c1812, 0x4fcc5e, 0x4fcc78),
                       (0x9c1812, 0x9c1853, 0x4fcc78, 0x4fccb9),
                       (0x9c1d3a, 0x9c1d44, 0x4fe85e, 0x4fe868)):
        require(normalized_calls(elf, a, z, instructions) == normalized_calls(elf, b, y, instructions), "complete tree representation reuse")
    pairs = proof["nineWritePairs"]
    require(len(pairs) == 9, "nine ordered tree writes")
    expected = [(8, 4, 0), (16, 8, 0), (24, 8, 0), (32, 8, 0), (40, 8, 0),
                (8, 4, 0), (16, 8, 0), (24, 8, "rdx"), (32, 8, "rdx")]
    for pair, decoded in zip(pairs, expected):
        for key in ("sourceSite", "reusedRepresentationSourceSite"):
            require(decode_store(raw_instruction(elf, instructions, number(pair[key]))) == decoded, "tree write operand proof")
        require((number(pair["childOffset"]), pair["width"]) == decoded[:2] and
                pair["kind"] == ("selfReference" if decoded[2] == "rdx" else "scalar") and
                pair["value"] == (8 if decoded[2] == "rdx" else 0), "tree write metadata")
    require([[number(a), number(z)] for a, z in proof["unknownChildHeaderIntervalsHalfOpen"]] == [[0, 8], [12, 16]],
            "tree padding remains unknown")
    for site, target in ((0x9ba737, 0x9c0b02), (0x9c0b15, 0x9c0d94), (0x9c0da7, 0x9c1094)):
        check_call(elf, site, target)


def check_clear_construction(elf, parent):
    # Explicit loop control gives three clears after the initial clear: 2, 1, 0.
    exact = {0x4d92cb: "488b45e84805a87508004889c7", 0x4f3696: "480588250000",
             0x4f2b64: "ba88250000be000000004889c7", 0x4f438e: "bb02000000",
             0x4f4393: "eb13", 0x4f439d: "4981c488250000", 0x4f43a4: "4883eb01",
             0x4f43a8: "4883fbff0f95c084c0", 0x4f43b1: "75e2",
             0x4f43b7: "c7809870000000000000"}
    for site, value in exact.items():
        require(elf.read(site, len(bytes.fromhex(value))).hex() == value, f"875a8 clear/loop operand {site:x}")
    for site, target in ((0x4d92d8, 0x4f367a), (0x4f368d, 0x4f2b54), (0x4f369f, 0x4f4378),
                         (0x4f4398, 0x4f2b54), (0x4f2b71, 0x44b268)):
        check_call(elf, site, target)
    imp = parent["construction875a8"]["memsetImport"]
    require((imp["plt"], imp["got"], imp["symbol"]) == (0x44b268, 0x1e8e7d8, "memset"), "memset identity")
    raw = elf.read(imp["plt"], 6)
    require(raw.hex() == imp["hex"] and raw[:2] == b"\xff\x25" and imp["plt"] + 6 + signed(raw[2:]) == imp["got"],
            "memset PLT/GOT binding")
    reloc = elf.relocations[imp["got"]]
    require(reloc["symbol"] == "memset" and reloc["type"] == 7 and reloc["addend"] == 0, "memset relocation")


def check_parent_normal(elf, adjacent, parent):
    instructions = instruction_map(adjacent, parent)
    expected = parent["normalParentCleanup"]
    require(expected["start"] == 0x4da29c and expected["ret"] == 0x4dacd5, "parent normal endpoints")
    site, rax, rdx, rdi = expected["start"], None, None, ("this", 0)
    calls, stores, jumps, seen = [], [], [], set()
    ignored = {bytes.fromhex(x) for x in ("55", "4889e5", "4154", "53", "4883ec10", "48897de8",
                                         "4883c410", "5b", "415c", "c9")}
    while True:
        require(0x4da29c <= site < 0x4dacd6 and site not in seen and len(seen) < 600, "parent normal CFG escape or cycle")
        seen.add(site)
        raw = raw_instruction(elf, instructions, site)
        transfer = relative(site, raw)
        if raw == b"\xc3":
            require(site == expected["ret"], "parent early return")
            break
        if transfer:
            kind, target = transfer
            require(kind != "conditional", "unexpected conditional parent normal branch")
            if kind == "jmp":
                jumps.append({"site": site, "target": target})
                site = target
                continue
            require(rdi is not None and rdi[0] == "this", "unresolved normal cleanup receiver")
            calls.append((site, target, rdi[1]))
            rax = rdx = rdi = None  # SysV volatile registers are unknown after a call.
        elif raw == bytes.fromhex("488b45e8"):
            rax = ("this", 0)
        elif raw.startswith(bytes.fromhex("488b15")) and len(raw) == 7:
            got = site + 7 + signed(raw[3:])
            reloc = elf.relocations.get(got)
            require(reloc == parent["roleProof"]["playerVtableRelocation"] and reloc["symbol"] == "_ZTV7KPlayer",
                    "parent vtable identity")
            rdx = ("vtable", reloc["address"])
        elif raw == bytes.fromhex("488d5210"):
            require(rdx is not None and rdx[0] == "vtable", "parent vtable address point")
            rdx = ("vtable", rdx[1] + 16)
        elif raw == bytes.fromhex("488910"):
            require(rax is not None and rax[0] == "this" and rdx is not None, "parent direct store provenance")
            stores.append((site, rax[1], 8, rdx[0], rdx[1]))
        elif raw[:2] == bytes.fromhex("4805") and len(raw) == 6:
            require(rax is not None and rax[0] == "this", "parent receiver add provenance")
            rax = ("this", rax[1] + signed(raw[2:]))
        elif raw[:3] == bytes.fromhex("4883c0") and len(raw) == 4:
            require(rax is not None and rax[0] == "this", "parent short receiver add provenance")
            rax = ("this", rax[1] + signed(raw[3:]))
        elif raw == bytes.fromhex("4889c7"):
            rdi = rax
        else:
            require(raw in ignored, f"unhandled parent normal instruction {site:x}: {raw.hex()}")
        site += len(raw)
    require(len(seen) == expected["instructionCount"] == 264 and len(jumps) == 42 and
            jumps == expected["unconditionalJumps"] and expected["conditionalBranchCount"] == 0, "complete 264-instruction/42-jump parent normal CFG")
    require(len(calls) == 52 and calls == [(c["site"], c["target"], c["thisOffset"]) for c in expected["calls"]],
            "complete 52-call parent receiver mapping")
    require(stores == [(s["site"], s["offset"], s["width"], s["valueKind"], s["value"]) for s in expected["directStores"]] and
            stores == [(0x4da2ba, 0, 8, "vtable", 0x1c20cf0)], "complete direct parent writes")
    require(all(not 0x875a8 <= receiver < 0x90be8 for _, _, receiver in calls) and expected["member875a8Calls"] == [],
            "no emitted +875a8 normal member cleanup")
    conclusion = parent["cleanupConclusion"]
    require(conclusion["sourceCleanupEntry"] is None and conclusion["noDirectParentMemberReadWriteOrFreeEmitted"] is True and
            conclusion["notAClaimOfAllStateTrivialDestructibility"] is True and conclusion["newManagedReferenceDropDistinct"] is True,
            "no-cleanup mapping / bounded conclusion")
    # Also reject a fictitious direct EH receiver mapping. No transitive EH claim.
    require(all(c["thisOffset"] is None or not 0x875a8 <= c["thisOffset"] < 0x90be8
                for c in parent["constructorEhDirectCalls"] + parent["parentCleanupAllDirectCalls"]), "direct EH member mapping")
    return seen


def check_contract(adjacent, parent, contract):
    """The implementation-facing metadata must remain a lossless bounded view."""
    require(contract["elfSha256"] == PIN and contract["authority"] == "STATIC_ORIGINAL_ELF_AND_FRESH_PATHS_ONLY",
            "contract authority")
    require(len(contract["members"]) == 3, "contract member count")
    clear = parent["construction875a8"]
    clear_writes = [{"site": 0x4f2b71, "offset": offset, "width": clear["clearSize"], "kind": "Scalar", "value": 0}
                    for offset in clear["clearOffsets"]]
    clear_writes.append({"site": 0x4f43b7, "offset": clear["tailDwordOffset"], "width": 4, "kind": "Scalar", "value": 0})
    require(contract["members"][0] == {
        "entry": clear["sourceEntry"], "playerOffset": clear["playerOffset"], "representedExtent": clear["representedExtent"],
        "writes": clear_writes, "cleanupEntry": None, "cleanupBasis": "CompleteNormalFreshParentEmitsNoMemberCall",
        "cleanupReads": [], "cleanupWrites": [], "placementGap": clear["unknownPlacementGap"], "unknownRanges": []},
        "contract 875a8 writes, cleanup mapping and placement")
    kinds = {"scalar": "Scalar", "selfReference": "SelfReference", "functionIdentity": "SymbolicFunction"}
    for actual, audited in zip(contract["members"][1:], adjacent["members"]):
        expected = {
            "entry": number(audited["sourceEntry"]), "playerOffset": number(audited["playerOffset"]),
            "representedExtent": number(audited["representedMinimumExtent"]),
            "writes": [{"site": number(w["site"]), "offset": number(w["offset"]), "width": w["width"],
                        "kind": kinds[w["kind"]], "value": w["value"]} for w in audited["normalWrites"]],
            "cleanupEntry": number(audited["sourceCleanupEntry"]), "cleanupBasis": "ProvedFreshMemberCalls",
            "cleanupReads": [{"site": number(w["site"]), "offset": number(w["memberOffset"])} for w in audited["freshCleanupReads"]],
            "cleanupWrites": audited["freshCleanupSourceWrites"],
            "placementGap": number(audited.get("nextMemberBoundaryDistance", audited["representedMinimumExtent"])) - number(audited["representedMinimumExtent"]),
            "unknownRanges": [[number(a), number(z)] for a, z in audited["unknownIntervalsHalfOpen"]]}
        require(actual == expected, "contract adjacent writes, fresh reads or unknown bounds")
    require(contract["functionIdentities"] == [{"address": number(i["target"]), "symbol": i["symbol"],
                                               "got": number(i["got"]), "nativeCallable": False}
                                              for i in adjacent["members"][0]["functionIdentities"]], "contract exact identities")
    require(contract["treeReuse"] == {"sourceEntry": 0x9ba724, "reusedRepresentationEntry": 0x4f3ebe,
                                      "originalCallToRepresentationEntry": False}, "contract tree source/representation separation")
    require(contract["stopBefore"] == {"site": 0x4d930e, "entry": 0x92dba8, "playerOffset": 0x90ec8, "implemented": False},
            "contract next initializer stop")
    require(contract["nativeEhClosed"] is False and contract["nonfreshCleanupImplemented"] is False and
            contract["prefixModified"] is False, "contract implementation scope")


def verify(elf, adjacent, parent, bounds):
    calls, branches = check_spans(elf, adjacent, parent)
    fdes = check_fdes(elf, adjacent, parent, bounds)
    check_writes(elf, adjacent, parent)
    check_unknown_bounds(adjacent, parent)
    check_identities(elf, adjacent, parent)
    check_tree_reuse(elf, adjacent, parent)
    check_clear_construction(elf, parent)
    check_parent_normal(elf, adjacent, parent)
    return len(calls), len(branches), len(fdes)


class Overlay:
    def __init__(self, base, patches=None, relocations=None):
        self.base = base
        self.patches = patches or {}
        self.relocations = base.relocations if relocations is None else relocations

    def read(self, start, size):
        result = bytearray(self.base.read(start, size))
        for site, value in self.patches.items():
            for offset, byte in enumerate(value):
                if start <= site + offset < start + size:
                    result[site + offset - start] = byte
        return bytes(result)


def negative_tests(elf, adjacent, parent, bounds):
    total = 0

    def reject(label, check):
        nonlocal total
        try:
            check()
        except ValueError:
            total += 1
            return
        raise ValueError("negative escaped: " + label)

    instructions = instruction_map(adjacent, parent)
    # Run isolated semantic validators, without the umbrella span/hash guard.
    for member in adjacent["members"]:
        for write in member["normalWrites"]:
            site = number(write["site"])
            raw = raw_instruction(elf, instructions, site)
            patch_site = site + (1 if raw[0] == 0xe8 else len(raw) - 1)
            changed = Overlay(elf, {patch_site: bytes([elf.read(patch_site, 1)[0] ^ 1])})
            reject(f"write {site:x}", lambda e=changed: check_writes(e, adjacent, parent))
    calls, branches = check_spans(elf, adjacent, parent)
    for site, target in sorted(calls):
        changed = Overlay(elf, {site + 1: bytes([elf.read(site + 1, 1)[0] ^ 1])})
        reject(f"call {site:x}", lambda e=changed, s=site, t=target: check_call(e, s, t))
    for jump in parent["normalParentCleanup"]["unconditionalJumps"]:
        site = jump["site"]
        changed = Overlay(elf, {site + 1: bytes([elf.read(site + 1, 1)[0] ^ 1])})
        reject(f"parent branch {site:x}", lambda e=changed: check_parent_normal(e, adjacent, parent))
    for identity in adjacent["members"][0]["functionIdentities"]:
        got = number(identity["got"])
        for field, value in (("address", 0), ("symbol", "wrong_identity"), ("type", 7), ("addend", 1)):
            relocs = dict(elf.relocations)
            relocs[got] = dict(relocs[got], **{field: value})
            reject(f"GOT {got:x} {field}", lambda r=relocs: check_identities(Overlay(elf, relocations=r), adjacent, parent))
    for site in (0x4f2b64, 0x4f438e, 0x4f4393, 0x4f439d, 0x4f43a4, 0x4f43b1, 0x4f43b7):
        changed = Overlay(elf, {site + 1: bytes([elf.read(site + 1, 1)[0] ^ 1])})
        reject(f"clear loop {site:x}", lambda e=changed: check_clear_construction(e, parent))
    for pair in adjacent["reusePlan"]["unchangedTreeRepresentation"]["nineWritePairs"]:
        site = number(pair["reusedRepresentationSourceSite"])
        raw = raw_instruction(elf, instructions, site)
        changed = Overlay(elf, {site + len(raw) - 1: bytes([raw[-1] ^ 1])})
        reject(f"tree representation write {site:x}", lambda e=changed: check_tree_reuse(e, adjacent, parent))
    for mutation in ("invent-cleanup", "invent-normal-receiver", "invent-eh-receiver", "unknown-placement", "clear-extent"):
        changed = copy.deepcopy(parent)
        if mutation == "invent-cleanup":
            changed["cleanupConclusion"]["sourceCleanupEntry"] = 0x4f367a
        elif mutation == "invent-normal-receiver":
            changed["normalParentCleanup"]["calls"][0]["thisOffset"] = 0x875a8
        elif mutation == "invent-eh-receiver":
            changed["constructorEhDirectCalls"][0]["thisOffset"] = 0x875a8
        elif mutation == "unknown-placement":
            changed["construction875a8"]["unknownPlacementGap"] = 0
        else:
            changed["construction875a8"]["representedExtent"] += 1
        reject(mutation, lambda p=changed: (check_parent_normal(elf, adjacent, p), check_unknown_bounds(adjacent, p)))
    # Corrupt the real parent receiver instruction, not only the report mapping.
    changed = Overlay(elf, {0x4da2c3: (0x875a8).to_bytes(4, "little")})
    reject("actual added 875a8 cleanup receiver", lambda: check_parent_normal(changed, adjacent, parent))
    for index in range(2):
        changed = copy.deepcopy(adjacent)
        changed["members"][index]["unknownIntervalsHalfOpen"][0][0] = "0x0"
        reject(f"unknown member interval {index}", lambda a=changed: check_unknown_bounds(a, parent))
    changed = copy.deepcopy(adjacent)
    changed["reusePlan"]["unchangedTreeRepresentation"]["sourceEntry"] = "0x4f3ebe"
    reject("conflated tree source identity", lambda: check_tree_reuse(elf, changed, parent))
    checked = check_fdes(elf, adjacent, parent, bounds)
    for pair in sorted(checked):
        reject(f"missing FDE {pair[0]:x}", lambda b=bounds - {pair}: check_fdes(elf, adjacent, parent, b))
    # Every span and every encoded branch also receives a bounded byte corruption.
    sites = {number(s["start"]) for s in spans(adjacent, parent)} | {s for s, _ in branches}
    for site in sorted(sites):
        changed = Overlay(elf, {site: bytes([elf.read(site, 1)[0] ^ 1])})
        reject(f"span/branch bytes {site:x}", lambda e=changed: check_spans(e, adjacent, parent))
    contract = json.loads((EVIDENCE / "contract.json").read_text())
    for mutation in ("clear-site", "cleanup-entry", "adjacent-write", "cleanup-read", "unknown-range", "identity", "tree-source", "stop-before"):
        changed = copy.deepcopy(contract)
        if mutation == "clear-site":
            changed["members"][0]["writes"][0]["site"] += 1
        elif mutation == "cleanup-entry":
            changed["members"][0]["cleanupEntry"] = 0x4f367a
        elif mutation == "adjacent-write":
            changed["members"][1]["writes"][0]["width"] = 4
        elif mutation == "cleanup-read":
            changed["members"][1]["cleanupReads"][0]["offset"] += 8
        elif mutation == "unknown-range":
            changed["members"][2]["unknownRanges"] = []
        elif mutation == "identity":
            changed["functionIdentities"][0]["nativeCallable"] = True
        elif mutation == "tree-source":
            changed["treeReuse"]["sourceEntry"] = 0x4f3ebe
        else:
            changed["stopBefore"]["implemented"] = True
        reject("contract " + mutation, lambda c=changed: check_contract(adjacent, parent, c))
    return total


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--elf", required=True, type=Path)
    parser.add_argument("--negative", action="store_true", help="also run in-memory bounded corruption checks")
    args = parser.parse_args()
    elf = Elf(args.elf)  # Existing reader pins the complete input before any analysis.
    require(hashlib.sha256(elf.data).hexdigest() == PIN, "original ELF SHA-256")
    adjacent, parent = load_evidence()
    bounds = read_fdes(args.elf)
    calls, branches, fdes = verify(elf, adjacent, parent, bounds)
    check_contract(adjacent, parent, json.loads((EVIDENCE / "contract.json").read_text()))
    print(f"PASS: 43 exact byte spans; {fdes} complete component FDEs; {calls} explicit calls; {branches} branches; "
          "22 exact GOT identities; nine-write tree reuse; 264-instruction/42-jump/52-call normal parent cleanup; "
          "no emitted +875a8 member cleanup; bounded unknown intervals; normalized contract agrees")
    if args.negative:
        print(f"PASS: {negative_tests(elf, adjacent, parent, bounds)} bounded corruption negatives; "
              "semantic write/call/branch, relocation, no-cleanup mapping, unknown-bound and FDE checks")
    print("STATIC ONLY: no original execution, build, worlddb/client data, column16 access or production changes; "
          "no transitive cleanup or complete native EH claim")
    print("BOUNDED PREFIX: audit bytes 0x4f6ad4..0x4f6ad6 start the next function and include a truncated REX prefix; "
          "byte-checked only, excluded from instruction/function semantic claims")


if __name__ == "__main__":
    main()
