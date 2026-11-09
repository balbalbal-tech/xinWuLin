# Schema17 read-only source prerequisite query

Internal server composition reads actual cold-opened schema17 roots; it never obtains an AggregateLease, commits, issues an authorization token or grants a task. There is no opcode registration, TCP route, account selection or UI. A future host must separately prove authenticated ownership before exposing this service. Request/root matching is a stale-data and cross-root fence, NOT authentication.

Pinned original main/condition tables fix scope261–265. The service only reports explicit Sex805/806 and TaskID297/804 facts:264/265 require sourceSex1/2 and completed263. Sex comes from the actual durable GS identity, and the existing actual GsTaskCompletionBitmap reads the stored zero word as known-incomplete. Other conditions (level, route, variable, ExTask, equipment, room, live contact etc.) remain unevaluated. Positive sex match never means eligibility. All replies say disabled, CanAccept=false, CanFinish=false and ExecutionEnabled=false.

Request codec accepts only mode/source identity, positive request ID, real32hex character ID, root revision0/hash and task261–265. It has no client sex/completion/item/position field. Reply codec rejects grants and inconsistent source-condition fields. Exact canonical decoding rejects missing/extra/duplicate/alias fields and limits both sides to4096 bytes. Reads are deterministic; repeated requests produce identical replies and leave durable bytes unchanged. There is no mutation retry semantic or claim of connection authentication.

Tests compile actual service/protocol/bitmap source and real Store+Core. They create two genuine schema17 roots, close/cold-open, query all five tasks, exercise wrong root/source/schema/task/generation representation, fabricated qualifications and unsafe replies, and verify no runtime lease is enabled. Existing Store files are not modified by this slice; fixed dependencyd0f51fead. In particular this cannot expose266/267 or assume the unproved native global-task hook.

Run with existing lock and unchanged120s/1024MiB group/768MiB process guard:
`dotnet run --project tests/GsFreshPrerequisiteRead/Test.csproj -p:HostAssemblyDirectory=<verified-output> -p:UseSharedCompilation=false -p:BuildInParallel=false -- <repo> <fresh-output> <verified-maps>`
No full Host/Client/Godot or live player save. This is a real read-only data path and strict protocol component, not an authenticated network service or playable task chain.
