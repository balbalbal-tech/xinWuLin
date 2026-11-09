# Optional schema15 bag Prepare panel generation

The actual NewMultiPartBagController now captures its panel generation before
awaiting Prepare. A Prepared reply after close/reopen follows the existing Cancel
path instead of making the new panel confirm the old action. No Host, wire,
permission, receipt or cancellation failure contract changes.

49 assertions passed against actual schema15 controller and SelectedClient,
with same-branch full Shared and synthetic FrameCodec replies. Coverage includes
paused Prepare, close/reopen, exactly Prepare then Cancel, old display rejection,
new-generation Prepare, Cancel Rejected/OutcomeUnknown/EOF/IOException closure,
no retry or false cancellation-success claim, and normal same-panel Confirm.
Repeated Open after completed Prepare retains its existing confirmation semantics.

Baseline before production repair failed at
closed_epoch_prepare_not_adopted_after_reopen after three assertions. This is a
normal behavioral failure, not a resource failure. The earlier attempt0 pointed
at an external old Test.deps and accidentally loaded the old schema16 test; its
71-check output is retained ONLY as a wrong-binding setup failure, never credited
as schema15 coverage. The standard deps manifest was placed beside the new DLL.
The passing run checks its exact Assembly.Location, compares runtime MVID to the
new DLL's PE metadata, compares SHA256 against the value frozen immediately after
build, and checks Shared SHA256. All logs and identities are retained.

The test csproj accepts SharedAssembly pointing at the existing same-source full
Shared binary. Private=false avoids copying it. The isolated stage provides a
read-only symlink and a local deps manifest; no original DLL or metadata is edited.
Shared source is unchanged between the original 41043d3fa build baseline and this
branch HEAD. Client/controller source is compiled directly, never taken from old
Client binaries. Runtime assembly identity is recorded in complete.log.

Unchanged common guard: 120 seconds, group1024MiB/process768MiB. Shared runtime.lock,
2.25GiB preflight, 2.125GiB early stop and 2GiB reserve remain. The complete stage,
including earlier evidence, is limited to4MiB. Passing run: exit0, no bounded
failure, 3.51seconds, group299564KiB/process166356KiB; measured stage peak471040B,
minimum free2766266368B, final free2766282752B. Evidence copies are small additional
publication files, not runtime saves. No binary or temporary save is committed.

Scope is optional schema15 client component behavior only. No native Godot,
full Client/Host, real server transaction, default TrainingEquipment or schema16
acceptance is claimed. Synthetic replies prove client fences, not authority.
