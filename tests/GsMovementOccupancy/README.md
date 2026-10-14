# Independent finite occupancy tests

Scope: Add `0x6cfab6` and Remove `0x6d048c`, raw modes 0/1/2 only. All data are explicit synthetic isolated observations. Passing these tests does **not** establish live region provenance, constructor execution, actor activation, Ready, full movement, entry/exit, reconnect, or gameplay restoration. No GS binary is executed or emulated.

## Evidence and independent expected data

`evidence/` holds just the two complete functions (5,025 raw bytes plus matching ASM), not the whole ELF. `verify_evidence.py` hardcodes the exact function ranges, source/ASM SHA256 digests and file offsets. It checks every displayed ASM byte, contiguous addresses, exact final boundary and leaf/no-call property. `--elf` additionally checks the entire original ELF digest and derives unique executable PT_LOAD mappings before comparing function bytes. The default requires no machine-specific path, ELF, objdump, SDK, or candidate output.

The test author independently read both raw/ASM functions. Evidence anchors:

- Add coordinate gates `6cfad4..6cfaf1`; Remove `6d04a6..6d04c3`, before mode/state access
- Mode0/1 base selection Add `6cfb1f/6cfb32`, Remove `6d04f1/6d0504`; planes `1170/1370`, y*16+x
- Mode0/1 saturation `6d044f..6d0479` and `6d0e1c..6d0e46`
- Mode2 center read/gate/write `6cfb45..6cfbae` and `6d0517..6d0580`
- Ordered footprint blocks Add `6cfbb0,6cfc56,6cfcf1,6cfd74,6cfe21,6cfece,6cff64,6d0011,6d00be`; Remove `6d0582,6d0628,6d06c3,6d0746,6d07f3,6d08a0,6d0936,6d09e3,6d0a90`
- Native repeated reads are folded into logical cell traces only under the NEW private serialized storage contract. These tests do not claim instruction-by-instruction tracing.
- Mode3 is source-valid but unsupported here. Add additionally writes DWORD Region+`1f7c`=1 at `6d0417`, an omission in the initial source contract. Never classify valid-coordinate mode3 as source-return0.

`author_fixtures.py` contains the independently authored literal coordinate/index visitation sets and before/after values, not a generalized occupancy interpreter. It imports no candidate code. `fixtures.json` is frozen data, never captured from candidate output. The verifier compares exact case/object-field membership and ordered values against the authoring data, rejects duplicate JSON keys, and checks a pinned digest. C# also pins the digest and checks exact fields/counts, result status/return, every ordered access and all 1,536 projected bytes after each step, including untouched sentinels and unknowns. Expectations are expanded solely from supplied literal transitions.

94 cases / 100 steps cover mode0/1 boundaries, duplicate counts, selected-byte-only knowledge, mode2 all corners/edges and interior, gating before footprint knowledge, independent saturation and non-inverse Add/Remove, Remove0 with stale footprint, every unknown footprint read preserving exact prior writes, invalid/extreme coordinates/modes with null state, valid mode3 distinction, missing state, min/max r8 ignored in all three supported modes. Extra C# checks verify defensive copies, plane independence and malformed length rejection.

Unknown stopping is a **NEW safety policy**, not a native GS return or rollback. For a late unknown read, earlier center/footprint writes remain. Such a result is not a successfully completed source call and must not be blindly retried. These tests impose no invented atomic preflight.

## Portable commands (repository root, after combining overlays)

Python 3.11+; .NET 8 SDK needed only for C# execution. No external packages. The local NuGet.Config explicitly clears feeds from the first restore. Use `python3` in place of `python` where appropriate.

    python tests/GsMovementOccupancy/verify_evidence.py --tamper-tests
    python tests/GsMovementOccupancy/verify_evidence.py --elf /path/to/SO2GameSvrD.unpacked.elf --tamper-tests
    dotnet restore tests/GsMovementOccupancy/GsMovementOccupancy.Tests.csproj --configfile tests/GsMovementOccupancy/NuGet.Config
    dotnet run --project tests/GsMovementOccupancy/GsMovementOccupancy.Tests.csproj --configuration Debug --no-restore
    dotnet run --project tests/GsMovementOccupancy/GsMovementOccupancy.Tests.csproj --configuration Release --no-restore

The original ELF path is optional, never a hardcoded default. No build command runs the GS ELF. The fixture argument is optional and defaults beside the built runner. Candidate/runner compilation and execution are performed only by the designated SDK owner; this test-author package reports Python/static verification separately.

## Verification at freeze

Python verification passed for both full source functions, all fixtures, actual full ELF digest/PT_LOAD mapping, and 13 deliberately rejected tamper cases (4 raw/ASM changes, 8 fixture structural/value changes, duplicate JSON key). SDK execution was not run by the fixture author. See the SDK owner's separate exact Debug/Release logs; do not infer a compiled pass from this document.
