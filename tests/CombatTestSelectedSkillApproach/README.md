# NEW selected skill: approach, then attempt one cast

The player-selected skill ID and level are preserved. Near targets use the existing cast sender. Otherwise one existing safe approach movement is requested; after a saved/stopped accepted endpoint, current skill/target/owner/permission gates are rechecked, the local intent is retired, and that exact skill is attempted once. This does not substitute default attack, add pursuit/retries, expand permissions or cancel a server-accepted action.

Waiting/retirement feedback has its own logical notice-write identity, including equal-text writes. Cancellation queues a conditional replacement rather than introducing synchronous rendering into intent cleanup; delivery checks object/page/current token. Newer notices are not overwritten. Dispatch text describes an attempt, not server success. Token tracking covers the existing AdventureNotice writer, not arbitrary native Label mutations.

The existing conservative approach threshold is not an original or per-skill range claim and can approach closer than a long-range skill requires. Skills 39/42 permissions are unchanged; original 11046/table equivalence is not asserted. This uses the existing CombatTest mouse skill event, not a new keyboard/target-cycle entry point.

## Small controlled regression

The six groups include the original four approach groups unchanged plus two feedback groups:

1. Exact selected skill/level; near and single dispatch after accepted arrival.
2. Local cancellation and stale owner/target/skill conditions.
3. Reentrant movement callback keeps the replacement request's owner.
4. Failed route/movement/send and existing eligibility gate.
5. Owned feedback is deferred; a newer equal-text write suppresses old cleanup.
6. A replacement request during notice rendering keeps its own feedback ownership.

Eight C# files form the recorded closure. Whole real approach/intent/planner are linked. RealMethods holds exact five Cancel/Input/CanCast/TargetCurrent/Cast methods and two real records. FeedbackMethods holds the exact UI writer/replace/token methods. The reader reconstructs both slices from the provided source root.

Godot input/clock/window/validity, deferred delivery, widgets, map traversal, movement/send callbacks, learned-book lookup and owner/mutation availability are explicit doubles. Queue Drain is a fixture step, not proof of Godot delivery timing. Direct calls are not native mouse dispatch. No Main, Host, network or resource loading was executed. Fixture skill IDs demonstrate parameter flow, not permissions/parity.

Current controlled result: six groups passed; compile/run both exit 0; nine fixture default/unused-field warnings and zero errors. All four actual logs are retained. Only the compiler's private fixture-directory prefix is projected to fixture/; original/projected hashes and artifact/receipt summaries are in RECORDED.json. DLLs and SDK are not distributed. The earlier original-five-file four-group run and its original joint API remain separate historical records, not claims of final feedback acceptance.

Final feedback joint API also passed with these exact six production hashes: exit 0, zero warnings/errors, 12 CS9258 informational diagnostics, 35.008679 seconds final elapsed. That combined graph included other independently prepared changes and omitted ten project embeds. Output DLLs were not loaded. Its compact receipt/input/output identity summary is separate from the six controlled groups; it is not native input, complete assets or full-experience acceptance.

## Reuse

```sh
python3 -B tests/CombatTestSelectedSkillApproach/validate_sources.py --repo .
```

No --repo means recorded fixture/log validation only. Explicit --repo strictly checks these six production identities and exact source slices; it does not silently accept drift. Original base paths/blobs and candidate hashes are in SOURCE-BINDINGS.json.

For a new controlled execution, provide the three real Shared libraries from the matching dependency source build in one directory:

```sh
dotnet run --project tests/CombatTestSelectedSkillApproach/CombatTestSelectedSkillApproach.csproj -p:SharedDependencyDirectory=PATH_TO_REAL_SHARED_LIBRARIES
```

The new csproj requires .NET 8/Python3 and preserves the eight-source closure. It was prepared, not executed in the recorded direct-csc run (SDK8.0.428/163 BCL refs). Supplied real Shared libraries are checked against recorded accepted identities; intentional dependency drift requires an explicit review/update, not substituted DTOs. A different Shared project/resource build is not automatically equivalent. No compiler or assembly is invoked by the Python reader.
