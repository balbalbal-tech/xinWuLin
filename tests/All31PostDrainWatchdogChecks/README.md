# All31 post-drain processing watchdog contract

Six recorded controlled groups passed. This test-only package preserves existing behavior; it does not identify a production bug or change the 30-second rule.

## What executed

The complete fixed-source `_Process` calls the whole real receive dispatcher. Enqueued Shared packets pass through a routing double into exact `Decode<T>`, `AcceptAll31Health` and `AcceptAll31Result` methods and the whole real All31 client state. Setup uses real Bind/AcceptHealth/TryAttack, not invented pending flags.

At each processing tick 29999 and 30000 milliseconds:
- Committed result + complete 32/1-row snapshot: HP75 published, Ready, no timeout call.
- Committed result + first page only: old HP100 and pending retained. The exact timeout diagnostic is recorded only at30000.
- Matched rejection: pending clears, Ready, oldHP100 retained, no timeout call.

These are processing times after queue insertion, not network arrival times. The33-row registry and transport are explicit doubles. Fail only records a call; it does not prove real disconnect, retirement or cleanup. All unrelated Tick/UI/helper boundaries are listed in BOUNDARIES.json. No Host, real1267 bridge, native engine, resources, socket or server was run.

## Source and recorded evidence

Actual execution used fixed2c source. Fresh official db8584b2fc6b8f5dca9004b35c61d86536125c71 texts of all four source files were byte-identical, so this test-only candidate is based there. The6 complete compilation inputs are included. SOURCE-BINDINGS.json identifies full source SHA/blob, exact4 method spans and fixture identities. This is a strict historical source gate, not an assertion that future unrelated Main edits must remain byte-identical.

INPUTS-RECORDED.json contains all381 original protected input identities. PLAN/RECEIPT/CALLS-RECORDED use public path tokens; execution-policy fields are omitted from the call projection. These are explicitly NOT byte-identical raw files. RECORDED.json binds their private originals by SHA. Complete original exec/session/poll/receipt remain archived separately. Four logs are byte-exact. The SDK, Shared DLL/PDB and produced PE/PDB are not shipped.

Read-only verification:
```
python -B validate_recorded.py --models
python -B validate_recorded.py --repo /path/to/fixed-db858-checkout
```
This checks recorded data, source and consumer-negative models only; it does not rerun C#.

## Reproduction

Supply the already available .NET8.0.428 tree (runtime/ref8.0.34) and exact accepted Shared DLL/PDB listed in the input record. The Shared stage succeeded in a historical whole-source window whose later Client stage failed; that window remains FAILED. No dependency is downloaded by this package.

```
python -B prepare_reproduction.py --sdk /path/to/dotnet-8.0.428 --shared-dir /path/to/verified-shared --out /path/to/fresh-window --repo /path/to/fixed-db858-checkout
```
This verifies identities and writes a fresh PLAN/RSP/config only. It never executes a compiler or fixture. It reuses the included exact runner and original30/15-second stages, whole90seconds, GC256MiB and8MiB log cap. A separately authorized run may then invoke `minimal_managed_v3.py PLAN.json <printed-plan-sha>`. The recipe was actually exercised in prepare-only mode: it produced365 operational pins, not the original381 historical-evidence pins. That new365-pin plan was NOT compiled or run; it has no receipt or output artifacts. Its new paths can change PE/PDB identity; it cannot borrow the recorded artifacts or grant. It is not a native/full-Client reproduction.
