# Bounded source-profile movement observations

This checkpoint adds observation, not a movement fix. Its eight production leaves are exactly the independently reviewed v2 and the later full Client/Host/normal-GUI tested bytes. Parent baseline is attachment checkpoint `396c837a5926f49cb82ed77743f273ebe89916b5`; its Host/shared predecessor bytes are the same relevant b761 leaves. The separate portal Unsupported change is not included.

## Opt-in and privacy

Set `SOURCE_MOVEMENT_DIAGNOSTICS=1` and use the existing source-display profile. Other profiles and default-off sessions emit nothing. Disabled means no observer delegate, event, buffer, writer or output; the static Lazy/factory holder may still allocate. There is no new wire capability, gameplay flag, clock, speed, navigation, combat, save or authority policy.

Only fixed side/kind/reason enums and bounded numeric fields are recorded. Position is the current test session's NEW metric X/Z, finite, absolute value <=100000, truncated to 3 decimals. No account, token, character/hero/instance ID, request payload, save, arbitrary text or exception message is emitted. The transport ordinal is process-local, not an account identifier.

The process-wide budget is 512 accepted events and 1MiB actual UTF-8 including `SOURCE_MOVE_DIAG ` plus newline. A bounded 128-item asynchronous queue never waits on the producer; a blocked or failed writer drops observations. Shutdown does not promise flushing, so absent events are not proof of absent traffic. Existing unrelated engine/application errors are not hidden or budgeted by this feature.

`Queued` is intention. `SocketWriteCompleted` means local WriteAsync and MarkSent completed, not Host receipt or admission. Host `Received`, `Admitted` and `Rejected` are separate. `StoppedUncorrelated` always has command ordinal0 because an older queued command may terminate later. Never equate Client and Host ordinals without independently checking opcode/coordinates/order.

## Tests and reproducibility

The managed test C# and extraction receipt are unchanged from the passed tests-v2. This portable project and wrapper were independently run after their path-only adaptations. Both builds passed with zero warnings and errors; the four fresh processes passed 67/66/98/97 checks, emitted 0/2/0/16 diagnostic rows, and retained identical transport outcomes. All seven steps returned zero and all 24 input pins remained unchanged. See EVIDENCE.json for the exact result hashes. The original baseline failure and subsequent passed result are preserved by hashes in EVIDENCE.json, not copied as bulky logs.

Run with a complete candidate checkout and an isolated fresh output directory:

`python3 tests/SourceMovementDiagnostics/run.py --repository-root /path/to/candidate --reference-dir /path/to/predecessor-shared-output --dotnet /path/to/dotnet --output /path/to/fresh-test-output`

Use a byte-preserving Git checkout (`core.autocrlf=false`) for this SHA-pinned test. Newline-converted source files intentionally fail the input check.

The reference directory must contain `Jianxia2.Shared.dll` and `MobileWorldProtocol.dll` built from the predecessor before these diagnostic types were added. Build predecessor `shared/Jianxia2.Shared.csproj` separately if needed. These tests intentionally compile the current logger from source to exercise its internal bounded buffer, so using a later Shared DLL already containing that logger creates duplicate types and is rejected. The original successful references came from the verified 396c-equivalent attachment Client build; their exact tested hashes are evidence, not a requirement that every equivalent rebuild produce the same DLL bytes. The wrapper records all supplied reference hashes and actual Csc defines.

Baseline and candidate are separate builds and processes; SourceFlavor directly sets CANDIDATE. The baseline GameConnection is the exact pinned predecessor fixture. Both groups use the new diagnostic buffer. Candidate additionally links the real diagnostic partial and verbatim extracted QueueMovement/SendMovementAfter methods with an explicitly minimal scope/property fixture. This is not full MobileBootstrapClient or Host behavior coverage.

Tests cover real loopback packet order, cancellation/no connection, throwing observer, bounded concurrent sink behavior and exact512 budget, plus deterministic retirement while the second command waits on an unfinished first command. An injected NetworkStream IOException is a deliberate test seam, not a natural OS disconnect. The artificial Shutdown/GetStream InvalidOperationException remains the original behavior in both versions; it is not fixed or identified as the GUI cause.

All analyzers remain enabled. HOME/XDG/CLI and artifacts are isolated; heap cap environment variables are removed. No game account, GUI, original GS, full Client build or Host build is launched by this small runner.

## Actual acceptance layers

- Original source-linked tests: baseline off/on 67/66 checks and candidate 98/97; all four transport outcome arrays equal; diagnostic rows 0/2/0/16. Both builds 0 warnings / 0 errors.
- Separate complete production builds: Client4 projects /1255 source documents and Host70 /1167, both 0 warnings /0 errors. Official metadata audit closed actual Csc/PDB identity, including 8 diagnostic and 2 earlier attachment requirements. Three shared library pairs had unequal output bytes but identical source/options and normalized metadata/IL.
- Normal stage3 GUI reproduced predicted position70/31 returning to53/45 after normal short clicks. Safe events showed actual Host SegmentInvalid refusal from authority53.200/45.408, then Client PeerClosed/reconnect/new map8. Earlier49 packets had already stopped Host at its own lagging position. This establishes the refusal/reconnect chain, not a completed fix or a measured attribution of low authoritative tick cadence to a particular CPU/I/O component.
- The run retained 3 known UI asset errors. It is not full visual acceptance, automatic portal walking, combat or AI validation. No movement tuning, catch-up, guard removal or client-authoritative teleport is part of this checkpoint.
