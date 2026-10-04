# KIniFile momentum getter prerequisites

This slice adds two executable managed getters to the existing read-only INI object. It reads its actual stored section/value bytes and writes caller-owned integer locations. The original class name is confirmed by `_ZTV8KIniFile` at `0x1c265c0`; method names remain `Recovered_` semantic aliases.

Only `server/GS/Configuration/KIniFile.cs` changes, by one appended block. Its complete before copy, exact unified diff, before/after SHA256 and unchanged dependencies are frozen. ByteContract, parser and previous methods are unchanged. Current KTabFile is the separately published `10d452271091e10eb580d31321f4a938656bb056b132ba6d028a3d6999a26d4d` version.

## API and executed state effects

- `int Recovered_SectionExists(ReadOnlySpan<byte> section)`: original slot `+0x30`, complete body `[0xf574d0,0xf57587)`. Uses the existing bracket-normalization and signed-byte hash, then checks actual section storage. Hash collisions retain original identity. Returns 1 for a stored hash, otherwise 0. A section heading without an accepted key does not create a node, established by the complete parser range `[0xf57192,0xf572cf)` and its sole insert/replace call `f5727e -> f578d6` on accepted key lines.
- `int Recovered_GetIntegerPair(ReadOnlySpan<byte> section, ReadOnlySpan<byte> key, ref int first, ref int second)`: original slot `+0x60`, complete body `[0xf57f06,0xf57fbd)`. No optional priors and no `out` parameters. Callers must supply genuine prior values; the API does not turn unproved global storage into known zero. Future unknown-state callers require explicit state/knownness handling before using these concrete refs.

The pair getter fixes query capacity to 64, so only the first 63 stored data bytes are visible. This is byte truncation, with no Unicode conversion. Existing `Recovered_GetString` found semantics reproduce the internal query `f57c12` logical bytes; its no-default missing result is inspected before any output write. The NEW return container differs from the original local C buffer and its padding, which are not exposed.

1. Missing section or key: return 0, neither caller location is written
2. Found with no comma in those 63 bytes: execute first conversion and write first; preserve second; return 0
3. Found with a comma: use the first comma, convert/write second, then convert/write first; return 1

Found blank/nonnumeric segments within the supported numeric domain convert to zero. A second comma belongs to the second numeric suffix; it is not a second delimiter operation. A comma originally at byte 63 or beyond is truncated away. A comma at byte 62 leaves an empty second segment, which writes zero before first.

Original evidence:
- `f57f39`: R8D=64; `f57f45 -> f57c12` query
- `f57d51 -> strncpy`, `f57d65`: force final buffer byte NUL
- `f57f51`: missing branch to status 0, bypassing both output stores
- `f57f5f -> strchr(',',...)`; `f57f73`: split local buffer at first comma
- `f57f81 -> atoi`, `f57f8d`: **second** DWORD write
- `f57f96 -> atoi`, `f57f9f`: **first** DWORD write
- `f57fa6`: status is whether the comma pointer was nonnull, not whether first was assigned

Both refs may designate the same complete integer: second is written first, then first becomes the final value. Missing leaves the alias unchanged. Unsafe partial-byte overlap, null/dangling pointers and output/input-storage aliasing are outside this managed API. Input bytes are owned by the immutable parser, never aliased with caller integer refs.

## Explicit NEW numeric and failure policy

The imported `atoi` body, original libc/locale, allocator, native exception/global behavior are not recovered or executed. PLT/GOT relocation identities for `atoi`, `strchr`, `strncpy`, `strcpy` and `strcat` are pinned. Within the managed profile, each executed numeric segment must contain only ASCII bytes and its decimal prefix must fit signed 32 bits. The unchanged `AtoiDefined` supports ASCII whitespace, optional sign, decimal prefix, and zero if no digits. It rejects overflow. High bytes anywhere in an executed truncated segment are conservatively refused, even if after a decimal suffix; high bytes outside the truncated 63 bytes are never inspected by the numeric guard. Raw section/key hashing still supports signed high bytes.

Conversion guards run in source order, not in an eager validation pass:
- A NEW second-conversion refusal preserves both priors
- A NEW first-conversion refusal after a successful second write preserves that second write, including when both refs alias
- A NEW first-conversion refusal without a comma preserves both priors

`ArgumentException` messages identify the conversion/source prefix and whether the second write has occurred. An exception does not claim that the original function returned 0 or completed. These semantics deliberately permit partial mutation; there is no rollback. Query/result/copy allocations occur before any output write. On the successful path after a write, only span operations, scalar arithmetic and direct ref assignment remain; no further mandatory managed allocation is introduced. Exception-object allocation can itself fail, and physical CLR allocation/GC/EH behavior is not native equivalence. No simulated native allocator failure is reported as tested.

Existing NEW safe parser/name/input bounds still apply: embedded NUL rejected, section names limited to 61 unbracketed or 63 already-bracketed bytes, input capped at 8 MiB, unsafe accepted key lines lacking '=' rejected. Current old tests are rerun unchanged.

## Scope and remaining Player gap

This closes the two getter prerequisites, not the momentum loader or `Player+0x871a8`. The earliest original-order gap remains `4d9248 -> a8d350 -> a8d3d4`. No shared flag is read or set by this slice, and flag=1 is not given a successful-load meaning. The original caller writes that byte after a returning loader even if the loader's open branch failed.

Remaining work is actual General prior-state handling, per-specified-rule construction, vector append/reallocation, world-ID token/range parsing and map assignments, file/resource release, and an explicit NEW owned configuration lifetime/failure profile. General ignores pair status; specified rules replace both outputs with General values on pair status 0, including the no-comma partial-write case. Those caller behaviors are not implemented here. The initial Player unresolved count remains 29. No later Player member, pool/capacity, gameplay or database work is included.

## Validation

Debug and Release each pass 16,731 new getter assertions, unchanged Config 953 assertions, and current Tab getter 39,023 assertions (14 scenarios, including its original inert package/loose tables). Historical FROZEN reconstruction and 193 original static witness checks pass separately. The new getter proof has 28 negative contract cases. All 10 compiled behavioral mutants compile successfully and fail runtime assertions (exit -6). See `evidence/validation.txt` for the exact validation record and final whitelist snapshot results.

## Reproduce

Set `GAME_DEV_ENV` to the official approved SDK setup and supply the approved original ELF and inert source package/table paths:

```sh
source "$GAME_DEV_ENV"
python -B tools/gs_ini_momentum_getters/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_ini_momentum_getters/run_checks.py \
  --elf "$GS_ELF" --settings "$SETTINGS_PAK" --loose-npcs "$LOOSE_NPCS"
python -B tools/gs_ini_momentum_getters/test_compiled_mutants.py --output "$PWD/runtime/mutants-fresh"
python -B tools/gs_ini_momentum_getters/prepare_isolated_validation.py \
  --published-root "$PUBLISHED_ROOT" --output "$PWD/runtime/snapshot-fresh"
```

The runner creates a fresh historical dependency tree; do not reuse its `runtime/ini-momentum-validation/historical` directory. Repeat in a new whitelist snapshot. It restores original INI and the separately saved pre-Tab bytes only in that historical tree, verifies the historical Config FROZEN hashes and original static witnesses, then builds/tests current composed INI+Tab sources separately. It never copies historical Tab over the current shared source.

Managed new/old/Tab tests run Debug and Release with .NET8 default references and accepted serial `-m:1`. This does not establish bare parallel-build support; a prior unexplained parallel Restore exit 1 remains outside this slice. Compiler mutants build separately and must be killed by runtime assertions, not compilation failure. The strict whitelist covers only this slice's new test/tool/doc directories plus the one explicitly hashed changed shared source; parent integration reports should remain outside those directories. All outputs go under runtime paths configured before SDK props. Original GS/native/Lua code is never executed.
