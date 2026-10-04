# Actual owned momentum General rule

This finite feature owns one compact, real `int[14]` rule and reads the original fixed momentum path through the published Files → PAK → KIni components. Its constructor performs the three original clear effects and its General operation performs all eight original queries in order on that same backing. It does not allocate a Player, change capacities, write the shared flag, or finish the complete momentum loader.

No shared source changes. Dependencies pin the published KIni getter version `247aa751d87165264a44c9ae6f6c70c73dd074a9e849c95b82577a694d10dbd6`, ByteContract `16a1ac4e7cc88f8f8a7c4aa0cd19ee96337f0bc8a2e6e4998b5bebfd1dc5b3b0`, KTab `10d452271091e10eb580d31321f4a938656bb056b132ba6d028a3d6999a26d4d`, and exact Files/PAK sources. The old sources remain byte-identical in the snapshot and target.

## Finite static closure and genuine priors

`a940d0` has a complete bounded normal body ending at `a94128`. It performs exactly three `memset` calls, with no object reads:

1. `a940ed`: 24 zero bytes at offset 0
2. `a94107`: 24 zero bytes at offset 24
3. `a94121`: 8 zero bytes at offset 48

All 56 bytes are covered, without padding or an unwritten hole in this represented extent. The symbol `_ZN15KPlayerMomentum29ms_sGeneralMomentumChangeRuleE` identifies the original 56-byte global at `0x367a920`. At `a93fff`, GOT `1e8ccb8` loads that exact global; `a94006` passes it as `this`; `a94009` calls `a940d0`. The global resides wholly in the RW PT_LOAD zero-fill region. The wrapper `a940ba` is also present at `.ctors` slot `1c1ccd8`; its initializer contains earlier external string work. This is a static binding, not an observation that the entire initializer executed.

The nested original type spelling `KPlayerMomentum::MomentumChangeRule` is independently present in the exported vector destructor symbol. API names remain explicitly recovered/NEW aliases. The code neither maps the global nor uses ELF zero-fill metadata as evidence of a live host state. It executes its own three clears on a fresh actual allocation. Construction must complete before an owner is returned. A NEW partial-construction failure clears and drops any acquired array and publishes no rule.

The sole prior-state choices are:
- the actual completed owned constructor's zero values
- values already held by this same object after preceding successful or partial reads

There is no native-global import, arbitrary `ready` flag, unknown value converted to zero, or caller callback supplying successful effects. NEW allocation and CLR failure/cleanup are explicit adaptations, not native allocator/EH equivalence. Warm measured constructor plus Dispose allocation is 160 CLR bytes/rule on the tested SDK, distinct from the 56-byte logical layout and from retained/peak memory. No large pool is materialized.

## API

- `New_OwnedMomentumGeneralRule.Recovered_ConstructAtA940d0()` creates the actual owner
- `Recovered_ApplyGeneralAtA8d446(KIniFile)` performs General queries using an already available immutable plain INI
- `New_ReadGeneralFromFileSource(Recovered_GsFileSource)` reads only `\settings\player\momentum.ini` through the actual existing FileSource, parses it, and performs the same General operation
- `Recovered_ReadDword(byteOffset)` and defensive `Recovered_CopyDwords()` observe current actual values
- `Recovered_BorrowView()` returns a guarded view which retains only the owner, not an array
- `Recovered_ObserveLastAttempt()` is a bounded last-attempt summary; it does not accumulate history or drive execution
- `Dispose()` physically clears then drops the owner's array; retained views reject reads afterward. It is idempotent. This disposal is NEW; no original rule destructor or INI Release is claimed

Exclusive ownership/use is required. These methods provide no concurrent-mutation or native thread-visibility equivalence. Precondition rejection leaves the previous attempt and data unchanged. Repeated Apply never implicitly reconstructs or clears the rule.

## Exact query effects

The General block `[a8d446,a8d631)` has eight virtual queries and no return-driven branch. The source receiver resolves to the existing concrete KIni slot 0x60 (`f57f06`) or 0x50 (`f57e12`). Every key, section operand, output address, slot and order is independently decoded and checked in the static verifier.

- `a8d482`, ChangeWhenKillPlayerTimes: first +0, second +0x18
- `a8d4c1`, ChangeWhenKillNpcTimes: first +4, second +0x1c
- `a8d500`, ChangeWhenKillBossTimes: first +8, second +0x20
- `a8d53f`, ChangeWhenKilledByPlayerTimes: first +0xc, second +0x24
- `a8d57e`, ChangeWhenKilledByNpcTimes: first +0x10, second +0x28
- `a8d5bd`, ChangeWhenKilledByBossTimes: first +0x14, second +0x2c
- `a8d5f6`, IncreaseOnlineCycSec: single integer +0x30, explicit source default 0
- `a8d62f`, DecreaseOfflineCycSec: single integer +0x34, explicit source default 0

Each pair still writes second before first. Missing pairs preserve both actual priors; no-comma pairs write only first and return 0. General ignores that status for control flow. It does not apply the later Specified fallback. The final two missing scalar queries really write their source default 0. There is no General SectionExists gate: a missing General section still executes eight queries.

`CompletedQueries` increments only after a getter returns and any scalar assignment occurs. `CurrentQueryIndex` identifies the attempted query on partial failure. ReturnedStatusBits only describes indices below CompletedQueries. The failed pair's second assignment remains directly in the held array when first conversion is rejected. The existing exception message identifies that source prefix. A later retry uses those actual retained values. No failure rollback or invented completed return is introduced.

The pair getter reuses its explicit NEW ASCII/signed-32 guarded domain and 63-data-byte truncation. The two scalar getters reuse the unchanged published KIni integer contract (31-data-byte truncation, deterministic byte decimal-prefix conversion, signed-32 overflow refusal). This feature does not silently replace or expand that older scalar contract, infer a native locale/provider, or assert native `atoi` behavior outside its established subset. Imported libc bodies are never executed.

## File/resource and failure boundaries

Fixed-path reading is an explicitly NEW composition through the existing immutable FileSource, not an implementation of every original `f56b28`/smart-pointer call or host loader effect. Source identifiers are supplied provenance labels, not authentication or proof of native mounts. Loose-file precedence, original byte-path hashing, first matching PAK selection, and no fallback after selected decode failure all come from the actual existing component.

Outcomes are specific:
- `UnobservedFixedPath`: supplied sources do not establish the path; not an observed native open-null result
- `NewSelectedDecodeRejected`: selected source cannot be decoded by the supported adapter; no later-package retry
- `NewSelectedIniRejected`: accepted/opened bytes are outside the plain parser domain; zero General queries, current rule preserved
- `NewGetterDomainRejected`: actual query prefix remains in the rule; current query may already have written second
- `GeneralStageCompleted`: the eight General queries returned; no promise about the rest of momentum or Player

Unexpected managed failures propagate, with a bounded failure outcome. Internal tests inject concrete NEW failures at constructor and query boundaries. They never represent native allocation failures or original return codes.

The fresh byte array returned by FileSource is physically cleared in `finally` on success and failure. Origin/hash metadata is prepared before General writes. After each individual getter returns and its output is assigned, the production step only updates scalar summary fields. Later queries still perform their own NEW getter allocations before their own writes; a later managed failure can therefore retain earlier completed updates. No extra diagnostic heap allocation is required between a query's output assignment and its completed-count update. The local KIni object exposes no disposal API: its private immutable copies are left for GC when local ownership ends. This feature does not falsely claim their physical clearing, native smart-pointer release, native allocator hooks, or exact original resource lifetime. The caller's FileSource/archive remains caller-owned.

## Original input and complete concrete result

The approved original settings_s.pak SHA256 is `3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0`. Its momentum.ini is 10,824 bytes, SHA256 `9d1979ed76068258772b3281fd8a074772365bbb533a24775219a6e5fb60b72e`. All eight General getters return 1 and lie in the tested supported domain.

The complete 14 DWORD result, in increasing byte-offset order, is:

```text
1, 1, 1, 1, 1, 1, 2, 100, 1, 0, 0, 0, 360, 360
```

`evidence/original-general-result.json` is reproduced byte-for-byte from actual owned reads, not used to initialize the object. Tests reconstruct and compare all 56 logical bytes. Input/archive content is inert source data. No original GS/native/Lua code is executed; worlddb is not read.

## Validation and reproduction

Debug and Release each pass 2,373 new assertions, unchanged INI getters 16,731, Config 953 and Files 49. The final 14 compiled mutants all build successfully and fail behavioral assertions (exit -6). Static checks pass 26 negatives and six incoming patterns. A fresh 32-file whitelist-only snapshot reproduces the actual original General result JSON exactly. See `evidence/validation.txt`.

New tests cover poisoned incoming backing and three exact clears; partial construction cleanup; repeated same-object loads; missing/no-comma values; first/second pair refusal and scalar overflow at every query; all 16 before/after-query failure boundaries; real package values; missing/malformed/partial files; no decode fallback; defensive copies, retained views and physical clearing/dropping. Static negatives distinguish source-contract integrity checks from three perturbed constructor instruction effects, plus six poisoned incoming byte patterns. Compiled mutants must build and then fail behavioral assertions.

```sh
source "$GAME_DEV_ENV"
python -B tools/gs_momentum_general/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_momentum_general/run_checks.py --elf "$GS_ELF" --packages "$GS_PACKAGE_DIRECTORY"
python -B tools/gs_momentum_general/test_compiled_mutants.py \
  --settings "$GS_PACKAGE_DIRECTORY/settings_s.pak" --output "$PWD/runtime/mutants-fresh"
python -B tools/gs_momentum_general/prepare_isolated_validation.py \
  --published-root "$PUBLISHED_ROOT" --output "$PWD/runtime/snapshot-fresh"
```

All projects use .NET8 default references and the accepted serial `-m:1` build. No bare parallel-build support is asserted; the earlier unexplained parallel Restore exit 1 is unchanged. New tests and unchanged INI-getter, Config and Files suites run in Debug and Release. Full-server integration remains a separate parent check. The strict whitelist rejects extra files inside this slice's source/test/tool/doc directories; parent integration metadata should be outside them.

## Remaining earliest Player gap

The `Player+0x871a8` initializer and full original `a8d3d4` loader remain unclosed. This slice completes only an independently owned fresh rule and its General phase. The later Specified rule construction/append/reallocation, WorldID token/range parsing and map writes, whole-loader resource effects and shared attempt flag remain separate. The 29 unresolved initial Player positions do not decrease merely because this prerequisite is now executable.
