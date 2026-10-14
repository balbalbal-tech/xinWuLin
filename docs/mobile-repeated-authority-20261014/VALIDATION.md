# Isolated repeated metric core validation

Candidate date: 2026-10-14. Production scope is the seven files in DELTA_MANIFEST.json (four edited production files, one design document, two new test files). All other overlay files are identical to the supplied onepath baseline. Explicit opt-in mode only; no host/client wiring, default change, owner packet policy, save schema or publication in this task.

Final result: **PASS, 24 executions (12 suites × Debug and Release), all builds with zero warnings and zero errors.** Final repeated tests: 551 assertions per configuration, including execution ordinal greater than every pending FIFO token (both walk-only and mixed stop/walk queues), and actual no-head positional continuation. SDK8.0.425 build servers shut down successfully; exclusive SDK ownership released.

## Known boundaries

- Actual source FIFO capacity5, one pop per accepted frame, remaining>1 filter and persistent-in-lifetime CurrentCommand metadata are retained; no drain/coalesce. Canonical position remains the same existing metric authority.
- A8 forced stop executes, but the existing maintenance profile rejects nonzero A[a8], freezes the full lifetime and preserves remaining FIFO. No full A8 lifecycle acceptance. A separate test-only reflection callback fixture drives execution ordinal above every pending FIFO token and then tests older queued walks/stops; it adds no production bypass.
- Frame replay/reversal is rejected before execution; unlike admission rejection or partial-frame failure, that preflight rejection does not itself freeze the valid lifetime.
- Replan-failure and revision/ordinal/token-exhaustion paths have static review but no dedicated direct failure-injection test in this matrix. Pending-ledger validation checks count and exact current metadata; the private admission/pop APIs maintain token correspondence, without a full diagnostic pending-token bijection scan.
- No new repeated TCP profile, ordinary-owner-output assertion, persistence failure integration, client/server drift convergence, native GS execution or historical cross-protocol equivalence is claimed. Existing onepath/idle integration tests provide regression coverage only.

## Reproducibility

The validation root was composed from the provided main35050e1f source checkout plus the candidate overlay, with fresh bin/obj outputs. Missing unchanged native finite-step/authority fixture JSON files were supplied from their original frozen publication overlays. Offline NuGet configuration, serial -m:1, node reuse disabled and shared compilation disabled were used with SDK8.0.425. The existing custom business_lua bridge and maps_s.pak were explicit runtime dependencies, identified in RUNTIME_INPUTS.json; no original GS executable was loaded or run.

Initial harness setup failures were corrected without changing production behavior: missing offline NuGet.Config, custom test AssemblyName output-path discovery, and missing LD_LIBRARY_PATH for the existing Lua bridge. The initial A8 expectation was corrected to assert the actual maintenance rejection, rather than loosening the supported production profile. Final test-only additions strengthened ordinal>token and no-head positional assertions. Only the explanatory word 'durable' was subsequently corrected to 'persistent-in-lifetime, in-memory' in the design document.

## Final suite results, each in Debug and Release

- MobileMetricRepeated: 551 assertions
- MobileMetricAction: 418 assertions
- IndependentMetric: 1,049 assertions
- GsWalkDispatch: 225 assertions
- GsWalkStep: 7,278 checks / 75 finite plans
- GsWalkAuthority: 510 assertions / 27 cases
- GsCommandPrefix: 494 assertions / 23 cases
- GsFiniteHeartbeat: 264,325 assertions / 9 cases
- GsIdleContinuation: 553 assertions
- GsHeartbeatMaintenance: 528 assertions
- MobileRuntimeAdmission: 87,182 assertions / 10 real-host groups
- MobileMetricTransaction: 66,572 assertions / 11 real-TCP onepath groups

The existing onepath, idle and native finite-model regression programs were not modified. The final source-manifest comparison found only the declared explanatory document wording change after the frozen-input snapshot; all compiled production and test bytes match. New repeated host/client integration remains a separate gate.

Detailed build/run logs, exact final inputs, runtime dependency hashes and output DLL hashes are in the validation directory; RESULT.json links the final test assemblies and log hashes. Independent static reviews reported no blocking core issue.
