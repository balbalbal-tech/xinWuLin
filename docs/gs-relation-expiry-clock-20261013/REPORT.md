# slot7 relation expiry clock: bounded static trace

## Result

**Runtime source, unit and update cadence remain unclosed.** The read site, raw setter and initial storage lifecycle are now evidenced. There is no justified conversion to seconds, milliseconds, global frames, or CPU clock ticks. Do not bind the existing injected `ClockSigned64` to any of those sources on this evidence.

Source: `gs-sync-static-20261013/SO2GameSvrD.unpacked.elf`, SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. All conclusions below concern this exact unpacked ELF. Nearest objdump symbol labels are not names of the unnamed functions.

## Positive chain

1. slot7: `0x531692` loads `g_GlobalVariable` through GOT `0x1e8e4c8`; `0x531699` forms `global+0x1a2fb0`; `0x5316a0` calls evaluator `0x96a358`. The GOT relocation identifies global symbol VA `0x1f67ea0`, so the member's static VA is `0x210ae50`.
2. Reader: expiry at mapped value+`0x10`; `0x96a423` skips the clock load when expiry=0. Otherwise `0x96a439: 48 8b 00` loads the manager's first QWORD. `0x96a43c: 48 39 c2` and `0x96a43f: 7e 07` enforce signed64 expiry>clock. This is a field load, with no OS clock getter or scaling at this site.
3. Raw setter `0x96a740..0x96a759`: saves RDI/RSI, restores them as RAX/RDX, then `0x96a754: 48 89 10` stores QWORD RSI to `[RDI]`. There is no arithmetic, unit conversion, increment, time call or return-value validation. Associating this otherwise-unreferenced routine with the manager is a layout-compatible local interpretation, not a proved runtime caller chain.
4. Initial storage: `0x210ae50..0x210ae57` lies in `.bss` SHT_NOBITS and beyond the containing PT_LOAD's file-backed extent. The ELF load image supplies zero initially. Global construction: `0x4b9ae3 → 0x4bf23c`, then member `+0x1a2fb0` at `0x4bf445 → 0x4bf21e`. The member constructor only passes `this+8` into tree construction (`0x4bfce0 → 0x4c0418 → 0x4c0dae`); its normal allocator/header initialization does not initialize or refresh `[this]`.
5. Teardown: the global destructor at `0x4beaf5/0x4beafe` calls `0x4beac4` with this same member. That wrapper forwards `this+8` to tree teardown. It has no clock reset of its own. This does not establish a per-player clock lifecycle or prove the value remains zero throughout runtime.
6. Expiry provenance check, restricted to this loop: all three direct calls to writer `0x96a490` found in the index (with all three local call sequences byte-checked against the ELF) (`0x9572ee`, `0x957376`, `0xe612fc`) set `r8d=0`. The writer copies R8 as the raw expiry, with no clock addition/conversion. These known paths install permanent overrides. This is not proof that no indirect/nonzero producer can exist.

## Negative evidence and its limits

- Existing read-only function/call/ref/symbol index: no entry targeting `0x96a740..0x96a758`.
- Fresh full ELF executable-section disassembly was streamed, never saved wholesale: 3,888,026 instruction lines; no operand reference into that setter range. All 11 explicit `0x1a2fb0` references are recorded separately.
- No 32-/64-bit little-endian absolute pattern for setter entry `0x96a740` or clock static VA `0x210ae50` occurs in the file. No relocation references the setter range or the clock QWORD.
- These checks do not rule out computed pointers/aliases, bulk writes, generated code, an external module, or writes through an unrecognized indirect path. Consequently, "setter has no discovered caller" must not become "the game clock is permanently zero" or "the field is unused."

The minimum missing evidence is a reachable call/write path into this exact member, including the value's producer and transformations and the caller's update gate. A reachable nonzero expiry producer is also needed to establish the timestamp convention for timed overrides. A source/call edge, matching binary module or equivalent static evidence would suffice; no runtime execution is requested or implied.

## Evidence / verification

`EVIDENCE.json` records source/index hashes, 18 byte-checked local ranges (1,237 source bytes), machine-byte hex, per-range source/asm hashes, index queries, streaming-scan results and ELF storage metadata. The initial capture asserted every disassembled instruction's bytes against the ELF. `MANIFEST.json` covers the delivered files; `SOURCE_QUERIES.json` provides exact read-only index queries and results. `verify_bundle.py` checks package hashes, instruction/byte continuity and the three permanent-expiry call sites. Optional `--source-elf PATH --source-index PATH` rechecks the original source hash/bytes and reruns the index queries; without those arguments it verifies bundle integrity only.

Only files under `/tmp/jianxia-network-relation-clock` were added. No original GS execution/emulation, SDK, production edits, old-oracle changes, network wiring, Host/NEW32/36 work, Git, Library, full ELF copy or full objdump copy was performed.
