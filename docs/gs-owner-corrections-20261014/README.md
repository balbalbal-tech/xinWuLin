# GS owner corrections: static evidence, 2026-10-14

This documentation-only package preserves the bounded static study, not an implementation or an executable test suite. It includes no original ELF, raw BIN duplicates, whole-program disassembly, account data, or SDK changes.

Read REPORT.md for conclusions, uncertainty and planned adapter tests. FUNCTIONS.asm contains 26 bounded function disassemblies (29,442 original code bytes), delimited by function address. EVIDENCE.json indexes function/data addresses, hashes, relocations, direct callsite bytes and pinned input filenames. MANIFEST.json hashes the other five package files.

Key limits:
- Self is an eligible recipient, not guaranteed delivery for every event.
- Modifier slots26h/27h are empty in the verified initialized state; later writes have not been exhaustively excluded.
- Immediate command14 can broadcast its command operands after failed relocation. That notification is not a success ACK or authoritative endpoint.
- The original mobile server producer was not provided. Mobile49/64 consumer behavior does not establish historical producer policy.
- Runtime, virtual-call, global negative and complete semantic coverage are not claimed. No behavior tests were run; the test list is prospective.

Verification (Python 3, standard library):

    python3 verify.py
    python3 verify.py --elf /path/to/SO2GameSvrD.unpacked.elf

The first command checks package hashes and contiguous ASM byte/hash coverage, but cannot verify provenance without the ELF. The second additionally reads the pinned ELF, validates PT_LOAD offsets, FDE boundaries, fresh objdump text, data/jump-table bytes, listed E8 callsites and relocation lines. GNU readelf and objdump must be installed. Neither command runs or loads the target ELF. The direct-call inventory is navigation evidence; rechecking listed bytes does not certify whole-program call completeness. Input hashes are provenance pins, not bundled source files.

Preparation independently verified all61 original manifest entries and all7 input pins, then the26 functions against the original ELF and fresh disassembly. Publication packaging only removed duplicate/local-path material and narrowed the unbundled25h modifier implementation claim. No game behavior changed.
