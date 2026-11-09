# Actual cache negative-path regression

This test executes the existing production `NewOwnedSkill701Cache` and its real
embedded skill-manager table reader. It does not substitute mocks, fabricated
metadata or a parallel cache implementation. No production source changes are
made.

## Purpose

The source-slot audit identified 108 requests above their master MaxLevel, 19
references missing from the master and four positive IDs with blank levels.
Those observations alone do not prove what the current executable API does.
`tests/NpcSkillCacheAdmission` supplies every pinned source slot except the
explicitly supported `(701,2)` pair to that API. Each rejected call must leave:

- no borrowed view;
- zero allocations, cache entries and releases;
- no load or cache-store trace steps.

The test independently reads the original NPC bytes and master coverage rather
than trusting the preceding audit's generated anomaly list. It also tests 99
explicit ID/level combinations, including int32 limits, WORD wrap candidates,
byte-level aliases, and levels 1, 20 and 21 for skill 701. Even a level within the
table's maximum does not grant the existing finite execution capability.

After all rejections, the real manager metadata and permitted 701/type lookup
must still work. A second owner must remain independent. Double disposal of the
empty cache must be harmless, and both supported and unsupported lookup requests
after disposal must fail with `ObjectDisposedException` before loading anything.

## Important interpretation

These are current **NEW finite-capability** rejections, not claims that the
original game rejects every corresponding skill. The code intentionally allows
only skill 701 / level 2; this test does not remove or bypass that guard. It
therefore cannot establish the generic original manager's over-level behavior
or prove the +0x30 gate independently of the earlier capability guard.

Supported `(701,2)` source slots are counted but deliberately not called. There
is no Lua execution, live NPC installation, save, network, scene, full Host or
client test. Existing positive-load tests remain separate. Source/table presence
must not become an accidental execution permission while future skills are added.

## Reproduce

```sh
dotnet build tests/NpcSkillCacheAdmission/NpcSkillCacheAdmission.csproj \
  -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet tests/NpcSkillCacheAdmission/bin/Release/net8.0/NpcSkillCacheAdmission.dll \
  . /tmp/npc-skill-cache-admission.json
```

The output path must be outside the repository. The result records exact input
hashes, observed real manager values and the counts of actual API calls. Runtime
results are reported separately from the earlier offline Python corpus checks.

## Actual result

Release build: zero warnings and errors. Final execution: **60,080 checks PASS**,
including 18,271 actual source-slot rejections and 99 explicit boundary
rejections. All 108 over-MaxLevel slots, 19 missing references and four blank
levels were included. The 1,537 supported `(701,2)` slots were counted but not
executed. No skill object was allocated or loaded by these calls.

The initial test run failed before cache creation because the new test treated
every master MaxLevel as non-null. The fixture was corrected to preserve null as
unknown, rather than supply zero or a guessed limit. Only this test parser
changed; the production cache and source data stayed unchanged. The final build
and execution passed after this correction. This was not a production bug fix.

See `cache-admission-result.json` for measured counts and `cache-validation.json`
for final source/binary bindings and the retained failed-run description.
