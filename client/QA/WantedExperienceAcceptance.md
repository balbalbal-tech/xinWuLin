# Ordinary source experience client acceptance

The existing owned combat wire shape is unchanged. Only the exact additional
policy `source-ordinary-exp-v1` admits actual levels 1–99, stored EXP 0–2,000,000,000,
and a positive server-derived threshold up to 2,000,000,000. Stored EXP may equal
or exceed that threshold. The legacy `explicit-known-no-level-change-v1` policy
retains its original validation and display. Unknown policies are rejected.

The production combat text and separate NEW QA HUD show actual stored EXP and
actual level. For levels below 99 they report whether the EXP threshold has been
reached. At level 99 they label row100 as the storage cap and never advertise
level100 readiness. Manual level-up remains unavailable; no upgrade button,
upgrade opcode, local EXP mutation, or local level mutation was introduced.

The original UI resource files and production combat view are unchanged. The
queued-target retirement fix and existing identity/context/revision fences
remain in place. The live scene uses the same production controller/transport
and original model assets with the established NEW target visual mapping.

## Synthetic boundary scene

`res://QA/WantedExperienceEnvelopeAcceptance.tscn` emits
`WANTED_EXPERIENCE_QA_REPORT`. It checks both policies, source domain boundaries,
missing/null/quoted fields, unknown policy strings, owned pending requests,
identity/context/revision rejection, refresh without mutation, valid pushes,
late replies, logout, honest threshold readiness, and level99 storage-cap text.
This is synthetic controller/text verification, not source execution or model
rendering. The prior combat, queued-replay, target, turn-in and lifecycle suites
remain separate regressions.

Under the serial build/engine lease, run
`bash client/QA/run_wanted_experience_regression.sh OUTPUT_DIRECTORY` with the
existing approved `DOTNET_ROOT`, `GODOT_BIN` and `NUGET_PACKAGES`. This rebuilds
once and runs the prior suites before the dedicated experience scene. It does
not download an SDK, install packages, or perform a vulnerability audit.

## Real-host scene

`res://QA/WantedExperienceLiveAcceptance.tscn` reads a host-created private
`WANTED_EXPERIENCE_LIVE_CONFIG` file and emits the sanitized
`WANTED_EXPERIENCE_LIVE_REPORT`. Required config keys:

- `host`: `127.0.0.1`; `port`, `username`, `password`, `characterId`
- `mode`: `exact86`, `already-ready`, `capped`, `gate-cap`, or `gate-predicate`
- `hostSignalPath`, `expectedExperienceBefore`, `expectedExperienceAfter`,
  `expectedNextLevelExperience`

The scene authenticates, selects the owned level86 actor, accepts the actual
source officer option, then writes `accepted\n` to the host-only signal. That
signal allows trusted arrival in the fixture; it is not a movement opcode. The
scene fights the real main and source-created companions, checks exact source
EXP and unchanged actual level, completes source turn-in, refreshes, and verifies
logout/relogin persistence. It never injects a completed quest, death, EXP or
level. The independent host report verifies the once-only receipt, source
GetLevel behavior and persistence; client screenshots cannot establish them.

For actual rendering, set `WANTED_EXPERIENCE_RENDER=1` and
`WANTED_EXPERIENCE_CAPTURE_DIRECTORY` on the existing real display. The optional
`WANTED_EXPERIENCE_RECORD_READY` file gates login until a real recorder frame
exists. `run_wanted_experience_video.sh` records the explicitly titled actual
Godot window with the existing `xwininfo`/`ffmpeg` route, preserving the production
TCP flow. It does not fabricate responses or assemble still frames into video.

Reports explicitly distinguish original model rendering and the NEW QA HUD
from the unavailable original UI. No original GS execution, oldLua execution,
NPC model parity, GS placement, terrain, navigation or manual mouse claim is
made. Record pass counts only after each stage has actually run.

## Verified 2026-10-06

- Client build: 0 warnings and 0 errors
- Six existing suites: 574 assertions, including queued replay retirement,
  canceled loading, navigation, stale replies, logout and character replacement
- Dedicated experience controller suite: 64 assertions
- Five real server → Godot modes: 623 assertions, with exact stored EXP,
  unchanged level86, actual source turn-in, reconnect, restart readback and
  private-fixture cleanup in every mode
- Live runner confirmed its source and binary hashes stayed unchanged throughout
  the five modes

See `WantedExperienceVerification.json`, `experience-results-20261006/`, and
`tests/WantedExperienceHost/results/live-20261006-1443/` for those headless runs.

The final host test binary was then used for one actual cloud-desktop `exact86`
render: 127 assertions, stable source/binary closure, actual source/restart
verification and complete process/private-data cleanup. The 41.37-second H.264
video is 1180×812 at 30 fps. Decoded video frames at 3.0s and 40.5s visibly show
EXP 477675627 → 477764379, actual level86, and unavailable manual upgrade.
Reports, five original-clip screenshots, the video, and decoded-frame QA are in
`tests/WantedExperienceHost/results/render-20261006-exact86/`.

The five-mode headless run retains its historical closure. Only the newly added
host persistence-fault tests, their test entrypoint/runner, and the host test DLL
changed before the rendered run; production and client hashes match. The two
closure files are kept separately. Original UI and manual mouse acceptance are
not claimed by either run.
