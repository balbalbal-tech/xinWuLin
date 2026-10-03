# GS lifecycle foundation: evidence-bounded scheduling module

This is an independently tested C# scheduling foundation, not a replacement GS process, complete startup, network server, gameplay system or Unity protocol adapter. It does not open ports or read game configuration. It has no dependency on worlddb.bin, its derived JSON/CSV, the target game's server, or Godot. Original GS is never executed.

Namespace: `Jianxia2.Server.GS.Lifecycle`. Original diagnostic names retained: `KSwordOnLineSever` (the sample's spelling), `KCoreServerShell`, `KSubWorldSet`. Analytical `WorldLoop`/`RegionLoop` and all managed entity callback names are not claimed to be recovered source classes/APIs.

## Source and direct evidence

The static input is supplied through `GS_ELF`, with exact SHA-256:

`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`

Reference reports are `docs/gs-static-recovery/reports/lifecycle.md`, `domains.md`, and `evidence/lifecycle-facts.json` / `business-rtti.json`. `evidence-review.md` independently rechecked the ELF, and `verify-elf.py` checks decisive call targets, branch bytes, identity access and RTTI directly. It does not launch the input file. `source-map.json` records source addresses and confidence/boundaries.

Two evidence refinements are important:

- The primary NPC expiry branch first checks an unnamed `npc+0x138 & 0x200` bit. Nonzero bypasses expiry; the secondary list has no such bypass. No business meaning is invented for that bit
- `0x4862f2` is an empty function, not proved client shutdown. Cleanup records a `NoOpBoundaryAt4862F2`; real client cleanup `0x4862fc` is a separate later boundary

## Implemented narrow contract

1. `KSwordOnLineSever.Init()` sequences explicitly supplied host boundary callbacks, stopping at failure. The callbacks do not implement package loading, configuration parsing, shell setup, external service connections or version handshakes. Calling this test harness successfully does not mean original GS Init has been restored
2. Outer `Breathe()` checks its state, calls MsgLoop then MainLoop. MsgLoop and MainLoop acquire the same managed mutex separately. Idle still returns ContinueRunning=true. Sleep request hints are 1000 microseconds on idle and0 after a frame; this module never sleeps or starts a thread
3. The normal core gate is `(frame-baseline)*1000 <= 18*elapsedMs`. Equality accepts a first frame at supplied elapsed0. The next ordinary frame needs56ms, not55. A late clock permits exactly one frame per call; repeated calls, not an internal accumulator loop, catch up
4. All world queues are visited once in supplied array-slot order, each drained until empty. Only then are all worlds updated. Commands sent by a later world to an already-visited earlier world remain until the next frame; this is not a global fixed-point drain
5. World fields corresponding to `+0xc/+0x10` skip updates when either equals−1, but the message pass remains. Their original field names are not invented
6. Region activation is `!=0`, including negative values. Six stages retain the proven order: primary NPC, unknown secondary NPC category, object, missle, player, unknown category. Only signed activation1..18 decrements. On reaching0, an explicitly unrestored missile-filter boundary is exposed; no mass missile deletion is invented
7. The second NPC category has100 actual updates per Region visit. Eligible counter<=0 resets to18 after updating, then decrements immediately to17. Positive and over-budget non-expired counters also decrement. Expired NPCs skip that block. Rotating synchronization is not implemented
8. Player wall-clock seconds are sampled once at each active Region's player phase. Other entity callbacks receive a null PlayerWallClockSeconds rather than an invented argument
9. Command1001 compares current identity before NPC removal. The module uses a NEW checked positive per-slot generation strategy and safely rejects missing/stale/repeated removals. Object/missle removal and relocation commands remain explicit unimplemented boundaries. Other original direct NPC-expiry removal paths are not described as deferred
10. RTTI preserves `KCoreObject -> KCharacter -> KNpc`, separately `KCoreObject -> KPlayer`. KPlayer associates with an NPC handle instead of inheriting KNpc. `IRecoveredFrameEntity.Recovered_Update` is a NEW managed callback interface; original entity update method names were not proved

## Machine-visible limits and deliberate adaptations

`FidelityStatus`, plus `CoreBreatheResult.Timing`, expose the following limits to code and test reports rather than hiding them only in this document:

- NEW monotonic injected clock; the original gettimeofday helper's omitted start.tv_usec subtraction is not emulated
- CPU `clock()` forced-advance fallback is not implemented or replaced by a guessed wall-clock watchdog
- Original arithmetic is32-bit with signed comparison after wrapping. The adapter uses checked Int64 intermediates and rejects outside the nonoverflowing positive operand domain: elapsed<=119304647ms, frame delta<=2147483, frame<int.MaxValue. It does not claim all-input bit equivalence
- The original automatic >64799-frame reset path is not implemented. Explicit baseline reset is available and documented as an adapter
- Startup dependencies, external protocols, saving, world retirement, NPC resource teardown, filtered missile cleanup and rotating synchronization remain unimplemented
- Generation assignment, per-slot overflow rejection, stale association checks, snapshot iteration with membership recheck, idempotent cleanup and reentry rejection are NEW safety policies. Generation validity is scoped to one pool lifetime; no persisted/cross-incarnation identity scheme is claimed
- World registration uses a fixed injected array. Callers must provide the recovered slot ordering; this is not a map-ID sorting rule. Region topology changes during a tick and arbitrary concurrent mutation are unsupported
- Host callback exceptions propagate. There is no transaction rollback or retry of partially performed host side effects. No runtime stability/throughput claim is made

Cleanup preserves the observed boundary order while leaving host teardown implementations outside this module. The no-op boundary is observational only; it is not an instruction to stop clients there. Managed cleanup's idempotence and reentry rejection are deliberately marked new behavior.

## Reproduce

Requires the existing official .NET8 SDK, no third-party test packages. NuGet sources are cleared for this isolated BCL-only test graph, without modifying the repository's normal NuGet configuration.

```sh
# From repository root; use the already provisioned official SDK.
export DOTNET=/path/to/official/dotnet
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
bash tests/GsFoundation.Lifecycle/run-tests.sh
```

`GS_ELF` is optional for running only the C# fixtures; it is required for the direct source-byte verification. The supplied binary is only read and hashed. Do not execute it.

MSBuild output paths are configured **before Sdk.props**:

- `runtime/gs-foundation/lifecycle/obj/{module,tests}`
- `runtime/gs-foundation/lifecycle/bin/{module,tests}`

No generated AssemblyInfo or test top-level Main is placed under `server/**`. The module project explicitly includes only its own C# files; the tests live outside server. Build logs replace only the machine-specific repository prefix with `<repo>`.

Revalidation writes logs and results only to `runtime/gs-foundation/lifecycle/acceptance/`: `build.raw.txt`, `build.txt`, `tests.txt`, `test-results.json`, and (when `GS_ELF` is supplied) `static-evidence.json`. Build/test results are also printed to stdout. The recorded `docs/gs-foundation/lifecycle/evidence/` files remain unchanged; the test script never regenerates them or rewrites the frozen checksum manifest.

## Final validation

The final staged code passes12 scenarios /87 assertions with0 warnings and0 errors. The direct ELF verifier passes37 byte/metadata checks. Tests independently encode source poll/init/cleanup ordering and cover immediate equality,55/56ms,112ms, single-step backlog, idle continuation, whole-world queue order, later-to-earlier deferral, invalid-world gates, all six Region stages, negative activation, per-Region NPC2 budget, countdown/expiry boundaries, primary unknown-bit gating, current/stale generations, composition and cleanup reentry.

Evidence: `evidence/build.txt`, `tests.txt`, `test-results.json`, `static-evidence.json`, plus the two review documents. `implementation-review.md` records discovered issues and their final resolution, rather than presenting the earlier reviewed revision as the final passing implementation.

Integration into the real self-owned server, actual services/configuration, persistence, original process behavior, gameplay and client compatibility are **not tested or claimed**. This stage leaves the existing target code unchanged until parent review and explicit integration.
