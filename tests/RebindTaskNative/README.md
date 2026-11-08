# Optional original TaskForm over the authenticated task TLS channel

Fixed server snapshot protocol:4b42c363dce37e7a7b6304a65759aab90ec1d8e4(v6). The actual client explicitly adopts v6 and exposes an owner/root-bound read snapshot with copied immutable rows. NotStarted is a recorded phase, never permission to accept.

NewRebindTaskFormAdapter projects only verified task title/source/phase/progress/instance/receipt. NewRebindSourceTaskEntry mounts the existing retained LegacyTaskForm; its only permitted action is the original Inspect/重新核验 callback. No acceptance, page ACK, movement, turn-in or item permission is created. The protocol does not provide total XP, and the UI says so rather than calculating it. Closing or retiring the selected connection retires the form; a readonly failure is not evidence about any mutation.

The isolated Godot probe compiles current original TaskForm and actual adapter/client sources, verifies their runtime MVID, uses original assets, and injects a real mouse click into the original action button. One actual loopback TLS connection performs explicit task intent, credential authentication, fresh character creation/selection, saved-position MapJoin, channel handoff and three actual Inspect requests. Exact certificate pinning is fixture-only; no system trust change or persisted private key. Server checks every read leaves exact Store bytes unchanged and cold-opens the same root. Only fresh level1 NotStarted UI is covered by this native fixture; richer phase facts are independently checked through the actual client/Store test.

Default Main/GameUi registration, equipment, old saves and task execution permissions remain unchanged. Headless1280x720 is logical input validation, not a screenshot or full-scene visual acceptance. No full Host/Client build or restricted test retry.

Preparation: python3 tests/RebindTaskNative/prepare.py <new-stage> <verified-client-root>. Under the established shared lock and unchanged120s/1024MiB/768MiB guard, run bash tests/RebindTaskNative/run.sh <repo> <stage> <baseline> <actual31maps> <verified-host-DLL-directory>. Evidence includes exact executed command and dependency/source/asset hashes.

Verified:18 actual Godot checks plus server verification of all3 readonly frames and cold bytes,18.31s;244 real client three-task/state/receipt/cold checks,51.15s. Both actual source builds had0 warnings/errors; both original guard runs exited0 with no trigger. Native group peak919852KiB; no full application was run.
