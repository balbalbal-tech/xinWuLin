# Owned momentum General → Specified → WorldID loop

This slice executes the bounded original-order configuration work on actual managed owners. It reads the fixed original path once, applies General through the published owner/getters, constructs each temporary rule, appends it to real vector backing, writes that section's real world mappings, and only then checks the next Specified section. The approved package produces **16 held rules and 464 held world bindings**. Neither reports nor canned values populate them.

All code is new and isolated. No shared source is edited. The map is a private explicitly NEW adapter over the already approved/tested real red-black registry, not a Dictionary and not a claimed recovery of native `4f3770` or its red-black insertion body.

## Public API and ownership

- `New_OwnedMomentumSpecified.New_Load(source, limits)` creates one fresh load attempt using `Recovered_GsFileSource` and the fixed `\settings\player\momentum.ini` path
- `Observe()` returns a bounded last-boundary summary, actual rule/capacity/map counts, attempted/completed map writes, source provenance and NEW refusal
- `BorrowGeneralView()`, `BorrowRule(index)`, `ReadRuleDword`, `CopyRule` and `TryGetWorldRuleIndex` read the actual held data. Copies are defensive; views keep only the owner
- `CopyPendingRule()` returns the real pending rule only after all its constructor bytes are known. During a partial constructor it refuses; `ObservePendingDword()` returns null for unproved cells
- `Dispose()` releases owned resources and invalidates retained views. It is idempotent

A stopped attempt is terminal. There is no resume, retry, completed-work callback, caller ready token, or imported native warm-global state. Starting another attempt creates new owners. Caller serialization/exclusive ownership is required. This is one shared-configuration prerequisite, not an operation to run automatically for every Player slot.

`LoopEnded` means the managed Specified loop reached the first missing section. `NativeGlobalPublished` and `WholeNativeLoaderCompleted` remain false. No native attempt flag is read or set. No Player/pool capacity changes or Player materialization occur.

## Source order and partial values

The original block initializes `Specified_0`, then tests section existence at `a8dbc4` (slot+30). A missing section terminates immediately, without searching beyond gaps.

Each present section performs:

1. `a8d680 → a940d0`: three actual clears of `[0,24)`, `[24,48)`, `[48,56)` on the held temporary rule
2. Six pair queries at `a8d6c4`, `a8d72e`, `a8d799`, `a8d804`, `a8d86f`, `a8d8d7`
3. After each returned status0, copy General's first field then its second field. This overrides a no-comma getter's already-written first value. A NEW conversion refusal does not run this fallback; a second value already assigned by the getter remains held
4. Scalar queries at `a8d93d`/`a8d980`, defaulting to the actual same owned General+48/+52 values
5. `a8d996 → a94142`: actual append
6. `a8d9d9`: WorldID string query, then actual token/range mappings
7. `a8db7f`: increment section index; `a8db9c`: format the next name; repeat the existence test

The implementation uses the same immutable KIniFile for General and Specified. The owned General is not supplied by a caller, inferred from a zero token, or reconstructed between sections. Missing values preserve actual priors/fallbacks as appropriate.

Partial temporary construction tracks knownness separately from the CLR's physical array initialization. Unwritten cells are not exposed as zero. Complete appended records have all fourteen DWORDs known. Unused vector capacity is never exposed as a constructed rule.

## Actual vector and finite native boundaries

The native global symbol at `367a960` is24 bytes. Fresh chain `a94128 → a94244 → a9478c → a94ab4 → a94c34` sets three null pointers. The native record extent is56 bytes.

`a94142` compares end with storage-end. With capacity, `a942ec → 45d136` copies seven QWORDs, then `a94192` advances end by56. When full, the actual append caller enters the full-capacity branch of `a94356`. Its general middle-insertion branch is excluded from this feature.

The bounded growth path retains `size + max(size,1)` and the resulting powers-of-two capacity. Source maximum/overflow checks are pinned at `a9487e` and `a94c8c` (UINT64_MAX/56). Under the NEW count budget256, no source maximum is approached.

Growth allocates new backing, copies the new last record first (`a94547`), then the old prefix (`a9458f`), and invokes the proven empty suffix range (`a945d9`). Copy chain `a94a0a → a94bde → a94ca0 → a94d76 → a94e08 → 45d136` has the finite56-byte copy effects. Source element destruction closes at exact empty body `a94ccd`. Old backing is released before start/end/storage-end publication at `a94674`, `a94682`, `a946ad`.

The managed representation is a real flat `int[14*capacity]`, not a byte-observation array per field. The source native allocator/deallocator entries `1355000` (`_Znwm`/`_Znam`) and `13543c0` (delete/free aliases), length_error/bad_alloc imports and C++ unwind effects remain explicit boundaries. NEW CLR arrays, failure handling and clear/drop are not native ABI/allocator equivalence.

A failed growth clears/drops its provisional array and keeps the old published vector unchanged. In-capacity injection failure clears only the uncommitted slot and leaves Count unchanged; that rollback is explicitly NEW, with the slot still logically unconstructed. Successful growth really clears the old array before replacing ownership. No required allocation/callback is introduced during the nonthrowing scalar commit.

## WorldID parsing and actual map writes

Source getter capacity512 exposes at most511 data bytes. The empty logical result bypasses token work. Comma delimiters skip empty tokens; no Unicode conversion or extra trimming is introduced.

- No hyphen: convert the whole token with the bounded ASCII signed32 decimal-prefix policy; map only a positive result
- First hyphen present: convert only the first `min(hyphen-position,7)` bytes as the left endpoint, then convert the suffix after that first hyphen as the right endpoint
- Both conversions occur before validity checks. Positive, non-reversed ranges are inclusive; nonpositive and reversed ranges take proved skip branches
- Extra suffixes/second hyphens stay part of the conversion input. Unsupported high bytes are rejected only in the actual converted slice; bytes discarded by7/511-byte truncation are not spuriously validated
- The new-key native path constructs `(key,0)` at `4f58fe`; map lookup/insertion occurs via `4f3770`, then callers `a8dafd`/`a8db58` write current vector size minus1

The private `MomentumSpecifiedWorldMap` reuses `Recovered_IdentityRegistry.New_ForTemplateQuery8192`, separately invoking `Recovered_GetOrInsertAt4d4c58` then `Recovered_StoreMappedValueAt4caaf3`. These are actual owned nodes and actual mapped DWORD writes. Existing keys keep node/value until the subsequent overwrite; missing keys really receive zero before the later index write. A NEW injected failure between those operations leaves that default-zero node in the actual tree.

The reused registry's uint ordering equals source signed ordering on the supported positive signed32 domain. Its native-address metadata belongs to its original different caller and is not forwarded as momentum body evidence. The source `4f8e20`/`4f8e7e` lower-bound/insertion/rebalancing allocation bodies are not recovered here. The inherited40-byte node accounting is a unit of this NEW profile, not proof of native momentum node size or header/tree shape.

## Explicit NEW bounds and failure policy

Defaults and hard maxima:
- 256 rules; actual vector storage capacity at most256
- 8192 distinct world IDs, using the existing approved factory/profile
- 8192 IDs per inclusive range
- 262144 map write attempts, including duplicate overwrites and allocation refusals
- Positive single ID up to INT_MAX; a valid range's upper endpoint at most INT_MAX-1

Smaller explicit budgets are supported. Rule-count budgets do not truncate source growth capacity; e.g. three allowed records can occupy capacity4. Section formatting is bounded invariant ASCII, with logical bytes only; no native sprintf/locale/global effects are claimed. World conversion uses defined ASCII decimal prefixes, optional sign and whitespace, and zero for no digits; overflow/high-byte uncertainty is explicitly refused. General and scalar getters retain their already published domains.

The range endpoint restriction avoids the original compiled inclusive loop's final increment overflow/nontermination domain. Range-length refusal occurs after append and conversions, before entering the oversized loop. Per-node/write-budget failure retains already-mapped IDs and the already-appended rule. No refused operation is labelled an original return0 or empty success.

Boundaries before calls (`PairQuery`, `ScalarQuery`, `LookupWorldIndex`, `ReadWorldId`) and after effects (`ClearTemporary`, `FallbackFirst/Second`, `MapBindingReturned`, `StoreWorldIndex`) are deliberately distinguished. `NextSection` is the boundary before increment. Summary metadata does not perform the work. Internal failure seams throw concrete NEW exceptions and cannot return source success.

Controlled NEW refusals and CLR allocation failure return the existing stopped owner with its actual prefix. Unexpected programming/runtime exceptions dispose the owner and rethrow rather than silently claiming success. Constructor setup failure releases any acquired children. An original native exception/allocator policy is not inferred from this behavior.

## Lifetime and original resource gap

The FileSource output array is physically cleared in finally on every completed read path. Owned temporary, WorldID and vector arrays are physically cleared/dropped when released. Guarded views never retain a backing array directly.

The reused registry really releases its node-owned storage and rejects retained entries. Its existing node release drops the40-byte array reference; it does not scrub that array. Its retained bounded histories/tree metadata are not claimed to be physically cleared. The outer owner drops its private registry reference after disposal. Existing KIni internal immutable copies remain GC-managed because that module has no disposal API. Caller-supplied FileSource/archives remain caller-owned.

Native INI release `a8dbfb → 45b8e8`, process-global publication, shared flag behavior and remaining Player constructor-local effects are still separate. The original flag can become1 after a returned load attempt even when opening failed; this code gives it no success meaning. The earliest Player+871a8 native constructor gap and unresolved initial count29 remain unchanged by this independently executable prerequisite.

## Exact original input and tests

Approved settings_s.pak SHA256 `3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0`; momentum.ini10,824 bytes SHA256 `9d1979ed76068258772b3281fd8a074772365bbb533a24775219a6e5fb60b72e`.

`evidence/original-result.json` is generated from actual held rules/bindings and independently checked against original raw INI lines/ranges. It is never input to production construction. All16×56 logical rule bytes and464 bindings are checked. Complete new-load allocation after the caller's archive/source setup measured210,224 CLR bytes in the warmed test; this is neither peak memory nor native-size/pool accounting.

Debug and Release each pass943 new assertions and unchanged General2373, INI getters16731, Config953, Files49. Registry regressions pass Debug2,036,600 / Release2,036,487; node regressions100,884 /100,877 (IL assertions vary by build). There are27 static negatives (24 freshly source-derived contract integrity cases plus3 instruction-effect mutations), six poisoned incoming patterns and16 compiled behavioral mutants, each compilation success followed by assertion failure.

## KTab baseline bridge, no shared edits

The initial dependency record for this slice already contains current KTab78ac8cde59d278f823709b9b2ca2ff6e94db40fc969d7f5012f6a4042799e1a2, published in ddc7e7f8e0b05bcaf171acba61fad55b79d68eb7. An early progress message incorrectly assumed the copy was still10d; the initial hash record disproved that assumption and it was corrected before freezing.

The exact historical10d452271091e10eb580d31321f4a938656bb056b132ba6d028a3d6999a26d4d copy, current copy and unified diff are pinned here. `prepare_historical_general.py` reconstructs all32 files of the unchanged historical General strict manifest and substitutes only its declared historical KTab bytes. The strict check plus both configurations and four unchanged suites pass there. Current78ac composition is tested separately. No target file or old frozen manifest is rewritten, and arbitrary future KTab hashes are not accepted.

## Reproduce

```sh
source "$GAME_DEV_ENV"
python -B tools/gs_momentum_specified/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_momentum_specified/run_checks.py --elf "$GS_ELF" --packages "$GS_PACKAGE_DIRECTORY"
python -B tools/gs_momentum_specified/test_compiled_mutants.py \
  --settings "$GS_PACKAGE_DIRECTORY/settings_s.pak" --output "$PWD/runtime/mutants-fresh"
python -B tools/gs_momentum_specified/prepare_historical_general.py --output "$PWD/runtime/historical-fresh"
python -B runtime/historical-fresh/tools/gs_momentum_general/run_checks.py \
  --elf "$GS_ELF" --packages "$GS_PACKAGE_DIRECTORY"
python -B tools/gs_momentum_specified/prepare_isolated_validation.py \
  --published-root "$PUBLISHED_ROOT" --output "$PWD/runtime/snapshot-fresh"
```

All .NET8 projects retain default references and accepted serial `-m:1`; bare parallel Restore support is not claimed. Generated files stay under runtime directories set before SDK props. Use fresh output directories. Full-server integration is a separate parent check. Strict slice directories reject unlisted files; integration reports belong outside them. Original GS/native/Lua is never executed; worlddb and credentials are not read.
