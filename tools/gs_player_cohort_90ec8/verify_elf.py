#!/usr/bin/env python3
"""Static proof for three fresh Player members; original code is never executed.

Seven complete member FDEs, exact caller bytes, and the accepted complete normal
parent path are checked independently. The EH checks below establish only three
direct receiver/callee bindings, not LSDA selection or complete native EH.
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
EVIDENCE = ROOT / "docs/gs-foundation/player-cohort-90ec8/evidence"
PARENT_PATH = "docs/gs-foundation/player-cohort-875a8/evidence/parent-cleanup-audit.json"
PIN = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf"
DEPENDENCIES = {
    "tools/gs_network/verify_elf.py": "d742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4",
    PARENT_PATH: "9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb",
}
FUNCTIONS = [(0x92dba8, 0x92dbf6), (0x92dbf6, 0x92dc10), (0x92dc10, 0x92dcc1),
             (0x4f2b8a, 0x4f2ba6), (0x4f2ba6, 0x4f2be7),
             (0x93c30c, 0x93c32e), (0x93c32e, 0x93c338)]
SOURCE = [(0x4d930e, 0x92dba8, 0x90ec8), (0x4d9320, 0x4f2b8a, 0x90fc8),
          (0x4d9332, 0x93c30c, 0x91008)]
NORMAL = [(0x4da5fa, 0x93c32e, 0x91008), (0x4da64a, 0x4f2ba6, 0x90fc8),
          (0x4da65c, 0x92dbf6, 0x90ec8)]
EH = [(0x4d9e5c, 0x93c32e, 0x91008), (0x4d9e7b, 0x4f2ba6, 0x90fc8),
      (0x4d9e98, 0x92dbf6, 0x90ec8)]
INTERNAL = [(0x92dbc5, 0x44b268), (0x92dbe1, 0x44b268),
            (0x92dc09, 0x92dc10), (0x92dc2d, 0x44b268)]
DISABLED_DELETE = [(0x92dc7e, 0x13543c0), (0x4f2be0, 0x13543c0)]
STOP = (0x4d9344, 0x982888, 0x91048)


def require(ok, message):
    if not ok:
        raise ValueError(message)


def sha(raw):
    return hashlib.sha256(raw).hexdigest()


def signed(raw):
    return int.from_bytes(raw, "little", signed=True)


def check_dependencies():
    for rel, digest in DEPENDENCIES.items():
        require(sha((ROOT / rel).read_bytes()) == digest, "unchanged dependency: " + rel)


def load_reader():
    check_dependencies()
    spec = importlib.util.spec_from_file_location("cohort90ec8_elf", ROOT / "tools/gs_network/verify_elf.py")
    reader = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(reader)
    return reader.Elf


def exact(elf, site, hex_bytes, label):
    expected = bytes.fromhex(hex_bytes)
    require(elf.read(site, len(expected)) == expected, f"{label} at {site:x}")


def relative(site, raw):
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
    require(relative(site, elf.read(site, 5)) == ("call", target), f"explicit rel32 call {site:x}")


def check_receiver(elf, site, target, offset):
    # The complete preparation is this from [rbp-0x18], add imm32, move rax to rdi.
    exact(elf, site - 13, "488b45e84805" + offset.to_bytes(4, "little").hex() + "4889c7",
          "bounded this receiver")
    check_call(elf, site, target)


def read_fdes(path):
    output = subprocess.check_output(["readelf", "-wf", str(path)], text=True)
    return {(int(a, 16), int(z, 16)) for a, z in re.findall(r"pc=([0-9a-f]+)\.\.([0-9a-f]+)", output)}


def check_fdes(bounds):
    for pair in FUNCTIONS + [(0x4d9010, 0x4da29c), (0x4da29c, 0x4dacd6)]:
        require(pair in bounds, f"complete exact FDE {pair[0]:x}..{pair[1]:x}")


def check_spans(elf, contract, parent):
    require([(s["start"], s["endExclusive"]) for s in contract["functions"]] == FUNCTIONS,
            "exact seven member function bounds")
    require([(s["start"], s["endExclusive"]) for s in contract["callerSpans"]] ==
            [(0x4d9301, 0x4d9349), (0x4da5ed, 0x4da663), (0x4d9e4a, 0x4d9ea5)], "bounded caller spans")
    parent_spans = [s for s in parent["functions"] if s["start"] in (0x4d9010, 0x4da29c)]
    require(len(parent_spans) == 2, "accepted whole parent functions")
    for span in contract["functions"] + contract["callerSpans"] + parent_spans:
        a, z = span["start"], span["endExclusive"]
        raw = elf.read(a, z - a)
        require(raw.hex() == span["hex"] and sha(raw) == span["sha256"], f"exact full span and hash {a:x}")
    for span in contract["functions"]:
        names = sorted({s["symbol"] for s in elf.symbols if s["address"] == span["start"]})
        require(names == span["exactOriginalSymbols"] == [], "unnamed entry must remain unnamed")


def check_calls(elf, contract):
    for key, expected in (("sourceCalls", SOURCE), ("normalParentCleanupCalls", NORMAL), ("constructorEhCalls", EH)):
        require([(c["site"], c["target"], c["thisOffset"]) for c in contract[key]] == expected, key)
        for c in contract[key]:
            check_receiver(elf, c["site"], c["target"], c["thisOffset"])
            exact(elf, c["site"], c["hex"], "caller call witness")
    require([(c["site"], c["target"]) for c in contract["internalCalls"]] == INTERNAL, "four internal calls")
    for c in contract["internalCalls"]:
        check_call(elf, c["site"], c["target"])
        exact(elf, c["site"], c["hex"], "internal call witness")
    for site, target in DISABLED_DELETE:
        check_call(elf, site, target)
    check_receiver(elf, *STOP)


def check_parent_normal(elf, parent, contract):
    span = next(s for s in parent["functions"] if s["start"] == 0x4da29c)
    instructions, cursor = {}, span["start"]
    for ins in span["instructions"]:
        require(ins["site"] == cursor, "whole parent instruction coverage")
        raw = bytes.fromhex(ins["hex"])
        require(raw, "empty parent instruction")
        instructions[cursor] = len(raw)
        cursor += len(raw)
    require(cursor == 0x4dacd6, "complete parent instruction boundaries")
    expected = parent["normalParentCleanup"]
    require((expected["start"], expected["ret"]) == (0x4da29c, 0x4dacd5), "parent endpoints")
    site, rax, rdx, rdi = 0x4da29c, None, None, ("this", 0)
    calls, stores, jumps, seen = [], [], [], set()
    ignored = {bytes.fromhex(x) for x in ("55", "4889e5", "4154", "53", "4883ec10", "48897de8",
                                         "4883c410", "5b", "415c", "c9")}
    while True:
        require(site in instructions and site not in seen and len(seen) < 600, "parent CFG escape or cycle")
        seen.add(site)
        raw = elf.read(site, instructions[site])
        transfer = relative(site, raw)
        if raw == b"\xc3":
            require(site == 0x4dacd5, "parent early return")
            break
        if transfer:
            kind, target = transfer
            require(kind != "conditional", "unexpected conditional parent normal branch")
            if kind == "jmp":
                jumps.append({"site": site, "target": target})
                site = target
                continue
            require(rdi is not None and rdi[0] == "this", "unresolved parent receiver")
            calls.append((site, target, rdi[1]))
            rax = rdx = rdi = None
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
            require(rax is not None and rax[0] == "this" and rdx is not None, "parent store provenance")
            stores.append((site, rax[1], 8, rdx[0], rdx[1]))
        elif raw[:2] == bytes.fromhex("4805") and len(raw) == 6:
            require(rax is not None and rax[0] == "this", "parent add provenance")
            rax = ("this", rax[1] + signed(raw[2:]))
        elif raw[:3] == bytes.fromhex("4883c0") and len(raw) == 4:
            require(rax is not None and rax[0] == "this", "parent short add provenance")
            rax = ("this", rax[1] + signed(raw[3:]))
        elif raw == bytes.fromhex("4889c7"):
            rdi = rax
        else:
            require(raw in ignored, f"unhandled parent normal instruction {site:x}")
        site += len(raw)
    require(len(seen) == expected["instructionCount"] == 264 and len(jumps) == 42 and
            jumps == expected["unconditionalJumps"] and expected["conditionalBranchCount"] == 0,
            "whole 264-instruction/42-jump parent normal path")
    require(len(calls) == 52 and calls == [(c["site"], c["target"], c["thisOffset"]) for c in expected["calls"]],
            "whole accepted 52-call parent normal mapping")
    require(stores == [(s["site"], s["offset"], s["width"], s["valueKind"], s["value"]) for s in expected["directStores"]]
            == [(0x4da2ba, 0, 8, "vtable", 0x1c20cf0)], "whole direct parent writes")
    members = {0x90ec8, 0x90fc8, 0x91008}
    require([c for c in calls if c[2] in members] == NORMAL, "all three same-parent normal receivers")
    require([(c["site"], c["target"], c["thisOffset"]) for c in contract["normalParentCleanupCalls"]] == NORMAL,
            "contract must use normal calls, not neighboring EH calls")
    # This deliberately makes no all-EH or throwing-callee claim.
    accepted_eh = {(c["site"], c["target"], c["thisOffset"]) for c in parent["constructorEhDirectCalls"]}
    require(set(EH) <= accepted_eh and contract["nativeEhClosed"] is False, "bounded direct EH mapping only")


def check_memset(elf):
    raw = elf.read(0x44b268, 6)
    require(raw[:2] == b"\xff\x25" and 0x44b26e + signed(raw[2:]) == 0x1e8e7d8, "memset PLT/GOT")
    r = elf.relocations.get(0x1e8e7d8)
    require(r is not None and r["symbol"] == "memset" and r["type"] == 7 and r["addend"] == 0, "exact memset import")


def check_first(elf):
    check_memset(elf)
    for site, value in {
        0x92dbb4: "488b45f8baa0000000be000000004889c7",  # this, 160, zero
        0x92dbca: "488b45f84805a0000000ba50000000be000000004889c7",  # this+160, 80
        0x92dbe6: "488b45f8c780f000000000000000c9c3",  # DWORD count=0
        0x92dc1c: "488b45e8baa0000000be000000004889c7",  # clear precedes count read
        0x92dc32: "c745fc00000000eb62",  # i=0; enter condition, skipping loop body
        0x92dc3b: "8b55fc488b45e84863d24883c214488b04d04885c07447",
        0x92dc52: "8b55fc488b45e84863d24883c214488b04d04885c0741a",
        0x92dc69: "8b55fc488b45e84863d24883c214488b04d04889c7",
        0x92dc83: "8b55fc488b45e84863d24883c21448c704d000000000",
        0x92dc99: "8345fc01",  # loop index increment
        0x92dc9d: "488b45e88b80f00000003b45fc0f9fc084c0758a",  # signed setg
        0x92dcb1: "488b45e8c780f000000000000000c9c3",
    }.items():
        exact(elf, site, value, "first member ordered constructor/cleanup operands")
    for site, target in INTERNAL + [DISABLED_DELETE[0]]:
        check_call(elf, site, target)
    require(relative(0x92dc39, elf.read(0x92dc39, 2)) == ("jmp", 0x92dc9d), "initial test branch")
    # The exact signed comparison above is tested over fresh/nonfresh examples.
    # Only 0 belongs to the managed fresh domain. Negative values also skip the
    # native loop, but that does not widen the managed fresh-state contract.
    require(not (0 > 0) and not (-1 > 0) and (1 > 0), "signed native count predicate")


def check_antibot(elf, contract):
    p = contract["antiBotManProof"]
    expected_relocation = {"type": 6, "addend": 0, "symbol": "_ZTV11KAntiBotMan",
                           "address": 0x1c20d40, "size": 32, "symbolType": 1}
    require(p["got"] == 0x1e8d858 and p["relocation"] == expected_relocation and
            elf.relocations.get(p["got"]) == expected_relocation, "exact KAntiBotMan GOT relocation")
    require((p["addressPoint"], p["typeInfo"], p["typeName"], p["nonDeletingCleanup"]) ==
            (0x1c20d50, 0x1c20e40, 0x1365b72, 0x4f2ba6), "KAntiBotMan vtable/RTTI addresses")
    expected = [(0x1c20d40, "0000000000000000400ec20100000000a62b4f0000000000e82b4f0000000000", "vtableBytes"),
                (0x1c20e40, "70aff50100000000725b360100000000", "typeInfoBytes"),
                (0x1365b72, "31314b416e7469426f744d616e00", "typeNameBytes")]
    for site, value, key in expected:
        require(p[key] == value, "exact RTTI/vtable evidence")
        exact(elf, site, value, "exact RTTI/vtable bytes")
    for site in (0x4f2b96, 0x4f2bb6):
        raw = elf.read(site, 7)
        require(raw[:3] == bytes.fromhex("488b15") and site + 7 + signed(raw[3:]) == p["got"], "vtable RIP load")
        exact(elf, site + 7, "488d5210488910", "vtable address point/store")
    exact(elf, 0x4f2bc4, "488b45f848c7400800000000", "KAntiBotMan tail zero")
    exact(elf, 0x4f2bd0, "b80000000084c0740c", "literal zero deleting-destructor skip")
    require(relative(0x4f2bd7, elf.read(0x4f2bd7, 2)) == ("conditional", 0x4f2be5), "literal-zero skip destination")
    check_call(elf, *DISABLED_DELETE[1])
    exact(elf, 0x4f2be5, "c9c3", "KAntiBotMan normal return")


def check_last(elf):
    exact(elf, 0x93c314, "488b45f848c7402800000000488b45f848c7403000000000c9c3", "third constructor two qwords")
    exact(elf, 0x93c32e, "554889e548897df8c9c3", "complete third cleanup has no member access or calls")


def check_contract(c):
    def write(site, offset, width, kind="Scalar", value=0):
        return dict(site=site, offset=offset, width=width, kind=kind, value=value)
    expected = [
        dict(entry=0x92dba8, playerOffset=0x90ec8, representedExtent=244, provedClassName=None,
             writes=[write(0x92dbc5, 0, 160), write(0x92dbe1, 160, 80), write(0x92dbea, 240, 4)],
             cleanupEntry=0x92dbf6, cleanupReads=[dict(site=0x92dca1, offset=240, width=4)],
             cleanupWrites=[write(0x92dc2d, 0, 160), write(0x92dcb5, 240, 4)], placementGap=12),
        dict(entry=0x4f2b8a, playerOffset=0x90fc8, representedExtent=16, provedClassName="KAntiBotMan",
             writes=[write(0x4f2ba1, 0, 8, "SymbolicVtable", 0x1c20d50)], cleanupEntry=0x4f2ba6,
             cleanupReads=[], cleanupWrites=[write(0x4f2bc1, 0, 8, "SymbolicVtable", 0x1c20d50),
                                              write(0x4f2bc8, 8, 8)], placementGap=48),
        dict(entry=0x93c30c, playerOffset=0x91008, representedExtent=56, provedClassName=None,
             writes=[write(0x93c318, 40, 8), write(0x93c324, 48, 8)], cleanupEntry=0x93c32e,
             cleanupReads=[], cleanupWrites=[], placementGap=8),
    ]
    require(c["members"] == expected, "exact bounded member contract, writes, reads, names and gaps")
    require(c["schemaVersion"] == 1 and c["elfSha256"] == PIN and
            c["authority"] == "STATIC_ORIGINAL_ELF_AND_FRESH_PATHS_ONLY" and
            c["baseCommit"] == "a1ec12fba6870e8974b76afafebb787e2b9bbd6d", "contract authority/base")
    require(c["freshCleanupConditions"] == {
        "firstMemberCountOffset": 240, "countReadAfterFirst160ByteClear": True,
        "sourcePredicate": "signed count > loopIndex, initially0", "freshCount": 0,
        "freshLoopIterations": 0, "freshPointerReads": 0, "freshDeleteCalls": 0,
        "nonzeroCountsRefusedAsNewFreshScopeGuard": True,
        "negativeWouldAlsoSkipNativeLoopButRemainsOutsideManagedFreshScope": True,
        "antiLiteralZeroSkip": {"site": 0x4f2bd0, "hex": "b80000000084c0740c", "skippedCall": 0x4f2be0},
        "lastCleanupIsCompleteEmptyFde": True}, "fresh conditions and new managed scope guard")
    require(c["stopBefore"] == dict(site=STOP[0], entry=STOP[1], playerOffset=STOP[2], implemented=False), "next initializer boundary")
    require(c["sameNormalParentProof"] == PARENT_PATH and c["nativeEhClosed"] is False and
            c["nonfreshCleanupImplemented"] is False and c["unknownCheckMethodsImplemented"] is False and
            c["prefixModified"] is False and c["independentUnresolvedBeforeAcceptance"] == 21 and
            c["independentUnresolvedAfterAcceptance"] == 18, "bounded acceptance scope")


def verify(elf, c, parent, bounds):
    require(parent["elfSha256"] == PIN, "accepted parent identity")
    check_contract(c)
    check_fdes(bounds)
    check_spans(elf, c, parent)
    check_calls(elf, c)
    check_parent_normal(elf, parent, c)
    check_first(elf)
    check_antibot(elf, c)
    check_last(elf)


class Overlay:
    def __init__(self, base, patches=None, relocations=None):
        self.base = base
        self.patches = patches or {}
        self.relocations = base.relocations if relocations is None else relocations
        self.symbols = base.symbols

    def read(self, start, size):
        raw = bytearray(self.base.read(start, size))
        for site, changed in self.patches.items():
            for offset, byte in enumerate(changed):
                if start <= site + offset < start + size:
                    raw[site + offset - start] = byte
        return bytes(raw)


def negatives(elf, c, parent, bounds):
    labels = []
    def reject(label, check):
        try:
            check()
        except ValueError:
            labels.append(label)
            return
        raise ValueError("negative escaped: " + label)
    def flip(site):
        return Overlay(elf, {site: bytes([elf.read(site, 1)[0] ^ 1])})
    # Isolated semantic checks intentionally bypass the umbrella span/hash check.
    for site, target in [(s, t) for s, t, _ in SOURCE + NORMAL + EH + [STOP]] + INTERNAL + DISABLED_DELETE:
        reject(f"call {site:x}", lambda s=site, t=target: check_call(flip(s + 1), s, t))
    for site, target, offset in SOURCE + NORMAL + EH + [STOP]:
        reject(f"receiver {site:x}", lambda s=site, t=target, o=offset: check_receiver(flip(s - 7), s, t, o))
    for site in (0x92dbbc, 0x92dbd2, 0x92dbd7, 0x92dbea, 0x92dbed, 0x92dc24,
                 0x92dc35, 0x92dc3a, 0x92dc43, 0x92dc50, 0x92dc67, 0x92dc80,
                 0x92dc90, 0x92dc9a, 0x92dca3, 0x92dcaa, 0x92dcaf, 0x92dcba):
        reject(f"first operands/control {site:x}", lambda s=site: check_first(flip(s)))
    for site in (0x4f2b99, 0x4f2b9f, 0x4f2bb9, 0x4f2bbf, 0x4f2bcb,
                 0x4f2bd1, 0x4f2bd6, 0x4f2be1, 0x1c20d48, 0x1c20e48, 0x1365b72):
        reject(f"KAntiBotMan operand/identity {site:x}", lambda s=site: check_antibot(flip(s), c))
    for field, value in (("type", 7), ("addend", 1), ("symbol", "wrong"), ("address", 0), ("size", 24), ("symbolType", 2)):
        relocations = copy.deepcopy(elf.relocations)
        relocations[0x1e8d858][field] = value
        reject("vtable relocation " + field, lambda r=relocations: check_antibot(Overlay(elf, relocations=r), c))
    for site in (0x93c31b, 0x93c31c, 0x93c327, 0x93c328, 0x93c336):
        reject(f"third complete constructor/cleanup {site:x}", lambda s=site: check_last(flip(s)))
    for jump in parent["normalParentCleanup"]["unconditionalJumps"]:
        reject(f"normal parent jump {jump['site']:x}",
               lambda s=jump["site"]: check_parent_normal(flip(s + 1), parent, c))
    for site, _, _ in NORMAL:
        reject(f"normal parent receiver {site:x}", lambda s=site: check_parent_normal(flip(s - 7), parent, c))
    for pair in FUNCTIONS + [(0x4da29c, 0x4dacd6), (0x4d9010, 0x4da29c)]:
        reject(f"missing complete FDE {pair[0]:x}", lambda p=pair: check_fdes(bounds - {p}))
    for span in c["functions"] + c["callerSpans"]:
        reject(f"whole span {span['start']:x}", lambda s=span["start"]: check_spans(flip(s), c, parent))
    for member in range(3):
        for field in ("entry", "playerOffset", "representedExtent", "cleanupEntry", "placementGap"):
            changed = copy.deepcopy(c)
            changed["members"][member][field] += 1
            reject(f"member {member} {field}", lambda x=changed: check_contract(x))
    for field in ("countReadAfterFirst160ByteClear", "nonzeroCountsRefusedAsNewFreshScopeGuard",
                  "negativeWouldAlsoSkipNativeLoopButRemainsOutsideManagedFreshScope", "lastCleanupIsCompleteEmptyFde"):
        changed = copy.deepcopy(c)
        changed["freshCleanupConditions"][field] = False
        reject("fresh scope " + field, lambda x=changed: check_contract(x))
    changed = copy.deepcopy(c)
    changed["members"][0]["provedClassName"] = "KAntiBotSignMade"
    reject("unproved first class name", lambda: check_contract(changed))
    for field in ("nativeEhClosed", "nonfreshCleanupImplemented", "unknownCheckMethodsImplemented", "prefixModified"):
        changed = copy.deepcopy(c)
        changed[field] = True
        reject("scope " + field, lambda x=changed: check_contract(x))
    changed = copy.deepcopy(c)
    changed["stopBefore"]["implemented"] = True
    reject("stop boundary implemented", lambda: check_contract(changed))
    return len(labels)


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--elf", required=True, type=Path)
    p.add_argument("--negative", action="store_true")
    args = p.parse_args()
    elf = load_reader()(args.elf)
    require(sha(elf.data) == PIN, "complete original ELF SHA-256")
    c = json.loads((EVIDENCE / "contract.json").read_text())
    parent = json.loads((ROOT / PARENT_PATH).read_text())
    bounds = read_fdes(args.elf)
    verify(elf, c, parent, bounds)
    print("PASS: seven complete member FDEs; exact spans, hashes and explicit calls; complete 264-instruction/42-jump/52-call normal parent; three normal receiver mappings; three bounded direct EH mappings")
    print("PASS: 160/80/DWORD constructor zeroes; cleanup clears 160 then reads signed count at +f0; fresh zero skips pointers/deletes then writes final DWORD zero; exact KAntiBotMan GOT/vtable/RTTI and literal-zero delete skip; whole empty third cleanup")
    if args.negative:
        print(f"PASS: {negatives(elf, c, parent, bounds)} bounded in-memory corruption negatives")
    print("STATIC ONLY: original code never executed; no complete native EH, nonfresh cleanup, inferred first/third class identity, unknown check method or next initializer implementation claim")


if __name__ == "__main__":
    main()
