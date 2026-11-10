# Once-only inventory owner-retirement notice

Candidate directly based on published50410ec8e MainInventory, not the pending readout or paused failed refresh candidate. Formal source is not modified by this package.

retirement-first01:20 PASS,0 warnings/errors,3.26s,peak group315200/process164808KiB,final allocated4,427,776B under8MiB. Original60s/group512/process384MiB and disk/runtime-lock limits.15 pinned inputs verified before/after; lock reacquired/released.

Three exact candidate Main methods (RefreshInventory, PresentInventoryOwnerRetirement, ReceiveInventoryOrOther) execute with actual InventoryState/TrainingEquipmentState. Label/View/connection and unrelated dispatch/background-send collaborators are explicit spies; no Godot/native UI, network or full Main claim. Tests cover real open→retired on null/transport/character/map/epoch changes, once-only behavior, already-closed state, ordinary increasing world revision, exiting/graceful exit, status changed by another operation, actual training Prepare→TransportFailed unknown and actual malformed-reply fault priority, receive-before-Tick and unrelated packet handling.

The notice does not reopen inventory, refresh, clear unknown/fault, replay an operation or retain stale data. It is suppressed if a different status message has replaced the captured one. This is not a general severity system for arbitrary old status prose. Candidate preserves existing unconditional RequestTrainingInventoryRead behavior, deliberately excludes the separately pending refresh receive-gating change.

Apply only the three documented retirement hunks after checking current source ancestry; never overwrite a later readout/refresh file wholesale. See DEPENDENCY-ORDER.md. If readout is applied first, recompute merged base/after hashes and reverify the exact method bodies on the new baseline before publishing. No runtime state, credentials or user saves in package.
