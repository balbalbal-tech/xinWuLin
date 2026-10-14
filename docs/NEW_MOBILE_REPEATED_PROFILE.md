# NEW repeated clear-segment integration profile

This is an isolated opt-in adapter, not recovered original mobile-server behavior and not unrestricted authoritative repeated walking. Default static/legacy and `--mobile-one-path-v1` retain their selected behavior.

## Explicit activation and identity

On Windows, after the companion launcher files are included, first double-click `Start-MobileRepeated-Server.bat`, then `Start-MobileRepeated-Client.bat`. Keep the server window open. These experimental entry points read existing Maps/Godot configuration but use a fixed separate `runtime/saves-mobile-repeated-v1` save, never the default launcher's SaveDirectory. See [Windows launch instructions](windows-mobile-repeated-20261014/README.md). The launchers received static checks only; PowerShell/Windows execution is a local acceptance step. The ordinary/default launcher is unchanged.

Manual equivalents:

- Server: existing paired CLI with `--mobile-bootstrap-profile new-mobile-repeated-v1`; all existing required projection/maps/business-data/data-dir/navigation arguments remain required. Use a new dedicated absolute save directory.
- Godot: existing `--business-world-profile mobile-decompressed-bootstrap-v1` selection plus `--mobile-repeated-v1`. Do not combine with `--mobile-one-path-v1`. no default launcher is changed.
- Auth/launch identifier is exactly `new-mobile-repeated-v1`.
- Canonical authority/store identifier is exactly `NewMobileRepeatedMetricProfile.PolicyId`, `new-mobile-metric-repeated-v1`, with its exact Definition hash. The launch identifier maps to `NewMobileAdmissionMode.MetricRepeatedV1`, never a string-prefix match.
- The existing onepath launch identifier remains `new-mobile-metric-v1` and its canonical hash remains unchanged. Existing onepath/idle save markers cannot be opened as repeated. Repeated enrollment rejects idle migration and mismatched existing canonical policy. There is no migration authorization or implementation here.

## Actual path

The existing single production `MobileBootstrapClient` owns the socket and its shared `GameConnection` writer. Godot input calls `RequestRepeatedPath`; the frame calls `AdvanceRepeated`. Both run synchronous state transitions on the constructing owner thread. Every immutable action batch drains and appends to the existing `_movementTail` before returning to input. There is no await or externally supplied completion callback inside the transition, no per-operation cancellation of already committed bytes, and no latest-only coalescing.

Speed56 installs4, then57 is appended to the same movement tail before readiness. Single-install speed4, local queued57 readiness and Host SpeedReady admission are explicit NEW bounded policies; original source supports later speed56 updates and does not establish a server-authorized prediction-time budget. No token or proof-ACK pause/resume protocol is inferred. Replacement47 snapshots current local P/D and invalidates the old operation without sending49. Natural local completion or active explicit stop commits one local49, then clears active ownership. Subsequent47 follows that49 even with a delayed writer. Zero-length accepted clicks emit47 then49 in the same batch. Retired or obsolete operations cannot finish a later path; leave/logout/remove/disconnect retire state and map writer scope. In-flight whole frames may finish before retirement control; bytes already writing cannot be recalled.

The source54 proof feature is NOT implemented. The state emits a pre-movement barrier action; this profile has no proof collector and explicitly no pending proof. The facade satisfies that invariant and counts `NoPendingProofBarriers`; it sends no54 and does not label a no-op as a proof send.

Host47 validates original body and forwards only target intent to canonical authority. Host49 forwards actual command1 intent, including idle and duplicate stops. It never imports client-reported P/D. Every admitted command uses the same core five-slot FIFO, one accepted Breathe dispatch, persistent current-command metadata and actual callback; there is no separate movement scheduler. Capacity/domain refusal synchronously retires the runtime and sampler subject, blocks not-yet-started actor writes on that connection and closes it. Local enqueue success is not server acceptance.

Each accepted heartbeat still saves canonical binary64 position/facing/resources and business/script mirrors before updating scope publication. Failure freezes further callbacks/publication through the existing recovery latch, retires authority and closes. No source prefix is replayed. Durable reopen resumes idle with a fresh route/FIFO/lifetime.

## Owner outputs and correction boundary

No ordinary owner47/48/terminal49 is materialized in this NEW adapter. Source dispatch events, outcomes, control gates and heartbeat diagnostics remain available; this does not assert that original GS was observer-only. No new per-arrival owner49, periodic49/64, threshold, ACK or on-wire path id is invented.

Original mobile source supports a stop-noecho49 consumer. This bounded profile does not implement its server correction producer or consumer integration: unexpected incoming49 fails visibly with `repeated_unexpected_owner_stop`, retires the scope and sends no echo. It is neither ignored nor treated as acknowledgment of the latest path. Legitimate locally generated C2S49 is independently sent normally. Explicit relocation64 and observers remain outside scope.

## Finite domain and divergence

One concurrent Hero, map100/resource10025/mobile25, native navmesh source identity, server speed4/18 per accepted callback, direct clear segments no longer than256, planar finite bounded coordinates, KeepDistance0, no OffMesh stops, bounded original source maintenance state. Immediate heading, binary64 metric stepping and exact endpoint are NEW spatial adaptations, not GS near16/turn timing equivalence. Client render prediction uses continuous speed × min(delta,0.125), passing actual Godot `_Process(delta)` through the facade. Source: `Unit.cs:841,846–847` calls GetMoveDeltaTime → UpdateTurn → UpdateMove; `Unit.cs:895–898` returns AppTime.deltaTime; `Hero.cs:581–584` caps each delta to0.125; `PathMoveComponent.cs:203,238,252` consumes available time at move speed. The spatial immediate-turn subset is still NEW. There is no fractional18Hz accumulator or catch-up budget in the client; server remains source18Hz accepted callbacks. The earlier standalone repeated119 semantic assertions are retained using multi-render-frame test helpers, plus60/144fps, cap, endpoint and once-only49 cases.

No automatic correction exists. Client prediction can reach a target earlier, and its natural49 can stop server authority short. Backlog/latency/turning also cause drift. The TCP integration records display and canonical positions independently and does not assert zero drift. The UI warns about this limitation.

## Tests and assembly

Apply the accepted metric package baseline, the repeated client-state publication, then the frozen repeated authority overlay, then this overlay. `tests/MobileRepeatedProfile` references actual Host and production networking/facade and uses a controlled TimeProvider solely to invoke the real Host Breathe seam; it does not replace source dispatch. Run with repository root, maps package, fresh output path. The incoming49 boundary case deliberately injects the production facade receive queue because this Host does not produce such packets; it is not an assertion that a real correction producer exists.

Tests cover profile marker isolation, durable policy mismatch refusal, speed readiness, active replacement, stale completion, local completion49 before next47, same FIFO command1 retention, idle/duplicate49, no ordinary owner packets/proofs, retire/reselect, unexpected49 failure/noecho, actual TCP capacity5/refusal6, durable reopen, and injected save failure preserving old bytes with sticky recovery/no next callback/noowner49 followed by exact P/D/resources reopen. These are minimal integration tests, not exhaustive proof of all audit matrix cases. No renderer/Godot screenshot acceptance is claimed by the console suite.

The integration was compiled and tested against the accepted authority source (main74a3d55d4721e353c191a130b2e5fb5f0d6075ef); execution results and exact code hashes are recorded in `mobile-repeated-profile-20261014/TEST_EVIDENCE.json`. No original GS execution/loading/emulation, upload or publication was performed by this implementation worker. Existing explicit compile-list test projects only add the required new state source; their assertions are unchanged.

## Measured final divergence and local acceptance

The controlled-clock TCP test intentionally permits rendering to finish while authority receives only one movement callback. After the real local49 is consumed as source command1 on accepted frame7, the client displays X77.316 while canonical X is75.53822411431207 at the same Z. The measured final distance is1.7777777777777715 world units in BOTH Debug and Release. This is expected evidence of the missing correction producer, not a passing convergence claim; no snap or threshold was added. Reconnect displays the durable canonical position, so a visible jump on reselect remains possible.

For local acceptance: check that rapid replacement stays responsive, that60/144fps movement no longer waits for18Hz client steps, that local natural completion49 precedes the next47, and that repeated clicks exceeding the source FIFO capacity close the experimental scope rather than silently accepting. Treat final displayed/canonical mismatch and reselect jumps as documented limitations. No real Godot renderer click/video acceptance was performed here; Godot C# compilation is separate evidence.
