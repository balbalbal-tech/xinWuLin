# Live locomotion correction

Apply directly on main 15583fb1611989aff34c1790b58735630527249b. No unpublished GS39 dependency or files are required. This overlay replaces the previous guessed unarmed idle and supplements, rather than reverts, its tangent-facing and same-frame camera ordering.

## Reproduced defects

The production server combined PeriodicTimer(100ms) with strict 100ms elapsed gates. Sub-millisecond callback jitter or later checkpoint timestamps discarded scheduled advances. Since the next advance was capped to 100ms travel, samples frequently arrived 200ms apart with only 100ms of movement. A client that replays received positions correctly necessarily starves. Server correction uses fixed-phase deadlines, a 1ms admission tolerance, bounded actual elapsed credit, and retains failure retry throttling. It does not increase the Speed=4 gameplay policy.

The previous ActorView selected idle whenever a rendered frame had no displacement. Original Unit.UpdateTurnAndMoveState selects Run while path movement/turning remains active. The presentation now separates path intent from rendered displacement. Brief empty queues retain Run without predicting any position. An explicit Stop drains the received tail then selects idle. A NEW 500ms silence limit releases Run after no fresh movement position; duplicate same-point updates do not renew it. New path intent or a fresh point resumes it. Death overrides Run; skill/training playback retains its existing ownership; actor/session replacement resets presentation state.

## Verified source states

The recovered basic_actions table, the original STATE_ID enum, and original EnterState arithmetic establish body1/2 weapon0 Normal_Stand= k_stand2_m1/w1 and Run= k_walk_m1/w1. The old guessed k_stand1 was Battle_Stand2 (13). Four source clips have 123 bound tracks each, no missing tracks or warnings. Exact source hashes and conversion output hashes accompany the overlay. This is a finite unarmed 1011/10212 mapping, not a reconstruction of every weapon/mount state.

Original animation rate is 1 + field9 - prototype.speedWalk. The current protocol does not carry those original values; 1x remains an explicitly NEW presentation policy. Appearance ID is not evidence for the original prototype ID.

## Bounds and validation scope

The replay buffer holds at most 500ms of remaining route distance divided by supplied speed, plus up to 100ms startup wait. This is not server-timestamp age; the protocol still lacks server timestamps. Replay uses straight segments between received positions, not the full navigation path. No unreceived position is invented. Long frames/discontinuities may snap to the latest received point, so no universal claim of flawless smoothness is made.

Live validation uses a full rebuilt BusinessServer, real loopback TCP, actual GameConnection, actual ActorView/AnimationPlayer and same-frame camera follow, a newly registered/created ordinary character, real monotonic timers and state persistence. The headless probe does not cover full BusinessMain UI/map pixels or WAN jitter. The supplied user video visibly shows rhythmic ground motion stalls but cannot identify its commit by pixels.

## Earlier mixed-tree diagnostic results (not the release binding)

- Full host and full client rebuild: 0 warnings, 0 errors, default analyzers retained.
- Pure helper: 2392 assertions; headless real Godot: 115 assertions including both bodies, eight directions, source clip binding, no Run restart on empty frames, duplicate-stream timeout, stop, death and restore.
- Scheduler: 826 new assertions and 11 original movement scenarios / 1686 assertions.
- Real TCP baseline: 432 warm moving frames, 90 stopped-position frames and 90 wrong-idle frames (20.83%); position packet gap maximum 200.8ms.
- Two independent corrected TCP runs: each 432 warm moving frames, zero stopped-position frames, zero wrong-idle frames; maximum position packet gap 101.4ms; average render speed 3.9999 and standard deviation 0.0012–0.0014. Camera XZ lag from actor was zero. Both stopped at the latest server endpoint and returned to idle.
- Imported AnimationPlayer selected locomotion_run, the verified k_walk source alias, throughout both corrected moving windows. Original source idle lengths are male 2.8666668s / female 1.2666668s; Run is 1s for both.

Run `python3 analyze_tcp.py baseline-tcp-r2 after-tcp-r1 after-tcp-r2` from this directory to rederive metrics. cloud-invocation.sh records this cloud's exact integration invocation (its paths need adjustment elsewhere). Raw traces intentionally exclude account passwords/save directories.

## Independent release binding

The final release tree was reconstructed from the verified b5 main recovery plus only the four already published b346/bc37/49b/15583 overlays. The missing female manifest was restored from the exact 15583 tree blob c1109870f8df85cbf9a562711d3a5f955e095793. All 86 unpublished GS39 added paths are absent. The production patch bytes did not change.

- Full independent host rebuild: 0 warnings, 0 errors.
- Full independent client rebuild: 0 errors, 2 NU1900 environment warnings because NuGet vulnerability-cache location /home/agent/.local/share/NuGet was read-only. Default analyzers remained enabled. This is recorded, not suppressed.
- Real TCP on this independent host and client: 432 warm moving frames, zero stopped-position frames, zero wrong-idle frames; Stop settled.
- Independent Godot male/female animation and state probe: 115 assertions passed.
- See MAIN15583_BINDING.json for exact tested binaries, preimages and source construction; main15583-tcp.json and metrics contain this run, separately from mixed-tree diagnostics.

This is a cadence/state correction stage. It replays received server positions. It does not implement client-local path prediction or claim to restore the original opcode47 path /48 correction /49 stop architecture.

The server scheduler correction is NEW reconstructed-server policy, not code claimed recovered from the original GS. Received-point replay is a short-term client substitute. The original AutoWay immediate local path start remains a separate next stage; all client behavior reconciliation must use pinned jian2Code as its source of truth.
