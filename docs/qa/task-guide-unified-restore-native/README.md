# Native recovery on the existing unified task receiver

The existing recovery view was previously verified on the standalone task client; the unified native fixture still restored via a direct Lifetime call. This fixture now drives its actual Cancel and Confirm buttons against the same unified task/movement receiver, checks no-send dismissal, same-root movement invalidation, duplicate refusal and binding-only success, then completes the existing original three-guide native arrival/contact/submission flow. The view preserves its600×240 base and fits small viewports, including this independent fixture's actual64×64 headless viewport. No desktop visual acceptance is claimed.

Restore only rebinds an existing saved task owner. It is not a cross-map operation, a new task, an automatic submission or a reward. The examined323 remote refs/36 unique Rebind server/protocol blobs did not expose a cross-map route; current Destination/Advance/Stop/Read and strict Map/Epoch scope remain unchanged. No new identity is fabricated, no second reader is opened and ordinary Main/BAT remain unmodified. Task abandonment and source cancel costs are not implemented here.

## Fresh low-disk stage contract

Prepare with python3 tests/RebindUnifiedRestoreNative/prepare.py <fresh-stage> <verified-actions-base-stage>. The base must be reproducible from RebindCompletionActionsNative and match docs/qa/task-guide-native-actions/manifest.json's exact generated Probe hash. It is used only as an immutable generated-source/input reference, not as the new save/runtime directory.

All135 asset inputs must match the repository bytes. Only PNG/JSON/TTF/OTF content read through the existing read-only native loaders is hardlinked. Non-asset metadata is independently copied; no source/Probe, .import, save, .godot or cache is hardlinked. The generated Probe and project are new files, and save/.godot/user dirs are fresh. A link failure stops preparation without a fallback. Asset hashes are verified before and after execution. This preserves the full same-byte closure while avoiding another147MiB asset copy. It does not reduce test coverage or reuse a populated save stage.

Run the unchanged tests/RebindDialogueLifetimeNative/run.sh <repo> <stage> <formal-host-dlls> <maps> under recovery-2350/runtime.lock with tests/qa/active-click-current/run_bounded.py --timeout 120 --total-mib 1024 --process-mib 768. Keep at least2GiB disk free; the existing preparation reserve check remains2GiB+256MiB. No guard, scene dimensions or complete Client scope is changed.

Validation:305 checks passed, build0 warnings/errors, exit0, 62.18 seconds, peak group 784012 KiB/process 782092 KiB. No guard trigger. All135 asset hashes match the prior base, new stage and repository both before and after;86 dependency DLLs rehashed exactly. Disk remained2.5GiB free, above reserve.
