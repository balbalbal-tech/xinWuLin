# Owned Player momentum member and original attempt gate

This slice executes the normal `KPlayer +0x871a8 → a8d350` constructor order over real scoped managed resources. One actual General/vector/map owner exists before the first member. The cold member loads the original file through the same-arena INI chain, mutates that same rules owner in source order, releases the INI, stores the attempt byte and writes its own 52-byte logical footprint. Warm members share those rules and skip loading only when the byte equals1.

The original package produces 17 sections/152 keys, then16 rules/464 bindings. Tests construct two local members, including a warm member after the borrowed VFS and INI pool have been disposed, so an accidental re-open would fail. This slice was accepted in commit5f57162. It closes one independently counted initial Player member, reducing that inventory from29 to28. It does not construct a whole Player, initialize a Player pool or change its capacity. The original pre-acceptance wording and manifest are preserved in [the documentation revision](../player-momentum-documentation-revisions/accepted-stage126/revision.json); the accepted behavior and tests are unchanged.

## Actual API and lifetime

`New_PlayerMomentumGlobals.New_ConstructFresh(files, pool, limits)` borrows actual VFS/INI-pool instances and creates its own rule owner and diagnostic backing. It executes a real attempt-byte-zero producer and the existing real General/vector/map constructors. There is no public warm-byte import, ready token, optional successful load callback or separate success flag. The existing rule limits are retained:256 rules,8192 unique IDs/range length,262144 write attempts per actual helper invocation. Map backing/node budgets remain attached to the real shared map lifetime.

`Recovered_ConstructAtA8d350()` produces one actual `Recovered_KPlayerMomentum` component. Its local storage is a52-byte array plus compact knownness. The managed reference connecting a member to its shared scope is NEW bookkeeping outside that logical layout: native offset+0 remains the source-written null word. No native pointer or CLR layout equivalence is claimed.

Members expose defensive local-byte copies and guarded views of the same shared rules. Disposing a member actually scrubs/drops its local array and detaches its managed borrow. It does not dispose shared rules. Disposing the shared owner scrubs/drops its General/vector/map and diagnostic resources, invalidates their views and leaves the borrowed VFS/pool to their own owners. Existing local member bytes remain owned by each member until its own Dispose. The original native member destructor and process atexit behavior are not recovered by these NEW lifetime APIs.

All use is exclusive. The busy guard rejects reentrant construction/disposal; it is a NEW ownership rule, not evidence for native synchronization or visibility.

## Original source and gate

The real Player callsite is `4d923b..4d924d`: add+0x871a8 at `4d923f`, then call `a8d350` at `4d9248`.

The byte at `369b1c0` lies in the RW PT_LOAD zero-fill interval `1f5af40..4b9db28`. Complete static disassembly found two direct references: read `a8d35c` and store `a8d36f`. This bounded direct-reference observation does not prove the absence of indirect access.

- `a8d35c/363/368`: load byte, xor1, test low byte. Only byte1 skips the helper; internal poison tests also check2 and255
- `a8d36a → a8d3d4`: execute the whole helper when the byte differs from1
- `a8d36f`: write byte1 only after a normal helper return, including normal file-loader null
- `a8d37a..a8d3cd`: perform all local writes after that gate

The byte means a normally returned attempt, not successful loading. The diagnostic counters and query-stage reports never decide whether the constructor skips loading. Any NEW domain, resource, diagnostic or cleanup exception bypasses the normal flag store and subsequent local stores. If an injected local-construction failure occurs after the flag was already stored, the byte correctly remains1 for the next member.

## Same global objects, source order and retry

The symbol-proved globals are General at `367a920` (56B), vector at `367a960` (24B) and map at `367a980` (48B). Direct initialization bindings are `a94009 → a940d0`, `a94018 → a94128`, and `a94047 →4f3ebe`. The existing approved managed vector/registry profiles implement actual owned container semantics. Their native storage, allocator, global-init string work, atexit registration and exception ABI remain separate boundaries; this does not claim that the original process initializer ran.

The helper first constructs a null holder (`45b8d2`), calls the real same-arena file loader `f56b28(path,0,0)`, and assigns the returned INI to that holder (`45b902`, whose cleanup has a proved null prior).

For a nonnull INI, the one existing query loop performs General reads directly into the held General state, then repeatedly constructs a temporary rule, applies queries/fallbacks, appends it and processes WorldIDs before the next section. These writes are visible in the same actual owner before INI Release. There is no owner replacement or success-only bulk publication. The new internal entry throws strict failures; it cannot mistake the old convenience API's `Stopped` return for a normal native return.

Every helper invocation resets the section index at the actual `a8d631` position after General. Prior General values, vector records and map nodes survive a failed attempt. A later cold call repeats General and starts `Specified_0`, appending to the existing vector. Mapping still stores its actual `vector.Count-1`, as at `a8dafa/fd` and `a8db55/58`. Tests retain the inserted default-zero map node across failure and verify that the retry overwrites that same node with the new appended index.

The current per-call temporary and token arrays are actually scrubbed/dropped on exit, including failure. That cleanup applies only to managed substitutes for the source stack scratch; it never clears the shared General/vector/map. A local-index observation of-1 before `a8d631` means NEW unobserved diagnostic state, not a fabricated source store. Old public fresh-load/owned-reader APIs retain their terminal `Stopped` behavior and original cleanup policy.

## Null input and real diagnostic effect

The closed VFS decides Missing from actual owned data. A normal short-read result also makes `f56b28` return null after actual INI/file Release. Both reach `a8d43c → printf("Failed to load file: %s", fixedPath)`, whose return value is ignored. An empty file is distinct: it returns a real parsed empty INI and executes the General/section loop.

At that original diagnostic point this profile actually copies `Failed to load file: ` followed by `\settings\player\momentum.ini` into an owned50-byte destination. There is no newline. Before the call, CLR-zero backing remains source-unknown; a constant format string alone is not a performed action. Prefix and full-write failure tests observe the real bytes/knownness. A diagnostic exception propagates and does not set the attempt byte. `New_MomentumDiagnosticView` copies only a completed real record and rejects access after actual owner disposal.

The destination, two managed copy boundaries and lifetime are explicitly NEW. No stdout, libc buffering, errno, negative printf return or native throwing behavior is claimed. There is no empty logging callback and no logging-status authorization of the gate.

## INI release and exception prefix

Normal tail `a8dbfb` and exceptional cleanup `a8dbe1` both call `45b8e8 →45bade`. A nonnull holder invokes INI virtual+0x10 Release; only its normal return permits the holder-null store at `45bb17`. The null branch has no resource effect and is proved by the full helper body.

The composition really executes the held lease Release. An exception preserves the same shared rule prefix, prevents the normal gate/local tail and uses the already-proved owner/generation-targeted drain if normal Release failed. A single error keeps the same exception object/dispatch; combined errors retain operation then release/drain order. This is explicit NEW managed behavior, not native unwind/termination equivalence. Even an internal test fault just before Release still performs the actual owned Release.

A failed constructor does not publish its local member. Its actual backing is scrubbed/dropped and a bounded known-mask records the prior write prefix. Tests retain the physical arrays and inspect their real cleanup. This is not an assertion of immediate CLR collection or native deallocator hooks.

## Proved local write footprint

The whole source constructor span `a8d350..a8d3d4` closes these writes:

- +0:8-byte null at `a8d37a`
- +8:DWORD0 at `a8d385`
- +c:DWORD10 at `a8d390`
- +10,+14,+18:DWORD0 at `a8d39b/a6/b1`
- +1c..+33:24-byte memset0, `a8d3cd →memset@plt`

All52 logical bytes become known only after their actual stores execute. Later bytes are unrepresented/unknown. This is a constructor write footprint, not native sizeof or evidence that the neighboring offset defines this type's extent. Poison tests verify each ordered prefix and untouched future bytes before NEW failure cleanup.

## Exact shared delta

Only two existing production files change:

- `MomentumSpecified/New_MomentumSpecified.cs`, before `db95b1b9b00a18c1a2315ab1c9cb859494a018aa5fd4133ddb1d75634f3d81eb`: friend declarations; an actual shared-profile factory and strict same-owner entry; exact section reset in the unique existing loop; bounded per-call scratch cleanup and descriptive comments
- `Configuration/Recovered_KIniResources.cs`, before `34528d4c40c7899cf2881031e366c093d24e8dcb1ff36132dd1b7660771b74a3`: friend declarations only

Full before files, exact replacements, unified diffs and before/after hashes are frozen in `evidence/shared-delta.json`. Old public load method bodies are compared byte for byte. General, VFS, IniFileLoad, Files, package cache and all existing csproj files remain unchanged. The new PlayerMomentum project references IniFileLoad and MomentumSpecified one way.

## Reproduction and validation

Use the already installed official .NET8 environment. Set `GAME_DEV_ENV`, `ELF`, `PACKAGES`, `LOOSE_NPCS` and `TARGET` to the SDK environment script and authorized input/target locations. From the delivered slice root:

```sh
source "$GAME_DEV_ENV"
python -B tools/gs_player_momentum/check_whitelist.py --published-root "$TARGET"
python -B tools/gs_player_momentum/run_checks.py --elf "$ELF" --packages "$PACKAGES" --loose-npcs "$LOOSE_NPCS"
python -B tools/gs_player_momentum/test_compiled_mutants.py --settings "$PACKAGES/settings_s.pak" --output runtime/mutants-review
python -B tools/gs_player_momentum/run_history.py --elf "$ELF" --settings "$PACKAGES/settings_s.pak" --output runtime/history-review
python -B tools/gs_player_momentum/prepare_isolated_validation.py --published-root "$TARGET" --output runtime/fresh-review
```

Run the same `run_checks.py` from the fresh root to reproduce the isolated matrix. It builds normal default project references with accepted serial `-m:1`, with no reference substitution or original GS/native/Lua execution. Bare parallel restore/build retains the previously reported unexplained exit1 limitation; it is not claimed fixed here.

The current and fresh matrices include the new gate suite and16 unchanged suites: same-arena file load, owned-reader, INI resource, VFS, package cache, old materialized file release, Pak, two Tab suites, Specified, General, INI getters, Configuration, Files and two registry suites. Original result JSONs are compared byte for byte. Three older strict snapshots are reconstructed by original hashes: IniFileLoad251, owned-reader154 and Specified102 files; their original checkers and core dual-configuration tests run unchanged.

Final detailed results are in `evidence/validation.txt`, `current-results.json`, `snapshot-results.json`, `history-results.json`, `history-bridges.json` and `compiled-mutants.json`. Injected allocation/operation failures are deterministic tests, not claimed real process OOM or asynchronous exception tests. Native concurrency, host globals/hooks/stdout/unwind and the rest of Player construction remain outside this profile. Full-server integration and publication are parent checks.
