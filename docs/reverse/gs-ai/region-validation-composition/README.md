# Phase26 RegionUid + SkillQuery + Validation — same-backing composition

15 scenarios /43 checks PASS; full observed traces in tests/result.json. Both
normal and poisoned-ancestor copied builds agree,0 warnings/errors.18 frozen
source files are reused exactly;2 previous manifests /56 files verify unchanged.
**No RegionUid function is newly recovered or reimplemented here.** Phase26
RegionUidCore/UidBoundaries are exact copies of the already-reviewed package.

## Newly exercised real composition

Validation reads selected skill type14 through recovered SkillTypeQuery/SkillMapFind;
then captures actor region before world; invokes exact Phase26 RegionUidCore using
same byte backing world/region/list views; looks up the returned index through
fresh NPC pool +12A9E8; reads canonical target template ID+1380 and calls the
remaining required template lookup. Successful target-location tests intentionally
stop at explicit template byte44=14 rejection. No unknown navigation default is
used and no successful skill execution is claimed.

Test-only UidStorage creates canonical address projections for world, regions,
headers/nodes and pools, all backed by the same BYTE dictionary as actor views,
raw Related32 reads and skill-tree reads. Cached views contain addresses, NOT
copied field values. NPC pointers resolve through the existing required canonical
live actor registry. No new actor is manufactured from a UID or guessed identity.
Required world/NPC/storage/lifecycle bridges are not supplied for production.

## Evidence established

- Empty local lists/eight disabled neighbors produce rejection without template.
- Own first list wins over second when both contain the same UID; own second is
  used when first is empty. First active neighbor wins before later neighbor;
  neighbor second list follows empty first. This is not global UID-dictionary search.
- UID match compares bits as uint. A freshly reread node index may change from1
  to2 after the match; Validation then resolves target2 without rechecking its UID.
  Tests deliberately give target2 a different UID to establish that distinction.
- Fresh zero node index after a match does not count as a positive hit: caller
  continues searching second list/neighbors and eventually rejects.
- Pool-root mutation between RegionUid's UID check and Validation's target lookup
  affects the latter lookup. Template-ID mutation is also freshly observed.
- Actor region is captured before the later world read; a changed negative world
  returns before the global world root. Dead/unmapped actors fail the explicit
  identity contract, not a default skip or fabricated actor.

## What is still genuinely uncovered

`Lookup5F816A` is still a required function, tested only via explicit template14
fixture or a deliberate missing-function exception. Other template values require
original PositionCore storage bindings, original direction table read helpers and
Navigate5EA968 effects before type14 can be accepted. PositionCore source already
exists, but full successful same-backing navigation is NOT demonstrated here.
Real server population/storage identities, original region list construction and
maintenance, live manager roots, lifecycle locking and GS↔Unity resource/ID join
remain absent. No production AI flag is changed and no Host/Store is edited.

## Reproduce

`recovery-20261024/sdk/dotnet run --project gs-ai-region-validation-composition-20261028/tests/RegionValidationCheck.csproj -c Release`

`python3 gs-ai-region-validation-composition-20261028/verify_inputs.py`

Original static evidence stays in frozen Phase26/query/find/Validation packages.
Author composition tests are not independent root review. No original GS binary
execution/emulation, native struct alias claim or Git write.
