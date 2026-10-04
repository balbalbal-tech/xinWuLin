# Fixed33, fixed34 and fixed37 on the same Player owner

The existing33 and34 public entry points retain their fixed source-order boundaries. `New_Construct37CallPrefixAt4d9010(globals)` adds exactly the three accepted individual factories at4d92a2,4d92b4 and4d92c6. Each returns an actual owned member held directly by the same prefix owner that was passed to the +268 child. No cohort/root wrapper, ready token, successful callback or imported completion count enters this API.

The new path stops before `4d92d8 -> 4f367a / Player+875a8`. That fourth member is not constructed, marked known or counted accepted. The independently accepted inventory is24 unresolved members; this composition does not reduce it again. Neither fixed entry constructs a whole Player, pool slot, identity or ServerReady state.

## Four exact shared changes

The baseline is remote-verified `3ea66afb53610319ecc7dad50fee660c4238fc66`:

- New_PlayerConstructionPrefix.cs: private fixed-mode selection for33/34/37, exact reference/release capacities, the three actual member factories and same-child observation routing
- PlayerPrefixSourceFacts.cs: append three original source rows and the new test friend assembly
- Recovered.GsPlayerConstructionPrefix.csproj: reference the accepted PlayerCohort87328 project
- The existing Prefix34 test: change one API-shape assertion to require precisely the three named factories, each with exactly one actual globals parameter

The last change is an explicit test migration for an additive API, not a relaxation permitting arbitrary extra methods. Its full before bytes/hash are retained. The delta checker requires exactly one changed API line; all other old34 behavior and failure tests remain byte-identical. The old33 test source is unchanged. Exact before/current SHA256 values and a byte-reversible four-file patch are stored in evidence.

The existing stage values0–4 are unchanged; PendingMemberAt4d92d8 is appended as5. The private mode enum is not a public completion-count or readiness parameter. No additional per-owner mode field is introduced. Actual slot counts remain33 and34 for the old paths and37 for the new path.

## Source, observations and cleanup

The pinned original ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The37-call prefix `[4d9010,4d92cb)` has699 bytes and SHA256 `c4eeb372b9497b2a5b3f59bc9b1825464b3abd7f5d9d88540ab7da4b7d22aaf2`. The next18-byte setup/call span is independently pinned. The original33/34 facts and source witnesses are checked unchanged before adding the three rows.

The added objects are the accepted KAntiPlugin initialization projection, the72-byte body/circular-header member, and the creator-identity/null-instance member. This layer delegates observation and cleanup to those actual held objects. It does not fabricate raw vptr/function addresses as bytes, invoke CreateIns, implement unknown plugin checks, or replace fresh-only refusals with success. All unwritten bytes and placement gaps remain Unknown. The +268 self identity remains this very root across all three fixed entry paths.

The shared momentum owner remains borrowed. Cold, warm, Missing and real INI Release-failure/retry behavior precede the suffix in original order. Local disposal preserves shared rules; shared disposal invalidates shared queries without erasing independently owned local bytes.

Cleanup runs in reverse actual return order. One or two nonfresh suffix members can refuse cleanup while the prefix drains all other held objects. The existing NEW cleanup exception retains that same prefix and its failed resources for explicit retry. Source writes already completed by a component are not rolled back. Tests restore only deliberately poisoned test preconditions; production performs no repair or guessed virtual cleanup. NEW backing clears/reference drops remain separate from original cleanup effects. Full native EH and later Player phases stay unclosed.

## Baseline and historical evidence

The exact-before test tree restores the four changed files to the accepted3ea66afb baseline. It retains the already accepted circular-header factory addition from the preceding cohort slice. That earlier accepted change explains one historical dependency fingerprint difference in the older34 whitelist; its authority and exact old/new hashes are recorded in dependency-baseline.json. Previous manifests, contracts and archived before files are preserved verbatim; none is silently repinned.

The historical33/34 JSON fixtures retain the inventory figures from their own accepted stages. They are regression fixtures, not the current independent-member inventory. Current37 results report24. The exact-baseline/current comparisons pass for both configurations: old33/34 golden result JSON, PASS text and allocation diagnostics are identical. The old34 test source intentionally differs by its single stricter three-name API assertion; all remaining lines are byte-identical. These results do not claim that the migrated test artifact itself is unchanged.

Validation runs only the three fixed prefix suites and their required static/delta checks. The17 unaffected component suites are not rerun. Current Debug/Release pass15 checks. Per configuration, the33 suite has530,409 assertions/73 failures, the34 suite556,796/73 and the37 suite558,349/80. Warm construction/disposal allocates361,016,361,176 and361,928 CLR bytes respectively on this runtime; the37 path adds752 bytes versus34. These are measured local diagnostics, not native sizeof, retained/peak memory or pool-capacity estimates. Tests enforce only the existing NEW2,000,000-byte local regression ceiling. All10 bounded compiled behavioral mutants are rejected after a passing baseline. A fresh source-only snapshot also passes all7 new-slice checks in Debug/Release with the same37 assertions, failures and allocation diagnostics; all309 source/tool/project files match the tested copy, and no bin/obj/cache was copied.

## Reproduction

Set GAME_DEV_ENV to the approved SDK environment, ELF and SETTINGS to the original pinned inputs, and PUBLISHED_ROOT to the reviewed checkout:

```sh
source "$GAME_DEV_ENV"
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export UseSharedCompilation=false DOTNET_CLI_USE_MSBUILD_SERVER=0 MSBUILDDISABLENODEREUSE=1
python -B tools/gs_player_construction_prefix37/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_player_construction_prefix37/check_shared_delta.py
python -B tools/gs_player_construction_prefix37/run_checks.py --elf "$ELF" --settings "$SETTINGS"
python -B tools/gs_player_construction_prefix37/prepare_history.py --published-root "$PUBLISHED_ROOT" --output runtime/before-review
python -B tools/gs_player_construction_prefix37/run_before.py --root runtime/before-review --elf "$ELF" --settings "$SETTINGS"
python -B tools/gs_player_construction_prefix37/test_compiled_mutants.py --settings "$SETTINGS" --output runtime/mutants-review
python -B tools/gs_player_construction_prefix37/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/source-only-review
```

Run the original33 and original34 managed tests from the restored baseline in both configurations. Use --new-only with the current run_checks.py from the fresh source-only tree. Source snapshots copy no bin/obj/cache. All builds are serial `-m:1` with default references. A full server build and publishing remain independent acceptance work.
