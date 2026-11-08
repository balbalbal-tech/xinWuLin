# Explicit contact-service cold restore

Fixed parent:906f1363741ccea8f58a878c63ca4450bb17671d. This slice adds only a
server-composition method to NewRebindGuideContactService and its real integration
test. Existing v6 requests, source pages, default Host, Store policy/profile and UI
are unchanged. It does not make the production fixed-spawn TLS entry fully playable.

## Result

43 checks passed in37.10 seconds. The actual modified service and its Store/Core,
Directory, WorldSave, CombatSession and MapEntry dependency sources compiled with
0 warnings and0 errors.86 formal Host dependency hashes were rechecked against
`../task-store-continuity-verification/dependency-match.json` before execution.
This is a component build, not full Host or Client compilation.

The test uses actual career3 fresh creation, original1207, manual level2/3,
authoritative timed native paths, four original1267 page ACKs and actual Active
persistence. It closes the gameplay root and reopens through Directory and a new
selection/MapJournal. Implicit restore and stale root are rejected without writing.
Explicit Restore generates a server operation ID, performs existing Store prepare/
confirm under the map gate and trusted-world callback scope, then marks only this
service attached. The appended owner binding preserves business records, level
history, XP and equipment. Duplicate restore does not append. Restored Active visits
the original landmark and submits at its original NPC for650XP once. A second cold
open retains720 totalXP, one reward and the binding, and verifies history bytes.

Original guard and shared lock were unchanged:120 seconds,1024MiB total,768MiB per
process. Peak RSS507820KiB; bounded_failure=null. No timeout, memory protection or
permission denial occurred. Disk had23GiB available before testing.

`actual.log` preserves an8.78-second ordinary fixture compilation failure: the
WorldContext field is Connection, not ConnectionGeneration. Only this test field
was corrected. `field-fixed.log` is the successful complete build/run. The first
attempt never ran the fixture or published a root.

## Remaining boundary

No wire opcode invokes Restore; no automatic resume or old-profile migration.
The caller must explicitly select an already authenticated new map owner with the
current full root CAS. Store failure/unknown-outcome rules are unchanged. This test
does not add network outcome recovery, re-test protected schema14 runs, or claim
new fault-injection coverage. Prior Store-level restore fault tests remain separate.
