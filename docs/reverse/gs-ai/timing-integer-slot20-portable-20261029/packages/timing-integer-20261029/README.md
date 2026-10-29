# Timing integer leaves — NEW recovery generation 2026-10-29

This is newly reconstructed from the exact recovered original ELF and published map sources. It is NOT the lost 20261028 cold r2, does not claim that old manifest identity, and has not been built/run yet. No original executable/emulator was run. No production AI or whole Timing implementation.

Four full FDEs, 289 bytes:
- 6B158C..6B15A1 (21): zero-extended byte at actor+13A0.
- 6B15C8..6B15DE (22): unsigned WORD load at actor+1394 followed by CWDE -> signed16.
- 5D740E..5D7476 (104): actual signed-map Find wrapper, End wrapper, iterator difference at manager+108. Does not read slot value: present negative values still exist.
- 5D72AE..5D733C (142): existence guard then row0..15 / col0..1 signed DWORD comparison at manager+338+row*8+col*4; first match returns1, no match0. Source address derivation is ((2*row+col+CC)*4)+8, not guessed list layout.

`CallerFragment.PositiveSignedAl` is separately labelled TEST AL/SETG at 6AAAD9/6AAADB, not a fifth native function. It uses signed low8 bits: byte1..127 positive;128..255 false. Do not replace getter with signed return or treat all nonzero bytes positive.

`reused/SkillMapFind.cs` and `SkillTypeQuery.cs` are byte-for-byte copies from published mode0-frame-skill-portable sources, checked against repository-restored files. They traverse actual signed-key pointer tree on the identical IMemory passed to the integer core. Sparse test backing is raw byte-addressed storage, not Dictionary substitution for map semantics. Original valid finite storage/lifetime/canonical actor-manager bridge remain required. Missing bytes throw explicitly. No fake cache miss, allocation, virtual call or map success.

16 authored scenario groups: all256 byte results with separate signed-AL condition; full65536 signedWORD domain; fresh getters; wrap64 addressing; missing storage; actual empty tree; negative/missing node values; signed extreme keys; all32 first-hit positions with exact row-major read trace;32-cell miss; missing later cell; key reread mutation; next-cell mutation; wrapped manager. These are cold authored tests, not PASS claims. C# project is package-relative, no external dated siblings; empty NuGet source, ancestor props/targets/packages disabled.

Full Timing6AA83C, binary32 arithmetic, caller other branches, original clock/MXCSR/timebase, actual skill initialization/GS-to-Unity object identity remain outside scope. Literal18f is not proof18Hz. Skill marked/skip-loader is not successful initialization. Original search elsewhere uses wrap32 abs+sum and initial best65535; no-target Tick has virtual/timeout/F08 early exits. This package changes none of those.

Static verification:
`python3 verify_source.py --elf ../../toolchain/original-gs/derived.data --published-root ../..`
(run from this package directory). It verifies exact original ELF/full FDE bytes/disassembly, caller fragment, published source equality and compile closure; no C# or original execution.
