# Independent schema16 character roots

This opt-in factory composes the real named directory, WorldSave and combined
Store. It is not selected by the default Host, and does not grant schema15
weapon routes or a schema16 gameplay protocol. The root session identity binds
lifecycle and ownership only; future routes need their own capability contract.

Dependencies: equipment/client branch at 4304702eb8369189165bc24f53460494c6183efe
and NPC combined Store at f6cb9d6f6ecbe204b4d38762c49c3e3344ef81f4.
The Store is compiled from source, as is GenericQuestCore. Other dependencies
are existing verified Host assemblies; no Host process is started.

The executable accepts owned repository, baseline repository, a new disposable
test directory and the real maps directory. It checks careers 1/2/3 fresh roots,
cold reopen, profile pins, unchanged old14/15 behavior, directory selection bound
to its actual stream, one-shot authorization and rejection of old15 equipment
operations. A local TCP pair supplies stream identity, not a mock owner lease.
It does not enter a map, exercise a gameplay TCP route, migrate old saves or
render UI. Full Client/Host and full-scene validation remain outside this slice.

## Verified result

41 checks passed under the unchanged 120-second / 1024-MiB group / 768-MiB
process guard and existing runtime lock. Exit 0, 11.30 seconds, group peak
732772 KiB and process peak 555276 KiB. See verified.log and guard-result.json.
The first run passed lifecycle checks but its final malformed-source negative
case raised KeyNotFoundException. Source hashing now rejects a mismatching
reviewed configuration before parsing; the complete test was rerun in another
fresh directory. Neither run triggered resource protection.

This commit fixes the Store dependency at f6cb9d6f6, before the later Submit/650
addition. It does not claim to test that later revision. The old combined Store
and normal factories are real source implementations, not substituted hosts.
No full Client, full Host, rendering or gameplay route test ran in this slice.
The test harness suppresses only CS0436 for actual-source overlays of existing
Host dependencies; it does not disable analyzers or change guard limits.
