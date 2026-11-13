# Independent skill-sync recovery under full pending capacity

One production file changes. Move the existing retry-deadline clear from ProcessIndependentSkills into RequestIndependentSkills after own pending + dictionary registration and before SendAsync. A rejected local admission keeps the recovery schedule; a registered request consumes it once.

The confirmed conditional path requires an already-negotiated stream, suspended recovery (resync or transient save_pending), due retry and 32 unrelated pending entries. Original code clears the deadline before capacity rejects the request, then negotiated=true prevents the first-query fallback after capacity frees. This is not a native reproduction of filling 32 requests.

## Actual results
- Original controlled window: 392 pins; 8 exact source units each; real whole original/candidate partial, Buffer/Envelope/catalog, exact Pending/Match/Binding members, Shared DTO/codec plus explicit facade. Two before-change expected gaps and 14 candidate checks passed, four stages0, 4.045 seconds. Both compilers emitted 5 warnings (one unused production field plus four facade fields), zero errors; complete projected logs are retained.
- Separate fixed11a known-Client compile: 4125 pins, 1843 known files (1537 Client/component C# +302 Shared C# +4 project texts); 1537+1 compiler sources, 167 references and retained official Godot generator. csc41.204/whole41.602 seconds;2480 generated files;7 real Variant-compatible BusinessMain skill-sync bridges;12 CS9258 info,0 warnings/errors. No output DLL/native execution. Packet/ActionResult consumers have no guessed Godot bridge.
- Historical dependency build remains FAILED [0,0,0,-6], Client OOM. Only its successfully completed fixed Shared/World/Attribute libraries were reused.

## Scope
Tests cover exact blocked snapshot, one query after capacity release, full-query fields/registration-before-send, actual accepted recovery, three transient server retries and fourth failure, unchanged one-second delay/5s sent timeout, synchronous success/new busy deadline/nested newer pending identity, actor replacement, initial query and explicit legacy gate. Transient codes are save_pending and its two existing aliases, not arbitrary server_busy.
Time/transport/UI and CombatTestOwner admission are explicit doubles. Fail records flags/notices, not actual disconnect. Full _Process, ProcessCombatTest and GameConnection are source-audited context only. Actual JSON SendAsync does not synchronously invoke handlers; test hooks intentionally stress a stronger boundary. CurrentSkillSyncOwner, registration/nonce, handler, envelope and buffer are real.
No permissions, learned/execution gates, cooldown, protocol, native701/11046 equivalence, skill39L1/42, or retained world/character rules change. No unbind, tooltip, inventory-capacity or unrelated candidate is included.

## Read and reproduce
Default recorded validation is archive-bound, not silently bound to future live production:
  python3 -B tests/IndependentSkillSyncRetry.Checks/validate_recorded.py --models
Add --repo . for strict candidate/helper identity against a checkout.
Prepare only from an existing exact SDK and Shared artifacts:
  python3 -B tests/IndependentSkillSyncRetry.Checks/prepare_reproduction.py --sdk /path/to/dotnet --shared-dir /path/to/shared --repo . --out /fresh/window
The recipe does not download, compile, run or load anything. Its newly prepared smaller input set is NOT the original392-pin execution. API metadata summarizes the original known graph; it is not a self-contained full API rebuild. Catalog/Buffer/Envelope are bound to official repo paths/blob/hash rather than copied again; prepare requires those exact bytes. The before/candidate archives and facade/Program are exact historical compilation inputs moved for reproducibility, not a claim the original compiler used these new paths.

Call/plan/log tokens explicitly project original paths and omit execution-policy fields; raw hashes remain. The private projection consumer verifies every public projection against the complete original actual reports and files. No SDK, binaries, private paths or full source graph is published.
Bounded compatibility checked two old test directories (five unchanged files), their projects/Programs and the LiveProbe source. No old reader needed migration and no old runtime assertion was rerun. This is not all-repository/native/resource completeness or raw-PDB/IL semantic proof.
