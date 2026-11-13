# Source-bound ordinary Stop / cast fixture

Status: controlled execution passed, including the real DTO and behavior checks.\nSource comments retain preparation-time wording; RECORDED.json and logs are the later actual evidence.
Production changes: zero. Fixed published source: 4a58e6a3.

15 compile files: 8 complete production helpers/partials; 3 exact assembled source
files; unchanged controlled DTO input; Program; facade; global usings.
COMPOSITION.json reconstructs the 11 real-source files byte-for-byte. Real Match,
both full packet handlers, gates, tracking, retirement, cooldown, event receipts,
feedback and life-fence methods are included. Selected recovery gates/records are
real, but recovery remains null; the watchdog is a fail-if-recovering facade.

The transport double permits only Stop, active Cast/state-read and ordinary
state-read. It uses real gates and tracks immutable request IDs in the actual
Pending/Match shape, then calls real tracking methods. It is not production Send,
GameConnection, TCP, a dispatcher, or a server. Packet order is test-controlled
processing order, not arrival-time proof. The production Send is read-only reference.

Time, GD, UI, gesture and AdventureView are explicit doubles. Successful visual
calls are observations only. Ancillary NPC/click/navigation cancels and unrelated
movement observers are record-only. Path Stop is explicitly false; first-entry,
Move-only, lesson, rabbit-projection, native Apply and unexpected recovery paths
throw. No SourcePrefab/catalog/resource loads, engine, Host, network, auth, store
or original701/1267 path. No role/permission39/42,11046 or cast-ID parity claim.

The ordinary read-refresh throttle is ulong.MaxValue, matching an existing QA
setup pattern, so the real RequestOrdinaryCombatState exits before sending.
In group3 a valid current owner is explicitly seeded before actual Ensure sends
the fresh state request. That setup is not an executed refresh/reconnect pipeline.

Three groups cover Stop retaining authority, current-owner equal revision2 versus
strictly greater3, and old valid cast rejection without consuming a new state ID.
The actual current state response is a positive control. No production bug found.
15 labeled behavior checks plus one logged DTO gate containing18 real C# Require
checks are planned. Saved expected lines are not actual pass logs.

Reference library: the exact prior successful Shared DLL/PDB from a historical
four-stage window whose overall status remains FAILED [0,0,0,-6]. Only its first
successful dependency is reused. No client success is inferred from that failure.
The new fixture is managed facade-only, not full BusinessMain/native validation.
