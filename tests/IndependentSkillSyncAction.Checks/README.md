# Independent skill-sync generic action contract

Test-only evidence: **3 groups, 15 assertions passed**, two stages exit 0, 1.977 seconds. Compiler: **one CS0649 warning**, zero errors. No production edit or new Client compilation.

## What ran

Nine C# units use the complete published SkillSync partial, complete Buffer/Envelope/literal catalog, exact full HandleAction, exact Match/Pending and SkillBinding record, and explicit fixture Facade/Program/Globals. Real Shared DTOs, WireJson and codec are used.

1. The real generic action dispatcher consumes a matching Query save_pending, removes its pending nonce, and schedules a one-second retry. Full capacity retains the schedule. Another matching generic action releases its own slot through the same dispatcher; one full query is registered before sending.
2. Old/duplicate generic receipts and the current nonce with a wrong opcode cannot consume the new request. A matching transient failure spends the retry budget once, not twice.
3. Direct real ResetIndependentSkillSync retires owned state, then manually changed facade connection/authentication generation fields permit a new request. Old valid Reply and generic receipts cannot consume it; the current reply remains eligible.

These are controlled contracts, not a new production defect and not real reconnect/login tests.

## Boundaries

Clock, sender, UI, owner/admission fields and unrelated business routes are doubles. Fifteen unrelated Is* classifiers plus Quest283 classification return false only for Query and synthetic opcode 999; matchers throw if unexpectedly reached. Twenty-one unrelated ActionFailure hooks record fallback traversal. They do not execute those business systems. Unexpected disconnect/travel-recovery/catalog/generic-send/UI branches throw.

No real RetireConnection, Logout, LeaveCharacter, authentication, sockets, Host, Store, Godot tree, native input or resource parsing ran. UI reset is a counter. Valid empty skill snapshots avoid static-definition lookup; no assertion about executing the catalog initializer is made.

Snapshot covers modeled fields, all pending dictionary values, buffer bytes/metadata and UI/sender/tail effects, but **does not separately serialize SkillSyncPending.Owner**. Key stale/new-request cases additionally use ReferenceEquals on the pending record. It is not an exhaustive private-field snapshot. Clock advancement and sender delegate identity are intentionally excluded.

The fixed Shared stage succeeded in an older four-stage build whose final Client stage failed OOM. That failed whole build remains failed. No SDK, PE/PDB, or large source graph is included here.

## Source identity and compatibility

The source methods were fixed at 11a7272, with the exact retry partial dec7fe0d now published at 27fce537. CURRENT-SOURCE-RELATION.json follows the official publication chain through 3690137f: the only relevant production change is that exact SkillSync partial; the last commit changes three map UI files, not this closure. This does not claim that the whole latest Client was built here.

The four whole production sources are strict published repo path/blob/hash references rather than duplicated snapshots. The extracted real methods and all fixture code are included. Default validation checks recorded evidence and archived fixture identities; --repo additionally verifies every exact referenced source and assembles against the real Main/Book. Changed future source is intentionally rejected by that strict option rather than silently weakening historical identity.

Previous 2+14 tests fed Reply/Changed directly, not real HandleAction. Existing Buffer/Book/UI models and Host/Wire tests are not substitutes for this case. No previous test, reader, production file, or result is modified by this package.

## Recheck recorded evidence

From the repository root:

```text
python3 -B tests/IndependentSkillSyncAction.Checks/validate_recorded.py --models
python3 -B tests/IndependentSkillSyncAction.Checks/validate_recorded.py --repo .
```

The reader validates exact logs, hashes, original terminal/receipt identity, execution budgets, compiler warning, archived methods and scope. Paths in public calls/logs/plan are logical tokens; raw byte counts and hashes are retained separately. The projection is not represented as byte-identical raw output.

## Prepare a portable reproduction, without running it

```text
python3 -B tests/IndependentSkillSyncAction.Checks/prepare_reproduction.py --sdk /your/existing/pinned-sdk --shared-dir /your/validated/shared-artifacts --repo . --out /your/new/output-directory
```

No downloads or compiler/fixture execution occur. The recipe checks exact local dependencies and writes a new PLAN/RSP/config/environment. Its 368 portable inputs are not the original 383-input audit window. Any later execution is a new run, not the recorded result. The pinned runner closes only its own process groups; it does not provide OS/network isolation, RSS limits or a global process audit.
