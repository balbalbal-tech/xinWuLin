# Actual first33-call Player construction prefix

`New_PlayerConstructionPrefix.New_ConstructPrefixAt4d9010(globals)` now executes the first33 calls of the original Player constructor in order, holds their actual returned components, writes the proved derived symbolic vptr after the base returns, and stops before `4d9290 -> 4f42e0` at Player+872e8. There is no existing full Player prefix being patched: the old Lifecycle.KPlayer callback fixture and ActorPool index observations remain separate. This is a usable owned partial-construction object with guarded byte/rule observations, not a completed KPlayer or an active pool slot.

The borrowed `New_PlayerMomentumGlobals` is the actual existing shared General/vector/map/attempt-byte owner. The prefix does not create or replace it. The real momentum call at4d9248 must return before the three already implemented calls at4d925a,4d926c,4d927e occur. Cold construction uses the real VFS -> same arena INI -> General/Specified -> Release chain; warm construction follows the actual byte==1 gate. Missing and actual short-read-null returns also advance the attempt byte before later members. Exceptions preserve the shared prefix and prevent later calls. Returning32 embedded members plus the base is not completion of the remaining28 initial members,23 later phases,100 direct root stores, complete cleanup or pool materialization. This composition does not further reduce the independently tracked28-member count.

## Ownership and actual observations

The private owner holds33 bounded managed references and33 bounded release records, plus the actual already-approved child state. At+268 the existing typed child receives this very prefix owner as its second argument. It is an identity association, not construction/authentication evidence. The root current-vptr state changes only after the actual Core factory returns at4d9026; the derived symbolic address point1c20cf0 is then recorded at4d903a. The private Core object remains the historical base projection; the public root view reports the actual subsequent derived state.

Every byte observation routes to the same held child. Tests mutate the real momentum52B array and task backing and observe those mutations through the prefix. Symbolic functions/vtables/self references and the NEW40x8 backing identity have no fabricated raw pointer bytes. Native std::string representation remains unknown; the separate string-length view reads the actual approved empty-byte-string object. Its later assignment at4d9b7e is unexecuted here. Earlier immutable proof objects keep their existing represented knowledge without being upgraded into mutable native layouts.

There is no native-sized root array. In particular, the264,192 task bytes are the two existing actually held backings, while the262,144-byte hole at+47120 is never allocated or marked zero by this owner. Unwritten padding, gaps between proved extents, root fields whose stores occur after this stop, and all later positions remain unknown. Represented extents come from the independently published components, not from subtracting adjacent placements or guessing sizeof. The exact bounded empty member at+6838 is still actually constructed and held.

The public view retains only the prefix owner, never an independently disposable raw child or backing. All reads require a live local owner; a retained local view fails after prefix disposal even when shared rules remain alive. Local prefix disposal never disposes the borrowed VFS, INI pool or shared momentum owner. Conversely, disposing that shared owner invalidates shared queries through a surviving local member, without magically clearing the local52B bytes. No caller-supplied ready flag, prior-completion token or successful callback enters this API.

## Failure and lifetime profile

An operation failure stops immediately, records only actual returned calls, and really processes completed children in reverse call order. Existing IDisposable components execute their already approved cleanup; immutable old projections only have their private references dropped. The latter action does not claim native destruction, physical scrubbing or immediate garbage collection. Known source cleanup distinctions inside each old component remain intact; the complete original Player destructor/unwind is not claimed recovered. The local momentum Dispose is explicitly NEW managed cleanup because no matching source member destructor was proved.

Cleanup continues after an individual failure. Successfully disposed/dropped children are removed and recorded only after that operation. A component whose actual Dispose refuses cleanup remains held. `New_PlayerPrefixCleanupException.New_RetryCleanup()` can retry the retained actual owner; it neither repairs state nor grants access to a ready Player. The internal test deliberately poisons a fresh tree root to provoke the real old-component refusal, verifies the other32 references are drained, then explicitly restores that test-only fresh precondition before retrying real cleanup. This does not establish automatic repair of unknown runtime state. Reads remain guarded during incomplete cleanup.

Single operation errors preserve their exception identity. Multiple cleanup errors preserve reverse-operation order; operation plus cleanup errors are ordered operation first. These are explicit NEW managed rules, not equivalence to original C++ EH, allocator hooks or process-global shutdown. Deterministic fault seams are internal test-only controls that throw at real boundaries, never production callbacks returning fake success. No real process OOM claim is made.

## Static authority and tests

The original ELF is pinned to `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The first33-call span `[4d9010,4d9283)` has627 bytes and SHA256 `1be142c419d607d4b0c4011fb9420b005a4e9bcec31fedb5e8c7cee8868bf917`. The checked inventory includes actual second-argument self setup, vptr relocation/load/add/store instructions, momentum placement, next-call setup and the real pool constructor call. No original GS/native/Lua code is executed.

Validation includes actual original16 rules/464 bindings, cold and hot prefixes sharing the same owner, Missing and short read, strict getter/rule-budget rejection, actual INI Release failures with preserved shared rules and successful original-order retries, all33 pre/post call failure points, vptr/publication points, retained views/backings and cleanup continuation/retry. Existing Character, string and Player component suites plus PlayerMomentum are rerun unchanged against current default project references. The previous gate's accepted c17d743 documentation correction (29 to 28 independently unresolved initial members) is included explicitly. Its original README and strict manifest remain byte-exact in the published documentation-revisions bridge; the current manifest changes only that README hash. No historical production or test source is repinned. The finite matrix passed74 steps in Debug and Release:530,409 assertions and73 injected failures per prefix run, plus17 unchanged component suites. All14 bounded compiled behavioral mutants were rejected after a passing compiled baseline. A fresh source-only snapshot also passed both configurations with identical assertions and unchanged source/tool/project hashes. Detailed results are in evidence.

One warmed construction-and-disposal measurement allocates361,016 CLR bytes on this test runtime, excluding one-time JIT/static metadata and the preexisting globals/providers. This is one local allocation measurement, not retained/peak size, a native sizeof, an1800-player pool estimate or a capacity recommendation. Tests enforce only a NEW2,000,000-byte allocation-regression ceiling for that single operation. No pool or capacity is changed.

Only accepted serial `-m:1` builds are claimed. The prior unexplained bare parallel restore exit1 remains outside this slice; no parallel-build fix or full-server build is claimed here.

## Reproduction

Set GAME_DEV_ENV to the approved official SDK environment script, ELF to the original ELF, SETTINGS to the original settings_s.pak, and PUBLISHED_ROOT to the reviewed dependency checkout. From this delivery root:

```sh
source "$GAME_DEV_ENV"
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export UseSharedCompilation=false DOTNET_CLI_USE_MSBUILD_SERVER=0 MSBUILDDISABLENODEREUSE=1
python -B tools/gs_player_construction_prefix/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_player_construction_prefix/run_checks.py --elf "$ELF" --settings "$SETTINGS"
python -B tools/gs_player_construction_prefix/test_compiled_mutants.py --settings "$SETTINGS" --output runtime/mutants-review
python -B tools/gs_player_construction_prefix/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/source-only-review
```

Run the same run_checks.py with `--new-only` from the fresh source-only root for both configurations. Source snapshots copy no bin/obj/cache. Existing source, test and historical manifests are exact unchanged dependencies. The delivery has no shared-file delta; target and earlier frozen slices are read-only. The next function4f42e0 is not implemented or invoked, and the paused NPC parsing branch is outside this work.
