# Fixed43 on the same Player owner

`New_Construct43CallPrefixAt4d9010(globals)` extends the same actual prefix owner through the three independently accepted 90ec8 members. Its +268 child directly references that owner. Returned members occupy its own slots 40, 41 and 42; no cohort wrapper, second root or supplied success callback stands in for them. The existing fixed33, fixed34, fixed37 and fixed40 factories retain their selected boundaries and exact slot capacities.

The new source calls are 4d930e → 92dba8 at +90ec8, 4d9320 → 4f2b8a at +90fc8, and 4d9332 → 93c30c at +91008. Fixed43 stops before 4d9344 → 982888 at +91048. The next constructor is not executed. Independent unresolved members remain 18 after acceptance of the three leaf members; composition reduces this count by zero. This slice does not claim full Player construction, pool materialization or ServerReady.

## Six exact shared changes

The accepted baseline is remote-verified commit 16bd514c135e23e1ee1bda4491c8725bf73d430c. Three production files change: `New_PlayerConstructionPrefix.cs`, `PlayerPrefixSourceFacts.cs`, and `Recovered.GsPlayerConstructionPrefix.csproj`. They add one fixed factory/mode, direct construction of the three accepted objects, their exact source rows, an observation adapter, and the leaf project reference. Existing actual `IDisposable` dispatch performs reverse cleanup on those same objects.

Stage values 0–6 are unchanged; `PendingMemberAt4d9344` is appended as 7. Existing capacities stay 33, 34, 37 and 40; only the new path gets 43 slots. No per-instance mode field is added. Every entry's next-site observation corresponds to its selected source boundary.

Three old test files have narrowly defined migrations. Prefix34 and Prefix37 each change exactly one line to require the five named fixed public factories, each taking one actual globals argument. Prefix40 changes three lines: its exact factory list, the matching count message, and its source-table comparison to `Calls.Take(40).SequenceEqual(Calls)`, preserving strict verification of all original 40 source rows. All other old test bytes are unchanged; Prefix33 source is unchanged. Six exact before files, hashes, and one reversible patch are preserved. These are strict additive API/source-table migrations, not arbitrary entry acceptance.

## Source, storage and cleanup

The original ELF SHA256 is ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. The full first43 span [4d9010,4d9337) is 807 bytes, SHA256 b888f81b9af4765500404c0117244216e40834bf22f37ef41c6d9acac3bf524a. The added three setup/call sequences [4d9301,4d9337) are 54 bytes, SHA256 42abb10117fb86012f8ec7849d246ee78aa22693bcd0cd99b9d75b0228677bdf. The next setup/call [4d9337,4d9349) is 18 bytes, SHA256 68f40dde59ddc7adaf25135e2eecc0ae3390676828021a6d1399bbec27f3fd51. Historical first33/34/37/40 witnesses remain byte-exact.

The represented extents of the additional members are 244, 16 and 56 bytes. Prefix views delegate to their actual held state. At +90ec8, construction executes the 160-byte clear, 80-byte clear and trailing count write. Normal fresh cleanup performs the original first 160-byte clear, reads the actual count, follows the zero branch and resets the count. The separately documented NEW release clears its owned 240-byte buffer and drops its reference. On nonzero count, the executed source clear remains visible in retained backing while ownership is preserved for retry. Negative counts are also rejected by the NEW fresh-scope guard, although the original signed predicate would skip the positive loop. No populated pointer cleanup is claimed.

Only the second member has a proved class identity, `KAntiBotMan`, from its exact vtable/RTTI. Its existing accepted constructor/cleanup write the vptr and cleanup tail; the literal-zero native branch performs no delete. Unknown checking or detection methods are not supplied. The third member writes two zero qwords after 40 unknown bytes; its complete original cleanup has no object effects. NEW managed discard remains distinct from that empty source cleanup.

The 12-byte placement gap following +90ec8, the second member's uninitialized +08 bytes and following 48-byte placement gap, the third member's first 40 unknown bytes and following 8-byte gap all remain Unknown. No whole native root buffer or inferred hole initialization is added.

The prefix retains each failed real resource, continues draining other cleanable members in reverse return order, and exposes a NEW retry exception when cleanup remains incomplete. Tests may restore only their deliberately poisoned fresh state; production performs no automatic repair. Using the accepted fresh cleanup operations to roll back a constructor that has not returned is a NEW policy, not a claim about original native EH sequencing. The leaf's full normal parent cleanup proof remains the source basis for completed-member cleanup.

All fixed entries borrow the same actual momentum globals owner. Cold, warm, Missing and actual INI release-failure/retry behavior remains before the suffix in source order. Local disposal does not dispose shared rules; disposing shared globals closes rule queries while separately owned local state remains observable.

## Validation and delivery boundary

The exact baseline union contains 568 files; six shared files change and 562 dependencies remain byte-exact. The accepted fixed40 dependency record already explains the earlier Attribute primitive transition. The accepted 90ec8 leaf changes no shared primitive, so no new historical dependency substitution is needed. Historical manifests and archived before files are preserved.

Validation is limited to the new fixed43 suite, source/delta checks, the necessary old33/34/37/40 exact-before/current behavior comparison, and bounded compiled behavioral mutants. The unrelated historical component matrix is not rerun. Old assertion counts and allocation diagnostics will be recorded from actual runs, including any differences; changed test files are not described as byte-identical. Allocation measurements are local CLR diagnostics, not native sizeof, retained/peak memory or pool capacity.

The new fixed43 Debug/Release runs pass all seven checks with 6,562 assertions, 98 managed failure/refusal cases, and all 88 constructor/vptr/publication boundaries in each configuration. Both builds have zero warnings and errors; result JSON is byte-identical across configurations. Warm CLR allocations for 33/34/37/40/43 are 361,016 / 361,176 / 361,928 / 404,184 / 405,608 bytes, so the new path adds 1,424 bytes over fixed40 on this runtime. All eight old33/34/37/40 Debug/Release before/current comparisons pass with byte-identical complete managed stdout, stderr, result JSON and allocation diagnostics. Assertion/failure counts remain 530,409/73, 556,796/73, 558,349/80 and 1,981,144/87. The exact-before runner passes 17 checks and the current legacy runner passes 16; all builds have zero warnings and errors. A passing independent-source baseline matches the golden result, and all 14 bounded integration mutants compile successfully and are rejected by explicit FAIL assertions. No compilation, loader or environment error counts as a behavioral rejection. All 344 source/tool/project files are unchanged from the pre-test hashes; six behavior-input hashes are included in the freeze record. A source-only freeze contains no binaries, objects or caches. Its final independent managed Debug/Release test and clean server build are assigned to parent acceptance; this candidate does not claim those runs before they occur.

## Reproduction

Source the approved SDK environment and set `DOTNET_GCHeapHardLimit=0x20000000`, `DOTNET_PROCESSOR_COUNT=2`, `UseSharedCompilation=false`, `DOTNET_CLI_USE_MSBUILD_SERVER=0`, and `MSBUILDDISABLENODEREUSE=1`. Use absolute ELF and SETTINGS paths and serial builds.

```sh
python -B tools/gs_player_construction_prefix43/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python -B tools/gs_player_construction_prefix43/check_shared_delta.py
python -B tools/gs_player_construction_prefix43/prepare_history.py --published-root "$PUBLISHED_ROOT" --output runtime/before-review
python -B tools/gs_player_construction_prefix43/run_before.py --root runtime/before-review --elf "$ELF" --settings "$SETTINGS"
python -B tools/gs_player_construction_prefix43/run_checks.py --elf "$ELF" --settings "$SETTINGS"
python -B tools/gs_player_construction_prefix43/test_compiled_mutants.py --settings "$SETTINGS" --output runtime/mutants-review
python -B tools/gs_player_construction_prefix43/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/source-only-review
python -B runtime/source-only-review/tools/gs_player_construction_prefix43/run_checks.py --elf "$ELF" --settings "$SETTINGS" --new-only
```
