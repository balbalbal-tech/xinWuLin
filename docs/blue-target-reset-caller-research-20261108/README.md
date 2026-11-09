# ChangeHitNpcList target reset and script enmity writer

## Recovered behavior

Static inspection of SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf` pins the `ChangeHitNpcList` binding to `9de76a`. Its single-argument form calls `5e20d2` on the same owner's target storage and preserves signed adjustments. Its three-argument form calls `5e2136`: positive amounts accumulate into the first matching slot with unchecked signed wrap; a nonmatching target replaces slot zero, even if later slots are empty. Both forms push numeric 1 after accepted outer lookup, including when the inner writer refuses mutation.

The unusual AND range rejection, repeated target lookup, truncating numeric conversion, frame-read order and retained adjustment are deliberately preserved rather than corrected. Caller and writer disassembly plus function hashes are in this folder. Direct rel32 candidates were checked against full FDE disassembly; this does not establish indirect callers.

## Evidence boundary and NEW adaptations

- Original executable was not executed. Evidence is static instruction analysis plus C# component tests, not a native differential run.
- NEW: C# interfaces represent Lua number/stack, pool and global-frame accesses; no live Lua VM, Host scheduler or gameplay integration is claimed.
- NEW: array-backed three-slot observations, managed callbacks and exceptions are test scaffolding. Failure-injection assertions establish write ordering in the port only.
- Numeric conversion models masked-invalid CVTTSD2SI behavior; native floating-point exception masks were not measured.
- No complete source script, unrelated denied payload, runtime credentials or original executable is included.

## Validation, 2026-11-08

Using the existing isolated cloud .NET 8 toolchain, Release configuration, shared compilation and parallel build disabled:

- `tests/BlueScriptTargetChange`: PASS 379 checks, including count/range matrix, null lookup, repeated lookup becoming unavailable, all matching slots, overflow, numeric edge cases, reset/damage/selection composition and partial-write failure probes.
- `tests/BlueTargetReset`: PASS 320 checks.
- `tests/BlueTargetPriority`: PASS 252 checks.
- `tests/BlueTargetMaintenance`: PASS 372 checks.
- `inspect.py`: passed pinned input, binding, pushed constant and caller/writer regeneration.
- Broader `tests/BlueSharedAi`: compilation blocked by existing `NpcAttackTemplateSource.cs` reference to unavailable `Jianxia2.BusinessHost`. The project includes movement components via a wildcard; the reported missing BusinessHost namespace is in an existing dependency. This failed broader build was not retried. No full suite, live server, client or Lua test was completed.

Earlier check logs are retained as historical observations. `resume-*` records the initial direct-run probes before the historical guard was located; those are not guarded passes. Final `guarded-*` logs and JSON receipts supersede those probes and use the unchanged `tests/qa/active-click-current/run_bounded.py` with 120-second, 1024-MiB group and 768-MiB process limits under the existing shared `recovery-2350/runtime.lock`. Commands are `dotnet run --project tests/<name>/<name>.csproj -c Release -p:UseSharedCompilation=false -p:BuildInParallel=false` and `python docs/blue-target-reset-caller-research-20261108/inspect.py`.

## Next useful step

Resolve the independent BlueSharedAi project dependency, then compose the recovered script target writer with periodic cleanup and target selection using one persistent owner, without fabricating a live VM binding.

## NEW same-owner script/maintenance composition

The final fixture now keeps the very same `BlueTargetPriority` instance through the script wrapper reset, script insertion, skipped 359-frame gate, retained target at frame 360, expiry at frame 540, script refill at frame 541, missing-target cleanup at frame 720, and final script reset. Fourteen additional checks verify identity, selection and retained adjustment/timestamp semantics at each boundary. These are synthetic adapter composition checks, not live Lua/Host scheduling or original runtime evidence. No production component was changed for this extension.

The full script fixture passes 393 checks under the unchanged shared lock and 120s/1024MiB/768MiB guard; `guarded-lifecycle.txt.result.json` records the exact invocation and resource results. The separate BlueSharedAi fixture's missing parser reference has since been repaired and its 50 checks passed; see its dependency-maintenance report. This resolves only the previously documented compile blocker, not the full-game validation gap.
