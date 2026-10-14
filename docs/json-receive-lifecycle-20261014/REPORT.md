# JSON receive lifecycle repair

Base: published connection-map-channel main 4b4ecfa5017a1c2a1fb0a67a328f14a3fce47a4f (135-file candidate). This batch is isolated; the previous candidate is immutable.

## Proven gap and bounded repair

The two ordinary JSON frontends bypassed per-packet close admission: BusinessMain checked Notices once and drained Incoming directly; Main drained Notices then still dispatched up to 80 queued frames. A same-object Resume could also let an old map continuation, exception or finally mutate a new connection's presentation.

GameConnection now exposes a read-only receive generation lease. Expected generation and dequeue are checked under the same existing lifecycle lock. No callbacks run under that lock. The shared dispatcher treats initial/disconnected and connecting states as idle, honors close notices before subsequent packets, and verifies owner generation before rejected callbacks. An already-admitted packet can commit its prefix. This is local transport ownership, not a wire epoch or replay protocol.

BusinessMain retains its ConnectionLost path and faction-travel recovery policy. Main retains an 80-packet frame budget including unknown packets and a rejected packet's slot. Main Auth/Resume/Logout and both asynchronous source-map boundaries capture ownership; stale success/error/finally cannot retire or clear a new loader. Starting a replacement resets the old loader ownership and in-flight loading state. Main-thread UI ownership is assumed; background reception is protected by GameConnection's lifecycle gate.

## Validation boundaries

Console fixtures use real loopback framing and production networking classes. The connecting-state fixture sets the state explicitly and does not claim to stall a real TCP handshake. The opt-in Godot scene executes actual Main and BusinessMain, real TCP sockets, and the actual source-map loader; it controls the two ProcessFrame await completions through a protected seam. It does not mock packet handlers, rewrite labels, implement combat, or claim rendered-pixel acceptance. A current-owner map error is intentionally injected and expected to log one Source map load failed error; old-owner injected error must not appear in production cleanup.

The first Godot build failed because the QA helper used ambiguous Environment; v3 qualifies System.Environment, with production unchanged from statically reviewed v2. A subsequent pre-reset build had no terminal success and is excluded. All final pass claims require fresh restored sources and terminal process status.

## Reused original evidence

Original mobile Session.Update checks IsRunning during its packet loop; KConnection.Close/OnDisconnected retires the session. Existing immutable original pins/report live in the prior 135-file publication. This patch extends that lifecycle boundary to the previously unguarded JSON frontends; it does not claim literal original async UI implementation equivalence. Original GS ELF is never executed.

## Entry-point distinction

The ordinary Windows launcher chain selects `res://Business/Business.tscn`; direct project launch selects Main.tscn. The independently fetched official Business.tscn is only a Node with BusinessMain.cs attached, with no additional instances or parameters (Git blob `8428b7265cab016dc6f76f66ff5b9f5a3842daf1`, SHA256 `46780b869313cb257a52658a773ee5f40efc6ce53e598d8d97ad840322a18f77`). The probe instantiates that actual BusinessMain type and enters the tree, exercising its real Ready/Process and default Legacy profile. This is script runtime coverage, not a claim that Windows BAT/PowerShell launchers were executed. The minimal validation closure is not a full repository checkout.

## Reproduction

With the project's existing .NET and Godot Mono prerequisites, run `dotnet run --project tests/JsonReceiveLifecycle/JsonReceiveLifecycle.csproj -c Debug -- <fresh-output-directory>` (repeat Release). For the engine fixture, first build `client/Jianxia2.Client.csproj`, then run Godot headless with `--path client res://QA/JsonReceiveLifecycleProbe.tscn -- --json-receive-output <fresh-output-directory>`. The latter requires the existing source map assets and imported resources. It exits nonzero on a failed assertion and records report.json only on success. The sole intentional current-load exception is part of the acceptance contract; an old-load exception must leave the replacement intact.

Before final validation this candidate's dependency closure incorporated the six already-published Stop49 v2 files at main `7460246832a8100bf2bd2fad5d513769e49c72c4`, pinned separately in UPSTREAM_STOP49.json. These do not overlap this batch's nine source files and are not republished as this batch's changes. The expanded regression matrix includes all four changed upstream test programs.

## Closing audit corrections and evidence reuse

The initial v3 full run passed its existing cases, but closing review found that malformed-packet rejection and authentication timeout could advance the transport generation without retiring a pending map owner. A further independent review found Quit followed by tree removal could let the old timer continuation access GetTree after exit. v5 centralizes Main's local close, adds no-UI tree-exit retirement and idempotent disposal, guards the Quit tree lifetime (including removal/re-add), and guards the diagnostic F12 post-draw continuation. EXIT_AUDIT.md records all production Main await/close sites and the unchanged Business retirement paths.

The 38 console executions are reused from completed session63902 on v3+published746, rather than represented as rerun on v5. Only Main.cs and its Godot QA probe changed. CONSOLE_REUSE_PROOF.json checks all other declared source/project bytes, a conservative Compile inclusion union over all 90 non-Godot projects, and all 876 copied assembly/PDB outputs (126 unique pairs, 781 unique physical source documents). Neither changed file belongs to those Compile/PDB inputs. Two console negative results use the same reuse proof. The three old v3 Godot negatives remain historical; three new v5 Godot controls target local retirement, tree-exit retirement and the former Quit-after-exit null dereference. The last uses a specific runtime-fault signature rather than an assertion-message signature.

## Final author verification

The 38 regression runs from completed session63902 (v3+published746) are reused after conservative Compile-union exclusion and physical DLL/PDB/document revalidation against v5, including 44 JSON lifecycle checks, 226 receive-boundary checks, 128 owner-HP checks per configuration, and the Stop49 affected tests. Two unchanged console mutation results are reused under the same input proof. Three new v5 Godot mutations compiled, passed execution-time DLL/PDB/document checks, and failed their targeted assertions/runtime-fault signature. Mutation binaries were subsequently overwritten and are not independently retained; these checks are script execution records, while restored final artifacts remain available for independent re-parsing; the Quit mutant deliberately restores the old post-exit GetTree null dereference. Restored Godot Debug and ExportRelease builds each had zero warnings/errors; the final real-engine probe passed 51 checks. The sole expected engine error was current_load_fixture. Physical DLL/PDB closure counts: {"assemblies": 131, "identicalCopies": 1137, "uniqueDocuments": 4315, "externalNoPdb": 3}. Independent review remains a separate gate.
