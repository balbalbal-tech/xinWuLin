# Two fixed prefixes on the same Player owner

The existing `New_PlayerConstructionPrefix.New_ConstructPrefixAt4d9010(globals)` still returns exactly the first33 calls, pending `4d9290 -> 4f42e0 / Player+872e8`. The added `New_Construct34CallPrefixAt4d9010(globals)` returns the first34 calls on that same owner type and stops before `4d92a2 -> 4f2a98 / Player+87328`.

The extended entry does not build or wrap an old root. It constructs one prefix owner and passes that very object to the real +268 child. Both public factories accept only the existing real `New_PlayerMomentumGlobals`; neither accepts a completion count, readiness flag, imported completion token or success callback. The original stage enum values0–3 are retained; PendingMemberAt4d92a2 is appended as4. The new source-order suffix calls the accepted `Recovered_PlayerChild872e8.Recovered_ConstructAt4f42e0()` after the actual prior33 returns.

The accepted independent-member inventory remains27. This composition closes no additional independent member and creates no full Player, pool slot, identity or ServerReady claim. Original GS/native/Lua execution and unrelated parsing work are outside this slice.

## Exact three-file shared change

The baseline is accepted main `fd66e39ad0b89ab6be6d40a93a65f18b3321c064`. Only these existing files change:

- New_PlayerConstructionPrefix.cs: two fixed entry paths, exactly33/34 held/release slots, the actual +872e8 factory and same-child observation routing
- PlayerPrefixSourceFacts.cs: append the34th source record and the new test friend assembly
- Recovered.GsPlayerConstructionPrefix.csproj: add the already accepted member project reference

`evidence/shared-delta.json` records exact before/current SHA256 values. Full original bytes are preserved under `evidence/before/`, and `evidence/shared.patch` must apply forward and backward byte-exactly. The checker verifies all three directions: archived-before identity, current identity and reversible patch output. Every other dependency remains byte-exact to the accepted checkout.

The old33 test source, original result, source contract, strict whitelist and component evidence are retained unchanged. Their old static verifier correctly expects33 inventory rows, so it is run in an explicit fresh historical tree restored from the three exact before files. It is not silently repinned to accept34 rows. The current verifier independently checks the unchanged first33 facts and bytes plus the one actual additional call. Historical rebuilding is limited to the original33 prefix test in Debug/Release; the17 unaffected component suites are not rerun here.

## Source and lifetime boundaries

The original ELF identity remains `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The first34 normal-call prefix is the645-byte span `[4d9010,4d9295)`. Its contract pins complete bytes and the next setup/call. All original first33 source facts, vptr/self witnesses and unknown-layout boundaries remain unchanged.

The old entry allocates33 reference slots and33 release slots; the new entry allocates34 of each. No second root or native-sized Player array is allocated. The new member observation reads the same held approved header. Its12 unwritten bytes and the16-byte gap before+87328 stay Unknown. The previous large root hole also stays Unknown.

Both entries borrow the same shared momentum owner and run the actual cold/warm gate in original order. Real INI Release failure still prevents return of the momentum member and all later calls, preserves the actual shared rule writes, and permits the same approved retry behavior. Disposing either local prefix does not dispose shared rules or providers. Disposing the borrowed shared owner invalidates shared queries while leaving actual local bytes observable through an otherwise live prefix.

Cleanup processes actual returned children in reverse call order. The extra member runs its accepted fresh-only cleanup and explicit NEW reference drop. If it refuses cleanup, the prefix retains that same member and drains the other33 children. The existing NEW cleanup exception retains the actual prefix for explicit retry. Tests restore only deliberately poisoned test preconditions; production does not repair unknown state. Old immutable projections still receive reference drops without claims of native destruction or physical scrubbing. Complete C++ EH, the original full Player destructor and later members remain unclosed.

## Validation and allocation diagnostics

The unchanged33 suite is run against both exact-before and current source. The new34 suite also checks both public entry paths: the entire previous bounded observation surface, same +268 owner identity, actual new-member observations, all70 new-path pre/post/vptr/publication boundaries, real shared-rule/INI failure and retry, reverse cleanup and retained views/resources.

Warm construction plus disposal is measured separately for each fixed entry. On this runtime the old33 entry allocates361,016 CLR bytes; the new34 entry allocates361,176, a160-byte increase associated with the additional reference/release capacity and actual owned member/header representation. These are local warm allocation diagnostics, not retained/peak memory, native sizeof or pool-capacity estimates. The old33 value must be reported from both measured runs rather than assumed from unchanged behavior. Tests enforce only the existing NEW2,000,000-byte regression ceiling.

Both configurations pass530,409 assertions/73 fault cases for the unchanged33 test and556,796 assertions/73 cases for the new34 test. Exact-before33 and current33 PASS text, golden result JSON and warm allocation diagnostics match. All10 compiled behavioral mutants are rejected after a passing baseline. A fresh source-only tree passes the same11 current checks in both configurations, with all277 selected source/tool/project files byte-exact. Detailed results are recorded in evidence. A complete server build is left to independent integration acceptance.

## Reproduction

Set GAME_DEV_ENV to the approved SDK environment, ELF and SETTINGS to the original pinned inputs, and PUBLISHED_ROOT to the reviewed checkout:

```sh
source "$GAME_DEV_ENV"
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export UseSharedCompilation=false DOTNET_CLI_USE_MSBUILD_SERVER=0 MSBUILDDISABLENODEREUSE=1
python -B tools/gs_player_construction_prefix34/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_player_construction_prefix34/check_shared_delta.py
python -B tools/gs_player_construction_prefix34/run_checks.py --elf "$ELF" --settings "$SETTINGS"
python -B tools/gs_player_construction_prefix34/prepare_history.py --published-root "$PUBLISHED_ROOT" --output runtime/before-review
python -B runtime/before-review/tools/gs_player_construction_prefix/run_checks.py --elf "$ELF" --settings "$SETTINGS" --new-only
python -B tools/gs_player_construction_prefix34/test_compiled_mutants.py --settings "$SETTINGS" --output runtime/mutants-review
python -B tools/gs_player_construction_prefix34/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/source-only-review
```

Run the current run_checks.py from the fresh source-only root as well. Both snapshot tools copy only selected source/evidence files, never bin/obj/cache. All builds are serial `-m:1` with default references.
