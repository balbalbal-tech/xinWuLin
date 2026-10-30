# Ordinary Escape command2 through the original skill-type predicate

**22 scenarios / 163 checks PASS** on the actual new managed composition; final
build **0 warnings / 0 errors**, exit `0`. This closes a narrow classification
predicate in the test adapter, **not skill execution, a skill matrix, production
AI, or the complete Escape-current tick**.

## The dependency was already recovered

`Query5D7250` is implemented by the published
[`SkillTypeQuery`](../skill-type-query-companion/README.md), and its previously
required `Find4F596A` is implemented by the published
[`SkillMapFind`](../skill-map-find-companion/README.md). A previous
[`skill/validation composition`](../skill-validation-composition/README.md)
already proved that these two sources can share a byte backing. None of those
algorithms or source packages is edited or reimplemented here.

Fresh static verification against the restored, whole-file-hash-checked original
ELF passed again: Query **8 FDEs / 395 bytes**; Find's combined set **21 FDEs /
1,006 bytes**, including those same 8 reused FDEs. All 25 calls in that combined
set target recovered functions in the set. The receipts are
`evidence/query-original.json` and `evidence/find-original.json`; these counts
overlap and are not newly recovered functions. Original GS is never executed.

## Only the manager binding changes

The earlier [`Escape request/queue adapter`](../escape-request-queue-same-backing-20261029/README.md)
is preserved unchanged. This packet contains an independently compiled variant
with a narrow explicit `recoveredSkillType` option, default **false**. Its exact
delta is `evidence/adapter-only.diff`.

When opted in, the existing root read still captures the pointer at
`GOT1E8D920`. `SameBackingSkillTypeManager` forwards that captured pointer and the
same `Backing` used by the canonical actor, positions, queue and clocks into
the unchanged Query + Find sources. There is no scripted classification callback,
ID-to-array shortcut, replacement dictionary, missing-read fallback or cache.
The opt-in is a test composition choice, **not an invented native field**.

The original read-only path traverses the finite pointer tree at manager+0x108,
reads the mapped signed slot at node+0x24, then obtains the fresh array pointer at
manager+0xC8 and the raw classification at array+slot*76+0x24 (76-byte records).
End/missing-key or a negative mapped slot returns the original `-1`; invalid or
absent accessed bytes still fail. A negative actual signed skill ID is a signed
tree key, not automatically an array subscript or a forced reject.

## What the new tests establish

- A **stable action0** ordinary command2 traverses actual fixture tree/slot/type
  bytes, passes the existing ValidationCore, appends the six actual queue DWORDs,
  and records two independently read frame values. It no longer needs the earlier
  action23→0 mutation witness to get past the missing Query boundary.
- Raw type14 rejects each of the original stable actions15/14/16, while type14
  alone does not reject action0. These are instruction values, not newly assigned
  gameplay meanings.
- Signed `-1` can miss a finite tree or match an explicit signed key; a negative
  mapped slot skips the array. Missing tree/record bytes never become those valid
  `-1` results or a default classification.
- A captured manager pointer governs its current query; changing the root affects
  the next query. The array pointer is freshly observed after tree traversal.
- The existing command2 world check uses payload low16, but the full mode DWORD
  reaches the queue. World mismatch, kind3, action5/6 and flag100000 still reject;
  a full queue can still prevent append after the gate permits the request.
- Stable action23's native effect, command skill lookup, navigation and other
  unknown effects still throw Required. A missing later clock read preserves the
  already completed queue writes; no rollback is added.

The default-off adapter is additionally compiled with the **unchanged earlier
14-scenario / 78-check test program** through `DefaultCompatibilityCheck.csproj`.
Its separate fresh result is in `evidence/default-compatibility-result.json`.
All earlier 8-file adapter and 6-file static-restoration packets remain unchanged.

## Limits and reproduction

All objects are explicit test fixtures. The fixture ID701, raw types, manager
addresses, pointer trees, world37 and byte mutations are not a claimed live GS
manager population or current monster identity. Finite, valid accessed storage
is required; no native tree construction/balancing, allocator/lifetime, cycle
guard, GS↔client identity, skill effect, consumer, movement arrival or gameplay
policy is supplied. Escape `return1` still does **not** prove enqueue or execution.
Skill-wide development remains paused.

Use an isolated repository-layout copy with .NET8 and empty NuGet sources:

```sh
dotnet build docs/reverse/gs-ai/escape-command2-skilltype-same-backing-20261030/tests/EscapeCommand2SkillTypeCheck.csproj -c Release --configfile docs/reverse/gs-ai/scheduler-retention-ownership-20261029/NuGet.Config -p:UseSharedCompilation=false -nodeReuse:false
dotnet docs/reverse/gs-ai/escape-command2-skilltype-same-backing-20261030/tests/bin/Release/net8.0/EscapeCommand2SkillTypeCheck.dll
```

Run `DefaultCompatibilityCheck.csproj` similarly for the default-off regression.
`evidence/verification.json` records final source/data hashes, exact stage-byte
matches, actual results and the retained boundaries. Native algorithm files are
linked once from existing packages, not recopied into this packet.
