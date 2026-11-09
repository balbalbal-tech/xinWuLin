# Original mode-0 skill lookup: signed admission leaf

This additive component recovers the branch decisions at `6c0493..6c04e4` into
an executable, pure C# observation evaluator. It addresses a gap left by the
existing 701-only cache API: that API rejects other IDs/levels before reaching
the general native manager-level gate, so its negative-path tests cannot verify
this gate's semantics.

No existing source, finite cache guard, NPC controller, skill grant, configuration
or save is changed. Neither Host nor client references this independent project.

## Exact source behavior

Evidence is the previously committed
[`selected-skill-lookup.asm`](../source-monster-skill-caller/selected-skill-lookup.asm),
whose source provenance is recorded by that directory's `native-pins.json`.
This slice assumes the original mode-0 path has been reached and the manager
index lookup at `6c048b` has returned. It does not implement that lookup.

1. `6c0493` compares the resolved index with zero. Signed `jg` at `6c0497`
   continues only for index > 0. Otherwise `6c0499` produces null.
2. `6c04a3` compares requested level with zero. Signed `jle` at `6c04a7`
   returns null for level <= 0, without reading the maximum.
3. `6c04d2` reads the actual manager record's **+0x30**, not the master
   `MaxLevel` declaration. `cmp` / signed `jge` at `6c04d5` / `6c04d8` allows
   level <= that value, including equality. Failure reaches `6c04da` null.
4. The successful leaf ends at `6c04e4`, before the cache pointer is read.

For example, observed index 1 / requested level 12 / observed maximum 1 rejects.
The same index/level with an explicitly observed maximum 12 reaches the cache
boundary. An absent maximum remains unavailable; the evaluator does not substitute
the table's MaxLevel, zero, a default 20 or a clamped request.

## Safe observation API

`Mode0SkillLookupObservations` contains a mode-0-entry observation and nullable
index/level/maximum. Default input reports `Mode0EntryUnavailable`. Null is an
unknown observation, not native null or integer zero. Short-circuit results mark
which observations were consumed and record the relevant source PC.

All comparisons are signed. No subtraction that could overflow, unsigned cast,
upper index bound, level narrowing or range clamp is invented. As in the native
leaf, a positive index has no extra upper-bound test here. **This is not proof
that any index is safe to dereference**: the evaluator never touches memory or
constructs a manager record.

`CacheLookupBoundary` is explicitly not successful skill loading. Manager/owner
identity, pointer validity, cache state, allocation, virtual initialization,
scripts and subsequent cast gates remain outside the component. Every decision
has `GrantsRuntimeAuthority=false`. Passing observations cannot install or cast a
skill, and the API supplies no mutable cache, callbacks or random generator.

## Verification

- Two small projects compile in Release with zero warnings/errors.
- 14 named cases cover unknown entry/fields, short-circuit ordering, negative
  values, zero, maximum equality, int32 extremes and the observed 701 metadata.
- 1,331 signed boundary combinations yield **2,690 checks PASS** in total.
  The matrix oracle uses widened signed differences; this is a branch arithmetic
  check, not original-binary emulation.
- Nine exact disassembly opcode/mnemonic checks pass, covering the three tests,
  signed branches, +0x30 load and null returns. This verifies the committed
  evidence, not a newly retrieved or re-disassembled ELF.
- Result JSON, source check and final source/DLL hashes are included here.

```sh
dotnet build tests/SkillLookupAdmission/SkillLookupAdmission.csproj \
  -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet tests/SkillLookupAdmission/bin/Release/net8.0/SkillLookupAdmission.dll
python3 tests/SkillLookupAdmission/check_source.py .
```

No original executable, real manager mutation, cache allocation, Lua, NPC
installation, Host, client, Windows or gameplay was run. The component is an
original execution-chain building block, not a playable skill expansion or
resolution of all 108 source level mismatches.
