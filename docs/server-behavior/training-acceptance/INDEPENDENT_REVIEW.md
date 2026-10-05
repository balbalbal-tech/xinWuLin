# Independent review boundary

Read-only review, 2026-10-05, covering the explicit NEW training scope. No original GS, paused reverse-engineering branch, dotnet or Godot was executed by the reviewer.

## Core

The fixed-profile arithmetic path, real owner/selected-peer gate, request/revision checks and staged training persistence were reviewed. The initial save validator checked shape without recomputing damage; it was strengthened to recalculate fixed-profile AfterDefense/Damage/HpAfter and reject both actors at0, invalid first-turn HP and revision≤turn. Targeted persisted-file rejection and actual active-round restart/continuation cases were added and executed separately.

The 1000-round budget fixture is an actual serialized/save/reopen/TCP-continuation test, not only a size estimate. The reviewer read its implementation; its executed numbers are recorded separately in summary.json.

## Client

Request/opcode/epoch/authentication/connection/character bindings, duplicate suppression, old-reply handling, staged resource loading/cancellation, cleanup of held/candidate scenes and static render registrations were reviewed. Server HP is distinct from animation replay. Full death duration, repeated clips and source-asset closure have separate engine execution evidence.

One stale initial “requesting” caption was replaced after a successful non-Strike reply; its added component assertion is included in the final39-assertion run. No HP/animation rule changed in that correction.

## Live integration harness and artifacts

The live harness calls production BusinessMain methods and GameConnection against the real BusinessHost. Unlike the component controller tests, this path does not inject TrainingReply or synthetic HP. The Python runner performs true temporary local registration, trusted stop-only import, actual host termination/restart, disk checkpoint checks and post-run unchanged-Gameplay checks.

A local startup-child cleanup gap was closed: the runner now stops a child if log reading/parsing or startup waiting fails before that child is returned to the outer owner.

The privateFilesExcluded field is a declaration, not an access-control mechanism. Publication therefore uses an explicit source/report allowlist; account hashes, tickets, isolated saves/imports and the raw full movie are excluded. Only training-page PNGs and the trimmed native-frame video are delivered.

## Result and limits

No remaining must-fix defect was identified within the reviewed finite core/client scope. Actual execution counts, warnings and pixel/video observations are reported in TRAINING_VALIDATION.md and the machine reports; they are not attributed to this read-only review. Manual UI/layout acceptance and full original combat parity are expressly excluded.
