# Fix the test-side wait after a committed Miss

Dependency: task-career3-normal-factory-20261108 at3edb25e3e.
No production source, policy, save, credential or original timeout result changed.

## Proven cause

Read-only inspection of the failed test's immutable map payloads found the12th
attack at combat revision14 had source outcome1 (Miss), damage0, HP25 and no
recorded death. Payload bytes matched their content-addressed filenames. Three
commit-referenced aggregates, independently hash checked, reference this miss.
The sanitized diagnosis.json contains only numeric combat observations, not
names, character IDs, tokens, root hashes or private fixture files.

`SourceAlignedDamage/core/Contracts.cs` defines Rejected0/Miss1/Hit2. The normal
server returns Committed with SourceDamageOutcome="miss" for this resolved
zero-damage attack. The production client already handles unchanged HP on miss.
The copied schema12 test instead demanded HP25→0 for every Committed result.
This made its final wait impossible. It was not proof of a production task bug.

## Test-only correction

AttackWaitEvidence is the exact helper compiled into both the TCP diagnostic and
the independent pure review. It requires the matching request/result scope,
instance, combat revision/checkpoint; all ordered Health pages with validated
whole-snapshot hash; all ordered full Pose pages with validated frame shape;
and matching target life, generation and incremented target revision.

A Miss must preserve HP. A Hit must reduce HP without assuming fixed25 damage.
Missing/mixed/older frames cannot complete the wait. The wire diagnostic retains
its ordinary cooldown and only exits a kill on actually observed zero HP. It
now records SourceDamageOutcome beside the attack result for future diagnosis.
No synthetic damage, task credit, receipt or extra permission is created.

## Actual validation and limits

- Pure review compiles the exact helper and references the verified formal
  Shared DLL:0 warnings/errors,3.01s.
- 43 independent predicate assertions pass in0.25s: Miss, lethal and nonfixed
  Hit, incomplete/reversed/mixed pages, stale scope/revision/checkpoint, corrupt
  full-snapshot hash, invalid target/life/runtime-pose context and missing data.
- Full source of the corrected TCP test plus helper compiles against the86
  matching formal Host DLLs:0 warnings/errors,3.01s. Host was not rebuilt.
- All three steps used the unchanged120s/1024MiB-total/768MiB-process guard and
  a coordinated exclusive window. No protection was triggered.

The new independent verification path is the pure DTO predicate review. It
opens no Store and starts no Host/TCP/Godot. The previously timed-out career3 TCP
flow was NOT rerun, and1208 submission/cold recovery remain unverified. These
43 checks do not convert the earlier timeout into a live gameplay pass.
