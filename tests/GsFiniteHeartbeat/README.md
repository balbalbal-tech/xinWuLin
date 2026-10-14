# Real held finite-heartbeat integration tests

These tests invoke the existing `KCoreServerShell.Breathe` to produce every accepted frame. They then use one bound `FiniteWalkAuthority`, actual held NPC construction/backing, command FIFO, `WalkState`, attribute dictionary authority and world occupancy. No hand-authored `CoreBreatheResult(true,...)` is used. No original GS execution, loading or emulation occurs.

The principal case traverses every accepted frame 1 through 10800, including actual callback182 regeneration, independent source8/9/18/36/54/108/180/600R cadences, constructor18d4=2 to1/0/-1 and beyond, slot11 increments and separate cap invocations, null-AI timer stamps, and mandatory outer c1 stores/return. Other cases exercise command notification before real movement Apply, same-frame suppression limited to heartbeat body, current observation revision/lifetime checks, unknown headers/attributes, invalidated/disposed owners, unsupported stage-prefix preservation, real player pool/synchronization inputs and six exact trigger constants, and legacy API compatibility.

Literal expectations come from independently recovered exact static source contracts and assembly, pinned in the companion SOURCE_CONTRACT_PINS.json. They do not come from candidate output. Common fixture helpers are adapted from the independent command-prefix suite; that existing suite is not edited.

## Deliberate adaptation boundaries

- Current imported attributes, player identity/pool slots, owner link, root address, template value and global R are explicitly synthetic observed inputs. These are NOT evidence of native player admission, template initialization, real account authentication, live host wiring, networking, persistence or mobile gameplay readiness.
- Pure planners are exercised through the actual new project closure and genuine held owner commit routes. Construction of a pure plan alone is not counted as heartbeat completion.
- Stage-wide preflight is NEW policy. Later unsupported phases retain committed earlier prefix/action phases; a failed stage does not partially apply its proposed writes. Same-frame retries return at the real source stamp and cannot replay earlier committed phases.
- As explicitly approved by the parent task, a maintenance `60abe0` effect represents one logical writer invocation. An overflowing addition has the source saturated result; the temporary wrapped store followed immediately by saturation correction within that invocation is not separately observable in this adapter. The test validates that documented abstraction, plus independently ordered add and max-cap invocations. It does not claim raw-store-granularity equivalence.
- Existing movement remains a bounded player-root profile. No source flag is artificially cleared to get maintenance admission.

## Reproduction

Build `GsFiniteHeartbeat.Tests.csproj` with .NET8 using its offline NuGet.Config, then execute the resulting test DLL. Debug and Release results, effective dependency input hashes, unchanged regression suites and exact command logs are retained with the companion validation report. Do not run a native GS binary to reproduce these tests.
