# NEW same-intent deadline phase correction

One production file changes, on top of 22cfdbe84. A successful complete same-intent snapshot can tighten the local conservative deadline. Previously an already-playing clip kept its earlier phase until abruptly canceled at that deadline. Accept now seeks forward once when the deadline strictly decreases and the exact current pose, living full HP, scope, generation and animation owner remain valid. It never rewinds, extends a deadline or truncates hurt/training.

This is NEW presentation policy, not recovered original timing or damage logic. Default unnegotiated behavior is unchanged. Actor `_Process` only updates motion/action lifetime; AnimationPlayer independently advances clips, and Main calls Advance each frame. Therefore this patch deliberately does not seek in normal Tick or equal-deadline snapshots: it does not claim generic render-stall compensation or change engine processing order.

## Final validation

`actor-02.log`: actual 250-production-source thin fixture, 47 Actor partial PDB/PE identities, real models and HP atlas, real AnimationPlayer. 41 assertions: previous 33 plus 8 covering exact start, earlier-deadline forward phase, unchanged normal Tick, equal-deadline no repeated seek, already-ahead no rewind, later remaining no extension, and tightest-deadline retirement. Existing hurt/fresh-fact priority and deadline cases rerun. 2000 ms DTO demonstrates recovery; 500 ms case demonstrates expiry, not guaranteed recovery during default short windup.

Final build: zero warnings/errors. Original shared lock and 120s/1024MiB group/768MiB process guard: 8.04s, 628200/478780 KiB peak, no bounded failure. Workspace XDG and existing authorized isolated model root/ordinary HP PNG reused; no new asset copies, no resource permissions changed. Final production/PDB identity checked by actual Probe. `actor-01` is earlier passing 41 checks before additional full-HP gating; retained, not final evidence. No failed run this batch.

Main/TCP/PowerShell were not rerun; this is Actor integration, not full-client or combined network-to-scene acceptance. Previous published source/output pins remain historical; current source pins and this batch results identify the new compiled Actor. Raw logs and generated binaries remain local, only hashes/guard summaries are committed. No original PNG/model/journal/save/token is published. Batch coordination budget is 2MiB incremental; output reused in place, all historical logs retained. `allocation-start.json` and results record net growth (well below budget); no guard was raised.
