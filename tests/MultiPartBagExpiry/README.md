# Optional schema15 expiry status

Read-only presentation fix: when the original CanConfirm gate becomes false at
now >= expires, an open ready panel with a pending action displays an expired
confirmation message instead of asking to confirm. No admission/time rule changes.
Closing and reopening without an active ticket resets the idle status; repeated
Open while a live ticket exists does not erase it. Unknown outcome and invalid
session messages retain priority. No Host, wire or inventory mutation changes.

19 actual schema15 SelectedClient/controller assertions passed with a synthetic
FrameCodec peer and controlled clock: before/exact/after expiry, zero expired
Confirm sends, unchanged equipment root, close/reopen after expiry and Cancel,
fresh Prepare, repeated Open, unknown outcome and disposed session, and exact
Prepare/Prepare/Cancel/Prepare/Cancel wire sequence with no Confirm.

Baseline 0c82f01ce failed normally after4 assertions at
exact_deadline_replaces_misleading_prompt. Logs are retained. Both runs verify
actual Assembly.Location, runtime MVID against freshly built PE metadata, new
DLL SHA256 frozen after build, and same-source full Shared SHA256. See identity
and complete.log. No old Client DLL is used to validate new source.

Use Test.csproj with SharedAssembly pointing to the already validated full
Shared binary, local runtime.deps manifest, and read-only Shared symlink as in
evidence/execute.sh. The stage paths identify this exact cloud run. The common
guard is unchanged:120s, group1024MiB/process768MiB, shared runtime.lock,
2.25GiB preflight/2.125GiB early stop/2GiB reserve and1MiB stage cap including
baseline evidence. Passed in3.51s, exit0, no bounded failure; group295692KiB,
process162828KiB, stage peak430080B, minimum free2755366912B. No binaries/saves
are committed. Only the targeted19 assertions ran, not prior49/71 suites.

Scope: optional schema15 client components only, not native Godot, default
TrainingEquipment, schema16, actual server transactions or fullClient/Host.
